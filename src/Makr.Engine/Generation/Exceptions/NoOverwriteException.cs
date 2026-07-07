using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Exceptions
{
    public sealed class NoOverwriteException : GenerationException
    {
        public NoOverwriteException(string initPath) : base($"Initialization directory '{initPath}' is not empty. Use force option to overwrite.")
        {
        }
    }
}
