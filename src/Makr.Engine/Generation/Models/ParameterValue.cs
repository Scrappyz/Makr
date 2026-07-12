using Makr.Engine.Diagnostic.Codes;
using Makr.Engine.Diagnostic.Enums;
using Makr.Engine.Diagnostic.Models;
using Makr.Engine.Shared.Parameters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Models
{
    public sealed class ParameterValue
    {
        private object? _value;
        private object? _defaultValue;

        public string Key { get; }

        public ParameterType Type { get; }

        public object? Value => IsAssigned ? _value : _defaultValue;

        public bool IsAssigned { get; private set; }

        public bool IsRequired { get; }

        public ParameterValue(
            string key,
            ParameterType type,
            object? defaultValue,
            bool required)
        {
            Key = key;
            Type = type;
            _defaultValue = defaultValue;
            IsRequired = required;
        }

        public bool SetValue(object? value)
        {
            if (ParameterTypeResolver.GetTypeFromObject(value) != Type)
                return false;

            _value = value;
            IsAssigned = true;

            return true;
        }

        public bool SetDefaultValue(object? value)
        {
            if (ParameterTypeResolver.GetTypeFromObject(value) != Type)
                return false;

            _defaultValue = value;
            return true;
        }

        public void Reset()
        {
            _value = null;
            IsAssigned = false;
        }

        public List<MakrDiagnostic> Validate(DiagnosticStage stage)
        {
            List<MakrDiagnostic> diagnostics = new List<MakrDiagnostic>();

            if (!IsAssigned && IsRequired)
            {
                diagnostics.Add(new MakrDiagnostic(
                    MakrCode.MissingRequiredParameter,
                    stage,
                    DiagnosticSeverity.Error,
                    $"The required parameter `{Key}` was not supplied a value",
                    null
                ));
            }

            return diagnostics;
        }
    }
}
