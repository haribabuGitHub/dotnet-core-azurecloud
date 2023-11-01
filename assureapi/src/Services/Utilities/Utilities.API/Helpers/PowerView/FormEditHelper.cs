// <copyright file="FormEditHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers.PowerView
{
    using System;
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.Data;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.DataModel;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.PowerView;
    using Utilities.Infrastructure.PowerView;

    /// <summary>
    /// Form edit helper.
    /// </summary>
    public class FormEditHelper : IViewForms
    {
        /// <summary>
        /// Gets the form edit.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="formName">Name of the form.</param>
        /// <param name="hosting">The hosting environment.</param>
        /// <returns>Object to edit form.</returns>
        /// <exception cref="RMAppException">Error while getting the form.</exception>
        public PowerViewFormEdit GetFormEdit(UserLogin userLogin, string viewId, string formName, IWebHostEnvironment hosting)
        {
            XmlElement objSelectElement = null;
            StringBuilder stringSql = null;
            string viewIdTemp = string.Empty;
            string pageId;
            string frmName = string.Empty;
            string xml = string.Empty;
            string check = string.Empty;
            string langCode = string.Empty;
            StringBuilder viewTitle = new StringBuilder();
            XmlNode objNode = null;
            XmlNode addinfoNode = null;
            XmlNode entinfoNode = null;
            XmlDocument objXMLlstFields;
            XmlDocument objXMLForm = new XmlDocument();
            XmlElement objForm;
            XmlNodeList objXMLSysRequired;
            XmlNodeList objXMLSysRequiredHidden = null;
            XmlNodeList objXMLPVTitle = null;
            string reset = string.Empty;
            bool isIgnoreScripting = false;
            string extendedFormsList = string.Empty;
            XmlElement objIgnoreScripting = null;
            XmlAttribute objAttribute = null;
            XmlNode oCM = null;
            SysSettings objSys = null;
            XmlNode claimDepartment = null;
            XmlNodeList readOnlyOrRequired = null;
            formName = formName.Replace("admintracking_", "admintracking|");
            PowerViewFormEdit powerviewFormEdit = null;
            XmlNodeList toolbarButtons;
            XmlDocument incidentCollectionPVForm;
            XmlNodeList controls;
            List<string> controlsToKill;

            powerviewFormEdit = new PowerViewFormEdit();
            objSys = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            stringSql = new StringBuilder();

            if (string.IsNullOrEmpty(formName))
            {
                return null;
            }

            frmName = formName;

            viewIdTemp = string.IsNullOrEmpty(viewId) ? viewIdTemp : viewId;

            pageId = GetPageId(frmName, userLogin);

            LoadLanguageCodeAndIncidentView(userLogin, viewIdTemp, out langCode, out bool isIncidentView);

            pageId = string.IsNullOrEmpty(pageId) ? "0" : pageId;

            langCode = string.IsNullOrEmpty(langCode) ? "1033" : langCode;

            Dictionary<string, string> strDictResourceValues = LoadResourceValues(pageId, langCode, userLogin.ConnectionStrings.ViewDataSource);

            xml = GetClaimsUxViewAndTabViewFlag(viewIdTemp, frmName, userLogin, out string isTabView);

            extendedFormsList = GetExtendedFormsList(userLogin);

            SubFormEdit10(userLogin, stringSql, extendedFormsList, frmName, ref xml, ref objXMLForm, reset);

            objXMLlstFields = new XmlDocument();

            if ((frmName ?? string.Empty).StartsWith("admintracking|"))
            {
                objXMLlstFields = GetDefaultAdmView(frmName, userLogin);

                XmlNode objTempNode = null;
                XmlAttribute objAttr = null;
                AddMandatoryFields(ref objTempNode, objXMLForm, ref objAttr);
            }
            else
            {
                SubFormEdit9(userLogin, extendedFormsList, frmName, objXMLlstFields, objIgnoreScripting, isIgnoreScripting, ref xml);
            }

            if (isIncidentView)
            {
                toolbarButtons = objXMLlstFields.SelectNodes("/form[@*]/toolbar/button[@*]");

                incidentCollectionPVForm = new XmlDocument();
                incidentCollectionPVForm.Load(Path.Combine(hosting.ContentRootPath, Path.Combine("App_Data", "incidentcollection", "formlistIncidentCollection.xml")));
                List<string> name = (frmName ?? string.Empty).Split('|').ToList();
                string incidentFormName = string.Empty;
                CheckAdminTracking(name, frmName, ref incidentFormName);

                SubFormEdit8(incidentCollectionPVForm, incidentFormName, toolbarButtons, objXMLlstFields);
            }
            else
            {
                controls = objXMLlstFields.SelectNodes("/form[@*]/group/displaycolumn/control[@fieldtype='supplementalfield'] | /form[@*]/group/displaycolumn/control[@fieldtype='configurablesupphtmlfield']");
                controlsToKill = new List<string>() { "supptypemultientityic", "supptypeattachmentic", "supptypeprogressnoteic" };

                RemoveSelectedControls(controls, controlsToKill);
            }

            SubFormEdit(frmName, objSys, ref oCM, objXMLForm, objXMLlstFields, userLogin);
            SubFormEdit1(frmName, objSys, ref oCM, objXMLForm, objXMLlstFields);
            SubFormEdit2(frmName, ref oCM, objXMLForm, objXMLlstFields, userLogin, ref objNode, ref objAttribute);
            SubFormEdit3(frmName, objSys, objXMLForm, objXMLlstFields, ref objNode, ref objAttribute);
            SubFormEdit4(frmName, objSys, objXMLForm, objXMLlstFields, ref objNode, ref objAttribute, userLogin);

            objXMLSysRequired = objXMLlstFields?.SelectNodes("//control[@required='yes']");
            objXMLSysRequiredHidden = objXMLForm?.SelectNodes("//control[@type='hidden']");

            objXMLPVTitle = objXMLForm?.SelectNodes("//control[@pvtitle != '']");

            AppendControlGroup(objXMLPVTitle, ref viewTitle);

            objSelectElement?.SetAttribute("value", Conversion.ConvertObjToStr(viewTitle));

            powerviewFormEdit.RequiredFields = new List<string>();
            powerviewFormEdit.ReadonlyFields = new List<string>();

            if (!isIncidentView)
            {
                AddRequiredFields(objXMLSysRequired, powerviewFormEdit);
                AddRequiredFields(objXMLSysRequiredHidden, powerviewFormEdit);
            }

            string strSql = string.Empty;
            XElement xmlEle;

            strSql = string.Format("SELECT VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = {0} AND LOWER(FORM_NAME)='{1}' AND DATA_SOURCE_ID='{2}'", viewId, frmName, userLogin.objRiskmasterDatabase.DataSourceId.ToString());
            xml = ReadXmlFromDatabase(userLogin.ConnectionStrings.ViewDataSource, strSql, userLogin.ClientId);

            xmlEle = XElement.Parse(xml);

            var isFieldDisabledInDefaultView = (from el in xmlEle.Descendants("control")
                                                where (el.Attribute("type") != null && el?.Attribute("type")?.Value.ToLower() == "readonly")
                                                || (el.Attribute("type") != null && el?.Attribute("type")?.Value.ToLower() == "multilinetextcomment"
                                               && el.Attribute("readonly") != null && el?.Attribute("readonly")?.Value.ToLower() == "true"
                                               && el.Attribute("name") != null && el?.Attribute("name")?.Value.ToLower() == "catastrophedes")
                                                select el).ToArray();

            foreach (var fld in isFieldDisabledInDefaultView.Select(fld => fld.FirstAttribute).Where(item => item != null))
            {
                powerviewFormEdit.ReadonlyFields.Add(fld.Value);
            }

            var baseEditAllow = objSys.PowerViewReadOnly;
            powerviewFormEdit.IsBaseEditAllow = baseEditAllow.ToString();

            objNode = objXMLlstFields?.GetElementsByTagName("form").Item(0);

            CheckPolicyClaimsViews(frmName, objNode, ref claimDepartment, ref entinfoNode, objSys, objXMLForm, ref addinfoNode);

            objNode = reset == "1" ? objXMLlstFields?.GetElementsByTagName("form").Item(0) : objXMLForm?.GetElementsByTagName("form").Item(0);

            powerviewFormEdit.OnlyTopDownLayout = "true";

            powerviewFormEdit.OnlyTopDownLayout = ShowButtonsOnTop(objXMLForm) ? "true" : "false";

            objForm = (XmlElement)objXMLForm.GetElementsByTagName("form").Item(0);

            check = objForm?.GetAttribute("readonly");

            readOnlyOrRequired = objXMLForm?.SelectNodes("//control[@readonly='true' or @required='true' or @PowerViewReadOnly='true']");

            PowerViewReadOnly(readOnlyOrRequired);

            powerviewFormEdit.ReadOnlyForm = check;
            powerviewFormEdit.IsTabView = isTabView;

            check = "false";
            objForm = (XmlElement)objXMLForm?.GetElementsByTagName("form")?.Item(0);
            check = objForm?.GetAttribute("LayOut");

            SubFormEdit7(strDictResourceValues, objXMLlstFields);

            string xpathExpression = "//control[@pvtitle='JavaScript Control']";

            RemoveNodes(objXMLlstFields, xpathExpression);
            RemoveNodes(objXMLForm, xpathExpression);

            powerviewFormEdit.IsTopDownLayout = check;
            powerviewFormEdit.BaseView = objXMLlstFields?.OuterXml ?? string.Empty;
            powerviewFormEdit.UserView = objXMLForm?.OuterXml ?? string.Empty;
            powerviewFormEdit.IsTabViewForAllForms = IsTabViewForAllForms(userLogin, viewId, userLogin.ConnectionStrings.ViewDataSource);
            return powerviewFormEdit;
        }

        /// <summary>
        /// Saves the view form.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="frmName">Name of the FRM.</param>
        /// <param name="frmSave">The FRM save.</param>
        /// <returns>True, if form saved successfully.</returns>
        /// <exception cref="RMAppException">Error while saving the form.</exception>
        public bool SavePowerViewForm(UserLogin userLogin, string viewId, string frmName, PVFormEditSave frmSave)
        {
            frmName = frmName.Replace("admintracking_", "admintracking|");
            int isFrmTabView = frmSave.IsTabView == "true" ? -1 : 0;

            if (string.IsNullOrEmpty(viewId) || string.IsNullOrEmpty(frmName))
            {
                return false;
            }

            XmlDocument objXMLForm = new XmlDocument
            {
                XmlResolver = null,
            };
            objXMLForm.LoadXml(frmSave.UserView);

            CleanUpDisplayColumnNodes(objXMLForm);

            XmlElement objXMLFormEle = (XmlElement)objXMLForm.GetElementsByTagName("form").Item(0);
            if (objXMLFormEle != null)
            {
                objXMLFormEle.SetAttribute("modifiedinnux", "true");

                if (!objXMLFormEle.HasAttribute("modifiedinnewux"))
                {
                    objXMLFormEle.SetAttribute("modifiedinnewux", "true");
                }

                objXMLFormEle.SetAttribute("viewid", viewId);

                if (!string.IsNullOrEmpty(frmSave.ReadOnlyForm))
                {
                    objXMLFormEle.SetAttribute("readonly", frmSave.ReadOnlyForm == "1" || frmSave.ReadOnlyForm == "true" ? "true" : "false");
                }
            }

            string viewXML = objXMLForm.OuterXml;

            using (DbConnection objDbConnection = DbFactory.GetDbConnection(userLogin.ConnectionStrings.ViewDataSource))
            {
                objDbConnection.Open();

                using DbCommand objCmd = objDbConnection.CreateCommand();
                objCmd.Parameters.Add(CreateDbParameter("XML", ParameterDirection.Input, viewXML, "CLAIMS_UX_VIEW", objCmd));

                string sql = $"UPDATE NET_VIEW_FORMS SET CLAIMS_UX_VIEW=~XML~, TAB_VIEW_FLAG = {isFrmTabView}, LAST_UPDATED = '{DateTime.Now:yyyyMMddHHmmss}' WHERE DATA_SOURCE_ID = {userLogin.objRiskmasterDatabase.DataSourceId} AND VIEW_ID= {viewId} AND LOWER(FORM_NAME) = '{frmName.ToLower()}'";

                objCmd.CommandText = sql;
                objCmd.ExecuteNonQuery();
            }

            return true;
        }

        /// <summary>
        /// Gets the default admin view.
        /// </summary>
        /// <param name="p_sAdm">The admin.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns>XML document for admin default views.</returns>
        internal static XmlDocument GetDefaultAdmView(string p_sAdm, UserLogin userLogin)
        {
            XmlNode objNod;
            XmlNode objGrpNod;
            XmlNode objNewDisp;
            XmlElement objNewElm;
            XmlDocument objGrp = new XmlDocument();
            XmlDocument objXMLFormDoc = new XmlDocument();
            string strAdm;
            string viewXML = string.Empty;

            string[] arr = p_sAdm.Split('%');
            if (arr.Length == 1)
            {
                arr = p_sAdm.Split('|');
            }

            if (arr.Length <= 1)
            {
                return null;
            }

            strAdm = arr[1].EndsWith(".xml") ? arr[1][..^4] : arr[1];

            using (DbReader objReader = DbFactory.GetDbReader(userLogin.ConnectionStrings.ViewDataSource, "SELECT VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = 0 AND FORM_NAME='admintracking.xml' AND DATA_SOURCE_ID='" + userLogin.objRiskmasterDatabase.DataSourceId.ToString() + "'"))
            {
                if (objReader.Read())
                {
                    viewXML = Conversion.ConvertObjToStr(objReader["VIEW_XML"]);
                }
            }

            objXMLFormDoc.LoadXml(viewXML);
            DataModelFactory objDmf;
            if (string.IsNullOrEmpty(userLogin.LoginName) && string.IsNullOrEmpty(userLogin.Password) && !string.IsNullOrEmpty(userLogin.objRiskmasterDatabase.ConnectionString))
            {
                Tuple<IConfiguration, ConnectionStrings, string, int, IWebHostEnvironment> tupleParameter = Tuple.Create(userLogin.Configuration, userLogin.ConnectionStrings, userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.HostEnvironment);
                objDmf = DataModelFactory.CreateDataModelFactory(tupleParameter);
            }
            else
            {
                objDmf = new DataModelFactory(userLogin.objRiskmasterDatabase.DataSourceName, userLogin.LoginName, userLogin.ClientId);
            }

            AdmTable objAdm = (AdmTable)objDmf.GetDataModelObject("ADMTable", false);
            objAdm.TableName = strAdm;
            viewXML = objAdm.ViewXml.OuterXml;
            objGrp.LoadXml(viewXML);
            objAdm.Dispose();
            objDmf.Dispose();
            XmlElement newGrp = objXMLFormDoc.CreateElement("group");
            var grpAttributes = ((XmlElement)objGrp.SelectSingleNode("//group"))?.Attributes;

            if (grpAttributes != null)
            {
                foreach (XmlAttribute atr in grpAttributes)
                {
                    newGrp.SetAttribute(atr.Name, atr.Value);
                }
            }

            objXMLFormDoc.SelectSingleNode("//form")?.AppendChild(newGrp);
            newGrp.InnerXml = objGrp.SelectSingleNode("//group")?.InnerXml ?? string.Empty;
            objGrpNod = objXMLFormDoc.SelectSingleNode("/form/group[@name='admgroup']");
            objNod = objXMLFormDoc.SelectSingleNode("//form/control[@name='recordid']");
            if (objNod != null)
            {
                objNewElm = CopyXMLElement((XmlElement)objNod, objXMLFormDoc);
                objNewDisp = objXMLFormDoc.CreateElement("displaycolumn");
                objNewDisp.AppendChild(objNewElm);
                objGrpNod?.InsertBefore(objNewDisp, objGrpNod.FirstChild);
                objNod.ParentNode?.RemoveChild(objNod);
            }

            objNod = objXMLFormDoc.SelectSingleNode("//form/control[@name='btnGoTo']");
            if (objNod != null)
            {
                objNewElm = CopyXMLElement((XmlElement)objNod, objXMLFormDoc);
                objNewDisp = objXMLFormDoc.CreateElement("displaycolumn");
                objNewDisp.AppendChild(objNewElm);
                objGrpNod?.InsertBefore(objNewDisp, objGrpNod.FirstChild);
                objNod.ParentNode?.RemoveChild(objNod);
            }

            return objXMLFormDoc;
        }

        private static void AddSuppDefinition(UserLogin userLogin, XmlDocument p_objXMLDocument)
        {
            string text = string.Empty;
            DataModelFactory dataModelFactory = null;
            SupplementalObject supplementalObject = null;
            XmlElement xmlElement;
            XmlDocument xmlDocument;
            string text2 = string.Empty;
            string innerXml = string.Empty;
            try
            {
                text = ((XmlElement)p_objXMLDocument?.GetElementsByTagName("form")[0])?.GetAttribute("supp");
                text2 = ((XmlElement)p_objXMLDocument?.GetElementsByTagName("form")[0])?.GetAttribute("name");
                if ((text ?? string.Empty).Trim() == string.Empty)
                {
                    return;
                }

                xmlDocument = new XmlDocument();
                Tuple<IConfiguration, ConnectionStrings, string, int, IWebHostEnvironment> tupleParameter = Tuple.Create(userLogin.Configuration, userLogin.ConnectionStrings, userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.HostEnvironment);
                dataModelFactory = DataModelFactory.CreateDataModelFactory(tupleParameter);

                if (p_objXMLDocument != null)
                {
                    foreach (XmlNode item in p_objXMLDocument.SelectNodes("//section"))
                    {
                        switch (((XmlElement)item).GetAttribute("name"))
                        {
                            case "suppdata":
                                supplementalObject = (Supplementals)dataModelFactory.GetDataModelObject("Supplementals", isLocked: false);
                                supplementalObject.LOBForPowerView = text2;
                                supplementalObject.TableName = text;
                                break;
                            case "jurisdata":
                                supplementalObject = (Jurisdictionals)dataModelFactory.GetDataModelObject("Jurisdictionals", isLocked: false);
                                break;
                            case "acorddata":
                                supplementalObject = (Acord)dataModelFactory.GetDataModelObject("Acord", isLocked: false);
                                supplementalObject.TableName = "CLAIM_ACCORD_SUPP";
                                break;
                        }

                        if (supplementalObject == null)
                        {
                            continue;
                        }

                        xmlDocument.LoadXml(supplementalObject.ViewXml.OuterXml);
                        xmlElement = p_objXMLDocument.CreateElement("group");
                        var groupNodes = xmlDocument?.SelectSingleNode("//group")?.Attributes;
                        SetXmlElementFromGroupNodes(groupNodes, ref xmlElement);
                        CheckFundsTransSplitSupp(ref text, ref xmlElement, ref innerXml, xmlDocument);

                        p_objXMLDocument.SelectSingleNode("//form").InsertAfter(xmlElement, p_objXMLDocument.SelectSingleNode("//form/group[last()]"));
                    }
                }
            }
            finally
            {
                supplementalObject?.Dispose();
                dataModelFactory?.Dispose();
            }
        }

        private static void AddSuppDefinitionIgnoreScripts(UserLogin userLogin, XmlDocument p_objXMLDocument)
        {
            string text = string.Empty;
            DataModelFactory dataModelFactory = null;
            SupplementalObject supplementalObject = null;
            XmlElement xmlElement;
            XmlDocument xmlDocument;
            string text2 = string.Empty;
            string innerXml = string.Empty;
            try
            {
                text = ((XmlElement)p_objXMLDocument?.GetElementsByTagName("form")[0])?.GetAttribute("supp");
                text2 = ((XmlElement)p_objXMLDocument?.GetElementsByTagName("form")[0])?.GetAttribute("name");
                if (text?.Trim() == string.Empty)
                {
                    return;
                }

                xmlDocument = new XmlDocument();

                dataModelFactory = DataModelFactory.CreateDataModelFactory(userLogin.Configuration, userLogin.ConnectionStrings, userLogin.objRiskmasterDatabase.ConnectionString, userLogin.HostEnvironment);

                if (p_objXMLDocument != null)
                {
                    var sectionNodes = p_objXMLDocument.SelectNodes("//section");
                    foreach (XmlNode item in sectionNodes)
                    {
                        switch (((XmlElement)item).GetAttribute("name"))
                        {
                            case "suppdata":
                                supplementalObject = (Supplementals)dataModelFactory.GetDataModelObject("Supplementals", isLocked: false);
                                supplementalObject.PowerViewUpgrade = true;
                                supplementalObject.LOBForPowerView = text2;
                                supplementalObject.TableName = text;
                                break;
                            case "jurisdata":
                                supplementalObject = (Jurisdictionals)dataModelFactory.GetDataModelObject("Jurisdictionals", isLocked: false);
                                break;
                            case "acorddata":
                                supplementalObject = (Acord)dataModelFactory.GetDataModelObject("Acord", isLocked: false);
                                supplementalObject.PowerViewUpgrade = true;
                                supplementalObject.TableName = "CLAIM_ACCORD_SUPP";
                                break;
                        }

                        if (supplementalObject == null)
                        {
                            continue;
                        }

                        xmlDocument?.LoadXml(supplementalObject.ViewXml.OuterXml);
                        xmlElement = p_objXMLDocument?.CreateElement("group");

                        var groupNodes = xmlDocument?.SelectSingleNode("//group")?.Attributes;

                        SetXmlElementFromGroupNodes(groupNodes, ref xmlElement);
                        CheckFundsTransSplitSupp(ref text, ref xmlElement, ref innerXml, xmlDocument);
                        p_objXMLDocument?.SelectSingleNode("//form")?.InsertAfter(xmlElement, p_objXMLDocument.SelectSingleNode("//form/group[last()]"));
                    }
                }
            }
            finally
            {
                supplementalObject?.Dispose();
                dataModelFactory?.Dispose();
            }
        }

        private static void SetXmlElementFromGroupNodes(XmlAttributeCollection groupNodes, ref XmlElement xmlElement)
        {
            foreach (XmlAttribute attribute in groupNodes)
            {
                if (attribute.Value == "jurisgroup")
                {
                    attribute.Value = "pvjurisgroup";
                }

                xmlElement.SetAttribute(attribute.Name, attribute.Value);
            }
        }

        private static void CheckFundsTransSplitSupp(ref string text, ref XmlElement xmlElement, ref string innerXml, XmlDocument xmlDocument)
        {
            if (text == "FUNDS_TRANS_SPLIT_SUPP" && !string.IsNullOrEmpty(xmlDocument?.SelectSingleNode("//group")?.InnerXml))
            {
                innerXml = xmlDocument.SelectSingleNode("//group")?.InnerXml;
            }
            else
            {
                xmlElement.InnerXml = xmlDocument?.SelectSingleNode("//group").InnerXml ?? string.Empty;
            }
        }

        private static void CleanUpDisplayColumnNodes(XmlDocument objXMLForm)
        {
            XmlNodeList displayControlNodes = objXMLForm.GetElementsByTagName("displaycolumn");

            for (int i = displayControlNodes.Count - 1; i >= 0; i--)
            {
                int nodeCount = displayControlNodes[i].SelectNodes("control").Count;
                if (nodeCount == 0 || (nodeCount == 1 && displayControlNodes[i].SelectSingleNode("control")?.Attributes["name"] == null))
                {
                    displayControlNodes[i]?.ParentNode?.RemoveChild(displayControlNodes[i]);
                }
            }
        }

        private static DbParameter CreateDbParameter(string paramName, ParameterDirection direction, object value, string sourceColumn, DbCommand objCmd)
        {
            DbParameter objParam = objCmd.CreateParameter();
            objParam.Direction = direction;
            objParam.Value = value;
            objParam.ParameterName = paramName;
            objParam.SourceColumn = sourceColumn;
            return objParam;
        }

        /// <summary>
        /// Copies the XML element.
        /// </summary>
        /// <param name="p_objXMlEle">The xml element.</param>
        /// <param name="p_objXMlDocTo">The xml document.</param>
        /// <returns>The copied element.</returns>
        private static XmlElement CopyXMLElement(XmlElement p_objXMlEle, XmlDocument p_objXMlDocTo)
        {
            XmlElement objXMLEle;

            if (p_objXMlEle == null || p_objXMlDocTo == null)
            {
                return null;
            }

            objXMLEle = p_objXMlDocTo.CreateElement(p_objXMlEle.Name);
            for (int i = 0; i < p_objXMlEle.Attributes.Count; i++)
            {
                objXMLEle.SetAttribute(p_objXMlEle.Attributes[i].Name, p_objXMlEle.Attributes[i].Value);
            }

            if ((p_objXMlEle.ChildNodes.Count > 0) && (p_objXMlEle.InnerXml.IndexOf("control") < 0))
            {
                objXMLEle.InnerXml = p_objXMlEle.InnerXml;
            }

            return objXMLEle;
        }

        /// <summary>
        /// Removes the nodes.
        /// </summary>
        /// <param name="formName">Name of the s form.</param>
        /// <param name="objNode">The object node.</param>
        private static void RemoveTbnodes(string formName, XmlNode objNode)
        {
            if (formName.Equals("driver.xml") || formName.Equals("staff.xml") || formName.Equals("patient.xml") || formName.Equals("physician.xml"))
            {
                string[] nodes = { "lookup", "attach", "diary", "withholding", "BankingInfo" };
                foreach (string node in nodes)
                {
                    XmlNode remNode = objNode.SelectSingleNode("//button[@type='" + node + "']");
                    remNode?.ParentNode?.RemoveChild(remNode);
                }
            }
            else if (formName.Equals("employee.xml"))
            {
                string[] nodes = { "lookup", "attach", "diary", "comments", "withholding", "BankingInfo" };
                foreach (string node in nodes)
                {
                    XmlNode remNode = objNode.SelectSingleNode("//button[@type='" + node + "']");
                    remNode?.ParentNode?.RemoveChild(remNode);
                }
            }
        }

        /// <summary>
        /// Edits the dropdown field.
        /// </summary>
        /// <param name="nodes">The nodes.</param>
        /// <param name="dropNode">The drop node.</param>
        private static void EditDropdownField(string[] nodes, XmlNode dropNode)
        {
            int pdropChildIndx = 0;
            var childnodes = dropNode.ChildNodes;

            foreach (XmlNode remNode in childnodes)
            {
                if (remNode.NodeType.Equals(XmlNodeType.Comment))
                {
                    continue;
                }
                else if (remNode.NodeType.Equals(XmlNodeType.Element))
                {
                    SubEditDropdownField(remNode, nodes);
                }

                pdropChildIndx++;
            }
        }

        private static void SubEditDropdownField(XmlNode remNode, string[] nodes)
        {
            int remChildIndex = 0;
            int remChildCount = remNode.ChildNodes.Count;
            for (int i = 0; i < remChildCount; i++)
            {
                XmlNode xmlNode = remNode.ChildNodes[remChildIndex];
                if (xmlNode != null && xmlNode.NodeType.Equals(XmlNodeType.Comment))
                {
                    remChildIndex++;
                }
                else if (xmlNode != null && xmlNode.NodeType.Equals(XmlNodeType.Element))
                {
                    if (nodes.Contains<string>(xmlNode.Attributes["name"].Value))
                    {
                        remChildIndex++;
                    }
                    else
                    {
                        remNode.RemoveChild(remNode.ChildNodes[remChildIndex]);
                    }
                }
            }
        }

        /// <summary>
        /// Shows the buttons on top.
        /// </summary>
        /// <param name="p_objDoc">The xml document.</param>
        /// <returns>True, if buttons on top is equal to 1.</returns>
        private static bool ShowButtonsOnTop(XmlDocument p_objDoc)
        {
            XmlElement objElemForm;

            objElemForm = (XmlElement)p_objDoc?.GetElementsByTagName("form")?.Item(0);

            if (objElemForm != null && objElemForm.GetAttribute("topbuttons").Equals("1"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private static bool IsTabViewForAllForms(UserLogin objUserLogin, string viewId, string viewConnectionString)
        {
            string query;
            int count = 0;
            bool isTabViewForAllForms = true;

            query = "SELECT COUNT(TAB_VIEW_FLAG) TABVIEWCOUNT FROM NET_VIEW_FORMS WHERE TAB_VIEW_FLAG = 0 AND VIEW_ID = " + viewId + " AND DATA_SOURCE_ID = " + objUserLogin.DatabaseId + " ";
            using (DbReader objReader = DbFactory.ExecuteReader(viewConnectionString, query))
            {
                if (objReader.Read())
                {
                    count = objReader.GetInt32("TABVIEWCOUNT");
                }
            }

            if (count > 0)
            {
                isTabViewForAllForms = false;
            }

            return isTabViewForAllForms;
        }

        private static void SubFormEdit(string frmName, SysSettings objSys, ref XmlNode oCM, XmlDocument objXMLForm, XmlDocument objXMLlstFields, UserLogin userLogin)
        {
            if (frmName == "claimwc.xml" || frmName == "claimwcd.xml")
            {
                bool unitStat = objSys.UnitStat == -1;

                if (!unitStat)
                {
                    oCM = objXMLForm?.SelectSingleNode("//group[@name='unitstat']");
                    oCM?.ParentNode?.RemoveChild(oCM);
                }
            }

            if (frmName == "claimwc.xml" || frmName == "claimdi.xml" || frmName == "claimgc.xml" || frmName == "claimva.xml" || frmName == "claimhc.xml" || frmName == "claimlc.xml")
            {
                bool isfraudscore = objSys.EnableFAS == -1;
                bool isodgriskassisment = objSys.ODGRiskScoreEnable;
                NameValueCollection nvCollSettings = RMConfigurationManager.GetNameValueSectionSettings("ClaimAnalytics", userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.objUser.NlsCode, userLogin.AuthToken);
                int pCaasAllowed = Conversion.CastToType<int>(nvCollSettings["UseClaimAnalytics"], out _);
                bool ispcaas = pCaasAllowed == -1;
                if (!ispcaas)
                {
                    oCM = objXMLlstFields.SelectSingleNode("//toolbar//button[@type='pcaasanalysis']");
                    oCM?.ParentNode?.RemoveChild(oCM);
                }

                if (!isfraudscore)
                {
                    oCM = objXMLlstFields.SelectSingleNode("//toolbar//button[@type='fraudscore']");
                    oCM?.ParentNode?.RemoveChild(oCM);
                }

                if (!isodgriskassisment)
                {
                    oCM = objXMLlstFields.SelectSingleNode("//toolbar//button[@type='riskscore']");
                    oCM?.ParentNode?.RemoveChild(oCM);
                }
            }
        }

        private static void SubFormEdit1(string frmName, SysSettings objSys, ref XmlNode oCM, XmlDocument objXMLForm, XmlDocument objXMLlstFields)
        {
            if (frmName == "claimwc.xml" || frmName == "claimwcd.xml")
            {
                bool isCaseMgt = objSys.CaseMgmtFlag == -1;

                if (isCaseMgt)
                {
                    oCM = objXMLForm?.SelectSingleNode("//group[@name='employmentinfowocasemgmt']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//group[@name='employeeeventdetail']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//group[@name='medicalinfo']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//group[@name='medicalinfo']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//group[@name='casemgt']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//group[@name='casemgt']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//group[@name='employmentinfowocasemgmt']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//group[@name='employeeeventdetail']");
                    oCM?.ParentNode?.RemoveChild(oCM);
                }
                else
                {
                    oCM = objXMLForm?.SelectSingleNode("//group[@name='employmentinfowocasemgmt']//control[@name='employeerestrictions_1']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//group[@name='employmentinfowocasemgmt']//control[@name='employeeworkloss_1']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//group[@name='casemgt']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//group[@name='employmentinfo']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//control[@name='empworkdaystarttime']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//group[@name='employeeeventdetail']//control[@name='empregularjobflag']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//control[@name='emplostconsciousness']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//control[@name='emposharecordable']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//control[@name='emposhaaccdesc']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//group[@name='employmentinfowocasemgmt']//control[@name='employeerestrictions_1']");
                    oCM?.ParentNode?.RemoveChild(oCM);
                    oCM = objXMLlstFields.SelectSingleNode("//group[@name='employmentinfowocasemgmt']//control[@name='employeeworkloss_1']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//group[@name='casemgt']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//group[@name='employmentinfo']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//control[@name='empworkdaystarttime']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//group[@name='employeeeventdetail']//control[@name='empregularjobflag']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//control[@name='emplostconsciousness']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//control[@name='emposharecordable']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//control[@name='emposhaaccdesc']");
                    oCM?.ParentNode?.RemoveChild(oCM);
                    oCM = objXMLForm.SelectSingleNode("//control[@name='mdatopic']");
                    oCM?.ParentNode?.RemoveChild(oCM);
                    oCM = objXMLForm.SelectSingleNode("//control[@name='mdafactor']");
                    oCM?.ParentNode?.RemoveChild(oCM);
                    oCM = objXMLlstFields.SelectSingleNode("//control[@name='mdatopic']");
                    oCM?.ParentNode?.RemoveChild(oCM);
                    oCM = objXMLlstFields.SelectSingleNode("//control[@name='mdafactor']");
                    oCM?.ParentNode?.RemoveChild(oCM);
                }
            }

            if (frmName == "claimdi.xml")
            {
                bool isCaseMgt = objSys.CaseMgmtFlag == -1;

                if (isCaseMgt)
                {
                    oCM = objXMLForm?.SelectSingleNode("//group[@name='employmentinfowocasemgmt']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//group[@name='medicalinfo']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//group[@name='medicalinfo']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//group[@name='employmentinfowocasemgmt']");
                    oCM?.ParentNode?.RemoveChild(oCM);
                }
                else
                {
                    oCM = objXMLForm?.SelectSingleNode("//group[@name='casemgt']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//control[@name='empworkdaystarttime']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//control[@name='emplostconsciousness']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//group[@name='employmentinfowocasemgmt']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//control[@name='employeerestrictions3']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//control[@name='employeeworkloss3']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//group[@name='medicalinfo']//control[@name='casemanagerhist1']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//group[@name='medicalinfo']//control[@name='treatmentplan']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//group[@name='medicalinfo']//control[@name='medicalmgmtsavings']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//control[@name='emposharecordable']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm?.SelectSingleNode("//control[@name='emposhaaccdesc']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//group[@name='casemgt']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//control[@name='empworkdaystarttime']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//group[@name='medicalinfo']//control[@name='casemanagerhist1']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//group[@name='medicalinfo']//control[@name='treatmentplan']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//group[@name='medicalinfo']//control[@name='medicalmgmtsavings']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//control[@name='emplostconsciousness']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//control[@name='emposharecordable']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//control[@name='emposhaaccdesc']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//group[@name='employmentinfowocasemgmt']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//control[@name='employeeworkloss3']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//control[@name='employeerestrictions3']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm.SelectSingleNode("//control[@name='mdatopic']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLForm.SelectSingleNode("//control[@name='mdafactor']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//control[@name='mdatopic']");
                    oCM?.ParentNode?.RemoveChild(oCM);

                    oCM = objXMLlstFields.SelectSingleNode("//control[@name='mdafactor']");
                    oCM?.ParentNode?.RemoveChild(oCM);
                }

                oCM = objXMLForm?.SelectSingleNode("form/group/displaycolumn/control/control[@name='leavemgmt1']");
                oCM?.ParentNode?.RemoveChild(oCM);
                oCM = objXMLlstFields.SelectSingleNode("form/group/displaycolumn/control/control[@name='leavemgmt1']");
                oCM?.ParentNode?.RemoveChild(oCM);
                oCM = objXMLForm?.SelectSingleNode("form/group/displaycolumn/control/control[@name='leavemgmt']");
                oCM?.ParentNode?.RemoveChild(oCM);
                oCM = objXMLlstFields?.SelectSingleNode("form/group/displaycolumn/control/control[@name='leavemgmt']");
                oCM?.ParentNode?.RemoveChild(oCM);
            }
        }

        private static void SubFormEdit2(string frmName, ref XmlNode oCM, XmlDocument objXMLForm, XmlDocument objXMLlstFields, UserLogin userLogin, ref XmlNode objNode, ref XmlAttribute objAttribute)
        {
            LobSettings objLOBSettings;
            ColLobSettings objColLOBSettings;
            SysSettings objSys;

            objSys = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);

            if (frmName == "claimpc.xml")
            {
                bool isFilterPropertyForPolicy;
                objColLOBSettings = new ColLobSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId);
                objLOBSettings = objColLOBSettings[845];
                isFilterPropertyForPolicy = objLOBSettings.IsPolicyFilter;

                if (isFilterPropertyForPolicy)
                {
                    objNode = objXMLForm?.SelectSingleNode("//control[@name='primarypolicyid']");
                    if (objNode != null)
                    {
                        objAttribute = objXMLForm.CreateAttribute("mandatory");
                        objAttribute.InnerText = "true";
                        objNode.Attributes?.Append(objAttribute);
                    }
                }
            }

            if (frmName == "entitymaint.xml")
            {
                if (objSys.UseEntityRole)
                {
                    oCM = objXMLlstFields?.SelectSingleNode("//control[@name='lastname']");
                    oCM?.ParentNode?.RemoveChild(oCM);
                }
                else
                {
                    oCM = objXMLlstFields?.SelectSingleNode("//control[@name='erlastname']");
                    oCM?.ParentNode?.RemoveChild(oCM);
                }
            }
        }

        private static void SubFormEdit3(string frmName, SysSettings objSys, XmlDocument objXMLForm, XmlDocument objXMLlstFields, ref XmlNode objNode, ref XmlAttribute objAttribute)
        {
            if ((frmName == "event.xml" || frmName == "claimgc.xml" || frmName == "claimpc.xml" || frmName == "claimva.xml" || frmName == "claimwc.xml" || frmName == "claimdi.xml" || frmName == "claimwcd.xml" || frmName == "claimvad.xml" || frmName == "claimgcd.xml" || frmName == "claimhc.xml" || frmName == "claimlc.xml") && objSys.AutoPopulateDpt != -1)
            {
                objNode = objXMLForm?.SelectSingleNode("//control[@name='depteid']");
                if (objNode != null)
                {
                    objAttribute = objXMLForm.CreateAttribute("required");
                    objAttribute.InnerText = "yes";
                    objNode.Attributes?.Append(objAttribute);
                }

                objNode = objXMLForm?.SelectSingleNode("//control[@name='ev_depteid']");
                if (objNode != null)
                {
                    objAttribute = objXMLForm.CreateAttribute("required");
                    objAttribute.InnerText ??= "yes";
                    objNode.Attributes?.Append(objAttribute);
                }

                objNode = objXMLlstFields.SelectSingleNode("//control[@name='depteid']");
                if (objNode != null)
                {
                    objAttribute = objXMLlstFields.CreateAttribute("required");
                    objAttribute.InnerText = "yes";
                    objNode.Attributes.Append(objAttribute);
                }

                objNode = objXMLlstFields.SelectSingleNode("//control[@name='ev_depteid']");
                if (objNode != null)
                {
                    objAttribute = objXMLlstFields.CreateAttribute("required");
                    objAttribute.InnerText = "yes";
                    objNode.Attributes.Append(objAttribute);
                }
            }
        }

        private static void SubFormEdit4(string frmName, SysSettings objSys, XmlDocument objXMLForm, XmlDocument objXMLlstFields, ref XmlNode objNode, ref XmlAttribute objAttribute, UserLogin userLogin)
        {
            if ((frmName == "claimgc.xml" || frmName == "claimpc.xml" || frmName == "claimva.xml" || frmName == "claimwc.xml" || frmName == "claimwcd.xml" || frmName == "claimvad.xml" || frmName == "claimgcd.xml") && (frmName == "funds.xml" && !objSys.RMXLSSEnable))
            {
                objNode = objXMLForm?.SelectSingleNode("//group[@name='lssfundsinfo']");
                objNode?.ParentNode?.RemoveChild(objNode);
            }

            if (!Conversion.ConvertStrToBool(objSys.FilterfinancialkeywithPolicyLOB.ToString()) && !CommonFunctions.CheckFinancialKeySetupForCarrier(userLogin.objRiskmasterDatabase.ConnectionString, frmName))
            {
                objNode = objXMLlstFields?.SelectSingleNode("//control[@name='policyLOBCode']");
                if (objNode != null && objNode?.Attributes?["required"] != null)
                {
                    objAttribute = objNode.Attributes["required"];
                    objAttribute.InnerText = "no";
                }

                objNode = objXMLForm?.SelectSingleNode("//control[@name='policyLOBCode']");
                if (objNode != null && objNode.Attributes?["required"] != null && objAttribute != null)
                {
                    objAttribute = objNode.Attributes["required"];
                    objAttribute.InnerText = "no";
                }
            }

            if ((frmName == "employee.xml" || frmName == "physician.xml") && objSys.UseEntityRole)
            {
                objNode = objXMLForm?.SelectSingleNode("//button[@name='btnBankingInformations']");
                objNode?.ParentNode?.RemoveChild(objNode);

                objNode = objXMLlstFields?.SelectSingleNode("//button[@name='btnBankingInformations']");
                objNode?.ParentNode?.RemoveChild(objNode);
            }
        }

        private static void SubFormEdit5(string frmName, XmlNode objNode, XmlDocument objXMLForm, ref XmlNode addinfoNode, ref XmlNode entinfoNode)
        {
            if (frmName.Equals("employee.xml"))
            {
                XmlNode empNode = objNode.SelectSingleNode("//group[@name='employee']");
                string[] empnodes = { "employeenumber", "phone1", "phone2", "maritalstatcode", "feinnumber" };
                EditDropdownField(empnodes, empNode);

                XmlNode empInfNode = objNode.SelectSingleNode("//group[@name='employeeinfo']");
                string[] empInfNodes = { "emailtypecode", "emailaddress", "costcentercode", "hdDttmRcdAdded", "hdDttmRcdLastUpd", "hdupdatedbyuser", "hdaddedbyuser" };
                EditDropdownField(empInfNodes, empInfNode);

                addinfoNode = objNode.SelectSingleNode("//group[@name='addressesinfo']");
                addinfoNode?.ParentNode?.RemoveChild(addinfoNode);

                entinfoNode = objNode.SelectSingleNode("//group[@name='entityidtypeinfo']");
                entinfoNode?.ParentNode?.RemoveChild(entinfoNode);

                XmlNode uempNode = objXMLForm.SelectSingleNode("//group[@name='employee']");
                string[] uempnodes = { "employeenumber", "phone1", "phone2", "maritalstatcode", "feinnumber" };
                EditDropdownField(uempnodes, uempNode);

                XmlNode uempInfNode = objXMLForm.SelectSingleNode("//group[@name='employeeinfo']");
                string[] uempInfNodes = { "emailtypecode", "emailaddress", "costcentercode", "hdDttmRcdAdded", "hdDttmRcdLastUpd", "hdupdatedbyuser", "hdaddedbyuser" };
                EditDropdownField(uempInfNodes, uempInfNode);

                XmlNode uaddinfoNode = objXMLForm.SelectSingleNode("//group[@name='addressesinfo']");
                uaddinfoNode?.ParentNode?.RemoveChild(uaddinfoNode);

                XmlNode uentinfoNode = objXMLForm.SelectSingleNode("//group[@name='entityidtypeinfo']");
                uentinfoNode?.ParentNode?.RemoveChild(uentinfoNode);
            }

            if (frmName.Equals("driver.xml"))
            {
                XmlNode driverNode = objNode.SelectSingleNode("//group[@name='Driverinfo']");
                string[] nodes = { "entitytableid", "maritalstatcode", "LicenceDate", "DriversLicNo" };
                EditDropdownField(nodes, driverNode);
            }

            if (frmName.Equals("staff.xml"))
            {
                XmlNode stfNode = objNode.SelectSingleNode("//group[@name='staff']");
                string[] stfNodes = { "medstaffnumber", "beepernumber", "cellularnumber", "emergencycontact", "phone1", "phone2" };
                EditDropdownField(stfNodes, stfNode);

                XmlNode pinfoNode = objNode.SelectSingleNode("//group[@name='staffinfo']");
                string[] pinfoNodes = { "primarypolicyid", "maritalstatcode", "hiredate", "licencenumber", "homeaddr1", "homeaddr2", "homeaddr3", "homeaddr4", "homecity", "homestateid", "homezipcode", "licenceissuedate", "licencestateid", "licenceexpirydate", "licencedeaexpdate", "licencedeanumber" };
                EditDropdownField(pinfoNodes, pinfoNode);
            }

            if (frmName.Equals("patient.xml"))
            {
                XmlNode patNode = objNode.SelectSingleNode("//group[@name='patient']");
                string[] patNodes = { "patphone1", "patphone2", "patmaritalstatcode" };
                EditDropdownField(patNodes, patNode);

                addinfoNode = objNode.SelectSingleNode("//group[@name='addressesinfo']");
                addinfoNode?.ParentNode?.RemoveChild(addinfoNode);

                entinfoNode = objNode.SelectSingleNode("//group[@name='entityidtypeinfo']");
                entinfoNode?.ParentNode?.RemoveChild(entinfoNode);
            }
        }

        private static void SubFormEdit6(string frmName, XmlNode objNode, XmlDocument objXMLForm, ref XmlNode addinfoNode, ref XmlNode entinfoNode)
        {
            if (frmName.Equals("physician.xml"))
            {
                XmlNode phyNode = objNode?.SelectSingleNode("//group[@name='physician']");
                string[] phyNodes = { "physiciannumber", "medstaffnumber", "phone1", "phone2", "beepernumber", "cellularnumber", "emergencycontact" };
                EditDropdownField(phyNodes, phyNode);

                XmlNode physInfNode = objNode?.SelectSingleNode("//group[@name='physicianinfo']");
                string[] physInfNodes = { "medicarenumber", "primaryspecialty", "subspecialtylist", "maritalstatcode", "mailingaddr1", "mailingcity", "mailingaddr2", "homeaddr1", "homeaddr2", "homeaddr3", "homeaddr4", "homecity", "mailingstateid", "homestateid", "mailingzipcode", "homezipcode", "primarypolicyid" };
                EditDropdownField(physInfNodes, physInfNode);

                XmlNode staffInfNode = objNode?.SelectSingleNode("//group[@name='staffinfo']");

                StaffNodes(staffInfNode);

                XmlNode eduNode = objNode?.SelectSingleNode("//group[@name='education']");
                string[] eduNodes = { "conteducation", "membership", "teachingexp" };
                EditDropdownField(eduNodes, eduNode);

                addinfoNode = objNode?.SelectSingleNode("//group[@name='addressesinfo']");
                addinfoNode?.ParentNode?.RemoveChild(addinfoNode);

                entinfoNode = objNode?.SelectSingleNode("//group[@name='entityidtypeinfo']");
                entinfoNode?.ParentNode?.RemoveChild(entinfoNode);

                staffInfNode = objXMLForm.SelectSingleNode("//group[@name='staffinfo']");

                StaffNodes(staffInfNode);

                phyNode = objXMLForm.SelectSingleNode("//group[@name='physician']");
                EditDropdownField(phyNodes, phyNode);

                physInfNode = objXMLForm.SelectSingleNode("//group[@name='physicianinfo']");
                EditDropdownField(physInfNodes, physInfNode);

                eduNode = objXMLForm.SelectSingleNode("//group[@name='education']");
                EditDropdownField(eduNodes, eduNode);

                addinfoNode = objXMLForm.SelectSingleNode("//group[@name='addressesinfo']");
                addinfoNode?.ParentNode?.RemoveChild(addinfoNode);

                entinfoNode = objXMLForm.SelectSingleNode("//group[@name='entityidtypeinfo']");
                entinfoNode?.ParentNode?.RemoveChild(entinfoNode);
            }
        }

        private static void SubFormEdit7(Dictionary<string, string> strDictResourceValues, XmlDocument objXMLlstFields)
        {
            for (int i = 0; i < strDictResourceValues.Count; i++)
            {
                var nodes = objXMLlstFields.SelectNodes("//*[@name='" + strDictResourceValues.ElementAt(i).Key + "']");
                for (int j = 0; j < nodes.Count; j++)
                {
                    if (!string.IsNullOrEmpty(Conversion.ConvertObjToStr(objXMLlstFields.SelectNodes("//*[@name='" + strDictResourceValues.ElementAt(i).Key + "']")[j].Attributes["title"])))
                    {
                        objXMLlstFields.SelectNodes("//*[@name='" + strDictResourceValues.ElementAt(i).Key + "']")[j].Attributes["title"].Value = strDictResourceValues.ElementAt(i).Value;
                    }
                }

                var orignodes = objXMLlstFields.SelectNodes("//*[@origName='" + strDictResourceValues.ElementAt(i).Key + "']");
                for (int j = 0; j < orignodes.Count; j++)
                {
                    objXMLlstFields.SelectNodes("//*[@origName='" + strDictResourceValues.ElementAt(i).Key + "']")[j].Attributes["title"].Value = strDictResourceValues.ElementAt(i).Value;
                }

                var typesnodes = objXMLlstFields.SelectNodes("//*[@type='" + strDictResourceValues.ElementAt(i).Key + "']");
                for (int j = 0; j < typesnodes.Count; j++)
                {
                    objXMLlstFields.SelectNodes("//*[@type='" + strDictResourceValues.ElementAt(i).Key + "']")[j].Attributes["title"].Value = strDictResourceValues.ElementAt(i).Value;
                }
            }
        }

        private static void SubFormEdit8(XmlDocument incidentCollectionPVForm, string incidentFormName, XmlNodeList toolbarButtons, XmlDocument objXMLlstFields)
        {
            XmlNodeList visibleElements, controls;
            List<string> visibleButtons, controlsToKill;

            visibleElements = incidentCollectionPVForm.SelectNodes("/forms/group[@*]/form[@file='" + incidentFormName + "']");
            visibleButtons = visibleElements?[0]?.Attributes?["toolbarbuttons"]?.Value.Split('|').ToList();

            for (int i = toolbarButtons.Count - 1; i >= 0; i--)
            {
                string toolBarAttr = string.Empty;
                if (toolbarButtons?[i] != null && toolbarButtons[i]?.Attributes?["type"] != null && toolbarButtons[i]?.Attributes?["type"]?.Value != null && string.IsNullOrEmpty(toolBarAttr))
                {
                    toolBarAttr = toolbarButtons?[i]?.Attributes?["type"]?.Value;
                }

                if (visibleButtons != null && string.IsNullOrEmpty(toolBarAttr) && toolbarButtons?[i] != null && !visibleButtons.Contains(toolBarAttr ?? string.Empty))
                {
                    toolbarButtons?[i]?.ParentNode?.RemoveChild(toolbarButtons?[i]);
                }
            }

            controls = objXMLlstFields.SelectNodes("/form[@*]/group/displaycolumn/control[@*]");
            controlsToKill = visibleElements?[0]?.Attributes?["killControls"]?.Value.Split('|').ToList();

            for (int i = controls.Count - 1; i >= 0; i--)
            {
                var controlsAttribute = controls?[i]?.Attributes?["name"]?.Value;
                if (controlsToKill != null && controls != null && controlsAttribute != null && controlsToKill.Contains(controlsAttribute))
                {
                    controls[i]?.ParentNode?.RemoveChild(controls[i]);
                }
            }

            visibleButtons = visibleElements?[0]?.Attributes?["navigationlinks"]?.Value.Split('|').ToList();
            XmlNodeList buttons = objXMLlstFields?.SelectNodes("/form[@*]/button[@*]");

            for (int i = buttons.Count - 1; i >= 0; i--)
            {
                var buttonsAttribute = buttons?[i]?.Attributes?["name"]?.Value;
                if (visibleButtons != null && buttons != null && buttonsAttribute != null && !visibleButtons.Contains(buttonsAttribute))
                {
                    buttons[i]?.ParentNode?.RemoveChild(buttons[i]);
                }
            }
        }

        private static void SubFormEdit9(UserLogin userLogin, string extendedFormsList, string frmName, XmlDocument objXMLlstFields, XmlElement objIgnoreScripting, bool isIgnoreScripting, ref string xml)
        {
            int viewIdtemp = extendedFormsList.ToLower().Contains(string.Concat("|", (frmName ?? string.Empty).ToLower(), "|"))
                                ? Constants.Views.EXTENDED_SCREEN_VIEWID
            : Constants.Views.BASE_VIEWID;
            using DbReader objReader = DbFactory.GetDbReader(userLogin.ConnectionStrings.ViewDataSource, string.Format("SELECT CLAIMS_UX_VIEW FROM NET_VIEW_FORMS WHERE VIEW_ID = {0} AND LOWER(FORM_NAME)='{1}' AND DATA_SOURCE_ID='{2}'", viewIdtemp, (frmName ?? string.Empty).ToLower(), userLogin.objRiskmasterDatabase.DataSourceId.ToString()));
            if (objReader.Read())
            {
                xml = Convert.ToString(objReader["CLAIMS_UX_VIEW"]) ?? string.Empty;
                objXMLlstFields.LoadXml(xml);

                if (objIgnoreScripting != null && objIgnoreScripting.InnerText.ToLower() == "true")
                {
                    isIgnoreScripting = true;
                }

                if (!isIgnoreScripting)
                {
                    AddSuppDefinition(userLogin, objXMLlstFields);
                }
                else
                {
                    AddSuppDefinitionIgnoreScripts(userLogin, objXMLlstFields);
                }
            }
        }

        private static void SubFormEdit10(UserLogin userLogin, StringBuilder stringSql, string extendedFormsList, string frmName, ref string xml, ref XmlDocument objXMLForm, string reset)
        {
            if (string.IsNullOrEmpty(xml.Trim()) || (reset == "1"))
            {
                stringSql.Length = 0;
                if ((frmName ?? string.Empty).StartsWith("admintracking|"))
                {
                    stringSql.Append("SELECT CLAIMS_UX_VIEW FROM NET_VIEW_FORMS WHERE VIEW_ID=0 AND FORM_NAME='admintracking.xml' AND DATA_SOURCE_ID='" + userLogin.objRiskmasterDatabase.DataSourceId.ToString() + "'");
                }
                else
                {
                    int viewIdtemp = extendedFormsList.ToLower().Contains(string.Concat("|", (frmName ?? string.Empty).ToLower(), "|"))
                                    ? Constants.Views.EXTENDED_SCREEN_VIEWID
                                    : Constants.Views.BASE_VIEWID;
                    stringSql.AppendFormat("SELECT CLAIMS_UX_VIEW FROM NET_VIEW_FORMS WHERE VIEW_ID = {0} AND LOWER(FORM_NAME)='{1}' AND DATA_SOURCE_ID='{2}'", viewIdtemp, (frmName ?? string.Empty).ToLower(), userLogin.objRiskmasterDatabase.DataSourceId.ToString());
                }

                objXMLForm = new XmlDocument();
                using DbReader objReader = DbFactory.GetDbReader(userLogin.ConnectionStrings.ViewDataSource, stringSql.ToString());
                if (objReader.Read())
                {
                    xml = Convert.ToString(objReader["CLAIMS_UX_VIEW"]) ?? string.Empty;
                    objXMLForm.LoadXml(xml);
                }

                if (reset == "1" && (frmName ?? string.Empty).StartsWith("admintracking|"))
                {
                    objXMLForm = GetDefaultAdmView(frmName, userLogin);
                }
            }
            else
            {
                objXMLForm = new XmlDocument();
                objXMLForm.LoadXml(xml);
            }
        }

        private static void AddRequiredFields(XmlNodeList nodeList, PowerViewFormEdit formEdit)
        {
            if (nodeList != null)
            {
                foreach (XmlElement objElem in nodeList)
                {
                    formEdit.RequiredFields.Add(objElem.GetAttribute("name"));
                }
            }
        }

        private static void AddMandatoryFields(ref XmlNode objTempNode, XmlDocument objXMLForm, ref XmlAttribute objAttr)
        {
            objTempNode = objXMLForm.SelectSingleNode("//control[@name='recordid']");
            if (objTempNode != null)
            {
                objAttr = objXMLForm.CreateAttribute("mandatory");
                objAttr.InnerText = "true";
                objTempNode.Attributes?.Append(objAttr);
            }

            objTempNode = objXMLForm.SelectSingleNode("//control[@name='btnGoTo']");
            if (objTempNode != null)
            {
                objAttr = objXMLForm.CreateAttribute("mandatory");
                objAttr.InnerText = "true";
                objTempNode.Attributes?.Append(objAttr);
            }
        }

        private static void StaffNodes(XmlNode staffInfNode)
        {
            int stfInfnChildIndx = 0;
            foreach (XmlNode remNode in staffInfNode.ChildNodes)
            {
                if (remNode.NodeType.Equals(XmlNodeType.Comment))
                {
                    continue;
                }
                else if (remNode.NodeType.Equals(XmlNodeType.Element))
                {
                    int remChildCount = remNode.ChildNodes.Count;
                    int remChildIndex = 0;
                    for (int i = 0; i < remChildCount; i++)
                    {
                        XmlNode xmlNode = remNode.ChildNodes[remChildIndex];
                        if (xmlNode.NodeType.Equals(XmlNodeType.Comment))
                        {
                            remChildIndex++;
                        }
                        else if (xmlNode.NodeType.Equals(XmlNodeType.Element) && xmlNode.Attributes["name"].Value == "npinumber")
                        {
                            remNode.RemoveChild(remNode.ChildNodes[remChildIndex]);
                        }
                        else
                        {
                            remChildIndex++;
                        }
                    }
                }

                stfInfnChildIndx++;
            }
        }

        private static void PowerViewReadOnly(XmlNodeList readOnlyOrRequired)
        {
            foreach (XmlElement objElem in readOnlyOrRequired)
            {
                if (objElem?.Attributes?.GetNamedItem("PowerViewReadOnly") != null && objElem.Attributes?.GetNamedItem("PowerViewReadOnly")?.Value == "true")
                {
                    objElem.SetAttribute("readonly", "true");
                }
            }
        }

        private static void CheckAdminTracking(List<string> name, string frmName, ref string incidentFormName)
        {
            if (name.Count == 2 && string.Equals(name[0], "admintracking", StringComparison.InvariantCultureIgnoreCase))
            {
                incidentFormName = "admintracking.xml";
            }
            else
            {
                incidentFormName = frmName ?? string.Empty;
            }
        }

        private static void AppendControlGroup(XmlNodeList objXMLPVTitle, ref StringBuilder viewTitle)
        {
            if (objXMLPVTitle != null)
            {
                foreach (XmlElement objElem in objXMLPVTitle)
                {
                    if (objElem?.ParentNode?.Attributes?.GetNamedItem("type")?.Value == "controlgroup")
                    {
                        viewTitle.Append('+');
                    }

                    viewTitle.Append(objElem?.GetAttribute("name")).Append(',');
                }
            }
        }

        private static void RemoveNodes(XmlDocument xmlDoc, string xpathExpression)
        {
            XmlNodeList nodes = xmlDoc.SelectNodes(xpathExpression);
            foreach (XmlNode node in nodes)
            {
                XmlNode parent = node.ParentNode;
                parent?.RemoveChild(node);
            }
        }

        private static Dictionary<string, string> LoadResourceValues(string pageId, string langCode, string connectionString)
        {
            StringBuilder stringSql = new StringBuilder();
            Dictionary<string, string> resourceValues = new Dictionary<string, string>();
            stringSql.Length = 0;
            stringSql = stringSql.AppendFormat("SELECT RESOURCE_KEY, RESOURCE_VALUE FROM LOCAL_RESOURCE WHERE  PAGE_ID={0} AND LANGUAGE_ID={1} ORDER BY RESOURCE_TYPE", pageId, langCode);
            using (DbReader objReader = DbFactory.ExecuteReader(connectionString, stringSql.ToString()))
            {
                while (objReader.Read())
                {
                    resourceValues.Add(objReader.GetString(0), objReader.GetString(1));
                }
            }

            return resourceValues;
        }

        private static string GetClaimsUxViewAndTabViewFlag(string viewIdTemp, string frmName, UserLogin userLogin, out string isTabView)
        {
            string xmlResult = string.Empty;
            isTabView = "false";
            StringBuilder stringSql = new StringBuilder
            {
                Length = 0,
            };

            stringSql.AppendFormat("SELECT CLAIMS_UX_VIEW,TAB_VIEW_FLAG FROM NET_VIEW_FORMS WHERE VIEW_ID ={0}AND LOWER(FORM_NAME)='{1}'AND DATA_SOURCE_ID={2}", viewIdTemp, frmName?.ToLower(), userLogin.objRiskmasterDatabase.DataSourceId);

            using (DbReader objReader = DbFactory.GetDbReader(userLogin.ConnectionStrings.ViewDataSource, stringSql.ToString()))
            {
                if (objReader.Read())
                {
                    xmlResult = Conversion.ConvertObjToStr(objReader["CLAIMS_UX_VIEW"]);

                    string tabViewFlag = Convert.ToString(objReader["TAB_VIEW_FLAG"]);
                    isTabView = !string.IsNullOrEmpty(tabViewFlag) && Convert.ToInt32(tabViewFlag) != 0 ? "true" : "false";
                }
            }

            return xmlResult;
        }

        private static string GetExtendedFormsList(UserLogin userLogin)
        {
            StringBuilder stringSql = new StringBuilder();

            using (DbReader objReader = DbFactory.GetDbReader(userLogin.ConnectionStrings.ViewDataSource, string.Format("SELECT FORM_NAME FROM NET_VIEW_FORMS WHERE VIEW_ID = -1 and DATA_SOURCE_ID={0}", userLogin.objRiskmasterDatabase.DataSourceId)))
            {
                stringSql.Length = 0;
                while (objReader.Read())
                {
                    stringSql.Append(Convert.ToString(objReader.GetValue("FORM_NAME")));
                    stringSql.Append('|');
                }
            }

            return "|" + stringSql.ToString();
        }

        private static string GetPageId(string frmName, UserLogin userLogin)
        {
            string pageId = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(userLogin.ConnectionStrings.ViewDataSource, string.Format("SELECT PAGE_ID FROM PAGE_INFO WHERE PAGE_NAME='{0}'", string.Concat(frmName.ToLower().AsSpan(0, frmName.ToLower().IndexOf(".xml")), ".aspx"))));
            return pageId;
        }

        private static void LoadLanguageCodeAndIncidentView(UserLogin userLogin, string viewIdTemp, out string langCode, out bool isIncidentView)
        {
            langCode = string.Empty;
            isIncidentView = false;

            using DbReader objReader = DbFactory.GetDbReader(userLogin.ConnectionStrings.ViewDataSource, string.Format("SELECT  LANGUAGE_CODE,INCIDENT_COLLECTION_FLAG FROM NET_VIEWS WHERE VIEW_ID={0} AND DATA_SOURCE_ID={1}", viewIdTemp, userLogin.objRiskmasterDatabase.DataSourceId.ToString()));
            if (objReader.Read())
            {
                langCode = Conversion.ConvertObjToStr(objReader.GetValue("LANGUAGE_CODE"));
                isIncidentView = Conversion.ConvertObjToBool(objReader.GetValue("INCIDENT_COLLECTION_FLAG"), userLogin.ClientId);
            }
        }

        private static string ReadXmlFromDatabase(string connectionString, string query, int clientId)
        {
            using DbReader objReader = DbFactory.GetDbReader(connectionString, query);
            if (objReader.Read())
            {
                return Conversion.ConvertObjToStr(objReader.GetValue("VIEW_XML"));
            }
            else
            {
                throw new RMAppException(Globalization.GetString("PowerView.XML.Error", clientId));
            }
        }

        private static void CheckPolicyClaimsViews(string frmName, XmlNode objNode, ref XmlNode claimDepartment, ref XmlNode entinfoNode, SysSettings objSys, XmlDocument objXMLForm, ref XmlNode addinfoNode)
        {
            if (frmName.Equals("claimgc.xml") || frmName.Equals("claimpc.xml") || frmName.Equals("claimva.xml") || frmName.Equals("claimwc.xml") || frmName.Equals("claimhc.xml") || (frmName.Equals("claimlc.xml") && objSys.UseInsuredClaimDept != -1))
            {
                claimDepartment = objNode?.SelectSingleNode("//control[@name='clm_insdepteid']");
                claimDepartment?.ParentNode?.RemoveChild(claimDepartment);
            }

            if (frmName.Equals("policycoverage.xml"))
            {
                entinfoNode = objNode?.SelectSingleNode("//group[@name='limitinfo']");
                entinfoNode?.ParentNode?.RemoveChild(entinfoNode);
                XmlNode uentinfoNode = objXMLForm.SelectSingleNode("//group[@name='limitinfo']");
                uentinfoNode?.ParentNode?.RemoveChild(uentinfoNode);
            }

            if (objSys.UseEntityRole)
            {
                RemoveTbnodes(frmName, objNode);
                RemoveTbnodes(frmName, objXMLForm);
                SubFormEdit5(frmName, objNode, objXMLForm, ref addinfoNode, ref entinfoNode);
                SubFormEdit6(frmName, objNode, objXMLForm, ref addinfoNode, ref entinfoNode);
            }
        }

        private static void RemoveSelectedControls(XmlNodeList controls, List<string> controlsToKill)
        {
            for (int i = controls.Count - 1; i >= 0; i--)
            {
                XmlAttribute typeAttribute = controls[i]?.Attributes["type"];
                string controlsAttribute = typeAttribute?.Value.ToLower();

                if (controls[i] != null && controlsAttribute != null && controlsToKill.Contains(controlsAttribute))
                {
                    controls[i].ParentNode.RemoveChild(controls[i]);
                }
            }
        }
    }
}