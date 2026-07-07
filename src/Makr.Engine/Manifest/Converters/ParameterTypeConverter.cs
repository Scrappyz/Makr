using Makr.Engine.Manifest.Models;
using Makr.Engine.Shared.Parameters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Makr.Engine.Manifest.Converters
{
    public sealed class ParameterTypeConverter : JsonConverter<ParameterType>
    {
        public override ParameterType Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string type = JsonSerializer.Deserialize<string>(
                ref reader,
                options);

            return ParameterTypeResolver.GetTypeFromString(type);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ParameterType value,
            JsonSerializerOptions options)
        {
            // Serialize the parameter type.
            JsonSerializer.Serialize(writer, ParameterTypeResolver.ToString(value), options);
        }
    }
}
