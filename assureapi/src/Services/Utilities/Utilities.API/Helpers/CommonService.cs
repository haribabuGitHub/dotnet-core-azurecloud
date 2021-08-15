// <copyright file="CommonService.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Xml;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// The common service.
    /// </summary>
    public class CommonService : ICommonService
    {
        /// <summary>
        /// Hash table to get Utilities Configuration.
        /// </summary>
        private static readonly Hashtable AdaptorCache = new Hashtable();

        /// <summary>
        /// Configurations.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommonService"/> class.
        /// </summary>
        /// <param name="configJson">Configuration keys.</param>
        /// <param name="connectionStringProvider">Connection string provider.</param>
        public CommonService(IConfiguration configJson, IConnectionStringProvider connectionStringProvider)
        {
            try
            {
                if (AdaptorCache.Count == 0)
                {
                    List<ClaimsAdaptor> lstRMExtensibilityAdaptors = new List<ClaimsAdaptor>();
                    configJson.GetSection("ClaimsExtensibilityAdaptors").Bind(lstRMExtensibilityAdaptors);
                    BuildAdaptorCache(lstRMExtensibilityAdaptors);
                }

                this.configKeys = configJson;
                this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }

        /// <summary>
        /// Process the request.
        /// </summary>
        /// <param name="xmlRequest">The xml request.</param>
        /// <param name="userLogin">User login object.</param>
        /// <returns>The xml response.</returns>
        public string ProcessRequest(string xmlRequest, UserLogin userLogin)
        {
            XmlDocument xmlDocRequest = new XmlDocument();
            XmlDocument xmlDocResponse;
            xmlDocRequest.LoadXml(xmlRequest);
            xmlDocResponse = this.ProcessRequest(xmlDocRequest, userLogin);

            return xmlDocResponse.OuterXml;
        }

        /// <summary>
        /// Builds the Adaptor Hash Table based on the currently configured.
        /// </summary>
        /// <param name="rmAdaptersList">collection of RMAdapter Elements.</param>
        private static void BuildAdaptorCache(List<ClaimsAdaptor> rmAdaptersList)
        {
            ClaimsAdaptor adaptor;
            foreach (var x in rmAdaptersList)
            {
                adaptor = new ClaimsAdaptor
                {
                    Name = x.Name,
                    Assembly = x.Assembly,
                    Class = x.Class,
                    Method = x.Method,
                    BypassSecurity = x.BypassSecurity,
                };
                AdaptorCache.Add(adaptor.Name, adaptor);
            }
        }

        /// <summary>
        /// Processes the input from the Presentation Layer and generates the appropriate output.
        /// </summary>
        /// <param name="xmlRequest">XML Document containing the presentation layer request content.</param>
        /// <returns>XMLDocument containing all of the appropriate logic to be used by the Presentation Layer.</returns>
        private XmlDocument ProcessRequest(XmlDocument xmlRequest, UserLogin m_userLogin)
        {
            XmlDocument xmlOutEnvelope = null;
            XmlElement xmlIn = null;
            XmlDocument xmlOut = null;
            XmlElement xmlAuth = null;
            XmlElement xmlFunction = null;
            string functionName;

            XmlElement xmlClient = (XmlElement)xmlRequest.SelectSingleNode("/Message/ClientId");
            this.GetClientId(xmlClient, out int iClientId);

            BusinessAdaptorErrors systemErrors = new BusinessAdaptorErrors(iClientId);
            xmlFunction = (XmlElement)xmlRequest.SelectSingleNode("/Message/Call/Function");
            if (xmlFunction == null)
            {
                systemErrors.Add(
                    "Riskmaster.WebService.Common.MalformedEnvelope",
                    Globalization.GetString("Riskmaster.WebService.Common.MalformedEnvelope", iClientId),
                    BusinessAdaptorErrorType.SystemError);
                return this.FormatOutputXML(null, false, systemErrors);
            }

            functionName = xmlFunction.InnerText;

            xmlIn = (XmlElement)xmlRequest.SelectSingleNode("/Message/Document/*");
            if (xmlIn == null)
            {
                systemErrors.Add(
                    "Riskmaster.WebService.Common.MalformedEnvelope",
                    Globalization.GetString("Riskmaster.WebService.Common.MalformedEnvelope", iClientId),
                    BusinessAdaptorErrorType.SystemError);
                return this.FormatOutputXML(null, false, systemErrors);
            }

            xmlAuth = (XmlElement)xmlRequest.SelectSingleNode("/Message/Authorization");
            if (xmlAuth == null)
            {
                systemErrors.Add(
                    "Riskmaster.WebService.Common.MalformedEnvelope",
                    Globalization.GetString("Riskmaster.WebService.Common.MalformedEnvelope", iClientId),
                    BusinessAdaptorErrorType.SystemError);

                return this.FormatOutputXML(null, false, systemErrors);
            }

            ClaimsAdaptor adaptor;

            if (AdaptorCache.Contains(functionName))
            {
                adaptor = AdaptorCache.Cast<ClaimsAdaptor>().FirstOrDefault(x => x.Name.Equals(functionName));
            }
            else
            {
                adaptor = new ClaimsAdaptor
                {
                    Name = functionName,
                    Assembly = "Utilities.Infrastructure.dll",
                    Class = $"Utilities.Infrastructure.{functionName.Split('.').First()}",
                    Method = functionName.Split('.').Last(),
                    BypassSecurity = false,
                };
            }

            BusinessAdaptorErrors errOut = null;
            object obj = null;

            try
            {
#pragma warning disable S3885 // "Assembly.Load" should be used
                Assembly a = Assembly.LoadFrom(AppDomain.CurrentDomain.BaseDirectory + adaptor.Assembly);
#pragma warning restore S3885 // "Assembly.Load" should be used
                if (a == null)
                {
                    systemErrors.Add(
                        "Riskmaster.WebService.Common.ErrorLoadingAssembly",
                        Globalization.GetString("Riskmaster.WebService.Common.ErrorLoadingAssembly", iClientId),
                        BusinessAdaptorErrorType.SystemError);
                    return this.FormatOutputXML(null, false, systemErrors);
                }

                Type t = a.GetType(adaptor.Class);
                if (t == null)
                {
                    systemErrors.Add(
                        "Riskmaster.WebService.Common.ClassNotFound",
                        Globalization.GetString("Riskmaster.WebService.Common.ClassNotFound", iClientId),
                        BusinessAdaptorErrorType.SystemError);
                    return this.FormatOutputXML(null, false, systemErrors);
                }

                obj = Activator.CreateInstance(t);
                if (obj == null)
                {
                    systemErrors.Add(
                        "Riskmaster.WebService.Common.CreateInstanceFailed",
                        Globalization.GetString("Riskmaster.WebService.Common.CreateInstanceFailed", iClientId),
                        BusinessAdaptorErrorType.SystemError);
                    return this.FormatOutputXML(null, false, systemErrors);
                }
            }
            catch (Exception e)
            {
                systemErrors.Add(
                    "Riskmaster.WebService.Common.ClassCreationException",
                    Globalization.GetString("Riskmaster.WebService.Common.ClassCreationException", iClientId),
                    BusinessAdaptorErrorType.SystemError);

                systemErrors.Add(e, BusinessAdaptorErrorType.SystemError);
                return this.FormatOutputXML(null, false, systemErrors);
            }

            this.CheckByPassSecurity(iClientId, adaptor.BypassSecurity, obj, m_userLogin);

            BusinessAdaptorMethod methodDelegate = null;

            try
            {
                methodDelegate = (BusinessAdaptorMethod)BusinessAdaptorMethod.CreateDelegate(typeof(BusinessAdaptorMethod), obj, adaptor.Method, true);
                if (methodDelegate == null)
                {
                    systemErrors.Add(
                        "Riskmaster.WebService.Common.CannotCreateDelegate",
                        Globalization.GetString("Riskmaster.WebService.Common.CannotCreateDelegate", iClientId),
                        BusinessAdaptorErrorType.SystemError);

                    return this.FormatOutputXML(null, false, systemErrors);
                }
            }
            catch (Exception e)
            {
                systemErrors.Add(
                    "Riskmaster.WebService.Common.CannotCreateDelegate",
                    Globalization.GetString("Riskmaster.WebService.Common.CannotCreateDelegate", iClientId),
                    BusinessAdaptorErrorType.SystemError);

                systemErrors.Add(e, BusinessAdaptorErrorType.SystemError);

                return this.FormatOutputXML(null, false, systemErrors);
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
                xmlOutEnvelope = this.FormatOutputXML(xmlOut, bResult, errOut);
            }
            catch (Exception e)
            {
                systemErrors.Add("Riskmaster.WebService.Common.ErrorFormattingResultEnvelope", Globalization.GetString("Riskmaster.WebService.Common.ErrorFormattingResultEnvelope", iClientId), BusinessAdaptorErrorType.SystemError);
                systemErrors.Add(e, BusinessAdaptorErrorType.SystemError);
                return this.FormatOutputXML(null, false, systemErrors);
            }

            return xmlOutEnvelope;
        }

        private void CheckByPassSecurity(int clientId, bool isBypassSecurity, object obj, UserLogin m_userLogin)
        {
            IBusinessAdaptor pBusAdaptor = obj as IBusinessAdaptor;

            if (!isBypassSecurity)
            {
                if (pBusAdaptor != null && m_userLogin != null)
                {
                    pBusAdaptor.SetSecurityInfo(m_userLogin, clientId, this.configKeys, this.connectionStringKeys);
                }
            }
            else
            {
                if (pBusAdaptor != null)
                {
                    pBusAdaptor.SetSecurityInfo(null, clientId, this.configKeys, this.connectionStringKeys);
                }
            }
        }

        private void GetClientId(XmlElement xmlClient, out int iClientId)
        {
            if (xmlClient != null && !string.IsNullOrEmpty(xmlClient.InnerText))
            {
                iClientId = int.Parse(xmlClient.InnerText);
                return;
            }

            iClientId = 0;
        }

        private XmlDocument FormatOutputXML(XmlDocument xmlOut, bool bCallResult, BusinessAdaptorErrors errors)
        {
            // Create output envelope doc and root node (ResultMessage)
            XmlDocument xmlOutEnv = new XmlDocument();
            XmlElement xmlRoot = xmlOutEnv.CreateElement("ResultMessage");
            xmlOutEnv.AppendChild(xmlRoot);

            // Add errors
            this.FormatErrorXML(xmlOutEnv, xmlRoot, bCallResult, errors);

            // Add output document
            XmlElement xmlDocEnv = xmlOutEnv.CreateElement("Document");
            xmlRoot.AppendChild(xmlDocEnv);
            xmlDocEnv.InnerXml = xmlOut?.OuterXml;

            // Return output envelope
            return xmlOutEnv;
        }

        private void FormatErrorXML(XmlDocument xmlDoc, XmlElement xmlRoot, bool bCallResult, BusinessAdaptorErrors errors)
        {
            // Create error root element (MsgStatus)
            XmlElement xmlErrRoot = xmlDoc.CreateElement("MsgStatus");
            xmlRoot.AppendChild(xmlErrRoot);

            // Add overall result status
            XmlElement xmlElement = xmlDoc.CreateElement("MsgStatusCd");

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
                    {
                        continue;
                    }

                    // ... add individual error messages/warnings (if no errors, there will still be an empty ExtendedStatus element)
                    XmlElement xmlMsgsRoot = xmlDoc.CreateElement("ExtendedStatus");
                    xmlErrRoot.AppendChild(xmlMsgsRoot);

                    if (err.oException == null)
                    { // non-Exception case - use what is in ErrorCode and ErrorDescription directly.
                        // ... add error code/number
                        xmlElement = xmlDoc.CreateElement("ExtendedStatusCd");
                        xmlElement.InnerText = err.ErrorCode;
                        xmlMsgsRoot.AppendChild(xmlElement);

                        // ... add error description
                        xmlElement = xmlDoc.CreateElement("ExtendedStatusDesc");
                        xmlElement.InnerText = err.ErrorDescription.Replace("~~BlankKey", string.Empty);
                        xmlMsgsRoot.AppendChild(xmlElement);
                    } // non-Exception case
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
                    break;
            }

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
                return err.oException.Message.Replace("~~BlankKey", string.Empty);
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
