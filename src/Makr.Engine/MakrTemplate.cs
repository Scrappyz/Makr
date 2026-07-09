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
            if (!FilesystemUtils.Exists(templatePath))
            {
                throw new TemplateNotFoundException(templatePath);
            }

            string templateJsonPath = TemplateHelper.GetTemplateManifestPath(templatePath);

            if (!FilesystemUtils.Exists(templateJsonPath))
            {
                throw new MissingManifestException(templatePath);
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
                throw new TemplateManifestParsingException(templatePath);
            }

            return new MakrTemplate
            {
                Path = templatePath,
                Name = manifest.Metadata.Name,
                Author = manifest.Metadata.Author,
                Description = TemplateHelper.ConcatenateMultilineString(manifest.Metadata.Description),
                _manifest = manifest,
                _parameterValues = ParameterValueCollection.FromList(manifest.Parameters.Parameters)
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
                _pathSelector.GetPaths(Path, _manifest.Generation.Selection.include, _manifest.Generation.Selection.exclude)
            );

            List<string> templatePaths = paths.Select(p => IOPath.GetFullPath(IOPath.Combine(Path, p))).ToList();
            List<string> initPaths = paths.Select(p => IOPath.GetFullPath(IOPath.Combine(initPath, p))).ToList();

            #region Copy template files to initialization directory
            if (force)
            {
                FilesystemUtils.EmptyDirectory(initPath);
            }
            else if (Directory.Exists(initPath) && Directory.EnumerateFileSystemEntries(initPath).Any())
            {
                throw new NoOverwriteException(initPath);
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
            List<string> contentInterpolationPaths = _pathSelector.FilterPaths(paths, interpolationTarget.Contents.include, interpolationTarget.Contents.exclude)
                                                    .Select(p => IOPath.GetFullPath(IOPath.Combine(initPath, p))).ToList();
            List<string> filenameInterpolationPaths = _pathSelector.SortByDepthDescending(
                                                    _pathSelector.FilterPaths(paths, interpolationTarget.Filenames.include, interpolationTarget.Filenames.exclude)
                                                    .Select(p => IOPath.GetFullPath(IOPath.Combine(initPath, p))).ToList()
                                                  );

            string interpolationPrefix = _manifest.Generation.Interpolation.Prefix;
            string interpolationSuffix = _manifest.Generation.Interpolation.Suffix;

            _interpolator.InterpolateContents(contentInterpolationPaths, interpolationPrefix, interpolationSuffix, parameterInterpolation);
            _interpolator.InterpolatePaths(filenameInterpolationPaths, interpolationPrefix, interpolationSuffix, parameterInterpolation);
            #endregion
        }

        public void SetParameter(string key, object? value)
        {
            TemplateParameterCollection parameters = _manifest.Parameters;

            if (!parameters.ContainsParameter(key))
            {
                throw new ParameterNotFoundException(key);
            }

            ParameterType parameterType = parameters.GetParameterType(key);
            ParameterType parameterValueType = ParameterTypeResolver.GetTypeFromObject(value);

            if (parameterType != parameterValueType)
            {
                throw new ParameterTypeMismatchException(key, ParameterTypeResolver.ToString(parameterType), ParameterTypeResolver.ToString(parameterValueType));
            }

            _parameterValues.SetParameter(key, value);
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

        public bool HasParameter(string key)
        {
            return _manifest.Parameters.ContainsParameter(key);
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
    }
}
