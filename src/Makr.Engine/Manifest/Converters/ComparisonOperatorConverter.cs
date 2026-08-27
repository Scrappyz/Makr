using Makr.Engine.Manifest.Constants;
using Makr.Engine.Shared.Enums;
using Makr.Engine.Shared.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Makr.Engine.Manifest.Converters
{
    public sealed class ComparisonOperatorConverter : JsonConverter<ComparisonOperator?>
    {
        public override ComparisonOperator? Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string value = JsonSerializer.Deserialize<string>(
                ref reader,
                options).Trim().ToLower();

            ComparisonOperator? comparisonOperator = OperatorUtils.ToComparisonOperator(value);

            return comparisonOperator;
        }

        public override void Write(
            Utf8JsonWriter writer,
            ComparisonOperator? value,
            JsonSerializerOptions options)
        {
            // Serialize the parameter type.
            JsonSerializer.Serialize(writer, OperatorUtils.ToString(value), options);
        }
    }
}
