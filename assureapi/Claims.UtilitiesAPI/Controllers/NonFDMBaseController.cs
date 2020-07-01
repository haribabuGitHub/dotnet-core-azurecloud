using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using Claims.UtilitiesAPI.Models;
using Claims.BusinessAdaptor.Common;
using Claims.Security;
using System.Xml;
using Claims.Common;
using System.Xml.XPath;
using System.Reflection;
using Claims.UtilitiesAPI.Helpers;
using Microsoft.Extensions.Primitives;
using Microsoft.Extensions.Configuration;
using Claims.Model;
using System.Web;
using Claims.Models;

namespace Claims.UtilitiesAPI.Controllers
{    
    public abstract class NonFDMBaseController : ControllerBase
    {
        /// <summary>
        /// The user login
        /// </summary>
        private UserLogin userLogin = null;

        /// <summary>
        /// The current control type
        /// </summary>
        private string currentControlType = string.Empty;

        /// <summary>
        /// The is first
        /// </summary>
        private bool isFirst = false;

        /// <summary>
        /// The client identifier
        /// </summary>
        private int? clientId;

        /// <summary>
        /// The is from user interface.
        /// </summary>
        private bool? isFromUX = default(bool?);

        /// <summary>
        /// The view model
        /// </summary>
        public ViewModel viewModel = default(ViewModel);

        /// <summary>
        /// The errors
        /// </summary>
        BusinessAdaptorErrors errors = default(BusinessAdaptorErrors);

        /// <summary>
        /// Authentication Token
        /// </summary>
        private string authToken = string.Empty;

        /// <summary>
        /// AppSetting Keys
        /// </summary>
        private IConfiguration configKeys;

        /// <summary>
        /// User Name
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// Data source Name
        /// </summary>
        private string dsnName = string.Empty;

        /// <summary>
        /// Connection String List
        /// </summary>
        private ConnectionStrings ConnectionStringKeys;

        public NonFDMBaseController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            configKeys = configuration;
            ConnectionStringKeys = connectionStringProvider.GetConnectionStrings();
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
                    this.userLogin = (object.ReferenceEquals(this.Request.HttpContext.Items["UserLogin"] as UserLogin, null)) ? new UserLogin(UserName, DSNName, ClientId, configKeys, ConnectionStringKeys) : this.Request.HttpContext.Items["UserLogin"] as UserLogin;
                }

