namespace Claims.API.Helper
{
    using Claims.Application;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Infrastructure;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Newtonsoft.Json;    
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.XPath;
    using System.Xml.Xsl;

    public class ViewHelper
    {
        private static readonly object lockObject = new();
        private XElement supplementalGroupAssociation = default;
        private XslCompiledTransform xslJsonTransform = default;
        private readonly string formName;
        private readonly BetterExpando sysExData;
        private readonly int viewId;
        private readonly IWebHostEnvironment webHostEnvironment;
        private readonly UserLogin userLogin;
        private string userprefxml;
        private UXViewModel viewUX = default;

        public ViewHelper(UserLogin userLogin, int viewId, string formName, BetterExpando sysExData, IWebHostEnvironment webHostEnvironment)
        {
            this.userLogin = userLogin;
            this.viewId = viewId;
            this.formName = formName;
            this.sysExData = sysExData;
            this.webHostEnvironment = webHostEnvironment;
        }

        public XslCompiledTransform XslJsonTransform
        {
            get
            {
                if (xslJsonTransform == default(XslCompiledTransform))
                {
                    xslJsonTransform = new XslCompiledTransform(true);
                    XsltSettings xsltSettings = new()
                    {
                        EnableScript = true
                    };
                    XmlUrlResolver xmlUrlResolver = new XmlUrlResolver();
                    xslJsonTransform.Load(Path.Combine(webHostEnvironment.ContentRootPath, Path.Combine("App_Data", "jsonTransform.xslt")), xsltSettings, xmlUrlResolver);
                }

                return xslJsonTransform;
            }
        }

        protected string UserPrefXML
        {
            get
            {
                if (string.IsNullOrEmpty(userprefxml))
                {
                    userprefxml = GetUserPrefXML();
                }

                return userprefxml;
            }

            set => userprefxml = value;
        }

        private XElement SupplementalGroupAssociation
        {
            get
            {
                if (supplementalGroupAssociation is not null)
                {
                    return supplementalGroupAssociation;
                }

                lock (lockObject)
                {
                    string mappingFilePath = RMConfigurator.CombineFilePath(new RMConfigurator(userLogin.Configuration).AppFilesPath, "TableMaintenance");
                    supplementalGroupAssociation = XElement.Load(mappingFilePath + "\\RMSUPPGA.XML");
                }

                return supplementalGroupAssociation;
            }
        }

        private UXViewModel View
        {
            get
            {
                viewUX ??= GetView();
                return viewUX;
            }
        }

        public List<string> GetOptimisticLockFields()
        {
            List<string> optimisticLockFields = new();
            List<string> refs = default;
            if (!string.IsNullOrEmpty(View?.UXView))
            {
                XDocument document = XDocument.Parse(View.UXView);
                refs = document.Descendants("control").ToList().FindAll(x => x.Attribute("ref") is not null && !string.IsNullOrEmpty(x.Attribute("ref").Value) && x.Attribute("ref").Value.EndsWith("DttmRcdLastUpd", StringComparison.InvariantCultureIgnoreCase)).Select(x => x.Attribute("ref").Value).ToList();
                if (refs is not null && refs.Count > 0)
                {
                    refs.ForEach(x =>
                    {
                        List<string> refComponents = x.Split('/').ToList();
                        refComponents.Reverse();
                        optimisticLockFields.Add(refComponents.Skip(1).First());
                    });
                }
            }

            return optimisticLockFields;
        }

        public List<string> PopulateSerializationConfig()
        {
            List<string> serializationConfig = default;
            if (!string.IsNullOrEmpty(View?.UXView))
            {
                XDocument document = XDocument.Parse(View.UXView);
                XElement element = document.Descendants("internal").FirstOrDefault(x => x.Attribute("name") is not null && x.Attribute("name").Value.Equals("SysSerializationConfig"));
                if (element is not null)
                {
                    serializationConfig = new List<string>();
                    foreach (XElement node in element.Descendants())
                    {
                        serializationConfig.Add(node.Name.LocalName);
                    }
                }
            }

            return serializationConfig;
        }

        internal static void SupplementalGridNode(XDocument view, List<Dictionary<string, string>> modifiedControlsList)
        {
            if (modifiedControlsList is null)
            {
                return;
            }

            XElement objSuppGridGrp = null;
            IEnumerable<XElement> grids = view.Descendants("control").Where(x => x.Attribute("type") is not null && x.Attribute("type").Value.Equals("zapatecgrid", StringComparison.InvariantCultureIgnoreCase));
            string maxRows = string.Empty;
            string minRows = string.Empty;

            Dictionary<string, string> control = modifiedControlsList.Find(x => x.ContainsKey("id") && x["id"] == "zapatecmaxrows");
            if (control is not null && control.ContainsKey("Text"))
            {
                maxRows = control["Text"];
            }

            control = modifiedControlsList.Find(x => x.ContainsKey("id") && x["id"] == "zapatecminrows");
            if (control is not null && control.ContainsKey("Text"))
            {
                minRows = control["Text"];
            }

            objSuppGridGrp = new XElement("suppgrid");

            foreach (XElement node in grids)
            {
                string name = node.Attribute("name").Value;
                control = modifiedControlsList.Find(x => x.ContainsKey("id") && x["id"] == $"{name}_zapatecgridxml");
                if (control is not null && control.TryGetValue("Text", out string value))
                {
                    string columnNames = string.Join("~", XDocument.Parse(value).Descendants("title").Select(x => x.Value).ToList());
                    node.Add(new XAttribute("columnDef", columnNames));
                    node.SetAttributeValue("minRows", minRows);
                    node.SetAttributeValue("maxRows", maxRows);
                }

                objSuppGridGrp.Add(new XElement("displaycolumn", node));
            }

            SupplementalGridNodeToolbar(ref objSuppGridGrp, view);
        }

        internal static void SupplementalGridNodeToolbar(ref XElement objSuppGridGrp, XDocument view)
        {
            if (objSuppGridGrp.Descendants("displaycolumn").Any())
            {
                var toolbar = view.Descendants("toolbar")?.LastOrDefault();
                if (toolbar == null)
                {
                    return;
                }
                toolbar.AddBeforeSelf(objSuppGridGrp);
            }
        }

