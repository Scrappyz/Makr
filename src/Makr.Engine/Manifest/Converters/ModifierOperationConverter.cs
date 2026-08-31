using Makr.Engine.Generation.Enums;
using Makr.Engine.Generation.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Makr.Engine.Manifest.Converters
{
    public sealed class ModifierOperationConverter : JsonConverter<ModifierOperation>
    {
        public override ModifierOperation Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string? value = JsonSerializer.Deserialize<string>(
                ref reader,
                options);

            value = value?.Trim().ToLower();

            if (value == "add")
                return ModifierOperation.Add;

            if (value == "remove")
                return ModifierOperation.Remove;

            return ModifierOperation.Replace; // Default
        }

        public override void Write(
            Utf8JsonWriter writer,
            ModifierOperation value,
            JsonSerializerOptions options)
        {
            // Serialize the parameter type.
            JsonSerializer.Serialize(writer, value, options);
        }
    }
}
