using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.EDI.Helpers
{
    public static class Common
    {
        public static string GetUniqueIdentifierValueForValidationLog(dynamic inputObj, dynamic mapping)
        {
            List<string> LstPrimaryKeyValues = new List<string>();
            string CommaSepartedPrimaryKeyValues = string.Empty;
            foreach (string primaryKey in mapping.PrimaryFields)
            {
                LstPrimaryKeyValues.Add(GetPrimaryFieldValue(inputObj, primaryKey));
                CommaSepartedPrimaryKeyValues = string.Join(',', LstPrimaryKeyValues);
            }

            return CommaSepartedPrimaryKeyValues;

        }
        private static string GetPrimaryFieldValue(dynamic field, string primaryFieldHeader)
        {
            string primaryKey = ReplaceSpecialCharacterToWords(primaryFieldHeader);
            return Interaction.IIf(field.ContainsKey(primaryKey), field[primaryKey].ToString(), string.Empty);
        }

        private static string ReplaceSpecialCharacterToWords(string strReplace)
        {
            string replacedString = string.Empty;
            if (!string.IsNullOrEmpty(strReplace))
            {
                replacedString = strReplace.Replace(" ", "SBLANK").Replace("/", "SBSLASH").Replace("~", "STILED").Replace("!", "SXCLAIMATION").Replace("@", "SATADD").Replace("#", "SHASH").Replace("$", "SDOLLAR").Replace("%", "SPERCENT").Replace("^", "SCAP").Replace("&", "SAMPERSAND").Replace("*", "SSTAR").Replace("(", "SUBRACE").Replace(")", "SLBRACE").Replace("-", "SDASH").Replace("\"", "SFSLASH").Replace(" ? ", "SQUES").Replace(".", "SDOTS");
            }
            return replacedString;
        }

        public static int ConvertYesNotoInt(object p_value)
        {
            return p_value.ToString() == "Yes" ? 1 : 0;
        }

        public static string GetVariableCodeValueandCount(object p_value, ref int count, int index = 0)
        {
            if (!string.IsNullOrEmpty(p_value.ToString()))
            {
                string[] arr = p_value.ToString().Split("-");
                if (arr.Length >= 1)
                {
                    count++;
                    return arr[index].Trim();
                }
            }
            return string.Empty;

        }
        public static string GetVariableTextValueandCount(object p_value, ref int count, int length)
        {
            if (!string.IsNullOrEmpty(p_value.ToString()))
            {
                count++;
                return p_value.ToString().Substring(0, length);
            }
            return string.Empty;

        }

        public static string GetVariableCodeValue(object p_value, int index = 0)
        {
            if (!string.IsNullOrEmpty(p_value.ToString()))
            {
                string[] arr = p_value.ToString().Split("-");
                if (arr.Length >= 1)
                {
                    return arr[index].Trim();
                }
            }
            return string.Empty;

        }

        public static string SetValueBasedonLength(string p_value, int length)
        {
            StringBuilder sb = new StringBuilder();
            if (p_value.Length < length)
            {
                sb.Append(p_value);
                sb.Append(' ', length - p_value.Length);
            }
            else
            {
                sb.Append(p_value.AsSpan(0, length));
            }

            return  sb.ToString();
        }
    }
}
