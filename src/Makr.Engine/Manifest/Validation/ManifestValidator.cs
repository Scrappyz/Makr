using Makr.Engine.Manifest.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Manifest.Validation
{
    public sealed class ManifestValidator
    {
        public ValidationResult Validate(TemplateManifest manifest)
        {
            var result = new ValidationResult();
            List<ValidationError> errors = new List<ValidationError>();

            if (manifest.Initialization == null)
            {
                errors.Add(new ValidationError
                {
                    Code = ValidationCode.MissingRequiredField,
                    Message = "The 'initialization' field is required.",
                    Path = "$.initialization"
                });
            }

            errors.AddRange(ValidateMetadata(manifest));
            errors.AddRange(ValidateParameters(manifest));

            result = new ValidationResult(errors);
            return result;
        }

        public List<ValidationError> ValidateMetadata(TemplateManifest manifest)
        {
            var result = new List<ValidationError>();

            TemplateMetadata metadata = manifest.Metadata;

            if (metadata == null)
            {
                result.Add(new ValidationError
                {
                    Code = ValidationCode.MissingRequiredField,
                    Message = "The 'metadata' field is required.",
                    Path = "$.metadata"
                });
                return result;
            }

            if (string.IsNullOrWhiteSpace(metadata.Name))
            {
                result.Add(new ValidationError
                {
                    Code = ValidationCode.MissingRequiredField,
                    Message = "The 'name' field in metadata is required.",
                    Path = "$.metadata.name"
                });

                return result;
            }

            return result;
        }

        public List<ValidationError> ValidateParameters(TemplateManifest manifest)
        {
            List<ValidationError> errors = new List<ValidationError>();
            TemplateInitialization initialization = manifest.Initialization;

            if (initialization == null)
            {
                errors.Add(new ValidationError
                {
                    Code = ValidationCode.MissingRequiredField,
                    Message = "The 'initialization' field is required.",
                    Path = "$.initialization"
                });
                return errors;
            }

            TemplateParameterCollection parameters = initialization.Parameters;

            for(int i = 0; i < parameters.Parameters.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(parameters.Parameters[i].Key))
                {
                    errors.Add(new ValidationError
                    {
                        Code = ValidationCode.MissingRequiredField,
                        Message = $"The 'key' field in parameter at index {i} is required.",
                        Path = $"$.initialization.parameters[{i}].key"
                    });
                }

                if (parameters.Parameters[i].Type == null)
                {
                    errors.Add(new ValidationError
                    {
                        Code = ValidationCode.MissingRequiredField,
                        Message = $"The 'type' field in parameter at index {i} is required.",
                        Path = $"$.initialization.parameters[{i}].type"
                    });
                }
            }

            return errors;
        }
    }
}
