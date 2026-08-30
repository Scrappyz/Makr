using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Models
{
    public sealed class ModifierTargetPath
    {
        public string Path { get; init; } = string.Empty;

        public List<ModifierTargetSegment> Segments { get; init; } = [];
    }
}
