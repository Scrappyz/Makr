using Makr.Engine.Manifest.Converters;
using Makr.Engine.Shared.Parameters;
using Makr.Engine.Shared.Utilities;
using System.Text.Json.Serialization;

namespace Makr.Engine.Manifest.Models
{
    public class TemplateParameter
    {
        public required string Key { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        [JsonConverter(typeof(ParameterTypeConverter))]
        public ParameterType Type { get; set; } = ParameterType.Null;

        public string InputType { get; set; }

        [JsonConverter(typeof(ManifestValueConverter))]
        public object? DefaultValue { get; set; }

        public bool Required { get; set; } = false;

        public bool Interpolate { get; set; }
    }
}
