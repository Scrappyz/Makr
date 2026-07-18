namespace Makr.Engine.Manifest.Models
{
    public class TemplateModifier
    {
        public string Target { get; set; } = string.Empty;
        
        public string Operation { get; set;  } = string.Empty;

        public object? Value { get; set; }
    }
}
