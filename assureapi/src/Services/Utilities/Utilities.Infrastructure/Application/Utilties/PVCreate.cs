using Utilities.Infrastructure.AdminTracking;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Security;
using System;
using Microsoft.Extensions.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO; 
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;
using RMConfigurator = Claims.Common.RMConfigurator;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   This class is responsible for Creating, Deleting & saving the Views
    /// </summary>
    public class PVCreate
    {

        #region Private variables
        private string m_netViewFormsConnString = "";
        private string s_DataSourceId = "";
        private string m_sConnString = "";
        private string m_sUserId = "";
        private string m_sPassword = "";
        private string m_sDSNName = "";
        private string sLangSelected = "1033";
        private int m_iClientId = 0;
        private static string PV_XMLFILEPATH = string.Empty;
        private static string PV_FORMLISTFILE = "";



        private static XmlDocument m_objXMLDocFormList = null;
        const string XHTML_NAMESPACE = "http://www.w3.org/1999/xhtml";
        #endregion

        /// <summary>
        /// The ux XSLT transform
        /// </summary>
        private XslCompiledTransform uxXsltTransform = default(XslCompiledTransform);

        /// <summary>
        /// Gets the ux XSLT transform.
        /// </summary>
        /// <value>
        /// The ux XSLT transform.
        /// </value>
        private XslCompiledTransform UXXsltTransform
        {
            get
            {
                if (object.ReferenceEquals(uxXsltTransform, null))
                {
                    uxXsltTransform = new XslCompiledTransform();
                    RMConfigurator objRMConfig = new RMConfigurator(configKeys);
                    XsltSettings sets = new XsltSettings(true, true);
                    var resolver = new XmlUrlResolver();
                    string sPath = RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, @"PowerViewUpgrade\xmlTransform.xslt");
                    uxXsltTransform.Load(sPath, sets, resolver);
                    //uxXsltTransform.Load(typeof(xmlTransform));
                }
                return uxXsltTransform;
            }
        }

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        #region Constructor
        /// <summary>
        /// Constructor, initializes the variables to the default value
        /// </summary>
        /// <param name="p_sUserId">User Id</param>
        /// <param name="p_sPassword">Password</param>
        /// <param name="p_sDSNName">DSN Name</param>
        /// <param name="p_sConnString">Connection String</param>
        public PVCreate(string p_sUserId, string p_sPassword, string p_sDSNName, string p_sConnString, string p_sDataSourceId, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) 
        {
            m_sDSNName = p_sDSNName;
            m_sUserId = p_sUserId;
            m_sPassword = p_sPassword;
            m_sConnString = p_sConnString;
            s_DataSourceId = p_sDataSourceId;
            m_iClientId = p_iClientId; 
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            m_netViewFormsConnString = ConnectionStringKeys.ViewDataSource; 
            PV_FORMLISTFILE = UTILITY.GetConfigUtilitySettings(m_sConnString, m_iClientId, configJson)["PV_FormListFile"];
            PV_XMLFILEPATH = UTILITY.GetAppFilesDirectory("PV", configJson);
        }

        #endregion

        #region Public Functions
        
        /// <summary>
        /// Retrieves data to load on to the screen
        /// </summary>
        /// <param name="p_objXMLDocument">Blank XML structure for the View UI</param>
        /// <returns>XmlDocument containing data to be shown on screen</returns>
        public XmlDocument Get(XmlDocument p_objXMLDocument)
        {               
            XmlElement objSelectElement;
            XmlElement objRowTxt;            
            XmlDocument objXMLDocADMTables;
            XmlNodeList objNodeList;            
            string sHomePage = "";
            XmlElement objLangElm;
            XmlElement objNewElm;
            string LangSelected = "1033";
            XmlNode RemNode;
            Claims.Settings.SysSettings objSysSettings = new Claims.Settings.SysSettings(m_sConnString, m_iClientId, configKeys, connectionStrings);
            try
            {
                if (objSysSettings.UseEntityRole)
                {
                    string[] nodes = { "employee", "driver", "patient", "people", "physician", "staff" };
                    foreach (string node in nodes)
                    {
                        RemNode = p_objXMLDocument.SelectSingleNode("//option[@homeSysName='" + node + "']");
                        RemNode.ParentNode.RemoveChild(RemNode);
                    }
                }
                StringBuilder sbSql = new StringBuilder();
                int iViewId = Conversion.ConvertStrToInteger(p_objXMLDocument.SelectSingleNode("//PVList/RowId").InnerText);
                GetPVCreateNode(iViewId, s_DataSourceId, p_objXMLDocument, ref sHomePage, ref LangSelected);

                ADMForms objADMForms = new ADMForms(m_sDSNName, m_sUserId, m_sPassword, m_iClientId, configKeys, connectionStrings); 
                objXMLDocADMTables = objADMForms.GetADMTables();
                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//control[@name='HomePage']");
                objNodeList = objXMLDocADMTables.GetElementsByTagName("AdmTrackingTable");

                foreach (XmlElement objADmTEle in objNodeList)
                {
                    objRowTxt = p_objXMLDocument.CreateElement("option");
                    objRowTxt.SetAttribute("pagemenu", "Admin");
                    objRowTxt.SetAttribute("value", "UI/FDM/admintrackinglist.aspx?SysViewType=controlsonly");
                    objRowTxt.SetAttribute("homeSysName", "admintrackinglist|" + objADmTEle.SelectSingleNode("TableName").InnerText);
                    objRowTxt.InnerText = objADmTEle.SelectSingleNode("TableName").InnerText;
                    objSelectElement.AppendChild((XmlNode)objRowTxt);
                }

                if (iViewId != 0)
                {
                    objNodeList = objSelectElement.GetElementsByTagName("option");
                    foreach (XmlElement objADmTEle in objNodeList)
                    {
                        if (objADmTEle.GetAttribute("value").Trim() == sHomePage.Trim())
                        {
                            objADmTEle.SetAttribute("selected", "1");
                        }
                    }
                }               
                sbSql.Clear();
                sbSql = sbSql.Append("SELECT LANG_ID,LANGUAGE_NAME FROM SYS_LANGUAGES WHERE SUPPORTED_FLAG = -1 ORDER BY LANGUAGE_NAME");
                objLangElm = (XmlElement)p_objXMLDocument.SelectSingleNode("//control[@name='language']");
                objLangElm.Attributes["value"].Value = LangSelected;
                if (objLangElm != null)
                {
                    using (DbReader objReader = DbFactory.GetDbReader(connectionStrings.RMXSecurity, sbSql.ToString())) 
                    {
                        while (objReader.Read())
                        {
                            objNewElm = p_objXMLDocument.CreateElement("option");
                            objNewElm.SetAttribute("value", objReader.GetInt32("LANG_ID").ToString());
                            objNewElm.InnerText = objReader.GetString("LANGUAGE_NAME");
                            objLangElm.AppendChild(objNewElm);
                            objNewElm = null;
                        }
                    }
                }
                
                return p_objXMLDocument;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PVCreate.Get.Error", m_iClientId), p_objEx); 
            }            
        }

        private void GetPVCreateNode(int iViewId,string s_DataSourceId, XmlDocument p_objXMLDocument, ref string sHomePage, ref string LangSelected)
        {
            StringBuilder sbSql = new StringBuilder();
            if (iViewId != 0)
            {
                sbSql.Append("SELECT * FROM NET_VIEWS WHERE VIEW_ID=" + iViewId + " AND DATA_SOURCE_ID= '" + s_DataSourceId + "'");
                using (DbReader objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString()))
                {
                    if (objReader != null && objReader.Read())
                    {
                        p_objXMLDocument.SelectSingleNode("//PVCreate/ViewName").InnerText = objReader["VIEW_NAME"].ToString();
                        p_objXMLDocument.SelectSingleNode("//PVCreate/ViewDesc").InnerText = objReader["VIEW_DESC"].ToString();
                        sHomePage = objReader["HOME_PAGE"].ToString();
                        p_objXMLDocument.SelectSingleNode("//PVCreate/HomePageURL").InnerText = objReader["HOME_PAGE"].ToString();
                        LangSelected = objReader["LANGUAGE_CODE"].ToString();
                    }
                }
            }
            else
            {
                p_objXMLDocument.SelectSingleNode("//PVCreate/ViewName").InnerText = "";
                p_objXMLDocument.SelectSingleNode("//PVCreate/ViewDesc").InnerText = "";
                p_objXMLDocument.SelectSingleNode("//PVCreate/HomePageURL").InnerText = "";
            }
        }

        /// <summary>
        /// Saves the selected View information into the database
        /// </summary>
        /// <param name="p_objXMLDocument">XmlDocument containing Updated or new view info</param>
        /// <returns>boolean for success/failure</returns>
        public bool Save(XmlDocument p_objXMLDocument)
        {
            StringBuilder sbSql = null;
            int iViewId = 0;
            string sViewName = "";
            string sViewDesc = "";
            string sHomePage = "";
            string sHomePageURL = "";
            string sPageMenu = "";
            bool bCloneBaseView = false;
            try
            {
                sbSql = new StringBuilder();
                iViewId = Conversion.ConvertStrToInteger(p_objXMLDocument.SelectSingleNode("//PVList/RowId").InnerText);
                sViewName = System.Web.HttpUtility.HtmlDecode(p_objXMLDocument.SelectSingleNode("//PVCreate/ViewName").InnerText);                                    
                sViewDesc = p_objXMLDocument.SelectSingleNode("//PVCreate/ViewDesc").InnerText;
                sHomePage = p_objXMLDocument.SelectSingleNode("//PVCreate/HomePage").InnerText;
                sHomePageURL = p_objXMLDocument.SelectSingleNode("//PVCreate/HomePageURL").InnerText;
                sPageMenu = p_objXMLDocument.SelectSingleNode("//PVCreate/PageMenu").InnerText;
                bCloneBaseView = Claims.Common.Conversion.ConvertStrToBool(p_objXMLDocument.SelectSingleNode("//PVCreate/CloneBaseView").InnerText);
                sLangSelected = p_objXMLDocument.SelectSingleNode("//control[@name='HomePage']").Attributes["value"].Value;
                using (DbConnection objDbConnection = DbFactory.GetDbConnection(m_netViewFormsConnString))
                {
                    objDbConnection.Open();
                    if (iViewId == 0)
                    {
                        string sQuery = "SELECT VIEW_NAME FROM NET_VIEWS WHERE VIEW_NAME = " + Claims.Common.Utilities.FormatSqlFieldValue(sViewName) + " AND DATA_SOURCE_ID='" + s_DataSourceId + "'";
                        Object objDuplicate = objDbConnection.ExecuteScalar(sQuery);
                        if (objDuplicate == null)
                        {
                            iViewId = Claims.Common.Utilities.GetNextUID(m_sConnString, "NET_VIEWS", m_iClientId);
                            sbSql.Append("INSERT INTO NET_VIEWS(VIEW_ID,VIEW_NAME,VIEW_DESC,HOME_PAGE,DATA_SOURCE_ID,LANGUAGE_CODE) ");
                            sbSql.Append("VALUES(" + iViewId + "," + Claims.Common.Utilities.FormatSqlFieldValue(sViewName) + ",");
                            sbSql.Append(Claims.Common.Utilities.FormatSqlFieldValue(sViewDesc) + "," + Claims.Common.Utilities.FormatSqlFieldValue(sHomePageURL) + ",'" + s_DataSourceId + "'," + sLangSelected + ")");
                            InsertDefaultViews(iViewId);
                        }
                        else
                        {
                            throw new RMAppException("You cannot create duplicate Power Views.");
                        }

                    }
                    else
                    {
                        string sQuery = "SELECT * FROM NET_VIEWS WHERE VIEW_ID != '" + iViewId + "' AND VIEW_NAME = " + Claims.Common.Utilities.FormatSqlFieldValue(sViewName) + " AND DATA_SOURCE_ID='" + s_DataSourceId + "'";
                        Object objDuplicate = objDbConnection.ExecuteScalar(sQuery);
                        if (objDuplicate == null)
                        {
                            sbSql.Append("UPDATE NET_VIEWS SET VIEW_NAME=" + Claims.Common.Utilities.FormatSqlFieldValue(sViewName) + ", VIEW_DESC=");
                            sbSql.Append(Claims.Common.Utilities.FormatSqlFieldValue(sViewDesc) + ", HOME_PAGE=" + Claims.Common.Utilities.FormatSqlFieldValue(sHomePageURL));
                            sbSql.Append(", PAGE_MENU=" + Claims.Common.Utilities.FormatSqlFieldValue(sPageMenu) + ", LANGUAGE_CODE=" + sLangSelected + " WHERE VIEW_ID=" + iViewId + " AND DATA_SOURCE_ID = '" + s_DataSourceId + "'");
                        }
                        else
                        {
                            throw new RMAppException("You cannot create duplicate Power Views.");
                        }

                    }
                    objDbConnection.ExecuteNonQuery(sbSql.ToString());
                }

                if (bCloneBaseView == true)
                    CloneBaseView(iViewId);

                return true;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PVCreate.Save.Error", m_iClientId), p_objEx); 
            }
            finally
            {
                sbSql = null;
            }
        }

        /// <summary>
        /// Clones all base views for the newly created power view
        /// </summary>
        /// <param name="p_iViewId"></param>
        private void CloneBaseView(int p_iViewId)
        {
            XmlDocument objXMLDocFormList = null;
            XmlDocument objXMLFormDoc = null;
            XmlDocument objXMLFormDocUX = null;            
            XmlNodeList objXmlNodeList = null;
            XmlElement objElement = null;
            StringBuilder sbSql = null;
            
            ArrayList arrForms = null;
            string sViewXML = string.Empty;
            string viewXML_UX = string.Empty;
            string sFormCaption = string.Empty;
            string sFormName = string.Empty;
            string sAspxPageContent = "";
            StringBuilder sViewAspx = new StringBuilder("");           
            try
            {
                Constants constants = new Constants();
                arrForms = new ArrayList();
                sbSql = new StringBuilder();
                using (DbConnection objDbConnection = DbFactory.GetDbConnection(m_netViewFormsConnString))
                {
                    objDbConnection.Open();

                    objXMLDocFormList = GetFormList();
                    objXmlNodeList = objXMLDocFormList.SelectNodes("//form");

                    foreach (XmlNode objNode in objXmlNodeList)
                    {
                        objElement = (XmlElement)objNode;
                        sFormCaption = objElement.GetAttribute("file").Replace("%", "|");
                        sFormCaption = sFormCaption.Replace("'", "''");
                        sFormName = objElement.GetAttribute("name").Replace("'", "''");
                        arrForms.Add(sFormCaption);
                        sbSql.Remove(0, sbSql.Length);
                        sbSql.Append("INSERT INTO NET_VIEW_FORMS(VIEW_ID,FORM_NAME,TOPLEVEL,CAPTION,DATA_SOURCE_ID) VALUES(");
                        sbSql.Append(p_iViewId + ",'" + sFormCaption + "'," +
                                     objElement.GetAttribute("toplevel") + ",'" + sFormName + "','" + s_DataSourceId + "')");
                        objDbConnection.ExecuteNonQuery(sbSql.ToString());
                    }
                }

                for (int i = 0; i < arrForms.Count; i++)
                {                    
                    if (((string)arrForms[i]).StartsWith("admintracking|"))
                    {
                        objXMLFormDoc = new XmlDocument();
                        objXMLFormDocUX = new XmlDocument();
                        HandleAdminTrackingForCloneBaseView(((string)arrForms[i]),objXMLFormDoc, objXMLFormDocUX, ref sAspxPageContent);
                    }
                    else
                    {
                        objXMLFormDoc = new XmlDocument();
                        objXMLFormDocUX = new XmlDocument();
                        HandleNonAdminTrackingForCloneBaseView(((string)arrForms[i]), objXMLFormDoc, objXMLFormDocUX, ref sAspxPageContent);
                        UTILITY.AddSuppDefinition(m_sUserId, m_sPassword, m_sConnString, m_sDSNName, objXMLFormDoc, m_iClientId, configKeys);
                        HandleSuppGroupForCloneBaseView(objXMLFormDoc, objXMLFormDocUX, arrForms[i].ToString());                        
                    }
                    UpdateNetViewFormsForCloneBaseView(objXMLDocFormList, objXMLFormDocUX, p_iViewId, (string)arrForms[i], sLangSelected);
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PVCreate.Clone.Error", m_iClientId), p_objEx); 
            }
            finally
            {     
                objXMLDocFormList = null;
                objXMLFormDoc = null;
                objXmlNodeList = null;
                objElement = null;
            }
        }

        private void HandleSuppGroupForCloneBaseView(XmlDocument objXMLFormDoc, XmlDocument objXMLFormDocUX, string formname)
        {
            XsltArgumentList xslArg = new XsltArgumentList();
            StringWriter sw = new StringWriter();
            Constants constants = new Constants();
            if (constants.UxViews.Contains(formname.ToString().ToLower()))
            {
                if (!object.ReferenceEquals(objXMLFormDoc.SelectSingleNode("//form/group[@name='suppgroup']"), null))
                {
                    XmlElement elemet = objXMLFormDocUX.CreateElement("group");

                    foreach (XmlAttribute attr in objXMLFormDoc.SelectSingleNode("//form/group[@name='suppgroup']").Attributes)
                    {
                        elemet.SetAttribute(attr.Name, attr.Value);
                    }

                    XmlDocument tempUXSuppXml = new XmlDocument();
                    tempUXSuppXml.LoadXml(this.TransformView(objXMLFormDoc.SelectSingleNode("//form/group[@name='suppgroup']").OuterXml));
                    elemet.InnerXml = tempUXSuppXml.SelectSingleNode("//group").InnerXml;
                    if (!object.ReferenceEquals(objXMLFormDocUX.SelectSingleNode("//form/group[last()]"), null))
                    {
                        objXMLFormDocUX.SelectSingleNode("//form").InsertAfter(elemet, objXMLFormDocUX.SelectSingleNode("//form/group[last()]"));
                    }
                }
            }
            else
            {

                UXXsltTransform.Transform(objXMLFormDoc, xslArg, sw);
                objXMLFormDocUX.LoadXml(sw.ToString());
            }
        }

        private void UpdateNetViewFormsForCloneBaseView(XmlDocument objXMLFormDoc, XmlDocument objXMLFormDocUX, int p_iViewId, string formname, string sLangSelected)
        {
            string sViewXML = "";
            string viewXML_UX = "";
            string sAspxPageContent = "";
            StringBuilder sbSql = new StringBuilder();
            using (DbConnection objDbConnection = DbFactory.GetDbConnection(m_netViewFormsConnString))
            {
                objDbConnection.Open();
                if (sLangSelected == "1033" || formname.StartsWith("admintracking|"))
                {
                    ((XmlElement)objXMLFormDoc.SelectSingleNode("//form")).SetAttribute("viewid", p_iViewId.ToString());
                    ((XmlElement)objXMLFormDocUX.SelectSingleNode("//form")).SetAttribute("viewid", p_iViewId.ToString());
                    sViewXML = objXMLFormDoc.OuterXml;
                    viewXML_UX = objXMLFormDocUX.OuterXml;

                    DbCommand objCmd = objDbConnection.CreateCommand();
                    DbParameter objParam = objCmd.CreateParameter();
                    DbParameter objParamAspx = objCmd.CreateParameter();
                    DbParameter objParamUX = objCmd.CreateParameter();
                    objParam.Direction = ParameterDirection.Input;
                    objParamAspx.Direction = ParameterDirection.Input;
                    objParamUX.Direction = ParameterDirection.Input;
                    objParamAspx.Value = sAspxPageContent;
                    objParam.Value = sViewXML;
                    objParamUX.Value = viewXML_UX;
                    objParam.ParameterName = "XML";
                    objParamAspx.ParameterName = "ASPX";
                    objParamUX.ParameterName = "UX_XML";
                    objParam.SourceColumn = "VIEW_XML";
                    objParamAspx.SourceColumn = "PAGE_CONTENT";
                    objParamUX.SourceColumn = "UX_VIEW_XML";
                    objCmd.Parameters.Add(objParam);
                    objCmd.Parameters.Add(objParamAspx);
                    objCmd.Parameters.Add(objParamUX);
                    string strAspxPageName = formname.Replace("|", "");
                    sbSql.Append("UPDATE NET_VIEW_FORMS SET VIEW_XML=~XML~, PAGE_CONTENT=~ASPX~,UX_VIEW_XML=~UX_XML~,PAGE_NAME = '"
                        + strAspxPageName.Replace("xml", "aspx")
                        + "',LAST_UPDATED = '"
                        + System.DateTime.Now.ToString("yyyyMMddHHmmss")
                        + "' WHERE VIEW_ID="
                        + p_iViewId
                        + " AND LOWER(FORM_NAME) = '"
                        + formname.ToLower()
                        + "'"
                        + " AND DATA_SOURCE_ID = ' "
                        + s_DataSourceId
                        + "'");
                    objCmd.CommandText = sbSql.ToString();
                    objCmd.ExecuteNonQuery();
                }
                else
                {
                    PVDefination objDef = new PVDefination(m_sUserId, m_sPassword, m_sDSNName, s_DataSourceId, m_sConnString, m_iClientId, configKeys, connectionStrings);
                    objDef.UpdatePVByLanguage(formname.ToLower().Substring(0, formname.ToLower().IndexOf(".xml")), p_iViewId, ".xml", true);
                }
            }

        }

        private void HandleAdminTrackingForCloneBaseView(string formname, XmlDocument objXMLFormDoc, XmlDocument objXMLFormDocUX, ref string sAspxPageContent)
        {           
            StringBuilder sbSql = new StringBuilder();
            string sViewXML = "";            
            string viewXML_UX = "";
            sbSql.Append("SELECT VIEW_XML,UX_VIEW_XML,PAGE_CONTENT FROM NET_VIEW_FORMS WHERE VIEW_ID = 0 AND LOWER(FORM_NAME)='");
            sbSql.Append(formname.ToString().ToLower());
            sbSql.Append("' AND DATA_SOURCE_ID = '");
            sbSql.Append(s_DataSourceId);
            sbSql.Append("'");
            using (DbReader objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString()))
            {
                if (objReader != null && objReader.Read())
                {
                    sViewXML = objReader["VIEW_XML"].ToString();
                    viewXML_UX = objReader["UX_VIEW_XML"].ToString();
                    sAspxPageContent = objReader["PAGE_CONTENT"].ToString();
                }
            }
            objXMLFormDoc.LoadXml(sViewXML);
            if (!string.IsNullOrEmpty(viewXML_UX))
            {
                objXMLFormDocUX.LoadXml(viewXML_UX);
            }
            if (objXMLFormDoc.OuterXml == "")
                throw new RMAppException(Globalization.GetString("PVDefination.Save.FormXMLNotFound", m_iClientId) + formname);
        }


        private void HandleNonAdminTrackingForCloneBaseView(string formname, XmlDocument objXMLFormDoc, XmlDocument objXMLFormDocUX, ref string sAspxPageContent)
        {
            StringBuilder sbSql = new StringBuilder();
            string sViewXML = "";            
            string viewXML_UX = "";
            sbSql.Append(string.Concat(
                "SELECT VIEW_XML,UX_VIEW_XML,PAGE_CONTENT FROM NET_VIEW_FORMS WHERE VIEW_ID = -1 AND LOWER(FORM_NAME) ='"
                , formname.ToLower()
                , "' AND DATA_SOURCE_ID='"
                , s_DataSourceId
                , "' "
                , "UNION ALL SELECT VIEW_XML,UX_VIEW_XML,PAGE_CONTENT FROM NET_VIEW_FORMS WHERE DATA_SOURCE_ID = '"
                , s_DataSourceId
                , "' "
                , "AND VIEW_ID = 0 AND LOWER(FORM_NAME) ='"
                , formname.ToLower()
                , "' AND"
                , " FORM_NAME NOT IN "
                , "(SELECT FORM_NAME FROM NET_VIEW_FORMS WHERE VIEW_ID = -1 AND DATA_SOURCE_ID='"
                , s_DataSourceId
                , "')"
            ));

            using (DbReader objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString()))
            {
                if (objReader != null && objReader.Read())
                {
                    sViewXML = objReader["VIEW_XML"].ToString();                    
                    viewXML_UX = objReader["UX_VIEW_XML"].ToString();
                    sAspxPageContent = objReader["PAGE_CONTENT"].ToString();
                }
            }
            objXMLFormDoc.LoadXml(sViewXML);
            if (!string.IsNullOrEmpty(viewXML_UX))
            {
                objXMLFormDocUX.LoadXml(viewXML_UX);
            }
            if (objXMLFormDoc.OuterXml == "")
                throw new RMAppException(Globalization.GetString("PVDefination.Save.FormXMLNotFound", m_iClientId) + formname);
        }

        /// <summary>
        /// Retrievs the Form list from xml file and ADM form list by calling ADM component
        /// </summary>
        /// <returns>XML Doc containing all forms listing</returns>
        private XmlDocument GetFormList()
        {
            string sFileName = "";
            XmlDocument objXMLDocFormList = null;
            XmlElement objSelectElement = null;
            XmlElement objRowTxt = null;
            DbReader objReader = null;           
            ArrayList arrAdm = null;
            string[] retItem = new string[3];
            try
            {
                objXMLDocFormList = new XmlDocument();

                sFileName = PV_XMLFILEPATH + @"\" + PV_FORMLISTFILE;
                if (sFileName != "")
                {
                    if (System.IO.File.Exists(sFileName))
                        objXMLDocFormList.LoadXml(UTILITY.GetXMLFromFile(sFileName));
                    else
                        throw new RMAppException(Globalization.GetString("PVDefination.GetFormList.FormListNotFound", m_iClientId));
                }
                else
                    throw new RMAppException(Globalization.GetString("PVDefination.GetFormList.FormListNotFound", m_iClientId));

                objSelectElement = (XmlElement)objXMLDocFormList.SelectSingleNode("//forms");
                UserLogin objUserLogin = new UserLogin(m_sUserId, m_sDSNName, m_iClientId, configKeys, connectionStrings);
                using (LocalCache objCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings))
                arrAdm = UTILITY.TableUserNames(m_sConnString, objUserLogin, objCache);

                foreach (string[] arrItem in arrAdm)
                {
                    objRowTxt = objXMLDocFormList.CreateElement("form");
                    objRowTxt.SetAttribute("name", arrItem[1]);
                    objRowTxt.SetAttribute("file", "admintracking" + "%" + arrItem[0] + ".xml");
                    objRowTxt.SetAttribute("toplevel", "1");
                    objSelectElement.AppendChild((XmlNode)objRowTxt);
                }

                return objXMLDocFormList;
            }
            finally
            {
                if (objReader != null)
                {
                    objReader.Dispose();
                }
                objXMLDocFormList = null;
                objSelectElement = null;
                objRowTxt = null;
            }
        }
        /// <summary>
        /// Gets the ux views form list.
        /// </summary>
        /// <returns></returns>
        private List<string> GetUxViewsFormList()
        {
            List<string> uxViews = new List<string>();
            string uxViewFiles = "uxformlist.xml";
            XmlNodeList objNode = null;
            string sElement = string.Empty;
            XmlDocument doc = new XmlDocument();
            List<string> lstUXFiles = new List<string>();
            if (File.Exists(PV_XMLFILEPATH + "\\" + uxViewFiles))
            {
                doc.Load(PV_XMLFILEPATH + "\\" + uxViewFiles);
                if (doc.SelectNodes("//forms//form") != null)
                {
                    objNode = doc.SelectNodes("//forms//form");
                }

                foreach (XmlNode objXMLNode in objNode)
                {
                    sElement = objXMLNode.Attributes["name"].Value.ToString();
                    uxViews.Add(sElement);
                }
            }

            return uxViews;
        }


        /// <summary>
        /// Retrieves data to load on to the screen
        /// </summary>
        /// <param name="p_objXMLDocument">XML Document containing the View Id to be deleted</param>
        /// <returns>boolean for success/failure</returns>
        public bool Delete(XmlDocument p_objXMLDocument)
        {
            StringBuilder sbSql = null;
            int iViewId = 0;

            try
            {
                sbSql = new StringBuilder();

                iViewId = Conversion.ConvertStrToInteger(p_objXMLDocument.SelectSingleNode("//PVList/RowId").InnerText);
                if (iViewId != 0)
                {
                    using (DbConnection objDbConnection = DbFactory.GetDbConnection(m_netViewFormsConnString))
                    {
                        objDbConnection.Open();

                        sbSql.Append("DELETE FROM NET_VIEWS WHERE VIEW_ID=" + iViewId + " AND DATA_SOURCE_ID = '" + s_DataSourceId + "'");
                        objDbConnection.ExecuteNonQuery(sbSql.ToString());

                        sbSql.Remove(0, sbSql.Length);
                        sbSql.Append("DELETE FROM NET_VIEW_FORMS WHERE VIEW_ID=" + iViewId + " AND DATA_SOURCE_ID = '" + s_DataSourceId + "'");
                        objDbConnection.ExecuteNonQuery(sbSql.ToString());

                        sbSql.Remove(0, sbSql.Length);
                        sbSql.Append("DELETE FROM NET_VIEWS_MEMBERS WHERE VIEW_ID=" + iViewId + " AND DATA_SOURCE_ID = '" + s_DataSourceId + "'");
                        objDbConnection.ExecuteNonQuery(sbSql.ToString());
                    }

                }
                else
                    return false;

                return true;
            }
            catch (RMAppException)
            {
                throw ;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PVCreate.Delete.Error", m_iClientId), p_objEx); 
            }
        }

        /// <summary>
        /// Retrieves data to load on to the screen
        /// </summary>
        /// <param name="p_objXMLDocument">XML Document containing the View Id to be cloned</param>
        /// <returns>boolean for success/failure</returns>
        public bool Clone(XmlDocument p_objXMLDocument)
        {
            DbConnection objDbConnection=null;
            StringBuilder sbSql;
            int iViewId = 0;
            int iNewViewId = 0;
            string sViewName = "";           
            string viewXMLUX = string.Empty;
                               
            try
            {
                sbSql = new StringBuilder();                
                iViewId = Conversion.ConvertStrToInteger(p_objXMLDocument.SelectSingleNode("//PVList/RowId").InnerText);
                sViewName = p_objXMLDocument.SelectSingleNode("//PVList/PVName").InnerText;
               
                if (sViewName.Trim() == "")
                    sViewName = "Copy of View " + iViewId;
                else
                    sViewName = "Copy of " + sViewName;
                objDbConnection = DbFactory.GetDbConnection(m_netViewFormsConnString);
                objDbConnection.Open();
                if (iViewId != 0)
                {
                    iNewViewId = Claims.Common.Utilities.GetNextUID(m_sConnString, "NET_VIEWS", m_iClientId);

                    InsertNewtViewForms(iNewViewId,sViewName,iViewId);
                    CloneView(iViewId, s_DataSourceId, iNewViewId, objDbConnection);
                                        
                    sbSql.Clear();
                    sbSql.Append("INSERT INTO NET_VIEWS_MEMBERS(VIEW_ID, MEMBER_ID, ISGROUP, DATA_SOURCE_ID) SELECT ");
                    sbSql.Append(iNewViewId + ",MEMBER_ID,ISGROUP, DATA_SOURCE_ID FROM NET_VIEWS_MEMBERS WHERE VIEW_ID="
                        + iViewId
                        + " AND DATA_SOURCE_ID = ' "
                        + s_DataSourceId
                        + "'");
                    objDbConnection.ExecuteNonQuery(sbSql.ToString());
                    objDbConnection.Close();
                }
                else
                    return false;

                return true;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PVCreate.Clone.Error", m_iClientId), p_objEx); 
            }
            finally
            {
                if (objDbConnection != null)
                {
                    objDbConnection.Dispose();
                }                
                sbSql = null;               
            }
        }

        private void InsertNewtViewForms(int iNewViewId, string sViewName, int iViewId)
        {
            StringBuilder sbSql = new StringBuilder();
            sbSql.Append("INSERT INTO NET_VIEWS(VIEW_ID,VIEW_NAME,VIEW_DESC,HOME_PAGE, DATA_SOURCE_ID) SELECT ");
            sbSql.Append(iNewViewId + "," + Claims.Common.Utilities.FormatSqlFieldValue(sViewName) + ",VIEW_DESC,HOME_PAGE, DATA_SOURCE_ID FROM NET_VIEWS ");
            sbSql.Append("WHERE NET_VIEWS.VIEW_ID=" + iViewId + " AND DATA_SOURCE_ID = ' " + s_DataSourceId + "'");            
            DbFactory.ExecuteNonQuery(m_netViewFormsConnString, sbSql.ToString());

            sbSql.Clear();
            sbSql.Append("INSERT INTO NET_VIEW_FORMS(VIEW_ID,FORM_NAME,TOPLEVEL,CAPTION,DATA_SOURCE_ID) SELECT ");
            sbSql.Append(iNewViewId + ",FORM_NAME, TOPLEVEL,CAPTION,DATA_SOURCE_ID FROM NET_VIEW_FORMS WHERE VIEW_ID=" + iViewId + " AND DATA_SOURCE_ID = ' " + s_DataSourceId + "'");            
            DbFactory.ExecuteNonQuery(m_netViewFormsConnString, sbSql.ToString());
        }

        private void CloneView(int iViewId, string s_DataSourceId, int iNewViewId, DbConnection objDbConnection)
        {
            StringBuilder sbSql = new StringBuilder();
            string sViewXML = "";
            string viewXMLUX = string.Empty;            
            XmlDocument objXmlUX = new XmlDocument();             
            XmlDocument objXml = new XmlDocument();
            sbSql.Append("SELECT FORM_NAME, VIEW_XML, UX_VIEW_XML, PAGE_CONTENT FROM NET_VIEW_FORMS WHERE VIEW_ID=" + iViewId + " AND DATA_SOURCE_ID = ' " + s_DataSourceId + "'");
            using (DbReader objDbReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString()))
            {
                while (objDbReader.Read())
                {
                    sViewXML = objDbReader["VIEW_XML"].ToString();
                    viewXMLUX = objDbReader["UX_VIEW_XML"].ToString();
                    objXml.LoadXml(sViewXML);
                    if (!string.IsNullOrEmpty(viewXMLUX))
                    {
                        objXmlUX.LoadXml(viewXMLUX);
                    }
                    XmlNode objNod = GetBodyNode(objXml, iNewViewId);
                    XmlNode objNodUX = objXmlUX.SelectSingleNode("//form");                   
                    if (objNodUX != null)
                        ((XmlElement)objNodUX).SetAttribute("viewid", iNewViewId.ToString());

                    UpdateNewViews(objDbReader,objXml,objXmlUX,iNewViewId,s_DataSourceId, objDbConnection);
                }
            }

        }

        private void UpdateNewViews(DbReader objDbReader, XmlDocument objXml,  XmlDocument objXmlUX, int iNewViewId, string s_DataSourceId, DbConnection objDbConnection)
        {            
            DbCommand  objCmd = objDbConnection.CreateCommand();
            DbParameter objParam = objCmd.CreateParameter();
            DbParameter objParamAspx = objCmd.CreateParameter();
            DbParameter objParamUX = objCmd.CreateParameter();
            objParam.Direction = ParameterDirection.Input;
            objParamAspx.Direction = ParameterDirection.Input;
            objParamUX.Direction = ParameterDirection.Input;
            objParam.Value = objXml.OuterXml;
            objParamAspx.Value = objDbReader["PAGE_CONTENT"].ToString();
            objParamUX.Value = objXmlUX.OuterXml;
            objParam.ParameterName = "XML";
            objParamAspx.ParameterName = "ASPX";
            objParamUX.ParameterName = "UX_XML";
            objParam.SourceColumn = "VIEW_XML";
            objParamAspx.SourceColumn = "PAGE_CONTENT";
            objParamUX.SourceColumn = "UX_VIEW_XML";
            objCmd.Parameters.Add(objParam);
            objCmd.Parameters.Add(objParamUX);
            objCmd.Parameters.Add(objParamAspx);
            string sSql = "UPDATE NET_VIEW_FORMS SET VIEW_XML= ~XML~,UX_VIEW_XML=~UX_XML~,PAGE_CONTENT=~ASPX~,PAGE_NAME = '"
                + objDbReader["FORM_NAME"].ToString().Replace("xml", "aspx").Replace("|", "").ToLower()
                + "',LAST_UPDATED = '"
                + System.DateTime.Now.ToString("yyyyMMddHHmmss")
                + "' WHERE VIEW_ID="
                + iNewViewId
                + " AND FORM_NAME='"
                + objDbReader["FORM_NAME"].ToString()
                + "'"
                + " AND DATA_SOURCE_ID = ' "
                + s_DataSourceId
                + "'";
            objCmd.CommandText = sSql;
            objCmd.ExecuteNonQuery();
        }


        /// <summary>
        /// Inserts the default views with the newly created view. These are the views which cannot be edited 
        /// using powerviews. So they need to be inserted by default when the view is created first time.
        /// </summary>
        private void InsertDefaultViews(int p_iView)
        {
            StringBuilder sViewAspx = new StringBuilder("");
            XmlNode objNod = null;
            DataSet objDs = null;            
            DbCommand objCmd = null;
            DbParameter objParam = null;
            DbParameter objParamAspx = null;
            DbParameter objParamUX = null;            
            XmlDocument objView = new XmlDocument();
            XmlDocument objTempXmlDoc = new XmlDocument();
            XmlDocument objViewUX = new XmlDocument();
            string formName = string.Empty;
            XsltArgumentList xslArg = new XsltArgumentList();            
            
            try
            {
                
                objDs = DbFactory.GetDataSet(m_netViewFormsConnString, GetSQLforSelectNetViewForms(s_DataSourceId), m_iClientId);
                using (DbConnection objCon = DbFactory.GetDbConnection(m_netViewFormsConnString))
                {
                    objCon.Open();
                    List<string> uxViews = GetUxViewsFormList();
                    foreach (DataRow oRow in objDs.Tables[0].Rows)
                    {
                        if (IsPvForm(Conversion.ConvertObjToStr(oRow["FORM_NAME"]), m_sConnString, m_iClientId, configKeys) != true)
                        {
                            objView.LoadXml(Conversion.ConvertObjToStr(oRow["VIEW_XML"]));
                            objNod = GetBodyNode(objView, p_iView);

                            objCmd = objCon.CreateCommand();
                            objParam = objCmd.CreateParameter();
                            objParamAspx = objCmd.CreateParameter();
                            objParam.Direction = ParameterDirection.Input;
                            objParamAspx.Direction = ParameterDirection.Input;
                            objParam.Value = objView.OuterXml;
                            objParamAspx.Value = Conversion.ConvertObjToStr(oRow["PAGE_CONTENT"]);
                            objParam.ParameterName = "XML";
                            objParamAspx.ParameterName = "ASPX";
                            objParam.SourceColumn = "VIEW_XML";
                            objParamAspx.SourceColumn = "PAGE_CONTENT";
                            objParamUX = objCmd.CreateParameter();
                            objParamUX.Direction = ParameterDirection.Input;
                            objParamUX.Value = objViewUX.OuterXml;
                            objParamUX.ParameterName = "UX_XML";
                            objParamUX.SourceColumn = "UX_VIEW_XML";
                            objCmd.Parameters.Add(objParam);
                            objCmd.Parameters.Add(objParamUX);
                            objCmd.Parameters.Add(objParamAspx);
                            AddSuppDefinition(objView, objViewUX, objTempXmlDoc, oRow, objParam, objParamUX);
                            objCmd.CommandText = GetSQLForNetViewForms(oRow, p_iView, s_DataSourceId);
                            objCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            finally
            {
                if (objDs != null)
                    objDs.Dispose();

                objCmd = null;
                objParam = null;
                objView = null;
                objTempXmlDoc = null;
            }
        }

        private XmlNode GetBodyNode(XmlDocument objView, int p_iView)
        {
            XmlNode objNod = objView.SelectSingleNode("//form");
            if (objNod == null)
            {
                XmlNamespaceManager nsNamespace = new XmlNamespaceManager(objView.NameTable);
                nsNamespace.AddNamespace("xhtml", XHTML_NAMESPACE);
                objNod = objView.SelectSingleNode("//xhtml:body", nsNamespace);
            }
            if (objNod != null)
                ((XmlElement)objNod).SetAttribute("viewid", p_iView.ToString());
            return objNod;
        }

        private string GetSQLforSelectNetViewForms(string s_DataSourceId)
        {
            StringBuilder sbSql = new StringBuilder();
            sbSql.Append("SELECT * FROM NET_VIEW_FORMS WHERE VIEW_ID = -1 AND DATA_SOURCE_ID='");
            sbSql.Append(s_DataSourceId);
            sbSql.Append("' UNION ALL SELECT * FROM NET_VIEW_FORMS WHERE DATA_SOURCE_ID = '");
            sbSql.Append(s_DataSourceId);
            sbSql.Append("' AND VIEW_ID = 0 AND FORM_NAME NOT IN (SELECT FORM_NAME FROM NET_VIEW_FORMS WHERE VIEW_ID = -1 AND DATA_SOURCE_ID='");
            sbSql.Append(s_DataSourceId);
            sbSql.Append("')");
            return sbSql.ToString();
        }

        private void AddSuppDefinition(XmlDocument objView, XmlDocument objViewUX, XmlDocument objTempXmlDoc, DataRow oRow, DbParameter objParam , DbParameter objParamUX)
        {
            Constants constants = new Constants();
            if (!(objView.OuterXml.Contains("stylesheet")))
            {
                objTempXmlDoc.LoadXml(objView.OuterXml);
                UTILITY.AddSuppDefinition(m_sUserId, m_sPassword, m_sConnString, m_sDSNName, objTempXmlDoc, m_iClientId, configKeys);
                objParam.Value = objTempXmlDoc.OuterXml;

                string formName = Convert.ToString(oRow["FORM_NAME"]);
                if (formName != "personinvolvedlist.xml")
                {
                    XsltArgumentList xslArg = new XsltArgumentList();
                    StringWriter sw = new StringWriter();

                    if (constants.UxViews.Contains(formName))
                    {
                        objViewUX.LoadXml(Conversion.ConvertObjToStr(oRow["UX_VIEW_XML"]));
                        objTempXmlDoc.LoadXml(objViewUX.OuterXml);
                        UTILITY.AddSuppDefinition(m_sUserId, m_sPassword, m_sConnString, m_sDSNName, objTempXmlDoc, m_iClientId, configKeys);
                    }

                    UXXsltTransform.Transform(objTempXmlDoc, xslArg, sw);
                    objViewUX.LoadXml(sw.ToString());
                    objParamUX.Value = objViewUX.OuterXml;
                }
            }
        }

        private string GetSQLForNetViewForms(DataRow oRow, int p_iView, string s_DataSourceId)
        {
            StringBuilder sbSql = new StringBuilder();
            sbSql.Append("INSERT INTO NET_VIEW_FORMS(VIEW_ID,FORM_NAME,TOPLEVEL,CAPTION,VIEW_XML,UX_VIEW_XML,PAGE_CONTENT,PAGE_NAME,LAST_UPDATED,DATA_SOURCE_ID) VALUES (");
            sbSql.Append(p_iView);
            sbSql.Append(",");
            sbSql.Append(Conversion.ConvertObjToStr(oRow["FORM_NAME"]));
            sbSql.Append(",");
            sbSql.Append(Conversion.ConvertObjToStr(oRow["TOPLEVEL"]));
            sbSql.Append(",");
            sbSql.Append(Conversion.ConvertObjToStr(oRow["CAPTION"]));
            sbSql.Append(",");
            sbSql.Append("~XML~,~UX_XML~,~ASPX~,'");
            sbSql.Append(Conversion.ConvertObjToStr(oRow["FORM_NAME"]).Replace("xml", "aspx"));
            sbSql.Append(",");
            sbSql.Append(System.DateTime.Now.ToString("yyyyMMddHHmmss"));
            sbSql.Append(",");
            sbSql.Append(s_DataSourceId);
            sbSql.Append("')");
            return sbSql.ToString();
        }
        internal static bool IsPvForm(string p_sForm, string p_sConnString, int p_iClientId, IConfiguration appConfigKeys)
        {
            bool bPvForm = false;
            if (m_objXMLDocFormList == null || m_objXMLDocFormList.InnerXml == "")
            {
                string sFileName = "";
                m_objXMLDocFormList = new XmlDocument();

                string sFormListFile = UTILITY.GetConfigUtilitySettings(p_sConnString, p_iClientId, appConfigKeys)["PV_FormListFile"];
                sFileName = PV_XMLFILEPATH + @"\" + sFormListFile;
                if (sFileName != "")
                {
                    if (System.IO.File.Exists(sFileName))
                        m_objXMLDocFormList.Load(sFileName);
                    else
                        throw new RMAppException(Globalization.GetString("PVDefination.GetFormList.FormListNotFound", p_iClientId));
                }
                else
                    throw new RMAppException(Globalization.GetString("PVDefination.GetFormList.FormListNotFound", p_iClientId));
            }

            if (m_objXMLDocFormList.SelectSingleNode("//form[@file='" + p_sForm + "']") != null || p_sForm.IndexOf("admintracking") >= 0)
                bPvForm = true;

            return bPvForm;
        }

        internal string DefViewLst()
        {
            DbConnection objCon = null;
            DataSet objDs = null;
            try
            {
                StringBuilder m_sDefVwLst = new StringBuilder();
                if (m_sDefVwLst.Length == 0)
                {
                    objCon = DbFactory.GetDbConnection(m_netViewFormsConnString);
                    objCon.Open();

                    objDs = DbFactory.GetDataSet(m_netViewFormsConnString
                        , string.Concat("SELECT FORM_NAME FROM NET_VIEW_FORMS  WHERE VIEW_ID=0"
                            , " AND DATA_SOURCE_ID = ' "
                            , s_DataSourceId
                            , "'"), m_iClientId);
                    foreach (DataRow oRow in objDs.Tables[0].Rows)
                    {
                        if (!IsPvForm(Conversion.ConvertObjToStr(oRow["FORM_NAME"]), m_sConnString, m_iClientId, configKeys))
                        {
                            if (m_sDefVwLst.Length != 0)
                                m_sDefVwLst.Append(",");
                            m_sDefVwLst.Append( "'" + Conversion.ConvertObjToStr(oRow["FORM_NAME"]) + "'");
                        }
                    }
                }
                return Conversion.ConvertObjToStr(m_sDefVwLst);
            }

            finally
            {
                if (objCon != null)
                {
                    objCon.Dispose();
                }
                if (objDs != null)
                {
                    objDs.Dispose();
                }
            }
        }

        /// <summary>
        /// Transforms the view.
        /// </summary>
        /// <param name="viewXml">The view XML.</param>
        /// <returns></returns>
        private string TransformView(string viewXml)
        {
            string transformedView = string.Empty;
            XsltArgumentList xslArg = new XsltArgumentList();
            StringWriter sw = new StringWriter();
            XElement element = new XElement("form");
            XElement group = XElement.Parse(viewXml);
            element.Add(group);

            UXXsltTransform.Transform(element.CreateReader(), xslArg, sw);
            group = XElement.Parse(sw.ToString());
            if (!object.ReferenceEquals(group, null) && !object.ReferenceEquals(group.Descendants("group"), null) && group.Descendants("group").Count() > 0)
            {
                transformedView = group.Descendants("group").FirstOrDefault().ToString();
            }

            return transformedView;
        }

        #endregion
    }
}
