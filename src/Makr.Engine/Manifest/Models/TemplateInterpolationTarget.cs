namespace Makr.Engine.Manifest.Models
{
    public class TemplateInterpolationTarget
    {
        public PathSelect Contents { get; set; } = new PathSelect();

        public PathSelect Filenames { get; set; } = new PathSelect();
    }
}
