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
        private Dictionary<string, int> _parameterMap = new Dictionary<string, int>();

        public static ParameterValueCollection FromList(List<ParameterValue> parameters)
        {
            var collection = new ParameterValueCollection();
            collection.Parameters = parameters;

            List<string> duplicates = new List<string>();
            for (int i = 0; i < parameters.Count; i++)
            {
                var parameter = parameters[i];

                if (collection._parameterMap.ContainsKey(parameter.Key))
                {
                    duplicates.Add(parameter.Key);
                }

                collection._parameterMap[parameter.Key] = i;
            }

            if (duplicates.Count > 0)
            {
                throw new DuplicateParameterException(duplicates);
            }

            return collection;
        }

        public static ParameterValueCollection FromList(List<TemplateParameter> parameters)
        {
            var collection = new ParameterValueCollection();
            collection.Parameters = parameters.Select(p => new ParameterValue()
            {
                Key = p.Key,
                Value = p.DefaultValue
            }).ToList();

            List<string> duplicates = new List<string>();
            for (int i = 0; i < parameters.Count; i++)
            {
                var parameter = parameters[i];

                if (collection._parameterMap.ContainsKey(parameter.Key))
                {
                    duplicates.Add(parameter.Key);
                }

                collection._parameterMap[parameter.Key] = i;
            }

            if (duplicates.Count > 0)
            {
                throw new DuplicateParameterException(duplicates);
            }

            return collection;
        }

        public void SetParameters(List<ParameterValue> parameters)
        {
            Parameters = parameters;
            _parameterMap.Clear();

            List<string> duplicates = new List<string>();
            for (int i = 0; i < Parameters.Count; i++)
            {
                if (_parameterMap.ContainsKey(Parameters[i].Key))
                {
                    duplicates.Add(Parameters[i].Key);
                }

                _parameterMap[Parameters[i].Key] = i;
            }

            if (duplicates.Count > 0)
            {
                throw new DuplicateParameterException(duplicates);
            }
        }

        public void SetParameter(string key, object? value)
        {
            if (!_parameterMap.ContainsKey(key))
            {
                throw new ParameterNotFoundException(key);
            }
            int index = _parameterMap[key];
            Parameters[index].Value = value;
        }

        public bool AddParameter(ParameterValue parameter)
        {
            if (_parameterMap.ContainsKey(parameter.Key))
            {
                return false;
            }

            Parameters.Add(parameter);
            _parameterMap[parameter.Key] = Parameters.Count - 1;
            return true;
        }

        public bool RemoveParameter(ParameterValue parameter)
        {
            if (!_parameterMap.ContainsKey(parameter.Key))
            {
                return false;
            }

            int index = _parameterMap[parameter.Key];
            Parameters.RemoveAt(index);
            _parameterMap.Remove(parameter.Key);
            return true;
        }

        public bool RemoveParameter(string key)
        {
            if (!_parameterMap.ContainsKey(key))
            {
                return false;
            }

            int index = _parameterMap[key];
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
    }
}
