namespace Claims.CoreLib
{
    using System;

    public static class Conversion
    {
        public static Int32 ConvertObjectToInt(object p_objValue)
        {
            if (p_objValue == null || p_objValue is System.DBNull || p_objValue.ToString() == "")
            {
                return 0;
            }

            return Convert.ToInt32(p_objValue);
        }

        public static string ConvertObjectToString(object objectToConvert)
        {
            string returnValue = string.Empty;
            try
            {
                if (objectToConvert != null)
                {
                    returnValue = objectToConvert.ToString();
                }
            }
            catch { return string.Empty; }
            return returnValue;
        }

        public static int ConvertStringToInteger(string stringValue)
        {
            if (string.IsNullOrEmpty(stringValue))
            {
                return default;
            }

            if (stringValue.Equals("TRUE", StringComparison.InvariantCultureIgnoreCase))
            {
                return -1;
            }

            Int32.TryParse(stringValue, out int iRetVal);
            return iRetVal;
        }

        public static bool ConvertLongToBoolean(long p_lValue)
        {
            return !p_lValue.ToString().Equals("") && Convert.ToBoolean(p_lValue);
        }

        public static bool ConvertObjectToBoolean(object p_objVal)
        {
            if (p_objVal is bool boolean)
            {
                return boolean;
            }

            if (p_objVal is string)
            {
                p_objVal = (p_objVal as string).ToLower().Replace("true", "1").Replace("false", "0");
            }

            bool bRetVal = ConvertLongToBoolean(ConvertStringToLong(ConvertObjectToString(p_objVal)));
            return bRetVal;
        }

        /// <summary>
        /// Converts string to long.
        /// </summary>
        /// <param name="p_sValue">String value.</param>
        /// <returns>The converted long value.</returns>
        public static long ConvertStringToLong(string p_sValue)
        {
            long lRetVal = 0;
            try
            {
                if ((p_sValue == null) || (p_sValue == ""))
                {
                    return lRetVal;
                }
                else
                {
                    lRetVal = Convert.ToInt64(p_sValue);
                }
            }
            catch { return 0; }
            return lRetVal;
        }

        public static T CastToType<T>(string strUncastValue, out bool blnSuccess) where T : IConvertible
        {
            // Get the type of the Generic type
            Type typToConvert = typeof(T);
            blnSuccess = false;

            // Get the Generic Type name to determine which cast operation to perform
            switch (typToConvert.Name)
            {
                case "Int32":
                    blnSuccess = Int32.TryParse(strUncastValue, out int intReturnValue);
                    return (T)Convert.ChangeType(intReturnValue, typeof(T));
                case "Int64":
                    blnSuccess = Int64.TryParse(strUncastValue, out long int64ReturnValue);
                    return (T)Convert.ChangeType(int64ReturnValue, typeof(T));
                case "long": //64-bit Integer
                    blnSuccess = long.TryParse(strUncastValue, out long lngReturnValue);
                    return (T)Convert.ChangeType(lngReturnValue, typeof(T));
                case "Double":
                    blnSuccess = Double.TryParse(strUncastValue, out double dblReturnValue);
                    return (T)Convert.ChangeType(dblReturnValue, typeof(T));
                case "Single":
                    blnSuccess = Single.TryParse(strUncastValue, out Single sngReturnValue);
                    return (T)Convert.ChangeType(sngReturnValue, typeof(T));
                case "float":
                    blnSuccess = float.TryParse(strUncastValue, out float flReturnValue);
                    return (T)Convert.ChangeType(flReturnValue, typeof(T));
                case "Boolean":
                    blnSuccess = Boolean.TryParse(strUncastValue, out bool blnReturnValue);
                    return (T)Convert.ChangeType(blnReturnValue, typeof(T));
                case "Decimal": //decimal for money/financial conversions
                    blnSuccess = Decimal.TryParse(strUncastValue, out decimal decReturnValue);
                    return (T)Convert.ChangeType(decReturnValue, typeof(T));
                default:
                    return (T)Convert.ChangeType(string.Empty, typeof(T));
            }//switch
        }
    }
}