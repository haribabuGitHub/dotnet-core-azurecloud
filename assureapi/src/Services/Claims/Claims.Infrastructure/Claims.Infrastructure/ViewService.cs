using Claims.Application;
using Claims.Common;
using Claims.Db;
using Claims.Security;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace Claims.Infrastructure
{
    public class ViewService : IViewService
    {
        private readonly IWebHostEnvironment webHostEnvironment;
        private static XElement supplementalGroupAssociation = default(XElement);

        private static XslCompiledTransform xslJsonTransform = default(XslCompiledTransform);
        private static readonly object lockObject = new object();

        private static XElement GetSupplementalGroupAssociation(UserLogin userLogin)
        {
#pragma warning disable IDE0041 // Use 'is null' check
            if (!object.ReferenceEquals(supplementalGroupAssociation, null))
            {
                return supplementalGroupAssociation;
            }
#pragma warning restore IDE0041 // Use 'is null' check

            lock (lockObject)
            {
                string mappingFilePath = RMConfigurator.CombineFilePath(new RMConfigurator(userLogin.Configuration).AppFilesPath, "TableMaintenance");
                supplementalGroupAssociation = XElement.Load(mappingFilePath + "/RMSUPPGA.XML");
            }

            return supplementalGroupAssociation;
        }

        protected XslCompiledTransform XslJsonTransform
        {
            get
            {
                if (xslJsonTransform == default(XslCompiledTransform))
                {
#pragma warning disable S2696 // Instance members should not write to "static" fields
                    xslJsonTransform = new XslCompiledTransform();
#pragma warning restore S2696 // Instance members should not write to "static" fields
                    XsltSettings xsltSettings = new XsltSettings();
                    xsltSettings.EnableScript = true;
                    XmlUrlResolver xmlUrlResolver = new XmlUrlResolver();
                    xslJsonTransform.Load(Path.Combine(this.webHostEnvironment.ContentRootPath, Path.Combine("App_Data", "jsonTransform.xslt")), xsltSettings, xmlUrlResolver);
                }

                return xslJsonTransform;
            }
        }

        public ViewService(IWebHostEnvironment webHostEnvironment)
        {
            this.webHostEnvironment = webHostEnvironment;
        }
        public string GetView(ViewData viewData, UserLogin userLogin)
        {
            this.UpdateView(viewData, userLogin);
            return string.Empty;
        }

        private void UpdateView(ViewData viewData, UserLogin userLogin)
        {
            StringWriter sw = new StringWriter();
            XsltArgumentList xsltArgs = new XsltArgumentList();
            XmlDocument viewXmlDoc = new XmlDocument();
            bool enableTemporaryAccess = false;
            UXViewModel uxViewModel = GetViewFromDb(viewData, userLogin);
            if (!string.IsNullOrEmpty(uxViewModel.UXView))
            {
                viewXmlDoc.LoadXml(uxViewModel.UXView);
                XDocument document = XDocument.Parse(uxViewModel.UXView);
                XElement formElement = null;
                formElement = document.Descendants("form").FirstOrDefault();
                UpdateViewBreakMethod1(ref viewData, document, formElement, uxViewModel);

                UXImpl objUxImp = new UXImpl(document);
                objUxImp.ShowTempAccess = enableTemporaryAccess;
                List<string> killNodes = new List<string>();
                List<string> nodesToBeKilled = new List<string>();
                UpdateViewBreakMethod2ref(ref viewData, ref killNodes, ref nodesToBeKilled);
                UpdateViewBreakMethod3(ref viewData, document, nodesToBeKilled);
                document.Descendants("button").Where(node => node.Attribute("hideinux") != null && node.Attribute("hideinux").Value == "true").Remove();
                UpdateViewBreakMethod4(ref viewData, document, userLogin);
                UpdateViewBreakMethod5(ref viewData, ref objUxImp, userLogin, document);
                document.Descendants("button").Where(node => node.Attribute("type") != null && ((string)node.Attribute("type")).Equals("reporterview")).Remove();
                document.Descendants("button").Where(node => node.Attribute("type") != null && ((string)node.Attribute("type")).Equals("reject")).Remove();
                document.Descendants("button").Where(node => node.Attribute("type") != null && ((string)node.Attribute("type")).Equals("approve")).Remove();
                objUxImp.ReadOnlyFieldMarkNode = viewData.RequestData.SysReadOnlyFieldMarkNode;
                objUxImp.ReadOnlyNodes = viewData.RequestData.SysReadOnlyNodes;
                objUxImp.ReadWriteNodes = viewData.RequestData.SysReadWriteNodes;
                objUxImp.RequiredForNavigation = viewData.RequestData.RequiredForNavigation;
                objUxImp.LookUpButtonReadOnlyNodes = viewData.RequestData.SysLookUpButtonReadOnlyNodes;
                objUxImp.LookUpInputFieldReadOnlyNodes = viewData.RequestData.SysLookUpInputFieldReadOnlyNodes;

                foreach (var node in document.XPathSelectElements("//control[@PowerViewReadOnly='true']").Attributes("name"))
                {
                    objUxImp.ReadOnlyNodes.Add(node.Value);
                }

                UpdateGroupAssociation(document, userLogin);
                SupplementalHistoryGridNode(document, viewData);
                objUxImp = new UXImpl(document);
                objUxImp.ShowTempAccess = enableTemporaryAccess;
                objUxImp.MakeControlMandatoryList = viewData.RequestData.UpdateSysRequired;
                objUxImp.MakeControlNonMandatoryList = new List<string>();
                if (!string.IsNullOrEmpty(viewData.RequestData.SysNotReqNew))
                {
                    foreach (var obj in viewData.RequestData.SysNotReqNew.Split('|'))
                    {
                        objUxImp.MakeControlNonMandatoryList.Add(obj);
                    }
                }

                objUxImp.ReadOnlyFieldMarkNode = viewData.RequestData.SysReadOnlyFieldMarkNode;
                objUxImp.ReadOnlyNodes = viewData.RequestData.SysReadOnlyNodes;
                objUxImp.ReadWriteNodes = viewData.RequestData.SysReadWriteNodes;
                objUxImp.RequiredForNavigation = viewData.RequestData.RequiredForNavigation;
                objUxImp.LookUpButtonReadOnlyNodes = viewData.RequestData.SysLookUpButtonReadOnlyNodes;
                objUxImp.LookUpInputFieldReadOnlyNodes = viewData.RequestData.SysLookUpInputFieldReadOnlyNodes;
                SetRightChildExpendAttribute(ref objUxImp, viewData, userLogin);
                xsltArgs.AddExtensionObject("urn:UXImpl", objUxImp);
                xsltArgs.AddParam("controloverlimitsetting", string.Empty, 50);
                xsltArgs.AddParam("controllimitsetting", string.Empty, 16);
                this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                string result = Convert.ToString(sw).Replace("$$^^$$,", string.Empty).Replace("#$&amp;#", "<br/>");
                UpdateViewBreakMethod6(ref viewData, ref objUxImp);
                viewData.ResponseData.View = Newtonsoft.Json.JsonConvert.DeserializeObject(result);
            }
        }
        
        private static void UpdateViewBreakMethod1(ref ViewData viewData, XDocument document, XElement formElement, UXViewModel uxViewModel)
        {
            if (!viewData.IsViewPermissionEnabled)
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
                IEnumerable<XElement> toolbarButtons = document.Descendants("toolbar").ToList();
                foreach (XElement button in toolbarButtons)
                {
                    if (!button.Attribute("type").Value.Equals("save", StringComparison.InvariantCultureIgnoreCase) || !button.Attribute("type").Value.Equals("delete", StringComparison.InvariantCultureIgnoreCase))
                    {
                        button.Remove();
                    }
                }
            }


            if (!ReferenceEquals(formElement, null))
            {
                formElement.SetAttributeValue("isTabView", uxViewModel.IsTabView.Equals(-1) ? "true" : "false");
            }
        }

        private static void UpdateViewBreakMethod2ref (ref ViewData viewData, ref List<string> killNodes, ref List<string> nodesToBeKilled)
        {
            killNodes = !string.IsNullOrEmpty(viewData.ResponseData.SysKilledNodes) ? viewData.ResponseData.SysKilledNodes.Split('|').ToList() : new List<string>();
            List<string> displayNodes = !string.IsNullOrEmpty(viewData.ResponseData.SysDisplayNodes) ? viewData.ResponseData.SysDisplayNodes.Split('|').ToList() : new List<string>();
            nodesToBeKilled = killNodes.FindAll(x => !displayNodes.Contains(x));
        }

        private static void UpdateViewBreakMethod3(ref ViewData viewData, XDocument document, List<string> nodesToBeKilled)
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

            if (!string.IsNullOrEmpty(viewData.ResponseData.SysKillFieldMarkNode))
            {
                foreach (string nodeName in viewData.ResponseData.SysKillFieldMarkNode.Split('|'))
                {
                    document.Descendants("button").Where(node => node.Attribute("name") != null && nodeName.Equals((string)node.Attribute("name"))).Remove();
                    document.Descendants("button").Where(node => node.Attribute("type") != null && ((string)node.Attribute("type")).StartsWith(nodeName)).Remove();
                    document.Descendants("buttonscript").Where(node => node.Attribute("name") != null && ((string)node.Attribute("name")).StartsWith(nodeName)).Remove();
                    document.Descendants("control").Where(node => node.Attribute("name") != null && ((string)node.Attribute("name")).StartsWith(nodeName)).Remove();
                }
            }
        }

        private static void UpdateViewBreakMethod4(ref ViewData viewData, XDocument document, UserLogin userLogin)
        {
            if (viewData.RequestData.ModifyControlProperties != null)
            {
                foreach (string key in viewData.RequestData.ModifyControlProperties.Keys)
                {
                    foreach (var objProperties in viewData.RequestData.ModifyControlProperties[key])
                    {
                        UpdateViewBreakMethod4Sub(key, document, objProperties);
                    }
                }
            }

            if ((viewData.Method.Equals("GET", StringComparison.InvariantCultureIgnoreCase) && viewData.RequestData.SysFormId <= 0 && !userLogin.IsAllowedEx(viewData.RequestData.SysSid, FormBase.RMO_CREATE))
                    || (!object.ReferenceEquals(viewData.RequestData.SysReadOnlyNodes, null) && (viewData.RequestData.SysReadOnlyNodes.Contains("readOnlyPage") || (viewData.RequestData.SysReadOnlyNodes.Contains("readOnlyPageExceptSupp") && viewData.RequestData.SysReadOnlyNodes.Contains("readOnlyPageForSupp")))))
            {
                document.Descendants("button").Where(node => node.Attribute("type") != null && ((string)node.Attribute("type")).Equals("save")).Remove();
                viewData.ResponseData.ViewModel.Links.RemoveAll(x => x.Method.Equals(HttpMethod.Post.Method));
                viewData.ResponseData.ViewModel.Links.RemoveAll(x => x.Method.Equals(HttpMethod.Put.Method));
            }
        }

        private static void UpdateViewBreakMethod4Sub(string key, XDocument document, dynamic objProperties)
        {
            XElement element = key.Equals("formsubtitle")
                            ? document.Descendants("subtitle").FirstOrDefault()
                            : document.Descendants().FirstOrDefault(node => node.Attribute("name") != null && string.Equals(node.Attribute("name").Value, key, StringComparison.InvariantCultureIgnoreCase));
            if (!ReferenceEquals(element, null))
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
        private static void UpdateViewBreakMethod5(ref ViewData viewData, ref UXImpl objUxImp, UserLogin userLogin, XDocument document)
        {
            if (!userLogin.IsAllowedEx(viewData.RequestData.SysSid, FormBase.RMO_DELETE))
            {
                viewData.ResponseData.ViewModel.Links.RemoveAll(x => x.Method.Equals(HttpMethod.Delete.Method));
                document.Descendants("button").Where(node => node.Attribute("type") != null && ((string)node.Attribute("type")).Equals("delete")).Remove();
            }

            objUxImp.MakeControlMandatoryList = new List<string>();
            if (viewData.RequestData.UpdateSysRequired != null)
            {
                foreach (var obj in viewData.RequestData.UpdateSysRequired)
                {
                    objUxImp.MakeControlMandatoryList.Add(obj);
                }
            }

            objUxImp.MakeControlNonMandatoryList = new List<string>();
            if (!string.IsNullOrEmpty(viewData.RequestData.SysNotReqNew))
            {
                foreach (var obj in viewData.RequestData.SysNotReqNew.Split('|'))
                {
                    objUxImp.MakeControlNonMandatoryList.Add(obj);
                }
            }

            if (!viewData.ViewId.Equals(default(int)) && viewData.RequestData.SysReadWriteNodes != null)
            {
                var powerViewReadOnlyFields = document.Descendants("control").Where(node => node.Attribute("readonly") != null && node.Attribute("readonly").Value.Equals("true")).Attributes("name").ToList();
                var commonFields = from firstItem in powerViewReadOnlyFields
                                   join secondItem in viewData.RequestData.SysReadWriteNodes
                                   on firstItem.Value equals secondItem
                                   select firstItem.Value;

                foreach (string fields in commonFields)
                {
                    viewData.RequestData.SysReadWriteNodes.Remove(fields);
                }
            }

        }
        private static void UpdateViewBreakMethod6(ref ViewData viewData, ref UXImpl objUxImp)
        {
            if (viewData.ResponseData.ViewModel.SysExData != null)
            {
                if (!viewData.ResponseData.ViewModel.SysExData.ContainsKey("SysRequired"))
                {
                    viewData.ResponseData.ViewModel.SysExData.Add("SysRequired", string.Join(",", objUxImp.MakeControlMandatoryList.ToArray()));
                }
                else
                {
                    viewData.ResponseData.ViewModel.SysExData["SysRequired"] = string.Join(",", objUxImp.MakeControlMandatoryList.ToArray());
                }
            }

            if (!viewData.ResponseData.ViewModel.SysExData?.ContainsKey("SysNotRequired"))
            {
                viewData.ResponseData.ViewModel.SysExData.Add("SysNotRequired", string.Join(",", objUxImp.MakeControlNonMandatoryList.ToArray()));
            }

            if (!viewData.ResponseData.ViewModel.SysExData?.ContainsKey("SysFormIdName") && !viewData.ResponseData.ViewModel.SysExData?.ContainsKey("sysFormIdName"))
            {
                viewData.ResponseData.ViewModel.SysExData.Add("SysFormIdName", string.Empty);
            }

            if (viewData.ResponseData.ViewModel.SysExData != null && (viewData.ResponseData.ViewModel.SysExData?.ContainsKey("SysFormIdName") &&
                string.IsNullOrEmpty(viewData.ResponseData.ViewModel.SysExData["SysFormIdName"])) && (viewData.ResponseData.ViewModel.SysExData.ContainsKey("sysFormIdName")
                && string.IsNullOrEmpty(viewData.ResponseData.ViewModel.SysExData["sysFormIdName"])))
            {
                viewData.ResponseData.ViewModel.SysExData["SysFormIdName"] = objUxImp.GetUniqueId();
            }
        }

        private static UXViewModel GetViewFromDb(ViewData viewData, UserLogin userLogin)
        {
            UXViewModel view = new UXViewModel();
            string sqlQuery = "SELECT CLAIMS_UX_VIEW, TAB_VIEW_FLAG FROM NET_VIEW_FORMS WHERE DATA_SOURCE_ID= ~DSNID~ AND VIEW_ID = ~VIEWID~ AND FORM_NAME = ~FORMNAME~";
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>
            {
                { "DSNID", userLogin.DatabaseId },
                { "VIEWID", viewData.ViewId }
            };

            if (viewData.RequestData.SysFormName.ToLower() == "wpadiaryentry")
            {
                BetterExpando data = viewData.RequestData.SysExData;
                data.TryGetMember("CalledBy", out object newFormName);
                sqlParameters.Add("FORMNAME", string.Format("{0}.xml", newFormName.ToString().ToLower()));
            }
            else if (viewData.RequestData.SysFormName.Contains("admintracking|"))
            {
                sqlParameters.Add("FORMNAME", string.Format("{0}.xml", viewData.RequestData.SysFormName));
            }
            else
            {
                sqlParameters.Add("FORMNAME", string.Format("{0}.xml", viewData.RequestData.SysFormName.ToLower()));
            }

            using (DbReader reader = DbFactory.ExecuteReader(userLogin.ConnectionStrings.ViewDataSource, sqlQuery, sqlParameters))
            {
                if (!object.ReferenceEquals(reader, null) && reader.Read())
                {
                    view.UXView = reader.GetString("CLAIMS_UX_VIEW");
                    view.IsTabView = reader.GetInt16("TAB_VIEW_FLAG");
                }
            }

            return view;
        }

        private static void SetRightChildExpendAttribute(ref UXImpl objUXImpl, ViewData viewData, UserLogin userLogin)
        {
            XDocument xmlUserPrefDocument = null;
            string hiddenChilds = string.Empty;
            string isIconView = "false";
            string childScreenName = viewData.RequestData.SysFormName.ToLower().Split('|')[0];
            string prefXml = GetUserPrefXML(userLogin);
            if (!string.IsNullOrEmpty(prefXml))
            {
                xmlUserPrefDocument = XDocument.Parse(prefXml.ToLower());
                if (xmlUserPrefDocument.Descendants().Any(x => x.Name.LocalName == "rightnavigation"))
                {
                    if (xmlUserPrefDocument.Descendants().Where(x => x.Name.LocalName == "rightnavigation").Attributes("isiconview").Any())
                    {
                        isIconView = xmlUserPrefDocument.Descendants().Where(x => x.Name.LocalName == "rightnavigation").Attributes("isiconview").Single().Value;
                    }

                    if (xmlUserPrefDocument.Descendants().Where(x => x.Name.LocalName == "rightnavigation").Elements(childScreenName).Any() && xmlUserPrefDocument.Descendants().Where(x => x.Name.LocalName == "rightnavigation").Elements(childScreenName).Attributes("expandedchild").Any())
                    {
                        hiddenChilds = xmlUserPrefDocument.Descendants().Where(x => x.Name.LocalName == "rightnavigation").Elements(childScreenName).Attributes("expandedchild").Single().Value;
                        objUXImpl.IsNodeExist = true;
                    }
                }
            }

            objUXImpl.ExpandedRightChildNodes = hiddenChilds.ToString();
            objUXImpl.IsIconView = isIconView;
        }

        private static string GetUserPrefXML(UserLogin userLogin)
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

        private static void UpdateGroupAssociation(XDocument document, UserLogin userLogin)
        {
            List<string> groupAssociations = new List<string>();
            List<string> controlsToBeremoved = new List<string>();
            string supplementalTableName = string.Empty;
            IEnumerable<XElement> groupAssociatedNodes = document.Descendants("control").Where(node => !object.ReferenceEquals(node.Attribute("GroupAssoc"), null));
            if (!string.IsNullOrEmpty(GetNodeEnumerable(document, "form", "supp")))
            {
                supplementalTableName = GetNodeEnumerable(document, "form", "supp");
                XElement groupAssociationElemet = document.Descendants("internal").FirstOrDefault(x => x.Attribute("name") != null && x.Attribute("name").Value.Equals("GroupAssocFieldList"));
                ApplyGroupAssociation(document, groupAssociatedNodes, supplementalTableName, ref groupAssociations, ref controlsToBeremoved, userLogin);
                controlsToBeremoved.ForEach(suppNode =>
                {
                    document.Descendants("control").Where(node => !object.ReferenceEquals(node.Attribute("name"), null) && node.Attribute("name").Value.Equals(suppNode, StringComparison.InvariantCultureIgnoreCase)).Remove();
                });
                if (groupAssociations.Count > 0 && groupAssociationElemet != null)
                {
                    groupAssociationElemet.Attribute("value").Value = string.Join("|", groupAssociations);
                }
            }
        }

        private static void ApplyGroupAssociation(XDocument document, IEnumerable<XElement> groupAssociatedNodes, string supplementalTableName, ref List<string> groupAssociations, ref List<string> controlsToBeremoved, UserLogin userLogin)
        {
            bool isAdminTracking = false;
            var childControlNameList = from node in groupAssociatedNodes select new { Name = node.Attribute("name"), GroupAssoc = node.Attribute("GroupAssoc"), SplitedGroupAssoc = Convert.ToString(node.Attribute("GroupAssoc").Value).Split(':').FirstOrDefault().ToString(), Node = node };

            if (!string.IsNullOrEmpty(GetNodeEnumerable(document, "form", "name")) && GetNodeEnumerable(document, "form", "name").IndexOf("admintracking") > -1)
            {
                isAdminTracking = true;
            }

            XElement formGA = GetSupplementalGroupAssociation(userLogin).Descendants("page").FirstOrDefault(node => node.Attribute("supptablename") != null && node.Attribute("supptablename").Value.Equals(supplementalTableName));

            if (formGA == null && !isAdminTracking)
            {
                return;
            }

            ApplyGroupAssociationBreak1(ref groupAssociations, ref controlsToBeremoved, isAdminTracking, childControlNameList, document, formGA);

        }

        private static void ApplyGroupAssociationBreak1(ref List<string> groupAssociations, ref List<string> controlsToBeremoved , bool isAdminTracking,dynamic childControlNameList, XDocument document, XElement formGA) 
        {
            foreach (var childControlNode in childControlNameList)
            {
                string controlId = string.Empty;
                if (!isAdminTracking)
                {
                    XElement fieldElement = formGA.Descendants("field").FirstOrDefault(node => node.Attribute("name") != null && node.Attribute("name").Value.Equals(childControlNode.SplitedGroupAssoc));
                    if (!object.ReferenceEquals(fieldElement, null))
                    {
                        controlId = !object.ReferenceEquals(fieldElement.Attribute("uxservercontrolname"), null)
                            ? fieldElement.Attribute("uxservercontrolname").Value
                            : fieldElement.Attribute("servercontrolname").Value;
                    }
                }
                else
                {
                    controlId = childControlNode.SplitedGroupAssoc != null ? childControlNode.SplitedGroupAssoc.ToLower() : string.Empty;
                }

                ApplyGroupAssociationBreak2(controlId, ref groupAssociations, ref controlsToBeremoved, document, childControlNode);
            }
        }

        private static void ApplyGroupAssociationBreak2(string controlId, ref List<string> groupAssociations, ref List<string> controlsToBeremoved, XDocument document, dynamic childControlNode)
        {
            if (string.IsNullOrEmpty(controlId) && childControlNode.SplitedGroupAssoc.Contains('.'))
            {
                controlId = string.Format("supp_{0}", childControlNode.SplitedGroupAssoc.Split('.').LastOrDefault());
            }

            if (!string.IsNullOrEmpty(controlId) && !document.Descendants().Any(node => !object.ReferenceEquals(node.Attribute("name"), null) && controlId.Split(',').Contains(node.Attribute("name").Value, StringComparer.InvariantCultureIgnoreCase)))
            {
                controlId = string.Empty;
            }

            if (!string.IsNullOrEmpty(controlId))
            {
                foreach (var ctl in controlId.Split(','))
                {
                    groupAssociations.Add(string.Format("{0}:{1}", childControlNode.Name.Value, ctl.ToLower()));
                }
            }
            else
            {
                controlsToBeremoved.Add(childControlNode.Name.Value);
            }
        }

        private static void SupplementalHistoryGridNode(XDocument view, ViewData viewData)
        {
            XElement objSuppGridGrp = null;
            IEnumerable<XElement> grids = view.Descendants("control").Where(x => !object.ReferenceEquals(x.Attribute("type"), null) && x.Attribute("type").Value.Equals("ZapatecHistoryGrid", StringComparison.InvariantCultureIgnoreCase));
            objSuppGridGrp = new XElement("supphistgrid");

            if (object.ReferenceEquals(viewData.ResponseData.ModifiedControlsList, null))
            {
                return;
            }

            foreach (XElement node in grids)
            {
                string name = node.Attribute("name").Value;
                Dictionary<string, string> control = viewData.ResponseData.ModifiedControlsList.Find(x => x.ContainsKey("id") && x["id"] == name + "_zapatecgridxml");
                if (control != null && control.TryGetValue("Text", out string value))
                {
                    string columnNames = string.Join("~", XDocument.Parse(value).Descendants("title").Select(x => x.Value).ToList());
                    node.Add(new XAttribute("columnDef", columnNames));
                }

                objSuppGridGrp.Add(new XElement("displaycolumn", node));
            }

            if (objSuppGridGrp.Descendants("displaycolumn").Any())
            {
                var viewToolbar = view.Descendants("toolbar").LastOrDefault();
                if (viewToolbar != null)
                {
                   viewToolbar.AddBeforeSelf(objSuppGridGrp);
                }
            }
        }

        private static string GetNodeEnumerable(XDocument document, string node, string attributeValue)
        {
            var nodeValue =  document.Descendants(node).FirstOrDefault();
            if(nodeValue != null)
            {
                return nodeValue.Attribute(attributeValue).Value;
            }

            return string.Empty;
        }
    }
}
