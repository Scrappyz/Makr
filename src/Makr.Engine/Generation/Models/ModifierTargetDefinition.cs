using Makr.Engine.Generation.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Models
{
    public sealed class ModifierTargetDefinition
    {
        public required string Name { get; init; }

        public required Type ValueType { get; init; }

        public required bool IsCollection { get; init; }

        public required bool IsObject { get; init; }

        public HashSet<ModifierOperation> SupportedOperations { get; init; }
    }
}
