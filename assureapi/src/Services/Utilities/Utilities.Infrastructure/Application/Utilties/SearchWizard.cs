namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Conversion = Claims.Common.Conversion;
    using Utilities = Claims.Common.Utilities;

    /// <summary>
    ///Purpose :   Implements the Search Wizard Form
    /// </summary>
    public class SearchWizard
    {

        /// <summary>
        /// User Id
        /// </summary>
        string m_sUser = "";

        /// <summary>
        /// Password
        /// </summary>
        string m_sPass = "";

        /// <summary>
        /// Dsn Name
        /// </summary>
        string m_sDsn = "";

        /// <summary>
        /// Connection String
        /// </summary>
        string m_sConnStr = "";

        /// <summary>
        /// Security Dsn
        /// </summary>
        string m_sSecDsn = "";

        /// <summary>
        /// Dsn ID
        /// </summary>
        int m_iDSNId = 0;
        int m_iGroupId = 0;

        private int m_iClientId = 0;
        string m_sViewConnString = string.Empty;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        private ConfigurationInfo objConfig;

        /// <summary>
        /// Default Constructor
        /// </summary>
        /// <param name="p_sConnStr">Connection String</param>
        /// dvatsa
        public SearchWizard(string p_sUserName, string p_sPassword, string p_sDatabaseName, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {

            m_iClientId = p_iClientId;
            UserLogin objUserLogin = new UserLogin(p_sUserName, p_sDatabaseName, m_iClientId, configJson, ConnectionStringKeys);
            m_iDSNId = objUserLogin.objRiskmasterDatabase.DataSourceId;
            m_sConnStr = objUserLogin.objRiskmasterDatabase.ConnectionString;
            m_sSecDsn = ConnectionStringKeys.RMXSecurity;

            m_iGroupId = objUserLogin.GroupId;
            objUserLogin = null;
            m_sUser = p_sUserName;
            m_sPass = p_sPassword;
            m_sDsn = p_sDatabaseName;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            objConfig = new ConfigurationInfo(configJson, ConnectionStringKeys);
            m_sViewConnString = objConfig.GetViewConnectionString(m_iClientId);
        }

        /// <summary>
        /// Get method returns the data for Search Wizard. This function works for both a new and existing
        /// search view. If view id is present it picks that data only.
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml structure document</param>
        /// <returns>Xml Document with Data</returns>
        public XmlDocument GetStep1_old(XmlDocument p_objXmlDoc)
        {
            int iViewId = 0;
            int iCatId = 0;
            string sSQL = "";
            XmlElement objElm = null;
            XmlElement objNewElm = null;
            DbReader objRdr = null;

            bool bUseEnhPol = false;

            SysSettings objSys = null;
            try
            {
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//ViewID");
                if (objElm != null)
                    iViewId = Conversion.ConvertStrToInteger(objElm.InnerText);

                if (iViewId > 0)
                {
                    sSQL = "SELECT * FROM SEARCH_VIEW WHERE VIEW_ID = " + iViewId;
                    objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                    if (objRdr.Read())
                    {
                        iCatId = objRdr.GetInt32("CAT_ID");
                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='SearchName']");
                        if (objElm != null)
                            objElm.InnerText = objRdr.GetString("VIEW_NAME");

                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='SearchDesc']");
                        if (objElm != null)
                            objElm.InnerText = objRdr.GetString("VIEW_DESC");

                        if (objRdr.GetString("VIEW_AT_TABLE") != "")
                        {
                            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='AdmTable']");
                            if (objElm != null)
                                objElm.SetAttribute("sysname", objRdr.GetString("VIEW_AT_TABLE"));
                        }
                    }
                    objRdr.Close();
                }

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='SearchType']");

                sSQL = "SELECT CAT_ID,CAT_NAME FROM SEARCH_CAT ORDER BY CAT_ID";
                objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);

                objSys = new SysSettings(m_sConnStr, m_iClientId, configKeys, connectionStrings);
                bUseEnhPol = Conversion.ConvertLongToBool(objSys.UseEnhPolFlag, m_iClientId);

                while (objRdr.Read())
                {

                    if (bUseEnhPol && (objRdr.GetInt32("CAT_ID").ToString() == (string)"6"))
                        continue;
                    if (!bUseEnhPol && (objRdr.GetInt32("CAT_ID").ToString() == (string)"21"))
                        continue;

                    objNewElm = p_objXmlDoc.CreateElement("level");
                    objNewElm.SetAttribute("id", objRdr.GetInt32("CAT_ID").ToString());
                    objNewElm.SetAttribute("name", objRdr.GetString("CAT_NAME").ToString());
                    if (objRdr.GetInt32("CAT_ID").ToString() == iCatId.ToString())
                        objNewElm.SetAttribute("selected", "1");
                    else
                        objNewElm.SetAttribute("selected", "0");
                    objElm.AppendChild(objNewElm);
                }

                return p_objXmlDoc;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {


                throw new RMAppException(Globalization.GetString("SearchWizard.Get.GetErr", m_iClientId), p_objEx);
            }
            finally
            {
                objElm = null;
                objNewElm = null;
                if (objRdr != null)
                {
                    objRdr.Dispose();
                }
                objSys = null;
            }
        }
        /// <summary>
        /// Created By Parijat :To meet R5 needs
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <returns></returns>
        public XmlDocument GetStep1(XmlDocument p_objXmlDoc)
        {
            int iViewId = 0;
            int iCatId = 0;
            string sSQL = "";
            XmlElement objElm = null;
            XmlElement objNewElm = null;
            DbReader objRdr = null;

            int iSearchCatId = 0;
            bool bUseEnhPolForGL = false;
            bool bUseEnhPolForAL = false;
            bool bUseEnhPolForPC = false;
            bool bUseEnhPolForWC = false;

            const int LOBFORGC = 241;
            const int LOBFORWC = 243;
            const int LOBFORVA = 242;
            const int LOBFORPC = 845;
            ColLobSettings objLobSettings = null;

            string sLangCode = string.Empty;
            const string SearchKeyword = "srh";
            string sCATName = string.Empty;
            string sResourceVal = string.Empty;
            string sPageId = string.Empty;
            Dictionary<string, string> strDictParams = new Dictionary<string, string>();
            Dictionary<string, string> strDictResourceValues = new Dictionary<string, string>();
            int iLangCode = 0;
            try
            {
                sLangCode = ((XmlElement)p_objXmlDoc.SelectSingleNode("//LangId")).InnerText;
                objElm = ((XmlElement)p_objXmlDoc.SelectSingleNode("//PageId"));
                if (objElm != null)
                    sPageId = objElm.InnerText;

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//ViewID");
                if (objElm != null)
                    iViewId = Conversion.ConvertStrToInteger(objElm.InnerText);
                iLangCode = Convert.ToInt32(sLangCode);

                if (iViewId > 0 || iViewId <= -100)
                {
                    sSQL = "SELECT * FROM SEARCH_VIEW WHERE VIEW_ID = " + iViewId;
                    objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                    if (objRdr.Read())
                    {
                        iCatId = objRdr.GetInt32("CAT_ID");
                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SearchName");
                        if (objElm != null)
                            objElm.InnerText = objRdr.GetString("VIEW_NAME");

                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SearchDesc");
                        if (objElm != null)
                            objElm.InnerText = objRdr.GetString("VIEW_DESC");

                        if (objRdr.GetString("VIEW_AT_TABLE") != "")
                        {
                            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AdmTable");
                            if (objElm != null)
                                objElm.SetAttribute("sysname", objRdr.GetString("VIEW_AT_TABLE"));
                        }

                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//DefaultChkboxValue");
                        if (objElm != null)
                            objElm.InnerText = objRdr.GetBoolean("CHECKBOX_FLAG").ToString();
                    }
                    objRdr.Close();
                }

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SearchType");

                if (!strDictParams.ContainsKey("PageId"))
                    strDictParams.Add("PageId", sPageId);
                sSQL = string.Format("SELECT RESOURCE_KEY, RESOURCE_VALUE FROM LOCAL_RESOURCE WHERE PAGE_ID=~PageId~ AND LANGUAGE_ID={0}", Convert.ToInt32(iLangCode));
                objRdr = DbFactory.ExecuteReader(m_sViewConnString, sSQL.ToString(), strDictParams);
                while (objRdr.Read())
                {
                    strDictResourceValues.Add(Conversion.ConvertObjToStr(objRdr.GetValue(0)), Conversion.ConvertObjToStr(objRdr.GetValue(1)));
                }
                objRdr.Close();
                sSQL = "SELECT CAT_ID,CAT_NAME FROM SEARCH_CAT ORDER BY CAT_ID";
                objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);

                objLobSettings = new ColLobSettings(m_sConnStr, m_iClientId);
                bUseEnhPolForAL = objLobSettings[LOBFORVA].UseEnhPolFlag == -1 ? true : false;
                bUseEnhPolForGL = objLobSettings[LOBFORGC].UseEnhPolFlag == -1 ? true : false;
                bUseEnhPolForPC = objLobSettings[LOBFORPC].UseEnhPolFlag == -1 ? true : false;
                bUseEnhPolForWC = objLobSettings[LOBFORWC].UseEnhPolFlag == -1 ? true : false;

                while (objRdr.Read())
                {

                    iSearchCatId = Conversion.ConvertObjToInt(objRdr.GetInt32("CAT_ID"), m_iClientId);
                    if (bUseEnhPolForAL && bUseEnhPolForGL && bUseEnhPolForPC && bUseEnhPolForWC && iSearchCatId.ToString() == "6")
                        continue;
                    if (!bUseEnhPolForAL && !bUseEnhPolForGL && !bUseEnhPolForPC && !bUseEnhPolForWC && iSearchCatId.ToString() == "21")
                        continue;

                    objNewElm = p_objXmlDoc.CreateElement("level");
                    objNewElm.SetAttribute("id", objRdr.GetInt32("CAT_ID").ToString());
                    sCATName = objRdr.GetString("CAT_NAME");
                    strDictResourceValues.TryGetValue(SearchKeyword + Regex.Replace(sCATName, "[^a-zA-Z0-9]+", "").Replace(" ", ""), out sResourceVal);
                    objNewElm.SetAttribute("name", sResourceVal != null ? sResourceVal : sCATName);
                    if (objRdr.GetInt32("CAT_ID").ToString() == iCatId.ToString())
                        objNewElm.SetAttribute("selected", "1");
                    else
                        objNewElm.SetAttribute("selected", "0");
                    objElm.AppendChild(objNewElm);
                }

                return p_objXmlDoc;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {

                throw new RMAppException(Globalization.GetString("SearchWizard.Get.GetErr", m_iClientId), p_objEx);
            }
            finally
            {
                objElm = null;
                objNewElm = null;
                if (objRdr != null)
                {
                    objRdr.Dispose();
                }

                objLobSettings = null;

            }
        }

        /// <summary>
        /// Get method returns the data for Search Wizard
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml structure document</param>
        /// <returns>Xml Document with Data</returns>
        public XmlDocument GetStep2n3_Old(XmlDocument p_objXmlDoc)
        {
            int iViewId = 0;
            int iCatId = 0;
            int iFieldId = 0;
            int iTableId = 0;
            string sSQL = "";
            string sFieldName = "";
            string sFieldType = "";
            string sTableName = "";
            bool bUseEnhPol = false;
            XmlElement objElm = null;
            XmlElement objNewElm = null;
            XmlElement objParentSrch = null;
            XmlElement objParentDisp = null;
            DbReader objRdr = null;
            DbReader objRdrSupp = null;
            SysSettings objSys = null;
            LocalCache objCache = null;
            XmlElement objAvlSrch = null;
            XmlElement objAvlDisp = null;
            XmlElement objFldsToSrch = null;
            XmlElement objFldsToDisp = null;
            string sCatName = "";

            XmlElement objFirstAccessStep2 = null;
            XmlElement objFirstAccessStep3 = null;
            string sCodeIds = "";
            string[] arrCodes = { "" };
            string[] arrAttributes = { "" };
            string sTemp = "";

            try
            {

                objSys = new SysSettings(m_sConnStr, m_iClientId, configKeys, connectionStrings);  //dvatsa
                bUseEnhPol = Conversion.ConvertLongToBool(objSys.UseEnhPolFlag, m_iClientId);
                objSys = null;
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//ViewID");
                if (objElm != null)
                    iViewId = Conversion.ConvertStrToInteger(objElm.InnerText);
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='SearchType']/level[@selected='1']");
                if (objElm != null)
                    iCatId = Conversion.ConvertStrToInteger(objElm.GetAttribute("id"));
                objAvlSrch = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='FldsAvlSrch']");
                objAvlDisp = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='FldsAvlDisp']");
                if (iCatId != 20)
                {
                    sSQL = "SELECT DISPLAY_CAT,FIELD_ID,FIELD_DESC,FIELD_TYPE,FIELD_TABLE FROM SEARCH_DICTIONARY" +
                        " WHERE CAT_ID = " + iCatId + " ORDER BY DISPLAY_CAT,FIELD_DESC";
                    objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                    while (objRdr.Read())
                    {
                        sCatName = objRdr.GetString("DISPLAY_CAT").ToString();
                        sFieldType = objRdr.GetString("FIELD_TABLE").ToString();
                        objParentSrch = (XmlElement)objAvlSrch.SelectSingleNode("./DisplayCategory[@name='" + sCatName + "']");
                        objParentDisp = (XmlElement)objAvlDisp.SelectSingleNode("./DisplayCategory[@name='" + sCatName + "']");
                        if (objParentSrch == null)
                        {
                            objParentSrch = p_objXmlDoc.CreateElement("DisplayCategory");
                            objParentSrch.SetAttribute("id", objRdr.GetInt32("FIELD_TYPE").ToString());
                            objParentSrch.SetAttribute("name", sCatName);
                            objParentSrch.SetAttribute("table", objRdr.GetString("FIELD_TABLE").ToString());
                            objAvlSrch.AppendChild(objParentSrch);
                        }
                        if (objParentDisp == null)
                        {
                            objParentDisp = p_objXmlDoc.CreateElement("DisplayCategory");
                            objParentDisp.SetAttribute("id", objRdr.GetInt32("FIELD_TYPE").ToString());
                            objParentDisp.SetAttribute("name", sCatName);
                            objParentDisp.SetAttribute("table", objRdr.GetString("FIELD_TABLE").ToString());
                            objAvlDisp.AppendChild(objParentDisp);
                        }
                        if (objRdr.GetInt32("FIELD_TYPE") != 8)
                        {
                            int iLen = sCatName.Length;
                            if (iLen > 6)
                                iLen = 6;
                            if (sCatName.Substring(0, iLen).ToUpper() == "POLICY")
                            {
                                if (bUseEnhPol)
                                {
                                    if (sFieldType.Substring(sFieldType.Length - 4, 4) == "_ENH")
                                    {
                                        objNewElm = p_objXmlDoc.CreateElement("DisplayField");
                                        objNewElm.SetAttribute("id", objRdr.GetInt32("FIELD_ID").ToString());
                                        sFieldName = objRdr.GetString("FIELD_DESC").ToString();
                                        sFieldName = sFieldName.Replace("_", " ");
                                        objNewElm.SetAttribute("name", sFieldName);
                                        objNewElm.SetAttribute("suppflag", "0");
                                        objNewElm.SetAttribute("querytype", objRdr.GetInt32("FIELD_TYPE").ToString());
                                        objParentSrch.AppendChild(objNewElm);
                                        objParentDisp.AppendChild(objNewElm);
                                    }
                                }
                                else //enhpolicy else
                                {
                                    if (sFieldType.Substring(sFieldType.Length - 4, 4) != "_ENH")
                                    {
                                        objNewElm = p_objXmlDoc.CreateElement("DisplayField");
                                        objNewElm.SetAttribute("id", objRdr.GetInt32("FIELD_ID").ToString());
                                        sFieldName = objRdr.GetString("FIELD_DESC").ToString();
                                        sFieldName = sFieldName.Replace("_", " ");
                                        objNewElm.SetAttribute("name", sFieldName);
                                        objNewElm.SetAttribute("suppflag", "0");
                                        objNewElm.SetAttribute("querytype", objRdr.GetInt32("FIELD_TYPE").ToString());
                                        objParentSrch.AppendChild(objNewElm);
                                        objParentDisp.AppendChild(objNewElm);
                                    }
                                }
                            }
                            else
                            {
                                objNewElm = p_objXmlDoc.CreateElement("DisplayField");
                                objNewElm.SetAttribute("id", objRdr.GetInt32("FIELD_ID").ToString());
                                sFieldName = objRdr.GetString("FIELD_DESC").ToString();
                                sFieldName = sFieldName.Replace("_", " ");
                                objNewElm.SetAttribute("name", sFieldName);
                                objNewElm.SetAttribute("suppflag", "0");
                                objNewElm.SetAttribute("querytype", objRdr.GetInt32("FIELD_TYPE").ToString());
                                objParentSrch.AppendChild(objNewElm);
                                objParentDisp.AppendChild(objNewElm);
                            }
                        }
                        else
                        {
                            sSQL = "SELECT FIELD_ID,USER_PROMPT FROM" +
                                " SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = '" + objRdr.GetString("FIELD_TABLE") + "'" +
                                " AND FIELD_TYPE <> 7 AND FIELD_TYPE <> 20 AND FIELD_TYPE <> 4 AND FIELD_TYPE <> 17 AND " +
                                " FIELD_TYPE <> 11 AND FIELD_TYPE <> 5 ORDER BY USER_PROMPT";

                            objRdrSupp = DbFactory.GetDbReader(m_sConnStr, sSQL);
                            while (objRdrSupp.Read())
                            {
                                sFieldName = objRdrSupp.GetString("USER_PROMPT");
                                sFieldName = sFieldName.Replace("_", " ");
                                iFieldId = objRdrSupp.GetInt32("FIELD_ID");
                                objNewElm = p_objXmlDoc.CreateElement("DisplayField");
                                objNewElm.SetAttribute("id", iFieldId.ToString());
                                sFieldName = sFieldName.Replace("_", " ");
                                objNewElm.SetAttribute("name", sFieldName);
                                objNewElm.SetAttribute("suppflag", "-1");
                                objNewElm.SetAttribute("querytype", "null");
                                objParentSrch.AppendChild(objNewElm);
                                objParentDisp.AppendChild(objNewElm);
                            }
                        }
                    }
                }
                else
                {
                    objCache = new LocalCache(m_sConnStr, m_iClientId, configKeys, connectionStrings);
                    objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='AdmTable']/level[@selected='1']");
                    if (objElm != null)
                        iTableId = Conversion.ConvertStrToInteger(objElm.GetAttribute("id"));
                    sTableName = objCache.GetTableName(iTableId);
                    objCache.Dispose();

                    objParentSrch = (XmlElement)objAvlSrch.SelectSingleNode("./DisplayCategory[@name='" + sTableName + "']");
                    objParentDisp = (XmlElement)objAvlDisp.SelectSingleNode("./DisplayCategory[@name='" + sTableName + "']");

                    if (objParentSrch == null)
                    {
                        objParentSrch = p_objXmlDoc.CreateElement("DisplayCategory");
                        objParentSrch.SetAttribute("id", iTableId.ToString());
                        objParentSrch.SetAttribute("name", sTableName);
                        objAvlSrch.AppendChild(objParentSrch);
                    }
                    if (objParentDisp == null)
                    {
                        objParentDisp = p_objXmlDoc.CreateElement("DisplayCategory");
                        objParentDisp.SetAttribute("id", iTableId.ToString());
                        objParentDisp.SetAttribute("name", sTableName);
                        objAvlDisp.AppendChild(objParentDisp);
                    }

                    sSQL = "SELECT FIELD_ID,USER_PROMPT FROM" +
                        " SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = '" + sTableName + "'" +
                        " AND FIELD_TYPE <> 7 AND FIELD_TYPE <> 20 AND FIELD_TYPE <> 4 AND FIELD_TYPE <> 11 AND FIELD_TYPE <> 5" +
                        " ORDER BY USER_PROMPT";
                    objRdrSupp = DbFactory.GetDbReader(m_sConnStr, sSQL);
                    while (objRdrSupp.Read())
                    {
                        sFieldName = objRdrSupp.GetString("USER_PROMPT");
                        sFieldName = sFieldName.Replace("_", " ");
                        iFieldId = objRdrSupp.GetInt32("FIELD_ID");
                        objNewElm = p_objXmlDoc.CreateElement("DisplayField");
                        objNewElm.SetAttribute("id", iFieldId.ToString());
                        objNewElm.SetAttribute("name", sFieldName.ToString());
                        objNewElm.SetAttribute("suppflag", "-1");
                        objNewElm.SetAttribute("querytype", "null");
                        objParentSrch.AppendChild(objNewElm);
                        objParentDisp.AppendChild(objNewElm);
                    }
                }

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='Label2']");
                objFirstAccessStep2 = (XmlElement)p_objXmlDoc.SelectSingleNode("//Step2/control[@name='FirstAccess']");
                objFirstAccessStep3 = (XmlElement)p_objXmlDoc.SelectSingleNode("//Step4/control[@name='FirstAccess']");

                if (iViewId > 0)
                {
                    if (objFirstAccessStep2.InnerText == "true" || objFirstAccessStep3.InnerText == "true")
                    {
                        if (objElm.InnerText == p_objXmlDoc.SelectSingleNode("//control[@name='OriginalType']").InnerText)
                        {
                            if (!(iCatId == 20 && p_objXmlDoc.SelectSingleNode("//control[@name='Label3']").InnerText == "changed"))
                            {
                                objFldsToDisp = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='FldsToDisp']");
                                objFldsToSrch = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='FldsToSrch']");

                                sSQL = "SELECT SEARCH_VIEW_DEF.SEQ_NUM AS SEQNUM, SEARCH_VIEW_DEF.FIELD_ID, USER_PROMPT  FIELD_DESC, ITEM_TYPE, SUPP_FIELD_FLAG, QUERY_FIELD_TYPE" +
                                    " FROM SEARCH_VIEW_DEF, SUPP_DICTIONARY" +
                                    " WHERE SEARCH_VIEW_DEF.FIELD_ID=SUPP_DICTIONARY.FIELD_ID AND SUPP_FIELD_FLAG=-1 AND SEARCH_VIEW_DEF.VIEW_ID = " + iViewId;

                                if (iCatId != 20)
                                    sSQL = sSQL + "UNION SELECT SEARCH_VIEW_DEF.SEQ_NUM AS SEQNUM, SEARCH_VIEW_DEF.FIELD_ID, FIELD_DESC, ITEM_TYPE, SUPP_FIELD_FLAG, QUERY_FIELD_TYPE" +
                                        " FROM SEARCH_VIEW_DEF, SEARCH_DICTIONARY" +
                                        " WHERE SEARCH_VIEW_DEF.FIELD_ID=SEARCH_DICTIONARY.FIELD_ID AND SEARCH_VIEW_DEF.VIEW_ID = " + iViewId;

                                sSQL = sSQL + " ORDER BY SEQNUM";
                                objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                                sFieldName = "";
                                while (objRdr.Read())
                                {
                                    if (objRdr.GetInt32("ITEM_TYPE") == 0 && objFirstAccessStep2.InnerText == "true")
                                    {
                                        objNewElm = p_objXmlDoc.CreateElement("FieldToSearch");
                                        objNewElm.SetAttribute("id", objRdr.GetInt32("FIELD_ID").ToString());
                                        sFieldName = objRdr.GetString("FIELD_DESC").ToString();
                                        sFieldName = sFieldName.Replace("_", " ");
                                        objNewElm.SetAttribute("name", sFieldName);
                                        objNewElm.SetAttribute("itemtype", objRdr.GetInt32("ITEM_TYPE").ToString());
                                        objNewElm.SetAttribute("suppflag", objRdr.GetInt32("SUPP_FIELD_FLAG").ToString());
                                        objNewElm.SetAttribute("querytype", objRdr.GetInt32("QUERY_FIELD_TYPE").ToString());
                                        objFldsToSrch.AppendChild(objNewElm);
                                    }
                                    else if (objRdr.GetInt32("ITEM_TYPE") != 0 && objFirstAccessStep3.InnerText == "true")
                                    {
                                        objNewElm = p_objXmlDoc.CreateElement("FieldToDisplay");
                                        objNewElm.SetAttribute("id", objRdr.GetInt32("FIELD_ID").ToString());
                                        sFieldName = objRdr.GetString("FIELD_DESC").ToString();
                                        sFieldName = sFieldName.Replace("_", " ");
                                        objNewElm.SetAttribute("name", sFieldName);
                                        objNewElm.SetAttribute("itemtype", objRdr.GetInt32("ITEM_TYPE").ToString());
                                        objNewElm.SetAttribute("suppflag", objRdr.GetInt32("SUPP_FIELD_FLAG").ToString());
                                        objNewElm.SetAttribute("querytype", objRdr.GetInt32("QUERY_FIELD_TYPE").ToString());
                                        objFldsToDisp.AppendChild(objNewElm);
                                    }
                                    sFieldName = "";
                                }
                            }
                        }
                    }
                }

                if (objElm.InnerText == p_objXmlDoc.SelectSingleNode("//control[@name='OriginalType']").InnerText)
                {

                    if (objFirstAccessStep2.InnerText == "false")
                    {
                        objFldsToSrch = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='FldsToSrch']");
                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='SrchList']");
                        if (objElm != null)
                        {
                            sCodeIds = objElm.InnerText;
                            if (sCodeIds.Trim() != "")
                            {
                                arrCodes = new string[1];
                                if (sCodeIds.IndexOf("|") > 0)
                                    arrCodes = sCodeIds.Split('|');
                                else
                                    arrCodes[0] = sCodeIds;

                                for (int i = 0; i < arrCodes.Length; i++)
                                {
                                    sTemp = arrCodes[i].Trim();
                                    arrAttributes = new string[1];
                                    if (sTemp.IndexOf("_") > 0)
                                        arrAttributes = sTemp.Split('_');
                                    else
                                        arrAttributes[0] = sTemp;

                                    objNewElm = p_objXmlDoc.CreateElement("FieldToSearch");
                                    objNewElm.SetAttribute("id", arrAttributes[0]);
                                    objNewElm.SetAttribute("name", arrAttributes[1]);
                                    objNewElm.SetAttribute("itemtype", "0");
                                    objNewElm.SetAttribute("suppflag", arrAttributes[2]);
                                    objNewElm.SetAttribute("querytype", arrAttributes[3]);

                                    objFldsToSrch.AppendChild(objNewElm);
                                }
                            }
                        }
                    }
                    if (objFirstAccessStep3.InnerText == "false")
                    {


                        objFldsToDisp = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='FldsToDisp']");
                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='DispList']");
                        if (objElm != null)
                        {
                            sCodeIds = objElm.InnerText;
                            if (sCodeIds.Trim() != "")
                            {
                                arrCodes = new string[1];
                                if (sCodeIds.IndexOf("|") > 0)
                                    arrCodes = sCodeIds.Split('|');
                                else
                                    arrCodes[0] = sCodeIds;

                                for (int i = 0; i < arrCodes.Length; i++)
                                {
                                    sTemp = arrCodes[i].Trim();
                                    arrAttributes = new string[1];
                                    if (sTemp.IndexOf("_") > 0)
                                        arrAttributes = sTemp.Split('_');
                                    else
                                        arrAttributes[0] = sTemp;

                                    objNewElm = p_objXmlDoc.CreateElement("FieldToDisplay");
                                    objNewElm.SetAttribute("id", arrAttributes[0]);
                                    objNewElm.SetAttribute("name", arrAttributes[1]);
                                    objNewElm.SetAttribute("itemtype", "1");
                                    objNewElm.SetAttribute("suppflag", arrAttributes[2]);
                                    objNewElm.SetAttribute("querytype", arrAttributes[3]);

                                    objFldsToDisp.AppendChild(objNewElm);
                                }
                            }
                        }
                    }

                    if (iViewId == 0)
                    {
                        if (objFirstAccessStep3.InnerText == "true")
                        {


                            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='SrchList']");
                            objFldsToDisp = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='FldsToDisp']");
                            if (objElm != null)
                            {
                                sCodeIds = objElm.InnerText;
                                if (sCodeIds.Trim() != "")
                                {
                                    arrCodes = new string[1];
                                    if (sCodeIds.IndexOf("|") > 0)
                                        arrCodes = sCodeIds.Split('|');
                                    else
                                        arrCodes[0] = sCodeIds;

                                    for (int i = 0; i < arrCodes.Length; i++)
                                    {
                                        sTemp = arrCodes[i].Trim();
                                        arrAttributes = new string[1];
                                        if (sTemp.IndexOf("_") > 0)
                                            arrAttributes = sTemp.Split('_');
                                        else
                                            arrAttributes[0] = sTemp;

                                        objNewElm = p_objXmlDoc.CreateElement("FieldToDisplay");
                                        objNewElm.SetAttribute("id", arrAttributes[0]);
                                        objNewElm.SetAttribute("name", arrAttributes[1]);
                                        objNewElm.SetAttribute("itemtype", "0");
                                        objNewElm.SetAttribute("suppflag", arrAttributes[2]);
                                        objNewElm.SetAttribute("querytype", arrAttributes[3]);

                                        objFldsToDisp.AppendChild(objNewElm);
                                    }
                                }
                            }
                        }
                    }

                }

                return p_objXmlDoc;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {

                throw new RMAppException(Globalization.GetString("SearchWizard.Get.GetErr", m_iClientId), p_objEx);
            }
            finally
            {
                if (objRdr != null)
                {
                    objRdr.Dispose();
                }
                if (objRdrSupp != null)
                {
                    objRdrSupp.Dispose();
                }
                if (objCache != null)
                {
                    objCache.Dispose();
                }
                objElm = null;
                objNewElm = null;
                objParentSrch = null;
                objParentDisp = null;
                objSys = null;
                objAvlSrch = null;
                objAvlDisp = null;
                objFldsToSrch = null;
                objFldsToDisp = null;
                objFirstAccessStep2 = null;
                objFirstAccessStep3 = null;

            }
        }


        /// <summary>
        /// to meet the r5 needs
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <returns></returns>
        public XmlDocument GetStep2n3(XmlDocument p_objXmlDoc)
        {
            int iViewId = 0;
            int iCatId = 0;
            int iFieldId = 0;
            int iTableId = 0;
            string sSQL = "";
            string sFieldName = "";
            string sFieldType = "";
            string sTableName = "";

            bool bUseEnhPolForGL = false;
            bool bUseEnhPolForAL = false;
            bool bUseEnhPolForPC = false;
            bool bUseEnhPolForWC = false;

            const int LOBFORGC = 241;
            const int LOBFORWC = 243;
            const int LOBFORVA = 242;
            const int LOBFORPC = 845;
            ColLobSettings objLobSettings = null;


            XmlElement objElm = null;
            XmlElement objNewElm = null;
            XmlElement objParentSrch = null;
            XmlElement objParentDisp = null;
            DbReader objRdr = null;
            DbReader objRdrSupp = null;
            SysSettings objSys = null;
            LocalCache objCache = null;
            XmlElement objAvlSrch = null;
            XmlElement objAvlDisp = null;
            XmlElement objFldsToSrch = null;
            XmlElement objFldsToDisp = null;
            string sCatName = "";
            XmlElement objChkDisplay = null;
            ArrayList sMultiCurr = new ArrayList();

            XmlElement objFirstAccessStep2 = null;
            XmlElement objFirstAccessStep3 = null;
            string sCodeIds = "";
            string[] arrCodes = { "" };
            string[] arrAttributes = { "" };
            string sTemp = "";
            bool bUseMulAddresses = false;
            bool bUseEntityApproval = false;
            string sFieldTable = string.Empty;
            List<int> arrAddressFields = new List<int>();
            bool bAddressField = false;

            string sLangCode = string.Empty;
            const string SearchKeyword = "srh";
            string sPageId = string.Empty;
            Dictionary<string, string> strDictParams2n3 = new Dictionary<string, string>();
            Dictionary<string, string> strDictResourceValues = new Dictionary<string, string>();
            string sResourceVal = string.Empty;
            int iLangCode = 0;
            StringBuilder sql = null;

            try
            {
                sLangCode = ((XmlElement)p_objXmlDoc.SelectSingleNode("//LangId")).InnerText;
                objElm = ((XmlElement)p_objXmlDoc.SelectSingleNode("//PageId"));
                if (objElm != null)
                    sPageId = objElm.InnerText;
                iLangCode = Convert.ToInt32(sLangCode);
                objSys = new SysSettings(m_sConnStr, m_iClientId, configKeys, connectionStrings);//dvatsa

                objLobSettings = new ColLobSettings(m_sConnStr, m_iClientId);
                bUseEnhPolForAL = objLobSettings[LOBFORVA].UseEnhPolFlag == -1 ? true : false;
                bUseEnhPolForGL = objLobSettings[LOBFORGC].UseEnhPolFlag == -1 ? true : false;
                bUseEnhPolForPC = objLobSettings[LOBFORPC].UseEnhPolFlag == -1 ? true : false;
                bUseEnhPolForWC = objLobSettings[LOBFORWC].UseEnhPolFlag == -1 ? true : false;


                bUseMulAddresses = objSys.UseMultipleAddresses;
                bUseEntityApproval = objSys.UseEntityApproval;

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//ViewID");
                if (objElm != null)
                    iViewId = Conversion.ConvertStrToInteger(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SelectedSearchTypeId");
                if (objElm != null)
                    iCatId = Conversion.ConvertStrToInteger(objElm.InnerText);
                objAvlSrch = (XmlElement)p_objXmlDoc.SelectSingleNode("//FldsAvlSrch");
                objAvlDisp = (XmlElement)p_objXmlDoc.SelectSingleNode("//FldsAvlDisp");
                objChkDisplay = (XmlElement)p_objXmlDoc.SelectSingleNode("//ChkDisplay");
                if (!strDictParams2n3.ContainsKey("PageId"))
                    strDictParams2n3.Add("PageId", sPageId);
                sSQL = string.Format("SELECT RESOURCE_KEY, RESOURCE_VALUE FROM LOCAL_RESOURCE WHERE PAGE_ID=~PageId~ AND LANGUAGE_ID={0}", Convert.ToInt32(iLangCode));
                objRdr = DbFactory.ExecuteReader(m_sViewConnString, sSQL.ToString(), strDictParams2n3);
                while (objRdr.Read())
                {
                    strDictResourceValues.Add(Conversion.ConvertObjToStr(objRdr.GetValue(0)), Conversion.ConvertObjToStr(objRdr.GetValue(1)));
                }
                objRdr.Close();
                if (iCatId != 20)
                {

                    sSQL = "SELECT DISPLAY_CAT,FIELD_ID,FIELD_DESC,FIELD_TYPE,FIELD_TABLE,FIELD_NAME FROM SEARCH_DICTIONARY WHERE CAT_ID = " + iCatId;

                    if (iCatId == 2)
                    {
                        sSQL = sSQL + "AND FIELD_TABLE != 'CLAIM' AND FIELD_TABLE != 'ADJUSTER_ENTITY' ";
                    }

                    sSQL = sSQL + " ORDER BY DISPLAY_CAT,FIELD_DESC";


                    objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                    while (objRdr.Read())
                    {

                        if (objSys.UseMultiCurrency == 0 && (objRdr.GetString("FIELD_NAME").ToString() == "CLAIM_CURRENCY_AMOUNT" || objRdr.GetString("FIELD_NAME").ToString() == "PMT_CURRENCY_AMOUNT" || objRdr.GetString("FIELD_NAME").ToString() == "PMT_CURRENCY_INVOICE_AMOUNT" || objRdr.GetString("FIELD_NAME").ToString() == "PMT_CURRENCY_AUTO_DISCOUNT" || objRdr.GetString("FIELD_NAME").ToString() == "CLAIM_CURRENCY_INVOICE_AMOUNT" || objRdr.GetString("FIELD_NAME").ToString() == "CLAIM_CURRENCY_AUTO_DISCOUNT"))
                        {
                            continue;
                        }

                        if (iCatId == 7 && objRdr.GetString("FIELD_NAME").ToString() == "IS_FIRST_FINAL")
                        {
                            continue;
                        }


                        sCatName = objRdr.GetString("DISPLAY_CAT").ToString();

                        if (sCatName == "Property Info" && iCatId == 1) //Payal
                        {
                            continue;
                        }
                        if (sCatName == "Property Information")
                        {
                            continue;
                        }

                        if ((sCatName == "Liability Info"))
                        {
                            continue;
                        }

                        sFieldType = objRdr.GetString("FIELD_TABLE").ToString();

                        if (sFieldType == "ENTITY_X_CATEGORY" && sCatName == "Entity/People Info" && !objSys.UseEntityRole)
                        {
                            continue;
                        }
                        if (objRdr.GetString("FIELD_NAME").ToString().ToUpper() == "ENTITY_APPROVAL_STATUS" && !bUseEntityApproval)
                        {
                            arrAddressFields.Add(objRdr.GetInt32("FIELD_ID"));
                            continue;
                        }
                        if ((String.Compare(sFieldType, "entity_x_addresses", true) == 0 || String.Compare(sFieldType, "address", true) == 0) && !bUseMulAddresses)
                        {
                            switch (iCatId)
                            {
                                case 3:
                                case 4:
                                case 8:
                                case 9:
                                case 10:
                                case 27:
                                    arrAddressFields.Add(objRdr.GetInt32("FIELD_ID"));
                                    continue;

                            }
                        }

                        objParentSrch = (XmlElement)objAvlSrch.SelectSingleNode("./DisplayCategory[@defaultname='" + sCatName + "']");
                        objParentDisp = (XmlElement)objAvlDisp.SelectSingleNode("./DisplayCategory[@defaultname='" + sCatName + "']");

                        sMultiCurr.Add("PMT_CURRENCY_AMOUNT");
                        sMultiCurr.Add("CLAIM_CURRENCY_AMOUNT");
                        sMultiCurr.Add("PMT_CURRENCY_INVOICE_AMOUNT");
                        sMultiCurr.Add("PMT_CURRENCY_AUTO_DISCOUNT");
                        sMultiCurr.Add("CLAIM_CURRENCY_INVOICE_AMOUNT");
                        sMultiCurr.Add("CLAIM_CURRENCY_AUTO_DISCOUNT");

                        if (!strDictParams2n3.ContainsKey("PageId"))
                            strDictParams2n3.Add("PageId", sPageId);
                        if (objParentSrch == null)
                        {

                            objParentSrch = p_objXmlDoc.CreateElement("DisplayCategory");
                            objParentSrch.SetAttribute("id", objRdr.GetInt32("FIELD_TYPE").ToString());
                            strDictResourceValues.TryGetValue(SearchKeyword + Regex.Replace(sCatName, "[^a-zA-Z0-9]+", "").Replace(" ", ""), out sResourceVal);
                            objParentSrch.SetAttribute("name", sResourceVal != null ? sResourceVal : sCatName);
                            objParentSrch.SetAttribute("defaultname", sCatName);
                            objParentSrch.SetAttribute("table", objRdr.GetString("FIELD_TABLE").ToString());
                            objAvlSrch.AppendChild(objParentSrch);
                        }
                        if (objParentDisp == null)
                        {
                            objParentDisp = p_objXmlDoc.CreateElement("DisplayCategory");
                            objParentDisp.SetAttribute("id", objRdr.GetInt32("FIELD_TYPE").ToString());
                            strDictResourceValues.TryGetValue(SearchKeyword + Regex.Replace(sCatName, "[^a-zA-Z0-9]+", "").Replace(" ", ""), out sResourceVal);
                            objParentDisp.SetAttribute("name", sResourceVal != null ? sResourceVal : sCatName);
                            objParentDisp.SetAttribute("defaultname", sCatName);
                            objParentDisp.SetAttribute("table", objRdr.GetString("FIELD_TABLE").ToString());
                            objAvlDisp.AppendChild(objParentDisp);
                        }
                        if (objRdr.GetInt32("FIELD_TYPE") != 8)
                        {
                            int iLen = sCatName.Length;
                            if (iLen > 6)
                                iLen = 6;
                            if (sCatName.Substring(0, iLen).ToUpper() == "POLICY")
                            {

                                if (bUseEnhPolForAL || bUseEnhPolForGL || bUseEnhPolForPC || bUseEnhPolForWC)
                                {
                                    if (sFieldType.Substring(sFieldType.Length - 4, 4) == "_ENH")
                                    {
                                        objNewElm = p_objXmlDoc.CreateElement("DisplayField");
                                        objNewElm.SetAttribute("id", objRdr.GetInt32("FIELD_ID").ToString());
                                        sFieldName = objRdr.GetString("FIELD_DESC").ToString();
                                        sFieldName = sFieldName.Replace("_", " ");
                                        strDictResourceValues.TryGetValue(SearchKeyword + Regex.Replace(sCatName, "[^a-zA-Z0-9]+", "").Replace(" ", "") + Regex.Replace(sFieldName, "[^a-zA-Z0-9]+", "").Replace(" ", ""), out sResourceVal);
                                        objNewElm.SetAttribute("name", sResourceVal != null ? sResourceVal : sFieldName);
                                        objNewElm.SetAttribute("suppflag", "0");
                                        objNewElm.SetAttribute("querytype", objRdr.GetInt32("FIELD_TYPE").ToString());
                                        objParentSrch.AppendChild(objNewElm);
                                        objParentDisp.AppendChild(objNewElm);
                                    }
                                }

                                if (!bUseEnhPolForAL || !bUseEnhPolForGL || !bUseEnhPolForPC || !bUseEnhPolForWC)
                                {
                                    if (sFieldType.Substring(sFieldType.Length - 4, 4) != "_ENH")
                                    {
                                        objNewElm = p_objXmlDoc.CreateElement("DisplayField");
                                        objNewElm.SetAttribute("id", objRdr.GetInt32("FIELD_ID").ToString());
                                        sFieldName = objRdr.GetString("FIELD_DESC").ToString();
                                        sFieldName = sFieldName.Replace("_", " ");
                                        strDictResourceValues.TryGetValue(SearchKeyword + Regex.Replace(sCatName, "[^a-zA-Z0-9]+", "").Replace(" ", "") + Regex.Replace(sFieldName, "[^a-zA-Z0-9]+", "").Replace(" ", ""), out sResourceVal);
                                        objNewElm.SetAttribute("name", sResourceVal != null ? sResourceVal : sFieldName);
                                        objNewElm.SetAttribute("suppflag", "0");
                                        objNewElm.SetAttribute("querytype", objRdr.GetInt32("FIELD_TYPE").ToString());
                                        objParentSrch.AppendChild(objNewElm);
                                        objParentDisp.AppendChild(objNewElm);
                                    }
                                }
                            }
                            else
                            {
                                objNewElm = p_objXmlDoc.CreateElement("DisplayField");
                                objNewElm.SetAttribute("id", objRdr.GetInt32("FIELD_ID").ToString());
                                sFieldName = objRdr.GetString("FIELD_DESC").ToString();
                                sFieldName = sFieldName.Replace("_", " ");
                                strDictResourceValues.TryGetValue(SearchKeyword + Regex.Replace(sCatName, "[^a-zA-Z0-9]+", "").Replace(" ", "") + Regex.Replace(sFieldName, "[^a-zA-Z0-9]+", "").Replace(" ", ""), out sResourceVal);
                                objNewElm.SetAttribute("name", sResourceVal != null ? sResourceVal : sFieldName);
                                objNewElm.SetAttribute("suppflag", "0");
                                objNewElm.SetAttribute("querytype", objRdr.GetInt32("FIELD_TYPE").ToString());

                                if (!sMultiCurr.Contains(objRdr.GetString("FIELD_NAME").ToString()) || objChkDisplay.InnerText == Boolean.TrueString)
                                {
                                    objParentSrch.AppendChild(objNewElm);
                                    objParentDisp.AppendChild(objNewElm);
                                }
                            }
                        }
                        else
                        {
                            sSQL = "SELECT FIELD_ID,USER_PROMPT FROM" +
                                " SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = '" + objRdr.GetString("FIELD_TABLE") + "'" +

                                " AND FIELD_TYPE <> 7 AND FIELD_TYPE <> 20 AND FIELD_TYPE <> 4 AND FIELD_TYPE <> 17 AND FIELD_TYPE<> 25 AND FIELD_TYPE<> 23 AND FIELD_TYPE<> 26 AND FIELD_TYPE<> 41 AND DELETE_FLAG <> -1" +
                                 " ORDER BY USER_PROMPT";

                            objRdrSupp = DbFactory.GetDbReader(m_sConnStr, sSQL);
                            while (objRdrSupp.Read())
                            {
                                sFieldName = objRdrSupp.GetString("USER_PROMPT");
                                sFieldName = sFieldName.Replace("_", " ");
                                iFieldId = objRdrSupp.GetInt32("FIELD_ID");
                                objNewElm = p_objXmlDoc.CreateElement("DisplayField");
                                objNewElm.SetAttribute("id", iFieldId.ToString());
                                sFieldName = sFieldName.Replace("_", " ");
                                strDictResourceValues.TryGetValue(SearchKeyword + Regex.Replace(sCatName, "[^a-zA-Z0-9]+", "").Replace(" ", "") + Regex.Replace(sFieldName, "[^a-zA-Z0-9]+", "").Replace(" ", ""), out sResourceVal);
                                objNewElm.SetAttribute("name", sResourceVal != null ? sResourceVal : sFieldName);
                                objNewElm.SetAttribute("suppflag", "-1");
                                objNewElm.SetAttribute("querytype", "null");

                                if (!sMultiCurr.Contains(objRdr.GetString("FIELD_NAME").ToString()) || objChkDisplay.InnerText == Boolean.TrueString)
                                {
                                    objParentSrch.AppendChild(objNewElm);
                                    objParentDisp.AppendChild(objNewElm);
                                }
                            }
                        }
                    }

                    objSys = null;
                }
                else
                {
                    objCache = new LocalCache(m_sConnStr, m_iClientId, configKeys, connectionStrings);
                    objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AdmTableSelectedId");
                    if (objElm != null)
                        iTableId = Conversion.ConvertStrToInteger(objElm.InnerText);
                    sTableName = objCache.GetTableName(iTableId);
                    objCache.Dispose();


                    objParentSrch = (XmlElement)objAvlSrch.SelectSingleNode("./DisplayCategory[@defaultname='" + sTableName + "']");
                    objParentDisp = (XmlElement)objAvlDisp.SelectSingleNode("./DisplayCategory[@defaultname='" + sTableName + "']");


                    if (objParentSrch == null)
                    {
                        objParentSrch = p_objXmlDoc.CreateElement("DisplayCategory");
                        objParentSrch.SetAttribute("id", iTableId.ToString());

                        strDictResourceValues.TryGetValue(SearchKeyword + Regex.Replace(sTableName, "[^a-zA-Z0-9]+", "").Replace(" ", ""), out sResourceVal);
                        objParentSrch.SetAttribute("name", sResourceVal != null ? sResourceVal : sTableName);

                        objParentSrch.SetAttribute("defaultname", sTableName);
                        objAvlSrch.AppendChild(objParentSrch);
                    }
                    if (objParentDisp == null)
                    {
                        objParentDisp = p_objXmlDoc.CreateElement("DisplayCategory");
                        objParentDisp.SetAttribute("id", iTableId.ToString());

                        strDictResourceValues.TryGetValue(SearchKeyword + Regex.Replace(sTableName, "[^a-zA-Z0-9]+", "").Replace(" ", ""), out sResourceVal);
                        objParentDisp.SetAttribute("name", sResourceVal != null ? sResourceVal : sTableName);

                        objParentDisp.SetAttribute("defaultname", sTableName);
                        objAvlDisp.AppendChild(objParentDisp);
                    }

                    sSQL = "SELECT FIELD_ID,USER_PROMPT, SUPP_TABLE_NAME, FIELD_TYPE FROM" +
                        " SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = '" + sTableName + "'" +
                        " AND FIELD_TYPE <> 7 AND FIELD_TYPE <> 20 " +
                        " AND FIELD_TYPE<> 17 AND FIELD_TYPE<> 25 AND FIELD_TYPE<> 23 AND FIELD_TYPE<> 26 AND FIELD_TYPE<> 41 AND DELETE_FLAG <> -1 ORDER BY USER_PROMPT";

                    objRdrSupp = DbFactory.GetDbReader(m_sConnStr, sSQL);
                    while (objRdrSupp.Read())
                    {
                        sFieldName = objRdrSupp.GetString("USER_PROMPT");
                        sFieldName = sFieldName.Replace("_", " ");
                        iFieldId = objRdrSupp.GetInt32("FIELD_ID");
                        objNewElm = p_objXmlDoc.CreateElement("DisplayField");
                        objNewElm.SetAttribute("id", iFieldId.ToString());

                        strDictResourceValues.TryGetValue(SearchKeyword + Regex.Replace(objRdrSupp.GetString("SUPP_TABLE_NAME"), "[^a-zA-Z0-9]+", "").Replace(" ", "") + Regex.Replace(sFieldName, "[^a-zA-Z0-9]+", "").Replace(" ", ""), out sResourceVal);
                        objNewElm.SetAttribute("name", sResourceVal != null ? sResourceVal : sFieldName);

                        objNewElm.SetAttribute("suppflag", "-1");
                        objNewElm.SetAttribute("querytype", objRdrSupp.GetInt32("FIELD_TYPE").ToString());
                        objParentSrch.AppendChild(objNewElm);
                        objParentDisp.AppendChild(objNewElm);
                    }
                }

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//Label2");
                objFirstAccessStep2 = (XmlElement)p_objXmlDoc.SelectSingleNode("//Step2FirstAccess");
                objFirstAccessStep3 = (XmlElement)p_objXmlDoc.SelectSingleNode("//Step4FirstAccess");

                if (iViewId > 0 || iViewId <= -100)
                {
                    if (objFirstAccessStep2.InnerText == "true" || objFirstAccessStep3.InnerText == "true")
                    {
                        if (objElm.InnerText == p_objXmlDoc.SelectSingleNode("//OriginalType").InnerText)
                        {
                            if (!(iCatId == 20 && p_objXmlDoc.SelectSingleNode("//Label3").InnerText == "changed"))
                            {
                                objFldsToDisp = (XmlElement)p_objXmlDoc.SelectSingleNode("//FldsToDisp");
                                objFldsToSrch = (XmlElement)p_objXmlDoc.SelectSingleNode("//FldsToSrch");
                                sql = new StringBuilder();
                                sql = sql.Append("SELECT SEARCH_VIEW_DEF.SEQ_NUM AS SEQNUM, SEARCH_VIEW_DEF.FIELD_ID,USER_PROMPT FIELD_DESC, ITEM_TYPE, SUPP_FIELD_FLAG, QUERY_FIELD_TYPE, SEARCH_VIEW_DEF.IS_REQUIRED  ");
                                if (iCatId != 20)
                                {
                                    sql = sql.Append(",'' DISPLAY_CAT ");
                                }
                                sql = sql.Append(" FROM SEARCH_VIEW_DEF ");
                                sql = sql.Append(" JOIN SUPP_DICTIONARY ON SEARCH_VIEW_DEF.FIELD_ID=SUPP_DICTIONARY.FIELD_ID AND SUPP_FIELD_FLAG=-1 AND DELETE_FLAG <> -1");

                                sql = sql.AppendFormat(" AND SEARCH_VIEW_DEF.VIEW_ID ={0}", iViewId);

                                if (iCatId != 20)
                                {

                                    sql = sql.Append(" UNION SELECT SEARCH_VIEW_DEF.SEQ_NUM AS SEQNUM, SEARCH_VIEW_DEF.FIELD_ID, FIELD_DESC, ITEM_TYPE, SUPP_FIELD_FLAG, QUERY_FIELD_TYPE , SEARCH_VIEW_DEF.IS_REQUIRED , SEARCH_DICTIONARY.DISPLAY_CAT ");
                                    sql = sql.Append(" FROM SEARCH_VIEW_DEF, SEARCH_DICTIONARY");
                                    sql = sql.AppendFormat(" WHERE SEARCH_VIEW_DEF.FIELD_ID=SEARCH_DICTIONARY.FIELD_ID AND SUPP_FIELD_FLAG=0 AND SEARCH_VIEW_DEF.VIEW_ID ={0} ", iViewId);
                                }
                                sql = sql.Append(" ORDER BY SEQNUM");
                                objRdr = DbFactory.GetDbReader(m_sConnStr, sql.ToString());
                                sFieldName = "";
                                while (objRdr.Read())
                                {

                                    if (!bUseMulAddresses)
                                    {
                                        bAddressField = false;
                                        switch (iCatId)
                                        {
                                            case 3:
                                            case 4:
                                            case 8:
                                            case 9:
                                            case 10:

                                            case 27:
                                                foreach (int iAddressFieldId in arrAddressFields)
                                                {
                                                    if (iAddressFieldId == objRdr.GetInt32("FIELD_ID"))
                                                    {
                                                        bAddressField = true;
                                                        break;
                                                    }
                                                }
                                                if (bAddressField)
                                                { continue; }
                                                break;

                                        }
                                    }

                                    if (objRdr.GetInt32("ITEM_TYPE") == 0 && objFirstAccessStep2.InnerText == "true")
                                    {
                                        objNewElm = p_objXmlDoc.CreateElement("FieldToSearch");
                                        objNewElm.SetAttribute("id", objRdr.GetInt32("FIELD_ID").ToString());
                                        sFieldName = objRdr.GetString("FIELD_DESC").ToString();
                                        sFieldName = sFieldName.Replace("_", " ");
                                        if (iCatId != 20)
                                        {
                                            if (!string.IsNullOrEmpty(objRdr.GetString("DISPLAY_CAT")) && objRdr.GetString("DISPLAY_CAT") != null && iCatId != 20)
                                            {
                                                sCatName = (iCatId != 20 ? objRdr.GetString("DISPLAY_CAT") : sTableName);
                                                strDictResourceValues.TryGetValue(SearchKeyword + Regex.Replace(sCatName, "[^a-zA-Z0-9]+", "").Replace(" ", "") + Regex.Replace(sFieldName, "[^a-zA-Z0-9]+", "").Replace(" ", ""), out sResourceVal);
                                            }
                                            else
                                            {
                                                sResourceVal = null;
                                            }
                                        }
                                        else
                                        {
                                            sCatName = (iCatId != 20 ? objRdr.GetString("DISPLAY_CAT") : sTableName);
                                            strDictResourceValues.TryGetValue(SearchKeyword + Regex.Replace(sCatName, "[^a-zA-Z0-9]+", "").Replace(" ", "") + Regex.Replace(sFieldName, "[^a-zA-Z0-9]+", "").Replace(" ", ""), out sResourceVal);
                                        }

                                        objNewElm.SetAttribute("name", sResourceVal != null ? sResourceVal : sFieldName);
                                        objNewElm.SetAttribute("itemtype", objRdr.GetInt32("ITEM_TYPE").ToString());
                                        objNewElm.SetAttribute("suppflag", objRdr.GetInt32("SUPP_FIELD_FLAG").ToString());
                                        objNewElm.SetAttribute("required", objRdr.GetInt16("IS_REQUIRED").ToString());

                                        if (objRdr.GetInt32("SUPP_FIELD_FLAG") != -1)
                                            objNewElm.SetAttribute("querytype", objRdr.GetInt32("QUERY_FIELD_TYPE").ToString());
                                        else
                                            objNewElm.SetAttribute("querytype", "null");
                                        objFldsToSrch.AppendChild(objNewElm);


                                    }
                                    else if (objRdr.GetInt32("ITEM_TYPE") != 0 && objFirstAccessStep3.InnerText == "true")
                                    {
                                        objNewElm = p_objXmlDoc.CreateElement("FieldToDisplay");
                                        objNewElm.SetAttribute("id", objRdr.GetInt32("FIELD_ID").ToString());
                                        sFieldName = objRdr.GetString("FIELD_DESC").ToString();
                                        sFieldName = sFieldName.Replace("_", " ");
                                        if (iCatId != 20)
                                        {
                                            if (!string.IsNullOrEmpty(objRdr.GetString("DISPLAY_CAT")) && objRdr.GetString("DISPLAY_CAT") != null && iCatId != 20)
                                            {
                                                sCatName = (iCatId != 20 ? objRdr.GetString("DISPLAY_CAT") : sTableName);
                                                strDictResourceValues.TryGetValue(SearchKeyword + Regex.Replace(sCatName, "[^a-zA-Z0-9]+", "").Replace(" ", "") + Regex.Replace(sFieldName, "[^a-zA-Z0-9]+", "").Replace(" ", ""), out sResourceVal);
                                            }
                                            else
                                            {
                                                sResourceVal = null;
                                            }
                                        }
                                        else
                                        {
                                            sCatName = (iCatId != 20 ? objRdr.GetString("DISPLAY_CAT") : sTableName);
                                            strDictResourceValues.TryGetValue(SearchKeyword + Regex.Replace(sCatName, "[^a-zA-Z0-9]+", "").Replace(" ", "") + Regex.Replace(sFieldName, "[^a-zA-Z0-9]+", "").Replace(" ", ""), out sResourceVal);
                                        }


                                        objNewElm.SetAttribute("name", sResourceVal != null ? sResourceVal : sFieldName);
                                        objNewElm.SetAttribute("itemtype", objRdr.GetInt32("ITEM_TYPE").ToString());
                                        objNewElm.SetAttribute("suppflag", objRdr.GetInt32("SUPP_FIELD_FLAG").ToString());
                                        objNewElm.SetAttribute("required", objRdr.GetInt16("IS_REQUIRED").ToString());

                                        if (objRdr.GetInt32("SUPP_FIELD_FLAG") != -1)
                                            objNewElm.SetAttribute("querytype", objRdr.GetInt32("QUERY_FIELD_TYPE").ToString());
                                        else
                                            objNewElm.SetAttribute("querytype", "null");
                                        objFldsToDisp.AppendChild(objNewElm);
                                    }
                                    sFieldName = "";
                                }
                            }
                        }
                    }
                }

                if (objElm.InnerText == p_objXmlDoc.SelectSingleNode("//OriginalType").InnerText)
                {

                    if (objFirstAccessStep2.InnerText == "false")
                    {
                        objFldsToSrch = (XmlElement)p_objXmlDoc.SelectSingleNode("//FldsToSrch");
                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SrchList");
                        if (objElm != null)
                        {
                            sCodeIds = objElm.InnerText;
                            if (sCodeIds.Trim() != "")
                            {
                                arrCodes = new string[1];
                                if (sCodeIds.IndexOf("|") > 0)
                                    arrCodes = sCodeIds.Split('|');
                                else
                                    arrCodes[0] = sCodeIds;

                                for (int i = 0; i < arrCodes.Length; i++)
                                {
                                    sTemp = arrCodes[i].Trim();
                                    arrAttributes = new string[1];
                                    if (sTemp.IndexOf("_") > 0)
                                        arrAttributes = sTemp.Split('_');
                                    else
                                        arrAttributes[0] = sTemp;

                                    objNewElm = p_objXmlDoc.CreateElement("FieldToSearch");
                                    objNewElm.SetAttribute("id", arrAttributes[0]);
                                    objNewElm.SetAttribute("name", arrAttributes[1]);
                                    objNewElm.SetAttribute("itemtype", "0");
                                    objNewElm.SetAttribute("required", "0");

                                    objNewElm.SetAttribute("suppflag", arrAttributes[2]);
                                    objNewElm.SetAttribute("querytype", arrAttributes[3]);

                                    objFldsToSrch.AppendChild(objNewElm);
                                }
                            }
                        }
                    }
                    if (objFirstAccessStep3.InnerText == "false")
                    {

                        objFldsToDisp = (XmlElement)p_objXmlDoc.SelectSingleNode("//FldsToDisp");
                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//DispList");
                        if (objElm != null)
                        {
                            sCodeIds = objElm.InnerText;
                            if (sCodeIds.Trim() != "")
                            {
                                arrCodes = new string[1];
                                if (sCodeIds.IndexOf("|") > 0)
                                    arrCodes = sCodeIds.Split('|');
                                else
                                    arrCodes[0] = sCodeIds;

                                for (int i = 0; i < arrCodes.Length; i++)
                                {
                                    sTemp = arrCodes[i].Trim();
                                    arrAttributes = new string[1];
                                    if (sTemp.IndexOf("_") > 0)
                                        arrAttributes = sTemp.Split('_');
                                    else
                                        arrAttributes[0] = sTemp;

                                    objNewElm = p_objXmlDoc.CreateElement("FieldToDisplay");
                                    objNewElm.SetAttribute("id", arrAttributes[0]);
                                    objNewElm.SetAttribute("name", arrAttributes[1]);
                                    objNewElm.SetAttribute("itemtype", "1");
                                    objNewElm.SetAttribute("required", "0");

                                    objNewElm.SetAttribute("suppflag", arrAttributes[2]);
                                    objNewElm.SetAttribute("querytype", arrAttributes[3]);

                                    objFldsToDisp.AppendChild(objNewElm);
                                }
                            }
                        }
                    }
                    if (iViewId == 0)
                    {
                        if (objFirstAccessStep3.InnerText == "true")
                        {
                            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SrchList");
                            objFldsToDisp = (XmlElement)p_objXmlDoc.SelectSingleNode("//FldsToDisp");
                            if (objElm != null)
                            {
                                sCodeIds = objElm.InnerText;
                                if (sCodeIds.Trim() != "")
                                {
                                    arrCodes = new string[1];
                                    if (sCodeIds.IndexOf("|") > 0)
                                        arrCodes = sCodeIds.Split('|');
                                    else
                                        arrCodes[0] = sCodeIds;

                                    for (int i = 0; i < arrCodes.Length; i++)
                                    {
                                        sTemp = arrCodes[i].Trim();
                                        arrAttributes = new string[1];
                                        if (sTemp.IndexOf("_") > 0)
                                            arrAttributes = sTemp.Split('_');
                                        else
                                            arrAttributes[0] = sTemp;

                                        objNewElm = p_objXmlDoc.CreateElement("FieldToDisplay");
                                        objNewElm.SetAttribute("id", arrAttributes[0]);
                                        objNewElm.SetAttribute("name", arrAttributes[1]);
                                        objNewElm.SetAttribute("itemtype", "0");
                                        objNewElm.SetAttribute("required", "0");

                                        objNewElm.SetAttribute("suppflag", arrAttributes[2]);
                                        objNewElm.SetAttribute("querytype", arrAttributes[3]);

                                        objFldsToDisp.AppendChild(objNewElm);
                                    }
                                }
                            }
                        }
                    }
                }

                return p_objXmlDoc;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {

                throw new RMAppException(Globalization.GetString("SearchWizard.Get.GetErr", m_iClientId), p_objEx);
            }
            finally
            {
                if (objRdr != null)
                {
                    objRdr.Dispose();
                }
                if (objRdrSupp != null)
                {
                    objRdrSupp.Dispose();
                }
                if (objCache != null)
                {
                    objCache.Dispose();
                }
                objElm = null;
                objNewElm = null;
                objParentSrch = null;
                objParentDisp = null;
                objSys = null;
                objAvlSrch = null;
                objAvlDisp = null;
                objFldsToSrch = null;
                objFldsToDisp = null;
                objFirstAccessStep2 = null;
                objFirstAccessStep3 = null;

            }
        }


        /// <summary>
        /// Populates the tab for Users and Groups
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml structure document</param>
        /// <returns>Xml Document with Data</returns>
        public XmlDocument GetStep4_Old(XmlDocument p_objXmlDoc)
        {
            string sSQL = "";
            int iCatId = 0;
            int iViewId = 0;
            XmlElement objElm = null;
            XmlElement objRowTxt = null;
            DbReader objRdr = null;

            XmlElement objPrevType = null;
            XmlElement objCurrType = null;
            XmlElement objFirstAccess = null;
            string sCodeIds = "";
            string[] arrCodes = { "" };
            string[] arrAttributes = { "" };
            string sTemp = "";

            try
            {

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//ViewID");
                if (objElm != null)
                    iViewId = Conversion.ConvertStrToInteger(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='SearchType']/level[@selected='1']");
                if (objElm != null)
                    iCatId = Conversion.ConvertStrToInteger(objElm.GetAttribute("id"));

                LoadGroupUserList(p_objXmlDoc);

                objPrevType = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='OriginalType']");
                objCurrType = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='Label2']");
                objFirstAccess = (XmlElement)p_objXmlDoc.SelectSingleNode("//Step5/control[@name='FirstAccess']");


                if (iViewId > 0)
                {
                    if (objFirstAccess.InnerText == "true" && objPrevType.InnerText == objCurrType.InnerText)
                    {
                        if (!(iCatId == 20 && p_objXmlDoc.SelectSingleNode("//control[@name='Label3']").InnerText == "changed"))
                        {
                            sSQL = "SELECT * FROM SEARCH_VIEW_PERM WHERE VIEW_ID = " + iViewId + " AND USER_ID = 0 AND GROUP_ID = 0";
                            objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                            if (objRdr.Read())
                            {
                                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='AllUsers']");
                                if (objElm != null)
                                    objElm.SetAttribute("selected", "1");
                            }
                            else
                            {
                                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='SelectUsers']");
                                if (objElm != null)
                                    objElm.SetAttribute("selected", "1");

                                sSQL = "SELECT * FROM SEARCH_VIEW_PERM WHERE VIEW_ID = " + iViewId;
                                objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                                while (objRdr.Read())
                                {
                                    if (objRdr.GetInt32("USER_ID") != 0)
                                    {
                                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='UsersPermitted']/listrow");
                                        XmlElement objNewElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='Users']/listrow/rowtext[@id='" + objRdr.GetInt32("USER_ID").ToString() + "']");
                                        if (objNewElm != null)
                                        {
                                            objRowTxt = p_objXmlDoc.CreateElement("rowtext");
                                            objRowTxt.SetAttribute("type", "user");
                                            objRowTxt.SetAttribute("id", objRdr.GetInt32("USER_ID").ToString());
                                            objRowTxt.SetAttribute("title", objNewElm.GetAttribute("title"));
                                            objElm.AppendChild(objRowTxt);
                                            objNewElm = null;
                                        }
                                    }
                                    else if (objRdr.GetInt32("GROUP_ID") != 0)
                                    {
                                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='GroupsPermitted']/listrow");
                                        XmlElement objNewElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='Groups']/listrow/rowtext[@id='" + objRdr.GetInt32("GROUP_ID").ToString() + "']");
                                        if (objNewElm != null)
                                        {
                                            objRowTxt = p_objXmlDoc.CreateElement("rowtext");
                                            objRowTxt.SetAttribute("type", "group");
                                            objRowTxt.SetAttribute("id", objRdr.GetInt32("GROUP_ID").ToString());
                                            objRowTxt.SetAttribute("title", objNewElm.GetAttribute("title"));
                                            objElm.AppendChild(objRowTxt);
                                            objNewElm = null;
                                        }
                                    }
                                }
                                objRdr.Dispose();
                            }
                        }
                        else
                        {
                            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='AllUsers']");
                            if (objElm != null)
                                objElm.SetAttribute("selected", "1");
                        }
                    }
                    else if (objFirstAccess.InnerText == "false" && objPrevType.InnerText == objCurrType.InnerText)
                    {

                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='UsersPermitted']/listrow");
                        XmlElement objNewElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='UserGroupList']");
                        if (objNewElm != null)
                        {
                            sCodeIds = objNewElm.InnerText;
                            if (sCodeIds.Trim() != "")
                            {
                                arrCodes = new string[1];
                                if (sCodeIds.IndexOf("|") > 0)
                                    arrCodes = sCodeIds.Split('|');
                                else
                                    arrCodes[0] = sCodeIds;

                                for (int i = 0; i < arrCodes.Length; i++)
                                {
                                    sTemp = arrCodes[i].Trim();
                                    arrAttributes = new string[1];
                                    if (sTemp.IndexOf("_") > 0)
                                        arrAttributes = sTemp.Split('_');
                                    else
                                        arrAttributes[0] = sTemp;

                                    objRowTxt = p_objXmlDoc.CreateElement("rowtext");
                                    objRowTxt.SetAttribute("type", arrAttributes[0]);
                                    objRowTxt.SetAttribute("id", arrAttributes[1]);
                                    objRowTxt.SetAttribute("title", arrAttributes[2]);

                                    objElm.AppendChild(objRowTxt);
                                }
                            }
                        }
                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='AllUsers']");
                        if (objElm.InnerText == "SelectUsers")
                            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='SelectUsers']");
                        if (objElm != null)
                            objElm.SetAttribute("selected", "1");
                    }
                    else
                    {
                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='AllUsers']");
                        if (objElm != null)
                            objElm.SetAttribute("selected", "1");
                    }
                }

                else if (objFirstAccess.InnerText == "false" && objPrevType.InnerText == objCurrType.InnerText)
                {
                    objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='UsersPermitted']/listrow");
                    XmlElement objNewElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='UserGroupList']");
                    if (objNewElm != null)
                    {
                        sCodeIds = objNewElm.InnerText;
                        if (sCodeIds.Trim() != "")
                        {
                            arrCodes = new string[1];
                            if (sCodeIds.IndexOf("|") > 0)
                                arrCodes = sCodeIds.Split('|');
                            else
                                arrCodes[0] = sCodeIds;

                            for (int i = 0; i < arrCodes.Length; i++)
                            {
                                sTemp = arrCodes[i].Trim();
                                arrAttributes = new string[1];
                                if (sTemp.IndexOf("_") > 0)
                                    arrAttributes = sTemp.Split('_');
                                else
                                    arrAttributes[0] = sTemp;

                                objRowTxt = p_objXmlDoc.CreateElement("rowtext");
                                objRowTxt.SetAttribute("type", arrAttributes[0]);
                                objRowTxt.SetAttribute("id", arrAttributes[1]);
                                objRowTxt.SetAttribute("title", arrAttributes[2]);

                                objElm.AppendChild(objRowTxt);
                            }
                        }
                    }
                    objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='AllUsers']");
                    if (objElm.InnerText == "SelectUsers")
                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='SelectUsers']");
                    if (objElm != null)
                        objElm.SetAttribute("selected", "1");
                }
                else
                {
                    objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='AllUsers']");
                    if (objElm != null)
                        objElm.SetAttribute("selected", "1");
                }
                return p_objXmlDoc;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SearchWizard.Get.GetErr", m_iClientId), p_objEx);//dvatsa
            }
            finally
            {
                objElm = null;
                objRowTxt = null;
                objPrevType = null;
                objCurrType = null;
                objFirstAccess = null;
                if (objRdr != null)
                {
                    objRdr.Dispose();
                }
            }
        }

        /// <summary>
        /// Created By Parijat --Inorder to meet the R5 needs
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <returns></returns>
        public XmlDocument GetStep4(XmlDocument p_objXmlDoc)
        {
            string sSQL = "";
            int iCatId = 0;
            int iViewId = 0;
            XmlElement objElm = null;
            XmlElement objRowTxt = null;
            DbReader objRdr = null;

            XmlElement objPrevType = null;
            XmlElement objCurrType = null;
            XmlElement objFirstAccess = null;
            string sCodeIds = "";
            string[] arrCodes = { "" };
            string[] arrAttributes = { "" };
            string sTemp = "";

            try
            {

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//ViewID");
                if (objElm != null)
                    iViewId = Conversion.ConvertStrToInteger(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SelectedSearchTypeId");
                if (objElm != null)
                    iCatId = Conversion.ConvertStrToInteger(objElm.InnerText);

                LoadGroupUserList(p_objXmlDoc);

                objPrevType = (XmlElement)p_objXmlDoc.SelectSingleNode("//OriginalType");
                objCurrType = (XmlElement)p_objXmlDoc.SelectSingleNode("//Label2");
                objFirstAccess = (XmlElement)p_objXmlDoc.SelectSingleNode("//Step5FirstAccess");

                if (iViewId > 0 || iViewId <= -100)
                {
                    if (objFirstAccess.InnerText == "true" && objPrevType.InnerText == objCurrType.InnerText)
                    {
                        if (!(iCatId == 20 && p_objXmlDoc.SelectSingleNode("//Label3").InnerText == "changed"))
                        {
                            sSQL = "SELECT * FROM SEARCH_VIEW_PERM WHERE VIEW_ID = " + iViewId + " AND USER_ID = 0 AND GROUP_ID = 0";
                            objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                            if (objRdr.Read())
                            {
                                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AllUsersSelected");
                                if (objElm != null)
                                    objElm.InnerText = "1";
                            }
                            else
                            {
                                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SelectUsersSelected");
                                if (objElm != null)
                                    objElm.InnerText = "1";


                                sSQL = "SELECT * FROM SEARCH_VIEW_PERM WHERE VIEW_ID = " + iViewId;
                                objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                                while (objRdr.Read())
                                {
                                    if (objRdr.GetInt32("USER_ID") != 0)
                                    {
                                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//UsersPermitted/listrow");
                                        XmlElement objNewElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//Users/listrow/rowtext[@id='" + objRdr.GetInt32("USER_ID").ToString() + "']");
                                        if (objNewElm != null)
                                        {
                                            objRowTxt = p_objXmlDoc.CreateElement("rowtext");
                                            objRowTxt.SetAttribute("type", "user");
                                            objRowTxt.SetAttribute("id", objRdr.GetInt32("USER_ID").ToString());
                                            objRowTxt.SetAttribute("title", objNewElm.GetAttribute("title"));
                                            objElm.AppendChild(objRowTxt);
                                            objNewElm = null;
                                        }
                                    }
                                    else if (objRdr.GetInt32("GROUP_ID") != 0)
                                    {
                                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//GroupsPermitted/listrow");
                                        XmlElement objNewElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//Groups/listrow/rowtext[@id='" + objRdr.GetInt32("GROUP_ID").ToString() + "']");
                                        if (objNewElm != null)
                                        {
                                            objRowTxt = p_objXmlDoc.CreateElement("rowtext");
                                            objRowTxt.SetAttribute("type", "group");
                                            objRowTxt.SetAttribute("id", objRdr.GetInt32("GROUP_ID").ToString());
                                            objRowTxt.SetAttribute("title", objNewElm.GetAttribute("title"));
                                            objElm.AppendChild(objRowTxt);
                                            objNewElm = null;
                                        }
                                    }
                                }
                                objRdr.Dispose();
                            }
                        }
                        else
                        {
                            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AllUsersSelected");
                            if (objElm != null)
                                objElm.InnerText = "1";
                        }
                    }
                    else if (objFirstAccess.InnerText == "false" && objPrevType.InnerText == objCurrType.InnerText)
                    {

                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//UsersPermitted/listrow");
                        XmlElement objNewElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//UserGroupList");
                        if (objNewElm != null)
                        {
                            sCodeIds = objNewElm.InnerText;
                            if (sCodeIds.Trim() != "")
                            {
                                arrCodes = new string[1];
                                if (sCodeIds.IndexOf("|") > 0)
                                    arrCodes = sCodeIds.Split('|');
                                else
                                    arrCodes[0] = sCodeIds;

                                for (int i = 0; i < arrCodes.Length; i++)
                                {
                                    sTemp = arrCodes[i].Trim();
                                    arrAttributes = new string[1];
                                    if (sTemp.IndexOf("_") > 0)
                                        arrAttributes = sTemp.Split('_');
                                    else
                                        arrAttributes[0] = sTemp;

                                    objRowTxt = p_objXmlDoc.CreateElement("rowtext");
                                    objRowTxt.SetAttribute("type", arrAttributes[0]);
                                    objRowTxt.SetAttribute("id", arrAttributes[1]);
                                    objRowTxt.SetAttribute("title", arrAttributes[2]);

                                    objElm.AppendChild(objRowTxt);
                                }
                            }
                        }
                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AllUsers");
                        if (objElm.InnerText == "SelectUsers")
                            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SelectUsersSelected");
                        else
                            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AllUsersSelected");

                        if (objElm != null)
                            objElm.InnerText = "1";
                    }
                    else
                    {
                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AllUsersSelected");
                        if (objElm != null)
                            objElm.InnerText = "1";
                    }
                }
                else if (objFirstAccess.InnerText == "false" && objPrevType.InnerText == objCurrType.InnerText)
                {
                    objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//UsersPermitted/listrow");
                    XmlElement objNewElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//UserGroupList");
                    if (objNewElm != null)
                    {
                        sCodeIds = objNewElm.InnerText;
                        if (sCodeIds.Trim() != "")
                        {
                            arrCodes = new string[1];
                            if (sCodeIds.IndexOf("|") > 0)
                                arrCodes = sCodeIds.Split('|');
                            else
                                arrCodes[0] = sCodeIds;

                            for (int i = 0; i < arrCodes.Length; i++)
                            {
                                sTemp = arrCodes[i].Trim();
                                arrAttributes = new string[1];
                                if (sTemp.IndexOf("_") > 0)
                                    arrAttributes = sTemp.Split('_');
                                else
                                    arrAttributes[0] = sTemp;

                                objRowTxt = p_objXmlDoc.CreateElement("rowtext");
                                objRowTxt.SetAttribute("type", arrAttributes[0]);
                                objRowTxt.SetAttribute("id", arrAttributes[1]);
                                objRowTxt.SetAttribute("title", arrAttributes[2]);

                                objElm.AppendChild(objRowTxt);
                            }
                        }
                    }
                    objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AllUsers");
                    if (objElm.InnerText == "SelectUsers")
                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SelectUsersSelected");
                    else
                        objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AllUsersSelected");

                    if (objElm != null)
                        objElm.InnerText = "1";
                }
                else
                {
                    objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AllUsersSelected");
                    if (objElm != null)
                        objElm.InnerText = "1";
                }
                return p_objXmlDoc;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SearchWizard.Get.GetErr", m_iClientId), p_objEx);
            }
            finally
            {
                objElm = null;
                objRowTxt = null;
                objPrevType = null;
                objCurrType = null;
                objFirstAccess = null;
                if (objRdr != null)
                {
                    objRdr.Dispose();
                }
            }
        }

        /// <summary>
        /// Populates the tab for Admin Tracking
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml structure document</param>
        /// <returns>Xml Document with Data</returns>
        public XmlDocument GetAdmTrckStep_Old(XmlDocument p_objXmlDoc)
        {
            XmlElement objElm = null;
            XmlElement objNewElm = null;
            LocalCache objCache = null;
            DbReader objRdr = null;
            string sSQL = "";
            string sTableName = "";
            int iViewId = 0;
            int iTableId = 0;
            try
            {
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//ViewID");
                if (objElm != null)
                    iViewId = Conversion.ConvertStrToInteger(objElm.InnerText);


                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='AdmTable']");
                if (objElm != null)
                    sTableName = objElm.GetAttribute("sysname");
                if (sTableName != "")
                {
                    objCache = new LocalCache(m_sConnStr, m_iClientId, configKeys, connectionStrings);
                    iTableId = objCache.GetTableId(sTableName);
                    objCache.Dispose();
                }

                sSQL = @"SELECT GLOSSARY.TABLE_ID,GLOSSARY.SYSTEM_TABLE_NAME, GLOSSARY_TEXT.TABLE_NAME 
							FROM GLOSSARY, GLOSSARY_TEXT WHERE 
							GLOSSARY.GLOSSARY_TYPE_CODE=468  AND 
							GLOSSARY_TEXT.TABLE_ID=GLOSSARY.TABLE_ID AND 
							GLOSSARY_TEXT.LANGUAGE_CODE=1033 ORDER BY TABLE_NAME";
                objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);

                while (objRdr.Read())
                {
                    objNewElm = p_objXmlDoc.CreateElement("level");
                    objNewElm.SetAttribute("id", objRdr.GetInt("TABLE_ID").ToString());
                    objNewElm.SetAttribute("name", objRdr.GetString("TABLE_NAME"));
                    objNewElm.SetAttribute("sysname", objRdr.GetString("SYSTEM_TABLE_NAME"));
                    if (objRdr.GetInt("TABLE_ID").ToString() == iTableId.ToString())
                        objNewElm.SetAttribute("selected", "1");
                    else
                        objNewElm.SetAttribute("selected", "0");
                    objElm.AppendChild(objNewElm);
                }
                return p_objXmlDoc;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SearchWizard.Get.GetErr", m_iClientId), p_objEx);
            }
            finally
            {
                objElm = null;
                objNewElm = null;
                if (objCache != null)
                    objCache.Dispose();
                if (objRdr != null)
                    objRdr.Dispose();

            }
        }
        /// <summary>
        /// Created by Parijat inorder to meet the r5 needs
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <returns></returns>
        public XmlDocument GetAdmTrckStep(XmlDocument p_objXmlDoc)
        {
            XmlElement objElm = null;
            XmlElement objNewElm = null;
            LocalCache objCache = null;
            DbReader objRdr = null;
            string sSQL = "";
            string sTableName = "";
            int iViewId = 0;
            int iTableId = 0;
            string sSQLRetrieve = "";
            string sQl = "";

            string sLangCode = string.Empty;
            const string SearchKeyword = "srh";
            string sPageId = string.Empty;
            Dictionary<string, string> strDictParams2n3 = new Dictionary<string, string>();
            Dictionary<string, string> strDictResourceValues = new Dictionary<string, string>();
            string sResourceVal = string.Empty;
            int iLangCode = 0;
            try
            {
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//ViewID");
                if (objElm != null)
                    iViewId = Conversion.ConvertStrToInteger(objElm.InnerText);

                sLangCode = ((XmlElement)p_objXmlDoc.SelectSingleNode("//LangId")).InnerText;
                objElm = ((XmlElement)p_objXmlDoc.SelectSingleNode("//PageId"));
                if (objElm != null)
                    sPageId = objElm.InnerText;
                iLangCode = Convert.ToInt32(sLangCode);

                if (!strDictParams2n3.ContainsKey("PageId"))
                    strDictParams2n3.Add("PageId", sPageId);
                sSQL = string.Format("SELECT RESOURCE_KEY, RESOURCE_VALUE FROM LOCAL_RESOURCE WHERE PAGE_ID=~PageId~ AND LANGUAGE_ID={0}", Convert.ToInt32(iLangCode));
                objRdr = DbFactory.ExecuteReader(m_sViewConnString, sSQL.ToString(), strDictParams2n3);
                while (objRdr.Read())
                {
                    strDictResourceValues.Add(Conversion.ConvertObjToStr(objRdr.GetValue(0)), Conversion.ConvertObjToStr(objRdr.GetValue(1)));
                }
                objRdr.Close();
                objCache = new LocalCache(m_sConnStr, m_iClientId, configKeys, connectionStrings);
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AdmTable");
                if (objElm != null)
                    sTableName = objElm.GetAttribute("sysname");
                if (sTableName != "")
                {
                    iTableId = objCache.GetTableId(sTableName);
                }


                sSQLRetrieve = @"SELECT 5000000 + GLOSSARY.TABLE_ID*20 FUNC_ID,GLOSSARY.SYSTEM_TABLE_NAME, GLOSSARY_TEXT.TABLE_NAME
FROM GLOSSARY, GLOSSARY_TEXT WHERE GLOSSARY.GLOSSARY_TYPE_CODE IN (468," + objCache.GetCodeId("12", "GLOSSARY_TYPES");
                sSQLRetrieve = sSQLRetrieve + @" ) AND
GLOSSARY_TEXT.TABLE_ID=GLOSSARY.TABLE_ID AND GLOSSARY_TEXT.LANGUAGE_CODE=1033   ORDER BY TABLE_NAME";
                objRdr = DbFactory.GetDbReader(m_sConnStr, sSQLRetrieve);
                StringBuilder sbGetvalue = new StringBuilder();


                while (objRdr.Read())
                {
                    sbGetvalue.Append(Conversion.ConvertObjToStr(objRdr.GetValue(0)) + ",");
                }
                string sFuncId = sbGetvalue.ToString();
                if (!string.IsNullOrEmpty(sFuncId))
                {
                    sFuncId = sFuncId.Substring(0, sFuncId.Length - 2);
                }
                sSQL = @" SELECT * FROM GROUP_PERMISSIONS WHERE FUNC_ID IN(" + sFuncId + ")";

                objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                sQl = @"SELECT GLOSSARY.TABLE_ID, GLOSSARY.SYSTEM_TABLE_NAME, GLOSSARY_TEXT.TABLE_NAME FROM GROUP_PERMISSIONS,GLOSSARY_TEXT,GLOSSARY WHERE GROUP_PERMISSIONS.FUNC_ID =  5000000 + GLOSSARY.TABLE_ID*20	AND	GLOSSARY.GLOSSARY_TYPE_CODE IN (468," + objCache.GetCodeId("12", "GLOSSARY_TYPES") + ") AND GLOSSARY_TEXT.TABLE_ID=GLOSSARY.TABLE_ID AND GLOSSARY_TEXT.LANGUAGE_CODE=1033 AND GROUP_PERMISSIONS.GROUP_ID =" + m_iGroupId + " ORDER BY TABLE_NAME";
                objRdr = DbFactory.GetDbReader(m_sConnStr, sQl);
                while (objRdr.Read())
                {
                    objNewElm = p_objXmlDoc.CreateElement("level");
                    objNewElm.SetAttribute("id", objRdr.GetInt("TABLE_ID").ToString());

                    strDictResourceValues.TryGetValue(SearchKeyword + Regex.Replace(objRdr.GetString("TABLE_NAME"), "[^a-zA-Z0-9]+", "").Replace(" ", ""), out sResourceVal);
                    objNewElm.SetAttribute("name", sResourceVal != null ? sResourceVal : objRdr.GetString("TABLE_NAME"));
                    objNewElm.SetAttribute("sysname", objRdr.GetString("SYSTEM_TABLE_NAME"));
                    if (objRdr.GetInt("TABLE_ID").ToString() == iTableId.ToString())
                        objNewElm.SetAttribute("selected", "1");
                    else
                        objNewElm.SetAttribute("selected", "0");
                    objElm.AppendChild(objNewElm);
                }

                return p_objXmlDoc;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {

                throw new RMAppException(Globalization.GetString("SearchWizard.Get.GetErr", m_iClientId), p_objEx);
            }
            finally
            {
                objElm = null;
                objNewElm = null;
                if (objCache != null)
                    objCache.Dispose();
                if (objRdr != null)
                    objRdr.Dispose();

                if (objCache != null)
                {
                    objCache.Dispose();
                }

            }
        }

        /// <summary>
        /// Populate the Users and Groups List
        /// </summary>
        private void LoadGroupUserList(XmlDocument p_objXmlDoc)
        {
            string sSQL = "";
            DbReader objRdr = null;
            XmlElement objRowTxt = null;
            XmlElement objElm = null;
            try
            {
                //Load the Group List
                sSQL = "SELECT GROUP_ID,GROUP_NAME FROM USER_GROUPS";
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//Groups/listrow");

                objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                while (objRdr.Read())
                {
                    objRowTxt = p_objXmlDoc.CreateElement("rowtext");
                    objRowTxt.SetAttribute("type", "group");
                    objRowTxt.SetAttribute("id", objRdr.GetInt32("GROUP_ID").ToString());
                    objRowTxt.SetAttribute("title", objRdr.GetString("GROUP_NAME"));
                    objElm.AppendChild(objRowTxt);
                }
                objRdr.Close();

                //Load the Users List
                sSQL = "SELECT USER_DETAILS_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME " +
                    " FROM USER_DETAILS_TABLE,USER_TABLE" +
                    " WHERE USER_DETAILS_TABLE.DSNID = " + m_iDSNId +
                    " AND USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID";
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//Users/listrow");

                objRdr = DbFactory.GetDbReader(m_sSecDsn, sSQL);
                while (objRdr.Read())
                {
                    string sLastName = objRdr.GetString("LAST_NAME");
                    string sName = objRdr.GetString("FIRST_NAME");
                    if (sLastName != "")
                        sName = sLastName + ", " + sName;
                    objRowTxt = p_objXmlDoc.CreateElement("rowtext");
                    objRowTxt.SetAttribute("type", "user");
                    objRowTxt.SetAttribute("id", objRdr.GetInt32("USER_ID").ToString());
                    objRowTxt.SetAttribute("title", sName);
                    objElm.AppendChild(objRowTxt);
                }
            }
            catch (Exception p_objEx)
            {

                throw new RMAppException(Globalization.GetString("SearchWizard.LoadGroupUserList.Err", m_iClientId), p_objEx);
            }
            finally
            {
                if (objRdr != null)
                    objRdr.Dispose();
                objRowTxt = null;
                objElm = null;
            }
        }

        /// <summary>
        ///to meet the R5 needs
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <returns></returns>
        public XmlDocument Save(XmlDocument p_objXmlDoc)
        {
            string sIsRequired = "0";
            int iViewId = 0;
            int iAdmTableId = 0;
            int iSearchType = 0;
            int iSeqNo = 0;
            string sSearchName = "";
            string sSearchDesc = "";
            string sAdmTable = "";
            int iDefaultCheckBoxValue = 0;
            LocalCache objCache = null;
            XmlElement objElm = null;
            DbConnection objConn = null;
            DbTransaction objTran = null;
            DbCommand objCommand = null;

            try
            {
                objConn = DbFactory.GetDbConnection(m_sConnStr);
                objConn.Open();
                objCommand = objConn.CreateCommand();
                objTran = objConn.BeginTransaction();
                objCommand.Transaction = objTran;
                objCommand.CommandType = CommandType.Text;
                if (p_objXmlDoc.SelectSingleNode("//DefaultChkboxValue").InnerText == "True")
                {
                    iDefaultCheckBoxValue = 1;
                }
                iViewId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//ViewID").InnerText);
                sSearchName = p_objXmlDoc.SelectSingleNode("//SearchName").InnerText;



                sSearchDesc = p_objXmlDoc.SelectSingleNode("//SearchDesc").InnerText;
                if (p_objXmlDoc.SelectSingleNode("//SelectedSearchTypeId").InnerText != "")
                    iSearchType = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//SelectedSearchTypeId").InnerText);

                if (iSearchType == 20)
                {
                    objCache = new LocalCache(m_sConnStr, m_iClientId, configKeys, connectionStrings);

                    if (p_objXmlDoc.SelectSingleNode("//AdmTableSelectedId").InnerText != "")
                        iAdmTableId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//AdmTableSelectedId").InnerText);
                    sAdmTable = objCache.GetTableName(iAdmTableId);
                    objCache.Dispose();
                }
                if (iViewId == 0)
                    iViewId = Claims.Common.Utilities.GetNextUID(m_sConnStr, "SEARCH_VIEW", m_iClientId);

                objCommand.CommandText = "DELETE FROM SEARCH_VIEW WHERE VIEW_ID = " + iViewId;
                objCommand.ExecuteNonQuery();
                objCommand.CommandText = "INSERT INTO SEARCH_VIEW(VIEW_ID,CAT_ID,VIEW_NAME,VIEW_DESC,VIEW_AT_TABLE,CHECKBOX_FLAG, " +
                    "DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD, ADDED_BY_USER, UPDATED_BY_USER) VALUES (" +
                    iViewId + "," + iSearchType + ",~VIEW_NAME~, ~VIEW_DESC~ ,~VIEW_AT_TABLE~," + iDefaultCheckBoxValue +
                    ",'" + Conversion.ToDbDateTime(DateTime.Now) + "', '" + Conversion.ToDbDateTime(DateTime.Now) + "','" +
                    m_sUser + "', '" + m_sUser + "')";
                DbParameter oParam = objCommand.CreateParameter();
                oParam.ParameterName = "VIEW_NAME";
                oParam.Value = sSearchName;
                objCommand.Parameters.Add(oParam);
                oParam = objCommand.CreateParameter();
                oParam.ParameterName = "VIEW_DESC";
                oParam.Value = sSearchDesc;
                objCommand.Parameters.Add(oParam);
                oParam = objCommand.CreateParameter();
                oParam.ParameterName = "VIEW_AT_TABLE";
                oParam.Value = sAdmTable;
                objCommand.Parameters.Add(oParam);
                objCommand.ExecuteNonQuery();

                objCommand.CommandText = "DELETE FROM SEARCH_VIEW_DEF WHERE VIEW_ID = " + iViewId;
                objCommand.ExecuteNonQuery();

                string sTemp = "";
                string sCodeIds = "";
                string[] arrCodes = { "" };
                string[] arrAttributes = { "" };

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SrchList");
                if (objElm != null)
                {
                    sCodeIds = objElm.InnerText;
                    if (sCodeIds.Trim() != "")
                    {
                        arrCodes = new string[1];
                        if (sCodeIds.IndexOf("|") > 0)
                            arrCodes = sCodeIds.Split('|');
                        else
                            arrCodes[0] = sCodeIds;

                        for (int i = 0; i < arrCodes.Length; i++)
                        {
                            sIsRequired = "0";
                            sTemp = arrCodes[i].Trim();
                            arrAttributes = new string[1];
                            if (sTemp.IndexOf("_") > 0)
                                arrAttributes = sTemp.Split('_');
                            else
                                arrAttributes[0] = sTemp;
                            if (sTemp.IndexOf("^") > 0)
                            {
                                sIsRequired = "-" + sTemp.Substring(0, 1);
                                sTemp = sTemp.Substring(2);
                                arrAttributes[0] = arrAttributes[0].Substring(2);
                            }

                            int iFieldId = Conversion.ConvertStrToInteger(arrAttributes[0]);
                            int iSupFldFlg = Conversion.ConvertStrToInteger(arrAttributes[2]);

                            if (iSupFldFlg == 0)
                            {
                                objCommand.CommandText = "INSERT INTO SEARCH_VIEW_DEF(VIEW_ID,FIELD_ID,SEQ_NUM,ITEM_TYPE,SUPP_FIELD_FLAG, QUERY_FIELD_TYPE, IS_REQUIRED) VALUES (" +
                                    iViewId + "," + iFieldId + "," + (iSeqNo + 1) + ",0,0," + Conversion.ConvertStrToInteger(arrAttributes[3]) + "," + sIsRequired + ")";
                                objCommand.ExecuteNonQuery();
                            }
                            else
                            {
                                objCommand.CommandText = "INSERT INTO SEARCH_VIEW_DEF(VIEW_ID,FIELD_ID,SEQ_NUM,ITEM_TYPE,SUPP_FIELD_FLAG,IS_REQUIRED) VALUES (" +
                                    iViewId + "," + iFieldId + "," + (iSeqNo + 1) + ",0,-1," + sIsRequired + ")";
                                objCommand.ExecuteNonQuery();
                            }
                            iSeqNo++;
                        }
                    }
                }
                iSeqNo = 0;
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//DispList");
                if (objElm != null)
                {
                    sCodeIds = objElm.InnerText;
                    if (sCodeIds.Trim() != "")
                    {
                        arrCodes = new string[1];
                        if (sCodeIds.IndexOf("|") > 0)
                            arrCodes = sCodeIds.Split('|');
                        else
                            arrCodes[0] = sCodeIds;

                        for (int i = 0; i < arrCodes.Length; i++)
                        {
                            sTemp = arrCodes[i].Trim();
                            arrAttributes = new string[1];
                            if (sTemp.IndexOf("_") > 0)
                                arrAttributes = sTemp.Split('_');
                            else
                                arrAttributes[0] = sTemp;
                            if (sTemp.IndexOf("^") > 0)
                            {
                                sIsRequired = "-" + sTemp.Substring(0, 1);
                                sTemp = sTemp.Substring(2);
                                arrAttributes[0] = arrAttributes[0].Substring(2);
                            }
                            int iFieldId = Conversion.ConvertStrToInteger(arrAttributes[0]);
                            int iSupFldFlg = Conversion.ConvertStrToInteger(arrAttributes[2]);

                            if (iSupFldFlg == 0)
                            {

                                objCommand.CommandText = "INSERT INTO SEARCH_VIEW_DEF(VIEW_ID,FIELD_ID,SEQ_NUM,ITEM_TYPE,SUPP_FIELD_FLAG, QUERY_FIELD_TYPE) VALUES (" +
                                        iViewId + "," + iFieldId + "," + (iSeqNo + 1) + ",1,0,null" + ")";
                                objCommand.ExecuteNonQuery();
                            }
                            else
                            {
                                objCommand.CommandText = "INSERT INTO SEARCH_VIEW_DEF(VIEW_ID,FIELD_ID,SEQ_NUM,ITEM_TYPE,SUPP_FIELD_FLAG) VALUES (" +
                                    iViewId + "," + iFieldId + "," + (iSeqNo + 1) + ",1,-1)";
                                objCommand.ExecuteNonQuery();
                            }
                            iSeqNo++;
                        }
                    }
                }

                objCommand.CommandText = "DELETE FROM SEARCH_VIEW_PERM WHERE VIEW_ID = " + iViewId;
                objCommand.ExecuteNonQuery();

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AllUsers");
                if (objElm.InnerText == "AllUsers")
                {
                    objCommand.CommandText = "INSERT INTO SEARCH_VIEW_PERM(VIEW_ID,USER_ID,GROUP_ID) VALUES (" + iViewId + ",0,0)";
                    objCommand.ExecuteNonQuery();
                }
                else
                {

                    objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//UserGroupList");
                    if (objElm != null)
                    {
                        sCodeIds = objElm.InnerText;
                        if (sCodeIds.Trim() != "")
                        {
                            arrCodes = new string[1];
                            if (sCodeIds.IndexOf("|") > 0)
                                arrCodes = sCodeIds.Split('|');
                            else
                                arrCodes[0] = sCodeIds;

                            for (int i = 0; i < arrCodes.Length; i++)
                            {
                                sTemp = arrCodes[i].Trim();
                                arrAttributes = new string[1];
                                if (sTemp.IndexOf("_") > 0)
                                    arrAttributes = sTemp.Split('_');
                                else
                                    arrAttributes[0] = sTemp;

                                if (arrAttributes[0] == "user")
                                    objCommand.CommandText = "INSERT INTO SEARCH_VIEW_PERM(VIEW_ID,USER_ID,GROUP_ID) VALUES (" +
                                        iViewId + "," + Conversion.ConvertStrToInteger(arrAttributes[1]) + ",0)";
                                else if (arrAttributes[0] == "group")
                                    objCommand.CommandText = "INSERT INTO SEARCH_VIEW_PERM(VIEW_ID,USER_ID,GROUP_ID) VALUES (" +
                                        iViewId + ",0," + Conversion.ConvertStrToInteger(arrAttributes[1]) + ")";

                                objCommand.ExecuteNonQuery();

                            }
                        }
                    }
                }
                DeleteSavedGridStateForAllUsers(iViewId);
                objTran.Commit();
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                if (objTran != null)
                    objTran.Rollback();

                throw new RMAppException(Globalization.GetString("SearchWizard.Save.SaveErr", m_iClientId), p_objEx);
            }
            finally
            {
                objCommand = null;
                if (objTran != null)
                {
                    objTran.Dispose();
                }
                if (objConn != null)
                {
                    objConn.Dispose();
                }
                if (objCache != null)
                {
                    objCache.Dispose();
                }
                objElm = null;

            }
        }

        /// <summary>
        /// Saves the data for Search Wizard
        /// </summary>
        /// <param name="p_objXmlDoc">Input xml document with data</param>
        /// <returns>Returns the saved xml data</returns>
        public XmlDocument Save_Old(XmlDocument p_objXmlDoc)
        {
            int iViewId = 0;
            int iAdmTableId = 0;
            int iSearchType = 0;
            int iSeqNo = 0;
            string sSearchName = "";
            string sSearchDesc = "";
            string sAdmTable = "";
            LocalCache objCache = null;
            XmlElement objElm = null;
            DbConnection objConn = null;
            DbTransaction objTran = null;
            DbCommand objCommand = null;

            try
            {
                objConn = DbFactory.GetDbConnection(m_sConnStr);
                objConn.Open();
                objCommand = objConn.CreateCommand();
                objTran = objConn.BeginTransaction();
                objCommand.Transaction = objTran;
                objCommand.CommandType = CommandType.Text;

                iViewId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//ViewID").InnerText);
                sSearchName = p_objXmlDoc.SelectSingleNode("//control[@name='SearchName']").InnerText;
                sSearchDesc = p_objXmlDoc.SelectSingleNode("//control[@name='SearchDesc']").InnerText;
                iSearchType = Conversion.ConvertObjToInt(((XmlElement)p_objXmlDoc.SelectSingleNode(", m_iClientId//control[@name='SearchType']/level[@selected='1']")).GetAttribute("id"), m_iClientId);

                if (iSearchType == 20)
                {
                    objCache = new LocalCache(m_sConnStr, m_iClientId, configKeys, connectionStrings);
                    objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='AdmTable']/level[@selected='1']");
                    if (objElm != null)
                    {
                        iAdmTableId = Conversion.ConvertStrToInteger(objElm.GetAttribute("id"));
                    }

                    sAdmTable = objCache.GetTableName(iAdmTableId);
                    objCache.Dispose();
                }

                if (iViewId == 0)
                {
                    iViewId = Claims.Common.Utilities.GetNextUID(m_sConnStr, "SEARCH_VIEW", m_iClientId);
                }

                // Commit SEARCH_VIEW record
                objCommand.CommandText = "DELETE FROM SEARCH_VIEW WHERE VIEW_ID = " + iViewId;
                objCommand.ExecuteNonQuery();
                objCommand.CommandText = "INSERT INTO SEARCH_VIEW(VIEW_ID,CAT_ID,VIEW_NAME,VIEW_DESC,VIEW_AT_TABLE) VALUES (" +
                    iViewId + "," + iSearchType + ",'" + sSearchName + "','" + sSearchDesc + "','" + sAdmTable + "')";
                objCommand.ExecuteNonQuery();

                // Write SEARCH_VIEW_DEF field records
                objCommand.CommandText = "DELETE FROM SEARCH_VIEW_DEF WHERE VIEW_ID = " + iViewId;
                objCommand.ExecuteNonQuery();

                string sTemp = string.Empty;
                string sCodeIds = string.Empty;
                string[] arrCodes = { string.Empty };
                string[] arrAttributes = { string.Empty };

                // Update the Fields to search
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='SrchList']");
                if (objElm != null)
                {
                    sCodeIds = objElm.InnerText;
                    if (sCodeIds.Trim() != string.Empty)
                    {
                        arrCodes = new string[1];
                        if (sCodeIds.IndexOf("|") > 0)
                        {
                            arrCodes = sCodeIds.Split('|');
                        }
                        else
                        {
                            arrCodes[0] = sCodeIds;
                        }

                        for (int i = 0; i < arrCodes.Length; i++)
                        {
                            sTemp = arrCodes[i].Trim();
                            arrAttributes = new string[1];
                            if (sTemp.IndexOf("_") > 0)
                            {
                                arrAttributes = sTemp.Split('_');
                            }
                            else
                            {
                                arrAttributes[0] = sTemp;
                            }

                            int iFieldId = Conversion.ConvertStrToInteger(arrAttributes[0]);
                            int iSupFldFlg = Conversion.ConvertStrToInteger(arrAttributes[2]);

                            if (iSupFldFlg == 0)
                            {
                                objCommand.CommandText = "INSERT INTO SEARCH_VIEW_DEF(VIEW_ID,FIELD_ID,SEQ_NUM,ITEM_TYPE,SUPP_FIELD_FLAG, QUERY_FIELD_TYPE) VALUES (" +
                                    iViewId + "," + iFieldId + "," + (iSeqNo + 1) + ",0,0," + Conversion.ConvertStrToInteger(arrAttributes[3]) + ")";
                                objCommand.ExecuteNonQuery();
                            }
                            else
                            {
                                objCommand.CommandText = "INSERT INTO SEARCH_VIEW_DEF(VIEW_ID,FIELD_ID,SEQ_NUM,ITEM_TYPE,SUPP_FIELD_FLAG) VALUES (" +
                                    iViewId + "," + iFieldId + "," + (iSeqNo + 1) + ",0,-1)";
                                objCommand.ExecuteNonQuery();
                            }
                            iSeqNo++;
                        }
                    }
                }
                iSeqNo = 0;
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='DispList']");
                if (objElm != null)
                {
                    sCodeIds = objElm.InnerText;
                    if (sCodeIds.Trim() != "")
                    {
                        arrCodes = new string[1];
                        if (sCodeIds.IndexOf("|") > 0)
                        {
                            arrCodes = sCodeIds.Split('|');
                        }
                        else
                        {
                            arrCodes[0] = sCodeIds;
                        }

                        for (int i = 0; i < arrCodes.Length; i++)
                        {
                            sTemp = arrCodes[i].Trim();
                            arrAttributes = new string[1];
                            if (sTemp.IndexOf("_") > 0)
                            {
                                arrAttributes = sTemp.Split('_');
                            }
                            else
                            {
                                arrAttributes[0] = sTemp;
                            }

                            int iFieldId = Conversion.ConvertStrToInteger(arrAttributes[0]);
                            int iSupFldFlg = Conversion.ConvertStrToInteger(arrAttributes[2]);

                            if (iSupFldFlg == 0)
                            {
                                objCommand.CommandText = "INSERT INTO SEARCH_VIEW_DEF(VIEW_ID,FIELD_ID,SEQ_NUM,ITEM_TYPE,SUPP_FIELD_FLAG, QUERY_FIELD_TYPE) VALUES (" +
                                        iViewId + "," + iFieldId + "," + (iSeqNo + 1) + ",1,0,null" + ")";
                                objCommand.ExecuteNonQuery();
                            }
                            else
                            {
                                objCommand.CommandText = "INSERT INTO SEARCH_VIEW_DEF(VIEW_ID,FIELD_ID,SEQ_NUM,ITEM_TYPE,SUPP_FIELD_FLAG) VALUES (" +
                                    iViewId + "," + iFieldId + "," + (iSeqNo + 1) + ",1,-1)";
                                objCommand.ExecuteNonQuery();
                            }
                            iSeqNo++;
                        }
                    }
                }

                objCommand.CommandText = "DELETE FROM SEARCH_VIEW_PERM WHERE VIEW_ID = " + iViewId;
                objCommand.ExecuteNonQuery();

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='AllUsers']");
                if (objElm.InnerText == "AllUsers")
                {
                    objCommand.CommandText = "INSERT INTO SEARCH_VIEW_PERM(VIEW_ID,USER_ID,GROUP_ID) VALUES (" + iViewId + ",0,0)";
                    objCommand.ExecuteNonQuery();
                }
                else
                {

                    objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='UserGroupList']");
                    if (objElm != null)
                    {
                        sCodeIds = objElm.InnerText;
                        if (sCodeIds.Trim() != "")
                        {
                            arrCodes = new string[1];
                            if (sCodeIds.IndexOf("|") > 0)
                            {
                                arrCodes = sCodeIds.Split('|');
                            }
                            else
                            {
                                arrCodes[0] = sCodeIds;
                            }

                            for (int i = 0; i < arrCodes.Length; i++)
                            {
                                sTemp = arrCodes[i].Trim();
                                arrAttributes = new string[1];
                                if (sTemp.IndexOf("_") > 0)
                                {
                                    arrAttributes = sTemp.Split('_');
                                }
                                else
                                {
                                    arrAttributes[0] = sTemp;
                                }

                                if (arrAttributes[0] == "user")
                                {
                                    objCommand.CommandText = "INSERT INTO SEARCH_VIEW_PERM(VIEW_ID,USER_ID,GROUP_ID) VALUES (" +
                                        iViewId + "," + Conversion.ConvertStrToInteger(arrAttributes[1]) + ",0)";
                                }
                                else if (arrAttributes[0] == "group")
                                {
                                    objCommand.CommandText = "INSERT INTO SEARCH_VIEW_PERM(VIEW_ID,USER_ID,GROUP_ID) VALUES (" +
                                        iViewId + ",0," + Conversion.ConvertStrToInteger(arrAttributes[1]) + ")";
                                }

                                objCommand.ExecuteNonQuery();
                            }
                        }
                    }
                }

                objTran.Commit();
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                if (objTran != null)
                {
                    objTran.Rollback();
                }

                throw new RMAppException(Globalization.GetString("SearchWizard.Save.SaveErr", m_iClientId), p_objEx);
            }
            finally
            {
                objCommand = null;
                if (objTran != null)
                {
                    objTran.Dispose();
                }

                if (objConn != null)
                {
                    objConn.Dispose();
                }

                if (objCache != null)
                {
                    objCache.Dispose();
                }

                objElm = null;
            }
        }

        /// <summary>
        /// Deletes the state of the saved grid for all the users
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        private void DeleteSavedGridStateForAllUsers(int viewId)
        {
            StringBuilder strSQL = null;
            string p_sGridId = string.Empty;
            Dictionary<string, object> dictParams = null;
            try
            {
                string p_ViewConstring = this.objConfig.GetViewConnectionString(this.m_iClientId);
                p_sGridId = "search_" + viewId;
                strSQL = new StringBuilder();
                dictParams = new Dictionary<string, object>();
                strSQL.AppendFormat("DELETE FROM USER_GRID_STATE WHERE GRIDID={0} AND DSNID={1}", "~GRIDID~", "~DSNID~");
                dictParams.Add("GRIDID", p_sGridId);
                dictParams.Add("DSNID", this.m_iDSNId);
                DbFactory.ExecuteNonQuery(p_ViewConstring, strSQL.ToString(), dictParams);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                strSQL = null;
                dictParams = null;
            }
        }
    }
}
