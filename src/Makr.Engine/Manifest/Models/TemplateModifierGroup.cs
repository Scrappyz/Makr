using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Manifest.Models
{
    public class TemplateModifierGroup
    {
        public TemplateModifier? Add { get; set; }

        public TemplateModifier? Remove { get; set; }

        public TemplateModifier? Replace { get; set; }
    }
}
