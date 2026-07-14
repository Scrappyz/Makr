namespace Makr.Engine.Manifest.Models
{
    public class TemplateInterpolationTarget
    {
        public InterpolationDelimeter? Delimeter { get; set; }

        public List<string> Parameters { get; set; } = new List<string>();

        public PathSelect Contents { get; set; } = new PathSelect();

        public PathSelect Filenames { get; set; } = new PathSelect();
    }
}
