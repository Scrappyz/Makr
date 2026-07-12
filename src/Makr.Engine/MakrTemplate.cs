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

            if (diagnostics.HasErrors())
            {
                return new MakrTemplate
                {
                    Path = templatePath,
                    Name = manifest.Metadata.Name,
                    Author = manifest.Metadata.Author,
                    Description = TemplateHelper.ConcatenateMultilineString(manifest.Metadata.Description),
                    _manifest = manifest,
                    _diagnostics = diagnostics
                };
            }

            // Create parameter values
            ParameterValueCollection parameters = ParameterValueCollection.FromList(manifest.Parameters.Parameters);

            return new MakrTemplate
            {
                Path = templatePath,
                Name = manifest.Metadata.Name,
                Author = manifest.Metadata.Author,
                Description = TemplateHelper.ConcatenateMultilineString(manifest.Metadata.Description),
                _manifest = manifest,
                _parameterValues = parameters,
                _diagnostics = diagnostics
            };
        }

        public static MakrTemplate Load(string templatePath)
        {
            return LoadAsync(templatePath).GetAwaiter().GetResult();
        }

        public bool Generate(string outputDirectory, bool force = false)
        {
            _parameterValues.Validate(_diagnostics, DiagnosticStage.Generation);

            if (HasErrors())
                return false;

            if (!FilesystemUtils.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string initPath = outputDirectory;

            // Modify config via rules
            //_ruleEvaluator.ResolveRules(_manifest.Generation, _manifest.Generation.Rules, _parameterValues);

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
                    $"Cannot generate template inside a populated directory",
                    DiagnosticStage.Generation,
                    DiagnosticLocationType.Filepath,
                    initPath
                );

                return false;
            }

            for (int i = 0; i < paths.Count; i++)
            {
                FilesystemUtils.Copy(templatePaths[i], initPaths[i], true);
            }
            #endregion

            #region Interpolate files in initialization directory
            TemplateInterpolation interpolation = _manifest.Generation.Interpolation;

            HashSet<string> interpolationKeys = GetInterpolationParameters();
            Dictionary<string, string> interpolationParameters = _parameterValues.Parameters
                .Where(p => interpolationKeys.Contains(p.Key))
                .ToDictionary(p1 => p1.Key, p2 => Interpolator.ToString(p2.Value));

            Interpolator interpolator = new Interpolator(interpolation.Delimeter.Prefix, interpolation.Delimeter.Suffix);
            interpolator.SetInterpolationEntries(initPath, interpolation.Targets);
            interpolator.InterpolateEntries(interpolationParameters);
            #endregion

            return true;
        }

        public bool SetParameter(string key, object? value)
        {
            if (!_parameterValues.ContainsParameter(key))
            {
                _diagnostics.AddError(
                    MakrCode.ParameterNotFound,
                    $"The parameter `{key}` does not exist",
                    DiagnosticStage.Configuration,
                    DiagnosticLocationType.Code,
                    "MakrTemplate.SetParameter"
                );

                return false;
            }

            ParameterValue parameter = _parameterValues.GetByKey(key);
            ParameterType valueType = ParameterTypeResolver.GetTypeFromObject(value);
            if (parameter.Type != valueType)
            {
                _diagnostics.AddError(
                    MakrCode.ParameterTypeMismatch,
                    $"The expected type for `{parameter.Key}` was `{ParameterTypeResolver.ToString(parameter.Type)}` but `{ParameterTypeResolver.ToString(valueType)}` was provided",
                    DiagnosticStage.Configuration
                );

                return false;
            }

            return _parameterValues.SetParameter(key, value);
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

        private HashSet<string> GetInterpolationParameters()
        {
            List<TemplateInterpolationTarget> targets = _manifest.Generation.Interpolation.Targets;
            HashSet<string> result = new HashSet<string>();

            if (targets == null || targets.Count < 1) 
                return result;

            foreach (TemplateInterpolationTarget target in targets)
            {
                if (target.Parameters == null || target.Parameters.Count < 1)
                    continue;

                foreach (string key in target.Parameters)
                {
                    result.Add(key);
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

        public List<MakrDiagnostic> GetDiagnostics()
        {
            return _diagnostics.GetDiagnostics();
        }

        public MakrDiagnostic GetDiagnostic(int index)
        {
            return _diagnostics.Get(index);
        }

        public int GetDiagnosticCount()
        {
            return _diagnostics.Count();
        }

        public int GetInfoCount()
        {
            return _diagnostics.CountBySeverity(DiagnosticSeverity.Info);
        }

        public int GetWarningCount()
        {
            return _diagnostics.CountBySeverity(DiagnosticSeverity.Warning);
        }

        public int GetErrorCount()
        {
            return _diagnostics.CountBySeverity(DiagnosticSeverity.Error);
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

        public void PrintDiagnostics()
        {
            Console.WriteLine($"Info: {GetInfoCount()}, Warnings: {GetWarningCount()}, Errors: {GetErrorCount()}");
            foreach (var diagnostic in _diagnostics.GetDiagnostics())
            {
                Console.WriteLine("=====================");
                Console.WriteLine($"Code: {diagnostic.Code}");
                Console.WriteLine($"Stage: {diagnostic.Stage.ToString()}");
                Console.WriteLine($"Severity: {diagnostic.Severity.ToString()}");
                Console.WriteLine($"Message: {diagnostic.Message}");
                Console.WriteLine($"Location Type: {diagnostic.Location?.Type.ToString()}");
                Console.WriteLine($"Location: {diagnostic.Location?.Value}");
            }
        }
    }
}
