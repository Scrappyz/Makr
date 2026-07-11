using Makr.Engine.Generation.Exceptions;
using Makr.Engine.Generation.Helpers;
using Makr.Engine.Generation.Models;
using Makr.Engine.Generation.Pipeline;
using Makr.Engine.Manifest.Models;
using Makr.Engine.Shared.Parameters;
using Makr.Engine.Shared.Utilities;
using IOPath = System.IO.Path;
using System.Text.Json;
using Makr.Engine.Diagnostic.Models;
using Makr.Engine.Diagnostic.Codes;
using Makr.Engine.Diagnostic.Enums;
using Makr.Engine.Manifest.Validation;

namespace Makr.Engine
{
    public class MakrTemplate
    {
        public string Path { get; private set; }
        public string Name { get; private set; }
        public string Author { get; private set; }
        public string Description { get; private set; }

        private TemplateManifest _manifest;
        private ParameterValueCollection _parameterValues = new ParameterValueCollection();
        private MakrDiagnosticCollection _diagnostics = new MakrDiagnosticCollection();

        private readonly Interpolator _interpolator = new Interpolator();
        private readonly PathSelector _pathSelector = new PathSelector();
        private readonly RuleEvaluator _ruleEvaluator = new RuleEvaluator();

        private MakrTemplate() { }

        public static async Task<MakrTemplate> LoadAsync(string templatePath)
        {
            MakrDiagnosticCollection diagnostics = new MakrDiagnosticCollection();

            if (!FilesystemUtils.Exists(templatePath))
            {
                diagnostics.AddError(
                    MakrCode.TemplateNotFound,
                    $"Template not found at path: {templatePath}",
                    DiagnosticStage.Loading,
                    DiagnosticLocationType.Filepath,
                    templatePath
                );

                return new MakrTemplate
                {
                    Path = templatePath,
                    Name = IOPath.GetFileName(templatePath),
                    Author = string.Empty,
                    Description = string.Empty,
                    _diagnostics = diagnostics
                };
            }

            string templateJsonPath = TemplateHelper.GetTemplateManifestPath(templatePath);

            if (!FilesystemUtils.Exists(templateJsonPath))
            {
                diagnostics.AddError(
                    MakrCode.TemplateManifestNotFound,
                    $"Manifest not found at path: {templateJsonPath}",
                    DiagnosticStage.Loading,
                    DiagnosticLocationType.Filepath,
                    templateJsonPath
                );

                return new MakrTemplate
                {
                    Path = templatePath,
                    Name = IOPath.GetFileName(templatePath),
                    Author = string.Empty,
                    Description = string.Empty,
                    _diagnostics = diagnostics
                };
            }

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            await using var stream = File.OpenRead(templateJsonPath);

            TemplateManifest? manifest =
                await JsonSerializer.DeserializeAsync<TemplateManifest>(
                    stream,
                    options);

            if (manifest == null)
            {
                diagnostics.AddError(
                    MakrCode.TemplateManifestParsingFailed,
                    $"Failed to parse manifest at path: {templateJsonPath}",
                    DiagnosticStage.Loading,
                    DiagnosticLocationType.Filepath,
                    templateJsonPath
                );

                return new MakrTemplate
                {
                    Path = templatePath,
                    Name = IOPath.GetFileName(templatePath),
                    Author = string.Empty,
                    Description = string.Empty,
                    _diagnostics = diagnostics
                };
            }

            ManifestValidator manifestValidator = new ManifestValidator();
            manifestValidator.Validate(manifest, diagnostics);

            return new MakrTemplate
            {
                Path = templatePath,
                Name = manifest.Metadata.Name,
                Author = manifest.Metadata.Author,
                Description = TemplateHelper.ConcatenateMultilineString(manifest.Metadata.Description),
                _manifest = manifest,
                _parameterValues = ParameterValueCollection.FromList(manifest.Parameters.Parameters),
                _diagnostics = diagnostics
            };
        }

        public static MakrTemplate Load(string templatePath)
        {
            return LoadAsync(templatePath).GetAwaiter().GetResult();
        }

