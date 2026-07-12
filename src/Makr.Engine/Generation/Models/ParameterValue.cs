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
    }
}
