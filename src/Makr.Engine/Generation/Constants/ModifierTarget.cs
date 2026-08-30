using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Constants
{
    internal static class ModifierTarget
    {
        public const string Selection = "selection";
        public const string SelectionInclude = $"{Selection}.include";
        public const string SelectionExclude = $"{Selection}.exclude";
        public const string InterpolationTargets = "interpolation.targets";
    }
}
