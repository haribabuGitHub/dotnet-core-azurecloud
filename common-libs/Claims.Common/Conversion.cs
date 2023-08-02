using CCL = Claims.CoreLib;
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
        private static CacheLanguageTable m_Cache = null;

        public class CacheLanguageTable
        {
            private readonly int m_iClientId = 0;
            readonly CacheCommonFunctions objCacheCommonFunctions;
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
                catch
                {
                    // Don't throw exception in case of conversion failure. 
                }
            }
            public void Remove(object sKey)
            {
                try { objCacheCommonFunctions.RemoveValueFromCache(String.Format("$$|ML|$$_{0}", sKey), m_iClientId); }
                catch
                {
                    // Don't throw exception in case of conversion failure.
                }
            }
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
        /// Converts object to boolean.
        /// </summary>
        /// <param name="p_objVal">The object.</param>
        /// <param name="p_iClientId">The client identifier.</param>
        /// <returns>Boolean value.</returns>
        public static bool ConvertObjToBool(object p_objVal, int p_iClientId)
        {

            //BSB Fixes for this conversion.
            if (p_objVal is bool boolean)
                return boolean;

            if (p_objVal is string)
                p_objVal = (p_objVal as string).ToLower().Replace("true", "1").Replace("false", "0");

            try
            {
                bool bRetVal = ConvertLongToBool(CCL.Conversion.ConvertStringToLong(ConvertObjToStr(p_objVal)), p_iClientId);
                return bRetVal;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("Conversion.ConvertObjToBool.GeneralError", p_iClientId), p_objException);
            }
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
            string sReturnString = string.Empty;
            try
            {
                if (string.IsNullOrEmpty(p_sDataValue))
                {
                    return string.Empty;
                }

                if (!string.IsNullOrEmpty(p_sDataValue.Trim()))
                {
                    string sTempDataValue = p_sDataValue;
                    sTempDataValue = sTempDataValue.Substring(4, 2) + "-" + sTempDataValue.Substring(6, 2) + "-" + sTempDataValue.Substring(0, 4);
                    DateTime datDataValue = System.DateTime.Parse(sTempDataValue);
                    string sDatePart = datDataValue.ToString(p_sDateFormat);

                    sTempDataValue = p_sDataValue;
                    sTempDataValue = sTempDataValue.Substring(8, 2) + ":" + sTempDataValue.Substring(10, 2) + ":" + sTempDataValue.Substring(12, 2);
                    datDataValue = System.DateTime.Parse(sTempDataValue);
                    string sTimePart = datDataValue.ToString(p_sTimeFormat);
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
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }

            bool boolErr = DateTime.TryParse(s, out DateTime dttm);
            if (!boolErr && (s.Length == 8 || s.Length.Equals(14)))
                try { dttm = ToDate(s); }
                catch
                {
                    // Don't throw exception in case of conversion failure.
                }

            if (dttm != DateTime.MinValue)
            {
                return dttm.ToString("yyyyMMdd");
            }

            return "";
        }

        /// <summary>
        /// Gets a string representation of a TimeSpan
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static string GetTime(string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }

            bool boolErr = DateTime.TryParse(s, out DateTime dttm);
            if (!boolErr)
                if (s.Length == 14)
                {
                    try { dttm = ToDate(s); }
                    catch
                    {
                        // Don't throw exception in case of failure.
                    }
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
        /// Converts a string back to a DateTime representation
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static string GetDateTime(string s)
        {
            if (string.IsNullOrEmpty(s))
                return string.Empty;

            bool boolErr = DateTime.TryParse(s, out DateTime dttm);
            if (!boolErr && (s.Length == 8 || s.Length == 14))
                try { dttm = ToDate(s); }
                catch
                {
                    // Don't throw exception in case of conversion failure. 
                }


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

            if (dateString.Contains('T'))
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
        /// Scripting assembly overload for GetUITime
        /// </summary>     
        public static string GetUITime(string sValue, string p_LangCode, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            if (CacheCommonFunctions.CheckCallingStack("Riskmaster.Scripting"))
            {
                return GetUITime(sValue, p_LangCode, 0, configJson, ConnectionStringKeys);
            }
            else
                throw new RMAppException("GetUITime - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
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
            DateTime dtvalue;
            if (sLangCode.Length != 4) sLangCode = configJson.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0].ToString();
            string sCulture;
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
            DateTimeFormatInfo currentDateTimeFormat = new CultureInfo(sCulture).DateTimeFormat;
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
                string svalueExpected = dtvalue.ToString(currentDateTimeFormat.ShortTimePattern);
                sUITime = string.Compare(sValue, svalueExpected) != 0 ? svalueExpected : sValue;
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
            try
            {
                if (string.IsNullOrEmpty(p_sDataValue))
                    return string.Empty;
                else if (!string.IsNullOrEmpty(p_sDataValue.Trim()))
                {
                    DateTime datDataValue = new DateTime(int.Parse(p_sDataValue.Substring(0, 4)), int.Parse(p_sDataValue.Substring(4, 2)), int.Parse(p_sDataValue.Substring(6, 2)));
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
            string sDateFormat = string.Empty;
            DateTime dtvalue;
            try
            {
                if (string.IsNullOrEmpty(sValue))
                {
                    return sUIDate;
                }
                if (RegexCollection.SmallAlphaNumeric().IsMatch(sValue))
                {
                    dtvalue = DateTime.Parse(sValue);
                }
                else
                {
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
                string svalueExpected = dtvalue.ToString(sDateFormat, CultureInfo.InvariantCulture);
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
            if (m_Cache == null)
            {
                m_Cache = new CacheLanguageTable(clientId, configJson);
            }

            string sKeyFormat = string.Format("|DF|$$_{0}", langCode);
            string dateFormat;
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
            try
            {
                if (string.IsNullOrEmpty(p_sValue))
                {
                    return dblRetVal;
                }

                string str = p_sValue.Replace(",", "").Replace("$", "").Replace("(", "-").Replace(")", "").Replace("%", "");
                string first_character = !string.IsNullOrEmpty(str) ? str.Substring(0, 1) : string.Empty;
                bool isNumeric = IsNumeric(first_character);
                if (!string.IsNullOrEmpty(str))
                {
                    str = isNumeric ? str : str.Remove(0, 1);
                    dblRetVal = Convert.ToDouble(str);
                }
            }
            catch
            {
                return 0;
            }

            return dblRetVal;
        }

        /// <summary>Gets a override date for RISKMASTER</summary>
        /// <param name="p_iClientId"></param>
        /// <returns>Override Date</returns>
        public static DateTime GetOverRideDate(int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            string sOverrideDate = string.Empty;
            DateTime dOverrideDateTime;
            string sOverrideDateCacheKey = String.Format("{0}_{1}", "SystemOverRideDate", p_iClientId);
            CacheCommonFunctions objCacheFunction = new CacheCommonFunctions(configJson);
            if (!objCacheFunction.CheckIfKeyExists(sOverrideDateCacheKey, p_iClientId))
            {
                XmlDocument objXml = new XmlDocument();
                string strContent = RMSessionManager.GetCustomString("customize_settings", p_iClientId, configJson, ConnectionStringKeys);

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
            return RegexCollection.m_IsNumericRegEx().Matches(s).Count <= 0;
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
            double dblRetVal;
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
            if (string.IsNullOrEmpty(p_sValue))
            {
                return false;
            }

            try
            {
                if (IsNumeric(p_sValue))
                {
                    int iValue = ConvertStrToInteger(p_sValue);
                    return iValue != 0;
                }
                else
                {
                    return p_sValue.Equals("true", StringComparison.InvariantCultureIgnoreCase) || p_sValue.Equals("yes", StringComparison.InvariantCultureIgnoreCase);
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Converts object to string.
        /// </summary>
        /// <param name="objectToConvert">The object.</param>
        /// <returns>The converted string value.</returns>
        public static string ConvertObjToStr(object objectToConvert)
        {
            return CCL.Conversion.ConvertObjectToString(objectToConvert);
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
                return CCL.Conversion.ConvertLongToBoolean(p_lValue);
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("Conversion.ConvertLongToBool.GeneralError", p_iClientId), p_objException);
            }
        }

        /// <summary>
		/// Return string representing the Organizational Hierarchy Entity Table Name matching the 
		/// provided Entity Table Id provided in the "tableIdvalue" parameter.
		/// </summary>
		/// <param name="tableId"></param>
		/// <returns></returns>
		public static string EntityTableIdToOrgTableName(int tableId)
        {
            return tableId switch
            {
                1005 => "CLIENT",
                1006 => "COMPANY",
                1007 => "OPERATION",
                1008 => "REGION",
                1009 => "DIVISION",
                1010 => "LOCATION",
                1011 => "FACILITY",
                1012 => "DEPARTMENT",
                _ => "",
            };
        }

        public static int ConvertStrToInteger(string stringValue)
        {
            return CCL.Conversion.ConvertStringToInteger(stringValue);
        }

        public static long ConvertStrToLong(string stringValue)
        {
            return CCL.Conversion.ConvertStringToLong(stringValue);
        }

        public static T CastToType<T>(string strUncastValue, out bool blnSuccess) where T : IConvertible
        {
            return CCL.Conversion.CastToType<T>(strUncastValue, out blnSuccess);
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
            string sReturnTimeString;
            try
            {
                if ((p_sTimeString == null) || (p_sTimeString.Trim() == ""))
                    return "";

                sReturnTimeString = DateTime.ParseExact(p_sTimeString, "HHmmss", CultureInfo.CurrentCulture).ToString("hh:mm tt");
            }
            catch
            {
                return string.Empty;
            }
            return sReturnTimeString;
        }

        /// <summary>
        ///  Get the utc date time and converts the 24 hour format to 12 hour format in AM/PM.
        /// </summary>
        /// <param name="date"></param>
        /// <param name="sLangCode"></param>
        /// <param name="p_iClientId"></param>
        /// <param name="configJson"></param>
        /// <param name="ConnectionStringKeys"></param>
        /// <returns> the utc date time in 12hrs format. </returns>
        public static string GetUIDateWithTime(DateTime date, string sLangCode, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            return $"{GetUIDate(date.ToShortDateString(), sLangCode, p_iClientId, configJson, ConnectionStringKeys)} {GetTimeWithSecondsAMPM(date.ToUniversalTime().ToString("HHmmss"))} [{TimeZoneInfo.Utc.StandardName}]";
        }


        private static string GetTimeWithSecondsAMPM(string timeString)
        {
            try
            {
                timeString = string.IsNullOrEmpty(timeString) ? string.Empty : DateTime.ParseExact(timeString, "HHmmss", CultureInfo.InvariantCulture).ToString("hh:mm:ss tt");
            }
            catch
            {
                return string.Empty;
            }

            return timeString;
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

        public static DateTime ToDate(string s)
        {
            if (s == "" || s == null)
            {
                return DateTime.MinValue;
            }

            if (s.Length == 10)
            {
                return new DateTime(int.Parse(s.Substring(6, 4)), int.Parse(s.Substring(0, 2)), int.Parse(s.Substring(3, 2)));
            }

            if (s.Length == 8)
            {
                return new DateTime(int.Parse(s.Substring(0, 4)), int.Parse(s.Substring(4, 2)), int.Parse(s.Substring(6, 2)));
            }

            if (s.Length == 14)
            {
                return new DateTime(int.Parse(s.Substring(0, 4)), int.Parse(s.Substring(4, 2)), int.Parse(s.Substring(6, 2)), int.Parse(s.Substring(8, 2)), int.Parse(s.Substring(10, 2)), int.Parse(s.Substring(12, 2)));
            }

            return DateTime.MinValue;
        }

      
        /// <summary>
        /// ToDate
        /// </summary>
        /// <param name="sValue"></param>
        /// <param name="sLangCode"></param>
        /// <returns></returns>
        public static string ToDate(string sValue, string sLangCode, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys, string authToken)
        {
            string sUIDate = string.Empty;
            if (sLangCode.Length != 4) sLangCode = RMConfigurationManager.GetAppSetting(configJson, "RMABaseLangCodeWithCulture", p_iClientId, Conversion.ConvertStrToInteger(sLangCode), authToken).Split('|')[0].ToString();
            string sCulture = m_Cache != null && m_Cache.ContainsKey(sLangCode) 
                ? Conversion.ConvertObjToStr(m_Cache[sLangCode])
            : GetCultureByLanguageCode(sLangCode, p_iClientId, configJson, ConnectionStringKeys);
            
            DateTimeFormatInfo currentDateTimeFormat = new CultureInfo(sCulture).DateTimeFormat;
            try
            {
                if (string.IsNullOrEmpty(sValue))
                {
                    return sUIDate;
                }

                if (!DateTime.TryParse(sValue, out DateTime dtValidDate))
                {
                    DateTime dtFormattedDate = DateTime.ParseExact(sValue, "yyyyMMdd", currentDateTimeFormat);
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

        private static string GetCultureByLanguageCode(string sLangCode, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            string sCulture = Db.DbFactory.ExecuteScalar(ConnectionStringKeys.RMXSecurity, "SELECT CULTURE FROM SYS_LANGUAGES WHERE LANG_ID=" + sLangCode).ToString();
            if (sCulture.Split('-').Length == 1)
            {
                sCulture = sCulture + "-" + sCulture.ToUpper().ToString();
            }
            m_Cache = new CacheLanguageTable(p_iClientId, configJson);
            m_Cache.Add(sLangCode, sCulture);
            return sCulture;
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
            try
            {
                if ((p_sDataValue == null) || (p_sDataValue.Trim() == ""))
                    return "";
                else if (p_sDataValue.Trim() != "")
                {
                    p_sDataValue = p_sDataValue.Substring(0, 2) + ":" + p_sDataValue.Substring(2, 2) + ":" + p_sDataValue.Substring(4, 2);
                    DateTime datDataValue = System.DateTime.Parse(p_sDataValue);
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

        public static int GetOrgHierarchyLevel(string p_sLevel)
        {
            return p_sLevel.ToUpper() switch
            {
                "CLIENT" => 1005,
                "COMPANY" => 1006,
                "OPERATION" => 1007,
                "REGION" => 1008,
                "DIVISION" => 1009,
                "LOCATION" => 1010,
                "FACILITY" => 1011,
                "DEPARTMENT" => 1012,
                _ => 1005,
            };
        }

        public static DateTime ConvertGMTToOrgHierarchyTime(string p_sTimeZoneCode, DateTime p_sTime)
        {
            DateTime target;
            TimeZoneInfo timezone = p_sTimeZoneCode.ToUpper() switch
            {
                "AT" => TimeZoneInfo.FindSystemTimeZoneById("Atlantic Standard Time"),
                "EST" => TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"),
                "CST" => TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time"),
                "MST" => TimeZoneInfo.FindSystemTimeZoneById("Mountain Standard Time"),
                "PST" => TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time"),
                "AL" => TimeZoneInfo.FindSystemTimeZoneById("Alaskan Standard Time"),
                "HW" => TimeZoneInfo.FindSystemTimeZoneById("Hawaiian Standard Time"),
                _ => TimeZoneInfo.Local,
            };
            target = TimeZoneInfo.ConvertTime(p_sTime, timezone);
            return target;
        }
    }
}