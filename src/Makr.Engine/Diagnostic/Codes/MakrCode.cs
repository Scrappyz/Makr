using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Diagnostic.Codes
{
    public static class MakrCode
    {
        public const string TemplateNotFound = "TEMPLATE_NOT_FOUND";
        public const string TemplateManifestNotFound = "TEMPLATE_MANIFEST_NOT_FOUND";
        public const string TemplateManifestParsingFailed = "TEMPLATE_MANIFEST_PARSING_FAILED";
        public const string MissingRequiredField = "MISSING_REQUIRED_FIELD";
        public const string ParameterNotFound = "PARAMETER_NOT_FOUND";
        public const string MissingRequiredParameter = "MISSING_REQUIRED_PARAMETER";
        public const string ParameterTypeMismatch = "PARAMETER_TYPE_MISMATCH";
        public const string DuplicateParameterKey = "DUPLICATE_PARAMETER_KEY";
        public const string OutputDirectoryNotEmpty = "OUTPUT_DIRECTORY_NOT_EMPTY";
        public const string MissingConditionalJoin = "MISSING_CONDITIONAL_JOIN";
    }
}
