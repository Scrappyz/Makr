using Makr.Engine.Diagnostic.Enums;
using Makr.Engine.Diagnostic.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Diagnostic.Interfaces
{
    public interface IDiagnosticWriter
    {
        void Add(MakrDiagnostic diagnostic);

        void AddRange(List<MakrDiagnostic> diagnostics);

        void AddInfo(string code, string message, DiagnosticStage stage);

        void AddInfo(string code, string message, DiagnosticStage stage, DiagnosticLocation location);

        void AddInfo(string code, string message, DiagnosticStage stage, DiagnosticLocationType locationType, string locationValue);

        void AddWarning(string code, string message, DiagnosticStage stage);

        void AddWarning(string code, string message, DiagnosticStage stage, DiagnosticLocation location);

        void AddWarning(string code, string message, DiagnosticStage stage, DiagnosticLocationType locationType, string locationValue);

        void AddError(string code, string message, DiagnosticStage stage);

        void AddError(string code, string message, DiagnosticStage stage, DiagnosticLocation location);

        void AddError(string code, string message, DiagnosticStage stage, DiagnosticLocationType locationType, string locationValue);
    }
}
