namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Utilities.Infrastructure.Interfaces;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Claims.Models;

    /// <summary>
    /// This class is used to call the application layer component for RM Utilities which implements the functionality of WPA Auto Diary Setup form.
    /// </summary>
    public class WpaAutoDiaryAdaptor : BusinessAdaptorBase, IAutoDiaryAdaptor
    {
        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public WpaAutoDiaryAdaptor() { }

        #endregion

        #region Public Methods


        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.WPAAutoDiary.Get() method.		
        /// </summary>
        /// <param name="xmlInput">Input XML document
        /// </param>
        /// <param name="xmlOutput">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.WPAAutoDiary.xml
        /// <param name="errorOutput">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Get(XmlDocument xmlInput, ref XmlDocument xmlOutput, ref BusinessAdaptorErrors errorOutput, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            WpaAutoDiary objAuto;
            try
            {
                objAuto = new WpaAutoDiary(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin, configJson, connectionStringKeys);
                xmlOutput = objAuto.Get(xmlInput);
                return true;
            }
            catch (RMAppException exceptionObject)
            {
                errorOutput.Add(exceptionObject, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception exceptionObject)
            {
                errorOutput.Add(exceptionObject, Globalization.GetString("WPAAutoDiaryAdaptor.Get.Error", clientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.WPAAutoDiary.Delete() method.		
        /// </summary>
        /// <param name="xmlInput">Input XML document
        /// </param>
        /// <param name="xmlOutput">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.WPAAutoDiary.xml
        /// <param name="errorOutput">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Delete(ref XmlDocument xmlOutput, ref BusinessAdaptorErrors errorOutput, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys, int AutoDiaryId)
        {
            try
            {
                WpaAutoDiary objAuto = new WpaAutoDiary(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin, configJson, connectionStringKeys);
                objAuto.Delete(AutoDiaryId);
                return true;
            }
            catch (RMAppException exceptionObject)
            {
                errorOutput.Add(exceptionObject, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception exceptionObject)
            {
                errorOutput.Add(exceptionObject, Globalization.GetString("WPAAutoDiaryAdaptor.Delete.Error", clientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        #endregion
    }
}