using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Models
{
    public class InterpolationEntry
    {
        public string Path { get; set; }

        public bool InterpolateContent { get; set; } = false;

        public bool InterpolateFilename { get; set; } = false;

        public HashSet<string> Parameters = new HashSet<string>();
    }
}
