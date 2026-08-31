using Makr.Engine.Diagnostic.Interfaces;
using Makr.Engine.Generation.Constants;
using Makr.Engine.Generation.Enums;
using Makr.Engine.Generation.Models;
using Makr.Engine.Manifest.Models;
using Makr.Engine.Shared.Constants;
using System.Text.Json;

namespace Makr.Engine.Generation.Pipeline
{
    public sealed class ManifestModifier
    {
        private IDiagnosticWriter? _diagnostics;

        public ManifestModifier() { }

        public ManifestModifier(IDiagnosticWriter? diagnostics)
        {
            _diagnostics = diagnostics;
        }

        public void Apply(TemplateGeneration generation, List<TemplateModifier> modifiers)
        {
            foreach (var modifier in modifiers)
            {
                ModifierTargetPath target = modifier.Target;

                if (target == null || !ModifierTargetRegistry.ContainsKey(target.Path))
                    return;

                if (!ModifierTargetRegistry.TryGet(target.Path, out ModifierTargetDefinition? definition))
                    return;

                if (definition == null)
                    return;

                if (target.Path == ModifierTarget.Selection)
                {
                    ModifierOperation operation = modifier.Operation;

                    if (operation == ModifierOperation.Replace && definition.SupportedOperations.Contains(operation))
                    {
                        generation.Selection = modifier.Value?.Deserialize<PathSelect>(MakrJsonOptions.Default) ?? new PathSelect();
                    }
                }
                else if (target.Path == ModifierTarget.SelectionInclude)
                {
                    ModifierOperation operation = modifier.Operation;

                    if (operation == ModifierOperation.Replace && definition.SupportedOperations.Contains(operation))
                    {
                        generation.Selection.Include = modifier.Value?.Deserialize<List<string>>(MakrJsonOptions.Default) ?? new List<string>();
                    }
                    else if (operation == ModifierOperation.Add && definition.SupportedOperations.Contains(operation))
                    {
                        List<string> newIncludes = modifier.Value?.Deserialize<List<string>>(MakrJsonOptions.Default) ?? new List<string>();
                        generation.Selection.Include.AddRange(newIncludes);
                    }
                    else if (operation == ModifierOperation.Remove && definition.SupportedOperations.Contains(operation))
                    {
                        List<string> removeIncludes = modifier.Value?.Deserialize<List<string>>(MakrJsonOptions.Default) ?? new List<string>();
                        generation.Selection.Include.RemoveAll(item => removeIncludes.Contains(item));
                    }
                }
                else if (target.Path == ModifierTarget.SelectionExclude)
                {
                    ModifierOperation operation = modifier.Operation;

                    if (operation == ModifierOperation.Replace && definition.SupportedOperations.Contains(operation))
                    {
                        generation.Selection.Exclude = modifier.Value?.Deserialize<List<string>>(MakrJsonOptions.Default) ?? new List<string>();
                    }
                    else if (operation == ModifierOperation.Add && definition.SupportedOperations.Contains(operation))
                    {
                        List<string> newExcludes = modifier.Value?.Deserialize<List<string>>(MakrJsonOptions.Default) ?? new List<string>();
                        generation.Selection.Exclude.AddRange(newExcludes);
                    }
                    else if (operation == ModifierOperation.Remove && definition.SupportedOperations.Contains(operation))
                    {
                        List<string> removeExcludes = modifier.Value?.Deserialize<List<string>>(MakrJsonOptions.Default) ?? new List<string>();
                        generation.Selection.Exclude.RemoveAll(item => removeExcludes.Contains(item));
                    }
                }
            }
        }
    }
}
