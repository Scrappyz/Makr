using Makr.Engine.Generation.Enums;
using Makr.Engine.Generation.Models;
using Makr.Engine.Manifest.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Constants
{
    public static class ModifierTargetRegistry
    {
        private static readonly Dictionary<string, ModifierTargetDefinition>
            _targets = new(StringComparer.Ordinal)
            {
                [ModifierTarget.Selection] = new()
                {
                    Name = ModifierTarget.Selection,
                    ValueType = typeof(PathSelect),
                    IsCollection = false,
                    IsObject = true,
                    SupportedOperations =
                    [
                        ModifierOperation.Replace
                    ]
                },

                [ModifierTarget.SelectionInclude] = new()
                {
                    Name = ModifierTarget.SelectionInclude,
                    ValueType = typeof(string),
                    IsCollection = true,
                    IsObject = false,
                    SupportedOperations =
                    [
                        ModifierOperation.Replace,
                        ModifierOperation.Add,
                        ModifierOperation.Remove
                    ]
                },

                [ModifierTarget.SelectionExclude] = new()
                {
                    Name = ModifierTarget.SelectionExclude,
                    ValueType = typeof(string),
                    IsCollection = true,
                    IsObject = false,
                    SupportedOperations =
                    [
                        ModifierOperation.Replace,
                        ModifierOperation.Add,
                        ModifierOperation.Remove
                    ]
                }
            };

        public static bool TryGet(
            string target,
            out ModifierTargetDefinition? definition)
        {
            return _targets.TryGetValue(target, out definition);
        }

        public static ModifierTargetDefinition Get(string target)
        {
            if (!_targets.TryGetValue(target, out ModifierTargetDefinition? definition))
                throw new ArgumentException($"Modifier target '{target}' is not registered.", nameof(target));

            return definition;
        }

        public static bool ContainsKey(string target)
        {
            return _targets.ContainsKey(target);
        }
    }
}
