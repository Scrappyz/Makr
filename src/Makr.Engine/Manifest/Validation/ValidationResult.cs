using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Manifest.Validation
{
    public class ValidationResult
    {
        IReadOnlyList<ValidationError> Errors = new List<ValidationError>();

        public ValidationResult() { }

        public ValidationResult(List<ValidationError> errors)
        {
            Errors = errors;
        }
        
        public bool IsValid()
        {
            return Errors.Count == 0;
        }
    }
}
