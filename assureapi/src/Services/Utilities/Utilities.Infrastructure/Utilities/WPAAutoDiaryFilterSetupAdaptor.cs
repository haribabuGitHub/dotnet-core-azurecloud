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
    public class WpaAutoDiaryFilterSetupAdaptor : BusinessAdaptorBase, IAutoDiaryFilterWizardAdaptor
    {
        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public WpaAutoDiaryFilterSetupAdaptor() { }

        #endregion

        #region Public Methods


        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.WPAAutoDiaryFilterSetup.Get() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.WPAAutoDiaryFilterSetup.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            WPAAutoDiaryFilterSetup objAuto;
            try
            {
                XmlNode DatabaseNode = null;
                DatabaseNode = p_objXmlIn.SelectSingleNode("WPAAutoDiaryFilterSetup/Database");
                if (DatabaseNode != null && DatabaseNode.InnerText.Equals("Security"))
                {
                    objAuto = new WPAAutoDiaryFilterSetup(ConnectionStringKeys.RMXSecurity, clientId);
                }
                else
                {
                    objAuto = new WPAAutoDiaryFilterSetup(userLogin.objRiskmasterDatabase.ConnectionString, clientId);
                }

                p_objXmlOut = objAuto.Get(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("WPAAutoDiaryFilterSetup.Get.Error", clientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
        #endregion
    }
}