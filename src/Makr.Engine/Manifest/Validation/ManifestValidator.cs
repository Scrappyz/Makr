using Makr.Engine.Diagnostic.Models;
using Makr.Engine.Manifest.Models;
using Makr.Engine.Diagnostic.Codes;
using Makr.Engine.Diagnostic.Enums;
using Makr.Engine.Shared.Parameters;

namespace Makr.Engine.Manifest.Validation
{
    public sealed class ManifestValidator
    {
        private TemplateManifest _manifest;
        private MakrDiagnosticCollection _diagnostics;

        public ManifestValidator(TemplateManifest manifest, MakrDiagnosticCollection diagnostics)
        {
            _manifest = manifest;
            _diagnostics = diagnostics;
        }

        public void Validate()
        {
            string manifestPath = "$";
            bool hasMetadata = _manifest.Metadata != null;
            bool hasParameters = _manifest.Parameters != null;
            bool hasGeneration = _manifest.Generation != null;

            if (!hasMetadata)
            {
                string field = "metadata";
                _diagnostics.AddError(
                    MakrCode.MissingRequiredField,
                    $"The required field `{field}` is missing in `{manifestPath}`",
                    DiagnosticStage.Manifest,
                    DiagnosticLocationType.Manifest,
                    manifestPath
                );
            }

            if (!hasParameters)
            {
                string field = "parameters";
                _diagnostics.AddError(
                    MakrCode.MissingRequiredField,
                    $"The required field `{field}` is missing in `{manifestPath}`",
                    DiagnosticStage.Manifest,
                    DiagnosticLocationType.Manifest,
                    manifestPath
                );
            }

            if (!hasGeneration)
            {
                string field = "generation";
                _diagnostics.AddError(
                    MakrCode.MissingRequiredField,
                    $"The required field `{field}` is missing in `{manifestPath}`",
                    DiagnosticStage.Manifest,
                    DiagnosticLocationType.Manifest,
                    manifestPath
                );
            }

            if (hasMetadata)
                ValidateMetadata();

            if (hasParameters)
                ValidateParameters();

            if (hasGeneration)
                ValidateGeneration();
        }

        public void ValidateMetadata()
        {
            TemplateMetadata metadata = _manifest.Metadata;

            string manifestPath = "$.metadata";
            if (string.IsNullOrWhiteSpace(metadata.Name))
            {
                string field = "name";
                _diagnostics.AddError(
                    MakrCode.MissingRequiredField,
                    $"The required field `{field}` is missing in `{manifestPath}`",
                    DiagnosticStage.Manifest,
                    DiagnosticLocationType.Manifest,
                    manifestPath
                );
            }
        }

        public void ValidateGeneration()
        {
            TemplateGeneration generation = _manifest.Generation;

            string manifestPath = "$.generation";
            bool hasSelection = generation.Selection != null;
            bool hasInterpolation = generation.Interpolation != null;
            bool hasRules = generation.Rules != null;

            if (!hasSelection)
            {
                string field = "selection";
                _diagnostics.AddError(
                    MakrCode.MissingRequiredField,
                    $"The required field `{field}` is missing in `{manifestPath}`",
                    DiagnosticStage.Manifest,
                    DiagnosticLocationType.Manifest,
                    manifestPath
                );
            }

            if (!hasInterpolation)
            {
                string field = "interpolation";
                _diagnostics.AddError(
                    MakrCode.MissingRequiredField,
                    $"The required field `{field}` is missing in `{manifestPath}`",
                    DiagnosticStage.Manifest,
                    DiagnosticLocationType.Manifest,
                    manifestPath
                );
            }

            if (!hasRules)
            {
                string field = "rules";
                _diagnostics.AddError(
                    MakrCode.MissingRequiredField,
                    $"The required field `{field}` is missing in `{manifestPath}`",
                    DiagnosticStage.Manifest,
                    DiagnosticLocationType.Manifest,
                    manifestPath
                );
            }

            if (hasSelection)
                ValidateSelection();

            if (hasInterpolation)
                ValidateInterpolation();
        }

