using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Shared.Exceptions
{
    public class UnknownParameterTypeException : MakrException
    {
        public string ParameterType { get; private set; }
        public string ParamterName { get; private set; }

        public UnknownParameterTypeException(string parameterType, string parameterName)
            : base($"Unknown parameter type: {parameterType}")
        {
            ParameterType = parameterType;
            ParamterName = parameterName;
        }
    }
}
