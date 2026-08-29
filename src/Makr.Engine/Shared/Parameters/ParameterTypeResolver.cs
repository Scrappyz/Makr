using Makr.Engine.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Makr.Engine.Shared.Parameters
{
    public class ParameterTypeResolver
    {
        public static ParameterType GetTypeFromString(string type)
        {
            type = type.Trim().ToLower();
            if (type.StartsWith("int"))
            {
                return ParameterType.Integer;
            }
            else if (type.StartsWith("float"))
            {
                return ParameterType.Float;
            }
            else if (type.StartsWith("double"))
            {
                return ParameterType.Double;
            }
            else if (type.StartsWith("decimal"))
            {
                return ParameterType.Decimal;
            }
            else if (type.StartsWith("str"))
            {
                return ParameterType.String;
            }
            else if (type.StartsWith("bool"))
            {
                return ParameterType.Boolean;
            }
            else if (type.StartsWith("datetime"))
            {
                return ParameterType.Datetime;
            }
            else if (type.StartsWith("date"))
            {
                return ParameterType.Date;
            }
            else if (type == null)
            {
                return ParameterType.Null;
            }
            else
            {
                throw new UnknownParameterTypeException(type, null);
            }
        }

        public static ParameterType GetTypeFromJson(JsonElement element)
        {
            if (element.ValueKind == JsonValueKind.Null)
            {
                return ParameterType.Null;
            }
            else if (element.ValueKind == JsonValueKind.Number)
            {
                if (element.TryGetInt32(out _))
                {
                    return ParameterType.Integer;
                }
                else if (element.TryGetDouble(out _))
                {
                    return ParameterType.Double;
                }
                else if (element.TryGetDecimal(out _))
                {
                    return ParameterType.Decimal;
                }
                else
                {
                    throw new UnknownParameterTypeException("Unknown numeric type", null);
                }
            }
            else if (element.ValueKind == JsonValueKind.String)
            {
                if (DateTime.TryParse(element.GetString(), out _))
                {
                    return ParameterType.Datetime;
                }
                else if (DateOnly.TryParse(element.GetString(), out _))
                {
                    return ParameterType.Date;
                }
                else
                {
                    return ParameterType.String;
                }
            }
            else if (element.ValueKind == JsonValueKind.True || element.ValueKind == JsonValueKind.False)
            {
                return ParameterType.Boolean;
            }
            else
            {
                throw new UnknownParameterTypeException("Unknown JSON value kind", null);
            }
        }

        public static ParameterType GetTypeFromObject(object? obj)
        {
            if (obj == null)
            {
                return ParameterType.Null;
            }
            else if (obj is int)
            {
                return ParameterType.Integer;
            }
            else if (obj is long)
            {
                return ParameterType.Integer;
            }
            else if (obj is float)
            {
                return ParameterType.Float;
            }
            else if (obj is double)
            {
                return ParameterType.Double;
            }
            else if (obj is decimal)
            {
                return ParameterType.Decimal;
            }
            else if (obj is string)
            {
                return ParameterType.String;
            }
            else if (obj is bool)
            {
                return ParameterType.Boolean;
            }
            else if (obj is DateTime)
            {
                return ParameterType.Datetime;
            }
            else if (obj is DateOnly)
            {
                return ParameterType.Date;
            }
            else
            {
                throw new UnknownParameterTypeException(obj.GetType().ToString(), null);
            }
        }

        public static bool IsSameType(ParameterType parameterType, object? value)
        {
            return GetTypeFromObject(value) == parameterType;
        }

        public static bool IsNumeric(ParameterType parameterType)
        {
            switch (parameterType)
            {
                case ParameterType.Integer:
                    return true;
                case ParameterType.Float:
                    return true;
                case ParameterType.Double:
                    return true;
                default:
                    return false;
            }
        }

        public static string ToString(ParameterType type)
        {
            switch (type)
            {
                case ParameterType.Integer:
                    return "int";
                case ParameterType.Float:
                    return "float";
                case ParameterType.Double:
                    return "double";
                case ParameterType.Decimal:
                    return "decimal";
                case ParameterType.String:
                    return "string";
                case ParameterType.Boolean:
                    return "bool";
                case ParameterType.Date:
                    return "date";
                case ParameterType.Datetime:
                    return "datetime";
                case ParameterType.Null:
                    return "null";
                default:
                    throw new UnknownParameterTypeException(type.ToString(), null);
            }
        }
    }
}
