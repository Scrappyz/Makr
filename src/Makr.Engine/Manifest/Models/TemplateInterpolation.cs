namespace Makr.Engine.Manifest.Models
{
    public class TemplateInterpolation
    {
        public string Prefix { get; set; }

        public string Suffix { get; set; }

        public TemplateInterpolationTarget Targets { get; set; }
    }
}
