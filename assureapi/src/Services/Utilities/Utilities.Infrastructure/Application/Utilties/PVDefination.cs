using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Security;
using System;
using Microsoft.Extensions.Configuration;
using System.Collections;
using System.Data;
using System.Text;
using System.Xml;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   This class is responsible for Creating, saving the View Definations
    /// </summary>
    public class PVDefination
	{
		#region "Constants"

        private static string PV_XMLFILEPATH = string.Empty;
        private static string PV_FORMLISTFILE = "";//rkaur27
        
		
        private const string C_INDENT = "___";

		#endregion

		#region Private variables
        private string m_netViewFormsConnString = "";
        private string s_DataSourceId = "";
		private string m_sConnString = "";
		private string m_sUserId="";
		private string m_sPassword="";
		private string m_sDSNName="";
		private string m_sDSNId="";
		private string m_sSecurityDSN="";
        private int m_iClientId = 0; 

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;
        #endregion

        #region Constructor
        /// <summary>
        /// Constructor, initializes the variables to the default value
        /// </summary>
        /// <param name="p_sUserId">User ID</param>
        /// <param name="p_sPassword">Password</param>
        /// <param name="p_sDSNName">DSN Name</param>
        /// <param name="p_sDSNId">DSN Id</param>
        /// <param name="p_sConnString">Connection String</param>
        public PVDefination(string p_sUserId, string p_sPassword, string p_sDSNName, string p_sDSNId, string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			m_sDSNName = p_sDSNName;
			m_sUserId = p_sUserId;
			m_sPassword = p_sPassword;
			m_sConnString = p_sConnString;
			m_sDSNId = p_sDSNId;
            s_DataSourceId = p_sDSNId;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            m_sSecurityDSN = ConnectionStringKeys.RMXSecurity; 
            m_netViewFormsConnString = ConnectionStringKeys.ViewDataSource; 
            PV_FORMLISTFILE = UTILITY.GetConfigUtilitySettings(m_sConnString, m_iClientId, configJson)["PV_FormListFile"];
            PV_XMLFILEPATH = UTILITY.GetAppFilesDirectory("PV", configJson);
        }
        #endregion

        /// <summary>
        /// Get View name
        /// </summary>
        /// <param name="iViewId">View Id</param>
        /// <returns>View name</returns>
        private string GetViewName(int iViewId)
        {
            StringBuilder sbSql = new StringBuilder();
            string sViewName = string.Empty;
            sbSql.Append(string.Concat("SELECT VIEW_NAME FROM NET_VIEWS WHERE VIEW_ID="
                   , iViewId
                   , " AND DATA_SOURCE_ID = '"
                   , s_DataSourceId
                   , "'"));
            using (DbReader objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString()))
            {
                if (objReader.Read())
                    sViewName = objReader["VIEW_NAME"].ToString();
            }
            return sViewName;
        }
        /// <summary>
        /// Set Available Forms Nodes Value
        /// </summary>
        private void SetAvailFormsNodesValue(XmlDocument objXMLDocFormList , XmlDocument p_objXMLDocument, Hashtable objHashForms)
        {
            XmlElement objRowTxt = null;
            XmlElement objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//AvailForms");
            foreach (XmlElement objADmTEle in objXMLDocFormList.SelectSingleNode("//forms").ChildNodes)
            {
                if (objADmTEle.Name == "groupstart")
                {
                    objRowTxt = p_objXMLDocument.CreateElement("AvailFormsoption");
                    objRowTxt.SetAttribute("value", "1");
                    objRowTxt.InnerText = objADmTEle.GetAttribute("name");
                }
                else if (objADmTEle.Name == "form")
                {
                    objRowTxt = p_objXMLDocument.CreateElement("AvailFormsoption");
                    objRowTxt.SetAttribute("value", objADmTEle.GetAttribute("file"));
                    objRowTxt.InnerText = (objADmTEle.GetAttribute("toplevel") == "1" ? "*" : C_INDENT) + objADmTEle.GetAttribute("name");
                    objHashForms.Add(objADmTEle.GetAttribute("file"), objRowTxt.InnerText);
                }
                objSelectElement.AppendChild((XmlNode)objRowTxt);
            }
        }
        /// <summary>
        /// Set UserList Nodes Value
        /// </summary>
        private void SetUserListNodesValue( XmlDocument p_objXMLDocument, Hashtable objHashUsers, int iViewId)
        {
            XmlElement objSelectElement = null;
            XmlElement objRowTxt = null;
            StringBuilder sbSql = new StringBuilder();
            objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//UserList"); 
               
                sbSql.Append(string.Concat("SELECT * FROM NET_VIEWS_MEMBERS WHERE NET_VIEWS_MEMBERS.VIEW_ID=" 
                    , iViewId 
                    , " AND DATA_SOURCE_ID = '" 
                    , s_DataSourceId 
                    , "'"));
                using (DbReader objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString()))
                {
                    while (objReader.Read())
                    {
                        objRowTxt = p_objXMLDocument.CreateElement("UserListoption");

                        if (objReader["ISGROUP"].ToString().Trim() != "0")
                        {
                            objRowTxt.SetAttribute("value", "g" + objReader["MEMBER_ID"].ToString());
                            objRowTxt.InnerText = objHashUsers.ContainsKey("g" + objReader["MEMBER_ID"].ToString()) ? objHashUsers["g" + objReader["MEMBER_ID"].ToString()].ToString() : "";
                        }
                        else
                        {
                            objRowTxt.SetAttribute("value", "u" + objReader["MEMBER_ID"].ToString());
                            objRowTxt.InnerText = objHashUsers.ContainsKey("u" + objReader["MEMBER_ID"].ToString()) ? objHashUsers["u" + objReader["MEMBER_ID"].ToString()].ToString() : "";
                           
                        }
                        if (objRowTxt.InnerText != string.Empty && objRowTxt.GetAttribute("value") != string.Empty)
                        {
                            objSelectElement.AppendChild((XmlNode)objRowTxt);
                        }
                    }
                }
        }

        /// <summary>
        /// Set Available User Nodes Value
        /// </summary>
        private void SetAvailUserNodesValues(XmlDocument p_objXMLDocument, Hashtable objHashUsers)
        {
            XmlElement objSelectElement = null;
            XmlElement objRowTxt = null;
            StringBuilder sbSql = new StringBuilder();
            objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//AvialUser");
            sbSql.Append("SELECT * FROM USER_GROUPS ORDER BY GROUP_NAME");
            using (DbReader objReader = DbFactory.GetDbReader(m_sConnString, sbSql.ToString()))
            {
                while (objReader.Read())
                {
                    objRowTxt = p_objXMLDocument.CreateElement("AvialUseroption");
                    objRowTxt.SetAttribute("value", "g" + objReader["GROUP_ID"].ToString());
                    objRowTxt.InnerText = "*" + objReader["GROUP_NAME"].ToString();
                    objSelectElement.AppendChild((XmlNode)objRowTxt);
                    objHashUsers.Add("g" + objReader["GROUP_ID"].ToString(), objReader["GROUP_NAME"].ToString());
                }
            }
            sbSql.Length = 0;
            sbSql.Append("SELECT USER_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME,");
            sbSql.Append("USER_DETAILS_TABLE.LOGIN_NAME FROM USER_TABLE,USER_DETAILS_TABLE ");
            sbSql.Append(" WHERE USER_TABLE.USER_ID=USER_DETAILS_TABLE.USER_ID AND USER_DETAILS_TABLE.DSNID=");
            sbSql.Append(m_sDSNId + " ORDER BY USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME");
            using (DbReader objReader = DbFactory.GetDbReader(m_sSecurityDSN, sbSql.ToString()))
            {
                while (objReader.Read())
                {
                    objRowTxt = p_objXMLDocument.CreateElement("AvialUseroption");
                    objRowTxt.SetAttribute("value", "u" + objReader["USER_ID"].ToString());
                    objRowTxt.InnerText = ((string)(objReader["FIRST_NAME"].ToString()
                        + " "
                        + objReader["LAST_NAME"].ToString())).Trim()
                        + " ("
                        + objReader["LOGIN_NAME"].ToString()
                        + ")";
                    objSelectElement.AppendChild((XmlNode)objRowTxt);
                    objHashUsers.Add("u" + objReader["USER_ID"].ToString(), objRowTxt.InnerText);
                }
            }
        }
        /// <summary>
        /// Set FormList Nodes Value
        /// </summary>
        private void SetFormListNodesValues(XmlDocument p_objXMLDocument, int iViewId , Hashtable objHashForms)
        {
           XmlElement objRowTxt = null;
           XmlElement objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//FormList");
            StringBuilder sbSql = new StringBuilder();
            sbSql.Append(string.Concat("SELECT FORM_NAME FROM NET_VIEW_FORMS WHERE VIEW_ID="
                , iViewId
                , " AND DATA_SOURCE_ID = '"
                , s_DataSourceId
                , "'"));
            using (DbReader objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString()))
            {

                while (objReader.Read())
                {
                    if (PVCreate.IsPvForm(objReader["FORM_NAME"].ToString(), m_sConnString, m_iClientId, configKeys) || objReader["FORM_NAME"].ToString().IndexOf("admintracking|") >= 0)
                    {
                        objRowTxt = p_objXMLDocument.CreateElement("FormListoption");
                        objRowTxt.SetAttribute("value", objReader["FORM_NAME"].ToString().Replace("|", "%"));
                        if (objHashForms.ContainsKey(objReader["FORM_NAME"].ToString().Replace("|", "%")))
                            objRowTxt.InnerText = objHashForms[objReader["FORM_NAME"].ToString().Replace("|", "%")].ToString();
                        else
                            continue;
                        objSelectElement.AppendChild((XmlNode)objRowTxt);
                    }
                }
            }
        }

        /// <summary>
        /// Retrieves data to load on to the screen
        /// </summary>
        /// <param name="p_objXMLDocument">Blank XML structure for the View UI</param>
        /// <returns>XmlDocument containing data to be shown on screen</returns>
        public XmlDocument Get(XmlDocument p_objXMLDocument)
		{
			XmlDocument objXMLDocFormList = null;
			int iViewId = 0;
			string sViewName = "";
			Hashtable objHashForms = null;
			Hashtable objHashUsers = null;
            Claims.Settings.SysSettings objSysSettings = null; 
            objSysSettings = new Claims.Settings.SysSettings(m_sConnString, m_iClientId, configKeys, connectionStrings);
			try
			{
				objHashForms = new Hashtable();
				objHashUsers = new Hashtable();

				iViewId = Conversion.ConvertStrToInteger(p_objXMLDocument.SelectSingleNode("//PVList/RowId").InnerText);

				if(iViewId == 0)
					throw new RMAppException(Globalization.GetString("PVDefination.ViewNotFound.Error", m_iClientId));

                sViewName = GetViewName(iViewId);

                ((XmlElement)p_objXMLDocument.SelectSingleNode("//ViewName")).InnerText = "View definition for: " + sViewName;

				objXMLDocFormList = GetFormList();
                if (objSysSettings.UseEntityRole)
                {
                    XmlNode RemNode = objXMLDocFormList.SelectSingleNode("forms/form[@file='people.xml']");
                    RemNode.ParentNode.RemoveChild(RemNode);

                }

                SetAvailFormsNodesValue(objXMLDocFormList, p_objXMLDocument, objHashForms);

                SetAvailUserNodesValues(p_objXMLDocument, objHashUsers);

                SetFormListNodesValues(p_objXMLDocument, iViewId, objHashForms);

                SetUserListNodesValue(p_objXMLDocument, objHashUsers, iViewId);


                return p_objXMLDocument;
			}
			catch(RMAppException )
			{
				throw ;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("PVDefinition.Get.Error", m_iClientId),p_objEx); 
			}
			finally
			{
				objXMLDocFormList = null;
				if(objHashForms != null)
				{
					objHashForms.Clear();
					objHashForms = null;
				}
				if(objHashUsers != null)
				{
					objHashUsers.Clear();
					objHashUsers = null;
				}
			}
		}

        private string updateForms(string[] arrForms , int iViewId , string[] arrCaptions , XmlDocument objXMLDocFormList)
        {
            string sViewXML = "";
            StringBuilder sbSql = new StringBuilder();
            string sAspxPageContent = "";

            for (int i = 0; i < arrForms.Length; i++)
            {
                if (arrForms[i].ToString().Trim() != "")
                {
                    bool bFlag = true;
                    #region 
                    if (arrForms[i].ToString().Replace("%", "|").Substring(0, 5) == "admin")
                    {
                        sbSql.Append(string.Concat("SELECT VIEW_XML,PAGE_CONTENT FROM NET_VIEW_FORMS WHERE VIEW_ID = "
                            , iViewId
                            , " AND FORM_NAME = '"
                            , arrForms[i].ToString().Replace("%", "|")
                            , "'"
                            , " AND DATA_SOURCE_ID = '"
                            , s_DataSourceId
                            , "'"));

                        using (DbReader objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString()))
                        {
                            if (objReader.Read())
                            {
                                sViewXML = objReader["VIEW_XML"].ToString();
                                sAspxPageContent = objReader["PAGE_CONTENT"].ToString();
                                if (sViewXML != "")
                                    bFlag = false;
                            }
                        }

                    }
                    UpdateNetViewForms(bFlag, arrCaptions[i], objXMLDocFormList, arrForms[i], iViewId);
                }
            }

            return sAspxPageContent;
        }
         
        private void UpdateNetViewForms(bool bFlag, string arrCaptions , XmlDocument objXMLDocFormList , string arrForms , int iViewId) 
        {
            StringBuilder sbSql = new StringBuilder();
            if (bFlag == true)
            {
                #endregion

                arrCaptions = arrCaptions.ToString().Replace("'", "''");
                XmlElement objXMLFormEle = (XmlElement)objXMLDocFormList.SelectSingleNode("//form[@file='" + arrForms + "']");
                if (objXMLFormEle == null)
                    throw new RMAppException(Globalization.GetString("PVDefination.Save.FormNotFound", m_iClientId) + arrForms);
                using (DbConnection objDbConnection = DbFactory.GetDbConnection(m_netViewFormsConnString))
                {
                    objDbConnection.Open();
                    sbSql.Append(string.Concat("DELETE FROM NET_VIEW_FORMS WHERE VIEW_ID ="
                    , iViewId
                    , " AND DATA_SOURCE_ID = "
                    , s_DataSourceId
                    , " AND FORM_NAME = '"
                    , arrForms.Replace("%", "|")
                    , "'"));

                    objDbConnection.ExecuteNonQuery(sbSql.ToString());

                    sbSql.Length = 0;
                    sbSql.Append("INSERT INTO NET_VIEW_FORMS(VIEW_ID,FORM_NAME,TOPLEVEL,CAPTION,DATA_SOURCE_ID) VALUES(");
                    sbSql.Append(string.Concat(iViewId + ",'"
                        , arrForms.Replace("%", "|")
                        , "',"
                        , objXMLFormEle.GetAttribute("toplevel")));
                    sbSql.Append(string.Concat(",'"
                        , arrCaptions
                        , "','"
                        , s_DataSourceId
                        , "')"));
                    objDbConnection.ExecuteNonQuery(sbSql.ToString());
                }
            }

        }


        private void UpdateXmlViewIdIsZero(XmlDocument objXMLFormDoc, XmlDocument objXMLFormDocUX, string sExt, string sSelectedForms , string viewXML_UX , ref string sAspxPageContent)
        {
            StringBuilder sbSql = new StringBuilder();
            string sViewXML = string.Empty;


            sbSql.Append(String.Format("SELECT VIEW_XML,UX_VIEW_XML,PAGE_CONTENT FROM NET_VIEW_FORMS WHERE VIEW_ID = {0} AND LOWER(FORM_NAME)='"
                + (sSelectedForms + sExt).ToLower()
                + "'"
                + " AND DATA_SOURCE_ID = '"
                + s_DataSourceId
                + "'", 0));


            using (DbReader objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString()))
            {
                if (objReader.Read())
                {
                    sViewXML = objReader["VIEW_XML"].ToString();
                    sAspxPageContent = objReader["PAGE_CONTENT"].ToString();
                    if (!string.IsNullOrEmpty(objReader["UX_VIEW_XML"].ToString()))
                    {
                        viewXML_UX = objReader["UX_VIEW_XML"].ToString();
                    }
                }
            }

            objXMLFormDoc.LoadXml(sViewXML);
            objXMLFormDocUX.LoadXml(viewXML_UX);
            if (objXMLFormDoc.OuterXml == "")
                throw new RMAppException(Globalization.GetString("PVDefination.Save.FormXMLNotFound", m_iClientId) + sSelectedForms + ".xml");
        }

        private void UpdateXmlViewIdIsNotZero(XmlDocument objXMLFormDoc, XmlDocument objXMLFormDocUX, string sExt, string sSelectedForms , string sExtendedFormsList , string viewXML_UX, ref string sAspxPageContent)
        {
            StringBuilder sbSql = new StringBuilder();
            string sViewXML = string.Empty;


            sbSql.Length = 0;

            int ViewId = sExtendedFormsList.ToLower().Contains(string.Concat("|", sSelectedForms.ToLower(), ".xml|"))
                            ? Constants.Views.EXTENDED_SCREEN_VIEWID
                            : Constants.Views.BASE_VIEWID;
            sbSql.Append(String.Format("SELECT VIEW_XML,UX_VIEW_XML,PAGE_CONTENT FROM NET_VIEW_FORMS WHERE VIEW_ID = {0} AND LOWER(FORM_NAME)='"
                + (sSelectedForms + sExt).ToLower()
                + "'"
                + " AND DATA_SOURCE_ID = '"
                + s_DataSourceId
                + "'", ViewId));


            using (DbReader objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString()))
            {
                if (objReader.Read())
                {
                    sViewXML = objReader["VIEW_XML"].ToString();
                    sAspxPageContent = objReader["PAGE_CONTENT"].ToString();
                    if (!string.IsNullOrEmpty(objReader["UX_VIEW_XML"].ToString()))
                    {
                        viewXML_UX = objReader["UX_VIEW_XML"].ToString();
                    }
                }
            }

            objXMLFormDoc.LoadXml(sViewXML);
            objXMLFormDocUX.LoadXml(viewXML_UX);
            if (objXMLFormDoc.OuterXml == "")
                throw new RMAppException(Globalization.GetString("PVDefination.Save.FormXMLNotFound", m_iClientId)
                    + sSelectedForms
                    + ".xml");
        }

        private void GetViewXml(int iViewId, string sSelectedForms, string sExt , ref string sViewXML , ref string sAspxPageContent , ref string viewXML_UX)
        {
            StringBuilder sbSql = new StringBuilder();
            sbSql.Append(string.Concat("SELECT VIEW_XML, UX_VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = "
                           , iViewId
                           , " AND LOWER(FORM_NAME)='"
                           , (sSelectedForms + sExt).ToLower()
                           , "'"
                           , " AND DATA_SOURCE_ID = '"
                           , s_DataSourceId
                           , "'"));
            using (DbReader objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString()))
            {
                if (objReader.Read())
                {
                    sViewXML = objReader["VIEW_XML"].ToString();
                    sAspxPageContent = string.Empty;
                    if (!string.IsNullOrEmpty(objReader["UX_VIEW_XML"].ToString()))
                    {
                        viewXML_UX = objReader["UX_VIEW_XML"].ToString();
                    }
                }
            }
        }

        private void SetViewXML(string[] arrForms, int iViewId ,string sAspxPageContent , string sExtendedFormsList)
        {
            StringBuilder sbSql = new StringBuilder();
            string sViewXML = string.Empty;
            string viewXML_UX = string.Empty;
            XmlDocument objXMLFormDoc = null;
            XmlDocument objXMLFormDocUX = null;
            DbCommand objCmd = null;
            DbParameter objParam = null;
            DbParameter objParamAspx = null;
            DbParameter objParamUX = null;
            string sSelectedForms = string.Empty;
            string sExt = "";
            using (DbConnection objDbConnection = DbFactory.GetDbConnection(m_netViewFormsConnString))
            {
                objDbConnection.Open();
                for (int i = 0; i < arrForms.Length; i++)
                {
                    if (arrForms[i].ToString().Trim() != "" && arrForms[i].ToString().Trim().Length > 0)
                    {

                        sExt = arrForms[i].Substring(arrForms[i].Length - 4);
                        sSelectedForms = arrForms[i].Substring(0, arrForms[i].Length - 4).Replace("%", "|");

                        GetViewXml(iViewId, sSelectedForms, sExt, ref sViewXML, ref sAspxPageContent, ref viewXML_UX);

                        if (sViewXML == null || sViewXML == "")
                        {
                            if (sSelectedForms.StartsWith("admintracking|"))
                            {

                                objXMLFormDoc = new XmlDocument();
                                objXMLFormDocUX = new XmlDocument();
                                UpdateXmlViewIdIsZero(objXMLFormDoc, objXMLFormDocUX, sExt, sSelectedForms, viewXML_UX, ref sAspxPageContent);


                            }
                            else
                            {
                                objXMLFormDoc = new XmlDocument();
                                objXMLFormDocUX = new XmlDocument();
                                UpdateXmlViewIdIsNotZero(objXMLFormDoc, objXMLFormDocUX, sExt, sSelectedForms, sExtendedFormsList, viewXML_UX, ref sAspxPageContent);

                                UTILITY.AddSuppDefinition(m_sUserId, m_sPassword, m_sConnString, m_sDSNName, objXMLFormDoc, m_iClientId, configKeys);

                            }
                            ((XmlElement)objXMLFormDoc.SelectSingleNode("//form")).SetAttribute("viewid", iViewId.ToString());
                            ((XmlElement)objXMLFormDocUX.SelectSingleNode("//form")).SetAttribute("viewid", iViewId.ToString());

                            sViewXML = objXMLFormDoc.OuterXml;
                            viewXML_UX = objXMLFormDocUX.OuterXml;

                            sbSql.Length = 0;
                            objCmd = objDbConnection.CreateCommand();
                            objParam = objCmd.CreateParameter();
                            objParam.Direction = ParameterDirection.Input;
                            objParam.Value = sViewXML;
                            objParam.ParameterName = "XML";
                            objParam.SourceColumn = "VIEW_XML";
                            objCmd.Parameters.Add(objParam);

                            objParamUX = objCmd.CreateParameter();
                            objParamUX.Direction = ParameterDirection.Input;
                            objParamUX.Value = viewXML_UX;
                            objParamUX.ParameterName = "UX_XML";
                            objParamUX.SourceColumn = "UX_VIEW_XML";
                            objCmd.Parameters.Add(objParamUX);

                            objParamAspx = objCmd.CreateParameter();
                            objParamAspx.Direction = ParameterDirection.Input;
                            objParamAspx.Value = sAspxPageContent;
                            objParamAspx.ParameterName = "ASPX";
                            objParamAspx.SourceColumn = "PAGE_CONTENT";
                            objCmd.Parameters.Add(objParamAspx);

                            sbSql.Append(string.Concat("UPDATE NET_VIEW_FORMS SET VIEW_XML=~XML~,UX_VIEW_XML=~UX_XML~,PAGE_CONTENT=~ASPX~,PAGE_NAME = '"
                                , sSelectedForms.Replace("|", "")
                                , ".aspx"
                                , "',LAST_UPDATED = '"
                                , System.DateTime.Now.ToString("yyyyMMddHHmmss")
                                , "' WHERE VIEW_ID="
                                , iViewId
                                , " AND LOWER(FORM_NAME) = '"
                                , (sSelectedForms + sExt).ToLower()
                                , "'"
                                , " AND DATA_SOURCE_ID = '"
                                , s_DataSourceId
                                , "'"));
                            objCmd.CommandText = sbSql.ToString();
                            objCmd.ExecuteNonQuery();
                            UpdatePVByLanguage(sSelectedForms, iViewId, sExt, false);
                        }
                    }
                }
            }
        }

        private void UpdateUsers(string[] arrUsers, int iViewId)
        {
            StringBuilder sbSql = new StringBuilder();
            using (DbConnection objDbConnection = DbFactory.GetDbConnection(m_netViewFormsConnString))
            {
                objDbConnection.Open();
                for (int i = 0; i < arrUsers.Length; i++)
                {
                    if (arrUsers[i].ToString().Trim() != "")
                    {
                        sbSql.Append("INSERT INTO NET_VIEWS_MEMBERS(VIEW_ID, MEMBER_ID, DATA_SOURCE_ID,ISGROUP) VALUES(");
                        if (arrUsers[i].ToString().Substring(0, 1) == "g")
                            sbSql.Append(string.Concat(iViewId
                                , ","
                                , arrUsers[i].ToString().Substring(1)
                                , ",'"
                                , s_DataSourceId
                                , "'"
                                , ",1)"));
                        else
                            sbSql.Append(string.Concat(iViewId
                                , ","
                                , arrUsers[i].ToString().Substring(1)
                                , ",'"
                                , s_DataSourceId
                                , "'"
                                , ",0)"));
                        objDbConnection.ExecuteNonQuery(sbSql.ToString());
                    }
                }
            }
        }


		/// <summary>
		/// Saves the view Defination into the database
		/// </summary>
		/// <returns>boolean for success/failure</returns>
		public bool Save(XmlDocument p_objXMLDocument)
		{
			StringBuilder sbSql=null;
			
			XmlDocument objXMLDocFormList = null;
			string sSelectedForms = "";
			string sSelectedFormCaptions = "";
			string sSelectedUsers = "";
            string sAspxPageContent = "";
            string sTemp = "";
			int iViewId = 0;
			string [] arrForms;
			string [] arrCaptions;
			string [] arrUsers;
			
            StringBuilder sViewAspx = new StringBuilder("");
            string sExtendedFormsList = string.Empty;

			try
			{
				sbSql = new StringBuilder();

				iViewId = Conversion.ConvertStrToInteger(p_objXMLDocument.SelectSingleNode("//RowId").InnerText);

				if(iViewId == 0)
					throw new RMAppException(Globalization.GetString("PVDefination.ViewNotFound.Error", m_iClientId));

                using (DbReader objReader = DbFactory.GetDbReader(m_netViewFormsConnString,
                    string.Concat("SELECT FORM_NAME FROM NET_VIEW_FORMS WHERE VIEW_ID = -1 and DATA_SOURCE_ID='"
                        , s_DataSourceId
                        , "'")))
                {

                    while (objReader.Read())
                    {
                        sbSql.Append(Conversion.ConvertObjToStr(objReader.GetValue("FORM_NAME")));
                        sbSql.Append("|");
                    }
                    sExtendedFormsList = "|" + sbSql.ToString();
                }
                using (DbConnection objDbConnection = DbFactory.GetDbConnection(m_netViewFormsConnString))
                {
                    objDbConnection.Open();
                    sbSql.Length = 0;
                    sbSql.Append(string.Concat("DELETE FROM NET_VIEWS_MEMBERS WHERE VIEW_ID="
                        , iViewId
                        , " AND DATA_SOURCE_ID = '"
                        , s_DataSourceId
                        , "'"));
                    objDbConnection.ExecuteNonQuery(sbSql.ToString());


                    sSelectedForms = p_objXMLDocument.SelectSingleNode("//SelectedForms").InnerText;
                    sSelectedFormCaptions = p_objXMLDocument.SelectSingleNode("//SelectedFormsCaption").InnerText;

                    sSelectedFormCaptions = sSelectedFormCaptions.Replace("*", "");
                    sSelectedFormCaptions = sSelectedFormCaptions.Replace(C_INDENT, "");

                    sSelectedUsers = p_objXMLDocument.SelectSingleNode("//SelectedUsers").InnerText;

                    sbSql.Length = 0;

                    if (sSelectedForms.Trim().Length > 0)
                    {
                        sTemp = " AND FORM_NAME NOT IN ('" + sSelectedForms.Replace("|", "','");
                        sTemp = sTemp.Replace(",''", "");
                        sTemp = sTemp.Remove(sTemp.Length - 1, 1);
                        sSelectedForms = ((string)("|" + sSelectedForms)).Trim();
                        sSelectedFormCaptions = ((string)("|" + sSelectedFormCaptions)).Trim();
                    }
                    else
                        sTemp = " AND FORM_NAME NOT IN (";
                    PVCreate pvc = new PVCreate(m_sUserId, m_sPassword, m_sDSNName, m_netViewFormsConnString, s_DataSourceId, m_iClientId, configKeys, connectionStrings);
                    sbSql.Append(string.Concat("DELETE FROM NET_VIEW_FORMS WHERE VIEW_ID="
                        , iViewId
                        , " AND DATA_SOURCE_ID = '"
                        , s_DataSourceId
                        , "'"));

                    if (sTemp != "")
                    {
                        sbSql.Append(sTemp + pvc.DefViewLst() + ")");
                        sbSql.Replace("%", "|");
                    }
                    objDbConnection.ExecuteNonQuery(sbSql.ToString());

                    sbSql.Length = 0;

                    sbSql.Append(string.Concat("UPDATE NET_VIEW_FORMS SET LAST_UPDATED ='"
                        , System.DateTime.Now.ToString("yyyyMMddHHmmss")
                        , "' WHERE VIEW_ID="
                        , iViewId
                        , " AND DATA_SOURCE_ID = '"
                        , s_DataSourceId
                        , "' AND FORM_NAME IN ("
                        , pvc.DefViewLst()
                        , ")"));
                    sbSql.Replace("%", "|");
                    objDbConnection.ExecuteNonQuery(sbSql.ToString());
                }

                if (sSelectedForms.Trim().Length <= 0)
                    sTemp = "";
                sbSql.Length = 0;
                sbSql.Append(string.Concat("SELECT FORM_NAME, CAPTION FROM NET_VIEW_FORMS WHERE VIEW_ID =" 
                    , iViewId 
                    , " AND DATA_SOURCE_ID = '" 
                    , s_DataSourceId 
                    , "'"));
				sTemp = sTemp.Replace("NOT",""); 
				if(sTemp!="")
					sbSql.Append(sTemp.Remove(sTemp.Length -1,1)+ ")");
                using (DbReader objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString()))
                {
                        while (objReader.Read())
                        {
                            sSelectedForms = sSelectedForms.Replace("|"
                                + objReader["FORM_NAME"].ToString()
                                + "|", "||");
                            sSelectedFormCaptions = sSelectedFormCaptions.Replace("|"
                                + objReader["CAPTION"].ToString()
                                + "|", "||");
                        }
                }
			
				if(sSelectedForms.Trim() != "")
					sSelectedForms = sSelectedForms.Substring(1);
				if(sSelectedForms.Trim() != "")
					sSelectedFormCaptions = sSelectedFormCaptions.Substring(1);

				arrForms = sSelectedForms.Split('|');  
				arrCaptions = sSelectedFormCaptions.Split('|');

				objXMLDocFormList = GetFormList();

                sbSql.Length = 0;
				if(arrForms.Length > 0)
				{
                    sAspxPageContent = updateForms(arrForms, iViewId, arrCaptions, objXMLDocFormList);

                }
				
				arrUsers = sSelectedUsers.Split('|');
                sbSql.Length = 0;
				if(arrUsers.Length > 0)
				{
                    UpdateUsers(arrUsers, iViewId);

                }

                SetViewXML(arrForms, iViewId, sAspxPageContent, sExtendedFormsList);


                return true;
			}		
			catch(RMAppException )
			{
				throw ;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("PVDefination.Save.Error",m_iClientId),p_objEx); 
			}
			finally
			{
				sbSql=null;
				objXMLDocFormList = null;
			}
		}
        
        /// <summary>
        /// UpdatePVByLanguage
        /// </summary>
        /// <param name="sSelectedForms"></param>
        /// <param name="iViewId"></param>
        /// <param name="sExt"></param>
        public void UpdatePVByLanguage(string sSelectedForms, int iViewId, string sExt, bool bCloneBaseView,bool bFromUX = false)
        {
            XmlDocument objXml= null;
            XmlDocument p_objXmlOut = null;
            PVFormEdit objPVFormEdit = null;
            XmlDocument objDocu = null;
            try
            {
                objXml = new XmlDocument();
                objXml.LoadXml(GetTemplate());
                objXml.SelectSingleNode("//FormName").InnerText = (sSelectedForms + sExt).ToLower();
                objXml.SelectSingleNode("//RowId").InnerText = iViewId.ToString();
                objXml.SelectSingleNode("//Reset").InnerText = bCloneBaseView ? "1" : "0";
                objPVFormEdit = new PVFormEdit(m_sUserId, m_sPassword, m_sDSNName, s_DataSourceId, m_sConnString, m_iClientId, configKeys, connectionStrings);
                if (bFromUX)
                    p_objXmlOut = objPVFormEdit.GetNewUX(objXml);
                else
                	p_objXmlOut = objPVFormEdit.GetNew(objXml);
                objDocu = new XmlDocument();
                objDocu.LoadXml(GetTemplate());
                objDocu.SelectSingleNode("//FormName").InnerText = (sSelectedForms + sExt).ToLower();
                objDocu.SelectSingleNode("//RowId").InnerText = iViewId.ToString();
                updateXmlDocument(p_objXmlOut, objDocu);
                objDocu.SelectSingleNode("//OnlyTopDownLayout").InnerText = "True";
                objDocu.SelectSingleNode("//sysrequired").InnerText = objXml.SelectSingleNode("//sysrequired").InnerText;
                objPVFormEdit.Save(objDocu);
            }
            finally
            {
                if (objPVFormEdit != null)
                {
                    objPVFormEdit = null;
                }
                objXml = null;
                p_objXmlOut = null;
                objDocu = null;
            }
        }

        private void updateXmlDocument(XmlDocument p_objXmlOut, XmlDocument objDocu)
        {
            XmlNodeList fieldNodes = p_objXmlOut.SelectNodes("//FormListoption");
            foreach (XmlElement xE in fieldNodes)
            {
                if (string.IsNullOrEmpty(objDocu.SelectSingleNode("//Fields").InnerText))
                {
                    objDocu.SelectSingleNode("//Fields").InnerText = xE.Attributes["value"].Value + "|";
                    objDocu.SelectSingleNode("//Captions").InnerText = xE.InnerText + "|";
                }
                else
                {
                    objDocu.SelectSingleNode("//Fields").InnerText = objDocu.SelectSingleNode("//Fields").InnerText + xE.Attributes["value"].Value;
                    if (!objDocu.SelectSingleNode("//Fields").InnerText.EndsWith("|"))
                    {
                        objDocu.SelectSingleNode("//Fields").InnerText = objDocu.SelectSingleNode("//Fields").InnerText + "|";
                    }
                    objDocu.SelectSingleNode("//Captions").InnerText = objDocu.SelectSingleNode("//Captions").InnerText + xE.InnerText + "|";
                }
                objDocu.SelectSingleNode("//Helps").InnerText = objDocu.SelectSingleNode("//Helps").InnerText + "|";
                objDocu.SelectSingleNode("//ReadOnly").InnerText = objDocu.SelectSingleNode("//ReadOnly").InnerText + "|";
            }
            XmlNodeList btnNodes = p_objXmlOut.SelectNodes("//ButtonListoption");
            foreach (XmlElement xE in btnNodes)
            {
                if (string.IsNullOrEmpty(objDocu.SelectSingleNode("//Buttons").InnerText))
                {
                    objDocu.SelectSingleNode("//Buttons").InnerText = xE.Attributes["value"].Value + "|";
                    objDocu.SelectSingleNode("//ButtonCaptions").InnerText = xE.InnerText + "|";
                }
                else
                {
                    objDocu.SelectSingleNode("//Buttons").InnerText = objDocu.SelectSingleNode("//Buttons").InnerText + xE.Attributes["value"].Value + "|";
                    objDocu.SelectSingleNode("//ButtonCaptions").InnerText = objDocu.SelectSingleNode("//ButtonCaptions").InnerText + xE.InnerText + "|";
                }
            }
            XmlNodeList tblNodes = p_objXmlOut.SelectNodes("//ToolBarListoption");
            foreach (XmlElement xE in tblNodes)
            {
                if (string.IsNullOrEmpty(objDocu.SelectSingleNode("//Toolbar").InnerText))
                {
                    objDocu.SelectSingleNode("//Toolbar").InnerText = xE.Attributes["value"].Value + "|";
                    objDocu.SelectSingleNode("//ToolbarCaptions").InnerText = xE.InnerText + "|";
                }
                else
                {
                    objDocu.SelectSingleNode("//Toolbar").InnerText = objDocu.SelectSingleNode("//Toolbar").InnerText + xE.Attributes["value"].Value + "|";
                    objDocu.SelectSingleNode("//ToolbarCaptions").InnerText = objDocu.SelectSingleNode("//ToolbarCaptions").InnerText + xE.InnerText + "|";
                }
            }
            
        }
        
        /// <summary>
        /// GetMsgTemplate
        /// </summary>
        /// <returns></returns>
        private static string GetTemplate()
        {
            string sXml= @"<form>
                              <group>
                              <sysrequired /> 
                              <CommandButtons /> 
                              <FormFields /> 
                              <FormList /> 
                              <ButtonList /> 
                              <ToolBarButtons /> 
                              <ToolBarList /> 
                              <PVFormEdit>
                              <FormName></FormName> 
                              <Reset>0</Reset> 
                              <Fields /> 
                              <Captions /> 
                              <Helps /> 
                              <ReadOnly/>
                              <Buttons /> 
                              <ButtonCaptions /> 
                              <Toolbar /> 
                              <ToolbarCaptions /> 
                              </PVFormEdit>
                              <PVList>
                              <RowId>0</RowId> 
                              </PVList>
                              <OnlyTopDownLayout>False</OnlyTopDownLayout> 
                              <ReadOnlyForm>False</ReadOnlyForm> 
                              <IsTopDownLayout>False</IsTopDownLayout>
                              <UpdateUXView>True</UpdateUXView>
                              </group>
                           </form>";
            return sXml;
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
			ArrayList arrAdm=null;
			string[] retItem = new string[3];
			try
			{
                objXMLDocFormList = new XmlDocument();
                sFileName = PV_XMLFILEPATH + @"\" + PV_FORMLISTFILE;
				if(sFileName != "")
				{
					if(System.IO.File.Exists(sFileName))
						objXMLDocFormList.LoadXml(UTILITY.GetXMLFromFile(sFileName));
					else
						throw new RMAppException(Globalization.GetString("PVDefination.GetFormList.FormListNotFound" , m_iClientId));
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
				if(objReader!=null)
				{
					objReader.Dispose(); 
				}
				objXMLDocFormList = null;
				objSelectElement = null;
				objRowTxt = null;
                arrAdm = null;
			}
		}
	}
}