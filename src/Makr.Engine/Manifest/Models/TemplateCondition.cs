using Makr.Engine.Manifest.Converters;
using Makr.Engine.Shared.Enums;
using Makr.Engine.Shared.Utilities;
using System.Text.Json.Serialization;
using System.Threading.Tasks.Dataflow;

namespace Makr.Engine.Manifest.Models
{
    public class TemplateCondition
    {
        public string? Parameter { get; set; }

        [JsonConverter(typeof(ComparisonOperatorConverter))]
        public ComparisonOperator? Operator { get; set; }

        [JsonConverter(typeof(ManifestValueConverter))]
        public object? Value { get; set; }

        [JsonConverter(typeof(LogicalJoinOperatorConverter))]
        public LogicalJoinOperator? Join { get; set; }

        public List<TemplateCondition> Group { get; set; } = new List<TemplateCondition>();
    }
}
