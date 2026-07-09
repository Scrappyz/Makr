using System;
using System.Collections.Generic;
using System.Text;
using Makr.Engine.Diagnostic.Enums;

namespace Makr.Engine.Diagnostic.Models
{
    public sealed class MakrDiagnostic
    {
        public string Code { get; set; }

        public DiagnosticStage Stage { get; set; }

        public DiagnosticSeverity Severity { get; set; }

        public string Message { get; }

        public DiagnosticLocation? Location { get; set; }
    }
}
