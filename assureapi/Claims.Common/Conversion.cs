using Claims.Cache;
using Claims.ExceptionTypes;
using Claims.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;

namespace Claims.Common
{
    public class Conversion
    {
        private static Regex m_IsNumericRegEx = new Regex("[^0-9\\-]");

        private static CacheLanguageTable m_Cache = null;

        public class CacheLanguageTable
        {
            private int m_iClientId = 0;
            CacheCommonFunctions objCacheCommonFunctions;
            public CacheLanguageTable(int p_iClientId, IConfiguration configJson)
            {
                m_iClientId = p_iClientId;
                objCacheCommonFunctions = new CacheCommonFunctions(configJson);
            }
            public object this[string sKey]
            {
                get { return objCacheCommonFunctions.RetreiveValueFromCache<object>(String.Format("$$|ML|$$_{0}", sKey), m_iClientId); }

                set { objCacheCommonFunctions.UpdateValue2Cache<object>(String.Format("$$|ML|$$_{0}", sKey), m_iClientId, value); }
            }
            public bool ContainsKey(object sKey)
            {
                return objCacheCommonFunctions.CheckIfKeyExists(String.Format("$$|ML|$$_{0}", sKey), m_iClientId);
            }
            public void Add(object sKey, object objValue)
            {
                try { objCacheCommonFunctions.AddValue2Cache<object>(String.Format("$$|ML|$$_{0}", sKey), m_iClientId, objValue); }
                catch { };
            }
            public void Remove(object sKey)
            {
                try { objCacheCommonFunctions.RemoveValueFromCache(String.Format("$$|ML|$$_{0}", sKey), m_iClientId); }
                catch { };
            }
        }

        /// <summary>
        /// Converts object to boolean.
        /// </summary>
        /// <param name="p_objVal">The object.</param>
        /// <param name="p_iClientId">The client identifier.</param>
        /// <returns>Boolean value.</returns>
        public static bool ConvertObjToBool(object p_objVal, int p_iClientId)
        {
            bool bRetVal = false;

            //BSB Fixes for this conversion.
            if (p_objVal is bool)
                return (bool)p_objVal;

            if (p_objVal is string)
                p_objVal = (p_objVal as string).ToLower().Replace("true", "1").Replace("false", "0");

            try
            {
                bRetVal = ConvertLongToBool(ConvertStrToLong(ConvertObjToStr(p_objVal)), p_iClientId);
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("Conversion.ConvertObjToBool.GeneralError", p_iClientId), p_objException);
            }
            return bRetVal;
        }

