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

        public string Message { get; set; }

        public DiagnosticLocation? Location { get; set; }

        public MakrDiagnostic() { }

        public MakrDiagnostic(string code, DiagnosticStage stage, DiagnosticSeverity severity, string message, DiagnosticLocation? location = null)
        {
            Code = code;
            Stage = stage;
            Severity = severity;
            Message = message;
            Location = location;
        }

        public MakrDiagnostic(string code, DiagnosticStage stage, DiagnosticSeverity severity, string message, DiagnosticLocationType locationType, string location)
        {
            Code = code;
            Stage = stage;
            Severity = severity;
            Message = message;
            Location = new DiagnosticLocation
            {
                Type = locationType,
                Value = location
            };
        }
    }
}
