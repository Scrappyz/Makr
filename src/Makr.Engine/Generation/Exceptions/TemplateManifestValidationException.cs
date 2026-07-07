using Makr.Engine.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Exceptions
{
    public sealed class TemplateManifestValidationException : GenerationException
    {
        public TemplateManifestValidationException(string template)
            : base($"The template manifest of '{template}' is invalid.")
        { }
    }
}
