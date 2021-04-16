using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Principal;
using Microsoft.Practices.EnterpriseLibrary.Logging;
using System.Collections.Specialized;
using System.Configuration;



namespace Riskmaster.Common
{
	/// <summary>
	/// Summary description for LoggingManager.
	/// </summary>
	/// 
		public class StopwatchLog
		{
		
			
            private const string m_LOG_CATEGORY_SCRIPT = "Scripting";
            private const string m_LOG_CATEGORY_STOPWATCH = "Stopwatch";
        private const string m_LOG_CATEGORY_DEFAULT = "Default";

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


            /// <summary>
            /// Log just a message with a timestamp
            /// </summary>
            /// <param name="sMessage">The s message.</param>
            /// <param name="ClientId">The client identifier.</param>
            static public void Write(string sMessage, int ClientId = 0)
            {
                  if (!string.IsNullOrEmpty(sMessage))
                    {
                        // Creates and fills the log entry with user information
                        LogEntry log = new LogEntry();
                        log.EventId = 1001;
                        log.Message = sMessage;
                        log.Categories.Add(m_LOG_CATEGORY_DEFAULT);
                        log.Priority = 0;

                        // Writes the log entry.
                        Logger.Write(log);
                    }
               
                
            }

        /// <summary>
        /// Log the message as well as a category
        /// </summary>
        /// <param name="sMessage">string containing the specified message</param>
        /// <param name="sCategory">string containing the category of the error</param>
        /// <param name="ClientId">The client identifier.</param>
        static public void Write(string sMessage, string sCategory, int ClientId = 0)
        {
            if (!string.IsNullOrEmpty(sMessage))
            {
                // Creates and fills the log entry with user information
                LogEntry log = new LogEntry();
                log.EventId = 1001;
                log.Message = sMessage;
                log.Categories.Add(sCategory);
                log.Priority = 0;

                // Writes the log entry.
                Logger.Write(log);

            }
        }
                

            
		}
		
}
