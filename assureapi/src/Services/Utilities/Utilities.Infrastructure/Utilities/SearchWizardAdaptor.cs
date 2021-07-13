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
    /// This class is used to call the application layer component for RM Utilities	which implements the functionality of Search Wizard Form.
    /// </summary>
    public class SearchWizardAdaptor : BusinessAdaptorBase, ISearchWizardAdaptor
    {
        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public SearchWizardAdaptor() { }

        #endregion

        #region Public Methods

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.SearchWizard.GetStep1() method.		
        /// </summary>
        /// <param name="xmlInput">Input XML document
        /// </param>
        /// <param name="xmlOutput">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.SearchWizard.xml
        /// <param name="errorOutput">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetStep1(XmlDocument xmlInput, ref XmlDocument xmlOutput, ref BusinessAdaptorErrors errorOutput, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            SearchWizard SearchWizardObject = null;
            XmlElement objElm = null;
            try
            {
                SearchWizardObject = new SearchWizard(userLogin.LoginName, userLogin.objRiskmasterDatabase.DataSourceName, clientId, configJson, ConnectionStringKeys);
                objElm = (XmlElement)xmlInput.SelectSingleNode("//ViewID");
                xmlOutput = SearchWizardObject.GetStep1(xmlInput);
                return true;
            }
            catch (RMAppException exceptionObject)
            {
                errorOutput.Add(exceptionObject, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception exceptionObject)
            {
                errorOutput.Add(exceptionObject, Globalization.GetString("SearchWizardAdaptor.GetStep1.Error", clientId),
                    BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                SearchWizardObject = null;
                objElm = null;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.SearchWizard.GetStep2n3() method.		
        /// </summary>
        /// <param name="xmlInput">Input XML document
        /// </param>
        /// <param name="xmlOutput">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.SearchWizard.xml
        /// <param name="errorOutput">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetStep2n3(XmlDocument xmlInput, ref XmlDocument xmlOutput, ref BusinessAdaptorErrors errorOutput, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            SearchWizard SearchWizardObject = null;
            try
            {

                SearchWizardObject = new SearchWizard(userLogin.LoginName, userLogin.objRiskmasterDatabase.DataSourceName, clientId, configJson, ConnectionStringKeys);
                xmlOutput = SearchWizardObject.GetStep2n3(xmlInput);
                return true;
            }
            catch (RMAppException exceptionObject)
            {
                errorOutput.Add(exceptionObject, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception exceptionObject)
            {

                errorOutput.Add(exceptionObject, Globalization.GetString("SearchWizardAdaptor.GetStep2n3.Error", clientId),
                    BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                SearchWizardObject = null;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.SearchWizard.GetStep4() method.		
        /// </summary>
        /// <param name="xmlInput">Input XML document
        /// </param>
        /// <param name="xmlOutput">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.SearchWizard.xml
        /// <param name="errorOutput">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetStep4(XmlDocument xmlInput, ref XmlDocument xmlOutput, ref BusinessAdaptorErrors errorOutput, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            SearchWizard SearchWizardObject = null;
            try
            {

                SearchWizardObject = new SearchWizard(userLogin.LoginName, userLogin.objRiskmasterDatabase.DataSourceName, clientId, configJson, ConnectionStringKeys);
                xmlOutput = SearchWizardObject.GetStep4(xmlInput);
                return true;
            }
            catch (RMAppException exceptionObject)
            {
                errorOutput.Add(exceptionObject, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception exceptionObject)
            {

                errorOutput.Add(exceptionObject, Globalization.GetString("SearchWizardAdaptor.GetStep4.Error", clientId),
                    BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                SearchWizardObject = null;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.SearchWizard.GetAdmTrckStep() method.		
        /// </summary>
        /// <param name="xmlInput">Input XML document
        /// </param>
        /// <param name="xmlOutput">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.SearchWizard.xml
        /// <param name="errorOutput">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetAdmTrckStep(XmlDocument xmlInput, ref XmlDocument xmlOutput, ref BusinessAdaptorErrors errorOutput, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            SearchWizard SearchWizardObject = null;
            try
            {

                SearchWizardObject = new SearchWizard(userLogin.LoginName, userLogin.objRiskmasterDatabase.DataSourceName, clientId, configJson, ConnectionStringKeys);
                xmlOutput = SearchWizardObject.GetAdmTrckStep(xmlInput);
                return true;
            }
            catch (RMAppException exceptionObject)
            {
                errorOutput.Add(exceptionObject, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception exceptionObject)
            {

                errorOutput.Add(exceptionObject, Globalization.GetString("SearchWizardAdaptor.GetAdmTrckStep.Error", clientId),
                    BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                SearchWizardObject = null;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.SearchWizard.Save() method.		
        /// </summary>
        /// <param name="xmlInput">Input XML document
        /// </param>
        /// <param name="xmlOutput">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.SearchWizard.xml
        /// <param name="errorOutput">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Save(XmlDocument xmlInput, ref XmlDocument xmlOutput, ref BusinessAdaptorErrors errorOutput, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            SearchWizard SearchWizardObject = null;
            try
            {

                SearchWizardObject = new SearchWizard(userLogin.LoginName, userLogin.objRiskmasterDatabase.DataSourceName, clientId, configJson, ConnectionStringKeys);
                xmlOutput = SearchWizardObject.Save(xmlInput);
                return true;
            }
            catch (RMAppException exceptionObject)
            {
                errorOutput.Add(exceptionObject, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception exceptionObject)
            {

                errorOutput.Add(exceptionObject, Globalization.GetString("SearchWizardAdaptor.Save.Error", clientId),
                    BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                SearchWizardObject = null;
            }
        }


        #endregion
    }
}