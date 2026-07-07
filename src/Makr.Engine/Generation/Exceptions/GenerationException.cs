using Makr.Engine.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Exceptions
{
    public class GenerationException : MakrException
    {
        public GenerationException(string message)
            : base(message)
        { }
    }
}
