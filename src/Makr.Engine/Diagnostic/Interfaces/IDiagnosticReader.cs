using Makr.Engine.Diagnostic.Enums;
using Makr.Engine.Diagnostic.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Diagnostic.Interfaces
{
    public interface IDiagnosticReader
    {
        int Count { get; }

        int InfoCount { get; }

        int WarningCount { get; }

        int ErrorCount { get; }

        int CriticalCount { get; }

        bool HasInfo { get; }

        bool HasWarning { get; }

        bool HasError { get; }

        bool HasCritical { get; }

        IReadOnlyList<MakrDiagnostic> GetDiagnostics();

        MakrDiagnostic? GetLastDiagnostic();

        MakrDiagnostic? GetLastInfo();

        MakrDiagnostic? GetLastWarning();

        MakrDiagnostic? GetLastError();

        int CountByStage(DiagnosticStage stage);

        int CountBySeverity(DiagnosticSeverity severity);
    }
}
