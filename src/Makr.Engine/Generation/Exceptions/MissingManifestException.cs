using Makr.Engine.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Exceptions
{
    public sealed class MissingManifestException : GenerationException
    {
        public MissingManifestException(string templatePath)
            : base($"The template '{templatePath}' does not contain a manifest file.")
        { }
    }
}
