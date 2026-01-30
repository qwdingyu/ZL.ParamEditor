using System;
using System.Collections;
using System.Globalization;
using Newtonsoft.Json.Linq;

namespace ZL.ParamEditor
{
    internal static class ParameterValueComparer
    {
        public static bool AreEqual(object val1, object val2)
        {
            if (val2 is JArray jArray)
            {
                foreach (var token in jArray)
                {
                    if (AreEqual(val1, token?.ToString()))
                        return true;
                }
                return false;
            }

            if (val2 is IEnumerable enumerable && !(val2 is string))
            {
                foreach (var item in enumerable)
                {
                    if (AreEqual(val1, item))
                        return true;
                }
                return false;
            }

            if (val1 == null || val2 == null)
                return val1 == val2;

            if (TryConvertToBool(val1, out var bool1) && TryConvertToBool(val2, out var bool2))
                return bool1 == bool2;

            if (TryConvertToDecimal(val1, out var dec1) && TryConvertToDecimal(val2, out var dec2))
                return dec1 == dec2;

            return string.Equals(val1.ToString(), val2.ToString(), StringComparison.OrdinalIgnoreCase);
        }

        private static bool TryConvertToBool(object value, out bool result)
        {
            if (value is bool b)
            {
                result = b;
                return true;
            }

            if (value is string s && bool.TryParse(s, out var parsed))
            {
                result = parsed;
                return true;
            }

            result = false;
            return false;
        }

        private static bool TryConvertToDecimal(object value, out decimal result)
        {
            if (value == null)
            {
                result = 0m;
                return false;
            }

            if (value is bool)
            {
                result = 0m;
                return false;
            }

            if (value is decimal dec)
            {
                result = dec;
                return true;
            }

            if (value is IConvertible convertible)
            {
                try
                {
                    result = convertible.ToDecimal(CultureInfo.InvariantCulture);
                    return true;
                }
                catch
                {
                    // Fall through.
                }
            }

            if (decimal.TryParse(
                    value.ToString(),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out var parsed))
            {
                result = parsed;
                return true;
            }

            result = 0m;
            return false;
        }
    }
}