        public void ValidateParameters()
        {
            TemplateParameterCollection parameters = _manifest.Parameters;

            HashSet<string> keys = new HashSet<string>();
            for(int i = 0; i < parameters.Parameters.Count; i++)
            {
                string manifestPath = $"$.parameters[{i}]";
                if (string.IsNullOrWhiteSpace(parameters.Parameters[i].Key))
                {
                    string field = "key";
                    _diagnostics.AddError(
                        MakrCode.MissingRequiredField,
                        $"The required field `{field}` is missing in `{manifestPath}`",
                        DiagnosticStage.Manifest,
                        DiagnosticLocationType.Manifest,
                        manifestPath
                    );
                }

                if (keys.Contains(parameters.Parameters[i].Key))
                {
                    string keyName = parameters.Parameters[i].Key;
                    _diagnostics.AddError(
                        MakrCode.DuplicateParameterKey,
                        $"Duplicate parameter key: {keyName}",
                        DiagnosticStage.Manifest,
                        DiagnosticLocationType.Manifest,
                        manifestPath
                    );
                }

                keys.Add(parameters.Parameters[i].Key);

                if (parameters.Parameters[i].Type == null || parameters.Parameters[i].Type == ParameterType.Null)
                {
                    string field = "type";
                    _diagnostics.AddError(
                        MakrCode.MissingRequiredField,
                        $"The required field `{field}` is missing in `{manifestPath}`",
                        DiagnosticStage.Manifest,
                        DiagnosticLocationType.Manifest,
                        manifestPath
                    );
                }

                string key = parameters.Parameters[i].Key;
                bool hasDefaultValue = parameters.Parameters[i].DefaultValue != null;

                if (!hasDefaultValue)
                    continue;

                ParameterType expectedType = parameters.Parameters[i].Type;
                ParameterType defaultValueType = ParameterTypeResolver.GetTypeFromObject(parameters.Parameters[i].DefaultValue);

                if (expectedType != defaultValueType)
                {
                    _diagnostics.AddError(
                        MakrCode.ParameterTypeMismatch,
                        $"Expected type for `{key}` is `{ParameterTypeResolver.ToString(expectedType)}` but `{ParameterTypeResolver.ToString(defaultValueType)}` was provided in its default value",
                        DiagnosticStage.Manifest,
                        DiagnosticLocationType.Manifest,
                        manifestPath
                    );
                }
            }
        }

        public void ValidateSelection()
        {
            PathSelect selection = _manifest.Generation.Selection;

            string manifestPath = "$.generation.selection";
            bool hasInclude = selection.Include != null;
            bool hasExclude = selection.Exclude != null;

            if (!hasInclude)
            {
                string field = "include";
                _diagnostics.AddError(
                    MakrCode.MissingRequiredField,
                    $"The required field `{field}` is missing in `{manifestPath}`",
                    DiagnosticStage.Manifest,
                    DiagnosticLocationType.Manifest,
                    manifestPath
                );
            }
        }

        public void ValidateInterpolation()
        {
            TemplateInterpolation interpolation = _manifest.Generation.Interpolation;

            string manifestPath = "$.generation.interpolation";
            bool hasDelimeter = interpolation.Delimeter != null;
            bool hasTargets = interpolation.Targets != null;

            if (!hasDelimeter)
            {
                string field = "delimeter";
                _diagnostics.AddError(
                    MakrCode.MissingRequiredField,
                    $"The required field `{field}` is missing in `{manifestPath}`",
                    DiagnosticStage.Manifest,
                    DiagnosticLocationType.Manifest,
                    manifestPath
                );
            }

            if (!hasTargets)
            {
                string field = "targets";
                _diagnostics.AddWarning(
                    MakrCode.MissingRequiredField,
                    $"The required field `{field}` is missing in `{manifestPath}`",
                    DiagnosticStage.Manifest,
                    DiagnosticLocationType.Manifest,
                    manifestPath
                );
            }

            if (hasDelimeter)
                ValidateInterpolationDelimeter();

            if (hasTargets)
                ValidateInterpolationTargets();
        }

        public void ValidateInterpolationDelimeter()
        {
            InterpolationDelimeter delimeter = _manifest.Generation.Interpolation.Delimeter;

            string manifestPath = "$.generation.interpolation.delimeter";
            bool hasPrefix = delimeter.Prefix != null;
            bool hasSuffix = delimeter.Suffix != null;

            if (!hasPrefix)
            {
                string field = "prefix";
                _diagnostics.AddWarning(
                    MakrCode.MissingRequiredField,
                    $"The required field `{field}` is missing in `{manifestPath}`",
                    DiagnosticStage.Manifest,
                    DiagnosticLocationType.Manifest,
                    manifestPath
                );
            }

            if (!hasSuffix)
            {
                string field = "suffix";
                _diagnostics.AddWarning(
                    MakrCode.MissingRequiredField,
                    $"The required field `{field}` is missing in `{manifestPath}`",
                    DiagnosticStage.Manifest,
                    DiagnosticLocationType.Manifest,
                    manifestPath
                );
            }
        }

        public void ValidateInterpolationTargets()
        {
            List<TemplateInterpolationTarget> targets = _manifest.Generation.Interpolation.Targets;

            string manifestPath = "$.generation.interpolation.targets";
        }
    }
}
