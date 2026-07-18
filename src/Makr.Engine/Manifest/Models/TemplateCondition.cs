using Makr.Engine.Shared.Enums;
using Makr.Engine.Shared.Utilities;
using System.Threading.Tasks.Dataflow;

namespace Makr.Engine.Manifest.Models
{
    public class TemplateCondition
    {
        public string? Parameter { get; set; }

        public ComparisonOperator? Operator { get; set; }

        public object? Value { get; set; }

        public string? Join { get; set; }

        public List<TemplateCondition> Group { get; set; } = new List<TemplateCondition>();
    }
}
