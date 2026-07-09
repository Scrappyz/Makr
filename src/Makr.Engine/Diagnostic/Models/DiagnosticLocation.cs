using Makr.Engine.Diagnostic.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Diagnostic.Models
{
    public sealed class DiagnosticLocation
    {
        public DiagnosticLocationType Type { get; set; }

        public string Value { get; set; }
    }
}
