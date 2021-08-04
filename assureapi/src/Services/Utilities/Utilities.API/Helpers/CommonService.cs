namespace Utilities.API.Helpers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Xml;
    using Utilities.Infrastructure;
    using Claims.Common;
    using Claims.Models;
    using Claims.Security;
    using Utilities.Application.Models;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Utilities.Infrastructure.Common;
    using Utilities.Application;

    public class CommonService : ICommonService
    {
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
        /// The file provider.
        /// </summary>
        private IFileProvider fileProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommonService"/> class.
        /// Static constructor for the Web Service to load all Business Adaptors
        /// initialize Session values etc.
        /// </summary>
        public CommonService(IConfiguration configJson, IConnectionStringProvider connectionStringProvider, IFileProvider fileProvider)
        {
            try
            {
                if (m_AdaptorCache.Count == 0)
                {
                    List<ClaimsAdaptor> lstRMExtensibilityAdaptors = new List<ClaimsAdaptor>();
                    configJson.GetSection("ClaimsExtensibilityAdaptors").Bind(lstRMExtensibilityAdaptors);
                    BuildAdaptorCache(lstRMExtensibilityAdaptors, true);
                }

                configKeys = configJson;
                ConnectionStringKeys = connectionStringProvider.GetConnectionStrings();
                this.fileProvider = fileProvider;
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
        private static void BuildAdaptorCache(List<ClaimsAdaptor> rmAdaptersList, bool isExtensibility)
        {
            ClaimsAdaptor adaptor;
            foreach (var x in rmAdaptersList)
            {
                adaptor = new ClaimsAdaptor();
                adaptor.Name = x.Name;
                adaptor.Assembly = x.Assembly;
                adaptor.Class = x.Class;
                adaptor.Method = x.Method;
                adaptor.BypassSecurity = x.BypassSecurity;
                m_AdaptorCache.Add(adaptor.Name, adaptor);
            }
        }

        public string ProcessRequest(string xmlRequest, UserLogin userLogin)
        {
            XmlDocument xmlDocRequest = new XmlDocument();
            XmlDocument xmlDocResponse = new XmlDocument();
            xmlDocRequest.LoadXml(xmlRequest);
            xmlDocResponse = ProcessRequest(xmlDocRequest, userLogin);

            return xmlDocResponse.OuterXml;
        }

        /// <summary>
        /// Processes the input from the Presentation Layer and generates the appropriate output
        /// </summary>
        /// <param name="xmlRequest">XML Document containing the presentation layer request content</param>
        /// <returns>XMLDocument containing all of the appropriate logic to be used by the Presentation Layer</returns>
        private XmlDocument ProcessRequest(XmlDocument xmlRequest, UserLogin m_userLogin)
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
            this.GetClientId(xmlClient, out iClientId);

            BusinessAdaptorErrors systemErrors = new BusinessAdaptorErrors(iClientId);
            xmlFunction = (XmlElement)xmlRequest.SelectSingleNode("/Message/Call/Function");
            if (xmlFunction == null)
            {
                systemErrors.Add("Riskmaster.WebService.Common.MalformedEnvelope",
                    Globalization.GetString("Riskmaster.WebService.Common.MalformedEnvelope", iClientId),
                    BusinessAdaptorErrorType.SystemError);
                return formatOutputXML(null, false, systemErrors);
            }

            functionName = xmlFunction.InnerText;

            xmlIn = (XmlElement)xmlRequest.SelectSingleNode("/Message/Document/*");
            if (xmlIn == null)
            {
                systemErrors.Add("Riskmaster.WebService.Common.MalformedEnvelope",
                    Globalization.GetString("Riskmaster.WebService.Common.MalformedEnvelope", iClientId),
                    BusinessAdaptorErrorType.SystemError);
                return formatOutputXML(null, false, systemErrors);
            }

            xmlAuth = (XmlElement)xmlRequest.SelectSingleNode("/Message/Authorization");
            if (xmlAuth == null)
            {
                systemErrors.Add("Riskmaster.WebService.Common.MalformedEnvelope",
                    Globalization.GetString("Riskmaster.WebService.Common.MalformedEnvelope", iClientId),
                    BusinessAdaptorErrorType.SystemError);

                return this.formatOutputXML(null, false, systemErrors);
            }

            ClaimsAdaptor adaptor;

            if (m_AdaptorCache.Contains(functionName))
            {
                adaptor = m_AdaptorCache.Cast<ClaimsAdaptor>().FirstOrDefault(x => x.Name.Equals(functionName));
            }
            else
            {
                adaptor = new ClaimsAdaptor();
                adaptor.Name = functionName;
                adaptor.Assembly = "Utilities.Infrastructure.dll";
                adaptor.Class = $"Utilities.Infrastructure.{functionName.Split('.').First()}";
                adaptor.Method = functionName.Split('.').Last();
                adaptor.BypassSecurity = false;
            }

            BusinessAdaptorErrors errOut = null;
            object obj = null;

            try
            {
                Assembly a = Assembly.LoadFrom(AppDomain.CurrentDomain.BaseDirectory + adaptor.Assembly);
                if (a == null)
                {
                    systemErrors.Add("Riskmaster.WebService.Common.ErrorLoadingAssembly",
                        Globalization.GetString("Riskmaster.WebService.Common.ErrorLoadingAssembly", iClientId),
                        BusinessAdaptorErrorType.SystemError);
                    return formatOutputXML(null, false, systemErrors);
                }

                Type t = a.GetType(adaptor.Class);
                if (t == null)
                {
                    systemErrors.Add("Riskmaster.WebService.Common.ClassNotFound",
                        Globalization.GetString("Riskmaster.WebService.Common.ClassNotFound", iClientId),
                        BusinessAdaptorErrorType.SystemError);
                    return formatOutputXML(null, false, systemErrors);
                }

                obj = Activator.CreateInstance(t);
                if (obj == null)
                {
                    systemErrors.Add("Riskmaster.WebService.Common.CreateInstanceFailed",
                        Globalization.GetString("Riskmaster.WebService.Common.CreateInstanceFailed", iClientId),
                        BusinessAdaptorErrorType.SystemError);
                    return formatOutputXML(null, false, systemErrors);
                }
            }
            catch (Exception e)
            {
                systemErrors.Add("Riskmaster.WebService.Common.ClassCreationException",
                    Globalization.GetString("Riskmaster.WebService.Common.ClassCreationException", iClientId),
                    BusinessAdaptorErrorType.SystemError);

                systemErrors.Add(e, BusinessAdaptorErrorType.SystemError);
                return formatOutputXML(null, false, systemErrors);
            }

            CheckByPassSecurity(iClientId, adaptor.BypassSecurity, obj, m_userLogin);

            BusinessAdaptorMethod methodDelegate = null;

            try
            {
                methodDelegate = (BusinessAdaptorMethod)BusinessAdaptorMethod.CreateDelegate(typeof(BusinessAdaptorMethod), obj, adaptor.Method, true);
                if (methodDelegate == null)
                {
                    systemErrors.Add("Riskmaster.WebService.Common.CannotCreateDelegate",
                        Globalization.GetString("Riskmaster.WebService.Common.CannotCreateDelegate", iClientId),
                        BusinessAdaptorErrorType.SystemError);

                    return formatOutputXML(null, false, systemErrors);
                }
            }
            catch (Exception e)
            {
                systemErrors.Add("Riskmaster.WebService.Common.CannotCreateDelegate",
                    Globalization.GetString("Riskmaster.WebService.Common.CannotCreateDelegate", iClientId),
                    BusinessAdaptorErrorType.SystemError);

                systemErrors.Add(e, BusinessAdaptorErrorType.SystemError);

                return formatOutputXML(null, false, systemErrors);
            }

            bool bResult = false;
            errOut = new BusinessAdaptorErrors(m_userLogin, iClientId);
            xmlOut = new XmlDocument();
            XmlDocument xmlTmp = new XmlDocument();
            xmlTmp.LoadXml(xmlIn.OuterXml);

            bResult = methodDelegate(xmlTmp, ref xmlOut, ref errOut);
            if (errOut.Count > 0)
            {
                throw errOut[0].oException;
            }

            try
            {
                xmlOutEnvelope = this.formatOutputXML(xmlOut, bResult, errOut);
            }
            catch (Exception e)
            {
                systemErrors.Add("Riskmaster.WebService.Common.ErrorFormattingResultEnvelope", Globalization.GetString("Riskmaster.WebService.Common.ErrorFormattingResultEnvelope", iClientId), BusinessAdaptorErrorType.SystemError);
                systemErrors.Add(e, BusinessAdaptorErrorType.SystemError);
                return this.formatOutputXML(null, false, systemErrors);
            }

            return xmlOutEnvelope;
        }

        private void CheckByPassSecurity(int clientId, bool isBypassSecurity,object obj, UserLogin m_userLogin)
        {
            if (!isBypassSecurity)
            {
                BusinessAdaptorErrors systemErrors = new BusinessAdaptorErrors(m_userLogin, clientId);
                IBusinessAdaptor pBusAdaptor = obj as IBusinessAdaptor;

                if (pBusAdaptor != null && m_userLogin != null)
                {
                    pBusAdaptor.SetSecurityInfo(m_userLogin, clientId, configKeys, ConnectionStringKeys);
                }
            }
            else
            {
                IBusinessAdaptor pBusAdaptor = obj as IBusinessAdaptor;
                if (pBusAdaptor != null)
                {
                    pBusAdaptor.SetSecurityInfo(null, clientId, configKeys, ConnectionStringKeys);
                }
            }
        }

        private void GetClientId(XmlElement xmlClient, out int iClientId)
        {
            if (xmlClient != null && !string.IsNullOrEmpty(xmlClient.InnerText))
            {
                iClientId = int.Parse(xmlClient.InnerText);
            }

            iClientId = 0;
        }

        private XmlDocument formatOutputXML(XmlDocument xmlOut, bool bCallResult, BusinessAdaptorErrors errors)
        {
            // Create output envelope doc and root node (ResultMessage)
            XmlDocument xmlOutEnv = new XmlDocument();
            XmlElement xmlRoot = xmlOutEnv.CreateElement("ResultMessage");
            xmlOutEnv.AppendChild(xmlRoot);

            // Add errors
            formatErrorXML(xmlOutEnv, xmlRoot, bCallResult, errors);

            // Add output document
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
            XmlElement xmlErrRoot = xmlDoc.CreateElement("MsgStatus");
            xmlRoot.AppendChild(xmlErrRoot);

            // Add overall result status
            xmlElement = xmlDoc.CreateElement("MsgStatusCd");

            xmlElement.InnerText = bCallResult ? "Success" : "Error";

            xmlErrRoot.AppendChild(xmlElement);

            if (errors != null)
            {
                // Check if both Errors and Warnings are present in Error Collection
                bool bIsError = false;
                bool bIsWarning = false;
                foreach (BusinessAdaptorError err in errors)
                {
                    bIsError = this.GetWarnings(err);
                }

                foreach (BusinessAdaptorError err in errors)
                {
                    if (this.IsWarning(bIsError, bIsWarning, err))
                        continue;
                    // ... add individual error messages/warnings (if no errors, there will still be an empty ExtendedStatus element)
                    xmlMsgsRoot = xmlDoc.CreateElement("ExtendedStatus");
                    xmlErrRoot.AppendChild(xmlMsgsRoot);

                    if (err.oException == null)
                    {  // non-Exception case - use what is in ErrorCode and ErrorDescription directly.
                        // ... add error code/number
                        xmlElement = xmlDoc.CreateElement("ExtendedStatusCd");
                        xmlElement.InnerText = err.ErrorCode;
                        xmlMsgsRoot.AppendChild(xmlElement);

                        // ... add error description
                        xmlElement = xmlDoc.CreateElement("ExtendedStatusDesc");
                        xmlElement.InnerText = err.ErrorDescription.Replace("~~BlankKey", "");
                        xmlMsgsRoot.AppendChild(xmlElement);
                    }  // non-Exception case
                    else
                    {
                        // Exception case Determine error code - assembly + exception type
                        xmlElement = xmlDoc.CreateElement("ExtendedStatusCd");
                        xmlElement.InnerText = string.Format("{0}.{1}", err.oException.Source, err.oException.GetType().Name);
                        xmlMsgsRoot.AppendChild(xmlElement);

                        // ... add error description
                        xmlElement = xmlDoc.CreateElement("ExtendedStatusDesc");

                        // In case the Key is not present in DB, and while throwing the error back to CommonWebService, if an exception is also sent, then it used to check if the 
                        // the Error Description is blank, then it used to display the exception message. But now as we are sending the key, it was failing that condition.
                        // So now checking if the message ends with this token we are displaying the Exception Message
                        xmlElement.InnerText = this.ErrorMessageDescription(err);

                        xmlMsgsRoot.AppendChild(xmlElement);
                    }

                    // ...add error type
                    xmlElement = xmlDoc.CreateElement("ExtendedMsgType");
                    xmlElement.InnerText = this.GetErrorType(err);
                    xmlMsgsRoot.AppendChild(xmlElement);
                }
            }
        }

        private string GetErrorType(BusinessAdaptorError err)
        {
            switch (err.ErrorType)
            {
                case BusinessAdaptorErrorType.SystemError:
                    return "SystemError";
                case BusinessAdaptorErrorType.Error:
                    return "Error";
                case BusinessAdaptorErrorType.Warning:
                    return "Warning";
                case BusinessAdaptorErrorType.Message:
                    return "Message";
                case BusinessAdaptorErrorType.PopupMessage:
                    return "PopupMessage";
                default:
                    // TODO   - What to do if not a standard error code?
                    break;
            };
            return string.Empty;
        }

        /// <summary>
        /// ErrorMessage Description.
        /// </summary>
        /// <param name="err">Business Adaptor Error.</param>
        /// <returns>Error Description.</returns>
        private string ErrorMessageDescription(BusinessAdaptorError err)
        {
            if (!string.IsNullOrEmpty(err.ErrorDescription) && !err.ErrorDescription.EndsWith("~~BlankKey"))
            {
                return err.ErrorDescription;
            }
            else
            {
                return err.oException.Message.Replace("~~BlankKey", "");
            }
        }

        /// <summary>
        /// Get Warnings.
        /// </summary>
        /// <param name="err">Business Adaptor Error.</param>
        /// <returns>bool.</returns>
        private bool GetWarnings(BusinessAdaptorError err)
        {
            if (err.ErrorType == BusinessAdaptorErrorType.Error || err.ErrorType == BusinessAdaptorErrorType.SystemError)
            {
                return true;
            }

            if (err.ErrorType == BusinessAdaptorErrorType.Message || err.ErrorType == BusinessAdaptorErrorType.Warning)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// IsWarning.
        /// </summary>
        /// <param name="bIsError">Is Error.</param>
        /// <param name="bIsWarning">Is Warning.</param>
        /// <param name="err">Error.</param>
        /// <returns>bool warning.</returns>
        private bool IsWarning(bool bIsError, bool bIsWarning, BusinessAdaptorError err)
        {
            return bIsError && bIsWarning && err.ErrorType == BusinessAdaptorErrorType.Warning;
        }
    }
}
