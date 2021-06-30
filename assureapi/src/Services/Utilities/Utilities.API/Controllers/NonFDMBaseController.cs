// <copyright file="NonFDMBaseController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Web;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.XPath;
    using Claims.Common;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.ActionConstraints;
    using Microsoft.AspNetCore.Mvc.Controllers;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.CodeAnalysis.CSharp.Syntax;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Microsoft.Extensions.Primitives;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Common;
    using UA = Utilities.Application.Models;

    /// <summary>
    /// NonFDMBaseController Class.
    /// </summary>
    public abstract class NonFDMBaseController : ControllerBase
    {
        /// <summary>
        /// Gets or sets Request Scheme.
        /// </summary>
        private readonly bool isHttps = false;

        /// <summary>
        /// Lock Object.
        /// </summary>
        private static readonly object LockObject = new object();

        /// <summary>
        /// Action Descriptor CollectionProvider.
        /// </summary>
        private readonly IActionDescriptorCollectionProvider actionDescriptorProvider;

        /// <summary>
        /// Hosting Env.
        /// </summary>
        private readonly IWebHostEnvironment hostingEnv;

        /// <summary>
        /// The view model.
        /// </summary>
        private ViewModel viewModel = default(ViewModel);

        /// <summary>
        /// The user login.
        /// </summary>
        private UserLogin userLogin = null;

        /// <summary>
        /// The current control type.
        /// </summary>
        private string currentControlType = string.Empty;

        /// <summary>
        /// The is first.
        /// </summary>
        private bool isFirst = false;

        /// <summary>
        /// The client identifier.
        /// </summary>
        private int? clientId;

        /// <summary>
        /// The is from user interface.
        /// </summary>
        private bool? isFromUX = default(bool?);

        /// <summary>
        /// The errors.
        /// </summary>
        private BusinessAdaptorErrors errors = default(BusinessAdaptorErrors);

        /// <summary>
        /// Authentication Token.
        /// </summary>
        private string authToken = string.Empty;

        /// <summary>
        /// AppSetting Keys.
        /// </summary>
        private IConfiguration configKeys;

        /// <summary>
        /// User Name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// Data source Name.
        /// </summary>
        private string dsnName = string.Empty;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private ConnectionStrings connectionStringKeys;

        /// <summary>
        /// The file provider.
        /// </summary>
        private readonly IFileProvider fileProvider;

        /// <summary>
        /// xDoc.
        /// </summary>
        private XDocument xDoc = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="NonFDMBaseController"/> class.
        /// </summary>
        /// <param name="configuration">Appsetting Keys.</param>
        /// <param name="connectionStringProvider">connectionString List.</param>
        /// <param name="env">Hosting Env.</param>
        /// <param name="actionDescriptorProvider">Action Descriptor Provider.</param>
        /// <param name="httpContextAccessor">Http Context Accessor.</param>
        /// <param name="fileProvider">File provider.</param>
        public NonFDMBaseController(
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IWebHostEnvironment env,
            IActionDescriptorCollectionProvider actionDescriptorProvider,
            IHttpContextAccessor httpContextAccessor,
            IFileProvider fileProvider)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.hostingEnv = env;
            this.actionDescriptorProvider = actionDescriptorProvider;
            this.isHttps = httpContextAccessor.HttpContext.Request.IsHttps;
            this.fileProvider = fileProvider;
        }

        /// <summary>
        /// Gets the user login.
        /// </summary>
        /// <value>
        /// The user login.
        /// </value>
        public UserLogin UserLogin
        {
            get
            {
                if (object.ReferenceEquals(this.userLogin, null))
                {
                    this.userLogin = object.ReferenceEquals(this.Request.HttpContext.Items["UserLogin"] as UserLogin, null) ? new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStringKeys) : this.Request.HttpContext.Items["UserLogin"] as UserLogin;
                }

                return this.userLogin;
            }
        }

        /// <summary>
        /// Gets ClientId.
        /// </summary>
        protected virtual int ClientId
        {
            get
            {
                if (!this.clientId.HasValue)
                {
                    this.clientId = this.configKeys.GetValue<bool>("CloudDeployed") ? (this.Request.Headers.TryGetValue("clientId", out StringValues value) ? Convert.ToInt32(RMCryptography.DecryptString(value)) : default(int)) : default(int);
                }

                return this.clientId.Value;
            }
        }

        /// <summary>
        /// Gets User Name.
        /// </summary>
        protected virtual string UserName
        {
            get
            {
                if (string.IsNullOrEmpty(this.userName))
                {
                    this.Request.Headers.TryGetValue("userName", out StringValues value);
                    this.userName = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.userName;
            }
        }

        /// <summary>
        /// Gets DSN Name.
        /// </summary>
        protected virtual string DSNName
        {
            get
            {
                if (string.IsNullOrEmpty(this.dsnName))
                {
                    this.Request.Headers.TryGetValue("dsnName", out StringValues value);
                    this.dsnName = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.dsnName;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is from user interface.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is from user interface; otherwise, <c>false</c>.
        /// </value>
        protected bool IsFromUX
        {
            get
            {
                if (!this.isFromUX.HasValue)
                {
                    this.isFromUX = this.Request.HttpContext.Items["IsFromUX"] as bool?;
                }

                return this.isFromUX.Value;
            }
        }

        /// <summary>
        /// Gets the errors.
        /// </summary>
        /// <value>
        /// The errors.
        /// </value>
        protected BusinessAdaptorErrors Errors
        {
            get
            {
                if (object.ReferenceEquals(this.errors, null))
                {
                    this.errors = object.ReferenceEquals(this.Request.HttpContext.Items["Errors"] as BusinessAdaptorErrors, null) ? new BusinessAdaptorErrors(this.ClientId) : this.Request.HttpContext.Items["Errors"] as BusinessAdaptorErrors;
                }

                return this.errors;
            }
        }

        /// <summary>
        /// Gets AuthenticationToken.
        /// </summary>
        protected string AuthenticationToken
        {
            get
            {
                if (string.IsNullOrEmpty(this.authToken))
                {
                    this.Request.Headers.TryGetValue("Authorization", out StringValues value);
                    this.authToken = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.authToken;
            }
        }

        /// <summary>
        /// Gets the non FDM message template.
        /// </summary>
        /// <value>
        /// The non FDM message template.
        /// </value>
        protected XElement NonFDMMessageTemplate
        {
            get
            {
                return XElement.Parse(@"<Message>
                <Authorization>27551b50-b2f4-4381-a669-d514e21ce3cf</Authorization>
                <Call>
                    <Function></Function>
                </Call>
                <Document>
                </Document>
            </Message>
            ");
            }
        }

        /// <summary>
        /// Gets the Security Permissions.
        /// </summary>
        /// <value>
        /// The Security Permissions.
        /// </value>
        private XDocument SecurityPermissionsDoc
        {
            get
            {
                lock (LockObject)
                {
                    if (object.ReferenceEquals(this.xDoc, null))
                    {
                        this.xDoc = XDocument.Load(Path.Combine(this.hostingEnv.ContentRootPath, Path.Combine("App_Data", "SecurityPermissions.xml")));
                    }

                    return this.xDoc;
                }
            }
        }

        /// <summary>
        /// Calls the CWS service.
        /// </summary>
        /// <param name="messageTemplate">The message template.</param>
        /// <returns>output response.</returns>
        public string CallCWSService(string messageTemplate)
        {
            string sReturn = string.Empty;
            try
            {
                CommonService cs = new CommonService(this.UserLogin, this.configKeys, this.connectionStringKeys, this.fileProvider);
                XElement xmlTree = XElement.Parse(messageTemplate);
                xmlTree.Add(new XElement("ClientId", this.ClientId));
                sReturn = cs.ProcessRequest(xmlTree.ToString());
                XmlDocument xmlReturnErrorTest = new XmlDocument();
                xmlReturnErrorTest.LoadXml(sReturn);
                if (xmlReturnErrorTest.SelectSingleNode("//MsgStatus/MsgStatusCd").InnerText == "Error")
                {
                    if (!object.ReferenceEquals(this.viewModel, null))
                    {
                        APIMessage message = default(APIMessage);
                        foreach (XmlNode node in xmlReturnErrorTest.SelectNodes("//MsgStatus/ExtendedStatus"))
                        {
                            this.AddViewModelError(node, message);
                        }
                    }
                    else
                    {
                        BusinessAdaptorError error = default(BusinessAdaptorError);
                        foreach (XmlNode node in xmlReturnErrorTest.SelectNodes("//MsgStatus/ExtendedStatus"))
                        {
                            if (!object.ReferenceEquals(node.SelectSingleNode("//ExtendedStatusDesc"), null))
                            {
                                error = new BusinessAdaptorError();
                                error.ErrorDescription = node.SelectSingleNode("//ExtendedStatusDesc").InnerText;
                                error.ErrorType = BusinessAdaptorErrorType.Error;
                                this.Errors.Add(error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }

            return sReturn;
        }

        /// <summary>
        /// Add View Model Error.
        /// </summary>
        /// <param name="node">node.</param>
        /// <param name="message">message.</param>
        private void AddViewModelError(XmlNode node, APIMessage message)
        {
            if (!object.ReferenceEquals(node.SelectSingleNode("//ExtendedStatusDesc"), null))
            {
                message = new APIMessage();
                message.Message = node.SelectSingleNode("//ExtendedStatusDesc").InnerText;
                message.Type = MessageType.ERROR;
                this.viewModel.Errors.Add(message);
            }
        }

        /// <summary>
        /// Calls Common Web Service.
        /// </summary>
        /// <param name="functionName">functionName.</param>
        /// <param name="oMessageElement">MessageElement.</param>
        /// <param name="sCWSresponse">output response.</param>
        /// <param name="getControlData">is GetControlData.</param>
        /// <param name="setControlData">is SetControlData.</param>
        /// <param name="viewModel">viewModel.</param>
        /// <param name="smsFunctionName">smsFunctionName.</param>
        /// <returns>true if success false is failure.</returns>
        protected bool CallCWS(string functionName, XElement oMessageElement, out string sCWSresponse, bool getControlData, bool setControlData, ViewModel viewModel, string smsFunctionName = "")
        {
            sCWSresponse = string.Empty;
            if (oMessageElement == null)
            {
                oMessageElement = this.NonFDMMessageTemplate;
            }

            oMessageElement.XPathSelectElement("./Call/Function").Value = functionName;
            if (getControlData)
            {
                this.BindNonFDMCWSControlCollection2Data(viewModel, oMessageElement);
            }

            sCWSresponse = this.CallCWSService(oMessageElement.ToString());
            XmlDocument oFDMPageDom = new XmlDocument();
            oFDMPageDom.LoadXml(sCWSresponse);
            XmlNode oInstanceNode = oFDMPageDom.SelectSingleNode("/ResultMessage/Document");
            XElement oMessageRespElement = XElement.Parse(oInstanceNode.OuterXml);
            oFDMPageDom.LoadXml(oInstanceNode.OuterXml);

            if (setControlData)
            {
                this.BindDataToControl(oMessageRespElement, viewModel);
            }

            viewModel.Options = this.CreateAccessLinks(smsFunctionName);
            return true;
        }

        /// <summary>
        /// Binds the data to control.
        /// </summary>
        /// <param name="oMessageRespElement">The o message resp element.</param>
        /// <param name="viewModel">The view model.</param>
        internal void BindDataToControl(XElement oMessageRespElement, ViewModel viewModel)
        {
            PropertyInfo[] srcProps = viewModel.GetType().GetProperties();
            MappingAttribute mappingAttribute = default(MappingAttribute);
            string path = string.Empty;
            object value = default(object);
            foreach (PropertyInfo property in srcProps)
            {
                mappingAttribute = property.GetCustomAttribute(typeof(MappingAttribute), false) as MappingAttribute;
                if (mappingAttribute != null)
                {
                    path = this.GetResponseRefPath(mappingAttribute.rmARef);
                    value = this.GetReturnValue(oMessageRespElement, path, property, mappingAttribute);
                    string refernceValue = value as string;
                    if (!string.IsNullOrEmpty(refernceValue) && refernceValue.Equals("RETAINRMXVALUE", StringComparison.InvariantCultureIgnoreCase))
                    {
                        continue;
                    }

                    property.SetValue(viewModel, value, null);
                }
            }
        }

        private void BindNonFDMCWSControlCollection2Data(ViewModel viewModel, XElement oMessageElement)
        {
            PropertyInfo[] srcProps = viewModel.GetType().GetProperties();
            MappingAttribute mappingAttribute = default(MappingAttribute);
            object value = default(object);
            string type = string.Empty;
            string typeToSet = string.Empty;
            string valueToSet = string.Empty;
            foreach (PropertyInfo property in srcProps)
            {
                mappingAttribute = property.GetCustomAttribute(typeof(MappingAttribute), false) as MappingAttribute;
                if (!object.ReferenceEquals(mappingAttribute, null))
                {
                    value = property.GetValue(viewModel, null);
                    type = property.PropertyType.Name;
                    this.GetValueAndType(ref value, type, out valueToSet, out typeToSet);

                    switch (type)
                    {
                        case "Codes":
                            this.SetValueToMessage(oMessageElement, this.GetRequestRefPath(string.Format("{0}/@codeid", mappingAttribute.rmARef)), (value as Codes).Id.ToString(), typeToSet, false);
                            break;
                        case "List`1":
                            if (property.PropertyType.GenericTypeArguments[0].Name.Contains("Dictionary"))
                            {
                                if (object.ReferenceEquals(value, null) || object.ReferenceEquals(value, string.Empty))
                                {
                                    value = default(List<Dictionary<string, string>>);
                                }

                                if (!string.IsNullOrEmpty(mappingAttribute.DefaultValue))
                                {
                                    XElement ele = oMessageElement.XPathSelectElement(mappingAttribute.rmARef);
                                    if (ele == null)
                                    {
                                        this.CreateMessageElement(oMessageElement, mappingAttribute.rmARef);
                                        ele = oMessageElement.XPathSelectElement(mappingAttribute.rmARef);
                                    }

                                    ele.Add(XElement.Parse(mappingAttribute.DefaultValue));
                                }
                                else
                                {
                                    dynamic obj;
                                    string dicFirstArgumentType = property.PropertyType.GenericTypeArguments[0].GenericTypeArguments[0].FullName;
                                    string dicSecondArgumentType = property.PropertyType.GenericTypeArguments[0].GenericTypeArguments[1].FullName;
                                    if (dicFirstArgumentType.Equals("System.String") && dicSecondArgumentType.Equals("System.Object"))
                                    {
                                        obj = (List<Dictionary<string, object>>)value;
                                    }
                                    else
                                    {
                                        obj = (List<Dictionary<string, string>>)value;
                                    }

                                    string path = this.GetRequestRefPath(mappingAttribute.rmARef);
                                    XElement ele = oMessageElement.XPathSelectElement(path);
                                    if (ele == null)
                                    {
                                        this.CreateMessageElement(oMessageElement, path);
                                        int index = path.IndexOf("/@");
                                        string sElementPath = string.Empty;
                                        string sAttributeName = string.Empty;
                                        sElementPath = GetElementPath(index, path, out sAttributeName);

                                        ele = oMessageElement.XPathSelectElement(sElementPath);
                                    }

                                    if (obj != null)
                                    {
                                        foreach (var obj1 in obj)
                                        {
                                            XElement xele = null;
                                            if (mappingAttribute.BindingMode.Equals("A"))
                                            {
                                                xele = new XElement(mappingAttribute.RowNodeName);
                                                foreach (var obj2 in obj1)
                                                {
                                                    xele.SetAttributeValue(obj2.Key, obj2.Value);
                                                }
                                            }
                                            else
                                            {
                                                xele = new XElement(mappingAttribute.RowNodeName);
                                                foreach (var obj2 in obj1)
                                                {
                                                    XElement xnode = new XElement(obj2.Key, obj2.Value);
                                                    xele.Add(xnode);
                                                }
                                            }

                                            ele.Add(xele);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                string dicFirstArgumentType = property.PropertyType.GenericTypeArguments[0].Name;
                                dynamic objList;
                                bool isCodes = false;
                                switch (dicFirstArgumentType)
                                {
                                    case "String":
                                        if (object.ReferenceEquals(value, null) || object.ReferenceEquals(value, string.Empty))
                                        {
                                            objList = new List<string>();
                                        }
                                        else
                                        {
                                            objList = (List<string>)value;
                                        }

                                        break;
                                    case "Int32":
                                        if (object.ReferenceEquals(value, null) || object.ReferenceEquals(value, string.Empty))
                                        {
                                            objList = new List<int>();
                                        }
                                        else
                                        {
                                            objList = (List<int>)value;
                                        }

                                        break;
                                    case "Codes":
                                        isCodes = true;
                                        if (object.ReferenceEquals(value, null) || object.ReferenceEquals(value, string.Empty))
                                        {
                                            objList = new List<Codes>();
                                        }
                                        else
                                        {
                                            objList = (List<Codes>)value;
                                        }

                                        break;
                                    default:
                                        objList = new List<string>();
                                        break;
                                }

                                string path = this.GetRequestRefPath(mappingAttribute.rmARef);
                                XElement ele = oMessageElement.XPathSelectElement(path);
                                if (ele == null)
                                {
                                    this.CreateMessageElement(oMessageElement, path);
                                    int index = path.IndexOf("/@");
                                    string sElementPath = string.Empty;
                                    string sAttributeName = string.Empty;
                                    if (index > 0)
                                    {
                                        sElementPath = path.Substring(0, index);
                                        sAttributeName = path.Substring(index + 2);
                                    }
                                    else
                                    {
                                        sElementPath = path;
                                    }

                                    ele = oMessageElement.XPathSelectElement(sElementPath);
                                }

                                if (objList.Count > 0)
                                {
                                    for (int i = 0; i < objList.Count; i++)
                                    {
                                        XElement xele = new XElement(mappingAttribute.RowNodeName);
                                        if (isCodes)
                                        {
                                            xele.SetAttributeValue("value", objList[i].Id);
                                        }
                                        else
                                        {
                                            xele.SetAttributeValue("value", objList[i]);
                                        }

                                        ele.Add(xele);
                                    }
                                }
                            }

                            break;
                        default:
                            this.SetValueToMessage(oMessageElement, this.GetRequestRefPath(mappingAttribute.rmARef), valueToSet, typeToSet, false);
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// Gets the type of the value and.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="type">The type.</param>
        /// <param name="valueToSet">The value to set.</param>
        /// <param name="typeToSet">The type to set.</param>
        private void GetValueAndType(ref object value, string type, out string valueToSet, out string typeToSet)
        {
            switch (type)
            {
                case "Boolean":
                    valueToSet = (bool)value ? "-1" : "0";
                    typeToSet = "checkbox";
                    break;
                case "Codes":
                    if (object.ReferenceEquals(value, null))
                    {
                        value = new Codes();
                        (value as Codes).Desc = string.Empty;
                    }

                    valueToSet = (value as Codes).Desc;
                    typeToSet = "code";
                    this.currentControlType = "code";
                    break;
                case "List`1":
                    if (object.ReferenceEquals(value, null))
                    {
                        value = string.Empty;
                    }

                    valueToSet = value.ToString();
                    typeToSet = "List`1";
                    break;
                default:
                    valueToSet = object.ReferenceEquals(value, null) ? string.Empty : value.ToString();
                    typeToSet = string.Empty;
                    break;
            }
        }

        /// <summary>
        /// Sets the value to message.
        /// </summary>
        /// <param name="oElement">The o element.</param>
        /// <param name="rmxRef">The s RMX reference.</param>
        /// <param name="value">The s value.</param>
        /// <param name="type">The type.</param>
        /// <param name="bOverride">if set to <c>true</c> [b override].</param>
        private void SetValueToMessage(XElement oElement, string rmxRef, string value, string type, bool bOverride)
        {
            string sAttributeName = string.Empty;
            if (rmxRef.EndsWith("]") && (rmxRef.IndexOf('[') != -1) && (rmxRef.IndexOf(']') != -1))
            {
                string sAttributeString = rmxRef.Substring(rmxRef.IndexOf('['));
                rmxRef = rmxRef.Remove(rmxRef.IndexOf('['));
                int iAttributeBeginPos = sAttributeString.IndexOf("'");
                int iAttributeEndPos = sAttributeString.LastIndexOf("'");
                sAttributeName = sAttributeString.Substring(iAttributeBeginPos + 1, iAttributeEndPos - iAttributeBeginPos - 1).Trim();
            }

            XObject oTargetObject = null;
            oTargetObject = !string.IsNullOrEmpty(sAttributeName) ? this.CreateMessageElement(oElement, rmxRef, sAttributeName) : this.CreateMessageElement(oElement, rmxRef);

            if (oTargetObject is XAttribute)
            {
                (oTargetObject as XAttribute).Value = value;
            }
            else if (oTargetObject is XElement)
            {
                ((XElement)oTargetObject).Value = value;
                if (sAttributeName != string.Empty)
                {
                    ((XElement)oTargetObject).SetAttributeValue("name", sAttributeName);
                    ((XElement)oTargetObject).SetAttributeValue("type", type);
                }
            }
        }

        /// <summary>
        /// Creates the message element.
        /// </summary>
        /// <param name="oElement">The o element.</param>
        /// <param name="sRMXRef">The s RMX reference.</param>
        /// <returns>The message element.</returns>
        /// <exception cref="System.Exception">Error occured while parsing Path.</exception>
        private XObject CreateMessageElement(XElement oElement, string sRMXRef)
        {
            try
            {
                int index = sRMXRef.IndexOf("/@");
                string sElementPath = string.Empty;
                string sAttributeName = string.Empty;
                sElementPath = this.GetElementPath(index, sRMXRef, out sAttributeName);

                XElement oParentElement = null;
                string sElementName = string.Empty;
                XObject oTargetObject = oElement.XPathSelectElement(sElementPath);

                if (oTargetObject == null)
                {
                    index = sElementPath.LastIndexOf("/");
                    if (index > 0)
                    {
                        string sParentPath = sElementPath.Substring(0, index);
                        oParentElement = (XElement)this.CreateMessageElement(oElement, sParentPath);
                        sElementName = sElementPath.Substring(index + 1);
                        if (sElementName == "..")
                        {
                            return oParentElement.Parent;
                        }
                    }
                    else
                    {
                        oParentElement = oElement;
                        sElementName = sElementPath;
                    }

                    if (sElementName.EndsWith("]") && (sElementName.IndexOf('[') != -1) && (sElementName.IndexOf(']') != -1))
                    {
                        string sAttributeString = sElementName.Substring(sElementName.IndexOf('['));
                        sElementName = sElementName.Remove(sElementName.IndexOf('['));
                        int iAttributeBeginPos = 0;
                        int iAttributeEndPos = 0;

                        this.AttributeBeginEnd(sAttributeString, out iAttributeBeginPos, out iAttributeEndPos);

                        string sTempAttributeName = sAttributeString.Substring(iAttributeBeginPos + 1, iAttributeEndPos - iAttributeBeginPos - 1).Trim();
                        oTargetObject = GetParentElement(ref oParentElement, sElementName, sAttributeString, sTempAttributeName);

                        this.currentControlType = string.Empty;
                    }
                    else
                    {
                        sElementName = this.GetElementName(oElement, sElementName);

                        oTargetObject = new XElement(sElementName);
                    }

                    oParentElement.AddFirst(oTargetObject);
                }

                XAttribute oAttribute = null;
                if (!string.IsNullOrEmpty(sAttributeName))
                {
                    oAttribute = ((XElement)oTargetObject).Attribute(sAttributeName);
                    if (oAttribute == null)
                    {
                        oAttribute = new XAttribute(sAttributeName, string.Empty);
                        ((XElement)oTargetObject).Add(oAttribute);
                    }

                    oTargetObject = oAttribute;
                }

                return oTargetObject;
            }
            catch (XPathException e)
            {
                throw new Exception("Error occured while parsing Path.", e.InnerException);
            }
        }

        private XObject GetParentElement(ref XElement oParentElement, string sElementName, string sAttributeString, string sTempAttributeName)
        {
            XObject oTargetObject = new XElement(sElementName);
            if (sAttributeString.IndexOf("[.") < 0)
            {
                ((XElement)oTargetObject).SetAttributeValue("name", sTempAttributeName);
                ((XElement)oTargetObject).SetAttributeValue("type", this.currentControlType);
            }
            else
            {
                ((XElement)oTargetObject).SetValue(sTempAttributeName);

                if ((oParentElement.Parent.Nodes().Count() != 1) || oParentElement.HasElements)
                {
                    XElement oNewParentObject = new XElement(oParentElement.Name);
                    oParentElement.Parent.Add(oNewParentObject);
                    oParentElement = oNewParentObject;
                }
            }

            return oTargetObject;
        }

        private string GetElementName(XElement oElement, string sElementName)
        {
            string elementName = sElementName;
            if (sElementName == "*")
            {
                XElement oSysFormNameEle = oElement.XPathSelectElement("./Document/ParamList/Param[@name='SysFormVariables']/FormVariables/SysFormName");
                if (oSysFormNameEle != null)
                {
                    elementName = oSysFormNameEle.Value;
                    elementName = elementName.Substring(0, 1).ToUpper() + elementName.Substring(1);
                    if (elementName.ToLower().Equals("entitymaint") || elementName.ToLower().Equals("people"))
                    {
                        elementName = "Entity";
                    }
                }
            }

            return elementName;
        }

        private void AttributeBeginEnd(string sAttributeString, out int iAttributeBeginPos, out int iAttributeEndPos)
        {
            if (sAttributeString.Contains("'"))
            {
                iAttributeBeginPos = sAttributeString.IndexOf("'");
                iAttributeEndPos = sAttributeString.LastIndexOf("'");
            }
            else if (sAttributeString.Contains("\""))
            {
                iAttributeBeginPos = sAttributeString.IndexOf("\"");
                iAttributeEndPos = sAttributeString.LastIndexOf("\"");
            }
            else
            {
                iAttributeBeginPos = 0;
                iAttributeEndPos = 0;
            }
        }

        /// <summary>
        /// Creates the message element.
        /// </summary>
        /// <param name="oElement">The o element.</param>
        /// <param name="rmxRef">The s RMX reference.</param>
        /// <param name="attribute">The s attribute.</param>
        /// <returns>Created XML Object.</returns>
        private XObject CreateMessageElement(XElement oElement, string rmxRef, string attribute)
        {
            int index = rmxRef.IndexOf("/@");
            string elementPath = string.Empty;
            string attributeName = string.Empty;
            elementPath = this.GetElementPath(index, rmxRef, out attributeName);

            XElement oParentElement = null;
            string sElementName = string.Empty;
            XObject oTargetObject = oElement.XPathSelectElement(elementPath);
            if (oTargetObject == null)
            {
                index = elementPath.LastIndexOf("/");
                if (index > 0)
                {
                    string sParentPath = elementPath.Substring(0, index);
                    oParentElement = (XElement)this.CreateMessageElement(oElement, sParentPath);
                    sElementName = elementPath.Substring(index + 1);
                }
                else
                {
                    oParentElement = oElement;
                    sElementName = elementPath;
                }

                oTargetObject = new XElement(sElementName);
                oParentElement.Add(oTargetObject);
            }

            XAttribute oAttribute = null;
            if (!string.IsNullOrEmpty(attributeName))
            {
                oAttribute = ((XElement)oTargetObject).Attribute(attributeName);
                if (oAttribute == null)
                {
                    oAttribute = new XAttribute(attributeName, string.Empty);
                    ((XElement)oTargetObject).Add(oAttribute);
                }

                oTargetObject = oAttribute;
            }

            oAttribute = ((XElement)oTargetObject).Attribute("name");
            if (oAttribute != null)
            {
                if (oAttribute.Value != attribute)
                {
                    index = elementPath.LastIndexOf("/");
                    if (index > 0)
                    {
                        string sParentPath = elementPath.Substring(0, index);
                        oParentElement = (XElement)this.CreateMessageElement(oElement, sParentPath);
                        sElementName = elementPath.Substring(index + 1);
                    }
                    else
                    {
                        oParentElement = oElement;
                        sElementName = elementPath;
                    }

                    oTargetObject = new XElement(sElementName);
                    oParentElement.Add(oTargetObject);
                }
            }

            return oTargetObject;
        }

        private string GetElementPath(int index, string rmxRef, out string attributeName)
        {
            attributeName = string.Empty;
            if (index > 0)
            {
                attributeName = rmxRef.Substring(index + 2);
                return rmxRef.Substring(0, index);
            }
            else
            {
                return rmxRef;
            }
        }

        /// <summary>
        /// Gets the request reference path.
        /// </summary>
        /// <param name="sPath">The s path.</param>
        /// <returns>The request reference path.</returns>
        private string GetRequestRefPath(string sPath)
        {
            string sRMXRef = string.Empty;
            if (sPath.StartsWith("/option/"))
            {
                sPath = sPath.Replace("/option/", "./");
            }
            else if (sPath.StartsWith("/"))
            {
                sPath = sPath.Substring(1);
            }

            if (sPath.StartsWith("Instance/UI/"))
            {
                sRMXRef = sPath.Replace("Instance/UI/FormVariables/", "./Document/ParamList/Param[@name='SysFormVariables']/FormVariables/");
            }

            if (sPath.StartsWith("Instance/Document/"))
            {
                sRMXRef = sPath.Replace("Instance/Document/", "./Document/");
            }

            if (string.IsNullOrEmpty(sRMXRef))
            {
                sRMXRef = sPath;
            }

            return sRMXRef;
        }

        /// <summary>
        /// Gets the response reference path.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <returns>The response reference path.</returns>
        private string GetResponseRefPath(string path)
        {
            string sRMXRef = string.Empty;

            if (path.StartsWith("/option/"))
            {
                path = path.Replace("/option/", "./");
            }
            else if (path.StartsWith("/"))
            {
                path = path.Substring(1);
            }

            if (path.StartsWith("Instance/Document/"))
            {
                sRMXRef = path.Replace("Instance/Document/", "./Document/");
            }
            else if (path.StartsWith("Document/"))
            {
                sRMXRef = path.Replace("Document/", "./Document/");
            }
            else
            {
                sRMXRef = path;
            }

            return sRMXRef;
        }

        /// <summary>
        /// Gets the return value.
        /// </summary>
        /// <param name="messageElement">The message element.</param>
        /// <param name="path">The path.</param>
        /// <returns>Value present in xmlNode.</returns>
        private object GetReturnValue(XElement messageElement, string path, PropertyInfo property, MappingAttribute mapattr = null)
        {
            string type = property.PropertyType.Name;
            path = path.Replace("./Document/", "./");
            object value = default(object);
            XElement oElement = null;
            IEnumerable<XElement> elements = null;
            int index = path.LastIndexOf("/");
            string sName = path.Substring(index + 1);
            if (IsTypeList(sName, type))
            {
                sName = sName.Substring(1);
                string sElementName = path.Substring(0, index);
                oElement = messageElement.XPathSelectElement(sElementName);
                if (oElement != null && oElement.Attribute(sName) != null)
                {
                    switch (type)
                    {
                        case "Int32":
                            value = Conversion.ConvertStrToInteger(oElement.Attribute(sName).Value);
                            break;
                        case "Double":
                            value = Conversion.ConvertStrToDouble(oElement.Attribute(sName).Value);
                            break;
                        case "Single":
                            float flReturnValue = 0.0F;
                            float.TryParse(oElement.Attribute(sName).Value, out flReturnValue);
                            value = flReturnValue;
                            break;
                        default:
                            value = oElement.Attribute(sName).Value;
                            break;
                    }
                }
            }
            else
            {
                if (type == "List`1")
                {
                    index = path.IndexOf("/@");
                    string sElementPath = string.Empty;
                    string sAttributeName = string.Empty;
                    sElementPath = GetElementPath(index, path, out sAttributeName);

                    elements = messageElement.XPathSelectElements(sElementPath + (!string.IsNullOrEmpty(mapattr.RowNodeName) && mapattr.RowNodeName.Contains('/') ? "/" + mapattr.RowNodeName.Substring(0, mapattr.RowNodeName.LastIndexOf('/')) : string.Empty));
                }
                else
                {
                    oElement = messageElement.XPathSelectElement(path);
                }

                value = this.ElementChildNameValue(oElement, elements, path, type, property, mapattr);

            }

            return value;
        }

        private bool IsTypeList(string name, string type)
        {
            return name.StartsWith("@") && type != "List`1";
        }

        private bool CheckOElement(XElement oElement, IEnumerable<XElement> elements)
        {
            return oElement != null || elements != null;
        }

        private bool IsOElementHasElement(XElement oElement)
        {
            return oElement != null && oElement.HasElements;
        }

        private object ElementChildNameValue(XElement oElement, IEnumerable<XElement> elements, string path, string type, PropertyInfo property, MappingAttribute mapattr)
        {
            if (this.CheckOElement(oElement, elements))
            {
                if (this.IsOElementHasElement(oElement))
                {
                    XElement xmlChildName = XElement.Parse(HttpUtility.HtmlDecode(oElement.FirstNode.ToString()));
                    string sChildName = xmlChildName.Name.ToString();

                    switch (sChildName)
                    {
                        case "Item":
                        case "option":
                        case "Types":
                        case "User":
                        case "Group":
                        case "Transaction":
                        case "State":
                        case "Name":
                        case "Offset":
                        case "Entity":
                            return oElement.ToString();
                        default:
                            return oElement.FirstNode.ToString();
                    }
                }
                else
                {
                    switch (type)
                    {
                        case "Int32":
                            return Conversion.ConvertStrToInteger(oElement.Value);
                        case "Double":
                            return Conversion.ConvertStrToDouble(oElement.Value);
                        case "Boolean":
                            return IsElementSelected(oElement);
                        case "Single":
                            float flReturnValue = 0.0F;
                            float.TryParse(oElement.Value, out flReturnValue);
                            return flReturnValue;
                        case "Codes":
                            Codes code = new Codes();
                            code.Id = GetCodeId(oElement); 
                            code.Desc = oElement.Value;
                            return code;
                        case "List`1":
                            SetListElementBindingList(property, mapattr);
                            break;
                        default:
                            return oElement.Value;
                    }
                }
            }
            else
            {
                if (path.Contains("SysPropertyStore"))
                {
                    path = path.Replace("Param[@name='SysPropertyStore']", "Param[@name='SysPropertyStore']/Instance");
                }

                return "RETAINRMXVALUE";
            }

            return default(object);
        }

        public int GetCodeId(XElement oElement)
        {
            return !object.ReferenceEquals(oElement.Attribute("codeid"), null) ? Conversion.ConvertStrToInteger(oElement.Attribute("codeid").Value) : default(int);
        }

        private bool IsElementSelected(XElement oElement)
        {
            return oElement.Value.Equals("-1") || oElement.Value.Equals("1") || oElement.Value.Equals("True", StringComparison.InvariantCultureIgnoreCase) ? true : false;
        }

        private void SetListElementBindingList(PropertyInfo property, MappingAttribute mapattr)
        {
            if (property.PropertyType.GenericTypeArguments[0].Name.Contains("Dictionary"))
            {
                string dicFirstArgumentType = property.PropertyType.GenericTypeArguments[0].GenericTypeArguments[0].FullName;
                string dicSecondArgumentType = property.PropertyType.GenericTypeArguments[0].GenericTypeArguments[1].FullName;
                AddBindingList(dicFirstArgumentType, mapattr, dicSecondArgumentType);
            }
            else
            {
                string dicFirstArgumentType = property.PropertyType.GenericTypeArguments[0].Name;
                AddBindingList(dicFirstArgumentType, mapattr);
            }
        }

        private void AddBindingList(string dicFirstArgumentType, MappingAttribute mapattr, string dicSecondArgumentType = null)
        {
            object value = default(object);
            IEnumerable<XElement> elements = null;
            if (dicFirstArgumentType.Equals("String"))
            {
                this.BindingIdList<string>(mapattr, ref value, ref elements);
            }
            else if (dicFirstArgumentType.Equals("Int32"))
            {
                this.BindingIdList<int>(mapattr, ref value, ref elements);
            }
            else if (dicFirstArgumentType.Equals("Codes"))
            {
                this.BindingCodeList(mapattr, ref value, ref elements);
            }

            if (!string.IsNullOrEmpty(dicSecondArgumentType))
            {
                if (dicFirstArgumentType.Equals("System.String") && dicSecondArgumentType.Equals("System.Object"))
                {
                    this.BindingList<object>(mapattr, ref value, ref elements);
                }
                else
                {
                    this.BindingList<string>(mapattr, ref value, ref elements);
                }
            }
        }

        private void BindingCodeList(MappingAttribute mapattr, ref object value, ref IEnumerable<XElement> elements)
        {
            List<Codes> lstCodes = new List<Codes>();
            Codes code;
            if (!string.IsNullOrEmpty(mapattr.RowNodeName))
            {
                elements = elements.Descendants<XElement>(mapattr.RowNodeName);
            }

            foreach (XElement element in elements)
            {
                code = new Codes();
                if (element.HasAttributes)
                {
                    code.Id = (int)element.Attribute("value");
                }

                lstCodes.Add(code);
            }

            value = lstCodes;
        }

        private void BindingIdList<T>(MappingAttribute mapattr, ref object value, ref IEnumerable<XElement> elements)
        {
            List<T> recordList = new List<T>();
            if (!string.IsNullOrEmpty(mapattr.RowNodeName))
            {
                elements = elements.Descendants<XElement>(mapattr.RowNodeName);
            }

            foreach (XElement element in elements)
            {
                if (element.HasAttributes)
                {
                    foreach (XAttribute attribute in element.Attributes())
                    {
                        recordList.Add((T)Convert.ChangeType(attribute.Value, typeof(T)));
                    }
                }
            }

            value = recordList;
        }

        private void BindingList<T>(MappingAttribute mapattr, ref object value, ref IEnumerable<XElement> elements)
        {
            List<Dictionary<string, T>> recordList = new List<Dictionary<string, T>>();
            Dictionary<string, T> record;
            switch (mapattr.BindingMode)
            {
                case BindingMode.Attribute:
                    foreach (XElement element in elements)
                    {
                        if (element.HasAttributes)
                        {
                            record = new Dictionary<string, T>();
                            foreach (XAttribute attribute in element.Attributes())
                            {
                                record.Add(attribute.Name.LocalName, (T)Convert.ChangeType(attribute.Value, typeof(T)));
                            }

                            recordList.Add(record);
                        }
                    }

                    break;
                case BindingMode.None:
                    this.BindModeRecords(mapattr, ref elements, ref recordList);
                    break;
            }

            value = recordList;
        }

        /// <summary>
        /// BindModeRecords.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="mapattr"></param>
        /// <param name="elements"></param>
        /// <param name="recordList"></param>
        private void BindModeRecords<T>(MappingAttribute mapattr, ref IEnumerable<XElement> elements, ref List<Dictionary<string, T>> recordList)
        {
            Dictionary<string, T> record;
            int x;
            if (!string.IsNullOrEmpty(mapattr.RowNodeName))
            {
                elements = elements.Descendants<XElement>(mapattr.RowNodeName);
            }

            foreach (XElement element in elements)
            {
                record = new Dictionary<string, T>();
                if (element.HasAttributes)
                {
                    foreach (XAttribute attribute in element.Attributes())
                    {
                        if (LocalNameValue(attribute))
                        {
                            record.Add(attribute.Name.LocalName, (T)Convert.ChangeType(Conversion.ConvertObjToInt(attribute.Value, this.ClientId), typeof(T)));
                        }
                        else
                        {
                            record.Add(attribute.Name.LocalName, (T)Convert.ChangeType(attribute.Value, typeof(T)));
                        }
                    }
                }

                if (element.HasElements)
                {
                    record = AddRecord(record, element);
                }
                else if (!string.IsNullOrEmpty(element.Value))
                {
                    record.Add(element.Name.LocalName, (T)Convert.ChangeType(element.Value, typeof(T)));
                }

                recordList.Add(record);
            }
        }

        private static bool LocalNameValue(XAttribute attribute)
        {
            int x = 0;
            return (attribute.Name.LocalName.ToUpper() == "VALUE" && int.TryParse(attribute.Value, out x));
        }

        private static Dictionary<string, T> AddRecord<T>(Dictionary<string, T> record, XElement element)
        {
            foreach (XElement subElement in element.Elements())
            {
                if (subElement.HasAttributes)
                {
                    foreach (XAttribute attribute in subElement.Attributes())
                    {
                        record.Add(attribute.Name.LocalName, (T)Convert.ChangeType(attribute.Value, typeof(T)));
                    }
                }

                record.Add(subElement.Name.LocalName, (T)Convert.ChangeType(subElement.Value, typeof(T)));
            }
            return record;
        }

        /// <summary>
        /// Changes the message value.
        /// </summary>
        /// <param name="xml">The XML.</param>
        /// <param name="nodeToChange">The nodetochange.</param>
        /// <param name="nodeValue">The nodevalue.</param>
        /// <returns>Document XML.</returns>
        private string ChangeMessageValue(string xml, string nodeToChange, string nodeValue)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml);
            if (!object.ReferenceEquals(nodeToChange, null))
            {
                doc.SelectSingleNode(nodeToChange).InnerText = nodeValue;
            }

            return doc.OuterXml;
        }

        /// <summary>
        /// CreateAccessLinks.
        /// </summary>
        /// <param name="smsFunctionName">smsFunctionName.</param>
        /// <returns>Create Access Links.</returns>
        protected UA.Options CreateAccessLinks(string smsFunctionName)
        {
            UA.Options options = new UA.Options();
            Link link = null;
            List<Link> links = new List<Link>();
            UtilitiesHelper utilityHelper = new UtilitiesHelper();
            SysSettings settings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);

            try
            {
                string smsFuncName = string.IsNullOrEmpty(smsFunctionName) ? this.ControllerContext.ActionDescriptor.ControllerName.ToLower() : smsFunctionName.ToLower();
                var permissionNodeName = utilityHelper.GetSecurityPrefix(smsFuncName, this.RouteData, this.UserLogin);
                var parentNode = this.SecurityPermissionsDoc.Descendants().Where(e => e.Attribute("funcid") != null && e.Name == permissionNodeName.ToLower()).Select(e => e);
                var permissionNodes = parentNode.Descendants().Where(p => p.Name == "item").Select(q => q).ToDictionary(e => utilityHelper.Path(e), e => e.Attribute("funcid").Value);

                foreach (KeyValuePair<string, string> entry in permissionNodes)
                {
                    if (utilityHelper.GetSecuritySettings(Convert.ToInt32(entry.Value), 0, this.ClientId, this.UserLogin))
                    {
                        string httpVerb = this.actionDescriptorProvider.ActionDescriptors.Items.OfType<ControllerActionDescriptor>().Where(p => p.ControllerName == this.ControllerContext.ActionDescriptor.ControllerName && p.AttributeRouteInfo.Name == entry.Key)
                                     .Select(a => new
                                     {
                                         HttpMethods = string.Join(", ", a.ActionConstraints?.OfType<HttpMethodActionConstraint>().SingleOrDefault()?.HttpMethods ?? new string[] { "any" }),
                                     }).FirstOrDefault()?.HttpMethods;
                        if (!string.IsNullOrEmpty(httpVerb))
                        {
                            link = new Link();
                            link.Href = CommonFunctions.FormatHref(this.Url.Link(entry.Key, null), this.configKeys, this.isHttps);
                            link.Method = httpVerb;
                            link.Rel = this.GetRel(httpVerb);
                            links.Add(link);
                        }
                    }
                }

                options.Links = links;
            }
            catch (Exception)
            {
            }

            return options;
        }

        private string GetRel(string httpVerb)
        {
            string httpVerbValue = Enums.RelType.SAVE.ToString();
            switch (httpVerb)
            {
                case "GET":
                    httpVerbValue = Enums.RelType.FETCH.ToString();
                    break;
                case "POST":
                    httpVerbValue = Enums.RelType.SAVE.ToString();
                    break;
                case "DELETE":
                    httpVerbValue = Enums.RelType.DELETE.ToString();
                    break;
            }

            return httpVerbValue;
        }
    }
}