        internal static void SupplementalHistoryGridNode(XDocument view, List<Dictionary<string, string>> modifiedControlsList)
        {
            if (modifiedControlsList is null)
            {
                return;
            }

            IEnumerable<XElement> grids = view.Descendants("control").Where(x => x.Attribute("type") is not null && x.Attribute("type").Value.Equals("ZapatecHistoryGrid", StringComparison.InvariantCultureIgnoreCase));
            XElement objSuppGridGrp = new("supphistgrid");

            foreach (XElement node in grids)
            {
                string name = node.Attribute("name").Value;
                Dictionary<string, string> control = modifiedControlsList.Find(x => x.ContainsKey("id") && x["id"] == $"{name}_zapatecgridxml");
                if (control != null && control.TryGetValue("Text", out string value))
                {
                    string columnNames = string.Join("~", XDocument.Parse(value).Descendants("title").Select(x => x.Value).ToList());
                    node.Add(new XAttribute("columnDef", columnNames));
                }

                objSuppGridGrp.Add(new XElement("displaycolumn", node));
            }

            if (objSuppGridGrp.Descendants("displaycolumn").Any())
            {
                var viewToolbarDescendants = view.Descendants("toolbar").LastOrDefault();
                viewToolbarDescendants?.AddBeforeSelf(objSuppGridGrp);
            }
        }

        internal void UpdateView(bool isViewPermissionEnabled, RequestData responseData, HttpRequest request, Action<UXImpl, XDocument> action)
        {
            StringWriter sw = new StringWriter();
            XsltArgumentList xsltArgs = new XsltArgumentList();
            XmlDocument viewXmlDoc = new XmlDocument();
            bool enableTemporaryAccess = false;
            if (!string.IsNullOrEmpty(View.UXView))
            {
                viewXmlDoc.LoadXml(View.UXView);
                XDocument document = XDocument.Parse(View.UXView);
                UpdateViewBreak(isViewPermissionEnabled, ref document);

                 XElement formElement = null;
                formElement = document.Descendants("form").FirstOrDefault();
                formElement?.SetAttributeValue("isTabView", View.IsTabView.Equals(-1) ? "true" : "false");

                UXImpl objUxImp = new UXImpl(document)
                {
                    ShowTempAccess = enableTemporaryAccess
                };
                List<string> killNodes = !string.IsNullOrEmpty(responseData.SysKilledNodes) ? responseData.SysKilledNodes.Split('|').ToList() : new List<string>();
                List<string> displayNodes = !string.IsNullOrEmpty(responseData.SysDisplayNodes) ? responseData.SysDisplayNodes.Split('|').ToList() : new List<string>();
                List<string> nodesToBeKilled = killNodes.FindAll(x => !displayNodes.Contains(x));

                UpdateViewBreak1(ref nodesToBeKilled, responseData, ref document);
                if (responseData.ModifyControlProperties != null)
                {
                    UpdateViewBreak2(ref document, responseData);
                }

                UpdateViewBreak3(ref objUxImp, ref document, responseData, request);
                UpdateViewBreak4(ref objUxImp, ref document, responseData, enableTemporaryAccess);                

                objUxImp.ReadOnlyFieldMarkNode = responseData.SysReadOnlyFieldMarkNode;
                objUxImp.ReadOnlyNodes = responseData.SysReadOnlyNodes;
                objUxImp.ReadWriteNodes = responseData.SysReadWriteNodes;
                objUxImp.RequiredForNavigation = responseData.RequiredForNavigation;
                objUxImp.LookUpButtonReadOnlyNodes = responseData.SysLookUpButtonReadOnlyNodes;
                objUxImp.LookUpInputFieldReadOnlyNodes = responseData.SysLookUpInputFieldReadOnlyNodes;
                SetRightChildExpendAttribute(ref objUxImp, responseData.SysFormName);
                action(objUxImp, document);
                xsltArgs.AddExtensionObject("urn:UXImpl", objUxImp);
                xsltArgs.AddParam("controloverlimitsetting", string.Empty, 50);
                xsltArgs.AddParam("controllimitsetting", string.Empty, 16);
                XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                string result = Convert.ToString(sw).Replace("$$^^$$,", string.Empty).Replace("#$&amp;#", "<br/>");

                UpdateViewBreak5(ref objUxImp, responseData);

                responseData.View = JsonConvert.DeserializeObject(result);
            }
        }

        internal void ViewRequiredFieldsVaidation(ViewModel viewModel, List<string> byPassMandotoryCheck)
        {
            XmlDocument viewXmlDoc = new XmlDocument();
            if (!string.IsNullOrEmpty(View.UXView))
            {
                viewXmlDoc.LoadXml(View.UXView);
                var nodeList = viewXmlDoc.SelectNodes("//group/displaycolumn/control");
                foreach(XmlNode node in nodeList)
                {
                    if (node.Attributes["required"] != null && node.Attributes["required"].Value == "yes" && node.Attributes["ref"] != null)
                    {
                        var refValue = node.Attributes["ref"].Value;
                        var title = node.Attributes["title"].Value;
                        refValue = UpdateRefValue(refValue);
                        if(byPassMandotoryCheck != null && byPassMandotoryCheck.Count > 0 && byPassMandotoryCheck.Contains(refValue))
                        {
                            continue;
                        }

                        ViewRequiredField(viewModel, refValue, title);
                    }
                }              
            }
        }

        private void ViewRequiredField(ViewModel viewModel, string refValue, string title)
        {
            int id;
            string shortCode;
            var getTypeName = viewModel.GetType().GetProperty(refValue).GetValue(viewModel, null).GetType().Name;            
            if (getTypeName != null)
            {
                switch (getTypeName.ToString())
                {
                    case "Codes":
                        id = ((Codes)viewModel.GetType().GetProperty(refValue).GetValue(viewModel, null)).Id;
                        shortCode = ((Codes)viewModel.GetType().GetProperty(refValue).GetValue(viewModel, null)).ShortCode;
                        if (id == 0 && string.IsNullOrEmpty(shortCode))
                        {
                            throw new RMAppException(string.Format(Globalization.GetString("Event.MandatoryField.Error", this.userLogin.ClientId, this.userLogin.objUser.NlsCode.ToString()), title));
                        }
                        break;

                    case "Int32":
                    case "String":
                        shortCode = viewModel.GetType().GetProperty(refValue).GetValue(viewModel, null).ToString();
                        if (string.IsNullOrEmpty(shortCode))
                        {
                            throw new RMAppException(string.Format(Globalization.GetString("Event.MandatoryField.Error", this.userLogin.ClientId, this.userLogin.objUser.NlsCode.ToString()), title));
                        }
                        break;

                    default:
                        dynamic objTemp = viewModel.GetType().GetProperty(refValue).GetValue(viewModel, null);
                        ViewRequiredFieldBreak(objTemp, title);
                        break;
                }
            }
        }

