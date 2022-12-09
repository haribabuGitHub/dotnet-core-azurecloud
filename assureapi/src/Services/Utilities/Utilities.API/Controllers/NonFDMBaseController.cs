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
    using Claims.Core;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.ActionConstraints;
    using Microsoft.AspNetCore.Mvc.Controllers;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;
    using Newtonsoft.Json;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Common;
    using UA = Utilities.Application.Models;

    /// <summary>
    /// NonFDMBaseController Class.
    /// </summary>
    public abstract class NonFdmBaseController : ControllerBase
    {
        /// <summary>
        /// Lock Object.
        /// </summary>
        private static readonly object LockObject = new object();

        /// <summary>The common service.</summary>
        private readonly ICommonService commonService;

        /// <summary>
        /// The is first.
        /// </summary>
        private readonly bool isFirst = false;

        /// <summary>
        /// Shared services.
        /// </summary>
        private readonly ISharedServices sharedService;

        /// <summary>
        /// The view model.
        /// </summary>
        private readonly ViewModel viewModel = default;

        /// <summary>
        /// The user login.
        /// </summary>
        private UserLogin userLogin = null;

        /// <summary>
        /// The current control type.
        /// </summary>
        private string currentControlType = string.Empty;

        /// <summary>
        /// The client identifier.
        /// </summary>
        private int? clientId;

        /// <summary>
        /// The is from user interface.
        /// </summary>
        private bool? isFromUX = default;

        /// <summary>
        /// The errors.
        /// </summary>
        private BusinessAdaptorErrors errors = default;

        /// <summary>
        /// Authentication Token.
        /// </summary>
        private string authToken = string.Empty;

        /// <summary>
        /// User Name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// Data source Name.
        /// </summary>
        private string dsnName = string.Empty;

        /// <summary>
        /// xDoc.
        /// </summary>
        private XDocument xDoc = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="NonFdmBaseController"/> class.
        /// </summary>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        protected NonFdmBaseController(ISharedServices sharedServices, ICommonService commonService)
        {
            this.sharedService = sharedServices ?? throw new ArgumentNullException(nameof(sharedServices));
            this.commonService = commonService;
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
                if (this.userLogin is null)
                {
                    this.userLogin = !(this.Request.HttpContext.Items["UserLogin"] is UserLogin) ? new UserLogin(this.UserName, this.DSNName, this.ClientId, this.Configuration, this.ConnectionStrings) : this.Request.HttpContext.Items["UserLogin"] as UserLogin;
                }

                return this.userLogin;
            }
        }

        /// <summary>
        /// Gets the Security Permissions.
        /// </summary>
        /// <value>
        /// The Security Permissions.
        /// </value>
        protected XDocument SecurityPermissions
        {
            get
            {
                return this.SecurityPermissionsDoc;
            }
        }

        /// <summary>
        /// Gets a value indicating whether is https.
        /// </summary>
        protected bool IsHttps => this.sharedService.HttpContextAccessor.HttpContext.Request.IsHttps;

        /// <summary>
        /// Gets http context accessor.
        /// </summary>
        protected IHttpContextAccessor HttpContextAccessor => this.sharedService.HttpContextAccessor;

        /// <summary>
        /// Gets action Descriptor CollectionProvider.
        /// </summary>
        protected IActionDescriptorCollectionProvider ActionDescriptorProvider => this.sharedService.ActionDescriptorCollectionProvider;

        /// <summary>
        /// Gets hosting environment.
        /// </summary>
        protected IWebHostEnvironment HostEnvironment => this.sharedService.WebHostEnvironment;

        /// <summary>
        /// Gets connection string list.
        /// </summary>
        protected ConnectionStrings ConnectionStrings => this.sharedService.ConnectionStringProvider.GetConnectionStrings();

        /// <summary>
        /// Gets configuration.
        /// </summary>
        protected IConfiguration Configuration => this.sharedService.Configuration;

        /// <summary>
        /// Gets clientid.
        /// </summary>
        protected virtual int ClientId
        {
            get
            {
                if (!this.clientId.HasValue)
                {
                    if (this.Configuration.GetValue<bool>("CloudDeployed"))
                    {
                        this.clientId = this.Request.Headers.TryGetValue("clientId", out StringValues value) ?
                        Convert.ToInt32(RMCryptography.DecryptString(value)) : 0;
                    }
                    else
                    {
                        this.clientId = default(int);
                    }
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
                if (this.errors is null)
                {
                    this.errors = !(this.Request.HttpContext.Items["Errors"] is BusinessAdaptorErrors) ? new BusinessAdaptorErrors(this.ClientId) : this.Request.HttpContext.Items["Errors"] as BusinessAdaptorErrors;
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
                    if (this.xDoc is null)
                    {
                        this.xDoc = XDocument.Load(Path.Combine(this.HostEnvironment.ContentRootPath, Path.Combine("App_Data", "SecurityPermissions.xml")));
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
            XElement xmlTree = XElement.Parse(messageTemplate);
            xmlTree.Add(new XElement("ClientId", this.ClientId));
            string sReturn = this.commonService.ProcessRequest(xmlTree.ToString(), this.UserLogin);
            XmlDocument xmlReturnErrorTest = new XmlDocument();

            xmlReturnErrorTest.LoadXml(sReturn);
            if (xmlReturnErrorTest.SelectSingleNode("//MsgStatus/MsgStatusCd").InnerText == "Error")
            {
                if (this.viewModel is object)
                {
                    ApiMessage message = default;
                    foreach (XmlNode node in xmlReturnErrorTest.SelectNodes("//MsgStatus/ExtendedStatus"))
                    {
                        this.AddViewModelError(node, ref message);
                    }
                }
                else
                {
                    foreach (XmlNode node in xmlReturnErrorTest.SelectNodes("//MsgStatus/ExtendedStatus"))
                    {
                        if (node.SelectSingleNode("//ExtendedStatusDesc") is object)
                        {
                            BusinessAdaptorError error = new BusinessAdaptorError
                            {
                                ErrorDescription = node.SelectSingleNode("//ExtendedStatusDesc").InnerText,
                                ErrorType = BusinessAdaptorErrorType.Error,
                            };
                            this.Errors.Add(error);
                        }
                    }
                }
            }

            return sReturn;
        }

        /// <summary>
        /// Binds the data to control.
        /// </summary>
        /// <param name="oMessageRespElement">The o message resp element.</param>
        /// <param name="viewModel">The view model.</param>
        internal void BindDataToControl(XElement oMessageRespElement, ViewModel viewModel)
        {
            PropertyInfo[] srcProps = viewModel.GetType().GetProperties();
            foreach (PropertyInfo property in srcProps)
            {
                if (property.GetCustomAttribute(typeof(MappingAttribute), false) is MappingAttribute mappingAttribute)
                {
                    string path = this.GetResponseRefPath(mappingAttribute.rmARef);
                    object value = this.GetReturnValue(oMessageRespElement, path, property, mappingAttribute);
                    string refernceValue = value as string;
                    if (!string.IsNullOrEmpty(refernceValue) && refernceValue.Equals("RETAINRMXVALUE", StringComparison.InvariantCultureIgnoreCase))
                    {
                        continue;
                    }

                    if (property.PropertyType.Name == "ThemeColor")
                    {
                        property.SetValue(viewModel, this.GetThemeColor(value.ToString()));
                    }
                    else
                    {
                        property.SetValue(viewModel, value, null);
                    }
                }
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
            string smsFuncName = string.IsNullOrEmpty(smsFunctionName) ? this.ControllerContext.ActionDescriptor.ControllerName.ToLower() : smsFunctionName.ToLower();
            var permissionNodeName = utilityHelper.GetSecurityPrefix(smsFuncName, this.RouteData, this.UserLogin);
            var parentNode = this.SecurityPermissionsDoc.Descendants().Where(e => e.Attribute("funcid") != null && e.Name == permissionNodeName.ToLower()).Select(e => e);
            var permissionNodes = parentNode.Descendants().Where(p => p.Name == "item").Select(q => q).ToDictionary(e => utilityHelper.Path(e), e => e.Attribute("funcid").Value);

            foreach (KeyValuePair<string, string> entry in permissionNodes)
            {
                if (utilityHelper.GetSecuritySettings(Convert.ToInt32(entry.Value), 0, this.ClientId, this.UserLogin))
                {
                    string httpVerb = this.ActionDescriptorProvider.ActionDescriptors.Items.OfType<ControllerActionDescriptor>().Where(p => p.ControllerName == this.ControllerContext.ActionDescriptor.ControllerName && p.AttributeRouteInfo.Name == entry.Key)
                                 .Select(a => new
                                 {
                                     HttpMethods = string.Join(", ", a.ActionConstraints?.OfType<HttpMethodActionConstraint>().SingleOrDefault()?.HttpMethods ?? new string[] { "any" }),
                                 }).FirstOrDefault()?.HttpMethods;
                    if (!string.IsNullOrEmpty(httpVerb))
                    {
                        link = new Link
                        {
                            Href = CommonFunctions.FormatHref(this.Url.Link(entry.Key, null), this.Configuration, this.IsHttps),
                            Method = httpVerb,
                            Rel = this.GetRel(httpVerb),
                        };
                        links.Add(link);
                    }
                }
            }

            options.Links = links;
            return options;
        }

        private void BindNonFDMCWSControlCollection2Data(ViewModel viewModel, XElement oMessageElement)
        {
            PropertyInfo[] srcProps = viewModel.GetType().GetProperties();
            object value;
            foreach (PropertyInfo property in srcProps)
            {
                if (property.GetCustomAttribute(typeof(MappingAttribute), false) is MappingAttribute mappingAttribute)
                {
                    value = property.GetValue(viewModel, null);
                    string type = property.PropertyType.Name;
                    this.GetValueAndType(ref value, type, out string valueToSet, out string typeToSet);

                    switch (type)
                    {
                        case "Codes":
                            this.SetValueToMessage(oMessageElement, this.GetRequestRefPath(string.Format("{0}/@codeid", mappingAttribute.rmARef)), (value as Codes).Id.ToString(), typeToSet);
                            break;
                        case "List`1":
                            this.BindList(oMessageElement, value, property, mappingAttribute);
                            break;
                        default:
                            this.SetValueToMessage(oMessageElement, this.GetRequestRefPath(mappingAttribute.rmARef), valueToSet, typeToSet);
                            break;
                    }
                }
            }
        }

        private void BindList(XElement oMessageElement, object value, PropertyInfo property, MappingAttribute mappingAttribute)
        {
            if (property.PropertyType.GenericTypeArguments[0].Name.Contains("Dictionary"))
            {
                this.BindDictionartList(oMessageElement, value, property, mappingAttribute);
            }
            else
            {
                string dicFirstArgumentType = property.PropertyType.GenericTypeArguments[0].Name;
                dynamic objList;
                bool isCodes = false;
                switch (dicFirstArgumentType)
                {
                    case "String":
                        objList = this.InitializeList<string>(value);
                        break;
                    case "Int32":
                        objList = this.InitializeList<int>(value);
                        break;
                    case "Codes":
                        isCodes = true;
                        objList = this.InitializeList<Codes>(value);
                        break;
                    default:
                        objList = new List<string>();
                        break;
                }

                string path = this.GetRequestRefPath(mappingAttribute.rmARef);
                XElement ele = this.CreateAndSetElement(oMessageElement, path);

                if (objList.Count > 0)
                {
                    for (int i = 0; i < objList.Count; i++)
                    {
                        XElement xele = new XElement(mappingAttribute.RowNodeName);
                        xele.SetAttributeValue("value", isCodes ? objList[i].Id : objList[i]);
                        ele.Add(xele);
                    }
                }
            }
        }

        private void BindDictionartList(XElement oMessageElement, object value, PropertyInfo property, MappingAttribute mappingAttribute)
        {
            if (value is null || ReferenceEquals(value, string.Empty))
            {
                value = default(List<Dictionary<string, string>>);
            }

            if (!string.IsNullOrEmpty(mappingAttribute.DefaultValue))
            {
                XElement ele = oMessageElement.XPathSelectElement(mappingAttribute.rmARef);
                if (ele is null)
                {
                    this.CreateMessageElement(oMessageElement, mappingAttribute.rmARef);
                    ele = oMessageElement.XPathSelectElement(mappingAttribute.rmARef);
                }

                ele.Add(XElement.Parse(mappingAttribute.DefaultValue));
            }
            else
            {
                dynamic obj = this.GetListDictionary(value, property);

                string path = this.GetRequestRefPath(mappingAttribute.rmARef);
                XElement ele = oMessageElement.XPathSelectElement(path);
                if (ele is null)
                {
                    this.CreateMessageElement(oMessageElement, path);
                    int index = path.IndexOf("/@");
                    ele = oMessageElement.XPathSelectElement(index > 0 ? path.Substring(0, index) : path);
                }

                this.BindObjectToElement(mappingAttribute, obj, ele);
            }
        }

        private void BindObjectToElement(MappingAttribute mappingAttribute, dynamic obj, XElement ele)
        {
            if (obj is object)
            {
                foreach (var obj1 in obj)
                {
                    XElement xele = this.BindElement(mappingAttribute, obj1);

                    ele.Add(xele);
                }
            }
        }

        private dynamic GetListDictionary(object value, PropertyInfo property)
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

            return obj;
        }

        private XElement CreateAndSetElement(XElement oMessageElement, string path)
        {
            XElement ele = oMessageElement.XPathSelectElement(path);
            if (ele is null)
            {
                this.CreateMessageElement(oMessageElement, path);
                int index = path.IndexOf("/@");
                string sElementPath = index > 0 ? path.Substring(0, index) : path;
                ele = oMessageElement.XPathSelectElement(sElementPath);
            }

            return ele;
        }

        private object InitializeList<T>(object value)
        {
            object objList;
            if (value is null || ReferenceEquals(value, string.Empty))
            {
                objList = new List<T>();
            }
            else
            {
                objList = (List<T>)value;
            }

            return objList;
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
                    if (value is null)
                    {
                        value = new Codes();
                        (value as Codes).Desc = string.Empty;
                    }

                    valueToSet = (value as Codes).Desc;
                    typeToSet = "code";
                    this.currentControlType = "code";
                    break;
                case "List`1":
                    if (value is null)
                    {
                        value = string.Empty;
                    }

                    valueToSet = value.ToString();
                    typeToSet = "List`1";
                    break;
                case "ThemeColor":
                    if (value is null)
                    {
                        value = string.Empty;
                    }

                    valueToSet = JsonConvert.SerializeObject(value);
                    typeToSet = "String";
                    break;
                default:
                    valueToSet = value is null ? string.Empty : value.ToString();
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
        private void SetValueToMessage(XElement oElement, string rmxRef, string value, string type)
        {
            string sAttributeName = string.Empty;
            if (rmxRef.EndsWith("]") && (rmxRef.IndexOf('[') > -1) && (rmxRef.IndexOf(']') > -1))
            {
                string sAttributeString = rmxRef[rmxRef.IndexOf('[') ..];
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
            else if (oTargetObject is XElement element)
            {
                element.Value = value;
                if (sAttributeName != string.Empty)
                {
                    element.SetAttributeValue("name", sAttributeName);
                    element.SetAttributeValue("type", type);
                }
            }
        }

        private string CheckForEntity(XElement oElement, string sElementName)
        {
            if (sElementName == "*")
            {
                XElement oSysFormNameEle = oElement.XPathSelectElement("./Document/ParamList/Param[@name='SysFormVariables']/FormVariables/SysFormName");
                if (oSysFormNameEle is object)
                {
                    sElementName = oSysFormNameEle.Value;
                    sElementName = sElementName.Substring(0, 1).ToUpper() + sElementName[1..];
                    if (sElementName.ToLower().Equals("entitymaint") || sElementName.ToLower().Equals("people"))
                    {
                        sElementName = "Entity";
                    }
                }
            }

            return sElementName;
        }

        private XObject AddAttributeToTarget(string sAttributeName, XObject oTargetObject)
        {
            if (!string.IsNullOrEmpty(sAttributeName))
            {
                XAttribute oAttribute = ((XElement)oTargetObject).Attribute(sAttributeName);
                if (oAttribute is null)
                {
                    oAttribute = new XAttribute(sAttributeName, string.Empty);
                    ((XElement)oTargetObject).Add(oAttribute);
                }

                oTargetObject = oAttribute;
            }

            return oTargetObject;
        }

        private XObject CreateElementFromName(ref XElement oParentElement, ref string sElementName)
        {
            XObject oTargetObject;
            string sAttributeString = sElementName[sElementName.IndexOf('[') ..];
            sElementName = sElementName.Remove(sElementName.IndexOf('['));
            this.GetAttributePosition(sAttributeString, out int iAttributeBeginPos, out int iAttributeEndPos);

            string sTempAttributeName = sAttributeString.Substring(iAttributeBeginPos + 1, iAttributeEndPos - iAttributeBeginPos - 1).Trim();

            oTargetObject = new XElement(sElementName);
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

            this.currentControlType = string.Empty;
            return oTargetObject;
        }

        private void AddElement(XElement oParentElement, XObject oTargetObject)
        {
            if (this.isFirst)
            {
                oParentElement.AddFirst(oTargetObject);
            }
            else
            {
                oParentElement.Add(oTargetObject);
            }
        }

        private void GetAttributePosition(string sAttributeString, out int iAttributeBeginPos, out int iAttributeEndPos)
        {
            iAttributeBeginPos = 0;
            iAttributeEndPos = 0;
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
                string sAttributeName = string.Empty;
                string sElementPath = index > 0 ? sRMXRef.Substring(0, index) : sRMXRef;
                if (index > 0)
                {
                    sAttributeName = sRMXRef[(index + 2) ..];
                }

                XElement oParentElement = null;
                string sElementName = string.Empty;
                XObject oTargetObject = oElement.XPathSelectElement(sElementPath);

                if (oTargetObject is null)
                {
                    index = sElementPath.LastIndexOf("/");
                    if (index > 0)
                    {
                        string sParentPath = sElementPath.Substring(0, index);
                        oParentElement = (XElement)this.CreateMessageElement(oElement, sParentPath);
                        sElementName = sElementPath[(index + 1) ..];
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

                    bool isNameElement = sElementName.EndsWith("]") && (sElementName.IndexOf('[') > -1) && (sElementName.IndexOf(']') > -1);
                    if (isNameElement)
                    {
                        oTargetObject = this.CreateElementFromName(ref oParentElement, ref sElementName);
                    }
                    else
                    {
                        sElementName = this.CheckForEntity(oElement, sElementName);

                        oTargetObject = new XElement(sElementName);
                    }

                    this.AddElement(oParentElement, oTargetObject);
                }

                oTargetObject = this.AddAttributeToTarget(sAttributeName, oTargetObject);

                return oTargetObject;
            }
            catch (XPathException e)
            {
                throw new RMAppException("Error occured while parsing Path.", e);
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
                    sElementName = elementPath[(index + 1) ..];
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
            if (oAttribute != null && oAttribute.Value != attribute)
            {
                index = elementPath.LastIndexOf("/");
                if (index > 0)
                {
                    string sParentPath = elementPath.Substring(0, index);
                    oParentElement = (XElement)this.CreateMessageElement(oElement, sParentPath);
                    sElementName = elementPath[(index + 1) ..];
                }
                else
                {
                    oParentElement = oElement;
                    sElementName = elementPath;
                }

                oTargetObject = new XElement(sElementName);
                oParentElement.Add(oTargetObject);
            }

            return oTargetObject;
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
                sPath = sPath[1..];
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
                path = path[1..];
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
            XElement oElement = null;
            IEnumerable<XElement> elements = null;
            int index = path.LastIndexOf("/");
            string sName = path[(index + 1) ..];
            if (sName.StartsWith("@") && type != "List`1")
            {
                sName = sName[1..];
                string sElementName = path.Substring(0, index);
                oElement = messageElement.XPathSelectElement(sElementName);
                return this.GetAttributeValue(type, oElement, sName);
            }

            if (type == "List`1")
            {
                index = path.IndexOf("/@");
                string sElementPath = index > 0 ? path.Substring(0, index) : path;
                elements = messageElement.XPathSelectElements(sElementPath + (!string.IsNullOrEmpty(mapattr.RowNodeName) && mapattr.RowNodeName.Contains('/') ? "/" + mapattr.RowNodeName.Substring(0, mapattr.RowNodeName.LastIndexOf('/')) : string.Empty));
            }
            else
            {
                oElement = messageElement.XPathSelectElement(path);
            }

            if (oElement is null && elements is null)
            {
                return "RETAINRMXVALUE";
            }

            if (oElement is object && oElement.HasElements)
            {
                return this.GetElementValue(oElement);
            }
            else
            {
                return this.GetelementValueByType(property, mapattr, type, oElement, ref elements);
            }
        }

        private object GetelementValueByType(PropertyInfo property, MappingAttribute mapattr, string type, XElement oElement, ref IEnumerable<XElement> elements)
        {
            switch (type)
            {
                case "Int32":
                    return Conversion.ConvertStrToInteger(oElement.Value);
                case "Double":
                    return Conversion.ConvertStrToDouble(oElement.Value);
                case "Boolean":
                    return oElement.Value.Equals("-1") || oElement.Value.Equals("1") || oElement.Value.Equals("True", StringComparison.InvariantCultureIgnoreCase);
                case "Single":
                    float.TryParse(oElement.Value, out float flReturnValue);
                    return flReturnValue;
                case "Codes":
                    return new Codes
                    {
                        Id = oElement.Attribute("codeid") is object ? Conversion.ConvertStrToInteger(oElement.Attribute("codeid").Value) : default,
                        Desc = oElement.Value,
                    };
                case "List`1":
                    return this.GetListValue(property, mapattr, ref elements);
                default:
                    return oElement.Value;
            }
        }

        private object GetElementValue(XElement oElement)
        {
            object value;
            XElement xmlChildName = XElement.Parse(HttpUtility.HtmlDecode(oElement.FirstNode.ToString()));

            switch (xmlChildName.Name.ToString())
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
                    value = oElement.ToString();
                    break;
                default:
                    value = oElement.FirstNode.ToString();
                    break;
            }

            return value;
        }

        private object GetListValue(PropertyInfo property, MappingAttribute mapattr, ref IEnumerable<XElement> elements)
        {
            if (property.PropertyType.GenericTypeArguments[0].Name.Contains("Dictionary"))
            {
                string dicFirstArgumentType = property.PropertyType.GenericTypeArguments[0].GenericTypeArguments[0].FullName;
                string dicSecondArgumentType = property.PropertyType.GenericTypeArguments[0].GenericTypeArguments[1].FullName;
                if (dicFirstArgumentType.Equals("System.String") && dicSecondArgumentType.Equals("System.Object"))
                {
                    return this.BindingList<object>(mapattr, ref elements);
                }
                else
                {
                    return this.BindingList<string>(mapattr, ref elements);
                }
            }
            else
            {
                string dicFirstArgumentType = property.PropertyType.GenericTypeArguments[0].Name;
                if (dicFirstArgumentType.Equals("String"))
                {
                    return this.BindingIdList<string>(mapattr, ref elements);
                }
                else if (dicFirstArgumentType.Equals("Int32"))
                {
                    return this.BindingIdList<int>(mapattr, ref elements);
                }
                else if (dicFirstArgumentType.Equals("Codes"))
                {
                    return this.BindingCodeList(mapattr, ref elements);
                }
            }

            return null;
        }

        private object GetAttributeValue(string type, XElement oElement, string sName)
        {
            object value = default;
            if (oElement is null)
            {
                return value;
            }

            if (oElement.Attribute(sName) != null)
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
                        float.TryParse(oElement.Attribute(sName).Value, out float flReturnValue);
                        value = flReturnValue;
                        break;
                    default:
                        value = oElement.Attribute(sName).Value;
                        break;
                }
            }

            return value;
        }

        private List<Codes> BindingCodeList(MappingAttribute mapattr, ref IEnumerable<XElement> elements)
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

            return lstCodes;
        }

        private List<T> BindingIdList<T>(MappingAttribute mapattr, ref IEnumerable<XElement> elements)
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

            return recordList;
        }

        private object BindingList<T>(MappingAttribute mapattr, ref IEnumerable<XElement> elements)
        {
            List<Dictionary<string, T>> recordList = new List<Dictionary<string, T>>();
            Dictionary<string, T> record;
            switch (mapattr.BindingMode)
            {
                case BindingMode.Attribute:
                    this.BindAttribute(elements, recordList);
                    break;
                case BindingMode.None:
                    if (!string.IsNullOrEmpty(mapattr.RowNodeName))
                    {
                        elements = elements.Descendants<XElement>(mapattr.RowNodeName);
                    }

                    foreach (XElement element in elements)
                    {
                        record = new Dictionary<string, T>();
                        if (element.HasAttributes)
                        {
                            this.BindIfElementHasAttributes(record, element);
                        }

                        if (element.HasElements)
                        {
                            this.BindElement(record, element);
                        }
                        else if (!string.IsNullOrEmpty(element.Value))
                        {
                            record.Add(element.Name.LocalName, (T)Convert.ChangeType(element.Value, typeof(T)));
                        }

                        recordList.Add(record);
                    }

                    break;
            }

            return recordList;
        }

        private void BindIfElementHasAttributes<T>(Dictionary<string, T> record, XElement element)
        {
            foreach (XAttribute attribute in element.Attributes())
            {
                if (attribute.Name.LocalName.ToUpper() == "VALUE" && int.TryParse(attribute.Value, out _))
                {
                    record.Add(attribute.Name.LocalName, (T)Convert.ChangeType(Conversion.ConvertObjToInt(attribute.Value, this.ClientId), typeof(T)));
                }
                else
                {
                    record.Add(attribute.Name.LocalName, (T)Convert.ChangeType(attribute.Value, typeof(T)));
                }
            }
        }

        private XElement BindElement(MappingAttribute mappingAttribute, dynamic obj1)
        {
            XElement xele;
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

            return xele;
        }

        private void BindElement<T>(Dictionary<string, T> record, XElement element)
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
        }

        private void BindAttribute<T>(IEnumerable<XElement> elements, List<Dictionary<string, T>> recordList)
        {
            Dictionary<string, T> record;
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

        private string GetElementPath(int index, string rmxRef, out string attributeName)
        {
            attributeName = string.Empty;
            if (index > 0)
            {
                attributeName = rmxRef[(index + 2) ..];
                return rmxRef.Substring(0, index);
            }
            else
            {
                return rmxRef;
            }
        }

        /// <summary>
        /// Add View Model Error.
        /// </summary>
        /// <param name="node">node.</param>
        /// <param name="message">message.</param>
        private void AddViewModelError(XmlNode node, ref ApiMessage message)
        {
            if (node.SelectSingleNode("//ExtendedStatusDesc") is object)
            {
                message = new ApiMessage
                {
                    Message = node.SelectSingleNode("//ExtendedStatusDesc").InnerText,
                    Type = MessageType.ERROR,
                };
                this.viewModel.Errors.Add(message);
            }
        }

        /// <summary>
        /// Get Theme Color.
        /// </summary>
        /// <param name="themeColor">Theme Color.</param>
        private ThemeColor GetThemeColor(string themeColor)
        {
            ThemeColor theme;
            try
            {
                var colors = new Dictionary<string, string>()
                {
                    { "#a970e8", "#5F249F" },
                    { "#008ecc", "#00A3E1" },
                    { "#788192", "#969696" },
                    { "#009688", "#00968f" },
                    { "#ed7117", "#ED9B33" },
                };
                theme = JsonConvert.DeserializeObject<ThemeColor>(themeColor);
                string existingColor = string.Empty;
                colors.TryGetValue(theme.Primary, out existingColor);

                if (!string.IsNullOrEmpty(existingColor))
                {
                    theme.Primary = existingColor;
                }
            }
            catch (Exception)
            {
                theme = JsonConvert.DeserializeObject<ThemeColor>("{'primary': '', 'effect': '','custom': false}");
            }

            return theme;
        }
    }
}