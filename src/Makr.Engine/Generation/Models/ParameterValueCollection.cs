using Makr.Engine.Diagnostic.Codes;
using Makr.Engine.Diagnostic.Enums;
using Makr.Engine.Diagnostic.Interfaces;
using Makr.Engine.Diagnostic.Models;
using Makr.Engine.Generation.Exceptions;
using Makr.Engine.Manifest.Exceptions;
using Makr.Engine.Manifest.Models;
using Makr.Engine.Shared.Exceptions;
using Makr.Engine.Shared.Parameters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Models
{
    public class ParameterValueCollection
    {
        public List<ParameterValue> Parameters { get; private set; } = new List<ParameterValue>();
        private Dictionary<string, ParameterValue> _parameterMap = new Dictionary<string, ParameterValue>();

        private IDiagnosticWriter? _diagnostics;

        public ParameterValueCollection() { }

        public ParameterValueCollection(IDiagnosticWriter? diagnostics)
        {
            _diagnostics = diagnostics;
        }

        public static ParameterValueCollection FromList(List<ParameterValue> parameters, MakrDiagnosticCollection? diagnostics = null)
        {
            var collection = new ParameterValueCollection(diagnostics);
            
            foreach (var parameter in parameters)
            {
                if (collection._parameterMap.ContainsKey(parameter.Key))
                    continue;

                collection.Parameters.Add(parameter);
                collection._parameterMap[parameter.Key] = parameter;
            }

            return collection;
        }

        public static ParameterValueCollection FromList(List<TemplateParameter> parameters, MakrDiagnosticCollection? diagnostics = null)
        {
            var collection = new ParameterValueCollection(diagnostics);
            
            foreach (var parameter in parameters)
            {
                if (collection._parameterMap.ContainsKey(parameter.Key))
                    continue;

                ParameterValue value = new ParameterValue(
                    parameter.Key,
                    parameter.Type,
                    parameter.DefaultValue,
                    parameter.Required
                );

                collection.Parameters.Add(value);
                collection._parameterMap[parameter.Key] = value;
            }

            return collection;
        }

        public ParameterValue Get(int index)
        {
            return Parameters[index];
        }

        public ParameterValue GetByKey(string key)
        {
            return _parameterMap[key];
        }

        public object? GetValue(int index)
        {
            return Parameters[index].Value;
        }

        public object? GetValueByKey(string key)
        {
            return _parameterMap[key].Value;
        }

        public bool SetParameter(string key, object? value)
        {
            if (!_parameterMap.ContainsKey(key))
            {
                _diagnostics?.AddError(
                    MakrCode.ParameterNotFound,
                    $"The parameter `{key}` does not exist",
                    DiagnosticStage.Configuration,
                    DiagnosticLocationType.Code,
                    "MakrTemplate.SetParameter"
                );

                return false;
            }

            ParameterValue parameter = _parameterMap[key];
            ParameterType valueType = ParameterTypeResolver.GetTypeFromObject(value);
            if (parameter.Type != valueType)
            {
                _diagnostics?.AddError(
                    MakrCode.ParameterTypeMismatch,
                    $"The expected type for `{parameter.Key}` is `{ParameterTypeResolver.ToString(parameter.Type)}` but `{ParameterTypeResolver.ToString(valueType)}` was provided",
                    DiagnosticStage.Configuration
                );

                return false;
            }

            return _parameterMap[key].SetValue(value);
        }

        public void SetDiagnostic(MakrDiagnosticCollection diagnostics)
        {
            _diagnostics = diagnostics;
        }

        public bool AddParameter(ParameterValue parameter)
        {
            if (_parameterMap.ContainsKey(parameter.Key))
            {
                return false;
            }

            Parameters.Add(parameter);
            _parameterMap[parameter.Key] = parameter;
            return true;
        }

        public bool RemoveParameter(ParameterValue parameter)
        {
            if (!_parameterMap.ContainsKey(parameter.Key))
            {
                return false;
            }

            Parameters.Remove(parameter);
            _parameterMap.Remove(parameter.Key);
            return true;
        }

        public bool RemoveParameter(string key)
        {
            if (!_parameterMap.ContainsKey(key))
            {
                return false;
            }

            int index = Parameters.FindIndex(p => p.Key == key);

            if (index < 0)
                return false;

            Parameters.RemoveAt(index);
            _parameterMap.Remove(key);

            return true;
        }

        public bool ContainsParameter(ParameterValue parameter)
        {
            return ContainsParameter(parameter.Key);
        }

        public bool ContainsParameter(string key)
        {
            return _parameterMap.ContainsKey(key);
        }

        public List<ParameterValue> ToList()
        {
            return new List<ParameterValue>(Parameters);
        }

        public Dictionary<string, object?> ToDictionary()
        {
            return Parameters.ToDictionary(p => p.Key, p => p.Value);
        }

        public void Validate(DiagnosticStage stage)
        {
            foreach (ParameterValue parameter in Parameters)
            {
                _diagnostics?.AddRange(parameter.Validate(stage));
            }
        }
    }
}
