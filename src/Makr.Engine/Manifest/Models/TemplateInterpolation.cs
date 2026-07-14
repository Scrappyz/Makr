namespace Makr.Engine.Manifest.Models
{
    public class TemplateInterpolation
    {
        public InterpolationDelimeter Delimeter { get; set; }

        public List<TemplateInterpolationTarget> Targets { get; set; } = new List<TemplateInterpolationTarget>();
    }
}
