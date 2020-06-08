using System;
using System.Collections.Generic;
//using Claims.Logging;
//using Claims.Logging.Model;
using System.Configuration;

namespace Claims.Common
{
    /// <summary>
    /// Summary description for LoggingManager.
    /// </summary>
    /// 
    public class Log
    {
        private const string m_LOG_CATEGORY_SCRIPT = "Scripting";
        private const string m_LOG_CATEGORY_STOPWATCH = "Stopwatch";
        private const string m_LOG_CATEGORY_DEFAULT = "Default";

        /// <summary>
        /// Gets a value indicating whether this instance is data base logging enabled.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is data base logging enabled; otherwise, <c>false</c>.
        /// </value>
        private static bool IsDataBaseLoggingEnabled
        {
            get
            {
                return ConfigurationManager.AppSettings["loggerName"] != null && (ConfigurationManager.AppSettings["loggerName"].Equals("databaselog", StringComparison.InvariantCultureIgnoreCase));
            }
        }

        /// <summary>
        /// Gets the value for the Log Category
        /// </summary>
        static public string LOG_CATEGORY_SCRIPT
        {
            get { return m_LOG_CATEGORY_SCRIPT; }
        }
        static public string LOG_CATEGORY_STOPWATCH
        {
            get { return m_LOG_CATEGORY_STOPWATCH; }
        }


        /// <summary>
        /// Gets the value for the default Logging category
        /// </summary>
        static public string LOG_CATEGORY_DEFAULT
        {
            get { return m_LOG_CATEGORY_DEFAULT; }
        }

        ///// <summary>
        ///// Gets the extended key value.
        ///// </summary>
        ///// <param name="extendedProperties">The extended properties.</param>
        ///// <param name="key">The key.</param>
        ///// <returns></returns>
        private static string GetExtendedKeyValue(IDictionary<string, object> extendedProperties, string key)
        {
            if (!object.ReferenceEquals(extendedProperties, null))
            {
                return extendedProperties.ContainsKey(key) ? Conversion.ConvertObjToStr(extendedProperties[key]) : string.Empty;
            }

            return string.Empty;
        }

        /// <summary>
        /// Log just a message with a timestamp
        /// </summary>
        /// <param name="sMessage">The s message.</param>
        /// <param name="ClientId">The client identifier.</param>
        static public void Write(string sMessage, int ClientId = 0)
        {
            //.Net Core to be implemented
        }

        /// <summary>
        /// Log the message as well as a category
        /// </summary>
        /// <param name="sMessage">string containing the specified message</param>
        /// <param name="sCategory">string containing the category of the error</param>
        /// <param name="ClientId">The client identifier.</param>
        static public void Write(string sMessage, string sCategory, int ClientId = 0)
        {
            //.Net Core to be implemented
        }

        /// <summary>
        /// Log the specific RISKMASTER EventItem
        /// </summary>
        /// <param name="eventItem">EventItem to be logged</param>
        /// <param name="ClientId">The client identifier.</param>
        static public void Write(LogItem eventItem, int ClientId = 0)
        {
            //.Net Core to be implemented
        }
    }
}