        private void ViewRequiredFieldBreak(dynamic objTemp, string title)
        {
            object ctrlValue;
            if (objTemp.GetType().IsGenericType && objTemp.GetType().GetGenericTypeDefinition() == typeof(List<>))
            {
                foreach (dynamic o in objTemp)
                {
                    if (o.GetType().GetProperty("Id") == null)
                    {
                        throw new RMAppException(string.Format(Globalization.GetString("Event.MandatoryField.Error", this.userLogin.ClientId, this.userLogin.objUser.NlsCode.ToString()), title));
                    }
                }
            }
            else
            {
                if (objTemp.GetType().GetProperty("Id") != null)
                {
                    ctrlValue = objTemp.Id;
                    if ((int)ctrlValue == 0 || (int)ctrlValue < 0)
                    {
                        throw new RMAppException(string.Format(Globalization.GetString(" Event.MandatoryField.Error", this.userLogin.ClientId, this.userLogin.objUser.NlsCode.ToString()), title));
                    }
                }
            }
        }

        private static void UpdateViewBreak(bool isViewPermissionEnabled, ref XDocument document)
        {
            if (!isViewPermissionEnabled)
            {
                IEnumerable<XElement> groups = document.Descendants("group").ToList();
                foreach (XElement element in groups)
                {
                    element.Remove();
                }

                document.Descendants("toolbar").Remove();
            }
            else
            {
                IEnumerable<XElement> toolbarButtons = document.Descendants("toolbar").Descendants("button").ToList();
                foreach (XElement button in toolbarButtons)
                {
                    if (!button.Attribute("type").Value.Equals("save", StringComparison.InvariantCultureIgnoreCase) && !button.Attribute("type").Value.Equals("delete", StringComparison.InvariantCultureIgnoreCase))
                    {
                        button.Remove();
                    }
                }
            }
        }

        private static void UpdateViewBreak1(ref List<string> nodesToBeKilled, RequestData responseData, ref XDocument document)
        {
            foreach (string nodeName in nodesToBeKilled)
            {
                document.Descendants("button").Where(node => node.Attribute("type") != null && nodeName.Equals((string)node.Attribute("type"))).Remove();
                document.Descendants("button").Where(node => node.Attribute("name") != null && nodeName.Equals((string)node.Attribute("name"))).Remove();
                document.Descendants("buttonscript").Where(node => node.Attribute("name") != null && nodeName.Equals((string)node.Attribute("name"))).Remove();
                document.Descendants("control").Where(node => node.Attribute("name") != null && nodeName.Equals((string)node.Attribute("name"))).Remove();
                document.Descendants("group").Where(node => node.Attribute("name") != null && nodeName.Equals((string)node.Attribute("name"))).Remove();
                document.Descendants("section").Where(node => node.Attribute("name") != null && nodeName.Equals((string)node.Attribute("name"))).Remove();
            }

            if (!string.IsNullOrEmpty(responseData.SysKillFieldMarkNode))
            {
                foreach (string nodeName in responseData.SysKillFieldMarkNode.Split('|'))
                {
                    document.Descendants("button").Where(node => node.Attribute("name") != null && nodeName.Equals((string)node.Attribute("name"))).Remove();
                    document.Descendants("button").Where(node => node.Attribute("type") != null && ((string)node.Attribute("type")).StartsWith(nodeName)).Remove();
                    document.Descendants("buttonscript").Where(node => node.Attribute("name") != null && ((string)node.Attribute("name")).StartsWith(nodeName)).Remove();
                    document.Descendants("control").Where(node => node.Attribute("name") != null && ((string)node.Attribute("name")).StartsWith(nodeName)).Remove();
                }
            }

            document.Descendants("button").Where(node => node.Attribute("hideinux") != null && node.Attribute("hideinux").Value == "true").Remove();


        }

        private static void UpdateViewBreak2(ref XDocument document, RequestData responseData)
        {
            foreach (string key in responseData.ModifyControlProperties.Keys)
            {
                foreach (ModifycontrolProperty objProperties in responseData.ModifyControlProperties[key])
                {
                    XElement element = key.Equals("formsubtitle")
                        ? document.Descendants("subtitle").FirstOrDefault()
                        : document.Descendants().FirstOrDefault(node => node.Attribute("name") != null && string.Equals(node.Attribute("name").Value, key, StringComparison.InvariantCultureIgnoreCase));
                    if (element is not null)
                    {
                        XAttribute objAttribute = element.Attributes(objProperties.PropertyName).FirstOrDefault();
                        if (objAttribute != null)
                        {
                            objAttribute.SetValue(objProperties.PropertyValue);
                        }
                        else
                        {
                            objAttribute = new XAttribute(objProperties.PropertyName, objProperties.PropertyValue);
                            element.Add(objAttribute);
                        }
                    }
                }
            }
        }

        private void UpdateViewBreak3(ref UXImpl objUxImp, ref XDocument document, RequestData responseData, HttpRequest request)
        {
            if (request.Method.Equals("GET", StringComparison.InvariantCultureIgnoreCase)
                    && responseData.SysFormId <= 0
                    && !userLogin.IsAllowedEx(responseData.SysSid, FormBase.RMO_CREATE)
                || responseData.SysReadOnlyNodes is not null && (responseData.SysReadOnlyNodes.Contains("readOnlyPage") || responseData.SysReadOnlyNodes.Contains("readOnlyPageExceptSupp") && responseData.SysReadOnlyNodes.Contains("readOnlyPageForSupp")))
            {
                document.Descendants("button").Where(node => node.Attribute("type") != null && ((string)node.Attribute("type")).Equals("save")).Remove();
                responseData.ViewModel.Links.RemoveAll(x => x.Method.Equals(HttpMethod.Post.Method));
                responseData.ViewModel.Links.RemoveAll(x => x.Method.Equals(HttpMethod.Put.Method));
            }

            if (!userLogin.IsAllowedEx(responseData.SysSid, FormBase.RMO_DELETE))
            {
                responseData.ViewModel.Links.RemoveAll(x => x.Method.Equals(HttpMethod.Delete.Method));
                document.Descendants("button").Where(node => node.Attribute("type") != null && ((string)node.Attribute("type")).Equals("delete")).Remove();
            }

            objUxImp.MakeControlMandatoryList = new List<string>();
            if (responseData.UpdateSysRequired != null)
            {
                foreach (string obj in responseData.UpdateSysRequired)
                {
                    objUxImp.MakeControlMandatoryList.Add(obj);
                }
            }

            objUxImp.MakeControlNonMandatoryList = new List<string>();
            if (!string.IsNullOrEmpty(responseData.SysNotReqNew))
            {
                foreach (string obj in responseData.SysNotReqNew.Split('|'))
                {
                    objUxImp.MakeControlNonMandatoryList.Add(obj);
                }
            }
        }

