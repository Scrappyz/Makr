using Makr.Engine.Manifest.Converters;
using System.Text.Json.Serialization;

namespace Makr.Engine.Manifest.Models
{
    public class TemplateInitialization
    {
        [JsonConverter(typeof(TemplateParameterCollectionConverter))]
        public TemplateParameterCollection Parameters { get; set; } = new TemplateParameterCollection();

        public PathSelect Selection { get; set; }

        public TemplateInterpolation Interpolation { get; set; }

        public List<TemplateRule> Rules { get; set; } = new List<TemplateRule>();
    }
}
