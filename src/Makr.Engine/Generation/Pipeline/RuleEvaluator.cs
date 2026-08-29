using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Makr.Engine.Diagnostic.Codes;
using Makr.Engine.Diagnostic.Enums;
using Makr.Engine.Diagnostic.Interfaces;
using Makr.Engine.Generation.Models;
using Makr.Engine.Manifest.Models;
using Makr.Engine.Shared.Enums;
using Makr.Engine.Shared.Parameters;
using Makr.Engine.Shared.Utilities;

namespace Makr.Engine.Generation.Pipeline
{
    public sealed class RuleEvaluator
    {
        private List<TemplateRule> _rules = new List<TemplateRule>();

        private IDiagnosticWriter? _diagnostics;

        public RuleEvaluator(List<TemplateRule> rules)
        {
            _rules = rules;
        }

        public RuleEvaluator(List<TemplateRule> rules, IDiagnosticWriter? diagnostics)
        {
            _rules = rules;
            _diagnostics = diagnostics;
        }

        public bool Evaluate(Dictionary<string, object?> parameters)
        {
            foreach (var rule in _rules)
            {
                return EvaluateCondition(rule.If, parameters);
            }

            return false;
        }

        public static bool EvaluateCondition(List<TemplateCondition> conditions, Dictionary<string, object?> parameters)
        {
            bool finalResult = false;
            for (int i = 0; i < conditions.Count; i++)
            {
                var condition = conditions[i];
                bool result = condition.Group.Count > 0 ? EvaluateCondition(condition.Group, parameters) : EvaluateCondition(condition, parameters);

                if (i == 0)
                {
                    finalResult = result;
                    continue;
                }
                
                if (condition.Join == LogicalJoinOperator.And)
                {
                    if (!result)
                    {
                        finalResult = false;
                    }
                }
                else if (condition.Join == LogicalJoinOperator.Or)
                {
                    if (finalResult)
                    {
                        return true;
                    }
                    else
                    {
                        finalResult = result;
                    }
                }
                
            }

            return finalResult;
        }

        public static bool EvaluateCondition(TemplateCondition condition, Dictionary<string, object?> parameters)
        {
            if (condition.Parameter == null || !parameters.ContainsKey(condition.Parameter))
                return false;
            
            object? value = parameters[condition.Parameter];
            ParameterType parameterType1 = ParameterTypeResolver.GetTypeFromObject(condition.Value);
            ParameterType parameterType2 = ParameterTypeResolver.GetTypeFromObject(value);
            ComparisonOperator? comparisonOperator = condition.Operator;
            bool isSameType = parameterType1 == parameterType2;
            bool isBothNumeric = ParameterTypeResolver.IsNumeric(parameterType1) && ParameterTypeResolver.IsNumeric(parameterType2);

            if (!isSameType)
                return false;

            if (comparisonOperator == ComparisonOperator.Equal)
            {
                return ObjectComparer.Equals(condition.Value, value);
            }
            else if (comparisonOperator == ComparisonOperator.NotEqual)
            {
                return ObjectComparer.NotEquals(condition.Value, value);
            }
            
            // Support for more operators later

            return false;
        }

        public void SetRules(List<TemplateRule> rules)
        {
            if (_rules == rules) 
                return;

            _rules = rules;
        }

    }
}