        private static void UpdateViewBreak5(ref UXImpl objUxImp, RequestData responseData)
        {
            if (responseData.ViewModel.SysExData != null)
            {
                if (!responseData.ViewModel.SysExData.ContainsKey("SysRequired"))
                {
                    responseData.ViewModel.SysExData.Add("SysRequired", string.Join(",", objUxImp.MakeControlMandatoryList.ToArray()));
                }
                else
                {
                    responseData.ViewModel.SysExData["SysRequired"] = string.Join(",", objUxImp.MakeControlMandatoryList.ToArray());
                }
            }

            if (!responseData.ViewModel.SysExData?.ContainsKey("SysNotRequired"))
            {
                responseData.ViewModel.SysExData.Add("SysNotRequired", string.Join(",", objUxImp.MakeControlNonMandatoryList.ToArray()));
            }

            if (!responseData.ViewModel.SysExData?.ContainsKey("SysFormIdName") && !responseData.ViewModel.SysExData?.ContainsKey("sysFormIdName"))
            {
                responseData.ViewModel.SysExData.Add("SysFormIdName", string.Empty);
            }

            if (responseData.ViewModel.SysExData != null && (responseData.ViewModel.SysExData?.ContainsKey("SysFormIdName") &&
                string.IsNullOrEmpty(responseData.ViewModel.SysExData["SysFormIdName"])) && (responseData.ViewModel.SysExData.ContainsKey("sysFormIdName")
                && string.IsNullOrEmpty(responseData.ViewModel.SysExData["sysFormIdName"])))
            {
                responseData.ViewModel.SysExData["SysFormIdName"] = objUxImp.GetUniqueId();
            }
        }

        private void UpdateViewBreak4(ref UXImpl objUxImp, ref XDocument document, RequestData responseData, bool enableTemporaryAccess)
        {
            if (!viewId.Equals(default) && responseData.SysReadWriteNodes != null)
            {
                List<XAttribute> powerViewReadOnlyFields = document.Descendants("control").Where(node => node.Attribute("readonly") != null && node.Attribute("readonly").Value.Equals("true")).Attributes("name").ToList();
                IEnumerable<string> commonFields = from firstItem in powerViewReadOnlyFields
                                                   join secondItem in responseData.SysReadWriteNodes
                                                   on firstItem.Value equals secondItem
                                                   select firstItem.Value;

                foreach (string fields in commonFields)
                {
                    responseData.SysReadWriteNodes.Remove(fields);
                }
            }

            document.Descendants("button").Where(node => node.Attribute("type") != null && ((string)node.Attribute("type")).Equals("reporterview")).Remove();
            document.Descendants("button").Where(node => node.Attribute("type") != null && ((string)node.Attribute("type")).Equals("reject")).Remove();
            document.Descendants("button").Where(node => node.Attribute("type") != null && ((string)node.Attribute("type")).Equals("approve")).Remove();
            objUxImp.ReadOnlyFieldMarkNode = responseData.SysReadOnlyFieldMarkNode;
            objUxImp.ReadOnlyNodes = responseData.SysReadOnlyNodes;
            objUxImp.ReadWriteNodes = responseData.SysReadWriteNodes;
            objUxImp.RequiredForNavigation = responseData.RequiredForNavigation;
            objUxImp.LookUpButtonReadOnlyNodes = responseData.SysLookUpButtonReadOnlyNodes;
            objUxImp.LookUpInputFieldReadOnlyNodes = responseData.SysLookUpInputFieldReadOnlyNodes;

            foreach (XAttribute node in document.XPathSelectElements("//control[@PowerViewReadOnly='true']").Attributes("name"))
            {
                objUxImp.ReadOnlyNodes.Add(node.Value);
            }

            UpdateGroupAssociation(document, responseData);
            SupplementalHistoryGridNode(document, responseData.ModifiedControlsList);
            objUxImp = new UXImpl(document)
            {
                ShowTempAccess = enableTemporaryAccess,
                MakeControlMandatoryList = responseData.UpdateSysRequired,
                MakeControlNonMandatoryList = new List<string>()
            };

            if (!string.IsNullOrEmpty(responseData.SysNotReqNew))
            {
                foreach (string obj in responseData.SysNotReqNew.Split('|'))
                {
                    objUxImp.MakeControlNonMandatoryList.Add(obj);
                }
            }
        }

        private void ApplyGroupAssociation(XDocument document, IEnumerable<XElement> groupAssociatedNodes, string supplementalTableName, RequestData responseData, ref List<string> groupAssociations, ref List<string> controlsToBeremoved)
        {
            bool isAdminTracking = document.Descendants("form").First().Attribute("name") != null && document.Descendants("form").First().Attribute("name").Value.IndexOf("admintracking") > -1;
            XElement formGA = SupplementalGroupAssociation.Descendants("page").FirstOrDefault(node => node.Attribute("supptablename") != null && node.Attribute("supptablename").Value.Equals(supplementalTableName));

            if (formGA == null && !isAdminTracking)
            {
                return;
            }

            var childControlNameList = from node in groupAssociatedNodes select new { Name = node.Attribute("name"), GroupAssoc = node.Attribute("GroupAssoc"), SplitedGroupAssoc = node.Attribute("GroupAssoc").Value.Split(':').FirstOrDefault().ToString(), Node = node };
            foreach (var childControlNode in childControlNameList)
            {
                ApplyGroupAssociationCheckSuppField(isAdminTracking, formGA, childControlNode, document, ref groupAssociations, ref controlsToBeremoved, responseData);
            }
        }

