using Makr.Engine.Shared.Parameters;
using Makr.Engine.Shared.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Makr.Engine.Manifest.Converters
{
    public sealed class ManifestValueConverter : JsonConverter<object?>
    {
        public override object? Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            JsonElement value = JsonSerializer.Deserialize<JsonElement>(
                ref reader,
                options);

            object? result = JsonUtils.UnwrapJsonElement(value);

            return result;
        }

        public override void Write(
            Utf8JsonWriter writer,
            object? value,
            JsonSerializerOptions options)
        {
            // Serialize the parameter type.
            JsonSerializer.Serialize(writer, value, options);
        }
    }
}