        /// <summary>
        /// creates user pref xml
        /// </summary>
        /// <param name="lstColDef"></param>    
        /// <returns></returns>
        public static string CreateJSONStringFromDictionary(List<Dictionary<string, object>> dicData)
        {
            return JsonConvert.SerializeObject(dicData);
        }
        public static Int32 ConvertObjToInt(object p_objValue, int p_iClientId)
        {
            try
            {
                if (p_objValue == null || p_objValue is System.DBNull || p_objValue.ToString() == "")
                {
                    return 0;
                }

                return Convert.ToInt32(p_objValue);
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("Conversion.ConvertObjToInt.GeneralError", p_iClientId), p_objException);
            }
        }

        /// <summary>
        /// Scripting assembly overload for ConvertObjToInt
        /// </summary>     
        public static bool ConvertObjToBool(object p_objVal)
        {
            if (CacheCommonFunctions.CheckCallingStack("Riskmaster.Scripting"))
            {
                return ConvertObjToBool(p_objVal, 0);
            }
            else
                throw new RMAppException("ConvertObjToBool" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
        }

        /// <summary>		
        /// This method will return a valid date and time in the specified format		
        /// </summary>		
        /// <param name="p_sDataValue">A valid date time string that will be formatted</param>	
        /// <param name="p_sDateFormat">The format in which the date part will be formatted</param>	
        /// <param name="p_sTimeFormat">The format in which the time part will be formatted</param>	
        /// <returns>It returns date time string the specified format</returns>
        public static string GetDBDTTMFormat(string p_sDataValue, string p_sDateFormat, string p_sTimeFormat)
        {
            string sReturnString = string.Empty, sDatePart = string.Empty, sTimePart = string.Empty;
            string sTempDataValue = string.Empty;
            DateTime datDataValue = DateTime.MinValue;
            try
            {
                if (string.IsNullOrEmpty(p_sDataValue))
                    return string.Empty;
                else if (!string.IsNullOrEmpty(p_sDataValue.Trim()))
                {
                    sTempDataValue = p_sDataValue;
                    sTempDataValue = sTempDataValue.Substring(4, 2) + "-" + sTempDataValue.Substring(6, 2) + "-" + sTempDataValue.Substring(0, 4);
                    datDataValue = System.DateTime.Parse(sTempDataValue);
                    sDatePart = datDataValue.ToString(p_sDateFormat);

                    sTempDataValue = p_sDataValue;
                    sTempDataValue = sTempDataValue.Substring(8, 2) + ":" + sTempDataValue.Substring(10, 2) + ":" + sTempDataValue.Substring(12, 2);
                    datDataValue = System.DateTime.Parse(sTempDataValue);
                    sTimePart = datDataValue.ToString(p_sTimeFormat);
                    sReturnString = sDatePart + " " + sTimePart;
                }
            }
            catch { return string.Empty; }
            return sReturnString;
        }

        /// <summary>
        /// Return passed string value as Date in yyyymmdd format
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static string GetDate(string s)
        {
            DateTime dttm = DateTime.MinValue;
            bool boolErr = false;

            if (string.IsNullOrEmpty(s))
                return string.Empty;
            
            boolErr = System.DateTime.TryParse(s, out dttm);
            if (!boolErr)
                if (s.Length == 8 || s.Length.Equals(14))                    
                    try { dttm = ToDate(s); }
                    catch { }

            if (dttm != DateTime.MinValue)
                return dttm.ToString("yyyyMMdd");
           
            return "";
        }

        /// <summary>
        /// Gets a string representation of a TimeSpan
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static string GetTime(string s)
        {
            DateTime dttm = DateTime.MinValue;
            bool boolErr = false;

            if (string.IsNullOrEmpty(s))
                return "";

            boolErr = System.DateTime.TryParse(s, out dttm);
            if (!boolErr)
                if (s.Length == 14)
                {
                    try { dttm = ToDate(s); }
                    catch { }
                }
                else if (s.Length == 6)
                {
                    dttm = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, int.Parse(s.Substring(0, 2)), int.Parse(s.Substring(2, 2)), int.Parse(s.Substring(4, 2)));
                }

            if (dttm != DateTime.MinValue)
                return dttm.ToString("HHmmss");

            return string.Empty;
        }

        public static string FormatExchangeRate(double dRate)
        {
            string sExchangeRate = dRate.ToString("F5", CultureInfo.InvariantCulture);
            if (sExchangeRate.IndexOf("0.0000") == 0)
            {
                sExchangeRate = dRate.ToString("F4", CultureInfo.InvariantCulture);
            }

            return sExchangeRate;
        }

        /// <summary>
        /// Scripting assembly overload for GetUITime
        /// </summary>     
        public static string GetUITime(string sValue, string p_LangCode, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            if (CacheCommonFunctions.CheckCallingStack("Riskmaster.Scripting"))
            {
                return GetUITime(sValue, p_LangCode, 0, configJson, ConnectionStringKeys);
            }
            else
                throw new RMAppException("GetUITime" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
        }

        /// <summary>
        /// Converts a string back to a DateTime representation
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static string GetDateTime(string s)
        {
            DateTime dttm = DateTime.MinValue;
            bool boolErr = false;
            if (string.IsNullOrEmpty(s))
                return string.Empty;

            boolErr = System.DateTime.TryParse(s, out dttm);
            if (!boolErr)
                if (s.Length == 8 || s.Length == 14)
                    try { dttm = ToDate(s); }
                    catch { }


            if (dttm != DateTime.MinValue)
                return dttm.ToString("yyyyMMddHHmmss");
           
            return "";
        }

        /// <summary>
        /// Gets the date in server format.
        /// </summary>
        /// <param name="dateString">The date string.</param>
        /// <param name="langCode">The language code.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <returns>The date in server format.</returns>
        public static string GetDateInServerFormat(string dateString, string langCode, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            if (string.IsNullOrEmpty(dateString))
            {
                return string.Empty;
            }

            DateTime date;

            if (dateString.Contains("T"))
            {
                string tempDateString = dateString.Split('T').FirstOrDefault();
                DateTime.TryParseExact(tempDateString, "yyyy-MM-dd", null, DateTimeStyles.None, out date);
            }
            else
            {
                if (!DateTime.TryParseExact(dateString, Conversion.GetDateFormatForLanguageCode(langCode, clientId, configJson, ConnectionStringKeys), null, DateTimeStyles.None, out date))
                {
                    DateTime.TryParseExact(Conversion.GetUIDate(dateString, langCode, clientId, configJson, ConnectionStringKeys), Conversion.GetDateFormatForLanguageCode(langCode, clientId, configJson, ConnectionStringKeys), null, DateTimeStyles.None, out date);
                }
            }

            return date.ToShortDateString();
        }

        /// <summary>
        /// Get time According to Lang Code
        /// </summary>
        /// <param name="sValue"></param>
        /// <param name="sLangCode"></param>
        /// <returns>converts DB time to Culture specific time</returns>        
        public static string GetUITime(string sValue, string sLangCode, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            string sUITime = string.Empty;
            DateTimeFormatInfo currentDateTimeFormat = null;
            string svalueExpected = string.Empty;
            string sCulture = "en-US";
            DateTime dtvalue;
            if (sLangCode.Length != 4) sLangCode = configJson.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0].ToString();
            if (m_Cache != null)
            {
                if (m_Cache.ContainsKey(sLangCode))
                {
                    sCulture = Conversion.ConvertObjToStr(m_Cache[sLangCode]);
                }
                else
                {
                    sCulture = Db.DbFactory.ExecuteScalar(ConnectionStringKeys.RMXSecurity, "SELECT CULTURE FROM SYS_LANGUAGES WHERE LANG_ID=" + sLangCode).ToString();
                    if (sCulture.Split('-').Length == 1)
                    {
                        sCulture = sCulture + "-" + sCulture.ToUpper().ToString();
                    }
                    m_Cache = new CacheLanguageTable(p_iClientId, configJson);
                    m_Cache.Add(sLangCode, sCulture);
                }
            }
            else
            {
                sCulture = Db.DbFactory.ExecuteScalar(ConnectionStringKeys.RMXSecurity, "SELECT CULTURE FROM SYS_LANGUAGES WHERE LANG_ID=" + sLangCode).ToString();
                if (sCulture.Split('-').Length == 1)
                {
                    sCulture = sCulture + "-" + sCulture.ToUpper().ToString();
                }
                m_Cache = new CacheLanguageTable(p_iClientId, configJson);
                m_Cache.Add(sLangCode, sCulture);
            }
            currentDateTimeFormat = (new CultureInfo(sCulture)).DateTimeFormat;
            if (string.IsNullOrEmpty(sValue))
            {
                return sUITime;
            }
            if (sValue.Length < 7)
            {
                sValue = "20010101" + sValue;
            }
            dtvalue = DateTime.ParseExact(sValue, "yyyyMMddHHmmss", CultureInfo.InvariantCulture);

            try
            {

                svalueExpected = dtvalue.ToString(currentDateTimeFormat.ShortTimePattern);
                if (String.Compare(sValue, svalueExpected) != 0)
                {
                    sUITime = svalueExpected;
                }
                else
                {
                    sUITime = sValue;
                }
            }
            catch
            {
                sUITime = string.Empty;
            }

            return sUITime;
        }

        /// <summary>		
        /// This method will convert a valid date string in the specified date format		
        /// </summary>		
        /// <param name="p_sDataValue">Valid date string that will be formatted</param>	
        /// <param name="p_sFormat">The format in which the date string will be converted</param>	
        /// <returns>It will return date string in the specified format</returns>
        public static string GetDBDateFormat(string p_sDataValue, string p_sFormat)
        {
            string sReturnString = string.Empty;
            DateTime datDataValue = DateTime.MinValue;
            try
            {
                if (string.IsNullOrEmpty(p_sDataValue))
                    return string.Empty;
                else if (!string.IsNullOrEmpty(p_sDataValue.Trim()))
                {
                    datDataValue = new DateTime(int.Parse(p_sDataValue.Substring(0, 4)), int.Parse(p_sDataValue.Substring(4, 2)), int.Parse(p_sDataValue.Substring(6, 2)));
                    sReturnString = datDataValue.ToString(p_sFormat);
                }
            }
            catch { return string.Empty; }
            return sReturnString;
        }

        /// <summary>
        /// Scripting assembly overload for GetUIDate
        /// </summary>     
        public static string GetUIDate(string sValue, string p_LangCode, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            if (CacheCommonFunctions.CheckCallingStack("Riskmaster.Scripting"))
            {
                return GetUIDate(sValue, p_LangCode, 0, configJson, ConnectionStringKeys);
            }
            else
                throw new RMAppException("GetUIDate" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
            // this function overload is available to Scripting assembly (or RMXCustomScripts) only
        }

        /// <summary>
        /// GetDate According to Lang Code
        /// </summary>
        /// <param name="sValue"></param>
        /// <param name="p_LangCode"></param>
        /// <returns>converts DB date to Culture specific date</returns>        
        public static string GetUIDate(string sValue, string p_LangCode, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            string sUIDate = string.Empty;
            string svalueExpected = string.Empty;
            string sDateFormat = string.Empty;
            DateTime dtvalue;
            try
            {
                if (string.IsNullOrEmpty(sValue))
                {
                    return sUIDate;
                }
                Regex rgx = new Regex("[^a-z0-9]");
                if (rgx.IsMatch(sValue))
                {
                    //true;
                    dtvalue = DateTime.Parse(sValue);
                }
                else
                {
                    // false;
                    if (sValue.Length > 10)
                    {
                        dtvalue = DateTime.ParseExact(sValue, "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                    }
                    else
                    {
                        dtvalue = DateTime.ParseExact(sValue, "yyyyMMdd", CultureInfo.InvariantCulture);
                    }
                }

                if (p_LangCode != string.Empty)
                {
                    sDateFormat = GetDateFormatForLanguageCode(p_LangCode, p_iClientId, configJson, ConnectionStringKeys);
                }
                svalueExpected = dtvalue.ToString(sDateFormat);
                if (String.Compare(sValue, svalueExpected) != 0)
                {
                    sUIDate = svalueExpected;
                }
                else
                {
                    sUIDate = sValue;
                }
            }
            catch
            {
                sUIDate = sValue;
            }
            return sUIDate;
        }

        /// <summary>
        /// Gets the date format for language code.
        /// </summary>
        /// <param name="langCode">The language code.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <returns>The date format for language code.</returns>
        public static string GetDateFormatForLanguageCode(string langCode, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            string dateFormat = string.Empty;
            if (m_Cache == null)
            {
                m_Cache = new CacheLanguageTable(clientId, configJson);
            }

            string sKeyFormat = String.Format("|DF|$$_{0}", langCode);
            if (m_Cache.ContainsKey(sKeyFormat))
            {
                dateFormat = Conversion.ConvertObjToStr(m_Cache[sKeyFormat]);
            }
            else
            {
                dateFormat = Db.DbFactory.ExecuteScalar(ConnectionStringKeys.RMXSecurity, "SELECT DATEFORMAT FROM SYS_LANGUAGES WHERE LANG_ID=" + langCode).ToString();
                m_Cache.Add(sKeyFormat, dateFormat);
            }
            return dateFormat;
        }

        /// <summary>
        /// Convert string into double
        /// </summary>
        /// <param name="p_sValue">Input string value</param>
        /// <returns>Double value</returns>
        public static double ConvertStrToDouble(string p_sValue)
        {
            double dblRetVal = 0;
            string str = p_sValue;
            try
            {

                if ((p_sValue == null) || (p_sValue == ""))
                {
                    return dblRetVal;
                }
                else
                {
                    str = p_sValue.Replace(",", "").Replace("$", "").Replace("(", "-").Replace(")", "").Replace("%", "");   
                    string first_character = !string.IsNullOrEmpty(str) ? str.Substring(0, 1) : string.Empty;
                    bool isNumeric = IsNumeric(first_character);
                    str = isNumeric ? str : str.Remove(0, 1);
                    dblRetVal = Convert.ToDouble(str);
                }
            }
            catch
            {
                return (0);
            }
            return (dblRetVal);
        }

        /// <summary>Gets a override date for RISKMASTER</summary>
        /// <param name="p_iClientId"></param>
        /// <returns>Override Date</returns>
        public static DateTime GetOverRideDate(int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            string sOverrideDate = string.Empty;
            string strContent = string.Empty;
            DateTime dOverrideDateTime;
            XmlDocument objXml = null;
            string sOverrideDateCacheKey = String.Format("{0}_{1}", "SystemOverRideDate", p_iClientId);
            CacheCommonFunctions objCacheFunction = new CacheCommonFunctions(configJson);
            if (!objCacheFunction.CheckIfKeyExists(sOverrideDateCacheKey, p_iClientId))
            {
                objXml = new XmlDocument();
                strContent = RMSessionManager.GetCustomString("customize_settings", p_iClientId, configJson, ConnectionStringKeys);

                if (!string.IsNullOrEmpty(strContent))
                {
                    objXml.LoadXml(strContent);
                    if (objXml.SelectSingleNode("//Other/OverrideDate") != null)
                        sOverrideDate = objXml.SelectSingleNode("//Other/OverrideDate").InnerText;
                }
                objCacheFunction.AddValue2Cache<string>(sOverrideDateCacheKey, p_iClientId, sOverrideDate);
            }
            else
            {
                sOverrideDate = objCacheFunction.RetreiveValueFromCache<string>(sOverrideDateCacheKey, p_iClientId);
            }


            if (sOverrideDate == null || sOverrideDate.Trim() == string.Empty)
            {
                dOverrideDateTime = System.DateTime.Now;
            }
            else
            {
                dOverrideDateTime = Convert.ToDateTime(sOverrideDate);
                dOverrideDateTime = new DateTime(dOverrideDateTime.Year, dOverrideDateTime.Month, dOverrideDateTime.Day, System.DateTime.Now.Hour, System.DateTime.Now.Minute, System.DateTime.Now.Second, System.DateTime.Now.Millisecond);
            }

            return dOverrideDateTime;
        }

        /// <summary>
        /// Determines whether or not a specified string value
        /// matches a Numeric RegEx expression
        /// </summary>
        /// <param name="s"></param>
        /// <returns>boolean indicating whether or not the string is completely numeric/contains numbers</returns>
        public static bool IsNumeric(string s)
        {
            if (string.IsNullOrEmpty(s))
                return false;

            //Contains non-numeric characters?
            return !(m_IsNumericRegEx.Matches(s).Count > 0);
        }

        /// <summary>
        /// Determines whether or not a specified object
        /// matches a Numeric RegEx expression
        /// </summary>
        /// <param name="o"></param>
        /// <returns>boolean indicating whether or not the object is completely numeric/contains numbers</returns>
        public static bool IsNumeric(object o)
        {
            return IsNumeric(o.ToString());
        }

        /// <summary>
        /// Converts Null or DBNull object to Int64
        /// </summary>
        /// <param name="p_ObjValue">object to convert</param>
        /// <returns>Converted Int64 value</returns>
        public static Int64 ConvertObjToInt64(object p_ObjValue, int p_iClientId)
        {
            try
            {
                if (p_ObjValue == null || p_ObjValue is System.DBNull)
                {
                    return 0;
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("Conversion.ConvertObjToInt64.GeneralError", p_iClientId), p_objException);
            }
            return Convert.ToInt64(p_ObjValue);
        }

        /// <summary>
        /// Scripting assembly overload for ConvertObjToDouble
        /// </summary>     
        public static Double ConvertObjToDouble(object p_objVal)
        {
            if (CacheCommonFunctions.CheckCallingStack("Riskmaster.Scripting"))
            {
                return ConvertObjToDouble(p_objVal, 0);
            }
            else
                throw new RMAppException("ConvertObjToDouble" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
        }

        /// <summary>
        /// Converts Object value to Double
        /// </summary>
        /// <param name="p_objVal">Object to convert to Double</param>
        /// <returns>Converted Double value</returns>
        public static Double ConvertObjToDouble(object p_objVal, int p_iClientId)
        {
            double dblRetVal = 0;
            try
            {
                //Changes made by Neelima
                if (p_objVal == null || p_objVal is System.DBNull)
                    dblRetVal = 0;
                else
                    dblRetVal = Convert.ToDouble(p_objVal);
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("Conversion.ConvertObjToDouble.GeneralError", p_iClientId), p_objException);
            }
            return dblRetVal;
        }

        /// <summary>
        /// Convert string value to boolean value.
        /// </summary>
        /// <param name="p_sValue">Input string to convert to boolean value</param>
        /// <returns>Converted boolean value </returns>
        public static bool ConvertStrToBool(string p_sValue)
        {
            int iValue = 0;
            if (p_sValue == "" || p_sValue == null)
                return (false);
            try
            {
                if (IsNumeric(p_sValue))
                {
                    iValue = ConvertStrToInteger(p_sValue);
                    if (iValue == 0)
                        return (false);
                    else
                        return (true);
                }
                else
                {
                    if ((p_sValue.ToLower() == "true") || (p_sValue.ToLower() == "yes"))
                        return true;
                    else
                        return (false);
                }
            }
            catch
            {
                return (false);
            }
        }

        /// <summary>
        /// Converts object to string.
        /// </summary>
        /// <param name="p_obj">The object.</param>
        /// <returns>The converted string value.</returns>
        public static string ConvertObjToStr(object p_obj)
        {
            string sRetValue = string.Empty;
            try
            {
                if (p_obj != null)
                    sRetValue = p_obj.ToString();
            }
            catch { return ""; }
            return sRetValue;
        }

        /// <summary>
        /// Converts string to long.
        /// </summary>
        /// <param name="p_sValue">String value.</param>
        /// <returns>The converted long value.</returns>
        public static long ConvertStrToLong(string p_sValue)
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

        /// <summary>
        /// Converts long to boolean.
        /// </summary>
        /// <param name="p_lValue">Long value.</param>
        /// <param name="p_iClientId">Client Identifier.</param>
        /// <returns>The converted boolean value.</returns>
        public static bool ConvertLongToBool(long p_lValue, int p_iClientId)
        {
            try
            {
                if ((p_lValue.ToString().Equals("")))
                {
                    return false;
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("Conversion.ConvertLongToBool.GeneralError", p_iClientId), p_objException);
            }
            return Convert.ToBoolean(p_lValue);
        }

        /// <summary>
		/// Return string representing the Organizational Hierarchy Entity Table Name matching the 
		/// provided Entity Table Id provided in the "tableIdvalue" parameter.
		/// </summary>
		/// <param name="tableId"></param>
		/// <returns></returns>
		static public string EntityTableIdToOrgTableName(int tableId)
        {
            switch (tableId)
            {
                case 1005:
                    return "CLIENT";
                case 1006:
                    return "COMPANY";
                case 1007:
                    return "OPERATION";
                case 1008:
                    return "REGION";
                case 1009:
                    return "DIVISION";
                case 1010:
                    return "LOCATION";
                case 1011:
                    return "FACILITY";
                case 1012:
                    return "DEPARTMENT";
                default:
                    return "";
            }
        }

        public static int ConvertStrToInteger(string p_sValue)
        {
            int iRetVal = 0;
            bool boolErr = false;

            if (string.IsNullOrEmpty(p_sValue))
            {
                return iRetVal;
            }
            else if (p_sValue.ToUpper() == "TRUE")//BSB Hack to support legacy habit of hiding booleans as integers.
                return -1;
            else
            {
                boolErr = Int32.TryParse(p_sValue, out iRetVal);
            }

            return iRetVal;
        }

        public static T CastToType<T>(string strUncastValue, out bool blnSuccess) where T : IConvertible
        {
            //Get the type of the Generic type
            Type typToConvert = typeof(T);
            blnSuccess = false;

            //Get the Generic Type name to determine which cast operation to perform
            switch (typToConvert.Name)
            {
                case "Int32":
                    int intReturnValue = 0;
                    blnSuccess = Int32.TryParse(strUncastValue, out intReturnValue);
                    return (T)Convert.ChangeType(intReturnValue, typeof(T));
                //break;
                case "Int64":
                    Int64 int64ReturnValue = 0;
                    blnSuccess = Int64.TryParse(strUncastValue, out int64ReturnValue);
                    return (T)Convert.ChangeType(int64ReturnValue, typeof(T));
                //break;
                case "long": //64-bit Integer
                    long lngReturnValue = 0;
                    blnSuccess = long.TryParse(strUncastValue, out lngReturnValue);
                    return (T)Convert.ChangeType(lngReturnValue, typeof(T));
                //break;
                case "Double":
                    double dblReturnValue = 0.0;
                    blnSuccess = Double.TryParse(strUncastValue, out dblReturnValue);
                    return (T)Convert.ChangeType(dblReturnValue, typeof(T));
                //break;
                case "Single":
                    Single sngReturnValue = 0.0F;
                    blnSuccess = Single.TryParse(strUncastValue, out sngReturnValue);
                    return (T)Convert.ChangeType(sngReturnValue, typeof(T));
                //break;
                case "float":
                    float flReturnValue = 0.0F;
                    blnSuccess = float.TryParse(strUncastValue, out flReturnValue);
                    return (T)Convert.ChangeType(flReturnValue, typeof(T));
                //break;
                case "Boolean":
                    bool blnReturnValue = false;
                    blnSuccess = Boolean.TryParse(strUncastValue, out blnReturnValue);
                    return (T)Convert.ChangeType(blnReturnValue, typeof(T));
                //break;
                case "Decimal": //decimal for money/financial conversions
                    decimal decReturnValue = 0.0M;
                    blnSuccess = Decimal.TryParse(strUncastValue, out decReturnValue);
                    return (T)Convert.ChangeType(decReturnValue, typeof(T));
                default:
                    return (T)Convert.ChangeType(string.Empty, typeof(T));
            }//switch
        }//method: CastToType<T>()

        public static DateTime ToDate(string s)
        {
            if (s == "" || s == null)
                return DateTime.MinValue;
            //added by Amitosh for mits 23186 (06/03/2011)

            if (s.Length == 10)
            {
                //Deb MITS 27666
                //return Convert.ToDateTime(s);
                return new DateTime(int.Parse(s.Substring(6, 4)), int.Parse(s.Substring(0, 2)), int.Parse(s.Substring(3, 2)));
                //Deb MITS 27666
            }
            //end  Amitosh
            if (s.Length == 8)
                return new DateTime(int.Parse(s.Substring(0, 4)), int.Parse(s.Substring(4, 2)), int.Parse(s.Substring(6, 2)));
            if (s.Length == 14)
                return new DateTime(int.Parse(s.Substring(0, 4)), int.Parse(s.Substring(4, 2)), int.Parse(s.Substring(6, 2)), int.Parse(s.Substring(8, 2)), int.Parse(s.Substring(10, 2)), int.Parse(s.Substring(12, 2)));
            return DateTime.MinValue;
        }

        /// <summary>
        /// This method will take in the time string (in the format HH24MMSS).
        /// It will return the time in AM/PM corresponding to that time string.
        /// </summary>
        /// <param name="p_sTimeString">Time string (in HH24MMSS format)</param>
        /// <example>
        ///		Returns 12:00 AM for 120000
        ///		Returns 12:00 AM for 000000
        ///		Returns 5:00  PM  for 170000
        /// </example>
        /// <returns>Time string (in AM/PM format)</returns>
        /// <remarks>This could be accomplished simply using DateTime.ToString
        /// HH is the 24 hour clock format and tt is the 2 letter abbreviation for AM/PM</remarks>
        public static string GetTimeAMPM(string p_sTimeString)
        {
            int iTime = 0;
            string sReturnTimeString = "";
            try
            {
                if ((p_sTimeString == null) || (p_sTimeString.Trim() == ""))
                    return "";

                iTime = ConvertStrToInteger(p_sTimeString.Substring(0, 2));
                if (iTime >= 12)
                {
                    iTime = iTime - 12;
                    if (iTime == 0)
                        sReturnTimeString = String.Format("00:{0} PM", p_sTimeString.Substring(2, 2));
                    else
                    {
                        sReturnTimeString = String.Format("{0}:{1} PM", iTime < 10 ? string.Format("0{0}", iTime) : string.Format("{0}", iTime), p_sTimeString.Substring(2, 2));
                    }
                }
                else
                {
                    if (p_sTimeString.Substring(0, 2) == "00")
                        p_sTimeString = String.Format("12{0}", p_sTimeString.Substring(2, 2));

                    sReturnTimeString = p_sTimeString.Substring(0, 2) + ":"
                        + p_sTimeString.Substring(p_sTimeString.Length - 4, 2) + " AM";
                }
            }
            catch
            {
                return string.Empty;
            }
            return sReturnTimeString;
        }

        /// <summary>Gets a common 24-hour time format for RISKMASTER</summary>
        /// <param name="date">DateTime to be converted into Riskmaster Database time format "HHMMSS."</param>
        /// <returns>String value for DateTime date in "HHMMSS" format.</returns>
        /// <remarks>Returns "000000" if DateTime is equal to DateTime.MinValue.</remarks>
        public static string ToDbTime(DateTime date)
        {
            if (date == DateTime.MinValue)
                return "000000";
            return date.ToString("HHmmss"); //hour minute second
        }

        /// <summary>
        /// Provides string formatting for currency
        /// </summary>
        /// <param name="dblCurrency">double containing the amount to be formatted as currency</param>
        /// <returns>currency format specific to the current server Globalization settings</returns>
        public static string GetCurrencyFormat(double dblCurrency)
        {
            return string.Format("{0:C}", dblCurrency);
        }

        /// <summary>
        /// ToDate
        /// </summary>
        /// <param name="sValue"></param>
        /// <param name="sLangCode"></param>
        /// <returns></returns>
        public static string ToDate(string sValue, string sLangCode, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            string sUIDate = string.Empty;
            DateTimeFormatInfo currentDateTimeFormat = null;
            DateTime dtFormattedDate;
            string sCulture = "en-US";
            dtFormattedDate = new DateTime();
            if (sLangCode.Length != 4) sLangCode = RMConfigurationManager.GetAppSetting(configJson, "RMABaseLangCodeWithCulture").Split('|')[0].ToString();
            if (m_Cache != null)
            {
                if (m_Cache.ContainsKey(sLangCode))
                {
                    sCulture = Conversion.ConvertObjToStr(m_Cache[sLangCode]);
                }
                else
                {
                    sCulture = Db.DbFactory.ExecuteScalar(ConnectionStringKeys.RMXSecurity, "SELECT CULTURE FROM SYS_LANGUAGES WHERE LANG_ID=" + sLangCode).ToString();
                    if (sCulture.Split('-').Length == 1)
                    {
                        sCulture = sCulture + "-" + sCulture.ToUpper().ToString();
                    }
                    m_Cache = new CacheLanguageTable(p_iClientId, configJson);
                    m_Cache.Add(sLangCode, sCulture);
                }
            }
            else
            {
                sCulture = Db.DbFactory.ExecuteScalar(ConnectionStringKeys.RMXSecurity, "SELECT CULTURE FROM SYS_LANGUAGES WHERE LANG_ID=" + sLangCode).ToString();
                if (sCulture.Split('-').Length == 1)
                {
                    sCulture = sCulture + "-" + sCulture.ToUpper().ToString();
                }
                m_Cache = new CacheLanguageTable(p_iClientId, configJson);
                m_Cache.Add(sLangCode, sCulture);
            }
            currentDateTimeFormat = (new CultureInfo(sCulture)).DateTimeFormat;
            try
            {
                if (string.IsNullOrEmpty(sValue))
                {
                    return sUIDate;
                }
                DateTime dtValidDate;
                if (!DateTime.TryParse(sValue, out dtValidDate))
                {
                    dtFormattedDate = DateTime.ParseExact(sValue, "yyyyMMdd", currentDateTimeFormat);
                    if (currentDateTimeFormat.ShortDatePattern == "M" + currentDateTimeFormat.DateSeparator + "d" + currentDateTimeFormat.DateSeparator + "yyyy")
                    {
                        currentDateTimeFormat.ShortDatePattern = "MM" + currentDateTimeFormat.DateSeparator + "dd" + currentDateTimeFormat.DateSeparator + "yyyy";
                    }
                    else if (currentDateTimeFormat.ShortDatePattern == "d" + currentDateTimeFormat.DateSeparator + "M" + currentDateTimeFormat.DateSeparator + "yyyy")
                    {
                        currentDateTimeFormat.ShortDatePattern = "dd" + currentDateTimeFormat.DateSeparator + "MM" + currentDateTimeFormat.DateSeparator + "yyyy";
                    }
                    sUIDate = dtFormattedDate.ToString(currentDateTimeFormat.ShortDatePattern);
                }
                else
                {
                    sUIDate = sValue;
                }
            }
            catch
            {
                sUIDate = string.Empty;
            }
            return sUIDate;
        }

        /// <summary>		
        /// This method will return a valid time in the specified format		
        /// </summary>		
        /// <param name="p_sDataValue">A valid date time string that will be formatted</param>			
        /// <param name="p_sFormat">The format in which the time part will be converted</param>	
        /// <returns>It will return time in the specified format</returns>
        public static string GetDBTimeFormat(string p_sDataValue, string p_sFormat)
        {
            string sReturnString = "";
            DateTime datDataValue = DateTime.MinValue;
            try
            {
                if ((p_sDataValue == null) || (p_sDataValue.Trim() == ""))
                    return "";
                else if (p_sDataValue.Trim() != "")
                {
                    p_sDataValue = p_sDataValue.Substring(0, 2) + ":" + p_sDataValue.Substring(2, 2) + ":" + p_sDataValue.Substring(4, 2);
                    datDataValue = System.DateTime.Parse(p_sDataValue);
                    sReturnString = datDataValue.ToString(p_sFormat);
                }
            }
            catch { return ""; }
            return sReturnString;
        }

        public static string ToDbDateTime(DateTime date)
        {
            if (date == DateTime.MinValue)
                return "00000000000000";
            return date.ToString("yyyyMMddHHmmss");  //year month day hour minute second
        }

        public static int ConvertBoolToInt(bool p_bVal, int p_iClientId)
        {
            int iRetVal = 0;
            try
            {
                if (!string.IsNullOrEmpty(p_bVal.ToString()))
                {
                    iRetVal = Convert.ToInt32(p_bVal);
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("Conversion.ConvertBoolToInt.GeneralError", p_iClientId), p_objException);
            }
            return iRetVal;
        }

        public static byte GetAscii(string s)
        {
            if (s == "" || s == null)
                return 0;
            return System.Text.Encoding.ASCII.GetBytes(s.ToCharArray(0, 1), 0, 1)[0];
        }

        public static void GetHILOWord(int Src, out ushort iLO, out ushort iHI)
        {
            unchecked
            {
                iLO = (ushort)(Src & 0x0000FFFF);
                iHI = (ushort)((Src >> 16) & 0x0000FFFF);
            }
        }

        public static void GetHILOByte(ushort Src, out byte iLO, out byte iHI)
        {
            unchecked
            {
                iLO = (byte)(Src & 0x00FF);
                iHI = (byte)((Src >> 8) & 0x00FF);
            }
        }

        public static string ToDbDate(DateTime date)
        {
            if (date == DateTime.MinValue)
                return string.Empty;
            return date.ToString("yyyyMMdd"); //year month day
        }

        public static byte[] GetByteArr(uint[] uintArr)
        {
            byte[] byteArr = new byte[4 * uintArr.Length];
            ushort[] wordArr = new ushort[2];
            int iSrc;
            int i = 0;
            foreach (uint Item in uintArr)
            {
                //It is perfectly acceptable to us
                // to have the value "roll negative" during conversion,
                unchecked { iSrc = (int)(Item); }

                GetHILOWord(iSrc, out wordArr[0], out wordArr[1]);
                GetHILOByte(wordArr[0], out byteArr[(i * 4) + 0], out byteArr[(i * 4) + 1]);
                GetHILOByte(wordArr[1], out byteArr[(i * 4) + 2], out byteArr[(i * 4) + 3]);
                i++;
            }
            return byteArr;
        }

        /// <summary>This overload of Riskmaster.Common.Conversion.GetByteArr 
        /// breaks an uint Array into an equivalent byte Array.</summary>
        /// <param name="iSrc">An integer to be converted to a byte[4].</param>
        /// <returns>byte[] representing int iSrc</returns>
        /// <example>This function might be usefull for encryption.</example>
        public static byte[] GetByteArr(int iSrc)
        {
            byte[] byteArr = new byte[4];
            ushort[] wordArr = new ushort[2];

            GetHILOWord(iSrc, out wordArr[0], out wordArr[1]);
            GetHILOByte(wordArr[0], out byteArr[0], out byteArr[1]);
            GetHILOByte(wordArr[1], out byteArr[2], out byteArr[3]);
            return byteArr;
        }


        /// <summary>This overload of Riskmaster.Common.Conversion.GetByteArr breaks 
        /// an uint Array into an equivalent byte Array.</summary>
        /// <param name="s">A string  to be converted to a byte[].</param>
        /// <returns>byte[] representing string s.</returns>
        /// <remarks>Uses the ASCII.GetBytes framework routine but checks for an empty 
        /// or null string before making the call returning {0} in that case.</remarks>
        /// <example>This function might be useful for encryption.</example>
        public static byte[] GetByteArr(string s)
        {
            Byte[] ret = { 0 };
            if (s == "" || s == null)
                return ret;
            return System.Text.Encoding.ASCII.GetBytes(s);
        }
    }
}