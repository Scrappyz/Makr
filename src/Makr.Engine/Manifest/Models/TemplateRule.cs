namespace Makr.Engine.Manifest.Models
{
    public class TemplateRule
    {
        public required TemplateCondition If { get; set; }

        public TemplateModifierGroup Then { get; set; }
    }
}