        private void CheckSuppFieldsVisibilty(XDocument document, string clientControlName, string childControlName, XElement node, RequestData responseData)
        {
            var ctrls = clientControlName.Split(',');
            var count = 0;
            XAttribute objAttr = null;
            for (int j = 0; j < ctrls.Length; j++)
            {
                var objGrpAssocValues = node.Attribute("GroupAssoc").Value.Split(':')[1];
                XElement objClientCtrlNode = document.Descendants("control").FirstOrDefault(x => x.Attribute("name") != null && x.Attribute("name").Value.Equals(ctrls[j].ToLower(), StringComparison.InvariantCultureIgnoreCase)) ??
                document.Descendants("internal").FirstOrDefault(x => x.Attribute("name") != null && x.Attribute("name").Value.ToLower().Equals(ctrls[j].ToLower()));
                if (objClientCtrlNode?.Attribute("ref") != null)
                {
                    var refValue = objClientCtrlNode.Attribute("ref").Value;
                    var refPropertyPath = GenerateRef(refValue, formName.ToLower());
                    var ctrlValue = new object();

                    var type = GetNodeAttributeValue(objClientCtrlNode, "fieldtype");
                    var checkType = GetNodeAttributeValue(objClientCtrlNode, "type");
                    CheckSuppVisibilityBreak1(refValue, ref ctrlValue, checkType, responseData, refPropertyPath, type);

                    if (ctrlValue is null)
                    {
                        continue;
                    }

                    List<string> groupAssocValues = objGrpAssocValues.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                    List<string> controlValues = ctrlValue.ToString().Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries).ToList();

                    if (controlValues.Exists(x => groupAssocValues.Contains(x)))
                    {
                        count++;
                    }
                }
            }

            CheckSuppVisibilityBreak6(ref objAttr, ref count, ref document, ref node, childControlName);
        }

        private static string GetNodeAttributeValue(XElement objClientCtrlNode, string attribute)
        {
            return objClientCtrlNode.Attribute(attribute) != null ? objClientCtrlNode.Attribute(attribute).Value : string.Empty;
        }

        private static void CheckSuppVisibilityBreak1(string refValue, ref Object ctrlValue, string checkType, RequestData responseData, string refPropertyPath, string type)
        {
            if (type == "supplementalfield")
            {
                ctrlValue = GetSupplementalFieldValue(refValue, checkType, responseData);
            }
            else
            {
                if (refPropertyPath == "=")
                {
                    refValue = UpdateRefValue(refValue);
                    var getTypeName = responseData.ViewModel.GetType().GetProperty(refValue).GetValue(responseData.ViewModel, null).GetType().Name;
                    if (getTypeName != null)
                    {
                        CheckSuppVisibiltyBreak3(ref getTypeName, ref ctrlValue, responseData, refValue);
                    }
                }
                else if (refValue.IndexOf("ADMTable") > -1)
                {
                    CheckSuppVisibiltyBreak1Sub( ref ctrlValue, refValue, checkType, responseData);
                }
                else
                {
                    if (refValue.LastIndexOf("/option") > -1)
                    {
                        refValue = refValue.Substring(0, refValue.LastIndexOf("/option"));
                    }

                    refValue = refValue.Substring(refValue.LastIndexOf("/") + 1);
                    var refList = refPropertyPath.Split('.');


                    CheckSuppVisibilityBreak2(ref refValue, ref ctrlValue, responseData, refPropertyPath, ref refList);
                }
            }
        }

        private static void CheckSuppVisibiltyBreak1Sub(ref Object ctrlValue, string refValue, string checkType, RequestData responseData)
        {
            if (!string.IsNullOrEmpty(checkType) && checkType.Equals("code"))
            {
                refValue = refValue.Split('/').LastOrDefault();
                var codeObjectForSupp = (from val in responseData.ViewModel.Supplementals
                                         let v = val.FieldName
                                         where v != null && v == refValue
                                         select val.Value).SingleOrDefault();
                ctrlValue = codeObjectForSupp != null ? ((Codes)codeObjectForSupp).Id : ctrlValue;
            }
            else
            {
                ctrlValue = (from val in responseData.ViewModel.Supplementals
                             let v = val.FieldName
                             where v != null && v == refValue
                             select val.Value).SingleOrDefault();
            }
        }

        private static void CheckSuppVisibilityBreak2(ref string refValue, ref dynamic ctrlValue, RequestData responseData, string refPropertyPath, ref string[] refList)
        {
            object getTypeName = default;
            dynamic tempViewModel = null;
            if (refPropertyPath.ToLower().Contains("sysexdata"))
            {
                tempViewModel = responseData.ViewModel.SysExData;
                for (int i = 0; i < refList.Length; i++)
                {
                    if (refList[i].ToLower() == "sysexdata")
                    {
                        continue;
                    }

                    tempViewModel = tempViewModel[refList[i]];
                }

                var viewModel = tempViewModel as ViewModel;
                CheckSuppVisibiltyBreak2Sub(ref viewModel, ref tempViewModel, ref refValue, ref getTypeName, ref ctrlValue);
            }
            else
            {
                tempViewModel = responseData.ViewModel;
                for (int i = 0; i < refList.Length; i++)
                {
                    tempViewModel = tempViewModel.GetType().GetProperty(refList[i]).GetValue(tempViewModel, null);
                }
                getTypeName = tempViewModel.GetType().GetProperty(refValue).GetValue(tempViewModel, null).GetType().Name;
                if (getTypeName != null)
                {
                    CheckSuppVisibilityBreak5(ref ctrlValue, ref tempViewModel, refValue, ref getTypeName, responseData);
                }
            }

        }

        private static void CheckSuppVisibiltyBreak2Sub(ref ViewModel viewModel, ref dynamic tempViewModel, ref string refValue, ref object getTypeName, ref dynamic ctrlValue)
        {
            if (viewModel != null)
            {
                tempViewModel = tempViewModel.GetType().GetProperty(refValue).GetValue(tempViewModel, null);
            }
            else
            {
                if (tempViewModel is not null)
                {
                    tempViewModel = tempViewModel[refValue];
                }
            }

            if (tempViewModel is not null)
            {
                getTypeName = tempViewModel.GetType().Name;
                if (getTypeName != null)
                {
                    CheckSuppVisibiltyBreak4(ref tempViewModel, ref getTypeName, ref ctrlValue);
                }
            }
        }

        private static void CheckSuppVisibiltyBreak3(ref string getTypeName, ref dynamic ctrlValue, RequestData responseData, dynamic refValue)
        {
            switch (getTypeName.ToString())
            {
                case "Codes":
                    ctrlValue = ((Codes)responseData.ViewModel.GetType().GetProperty(refValue).GetValue(responseData.ViewModel, null)).Id;
                    break;

                case "Int32":
                case "String":
                    ctrlValue = responseData.ViewModel.GetType().GetProperty(refValue).GetValue(responseData.ViewModel, null).ToString();
                    break;

                default:
                    var objTemp = responseData.ViewModel.GetType().GetProperty(refValue).GetValue(responseData.ViewModel, null);
                    if (objTemp.GetType().IsGenericType && objTemp.GetType().GetGenericTypeDefinition() == typeof(List<>))
                    {
                        string value = string.Empty;
                        foreach (dynamic o in objTemp)
                        {
#pragma warning disable S1643//To be done later
                        if (o.GetType().GetProperty("Id") != null)
                        {
                            value += string.Format("|{0}|", o.Id);
                            }
                        }

                        ctrlValue = value;
                    }
                    else
                    {
                        if (objTemp.GetType().GetProperty("Id") != null)
                        {
                            ctrlValue = objTemp.Id;
                        }
                    }

                    break;
            }
        }

