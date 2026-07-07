using System;
namespace Makr.Engine.Manifest.Models
{
    public class TemplateManifest
    {
        public int ManifestVersion { get; set; }

        public required TemplateMetadata Metadata { get; set; }

        public TemplateInitialization Initialization { get; set; }
    }
}
