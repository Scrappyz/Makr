using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Manifest.Models
{
    public sealed class InterpolationDelimeter
    {
        public string Prefix { get; set; } = string.Empty;

        public string Suffix { get; set; } = string.Empty;
    }
}
