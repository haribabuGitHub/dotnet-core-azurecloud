namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Utilities.Infrastructure.Interfaces;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;
    using Claims.Security;
	using Microsoft.AspNetCore.Hosting;

	/// <summary>
	/// This class is used to call the application layer component for RM Utilities which implements the functionality of WPA Auto Diary Setup form.
	/// </summary>
    public class WpaAutoDiarySetupAdaptor : BusinessAdaptorBase, IAutoDiaryWizardAdaptor
    {
        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public WpaAutoDiarySetupAdaptor() { }

        #endregion

        #region Public Methods


        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.WPAAutoDiarySetup.Get() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.WPAAutoDiarySetup.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IWebHostEnvironment hosting)
        {
            WpaAutoDiarySetup objAuto;
            try
            {
                objAuto = new WpaAutoDiarySetup(userLogin.LoginName, userLogin.Password, userLogin.objRiskmasterDatabase.DataSourceName, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings, userLogin);
                p_objXmlOut = objAuto.Get(p_objXmlIn, hosting);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("WPAAutoDiarySetupAdaptor.Get.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);//sonali
                return false;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.WPAAutoDiarySetup.Save() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.WPAAutoDiarySetup.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            try
            {
                WpaAutoDiarySetup objAuto = new WpaAutoDiarySetup(userLogin.LoginName, userLogin.Password, userLogin.objRiskmasterDatabase.DataSourceName, clientId, configJson, ConnectionStringKeys, userLogin);
                p_objXmlOut = objAuto.Save(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("WPAAutoDiarySetupAdaptor.Save.Error", clientId), BusinessAdaptorErrorType.Error);//sonali
                return false;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.WPAAutoDiarySetup.LoadInfoDef() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.WPAAutoDiarySetup.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool LoadInfoDef(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IWebHostEnvironment hosting)
        {
            try
            {
                XmlElement objElm = (XmlElement)p_objXmlIn.SelectSingleNode("//DefId");
                int iDefId;
                if (objElm == null)
                    throw new RMAppException(Globalization.GetString("WPAAutoDiarySetupAdaptor.LoadInfoDef.IdMissing", userLogin.ClientId));
                else
                    iDefId = Conversion.ConvertStrToInteger(objElm.InnerText);
                WpaAutoDiarySetup objAuto = new WpaAutoDiarySetup(userLogin.LoginName, userLogin.Password, userLogin.objRiskmasterDatabase.DataSourceName, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings, userLogin);
                p_objXmlOut = objAuto.LoadInfoDef(p_objXmlIn, iDefId, hosting);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("WPAAutoDiarySetupAdaptor.LoadInfoDef.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);//sonali
                return false;
            }
        }

        /// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.WPAAutoDiarySetup.GetAutoDiaryWorkActivities() method.		
		/// </summary>
		/// <param name="p_objXmlIn">Input XML document
		/// </param>
		/// <param name="p_objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.WPAAutoDiarySetup.xml
		/// <param name="p_objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
        public bool GetAutoDiaryWorkActivities(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            WpaAutoDiarySetup objAuto;
            try
            {
                objAuto = new WpaAutoDiarySetup(userLogin.LoginName, userLogin.Password, userLogin.objRiskmasterDatabase.DataSourceName, clientId, configJson, ConnectionStringKeys, userLogin);
                p_objXmlOut = objAuto.GetAutoDiaryWorkActivities(p_objXmlIn, userLogin);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("WPAAutoDiarySetupAdaptor.GetAutoDiaryWorkActivities.Error", clientId), BusinessAdaptorErrorType.Error);//sonali
                return false;
            }
        }


        #endregion
    }
}