using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Exceptions
{
    public sealed class ParameterTypeMismatchException : GenerationException
    {
        public ParameterTypeMismatchException(string key, string expectedType, string actualType)
            : base($"Parameter '{key}' has a type mismatch. Expected: {expectedType}, Actual: {actualType}.")
        {
        }
    }
}
