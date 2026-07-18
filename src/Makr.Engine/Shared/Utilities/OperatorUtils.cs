using Makr.Engine.Manifest.Constants;
using Makr.Engine.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Shared.Utilities
{
    public static class OperatorUtils
    {
        public static ComparisonOperator? ToComparisonOperator(string value)
        {
            if (value == LogicalOperator.Equals)
            {
                return ComparisonOperator.Equal;
            }
            else if (value == LogicalOperator.NotEquals)
            {
                return ComparisonOperator.NotEqual;
            }
            else if (value == LogicalOperator.LessThan)
            {
                return ComparisonOperator.LessThan;
            }
            else if (value == LogicalOperator.GreaterThan)
            {
                return ComparisonOperator.GreaterThan;
            }
            else if (value == LogicalOperator.LessThanOrEqual)
            {
                return ComparisonOperator.LessThanOrEqual;
            }
            else if (value == LogicalOperator.GreaterThanOrEqual)
            {
                return ComparisonOperator.GreaterThanOrEqual;
            }

            return null;
        }

        public static LogicalJoinOperator? ToLogicalJoinOperator(string value)
        {
            if (value == LogicalOperator.And)
            {
                return LogicalJoinOperator.And;
            }
            else if (value == LogicalOperator.Or)
            {
                return LogicalJoinOperator.Or;
            }

            return null;
        }

        public static string ToString(ComparisonOperator? op)
        {
            switch (op)
            {
                case ComparisonOperator.Equal:
                    return LogicalOperator.Equals;
                case ComparisonOperator.NotEqual:
                    return LogicalOperator.NotEquals;
                case ComparisonOperator.LessThan:
                    return LogicalOperator.LessThan;
                case ComparisonOperator.GreaterThan:
                    return LogicalOperator.GreaterThan;
                case ComparisonOperator.LessThanOrEqual:
                    return LogicalOperator.LessThanOrEqual;
                case ComparisonOperator.GreaterThanOrEqual:
                    return LogicalOperator.GreaterThanOrEqual;
                default:
                    return string.Empty;
            }
        }
        
        public static string ToString(LogicalJoinOperator? op)
        {
            switch (op)
            {
                case LogicalJoinOperator.And:
                    return LogicalOperator.And;
                case LogicalJoinOperator.Or:
                    return LogicalOperator.Or;
                default:
                    return string.Empty;
            }
        }
    }
}