        public void Generate(string outputDirectory, bool force = false)
        {
            if (!FilesystemUtils.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string initPath = outputDirectory;

            // Modify config via rules
            _ruleEvaluator.ResolveRules(_manifest.Generation, _manifest.Generation.Rules, _parameterValues);

            List<string> paths = _pathSelector.SortByDepth(
                _pathSelector.GetPaths(Path, _manifest.Generation.Selection.Include, _manifest.Generation.Selection.Exclude)
            );

            List<string> templatePaths = paths.Select(p => IOPath.GetFullPath(IOPath.Combine(Path, p))).ToList();
            List<string> initPaths = paths.Select(p => IOPath.GetFullPath(IOPath.Combine(initPath, p))).ToList();

            #region Copy template files to initialization directory
            if (force)
            {
                FilesystemUtils.EmptyDirectory(initPath);
            }
            
            if (!FilesystemUtils.IsEmptyDirectory(initPath))
            {
                _diagnostics.AddError(
                    MakrCode.OutputDirectoryNotEmpty,
                    $"Cannot generate template inside a populated directory.",
                    DiagnosticStage.Generation,
                    DiagnosticLocationType.Filepath,
                    initPath
                );

                return;
            }

            for (int i = 0; i < paths.Count; i++)
            {
                FilesystemUtils.Copy(templatePaths[i], initPaths[i], true);
            }
            #endregion

            #region Interpolate files in initialization directory
            Dictionary<string, string> parameterInterpolation = GetInterpolationParameters(_parameterValues, _manifest.Parameters)
                                                                .ToDictionary(p => p.Key, p => _interpolator.ToString(p.Value));

            TemplateInterpolationTarget interpolationTarget = _manifest.Generation.Interpolation.Targets;
            List<string> contentInterpolationPaths = _pathSelector.FilterPaths(paths, interpolationTarget.Contents.Include, interpolationTarget.Contents.Exclude)
                                                    .Select(p => IOPath.GetFullPath(IOPath.Combine(initPath, p))).ToList();
            List<string> filenameInterpolationPaths = _pathSelector.SortByDepthDescending(
                                                    _pathSelector.FilterPaths(paths, interpolationTarget.Filenames.Include, interpolationTarget.Filenames.Exclude)
                                                    .Select(p => IOPath.GetFullPath(IOPath.Combine(initPath, p))).ToList()
                                                  );

            string interpolationPrefix = _manifest.Generation.Interpolation.Prefix;
            string interpolationSuffix = _manifest.Generation.Interpolation.Suffix;

            _interpolator.InterpolateContents(contentInterpolationPaths, interpolationPrefix, interpolationSuffix, parameterInterpolation);
            _interpolator.InterpolatePaths(filenameInterpolationPaths, interpolationPrefix, interpolationSuffix, parameterInterpolation);
            #endregion
        }

        public bool SetParameter(string key, object? value)
        {
            TemplateParameterCollection parameters = _manifest.Parameters;

            if (!parameters.ContainsParameter(key))
            {
                _diagnostics.AddWarning(
                    MakrCode.ParameterNotFound,
                    $"Parameter not found: {key}",
                    DiagnosticStage.Generation,
                    DiagnosticLocationType.Code,
                    "MakrTemplate.SetParameter"
                );

                return false;
            }

            ParameterType parameterType = parameters.GetParameterType(key);
            ParameterType parameterValueType = ParameterTypeResolver.GetTypeFromObject(value);

            if (parameterType != parameterValueType)
            {
                _diagnostics.AddError(
                    MakrCode.ParameterTypeMismatch,
                    $"Parameter type mismatch for '{key}': expected {ParameterTypeResolver.ToString(parameterType)}, got {ParameterTypeResolver.ToString(parameterValueType)}",
                    DiagnosticStage.Generation,
                    DiagnosticLocationType.Code,
                    "MakrTemplate.SetParameter"
                );

                return false;
            }

            _parameterValues.SetParameter(key, value);
            return true;
        }

        public HashSet<string> GetAvailableParameters()
        {
            return _manifest.Parameters.Parameters.Select(p => p.Key).ToHashSet();
        }

        public TemplateParameter? GetParameter(string key)
        {
            TemplateParameterCollection parameters = _manifest.Parameters;

            if (!parameters.ContainsParameter(key))
            {
                return null;
            }

            return parameters.GetParameter(key);
        }

        private List<ParameterValue> GetInterpolationParameters(ParameterValueCollection parameters, TemplateParameterCollection manifestParameters)
        {
            List<ParameterValue> result = new List<ParameterValue>();
            Dictionary<string, bool> manifestParameterMap = manifestParameters.Parameters.ToDictionary(p => p.Key, p => p.Interpolate);

            foreach (var parameter in parameters.Parameters)
            {
                if (manifestParameterMap.ContainsKey(parameter.Key) && manifestParameterMap[parameter.Key])
                {
                    result.Add(parameter);
                }
            }

            return result;
        }

        public bool HasParameter(string key)
        {
            return _manifest.Parameters.ContainsParameter(key);
        }

        public bool HasWarnings()
        {
            return _diagnostics.HasWarnings();
        }

        public bool HasErrors()
        {
            return _diagnostics.HasErrors();
        }

        public MakrDiagnostic? GetLastInfo()
        {
            return _diagnostics.GetLastInfo();
        }

        public MakrDiagnostic? GetLastWarning()
        {
            return _diagnostics.GetLastWarning();
        }

        public MakrDiagnostic? GetLastError()
        {
            return _diagnostics.GetLastError();
        }
    }
}
