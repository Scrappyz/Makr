using Makr.Engine.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Exceptions
{
    public sealed class TemplateNotFoundException : GenerationException
    {
        public string TemplatePath { get; }

        public TemplateNotFoundException(string path)
            : base($"The template '{path}' does not exist.")
        {
            TemplatePath = path;
        }
    }
}
