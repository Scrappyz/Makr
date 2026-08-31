using Makr.Engine.Generation.Helpers;
using Makr.Engine.Generation.Pipeline;
using Makr.Engine.Manifest.Models;
using Makr.Engine.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Test.Generation.Helpers
{
    public class ConditionEvaluatorTest
    {
        private ConditionEvaluator _conditionEvaluator = new ConditionEvaluator();

        #region EvaluateCondition - Single Condition

        [Fact]
        public void EvaluateSingleCondition_ParameterIsNull_ReturnsFalse()
        {
            // Arrange
            var condition = new TemplateCondition
            {
                Parameter = null,
                Operator = ComparisonOperator.Equal,
                Value = "test"
            };

            var parameters = new Dictionary<string, object?>
            {
                ["value"] = "test"
            };

            // Act
            bool result = _conditionEvaluator.EvaluateSingle(condition, parameters);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void EvaluateSingleCondition_ParameterDoesNotExist_ReturnsFalse()
        {
            // Arrange
            var condition = new TemplateCondition
            {
                Parameter = "missing",
                Operator = ComparisonOperator.Equal,
                Value = "test"
            };

            var parameters = new Dictionary<string, object?>
            {
                ["existing"] = "test"
            };

            // Act
            bool result = _conditionEvaluator.EvaluateSingle(condition, parameters);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void EvaluateSingleCondition_EqualOperator_EqualValues_ReturnsTrue()
        {
            // Arrange
            var condition = new TemplateCondition
            {
                Parameter = "language",
                Operator = ComparisonOperator.Equal,
                Value = "csharp"
            };

            var parameters = new Dictionary<string, object?>
            {
                ["language"] = "csharp"
            };

            // Act
            bool result = _conditionEvaluator.EvaluateSingle(condition, parameters);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void EvaluateSingleCondition_EqualOperator_DifferentValues_ReturnsFalse()
        {
            // Arrange
            var condition = new TemplateCondition
            {
                Parameter = "language",
                Operator = ComparisonOperator.Equal,
                Value = "csharp"
            };

            var parameters = new Dictionary<string, object?>
            {
                ["language"] = "java"
            };

            // Act
            bool result = _conditionEvaluator.EvaluateSingle(condition, parameters);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void EvaluateSingleCondition_NotEqualOperator_DifferentValues_ReturnsTrue()
        {
            // Arrange
            var condition = new TemplateCondition
            {
                Parameter = "language",
                Operator = ComparisonOperator.NotEqual,
                Value = "csharp"
            };

            var parameters = new Dictionary<string, object?>
            {
                ["language"] = "java"
            };

            // Act
            bool result = _conditionEvaluator.EvaluateSingle(condition, parameters);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void EvaluateSingleCondition_NotEqualOperator_EqualValues_ReturnsFalse()
        {
            // Arrange
            var condition = new TemplateCondition
            {
                Parameter = "language",
                Operator = ComparisonOperator.NotEqual,
                Value = "csharp"
            };

            var parameters = new Dictionary<string, object?>
            {
                ["language"] = "csharp"
            };

            // Act
            bool result = _conditionEvaluator.EvaluateSingle(condition, parameters);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void EvaluateSingleCondition_DifferentParameterTypes_ReturnsFalse()
        {
            // Arrange
            var condition = new TemplateCondition
            {
                Parameter = "value",
                Operator = ComparisonOperator.Equal,
                Value = 10
            };

            var parameters = new Dictionary<string, object?>
            {
                ["value"] = "10"
            };

            // Act
            bool result = _conditionEvaluator.EvaluateSingle(condition, parameters);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void EvaluateSingleCondition_SameNumericTypeAndEqualValue_ReturnsTrue()
        {
            // Arrange
            var condition = new TemplateCondition
            {
                Parameter = "count",
                Operator = ComparisonOperator.Equal,
                Value = 10
            };

            var parameters = new Dictionary<string, object?>
            {
                ["count"] = 10
            };

            // Act
            bool result = _conditionEvaluator.EvaluateSingle(condition, parameters);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void EvaluateSingleCondition_DifferentNumericTypes_ReturnsFalse()
        {
            // Arrange
            var condition = new TemplateCondition
            {
                Parameter = "count",
                Operator = ComparisonOperator.Equal,
                Value = 10
            };

            var parameters = new Dictionary<string, object?>
            {
                ["count"] = 10f
            };

            // Act
            bool result = _conditionEvaluator.EvaluateSingle(condition, parameters);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void EvaluateSingleCondition_OperatorIsNull_ReturnsFalse()
        {
            // Arrange
            var condition = new TemplateCondition
            {
                Parameter = "language",
                Operator = null,
                Value = "csharp"
            };

            var parameters = new Dictionary<string, object?>
            {
                ["language"] = "csharp"
            };

            // Act
            bool result = _conditionEvaluator.EvaluateSingle(condition, parameters);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region EvaluateCondition - Basic

        [Fact]
        public void EvaluateCondition_EmptyConditionList_ReturnsFalse()
        {
            // Arrange
            var conditions = new List<TemplateCondition>();
            var parameters = new Dictionary<string, object?>();

            // Act
            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void EvaluateCondition_SingleTrueCondition_ReturnsTrue()
        {
            // Arrange
            var conditions = new List<TemplateCondition>
        {
            Condition("language", ComparisonOperator.Equal, "csharp")
        };

            var parameters = new Dictionary<string, object?>
            {
                ["language"] = "csharp"
            };

            // Act
            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void EvaluateCondition_SingleFalseCondition_ReturnsFalse()
        {
            // Arrange
            var conditions = new List<TemplateCondition>
        {
            Condition("language", ComparisonOperator.Equal, "csharp")
        };

            var parameters = new Dictionary<string, object?>
            {
                ["language"] = "java"
            };

            // Act
            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region EvaluateCondition - AND

        [Fact]
        public void EvaluateCondition_AllAndConditionsTrue_ReturnsTrue()
        {
            // A AND B
            var conditions = new List<TemplateCondition>
        {
            Condition("A", ComparisonOperator.Equal, true),
            Condition(
                "B",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.And)
        };

            var parameters = new Dictionary<string, object?>
            {
                ["A"] = true,
                ["B"] = true
            };

            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            Assert.True(result);
        }

        [Fact]
        public void EvaluateCondition_AndConditionIsFalse_ReturnsFalse()
        {
            // A AND B
            var conditions = new List<TemplateCondition>
        {
            Condition("A", ComparisonOperator.Equal, true),
            Condition(
                "B",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.And)
        };

            var parameters = new Dictionary<string, object?>
            {
                ["A"] = true,
                ["B"] = false
            };

            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            Assert.False(result);
        }

        [Fact]
        public void EvaluateCondition_FirstAndConditionFalse_ReturnsFalse()
        {
            // A AND B
            var conditions = new List<TemplateCondition>
        {
            Condition("A", ComparisonOperator.Equal, true),
            Condition(
                "B",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.And)
        };

            var parameters = new Dictionary<string, object?>
            {
                ["A"] = false,
                ["B"] = true
            };

            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            Assert.False(result);
        }

        #endregion

        #region EvaluateCondition - OR

        [Fact]
        public void EvaluateCondition_FirstOrConditionTrue_ReturnsTrue()
        {
            // A OR B
            var conditions = new List<TemplateCondition>
        {
            Condition("A", ComparisonOperator.Equal, true),
            Condition(
                "B",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.Or)
        };

            var parameters = new Dictionary<string, object?>
            {
                ["A"] = true,
                ["B"] = false
            };

            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            Assert.True(result);
        }

        [Fact]
        public void EvaluateCondition_SecondOrConditionTrue_ReturnsTrue()
        {
            // A OR B
            var conditions = new List<TemplateCondition>
        {
            Condition("A", ComparisonOperator.Equal, true),
            Condition(
                "B",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.Or)
        };

            var parameters = new Dictionary<string, object?>
            {
                ["A"] = false,
                ["B"] = true
            };

            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            Assert.True(result);
        }

        [Fact]
        public void EvaluateCondition_AllOrConditionsFalse_ReturnsFalse()
        {
            // A OR B
            var conditions = new List<TemplateCondition>
        {
            Condition("A", ComparisonOperator.Equal, true),
            Condition(
                "B",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.Or)
        };

            var parameters = new Dictionary<string, object?>
            {
                ["A"] = false,
                ["B"] = false
            };

            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            Assert.False(result);
        }

        #endregion

        #region EvaluateCondition - Precedence

        [Fact]
        public void EvaluateCondition_AndOrAnd_FirstAndGroupFalseSecondTrue_ReturnsTrue()
        {
            // A AND B OR C AND D
            //
            // Expected:
            // (A AND B) OR (C AND D)
            //
            // (true AND false) OR (true AND true)
            // false OR true
            // true

            var conditions = new List<TemplateCondition>
        {
            Condition("A", ComparisonOperator.Equal, true),

            Condition(
                "B",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.And),

            Condition(
                "C",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.Or),

            Condition(
                "D",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.And)
        };

            var parameters = new Dictionary<string, object?>
            {
                ["A"] = true,
                ["B"] = false,
                ["C"] = true,
                ["D"] = true
            };

            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            Assert.True(result);
        }

        [Fact]
        public void EvaluateCondition_AndOrAnd_FirstAndGroupTrue_ReturnsTrue()
        {
            // (A AND B) OR (C AND D)
            //
            // (true AND true) OR (...)
            // true

            var conditions = new List<TemplateCondition>
        {
            Condition("A", ComparisonOperator.Equal, true),

            Condition(
                "B",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.And),

            Condition(
                "C",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.Or),

            Condition(
                "D",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.And)
        };

            var parameters = new Dictionary<string, object?>
            {
                ["A"] = true,
                ["B"] = true,
                ["C"] = false,
                ["D"] = false
            };

            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            Assert.True(result);
        }

        [Fact]
        public void EvaluateCondition_AndOrAnd_BothAndGroupsFalse_ReturnsFalse()
        {
            // (A AND B) OR (C AND D)
            //
            // (true AND false) OR (true AND false)
            // false OR false
            // false

            var conditions = new List<TemplateCondition>
        {
            Condition("A", ComparisonOperator.Equal, true),

            Condition(
                "B",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.And),

            Condition(
                "C",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.Or),

            Condition(
                "D",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.And)
        };

            var parameters = new Dictionary<string, object?>
            {
                ["A"] = true,
                ["B"] = false,
                ["C"] = true,
                ["D"] = false
            };

            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            Assert.False(result);
        }

        [Fact]
        public void EvaluateCondition_OrAnd_AndHasPrecedence_ReturnsTrue()
        {
            // A OR B AND C
            //
            // Expected:
            // A OR (B AND C)
            //
            // true OR (false AND false)
            // true

            var conditions = new List<TemplateCondition>
        {
            Condition("A", ComparisonOperator.Equal, true),

            Condition(
                "B",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.Or),

            Condition(
                "C",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.And)
        };

            var parameters = new Dictionary<string, object?>
            {
                ["A"] = true,
                ["B"] = false,
                ["C"] = false
            };

            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            Assert.True(result);
        }

        [Fact]
        public void EvaluateCondition_OrAnd_FirstFalseAndGroupFalse_ReturnsFalse()
        {
            // A OR (B AND C)
            //
            // false OR (true AND false)
            // false

            var conditions = new List<TemplateCondition>
        {
            Condition("A", ComparisonOperator.Equal, true),

            Condition(
                "B",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.Or),

            Condition(
                "C",
                ComparisonOperator.Equal,
                true,
                LogicalJoinOperator.And)
        };

            var parameters = new Dictionary<string, object?>
            {
                ["A"] = false,
                ["B"] = true,
                ["C"] = false
            };

            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            Assert.False(result);
        }

        #endregion

        #region EvaluateCondition - Explicit Groups

        [Fact]
        public void EvaluateCondition_AndWithNestedOrGroup_ReturnsTrue()
        {
            // A AND (B OR C)
            //
            // true AND (false OR true)
            // true AND true
            // true

            var nestedGroup = new TemplateCondition
            {
                Join = LogicalJoinOperator.And,
                Group =
                [
                    Condition("B", ComparisonOperator.Equal, true),

                Condition(
                    "C",
                    ComparisonOperator.Equal,
                    true,
                    LogicalJoinOperator.Or)
                ]
            };

            var conditions = new List<TemplateCondition>
        {
            Condition("A", ComparisonOperator.Equal, true),
            nestedGroup
        };

            var parameters = new Dictionary<string, object?>
            {
                ["A"] = true,
                ["B"] = false,
                ["C"] = true
            };

            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            Assert.True(result);
        }

        [Fact]
        public void EvaluateCondition_AndWithNestedOrGroup_OuterConditionFalse_ReturnsFalse()
        {
            // A AND (B OR C)
            //
            // false AND (false OR true)
            // false

            var nestedGroup = new TemplateCondition
            {
                Join = LogicalJoinOperator.And,
                Group =
                [
                    Condition("B", ComparisonOperator.Equal, true),

                Condition(
                    "C",
                    ComparisonOperator.Equal,
                    true,
                    LogicalJoinOperator.Or)
                ]
            };

            var conditions = new List<TemplateCondition>
        {
            Condition("A", ComparisonOperator.Equal, true),
            nestedGroup
        };

            var parameters = new Dictionary<string, object?>
            {
                ["A"] = false,
                ["B"] = false,
                ["C"] = true
            };

            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            Assert.False(result);
        }

        [Fact]
        public void EvaluateCondition_AndWithNestedOrGroup_InnerGroupFalse_ReturnsFalse()
        {
            // A AND (B OR C)
            //
            // true AND (false OR false)
            // false

            var nestedGroup = new TemplateCondition
            {
                Join = LogicalJoinOperator.And,
                Group =
                [
                    Condition("B", ComparisonOperator.Equal, true),

                Condition(
                    "C",
                    ComparisonOperator.Equal,
                    true,
                    LogicalJoinOperator.Or)
                ]
            };

            var conditions = new List<TemplateCondition>
        {
            Condition("A", ComparisonOperator.Equal, true),
            nestedGroup
        };

            var parameters = new Dictionary<string, object?>
            {
                ["A"] = true,
                ["B"] = false,
                ["C"] = false
            };

            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            Assert.False(result);
        }

        [Fact]
        public void EvaluateCondition_NestedAndGroupInsideOrGroup_ReturnsTrue()
        {
            // A OR (B AND C)
            //
            // false OR (true AND true)
            // true

            var nestedGroup = new TemplateCondition
            {
                Join = LogicalJoinOperator.Or,
                Group =
                [
                    Condition("B", ComparisonOperator.Equal, true),

                Condition(
                    "C",
                    ComparisonOperator.Equal,
                    true,
                    LogicalJoinOperator.And)
                ]
            };

            var conditions = new List<TemplateCondition>
        {
            Condition("A", ComparisonOperator.Equal, true),
            nestedGroup
        };

            var parameters = new Dictionary<string, object?>
            {
                ["A"] = false,
                ["B"] = true,
                ["C"] = true
            };

            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            Assert.True(result);
        }

        [Fact]
        public void EvaluateCondition_MultipleNestedGroups_ReturnsExpectedResult()
        {
            // (A OR B) AND (C OR D)
            //
            // (false OR true) AND (false OR true)
            // true AND true
            // true

            var firstGroup = new TemplateCondition
            {
                Group =
                [
                    Condition("A", ComparisonOperator.Equal, true),

                Condition(
                    "B",
                    ComparisonOperator.Equal,
                    true,
                    LogicalJoinOperator.Or)
                ]
            };

            var secondGroup = new TemplateCondition
            {
                Join = LogicalJoinOperator.And,
                Group =
                [
                    Condition("C", ComparisonOperator.Equal, true),

                Condition(
                    "D",
                    ComparisonOperator.Equal,
                    true,
                    LogicalJoinOperator.Or)
                ]
            };

            var conditions = new List<TemplateCondition>
        {
            firstGroup,
            secondGroup
        };

            var parameters = new Dictionary<string, object?>
            {
                ["A"] = false,
                ["B"] = true,
                ["C"] = false,
                ["D"] = true
            };

            bool result = _conditionEvaluator.Evaluate(conditions, parameters);

            Assert.True(result);
        }

        #endregion

        #region Helpers

        private static TemplateCondition Condition(
            string parameter,
            ComparisonOperator comparisonOperator,
            object? value,
            LogicalJoinOperator? join = null)
        {
            return new TemplateCondition
            {
                Parameter = parameter,
                Operator = comparisonOperator,
                Value = value,
                Join = join
            };
        }

        #endregion
    }
}
