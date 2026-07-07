using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Shared.Exceptions
{
    public sealed class DuplicateParameterException : MakrException
    {
        List<string> DuplicateParameters = new List<string>();

        public DuplicateParameterException(List<string> duplicates)
            : base($"The parameters {string.Join(", ", duplicates.Select(d => $"'{d}'"))} are defined more than once.")
        { }
    }
}