        private static void CheckSuppVisibiltyBreak4(ref dynamic tempViewModel, ref object getTypeName, ref dynamic ctrlValue)
        {
            switch (getTypeName.ToString())
            {
                case "Codes":
                    ctrlValue = ((Codes)tempViewModel).Id;
                    break;

                case "Int32":
                case "String":
                    ctrlValue = tempViewModel.ToString();
                    break;

                default:
                    {
                        if (tempViewModel.GetType().IsGenericType && tempViewModel.GetType().GetGenericTypeDefinition() == typeof(List<>))
                        {
                            string value = string.Empty;
                            foreach (dynamic o in tempViewModel)
                            {
                                if (o.GetType().GetProperty("Id") != null)
                                {
                                    value += string.Format("|{0}|", o.Id);
                                }
                            }

                            ctrlValue = value;
                        }
                        else
                        {
                            if (tempViewModel.GetType().GetProperty("Id") != null)
                            {
                                ctrlValue = tempViewModel.Id;
                            }
                        }
                    }

                    break;
            }

        }

        private static void CheckSuppVisibilityBreak5(ref dynamic ctrlValue, ref dynamic tempViewModel, dynamic refValue,ref  dynamic getTypeName, RequestData responseData)
        {
            
                switch (getTypeName.ToString())
                {
                    case "Codes":
                        ctrlValue = ((Codes)tempViewModel.GetType().GetProperty(refValue).GetValue(tempViewModel, null)).Id;
                        break;

                    case "String":
                        ctrlValue = tempViewModel.GetType().GetProperty(refValue).GetValue(tempViewModel, null).ToString();
                        break;

                    default:
                        {
                            var objTemp = responseData.ViewModel.GetType().GetProperty(refValue).GetValue(responseData.ViewModel, null);
                            if (objTemp.GetType().IsGenericType && objTemp.GetType().GetGenericTypeDefinition() == typeof(List<>))
                            {
                                string value = string.Empty;
                                foreach (dynamic o in objTemp)
                                {
                                    if (o.GetType().GetProperty("Id") != null)
                                    {
                                        value += $"|{o.Id}|";
                                    }
                                }
#pragma warning restore S1643
                        ctrlValue = value;
                            }
                            else
                            {
                                if (objTemp.GetType().GetProperty("Id") != null)
                                {
                                    ctrlValue = objTemp.Id;
                                }
                            }
                        }

                        break;
                }
        }

        private static void CheckSuppVisibilityBreak6(ref XAttribute objAttr, ref int count,ref XDocument document, ref XElement node, string childControlName)
        {
            objAttr = new XAttribute("hide", count.Equals(default));
            XElement objZaptecGridCtrl = document.Descendants("control").FirstOrDefault(x => x.Attribute("type") != null && x.Attribute("type").Value.Equals("zapatecgrid", StringComparison.OrdinalIgnoreCase) && x.Attribute("name") != null && x.Attribute("name").Value.Equals(childControlName, StringComparison.OrdinalIgnoreCase));

            if (objZaptecGridCtrl != null)
            {
                if (objZaptecGridCtrl.Attribute("hide") is null)
                {
                    objZaptecGridCtrl.Add(objAttr);
                }
                else
                {
                    objZaptecGridCtrl.Attribute("hide").Value = objAttr.Value;
                }
            }

            if (node.Attribute("hide") is null)
            {
                node.Add(objAttr);
            }
            else
            {
                node.Attribute("hide").Value = objAttr.Value;
            }
        }

        private void ApplyGroupAssociationCheckSuppField(bool isAdminTracking, XElement formGA, dynamic childControlNode, XDocument document, ref List<string> groupAssociations, ref List<string> controlsToBeremoved, RequestData responseData)
        {
            string controlId = string.Empty;
            if (!isAdminTracking)
            {
                XElement fieldElement = formGA.Descendants("field").FirstOrDefault(node => node.Attribute("name") != null && node.Attribute("name").Value.Equals(childControlNode.SplitedGroupAssoc));
                if (fieldElement is not null)
                {
                    controlId = fieldElement.Attribute("uxservercontrolname") is not null
                        ? fieldElement.Attribute("uxservercontrolname").Value
                        : fieldElement.Attribute("servercontrolname").Value;
                }
            }
            else
            {
                controlId = childControlNode.SplitedGroupAssoc != null ? childControlNode.SplitedGroupAssoc.ToLower() : string.Empty;
            }

            ApplyGroupAssociationBreak1(controlId, ref groupAssociations, ref controlsToBeremoved, document, childControlNode, responseData);
        }

        private void ApplyGroupAssociationBreak1(string controlId, ref List<string> groupAssociations, ref List<string> controlsToBeremoved, XDocument document, dynamic childControlNode, RequestData responseData)
        {
            if (string.IsNullOrEmpty(controlId) && childControlNode.SplitedGroupAssoc.Contains('.'))
            {
                controlId = string.Format("supp_{0}", childControlNode.SplitedGroupAssoc.Split('.').LastOrDefault());
            }

            if (!string.IsNullOrEmpty(controlId) && !document.Descendants().Any(node => node.Attribute("name") is not null && controlId.Split(',').Contains(node.Attribute("name").Value, StringComparer.InvariantCultureIgnoreCase)))
            {
                controlId = string.Empty;
            }

            if (!string.IsNullOrEmpty(controlId))
            {
                foreach (string ctl in controlId.Split(','))
                {
                    groupAssociations.Add(string.Format("{0}:{1}", childControlNode.Name.Value, ctl.ToLower()));
                }

                CheckSuppFieldsVisibilty(document, controlId, childControlNode.Name.Value, childControlNode.Node, responseData);
            }
            else
            {
                controlsToBeremoved.Add(childControlNode.Name.Value);
            }
        }
        
