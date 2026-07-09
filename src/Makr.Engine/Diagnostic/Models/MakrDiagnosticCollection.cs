using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Diagnostic.Models
{
    public class MakrDiagnosticCollection
    {
        private List<MakrDiagnostic> _diagnostics { get; set; } = new List<MakrDiagnostic>();

        public MakrDiagnostic Get(int index) => _diagnostics[index];

        public void Add(MakrDiagnostic diagnostic)
        {
            _diagnostics.Add(diagnostic);
        }

        public void Clear()
        { 
            _diagnostics.Clear();
        }

        public int Count()
        {
            return _diagnostics.Count;
        }

        public List<MakrDiagnostic> ToList()
        {
            return new List<MakrDiagnostic>(_diagnostics);
        }
    }
}
