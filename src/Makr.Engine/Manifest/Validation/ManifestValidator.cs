using Makr.Engine.Diagnostic.Models;
using Makr.Engine.Manifest.Models;
using Makr.Engine.Diagnostic.Codes;
using Makr.Engine.Diagnostic.Enums;
using Makr.Engine.Shared.Parameters;

namespace Makr.Engine.Manifest.Validation
{
    public sealed class ManifestValidator
    {
        public void Validate(TemplateManifest manifest, MakrDiagnosticCollection diagnostics)
        {
            string manifestPath = "$";
            bool hasMetadata = manifest.Metadata != null;
            bool hasParameters = manifest.Parameters != null;
            bool hasGeneration = manifest.Generation != null;

            if (!hasMetadata)
            {
                string field = "metadata";
                diagnostics.AddError(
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
                diagnostics.AddError(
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
                diagnostics.AddError(
                    MakrCode.MissingRequiredField,
                    $"The required field `{field}` is missing in `{manifestPath}`",
                    DiagnosticStage.Manifest,
                    DiagnosticLocationType.Manifest,
                    manifestPath
                );
            }

            if (hasMetadata)
                ValidateMetadata(manifest.Metadata, diagnostics);

            if (hasParameters)
                ValidateParameters(manifest.Parameters, diagnostics);

            if (hasGeneration)
                ValidateGeneration(manifest.Generation, diagnostics);
        }

        public void ValidateMetadata(TemplateMetadata metadata, MakrDiagnosticCollection diagnostics)
        {
            string manifestPath = "$.metadata";
            if (string.IsNullOrWhiteSpace(metadata.Name))
            {
                string field = "name";
                diagnostics.AddError(
                    MakrCode.MissingRequiredField,
                    $"The required field `{field}` is missing in `{manifestPath}`",
                    DiagnosticStage.Manifest,
                    DiagnosticLocationType.Manifest,
                    manifestPath
                );
            }
        }

        public void ValidateGeneration(TemplateGeneration generation, MakrDiagnosticCollection diagnostics)
        {
            string manifestPath = "$.generation";
            bool hasSelection = generation.Selection != null;
            bool hasInterpolation = generation.Interpolation != null;
            bool hasRules = generation.Rules != null;

            if (!hasSelection)
            {
                string field = "selection";
                diagnostics.AddError(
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
                diagnostics.AddError(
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
                diagnostics.AddError(
                    MakrCode.MissingRequiredField,
                    $"The required field `{field}` is missing in `{manifestPath}`",
                    DiagnosticStage.Manifest,
                    DiagnosticLocationType.Manifest,
                    manifestPath
                );
            }

            if (hasSelection)
                ValidateSelection(generation.Selection, diagnostics);

            if (hasInterpolation)
                ValidateInterpolation(generation.Interpolation, diagnostics);
        }

        public void ValidateParameters(TemplateParameterCollection parameters, MakrDiagnosticCollection diagnostics)
        {
            HashSet<string> keys = new HashSet<string>();
            for(int i = 0; i < parameters.Parameters.Count; i++)
            {
                string manifestPath = $"$.parameters[{i}]";
                if (string.IsNullOrWhiteSpace(parameters.Parameters[i].Key))
                {
                    string field = "key";
                    diagnostics.AddError(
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
                    diagnostics.AddError(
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
                    diagnostics.AddError(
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

                ParameterType valueType = ParameterTypeResolver.GetTypeFromObject(parameters.Parameters[i].DefaultValue);

                if (parameters.Parameters[i].Type != valueType)
                { 
                    diagnostics.AddError(
                        MakrCode.ParameterTypeMismatch,
                        $"The expected type and the given default value type for `{key}` do not match",
                        DiagnosticStage.Manifest,
                        DiagnosticLocationType.Manifest,
                        manifestPath
                    );
                }
            }
        }

        public void ValidateSelection(PathSelect selection, MakrDiagnosticCollection diagnostics)
        {
            string manifestPath = "$.generation.selection";
            bool hasInclude = selection.Include != null;
            bool hasExclude = selection.Exclude != null;

            if (!hasInclude)
            {
                string field = "include";
                diagnostics.AddError(
                    MakrCode.MissingRequiredField,
                    $"The required field `{field}` is missing in `{manifestPath}`",
                    DiagnosticStage.Manifest,
                    DiagnosticLocationType.Manifest,
                    manifestPath
                );
            }
        }

        public void ValidateInterpolation(TemplateInterpolation interpolation, MakrDiagnosticCollection diagnostics)
        {
            string manifestPath = "$.generation.interpolation";
            bool hasDelimeter = interpolation.Delimeter != null;
            bool hasTargets = interpolation.Targets != null;

            if (!hasDelimeter)
            {
                string field = "delimeter";
                diagnostics.AddError(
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
                diagnostics.AddWarning(
                    MakrCode.MissingRequiredField,
                    $"The required field `{field}` is missing in `{manifestPath}`",
                    DiagnosticStage.Manifest,
                    DiagnosticLocationType.Manifest,
                    manifestPath
                );
            }

            if (hasDelimeter)
                ValidateInterpolationDelimeter(interpolation.Delimeter, diagnostics);

            if (hasTargets)
                ValidateInterpolationTargets(interpolation.Targets, diagnostics);
        }

        public void ValidateInterpolationDelimeter(TemplateDelimeter delimeter, MakrDiagnosticCollection diagnostics)
        {
            string manifestPath = "$.generation.interpolation.delimeter";
            bool hasPrefix = delimeter.Prefix != null;
            bool hasSuffix = delimeter.Suffix != null;

            if (!hasPrefix)
            {
                string field = "prefix";
                diagnostics.AddWarning(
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
                diagnostics.AddWarning(
                    MakrCode.MissingRequiredField,
                    $"The required field `{field}` is missing in `{manifestPath}`",
                    DiagnosticStage.Manifest,
                    DiagnosticLocationType.Manifest,
                    manifestPath
                );
            }
        }

        public void ValidateInterpolationTargets(List<TemplateInterpolationTarget> targets,  MakrDiagnosticCollection diagnostics)
        {
            string manifestPath = "$.generation.interpolation.targets";
        }
    }
}
