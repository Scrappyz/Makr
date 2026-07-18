using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Makr.Engine.Shared.Utilities
{
    public static class ObjectComparer
    {
        public static new bool Equals(object? left, object? right)
        {
            if (ReferenceEquals(left, right))
            {
                return true;
            }

            if (left is null || right is null)
            {
                return false;
            }

            if (IsNumber(left) && IsNumber(right))
            {
                return CompareNumbers(left, right) == 0;
            }

            return (left, right) switch
            {
                (string leftString, string rightString) =>
                    string.Equals(
                        leftString,
                        rightString,
                        StringComparison.Ordinal),

                (bool leftBoolean, bool rightBoolean) =>
                    leftBoolean == rightBoolean,

                _ => false
            };
        }

        public static bool NotEquals(object? left, object? right)
        {
            return !Equals(left, right);
        }

        public static bool LessThan(object? left, object? right)
        {
            return Compare(left, right) < 0;
        }

        public static bool GreaterThan(object? left, object? right)
        {
            return Compare(left, right) > 0;
        }

        public static bool LessThanOrEqual(object? left, object? right)
        {
            return Compare(left, right) <= 0;
        }

        public static bool GreaterThanOrEqual(object? left, object? right)
        {
            return Compare(left, right) >= 0;
        }

        private static int Compare(object? left, object? right)
        {
            if (left is null || right is null)
            {
                throw new InvalidOperationException(
                    "Null values cannot be used with ordering operators.");
            }

            if (IsNumber(left) && IsNumber(right))
            {
                return CompareNumbers(left, right);
            }

            if (left is string leftString &&
                right is string rightString)
            {
                return string.Compare(
                    leftString,
                    rightString,
                    StringComparison.Ordinal);
            }

            if (left is bool || right is bool)
            {
                throw new InvalidOperationException(
                    "Boolean values only support equality comparisons.");
            }

            throw new InvalidOperationException(
                $"Values of type '{left.GetType().Name}' and " +
                $"'{right.GetType().Name}' cannot be ordered.");
        }

        private static int CompareNumbers(object left, object right)
        {
            if (IsFloatingPoint(left) || IsFloatingPoint(right))
            {
                double dLeftNumber = Convert.ToDouble(
                    left,
                    CultureInfo.InvariantCulture);

                double dRightNumber = Convert.ToDouble(
                    right,
                    CultureInfo.InvariantCulture);

                EnsureFinite(dLeftNumber);
                EnsureFinite(dRightNumber);

                return dLeftNumber.CompareTo(dRightNumber);
            }

            decimal leftNumber = Convert.ToDecimal(
                left,
                CultureInfo.InvariantCulture);

            decimal rightNumber = Convert.ToDecimal(
                right,
                CultureInfo.InvariantCulture);

            return leftNumber.CompareTo(rightNumber);
        }

        private static bool IsNumber(object value)
        {
            return value is
                byte or sbyte or
                short or ushort or
                int or uint or
                long or ulong or
                float or double or
                decimal;
        }

        private static bool IsFloatingPoint(object value)
        {
            return value is float or double;
        }

        private static void EnsureFinite(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                throw new InvalidOperationException(
                    "NaN and infinity cannot be compared.");
            }
        }
    }
}
