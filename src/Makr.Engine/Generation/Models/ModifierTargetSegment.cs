using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Models
{
    public sealed class ModifierTargetSegment
    {
        public string Path { get; init; } = string.Empty;

        public List<int> Indexes = new List<int>();

        public ModifierTargetSegment(string path, List<int> indexes)
        {
            Path = path;
            Indexes = indexes;
        }
    }
}
