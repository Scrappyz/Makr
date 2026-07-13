using System;
using System.Collections.Generic;
using System.Text;
using Makr.Engine.Diagnostic.Enums;

namespace Makr.Engine.Diagnostic.Models
{
    public sealed class MakrDiagnostic
    {
        public string Code { get; private set; }

        public DiagnosticStage Stage { get; private set; }

        public DiagnosticSeverity Severity { get; private set; }

        public string Message { get; private set; }

        public DiagnosticLocation? Location { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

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
