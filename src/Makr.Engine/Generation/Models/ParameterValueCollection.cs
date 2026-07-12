using Makr.Engine.Diagnostic.Codes;
using Makr.Engine.Diagnostic.Enums;
using Makr.Engine.Diagnostic.Models;
using Makr.Engine.Generation.Exceptions;
using Makr.Engine.Manifest.Exceptions;
using Makr.Engine.Manifest.Models;
using Makr.Engine.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Models
{
    public class ParameterValueCollection
    {
        public List<ParameterValue> Parameters { get; private set; } = new List<ParameterValue>();
        private Dictionary<string, ParameterValue> _parameterMap = new Dictionary<string, ParameterValue>();

        public static ParameterValueCollection FromList(List<ParameterValue> parameters)
        {
            var collection = new ParameterValueCollection();
            
            foreach (var parameter in parameters)
            {
                if (collection._parameterMap.ContainsKey(parameter.Key))
                    continue;

                collection.Parameters.Add(parameter);
                collection._parameterMap[parameter.Key] = parameter;
            }

            return collection;
        }

        public static ParameterValueCollection FromList(List<TemplateParameter> parameters)
        {
            var collection = new ParameterValueCollection();
            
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

        public void SetParameters(List<ParameterValue> parameters)
        {
            foreach (var parameter in parameters)
            {
                if (_parameterMap.ContainsKey(parameter.Key))
                    continue;

                Parameters.Add(parameter);
                _parameterMap[parameter.Key] = parameter;
            }
        }

        public bool SetParameter(string key, object? value)
        {
            if (!_parameterMap.ContainsKey(key))
            {
                return false;
            }

            return _parameterMap[key].SetValue(value);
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

        public void Validate(MakrDiagnosticCollection diagnostics, DiagnosticStage stage)
        {
            foreach (ParameterValue parameter in Parameters)
            {
                diagnostics.AddRange(parameter.Validate(stage));
            }
        }
    }
}
