using Makr.Engine.Manifest.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Makr.Engine.Manifest.Converters
{
    public sealed class TemplateParameterCollectionConverter : JsonConverter<TemplateParameterCollection>
    {
        public override TemplateParameterCollection Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            // Deserialize the JSON array into a List first.
            var parameters = JsonSerializer.Deserialize<List<TemplateParameter>>(
                ref reader,
                options);

            // Construct collection.
            return TemplateParameterCollection.FromList(parameters);
        }

        public override void Write(
            Utf8JsonWriter writer,
            TemplateParameterCollection value,
            JsonSerializerOptions options)
        {
            // Serialize the underlying list.
            JsonSerializer.Serialize(writer, value.ToList(), options);
        }
    }
}
