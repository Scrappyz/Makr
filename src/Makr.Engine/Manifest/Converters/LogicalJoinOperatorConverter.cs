using Makr.Engine.Shared.Enums;
using Makr.Engine.Shared.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Makr.Engine.Manifest.Converters
{
    public sealed class LogicalJoinOperatorConverter : JsonConverter<LogicalJoinOperator?>
    {
        public override LogicalJoinOperator? Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string value = JsonSerializer.Deserialize<string>(
                ref reader,
                options).Trim().ToUpper();

            LogicalJoinOperator? joinOperator = OperatorUtils.ToLogicalJoinOperator(value);

            return joinOperator;
        }

        public override void Write(
            Utf8JsonWriter writer,
            LogicalJoinOperator? value,
            JsonSerializerOptions options)
        {
            // Serialize the parameter type.
            JsonSerializer.Serialize(writer, OperatorUtils.ToString(value), options);
        }
    }
}
