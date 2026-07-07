using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Exceptions
{
    public sealed class ParameterNotFoundException : GenerationException
    {
        public ParameterNotFoundException(string parameterKey)
            : base($"Parameter '{parameterKey}' not found.")
        {
        }
    }
}