                return this.userLogin;
            }
        }

        /// <summary>
        /// Get ClientId
        /// </summary>
        protected virtual int ClientId
        {
            get
            {
                if (!this.clientId.HasValue)
                {
                    this.clientId = this.Request.Headers.TryGetValue("clientId", out StringValues value) ? Convert.ToInt32(value) : default(int);
                }
                return this.clientId.Value;
            }
        }

        /// <summary>
        /// Get ClientId
        /// </summary>
        protected virtual string UserName
        {
            get
            {
                if (string.IsNullOrEmpty(userName))
                {
                    this.Request.Headers.TryGetValue("userName", out StringValues value);
                    this.userName = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.userName;
            }
        }

        /// <summary>
        /// Get ClientId
        /// </summary>
        protected virtual string DSNName
        {
            get
            {
                if (string.IsNullOrEmpty(dsnName))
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
        public BusinessAdaptorErrors Errors
        {
            get
            {
                if (object.ReferenceEquals(this.errors, null))
                {
                    this.errors = object.ReferenceEquals(this.Request.HttpContext.Items["Errors"] as BusinessAdaptorErrors, null) ? new BusinessAdaptorErrors(ClientId) : this.Request.HttpContext.Items["Errors"] as BusinessAdaptorErrors;
                }

                return this.errors;
            }
        }

        protected string AuthenticationToken
        {
            get
            {
                if (string.IsNullOrEmpty(authToken))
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

        protected bool CallCWS(string functionName, XElement oMessageElement, out string sCWSresponse, bool bGetControlData, bool bSetControlData, ViewModel viewModel)
        {
            sCWSresponse = string.Empty;
            if (oMessageElement == null)
            {
                oMessageElement = this.NonFDMMessageTemplate;
            }

            oMessageElement.XPathSelectElement("./Call/Function").Value = functionName;
            if (bGetControlData)
            {
                BindNonFDMCWSControlCollection2Data(viewModel, oMessageElement);
            }

            sCWSresponse = CallCWSService(oMessageElement.ToString());
            XmlDocument oFDMPageDom = new XmlDocument();
            oFDMPageDom.LoadXml(sCWSresponse);
            XmlNode oInstanceNode = oFDMPageDom.SelectSingleNode("/ResultMessage/Document");
            XElement oMessageRespElement = XElement.Parse(oInstanceNode.OuterXml);
            oFDMPageDom.LoadXml(oInstanceNode.OuterXml);

            if (bSetControlData)
            {
                BindDataToControl(oMessageRespElement, viewModel);
            }

            return true;
        }

        /// <summary>
        /// Calls the CWS service.
        /// </summary>
        /// <param name="MessageTemplate">The message template.</param>
        /// <returns></returns>
        /// <exception cref="System.Exception"></exception>
        public string CallCWSService(string MessageTemplate)
        {
            string sReturn = string.Empty;
            try
            {
                CommonService cs = new CommonService(UserLogin, configKeys, ConnectionStringKeys);
                XElement xmlTree = XElement.Parse(MessageTemplate);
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
                            if (!object.ReferenceEquals(node.SelectSingleNode("//ExtendedStatusDesc"), null))
                            {
                                message = new APIMessage();
                                message.Message = node.SelectSingleNode("//ExtendedStatusDesc").InnerText;
                                message.Type = MessageType.ERROR;
                                this.viewModel.Errors.Add(message);
                            }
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
        /// Binds the data to control.
        /// </summary>
        /// <param name="oMessageRespElement">The o message resp element.</param>
        /// <param name="viewModel">The view model.</param>
        private void BindDataToControl(XElement oMessageRespElement, ViewModel viewModel)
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
                    GetValueAndType(ref value, type, out valueToSet, out typeToSet);

                    switch (type)
                    {
                        case "Codes":
                            this.SetValueToMessage(oMessageElement, this.GetRequestRefPath(string.Format("{0}/@codeid", mappingAttribute.rmARef)), (value as Codes).Id.ToString(), typeToSet, false);
                            break;
                        case "List`1":
                            if (property.PropertyType.GenericTypeArguments.Count() == 1)
                            {
                                string dicFirstArgumentType = property.PropertyType.GenericTypeArguments[0].FullName;
                                dynamic objList;
                                if (dicFirstArgumentType == "System.String")
                                {
                                    if (object.ReferenceEquals(value, null) || object.ReferenceEquals(value, string.Empty))
                                    {
                                        objList = new List<string>();
                                    }
                                    else
                                    {
                                        objList = (List<string>)value;
                                    }
                                }
                                else
                                {
                                    if (object.ReferenceEquals(value, null) || object.ReferenceEquals(value, string.Empty))
                                    {
                                        objList = new List<int>();
                                    }
                                    else
                                    {
                                        objList = (List<int>)value;
                                    }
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
                                        xele.SetAttributeValue("value", objList[i]);

                                        ele.Add(xele);
                                    }
                                }
                            }

                            else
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
                    currentControlType = "code";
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
        /// <param name="sRMXRef">The s RMX reference.</param>
        /// <param name="sValue">The s value.</param>
        /// <param name="type">The type.</param>
        /// <param name="bOverride">if set to <c>true</c> [b override].</param>
        private void SetValueToMessage(XElement oElement, string sRMXRef, string sValue, string type, bool bOverride)
        {
            string sAttributeName = string.Empty;
            if ((sRMXRef.EndsWith("]") && (sRMXRef.IndexOf('[') > 0) && (sRMXRef.IndexOf(']') > 0)))
            {
                string sAttributeString = sRMXRef.Substring(sRMXRef.IndexOf('['));
                sRMXRef = sRMXRef.Remove(sRMXRef.IndexOf('['));
                int iAttributeBeginPos = sAttributeString.IndexOf("'");
                int iAttributeEndPos = sAttributeString.LastIndexOf("'");
                sAttributeName = sAttributeString.Substring(iAttributeBeginPos + 1, (iAttributeEndPos - iAttributeBeginPos - 1)).Trim();
            }

            XObject oTargetObject = null;
            oTargetObject = !string.IsNullOrEmpty(sAttributeName) ? this.CreateMessageElement(oElement, sRMXRef, sAttributeName) : this.CreateMessageElement(oElement, sRMXRef);

            if (oTargetObject is XAttribute)
            {
                (oTargetObject as XAttribute).Value = sValue;
            }
            else if (oTargetObject is XElement)
            {
                ((XElement)oTargetObject).Value = sValue;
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
                if (index > 0)
                {
                    sElementPath = sRMXRef.Substring(0, index);
                    sAttributeName = sRMXRef.Substring(index + 2);
                }
                else
                {
                    sElementPath = sRMXRef;
                }

                XElement oParentElement = null;
                string sElementName = string.Empty;
                XObject oTargetObject = oElement.XPathSelectElement(sElementPath);

                if (oTargetObject == null)
                {
                    index = sElementPath.LastIndexOf("/");
                    if (index > 0)
                    {
                        string sParentPath = sElementPath.Substring(0, index);
                        oParentElement = (XElement)CreateMessageElement(oElement, sParentPath);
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

                    if ((sElementName.EndsWith("]") && (sElementName.IndexOf('[') > 0) && (sElementName.IndexOf(']') > 0)))
                    {
                        string sAttributeString = sElementName.Substring(sElementName.IndexOf('['));
                        sElementName = sElementName.Remove(sElementName.IndexOf('['));
                        int iAttributeBeginPos = 0;
                        int iAttributeEndPos = 0;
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
                        string sTempAttributeName = sAttributeString.Substring(iAttributeBeginPos + 1, (iAttributeEndPos - iAttributeBeginPos - 1)).Trim();

                        oTargetObject = new XElement(sElementName);
                        if (sAttributeString.IndexOf("[.") < 0)
                        {
                            ((XElement)oTargetObject).SetAttributeValue("name", sTempAttributeName);
                            ((XElement)oTargetObject).SetAttributeValue("type", currentControlType);
                        }
                        else
                        {
                            ((XElement)oTargetObject).SetValue(sTempAttributeName);

                            if ((oParentElement.Parent.Nodes().Count() != 1) || (oParentElement.HasElements))
                            {
                                XElement oNewParentObject = new XElement(oParentElement.Name);
                                oParentElement.Parent.Add(oNewParentObject);
                                oParentElement = oNewParentObject;
                            }
                        }
                        currentControlType = "";
                    }
                    else
                    {
                        if (sElementName == "*")
                        {
                            XElement oSysFormNameEle = oElement.XPathSelectElement("./Document/ParamList/Param[@name='SysFormVariables']/FormVariables/SysFormName");
                            if (oSysFormNameEle != null)
                            {
                                sElementName = oSysFormNameEle.Value;
                                sElementName = sElementName.Substring(0, 1).ToUpper() + sElementName.Substring(1);
                                if (sElementName.ToLower().Equals("entitymaint") || sElementName.ToLower().Equals("people"))
                                {
                                    sElementName = "Entity";
                                }
                            }
                        }
                        oTargetObject = new XElement(sElementName);
                    }

                    if (isFirst)
                    {
                        oParentElement.AddFirst(oTargetObject);
                    }
                    else
                    {
                        oParentElement.Add(oTargetObject);
                    }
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

        /// <summary>
        /// Creates the message element.
        /// </summary>
        /// <param name="oElement">The o element.</param>
        /// <param name="sRMXRef">The s RMX reference.</param>
        /// <param name="sAttribute">The s attribute.</param>
        /// <returns></returns>
        private XObject CreateMessageElement(XElement oElement, string sRMXRef, string sAttribute)
        {
            int index = sRMXRef.IndexOf("/@");
            string sElementPath = string.Empty;
            string sAttributeName = string.Empty;
            if (index > 0)
            {
                sElementPath = sRMXRef.Substring(0, index);
                sAttributeName = sRMXRef.Substring(index + 2);
            }
            else
            {
                sElementPath = sRMXRef;
            }

            XElement oParentElement = null;
            string sElementName = string.Empty;
            XObject oTargetObject = oElement.XPathSelectElement(sElementPath);
            if (oTargetObject == null)
            {
                index = sElementPath.LastIndexOf("/");
                if (index > 0)
                {
                    string sParentPath = sElementPath.Substring(0, index);
                    oParentElement = (XElement)CreateMessageElement(oElement, sParentPath);
                    sElementName = sElementPath.Substring(index + 1);
                }
                else
                {
                    oParentElement = oElement;
                    sElementName = sElementPath;
                }

                oTargetObject = new XElement(sElementName);
                oParentElement.Add(oTargetObject);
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

            oAttribute = ((XElement)oTargetObject).Attribute("name");
            if (oAttribute != null)
            {
                if (oAttribute.Value != sAttribute)
                {
                    index = sElementPath.LastIndexOf("/");
                    if (index > 0)
                    {
                        string sParentPath = sElementPath.Substring(0, index);
                        oParentElement = (XElement)CreateMessageElement(oElement, sParentPath);
                        sElementName = sElementPath.Substring(index + 1);
                    }
                    else
                    {
                        oParentElement = oElement;
                        sElementName = sElementPath;
                    }

                    oTargetObject = new XElement(sElementName);
                    oParentElement.Add(oTargetObject);
                }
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
        /// <returns></returns>
        private object GetReturnValue(XElement messageElement, string path, PropertyInfo property, MappingAttribute mapattr = null)
        {
            string type = property.PropertyType.Name;
            path = path.Replace("./Document/", "./");
            object value = default(object);
            XElement oElement = null;
            IEnumerable<XElement> elements = null;
            int index = path.LastIndexOf("/");
            string sName = path.Substring(index + 1);
            if (sName.StartsWith("@") && type != "List`1")
            {
                sName = sName.Substring(1);
                string sElementName = path.Substring(0, index);
                oElement = messageElement.XPathSelectElement(sElementName);
                if (oElement != null)
                {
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
                            default:
                                value = oElement.Attribute(sName).Value;
                                break;
                        }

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
                    if (index > 0)
                    {
                        sElementPath = path.Substring(0, index);
                        sAttributeName = path.Substring(index + 2);
                    }
                    else
                    {
                        sElementPath = path;
                    }
                    elements = messageElement.XPathSelectElements(sElementPath + (!string.IsNullOrEmpty(mapattr.RowNodeName) && mapattr.RowNodeName.Contains('/') ? "/" + mapattr.RowNodeName.Substring(0, mapattr.RowNodeName.LastIndexOf('/')) : string.Empty));
                }
                else
                {
                    oElement = messageElement.XPathSelectElement(path);
                }

                if (oElement != null || elements != null)
                {
                    if (oElement != null && oElement.HasElements)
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
                                value = oElement.ToString();
                                break;
                            default:
                                value = oElement.FirstNode.ToString();
                                break;
                        }
                    }
                    else
                    {
                        switch (type)
                        {
                            case "Int32":
                                value = Conversion.ConvertStrToInteger(oElement.Value);
                                break;
                            case "Double":
                                value = Conversion.ConvertStrToDouble(oElement.Value);
                                break;
                            case "Boolean":
                                value = oElement.Value.Equals("-1") || oElement.Value.Equals("1") || oElement.Value.Equals("True", StringComparison.InvariantCultureIgnoreCase) ? true : false;
                                break;
                            case "Codes":
                                Codes code = new Codes();
                                code.Id = !object.ReferenceEquals(oElement.Attribute("codeid"), null) ? Conversion.ConvertStrToInteger(oElement.Attribute("codeid").Value) : default(int);
                                code.Desc = oElement.Value;
                                value = code;
                                break;
                            case "List`1":
                                if (property.PropertyType.GenericTypeArguments.Count() == 1) 
                                {
                                    string dicFirstArgumentType = property.PropertyType.GenericTypeArguments[0].FullName;
                                    if (dicFirstArgumentType.Equals("System.String"))
                                        BindingIdList<string>(mapattr, ref value, ref elements);
                                    else
                                        BindingIdList<int>(mapattr, ref value, ref elements);
                                }
                                else 
                                {
                                    string dicFirstArgumentType = (((property.PropertyType).GenericTypeArguments[0]).GenericTypeArguments[0]).FullName;
                                    string dicSecondArgumentType = (((property.PropertyType).GenericTypeArguments[0]).GenericTypeArguments[1]).FullName;
                                    if (dicFirstArgumentType.Equals("System.String") && dicSecondArgumentType.Equals("System.Object"))
                                        BindingList<object>(mapattr, ref value, ref elements);
                                    else
                                        BindingList<string>(mapattr, ref value, ref elements); 
                                }
                                break;
                            default:
                                value = oElement.Value;
                                break;
                        }
                    }
                }
                else
                {
                    if (path.Contains("SysPropertyStore"))
                    {
                        path = path.Replace("Param[@name='SysPropertyStore']", "Param[@name='SysPropertyStore']/Instance");
                    }
                    value = "RETAINRMXVALUE";
                }
            }

            return value;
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
            int x;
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
                                if (attribute.Name.LocalName.ToUpper() == "VALUE" && int.TryParse(attribute.Value, out x))
                                    record.Add(attribute.Name.LocalName, (T)Convert.ChangeType(Conversion.ConvertObjToInt(attribute.Value, ClientId), typeof(T)));
                                else
                                    record.Add(attribute.Name.LocalName, (T)Convert.ChangeType(attribute.Value, typeof(T)));
                            }
                        }

                        if (element.HasElements)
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
                        else if (!string.IsNullOrEmpty(element.Value))
                        {
                            record.Add(element.Name.LocalName, (T)Convert.ChangeType(element.Value, typeof(T)));
                        }
                        if (typeof(T).Equals(typeof(object)) && !record.ContainsKey("Links"))
                        {
                            record.Add("Links", this.GenerateLinkPath());
                        }
                        recordList.Add(record);
                    }
                    break;
            }
            value = recordList;
        }

        /// <summary>
        /// Changes the message value.
        /// </summary>
        /// <param name="xml">The XML.</param>
        /// <param name="nodeToChange">The nodetochange.</param>
        /// <param name="nodeValue">The nodevalue.</param>
        /// <returns></returns>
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

        protected internal virtual dynamic GenerateLinkPath()
        {
            return null;
        }
    }
}