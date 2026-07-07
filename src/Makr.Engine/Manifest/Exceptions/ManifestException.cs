using Makr.Engine.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Manifest.Exceptions
{
    public class ManifestException : MakrException
    {
        public ManifestException(string message)
            : base(message)
        { }
    }
}
