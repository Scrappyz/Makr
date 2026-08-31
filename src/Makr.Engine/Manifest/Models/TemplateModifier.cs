using Makr.Engine.Generation.Enums;
using Makr.Engine.Generation.Models;
using Makr.Engine.Manifest.Converters;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace Makr.Engine.Manifest.Models
{
    public class TemplateModifier
    {
        [JsonConverter(typeof(ModifierTargetPathConverter))]
        public required ModifierTargetPath Target { get; set; }

        [JsonConverter(typeof(ModifierOperationConverter))]
        public ModifierOperation Operation { get; set; } = ModifierOperation.Replace;

        public JsonElement? Value { get; set; }
    }
}
