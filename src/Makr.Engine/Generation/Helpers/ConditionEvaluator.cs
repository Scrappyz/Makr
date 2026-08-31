using Makr.Engine.Diagnostic.Interfaces;
using Makr.Engine.Manifest.Models;
using Makr.Engine.Shared.Enums;
using Makr.Engine.Shared.Parameters;
using Makr.Engine.Shared.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Helpers
{
    public sealed class ConditionEvaluator
    {
        private IDiagnosticWriter? _diagnostics;

        public ConditionEvaluator() { }

        public ConditionEvaluator(IDiagnosticWriter? diagnostics)
        {
            _diagnostics = diagnostics;
        }

        public bool Evaluate(List<TemplateCondition> conditions, Dictionary<string, object?> parameters)
        {
            bool finalResult = false;
            for (int i = 0; i < conditions.Count; i++)
            {
                var condition = conditions[i];

                if (i > 0 && condition.Join == LogicalJoinOperator.And && !finalResult)
                    continue;

                bool result = condition.Group.Count > 0 ? Evaluate(condition.Group, parameters) : EvaluateSingle(condition, parameters);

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

        public bool EvaluateSingle(TemplateCondition condition, Dictionary<string, object?> parameters)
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
    }
}
