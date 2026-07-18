namespace Makr.Engine.Manifest.Models
{
    public class TemplateRule
    {
        public List<TemplateCondition> If { get; set; } = new List<TemplateCondition>();

        public List<TemplateModifier> Then { get; set; } = new List<TemplateModifier>();
    }
}
