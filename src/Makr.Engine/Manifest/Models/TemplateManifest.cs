using Makr.Engine.Manifest.Converters;
using System;
using System.Text.Json.Serialization;
namespace Makr.Engine.Manifest.Models
{
    public class TemplateManifest
    {
        public int ManifestVersion { get; set; }

        public required TemplateMetadata Metadata { get; set; }

        [JsonConverter(typeof(TemplateParameterCollectionConverter))]
        public TemplateParameterCollection Parameters { get; set; } = new TemplateParameterCollection();

        public TemplateGeneration Generation { get; set; }
    }
}
