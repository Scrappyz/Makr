using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Manifest.Validation
{
    public class ValidationError
    {
        public string Code { get; set; }

        public string Message { get; set; }

        public string Path { get; set; } // JSON path to the field that caused the error
    }
}
