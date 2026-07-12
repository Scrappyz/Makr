using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Diagnostic.Codes
{
    public sealed class MakrCode
    {
        public static string TemplateNotFound { get; } = "TEMPLATE_NOT_FOUND";
        public static string TemplateManifestNotFound { get; } = "TEMPLATE_MANIFEST_NOT_FOUND";
        public static string TemplateManifestParsingFailed { get; } = "TEMPLATE_MANIFEST_PARSING_FAILED";
        public static string MissingRequiredField { get; } = "MISSING_REQUIRED_FIELD";
        public static string ParameterNotFound { get; } = "PARAMETER_NOT_FOUND";
        public static string MissingRequiredParameter { get; } = "MISSING_REQUIRED_PARAMETER";
        public static string ParameterTypeMismatch { get; } = "PARAMETER_TYPE_MISMATCH";
        public static string DuplicateParameterKey { get; } = "DUPLICATE_PARAMETER_KEY";
        public static string OutputDirectoryNotEmpty { get; } = "OUTPUT_DIRECTORY_NOT_EMPTY";
    }
}
