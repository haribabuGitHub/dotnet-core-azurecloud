using Claims.BusinessAdaptor.Common;
using Claims.Common;
using Claims.Security;
using Claims.UtilitiesAPI.Models;
using Claims.Model;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Xml;

namespace Claims.UtilitiesAPI.Helpers
{
    public class CommonService
    {
        /// <summary>
        /// The user login
        /// </summary>
        private UserLogin m_userLogin = null;

        /// <summary>
        /// Hash table to get Utilities Configuration
        /// </summary>
        private static Hashtable m_AdaptorCache = new Hashtable();

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings ConnectionStringKeys;

        /// <summary>
        /// Static constructor for the Web Service to load all Business Adaptors
        /// initialize Session values etc.
        /// </summary>
        public CommonService(UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStrings)
        {
            try
            {
                if (m_AdaptorCache.Count == 0)
                {
                    List<RMAdaptors> lstRMAdaptors = new List<RMAdaptors>();

                    List<RMAdaptors> adaptorList = new List<RMAdaptors>();
                    configJson.GetSection("RMAdaptors").Bind(adaptorList);

                    List<RMAdaptors> lstRMExtensibilityAdaptors = new List<RMAdaptors>();
                    configJson.GetSection("RMExtensibilityAdaptors").Bind(lstRMExtensibilityAdaptors);

                    BuildAdaptorCache(adaptorList, false);
                    BuildAdaptorCache(lstRMExtensibilityAdaptors, true);
                }

                m_userLogin = userLogin;
                configKeys = configJson;
                ConnectionStringKeys = connectionStrings;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Builds the Adaptor Hash Table based on the currently configured 
        /// RISKMASTER Adaptors in RiskmasterAdaptors.config
        /// </summary>
        /// <param name="rmAdapters">collection of RMAdapter Elements</param>
        /// <param name="IsExtensibility">boolean indicating whether or not the adapters
        /// collection are Extensibility adapters</param>
        private static void BuildAdaptorCache(List<RMAdaptors> rmAdaptersList, bool IsExtensibility)
        {
            RMAdaptors adaptor;
            foreach (var x in rmAdaptersList)
            {
                adaptor = new RMAdaptors();
                adaptor.Name = x.Name;
                adaptor.Assembly = x.Assembly;
                adaptor.Class = x.Class;
                adaptor.Method = x.Method;
                adaptor.BypassSecurity = x.BypassSecurity;

                if (IsExtensibility)
                {
                    if (m_AdaptorCache.Contains(adaptor.Name))
                    {
                        m_AdaptorCache.Remove(adaptor.Name);
                    }
                }

                m_AdaptorCache.Add(adaptor.Name, adaptor);
            }
        }
        public string ProcessRequest(string xmlRequest)
        {
            XmlDocument xmlDocRequest = new XmlDocument();
            XmlDocument xmlDocResponse = new XmlDocument();
            xmlDocRequest.LoadXml(xmlRequest);
            xmlDocResponse = ProcessRequest(xmlDocRequest);

            return xmlDocResponse.OuterXml;
        }

        /// <summary>
        /// Processes the input from the Presentation Layer and generates the appropriate output
        /// </summary>
        /// <param name="xmlRequest">XML Document containing the presentation layer request content</param>
        /// <returns>XMLDocument containing all of the appropriate logic to be used by the Presentation Layer</returns>
        internal XmlDocument ProcessRequest(XmlDocument xmlRequest)
        {
            XmlDocument xmlOutEnvelope = null;
            XmlElement xmlIn = null;
            XmlDocument xmlOut = null;
            XmlElement xmlAuth = null;
            XmlElement xmlFunction = null;
            XmlNamespaceManager nsNamespace = null;
            string functionName;
            string sessionKeySupplied = string.Empty;
            int iClientId = 0;

            XmlElement xmlClient = (XmlElement)xmlRequest.SelectSingleNode("/Message/ClientId");
            if (xmlClient != null && !string.IsNullOrEmpty(xmlClient.InnerText))
            {
                iClientId = int.Parse(xmlClient.InnerText);
            }

            BusinessAdaptorErrors systemErrors = new BusinessAdaptorErrors(iClientId);
            xmlFunction = (XmlElement)xmlRequest.SelectSingleNode("/Message/Call/Function");
            if (xmlFunction == null)
            {
                systemErrors.Add("Riskmaster.WebService.Common.MalformedEnvelope",
                    Globalization.GetString("Riskmaster.WebService.Common.MalformedEnvelope", iClientId),
                    BusinessAdaptorErrorType.SystemError);

                //ServiceLogger.LogErrors(string.Empty, systemErrors, iClientId);

                return formatOutputXML(null, false, systemErrors);
            }
            functionName = xmlFunction.InnerText;

            xmlIn = (XmlElement)xmlRequest.SelectSingleNode("/Message/Document/*");
            if (xmlIn == null)
            {
                systemErrors.Add("Riskmaster.WebService.Common.MalformedEnvelope",
                    Globalization.GetString("Riskmaster.WebService.Common.MalformedEnvelope", iClientId),
                    BusinessAdaptorErrorType.SystemError);

                //ServiceLogger.LogErrors(functionName, systemErrors, iClientId);

                return formatOutputXML(null, false, systemErrors);
            }

            xmlAuth = (XmlElement)xmlRequest.SelectSingleNode("/Message/Authorization");
            if (xmlAuth == null)
            {
                systemErrors.Add("Riskmaster.WebService.Common.MalformedEnvelope",
                    Globalization.GetString("Riskmaster.WebService.Common.MalformedEnvelope", iClientId),
                    BusinessAdaptorErrorType.SystemError);

                //ServiceLogger.LogErrors(functionName, systemErrors, iClientId);

                return formatOutputXML(null, false, systemErrors);
            }

            if (!m_AdaptorCache.Contains(functionName))
            {
                systemErrors.Add("Riskmaster.WebService.Common.AdaptorLookupFailed",
                    Globalization.GetString("Riskmaster.WebService.Common.AdaptorLookupFailed", iClientId),
                    BusinessAdaptorErrorType.SystemError);

                //ServiceLogger.LogErrors(functionName, systemErrors, iClientId);

                return formatOutputXML(null, false, systemErrors);
            }

            RMAdaptors adaptor = (RMAdaptors)m_AdaptorCache[functionName];
            BusinessAdaptorErrors errOut = null;
            Object obj = null;

            try
            {
                Assembly a = Assembly.LoadFrom(AppDomain.CurrentDomain.BaseDirectory + adaptor.Assembly);
                if (a == null)
                {
                    systemErrors.Add("Riskmaster.WebService.Common.ErrorLoadingAssembly",
                        Globalization.GetString("Riskmaster.WebService.Common.ErrorLoadingAssembly", iClientId),
                        BusinessAdaptorErrorType.SystemError);

                    //ServiceLogger.LogErrors(functionName, systemErrors, iClientId);

                    return formatOutputXML(null, false, systemErrors);
                }

                Type t = a.GetType(adaptor.Class);
                if (t == null)
                {
                    systemErrors.Add("Riskmaster.WebService.Common.ClassNotFound",
                        Globalization.GetString("Riskmaster.WebService.Common.ClassNotFound", iClientId),
                        BusinessAdaptorErrorType.SystemError);

                    //ServiceLogger.LogErrors(functionName, systemErrors, iClientId);

                    return formatOutputXML(null, false, systemErrors);
                }

                obj = Activator.CreateInstance(t);
                if (obj == null)
                {
                    systemErrors.Add("Riskmaster.WebService.Common.CreateInstanceFailed",
                        Globalization.GetString("Riskmaster.WebService.Common.CreateInstanceFailed", iClientId),
                        BusinessAdaptorErrorType.SystemError);

                    //ServiceLogger.LogErrors(functionName, systemErrors, iClientId);

                    return formatOutputXML(null, false, systemErrors);
                }
            }
            catch (Exception e)
            {
                systemErrors.Add("Riskmaster.WebService.Common.ClassCreationException",
                    Globalization.GetString("Riskmaster.WebService.Common.ClassCreationException", iClientId),
                    BusinessAdaptorErrorType.SystemError);

                systemErrors.Add(e, BusinessAdaptorErrorType.SystemError);

                //ServiceLogger.LogErrors(functionName, systemErrors, iClientId);

                return formatOutputXML(null, false, systemErrors);
            }

            if (!adaptor.BypassSecurity)
            {
                sessionKeySupplied = xmlAuth.InnerText;
                SessionManager oSession = SessionManager.LoadSession(sessionKeySupplied, iClientId, ConnectionStringKeys);
                if (oSession == null) // If user not in session'
                {
                    throw new Exception(Globalization.GetString("Riskmaster.WebService.Common.CallerNotAuthorized", iClientId));
                }
                else
                {
                    //oUserLogin = new UserLogin("csc", "RMA_POLICY", iClientId, ConnectionStringKeys.RMXSecurity);                    
                    //oUserLogin = new UserLogin(iClientId, ConnectionStringKeys.RMXSecurity);
                    //oUserLogin = (UserLogin)Utilities.BinaryDeserialize(oSession.GetBinaryItem(AppConstants.SESSION_OBJ_USER));

                    systemErrors = new BusinessAdaptorErrors(m_userLogin, iClientId);
                    IBusinessAdaptor pBusAdaptor = obj as IBusinessAdaptor;

                    if (pBusAdaptor != null)
                    {
                        if (m_userLogin != null)
                            pBusAdaptor.SetSecurityInfo(m_userLogin, iClientId, configKeys, ConnectionStringKeys);
                        
                        if (oSession != null)
                        {
                            pBusAdaptor.SetSessionObject(oSession);
                        }
                    }
                }
            }
            else
            {
                IBusinessAdaptor pBusAdaptor = obj as IBusinessAdaptor;
                if (pBusAdaptor != null)
                {
                    pBusAdaptor.SetSecurityInfo(null, iClientId, configKeys, ConnectionStringKeys);
                }
            }

            BusinessAdaptorMethod methodDelegate = null;


            try
            {
                methodDelegate = (BusinessAdaptorMethod)BusinessAdaptorMethod.CreateDelegate(typeof(BusinessAdaptorMethod), obj, adaptor.Method, true);
                if (methodDelegate == null)
                {
                    systemErrors.Add("Riskmaster.WebService.Common.CannotCreateDelegate",
                        Globalization.GetString("Riskmaster.WebService.Common.CannotCreateDelegate", iClientId),
                        BusinessAdaptorErrorType.SystemError);

                    //ServiceLogger.LogErrors(functionName, systemErrors, iClientId);

                    return formatOutputXML(null, false, systemErrors);
                }
            }
            catch (Exception e)
            {
                systemErrors.Add("Riskmaster.WebService.Common.CannotCreateDelegate",
                    Globalization.GetString("Riskmaster.WebService.Common.CannotCreateDelegate", iClientId),
                    BusinessAdaptorErrorType.SystemError);

                systemErrors.Add(e, BusinessAdaptorErrorType.SystemError);

                //ServiceLogger.LogErrors(functionName, systemErrors, iClientId);

                return formatOutputXML(null, false, systemErrors);
            }

            bool bResult = false;
            try
            {
                errOut = new BusinessAdaptorErrors(m_userLogin, iClientId);
                xmlOut = new XmlDocument();
                XmlDocument xmlTmp = new XmlDocument();
                xmlTmp.LoadXml(xmlIn.OuterXml);

                bResult = methodDelegate(xmlTmp, ref xmlOut, ref errOut);
            }
            catch (Exception e)
            {
                systemErrors.Add(e, BusinessAdaptorErrorType.SystemError);

                //ServiceLogger.LogErrors(functionName, systemErrors, iClientId);

                return formatOutputXML(null, false, systemErrors);
            }

            try
            {
                xmlOutEnvelope = formatOutputXML(xmlOut, bResult, errOut);
            }
            catch (Exception e)
            {
                systemErrors.Add("Riskmaster.WebService.Common.ErrorFormattingResultEnvelope",
                    Globalization.GetString("Riskmaster.WebService.Common.ErrorFormattingResultEnvelope", iClientId),
                    BusinessAdaptorErrorType.SystemError);
                systemErrors.Add(e, BusinessAdaptorErrorType.SystemError);

                //ServiceLogger.LogErrors(functionName, systemErrors, iClientId);

                return formatOutputXML(null, false, systemErrors);
            }

            //ServiceLogger.LogErrors(functionName, errOut, iClientId);

            return xmlOutEnvelope;
        }

        private XmlDocument formatOutputXML(XmlDocument xmlOut, bool bCallResult, BusinessAdaptorErrors errors)
        {
            // Create output envelope doc and root node (ResultMessage)
            XmlDocument xmlOutEnv = new XmlDocument();
            // JP TMP 01.18.2006   XmlElement xmlRoot = xmlOutEnv.CreateElement("ResultMessage", XML_NAMESPACE);
            XmlElement xmlRoot = xmlOutEnv.CreateElement("ResultMessage");
            xmlOutEnv.AppendChild(xmlRoot);

            // Add errors
            formatErrorXML(xmlOutEnv, xmlRoot, bCallResult, errors);

            // Add output document
            // JP TMP 01.18.2006   XmlElement xmlDocEnv = xmlOutEnv.CreateElement("Document", XML_NAMESPACE);
            XmlElement xmlDocEnv = xmlOutEnv.CreateElement("Document");
            xmlRoot.AppendChild(xmlDocEnv);

            if (xmlOut != null)  // output doc can be null if error occurred - but <Document/> element still needs to be in place
                xmlDocEnv.InnerXml = xmlOut.OuterXml;

            // Return output envelope
            return xmlOutEnv;
        }

        private void formatErrorXML(XmlDocument xmlDoc, XmlElement xmlRoot, bool bCallResult, BusinessAdaptorErrors errors)
        {
            XmlElement xmlElement = null;
            XmlElement xmlMsgsRoot = null;

            // Create error root element (MsgStatus)
            // JP TMP 01.18.2006   XmlElement xmlErrRoot = xmlDoc.CreateElement("MsgStatus", XML_NAMESPACE);
            XmlElement xmlErrRoot = xmlDoc.CreateElement("MsgStatus");
            xmlRoot.AppendChild(xmlErrRoot);

            // Add overall result status
            // JP TMP 01.18.2006   xmlElement = xmlDoc.CreateElement("MsgStatusCd", XML_NAMESPACE);
            xmlElement = xmlDoc.CreateElement("MsgStatusCd");
            if (bCallResult)
                xmlElement.InnerText = "Success";
            else
                xmlElement.InnerText = "Error";

            xmlErrRoot.AppendChild(xmlElement);

            if (errors != null)
            {
                // Check if both Errors and Warnings are present in Error Collection
                bool bIsError = false;
                bool bIsWarning = false;
                foreach (BusinessAdaptorError err in errors)
                {
                    if (err.ErrorType == BusinessAdaptorErrorType.Error || err.ErrorType == BusinessAdaptorErrorType.SystemError)
                        bIsError = true;
                    if (err.ErrorType == BusinessAdaptorErrorType.Message || err.ErrorType == BusinessAdaptorErrorType.Warning)
                        bIsWarning = true;
                }
                foreach (BusinessAdaptorError err in errors)
                {
                    if (bIsError && bIsWarning && err.ErrorType == BusinessAdaptorErrorType.Warning)
                        continue;
                    // ... add individual error messages/warnings (if no errors, there will still be an empty ExtendedStatus element)
                    // JP TMP 01.18.2006   xmlMsgsRoot = xmlDoc.CreateElement("ExtendedStatus", XML_NAMESPACE);
                    xmlMsgsRoot = xmlDoc.CreateElement("ExtendedStatus");
                    xmlErrRoot.AppendChild(xmlMsgsRoot);

                    if (err.oException == null)
                    {  // non-Exception case - use what is in ErrorCode and ErrorDescription directly.
                        // ... add error code/number
                        // JP TMP 01.18.2006   xmlElement = xmlDoc.CreateElement("ExtendedStatusCd", XML_NAMESPACE);
                        xmlElement = xmlDoc.CreateElement("ExtendedStatusCd");
                        xmlElement.InnerText = err.ErrorCode;
                        xmlMsgsRoot.AppendChild(xmlElement);

                        // ... add error description
                        // JP TMP 01.18.2006   xmlElement = xmlDoc.CreateElement("ExtendedStatusDesc", XML_NAMESPACE);
                        xmlElement = xmlDoc.CreateElement("ExtendedStatusDesc");
                        // RMA 6444 - Remove the token if present
                        xmlElement.InnerText = err.ErrorDescription.Replace("~~BlankKey", "");
                        xmlMsgsRoot.AppendChild(xmlElement);
                    }  // non-Exception case
                    else
                    {  // Exception case
                        // Determine error code - assembly + exception type
                        // JP TMP 01.18.2006   xmlElement = xmlDoc.CreateElement("ExtendedStatusCd", XML_NAMESPACE);
                        xmlElement = xmlDoc.CreateElement("ExtendedStatusCd");
                        xmlElement.InnerText = String.Format("{0}.{1}", err.oException.Source, err.oException.GetType().Name);
                        xmlMsgsRoot.AppendChild(xmlElement);

                        // ... add error description
                        // JP TMP 01.18.2006   xmlElement = xmlDoc.CreateElement("ExtendedStatusDesc", XML_NAMESPACE);
                        xmlElement = xmlDoc.CreateElement("ExtendedStatusDesc");

                        // RMA 6444 - In case the Key is not present in DB, and while throwing the error back to CommonWebService, if an exception is also sent, then it used to check if the 
                        // the Error Description is blank, then it used to display the exception message. But now as we are sending the key, it was failing that condition.
                        // So now checking if the message ends with this token we are displaying the Exception Message
                        if (!string.IsNullOrEmpty(err.ErrorDescription) && !err.ErrorDescription.EndsWith("~~BlankKey"))
                            xmlElement.InnerText = err.ErrorDescription;
                        else
                            xmlElement.InnerText = err.oException.Message.Replace("~~BlankKey", "");

                        xmlMsgsRoot.AppendChild(xmlElement);
                    }  // Exception case

                    // ...add error type
                    // JP TMP 01.18.2006   xmlElement = xmlDoc.CreateElement("ExtendedMsgType", XML_NAMESPACE);
                    xmlElement = xmlDoc.CreateElement("ExtendedMsgType");
                    switch (err.ErrorType)
                    {
                        case BusinessAdaptorErrorType.SystemError:
                            xmlElement.InnerText = "SystemError";
                            break;
                        case BusinessAdaptorErrorType.Error:
                            xmlElement.InnerText = "Error";
                            break;
                        case BusinessAdaptorErrorType.Warning:
                            xmlElement.InnerText = "Warning";
                            break;
                        case BusinessAdaptorErrorType.Message:
                            xmlElement.InnerText = "Message";
                            break;
                        case BusinessAdaptorErrorType.PopupMessage:
                            xmlElement.InnerText = "PopupMessage";
                            break;
                        default:
                            // TODO   - What to do if not a standard error code?
                            break;
                    };
                    xmlMsgsRoot.AppendChild(xmlElement);
                }
            }

        }
    }
}
