using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Shared.Exceptions
{
    public class MakrException : Exception
    {
        public MakrException(string message)
            : base(message)
        {
        }

        public MakrException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
