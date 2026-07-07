using Makr.Engine.Generation.Exceptions;
using Makr.Engine.Manifest.Exceptions;
using Makr.Engine.Shared.Exceptions;
using Makr.Engine.Shared.Parameters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Manifest.Models
{
    public class TemplateParameterCollection
    {
        public List<TemplateParameter> Parameters { get; private set; } = new List<TemplateParameter>();
        private Dictionary<string, int> _parameterMap = new Dictionary<string, int>();

        public static TemplateParameterCollection FromList(List<TemplateParameter> parameters)
        {
            var collection = new TemplateParameterCollection();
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

        public void SetParameters(List<TemplateParameter> parameters)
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

        public bool AddParameter(TemplateParameter parameter)
        {
            if (_parameterMap.ContainsKey(parameter.Key))
            {
                return false;
            }

            Parameters.Add(parameter);
            _parameterMap[parameter.Key] = Parameters.Count - 1;
            return true;
        }

        public bool RemoveParameter(TemplateParameter parameter)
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

        public TemplateParameter? GetParameter(string key)
        {
            if (!_parameterMap.ContainsKey(key))
            {
                return null;
            }
            int index = _parameterMap[key];
            return Parameters[index];
        }

        public bool ContainsParameter(TemplateParameter parameter)
        {
            return ContainsParameter(parameter.Key);
        }

        public bool ContainsParameter(string key)
        {
            return _parameterMap.ContainsKey(key);
        }

        public ParameterType GetParameterType(string key)
        {
            if (!_parameterMap.ContainsKey(key))
            {
                throw new ParameterNotFoundException(key);
            }
            int index = _parameterMap[key];
            return Parameters[index].Type;
        }

        public List<TemplateParameter> ToList()
        {
            return new List<TemplateParameter>(Parameters);
        }
    }
}
