using Makr.Engine.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Exceptions
{
    public sealed class TemplateManifestParsingException : GenerationException
    {
        public TemplateManifestParsingException(string template)
            : base($"The template manifest of '{template}' could not be parsed.")
        { }
    }
}
