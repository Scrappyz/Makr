using Makr.Engine.Generation.Models;
using Makr.Engine.Shared.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Makr.Engine.Manifest.Converters
{
    public sealed class ModifierTargetPathConverter : JsonConverter<ModifierTargetPath>
    {
        public override ModifierTargetPath Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string? value = JsonSerializer.Deserialize<string>(
                ref reader,
                options);

            if (string.IsNullOrEmpty(value))
                return null;

            return ModifierTargetPath.FromString(value);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ModifierTargetPath? value,
            JsonSerializerOptions options)
        {
            // Serialize the parameter type.
            JsonSerializer.Serialize(writer, value, options);
        }
    }
}
