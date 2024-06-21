using System;
using System.Xml;
using Utilities.Infrastructure.Common;
using Utilities.Infrastructure.UtilitiesAdaptor;
using Claims.Common;
using Claims.ExceptionTypes;

namespace Utilities.Infrastructure
{

    /// <summary>	
    ///	This class is used to call the application layer component for RM Utilities
    ///	which implements the functionality of System Parameter Setup data.
    /// </summary>
    public class SystemParameterAdaptor : BusinessAdaptorBase
    {
        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public SystemParameterAdaptor() { }

        #endregion

        #region Public Methods

        /// <summary>
        ///		This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.Get() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Claims.Application.RMUtilities.SystemParameter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, userLogin.UserId, base.m_LangCode, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.Get(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// Get Custom Hierarchy List
        /// </summary>
        /// <param name="p_objXmlIn">Xml In</param>
        /// <param name="p_objXmlOut">Xml Out</param>
        /// <param name="p_objErrOut">Error Message </param>
        /// <returns></returns>
        public bool GetCustomHierarchyLists(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, userLogin.UserId, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.GetCustomHierarchyLists(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.Save() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Claims.Application.RMUtilities.SystemParameter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, userLogin, base.m_LangCode, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.Save(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.Save.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }


        /// <summary>
        ///		This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseCaseMgt() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Claims.Application.RMUtilities.SystemParameter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool UseCaseMgt(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseCaseMgt(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseCaseMgt.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseScriptEditor() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Claims.Application.RMUtilities.SystemParameter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool UseScriptEditor(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseScriptEditor(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseScriptEditor.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }


        /// <summary>
        ///		This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseClaimDelTool() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Claims.Application.RMUtilities.SystemParameter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool UseClaimDelTool(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseClaimDelTool(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseClaimDelTool.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseCarrierClaims() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Claims.Application.RMUtilities.SystemParameter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool UseCarrierClaims(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseCarrierClaims(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseCarrierClaims.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// Description: Method to activate BRS
        ///	This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseBRS() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///	The structure of the output XML document would be as in  in Claims.Application.RMUtilities.SystemParameter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool UseBRS(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseBRS(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseBRS.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// Description: Method to activate Lines of Business (GC,DI,PC,VA and WC)
        ///	This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseLOB() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///	The structure of the output XML document would be as in  in Claims.Application.RMUtilities.SystemParameter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool UseLOB(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            XmlNode objNode = null;
            string sLOB = string.Empty;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                objNode = p_objXmlIn.SelectSingleNode("//control[@name='LOB']");
                if (objNode != null)
                    sLOB = objNode.InnerText;

                p_objXmlOut = objSys.UseLOB(p_objXmlIn, sLOB, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.Use" + sLOB + "LOB.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseEnhPol() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Claims.Application.RMUtilities.SystemParameter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool UseEnhPol(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseEnhPol(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseEnhPol.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UsePolicyBilling() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Claims.Application.RMUtilities.SystemParameter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool UsePolicyBilling(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UsePolicyBilling(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UsePolicyBilling.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseDataCollectionTemplates() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Claims.Application.RMUtilities.SystemParameter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool UseDataCollectionTemplates(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseDataCollectionTemplates(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseIncidentCollection.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
		///		This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseIncidentCollection() method.		
		/// </summary>
		/// <param name="p_objXmlIn">Input XML document
		/// </param>
		/// <param name="p_objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Claims.Application.RMUtilities.SystemParameter.xml
		/// <param name="p_objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool UseIncidentCollection(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseIncidentCollection(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseIncidentCollection.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        ///Raman Bhatia:R8: Use Media View Setting : July 05 2011
        /// <summary>
        ///		This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UsePSOReportingSys() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Claims.Application.RMUtilities.SystemParameter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>

        public bool UsePSOReportingSys(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UsePSOReportingSys(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UsePSOReportingSys.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UsePaperVisionInterface() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Claims.Application.RMUtilities.SystemParameter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool UsePaperVisionInterface(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UsePaperVisionInterface(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UsePaperVisionInterface.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseMediaViewInterface() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Claims.Application.RMUtilities.SystemParameter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool UseMediaViewInterface(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseMediaViewInterface(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseMediaViewInterface.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseSSO() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Claims.Application.RMUtilities.SystemParameter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool UseSSO(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseSSO(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseSSO.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        public bool UseRuleEngine(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseRuleEngine(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseRuleEngine.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
        #endregion

        public bool UseToken(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseToken(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseToken.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        public bool UseMedicalManagement(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseMedicalManagement(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseMedicalManagement.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        public bool UseDocumentSearch(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseDocumentSearch(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseDocumentSearch.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseODGMTAndRTW() method.		      
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Claims.Application.RMUtilities.SystemParameter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		      
        /// <returns>True/False for success or failure of the function</returns>
        public bool UseODGMT(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseODGMT(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseODGMTAndRTW.Err", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
        /// <summary>
        /// ///		This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseODGRTW() method.	
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        /// <returns>True/False for success or failure of the function</returns>
        public bool UseODGRTW(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseODGRTW(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseODGMTAndRTW.Err", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        public bool UseTempAccess(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseTempAccess(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseTempAccess.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }


        public bool UseXybionMBR(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseXybionMBR(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseXybion.Err", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseODGRC() method.	

        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>


        /// <returns>True/False for success or failure of the function</returns>
        public bool UseODGRC(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseODGRC(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);

                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {

                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseODGRC.Err", base.ClientId), BusinessAdaptorErrorType.Error);

                return false;
            }
        }

        public bool UseExtendEvaluationMode(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseExtendEvaluationMode(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseExtendEvaluationMode.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        public bool UseXybionDocumentInterface(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseXybionDocumentInterface(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseXybionDocInterface.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Application.RMUtilities.SystemParameter.UseEntityCleanUp() method.		      
        /// </summary>
        public bool UseEntityCleanUp(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseEntityCleanUp(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseEntityCleanUp.Error", base.ClientId), BusinessAdaptorErrorType.Error);//rkaur27
                return false;
            }
        }

        public bool UseProgressNoteUsingOutlook(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseProgressNoteUsingOutlook(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseProgressNoteUsingOutlook.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
        /// <summary>
        /// RMA-78412 mahmed37 starts
        /// ///		This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseClientProgram() method.	
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        /// <returns>True/False for success or failure of the function</returns>
        public bool UseClientProgram(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseClientProgram(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseClientProgram.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
        /// RMA-78412 mahmed37 ends
        public bool UseIBMFASSystem(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseIBMFASSystem(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseIBMFASSystem.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// RMA-83589 pmadan2 starts
        /// This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseCopart() method.	
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        public bool UseCopart(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseCopart(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseCopart.Err", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

         /// <summary>
        /// RMA-86623 mnaushad starts
        /// This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseVerisk() method.	
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        public bool UseVerisk(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseVerisk(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseVerisk.Err", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// ivans starts
        /// This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseIvans() method.	
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        public bool UseIvans(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseIvans(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseIvans.Err", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
        // ivans ends
        
        /// <summary>
        /// This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseWorkflow() method.	
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        public bool UseWorkflow(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseWorkflow(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseWorkflow.Err", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseFrancoSignor() method.	
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        public bool UseFrancoSignor(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseFrancoSignor(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseFrancoSignor.Err", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// This method is a wrapper to Claims.Application.RMUtilities.SystemParameter.UseRiskStream() method.	
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        public bool UseRiskStream(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SystemParameter objSys = null;
            try
            {
                objSys = new SystemParameter(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objSys.UseRiskStream(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SystemParameterAdaptor.UseRiskStream.Err", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
    }
}