        private static string GenerateRef(string refPath, string formName)
        {
            string returnValue;

            if (refPath.ToLower().Contains("jurisdictionals"))
            {
                return "jurisdictionals";
            }
            else if (refPath.ToLower().Contains("supplementals"))
            {
                return "supplementals";
            }
            else if (refPath.IndexOf("/Acord/") != -1 && refPath.Length > 18)
            {
                return "acord";
            }
            else if (refPath.ToLower().Contains("admtable"))
            {
                return "supplementals";
            }
            else if (refPath.ToLower().Contains("bsispecialcodinginstructions"))
            {
                return "bsiSpecialCodingInstructions";
            }

            string firstRef = refPath.Split('|')[0];

            if (firstRef.LastIndexOf("/@") > -1)
            {
                firstRef = firstRef.Substring(0, firstRef.LastIndexOf("/@"));
            }

            GenerateRefSwitch(ref formName);

#pragma warning disable SYSLIB1045
            Match match = Regex.Match(firstRef, @"SysExData/([A-Za-z0-9\-]+)/Instance", RegexOptions.IgnoreCase);
            Match matchOne = Regex.Match(firstRef, @"SysExData/" + formName + @"/([A-Za-z0-9\-]+)", RegexOptions.IgnoreCase);
            Match matchThree = Regex.Match(firstRef, @"SysExData/" + formName + @"/([A-Za-z0-9\-]+)/([A-Za-z0-9\-]+)", RegexOptions.IgnoreCase);
            returnValue = GenerateRefSysExData(firstRef, formName, match, matchOne, matchThree);
#pragma warning restore SYSLIB1045
            return returnValue;
        }

        private static void GenerateRefSwitch(ref string formName)
        {
            switch (formName)
            {
                case "claimwc":
                case "claimgc":
                case "claimpc":
                case "claimdi":
                case "claimva":
                case "claimhc":
                    formName = "claim";
                    break;

                case "Splits":
                    formName = "FundsTransSplit";
                    break;

                case "futurepayments":
                case "thirdpartypayments":
                    formName = "FundsAutoSplit";
                    break;

                case "adjuster":
                    formName = "ClaimAdjuster";
                    break;

                case "vehiclequotation":
                case "propertylossquotation":
                    formName = "ClaimXQuotation";
                    break;

                case "pidependent":
                    formName = "PiXDependent";
                    break;

                case "unit":
                    formName = "UnitXClaim";
                    break;

                case "propertyloss":
                    formName = "ClaimXPropertyLoss";
                    break;

                case "pimedstaff":
                    formName = "PiMedicalStaff";
                    break;

                case "litigation":
                    formName = "ClaimXLitigation";
                    break;

                case "autoclaimchecks":
                    formName = "FundsAuto";
                    break;

                case "medwatch":
                    formName = "EventMedwatch";
                    break;

                case "policyinsurer":
                    formName = "PolicyXInsurer";
                    break;

                case "policyreinsurer":
                    formName = "PolicyXReInsurer";
                    break;

                case "staff":
                    formName = "MedicalStaff";
                    break;

                case "bankaccount":
                    formName = "Account";
                    break;

                case "orghierarchymaint":
                    formName = "OrgHierarchy";
                    break;

                case "dependent":
                    formName = "EmpXDependent";
                    break;
            }
        }

        private static string GenerateRefSysExData(string firstRef, string formName, Match match, Match matchOne, Match matchThree)
        {
            string returnValue = string.Empty;
            if (firstRef.ToLower().Contains("sysexdata"))
            {
                return GenerateRefSysExDataBreak1(firstRef, formName, match, matchOne, matchThree);
            }
            else
            {
                List<string> refList = firstRef.Split('/').SkipWhile(x => !x.Equals(formName, StringComparison.InvariantCultureIgnoreCase)).ToList();
                if (refList.Count > 0)
                {
                    refList.RemoveAt(0);

                    if (refList.Count.Equals(1))
                    {
                        returnValue = "=";
                    }
                    else if (refList.Count > 0)
                    {
                        refList.RemoveAt(refList.Count - 1);
                        List<string> caseRef = new List<string>();
                        refList.ForEach(x => { caseRef.Add(x); });
                        returnValue = string.Join(".", caseRef);
                    }
                }
            }

            return returnValue;
        }

        private static string GenerateRefSysExDataBreak1(string firstRef, string formName, Match match, Match matchOne, Match matchThree)
        {
            string returnValue;
            if (firstRef.ToLower().Contains("parent/instance"))
            {
                string[] list = firstRef.Split('/');
                int count = firstRef.Split('/').Length;
                return GenerateRefSysExDataBreak1ParentInstance(list, count);
            }
            else if (match.Success)
            {
                string[] list = firstRef.Split('/');
                int count = firstRef.Split('/').Length;
                return GenerateRefSysExDataBreak1MatchSuccess(list, count);
            }
            else if (matchThree.Success)
            {
                string[] list = firstRef.Split('/');
                int count = firstRef.Split('/').Length;
                return GenerateRefSysExDataBreak1MatchThreeSuccess(list, count, formName);
            }
            else if (matchOne.Success)
            {
                string[] list = firstRef.Split('/');
                int count = firstRef.Split('/').Length;
                return GenerateRefSysExDataBreak1MatchOneSuccess(list, count, formName);
            }
            else
            {
                returnValue = "sysExData";
            }

            return returnValue;
        }

