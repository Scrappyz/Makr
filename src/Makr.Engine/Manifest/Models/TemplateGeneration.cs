using Makr.Engine.Manifest.Converters;
using System.Text.Json.Serialization;

namespace Makr.Engine.Manifest.Models
{
    public class TemplateGeneration
    {
        public PathSelect Selection { get; set; }

        public TemplateInterpolation Interpolation { get; set; }

        //public List<TemplateRule> Rules { get; set; } = new List<TemplateRule>();
    }
}
