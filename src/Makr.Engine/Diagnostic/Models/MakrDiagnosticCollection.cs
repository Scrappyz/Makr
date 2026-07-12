using System;
using System.Collections.Generic;
using System.Text;
using Makr.Engine.Diagnostic.Enums;

namespace Makr.Engine.Diagnostic.Models
{
    public class MakrDiagnosticCollection
    {
        private List<MakrDiagnostic> _diagnostics = new List<MakrDiagnostic>();

        private Dictionary<DiagnosticStage, List<MakrDiagnostic>> _stageIndex = new Dictionary<DiagnosticStage, List<MakrDiagnostic>>() 
        {
            [DiagnosticStage.Loading] = [],
            [DiagnosticStage.Manifest] = [],
            [DiagnosticStage.Configuration] = [],
            [DiagnosticStage.Generation] = []
        };

        private Dictionary<DiagnosticSeverity, List<MakrDiagnostic>> _severityIndex = new Dictionary<DiagnosticSeverity, List<MakrDiagnostic>>()
        {
            [DiagnosticSeverity.Info] = [],
            [DiagnosticSeverity.Warning] = [],
            [DiagnosticSeverity.Error] = []
        };

        #region Getters
        public MakrDiagnostic Get(int index) => _diagnostics[index];

        public List<MakrDiagnostic> GetDiagnostics() => _diagnostics;

        public MakrDiagnostic? GetLastDiagnostic() => _diagnostics.Count > 0 ? _diagnostics[^1] : null;

        public MakrDiagnostic? GetLastInfo() => _severityIndex[DiagnosticSeverity.Info].Count > 0 ? _severityIndex[DiagnosticSeverity.Info][^1] : null;

        public MakrDiagnostic? GetLastWarning() => _severityIndex[DiagnosticSeverity.Warning].Count > 0 ? _severityIndex[DiagnosticSeverity.Warning][^1] : null;

        public MakrDiagnostic? GetLastError() => _severityIndex[DiagnosticSeverity.Error].Count > 0 ? _severityIndex[DiagnosticSeverity.Error][^1] : null;
        #endregion

        #region Setters
        public void Add(MakrDiagnostic diagnostic)
        {
            _diagnostics.Add(diagnostic);
            _stageIndex[diagnostic.Stage].Add(diagnostic);
            _severityIndex[diagnostic.Severity].Add(diagnostic);
        }

        public void AddRange(List<MakrDiagnostic> diagnostics)
        {
            foreach (MakrDiagnostic diagnostic in diagnostics)
            {
                Add(diagnostic);
            }
        }

        public void AddInfo(string code, string message, DiagnosticStage stage, DiagnosticLocation location = null)
        {
            MakrDiagnostic diagnostic = new MakrDiagnostic(code, stage, DiagnosticSeverity.Info, message, location);
            _diagnostics.Add(diagnostic);
            _stageIndex[diagnostic.Stage].Add(diagnostic);
            _severityIndex[diagnostic.Severity].Add(diagnostic);
        }

        public void AddInfo(string code, string message, DiagnosticStage stage, DiagnosticLocationType locationType, string locationValue)
        {
            MakrDiagnostic diagnostic = new MakrDiagnostic(code, stage, DiagnosticSeverity.Info, message, locationType, locationValue);
            _diagnostics.Add(diagnostic);
            _stageIndex[diagnostic.Stage].Add(diagnostic);
            _severityIndex[diagnostic.Severity].Add(diagnostic);
        }

        public void AddWarning(string code, string message, DiagnosticStage stage, DiagnosticLocation location = null)
        {
            MakrDiagnostic diagnostic = new MakrDiagnostic(code, stage, DiagnosticSeverity.Warning, message, location);
            _diagnostics.Add(diagnostic);
            _stageIndex[diagnostic.Stage].Add(diagnostic);
            _severityIndex[diagnostic.Severity].Add(diagnostic);
        }

        public void AddWarning(string code, string message, DiagnosticStage stage, DiagnosticLocationType locationType, string locationValue)
        {
            MakrDiagnostic diagnostic = new MakrDiagnostic(code, stage, DiagnosticSeverity.Warning, message, locationType, locationValue);
            _diagnostics.Add(diagnostic);
            _stageIndex[diagnostic.Stage].Add(diagnostic);
            _severityIndex[diagnostic.Severity].Add(diagnostic);
        }

        public void AddError(string code, string message, DiagnosticStage stage, DiagnosticLocation location = null)
        {
            MakrDiagnostic diagnostic = new MakrDiagnostic(code, stage, DiagnosticSeverity.Error, message, location);
            _diagnostics.Add(diagnostic);
            _stageIndex[diagnostic.Stage].Add(diagnostic);
            _severityIndex[diagnostic.Severity].Add(diagnostic);
        }

        public void AddError(string code, string message, DiagnosticStage stage, DiagnosticLocationType locationType, string locationValue)
        {
            MakrDiagnostic diagnostic = new MakrDiagnostic(code, stage, DiagnosticSeverity.Error, message, locationType, locationValue);
            _diagnostics.Add(diagnostic);
            _stageIndex[diagnostic.Stage].Add(diagnostic);
            _severityIndex[diagnostic.Severity].Add(diagnostic);
        }

        public void Clear()
        { 
            _diagnostics.Clear();
            foreach (var kvp in _stageIndex)
            {
                kvp.Value.Clear();
            }
            foreach (var kvp in _severityIndex)
            {
                kvp.Value.Clear();
            }
        }
        #endregion

        #region Checkers
        public int Count()
        {
            return _diagnostics.Count;
        }

        public int CountByStage(DiagnosticStage stage)
        {
            return _stageIndex[stage].Count;
        }

        public int CountBySeverity(DiagnosticSeverity severity)
        {
            return _severityIndex[severity].Count;
        }

        public bool HasDiagnostics()
        {
            return _diagnostics.Count > 0;
        }

        public bool HasInfo()
        {
            return _severityIndex[DiagnosticSeverity.Info].Count > 0;
        }

        public bool HasWarnings()
        {
            return _severityIndex[DiagnosticSeverity.Warning].Count > 0;
        }

        public bool HasErrors()
        {
            return _severityIndex[DiagnosticSeverity.Error].Count > 0;
        }
        #endregion

        public List<MakrDiagnostic> ToList()
        {
            return new List<MakrDiagnostic>(_diagnostics);
        }
    }
}