        private static string GenerateRefSysExDataBreak1ParentInstance(string[] list, int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (list[i].ToLower() == "parent" && list[i + 1].ToLower() == "instance")
                {
                    return $"sysExData.{list[i + 2]}";
                }
            }
            return string.Empty;
        }

        private static string GenerateRefSysExDataBreak1MatchSuccess(string[] list, int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (list[i].ToLower() == "sysexdata" && list[i + 2].ToLower() == "instance")
                {
                    return $"sysExData.{list[i + 1]}.{list[i + 3]}";
                }
            }

            return string.Empty;
        }

        private static string GenerateRefSysExDataBreak1MatchThreeSuccess(string[] list, int count, string formName)
        {
            for (int i = 0; i < count; i++)
            {
                if (list[i].ToLower() == "sysexdata" && list[i + 2].ToLower() == "instance")
                {
                    return $"sysExData.{formName}.{list[i + 2]}";
                }
            }

            return string.Empty;
        }

        private static string GenerateRefSysExDataBreak1MatchOneSuccess(string[] list, int count, string formName)
        {
            for (int i = 0; i < count; i++)
            {
                if (list[i].ToLower() == "sysexdata" && list[i + 2].ToLower() == "instance")
                {
                    return $"sysExData.{formName}";
                }
            }

            return string.Empty;
        }

        private static object GetSupplementalFieldValue(string refValue, string checkType, RequestData responseData)
        {
            object ctrlValue = new object();
            if (!string.IsNullOrEmpty(checkType) && checkType.Equals("code"))
            {
                refValue = refValue.Split('/').LastOrDefault();
                var codeObjectForSupp = (from val in responseData.ViewModel.Supplementals
                                         let v = val.FieldName
                                         where v != null && v == refValue
                                         select val.Value).SingleOrDefault();
                ctrlValue = codeObjectForSupp != null ? ((Codes)codeObjectForSupp).Id : ctrlValue;
            }
            else
            {
                ctrlValue = (from val in responseData.ViewModel.Supplementals
                             let v = val.FieldName
                             where v != null && v == refValue
                             select val.Value).SingleOrDefault();
            }

            return ctrlValue;
        }

        private string GetUserPrefXML()
        {
            string xml = string.Empty;
            Dictionary<string, int> objParms = new Dictionary<string, int>();
            string sql = "SELECT PREF_XML FROM  USER_PREF_XML WHERE USER_ID = ~USER_ID~";
            objParms.Add("USER_ID", userLogin.UserId);
            object obj = DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sql, objParms);

            if (obj != null)
            {
                xml = Conversion.ConvertObjToStr(obj);
            }

            return xml;
        }

        private UXViewModel GetView()
        {
            UXViewModel view = new UXViewModel();
            string sqlQuery = "SELECT UX_VIEW_XML, TAB_VIEW_FLAG FROM NET_VIEW_FORMS WHERE DATA_SOURCE_ID= ~DSNID~ AND VIEW_ID = ~VIEWID~ AND FORM_NAME = ~FORMNAME~";
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>
            {
                { "DSNID", userLogin.DatabaseId },
                { "VIEWID", viewId }
            };

            if (formName.Equals("wpadiaryentry", StringComparison.InvariantCultureIgnoreCase))
            {
                BetterExpando data = sysExData;
                data.TryGetMember("CalledBy", out object newFormName);
                sqlParameters.Add("FORMNAME", string.Format("{0}.xml", newFormName.ToString().ToLower()));
            }
            else if (formName.Contains("admintracking|"))
            {
                sqlParameters.Add("FORMNAME", string.Format("{0}.xml", formName));
            }
            else
            {
                sqlParameters.Add("FORMNAME", string.Format("{0}.xml", formName.ToLower()));
            }

            using (DbReader reader = DbFactory.ExecuteReader(userLogin.ConnectionStrings.ViewDataSource, sqlQuery, sqlParameters))
            {
                if (reader is not null && reader.Read())
                {
                    view.UXView = reader.GetString("UX_VIEW_XML");
                    view.IsTabView = reader.GetInt16("TAB_VIEW_FLAG");
                }
            }

            return view;
        }

        private void SetRightChildExpendAttribute(ref UXImpl objUXImpl, string childScreenFormname)
        {
            XDocument xmlUserPrefDocument = null;
            string hiddenChilds = string.Empty;
            string isIconView = "false";
            string childScreenName = childScreenFormname.ToLower().Split('|')[0];
            string prefXml = UserPrefXML;
            if (!string.IsNullOrEmpty(prefXml))
            {
                xmlUserPrefDocument = XDocument.Parse(prefXml.ToLower());
                if (xmlUserPrefDocument.Descendants().Any(x => x.Name.LocalName == "rightnavigation"))
                {
                    if (xmlUserPrefDocument.Descendants() != null && xmlUserPrefDocument.Descendants().Where(x => x.Name.LocalName == "rightnavigation").Attributes("isiconview").Any())
                    {
                        isIconView = xmlUserPrefDocument.Descendants().Where(x => x.Name.LocalName == "rightnavigation").Attributes("isiconview").Single().Value;
                    }

                    if (xmlUserPrefDocument.Descendants() != null && xmlUserPrefDocument.Descendants().Where(x => x.Name.LocalName == "rightnavigation").Elements(childScreenName).Any() && xmlUserPrefDocument.Descendants().Where(x => x.Name.LocalName == "rightnavigation").Elements(childScreenName).Attributes("expandedchild").Any())
                    {
                        hiddenChilds = xmlUserPrefDocument.Descendants().Where(x => x.Name.LocalName == "rightnavigation").Elements(childScreenName).Attributes("expandedchild").Single().Value;
                        objUXImpl.IsNodeExist = true;
                    }
                }
            }

            objUXImpl.ExpandedRightChildNodes = hiddenChilds.ToString();
            objUXImpl.IsIconView = isIconView;
        }

        private void UpdateGroupAssociation(XDocument document, RequestData responseData)
        {
            List<string> groupAssociations = new List<string>();
            List<string> controlsToBeremoved = new List<string>();
            string supplementalTableName = string.Empty;
            IEnumerable<XElement> groupAssociatedNodes = document.Descendants("control").Where(node => node.Attribute("GroupAssoc") is not null);
            if (document.Descendants("form").FirstOrDefault()?.Attribute("supp") != null)
            {
                supplementalTableName = GetNodeEnumerable(document, "form", "supp");
                XElement groupAssociationElemet = document.Descendants("internal").FirstOrDefault(x => x.Attribute("name") != null && x.Attribute("name").Value.Equals("GroupAssocFieldList"));
                ApplyGroupAssociation(document, groupAssociatedNodes, supplementalTableName, responseData, ref groupAssociations, ref controlsToBeremoved);
                controlsToBeremoved.ForEach(suppNode =>
                {
                    document.Descendants("control").Where(node => node.Attribute("name") is not null && node.Attribute("name").Value.Equals(suppNode, StringComparison.InvariantCultureIgnoreCase)).Remove();
                });
                if (groupAssociations.Count > 0 && groupAssociationElemet != null)
                {
                    groupAssociationElemet.Attribute("value").Value = string.Join("|", groupAssociations);
                }
            }
        }

        private static string GetNodeEnumerable(XDocument document, string node, string attributeValue)
        {
            var nodeValue = document.Descendants(node).FirstOrDefault();
            if (nodeValue != null)
            {
                return nodeValue.Attribute(attributeValue).Value;
            }

            return string.Empty;
        }

        private static string UpdateRefValue(string refValue)
        {
            if (refValue.LastIndexOf("/option") > -1)
            {
                refValue = refValue.Substring(0, refValue.LastIndexOf("/option"));
            }

            if (refValue.LastIndexOf("/@") > -1)
            {
                refValue = refValue.Substring(0, refValue.LastIndexOf("/@"));
            }

            refValue = refValue[(refValue.LastIndexOf("/") + 1)..];
            return refValue;
        }

    }
}