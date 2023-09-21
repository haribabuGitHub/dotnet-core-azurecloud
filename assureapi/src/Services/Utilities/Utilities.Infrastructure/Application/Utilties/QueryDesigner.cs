using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Db; 
using Claims.ExceptionTypes; 
using Claims.Common; 
using System.Data;
using System.Collections.Generic;
using Claims.Cache;
using System.Text.RegularExpressions;
using Conversion = Claims.Common.Conversion;
using RMConfigurationManager = Claims.Common.RMConfigurationManager;
using Claims.Settings;
using Claims.Security;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Drawing.Printing;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   Implements the Query Designer Form
	/// </summary>
	public class QueryDesigner
	{
		/// <summary>
		/// Private variable for Connection String
		/// </summary>
	    readonly string m_sConStr="";

        readonly string m_sViewConnString = string.Empty;

        /// <summary>
        /// Client ID for multi-tenant environment, cloud
        /// </summary>
        private readonly int m_iClientId = 0;

        /// <summary>
        /// Lang Code
        /// </summary>
        private readonly int langCode = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration configKeys;

        /// <summary>
        /// Auth Token
        /// </summary>
        private readonly string authToken;

        /// <summary>
        /// Default Constructor
        /// </summary>
        /// <param name="p_sConnStr">Connection String</param>
        /// //dvatsa
        public QueryDesigner(UserLogin userLogin)
		{
			m_sConStr= userLogin.objRiskmasterDatabase.ConnectionString;
            m_iClientId = userLogin.ClientId;
            configKeys = userLogin.Configuration;
            ConfigurationInfo objConf = new ConfigurationInfo(userLogin.Configuration, userLogin.ConnectionStrings);
            m_sViewConnString = objConf.GetViewConnectionString(m_iClientId);
            authToken = userLogin.AuthToken;
            langCode = userLogin.objUser.NlsCode;
		}
       
        /// <summary>
        /// Finds the case sensitiveness for Oracle database
        /// </summary>
        /// <returns>boolean value indicating case sensitiveness</returns>
        private bool IsCaseInSensitveSearch()
        {
            int iResult;
            string sSQL = "";
            DbReader objReader = null;

            try
            {
                sSQL = "SELECT * FROM SYS_PARMS";
                objReader = DbFactory.GetDbReader(m_sConStr, sSQL);


                if (objReader.Read())
                {
                    iResult = objReader.GetInt("ORACLE_CASE_INS");
                    objReader.Close();
                    if (iResult == 1 || iResult == -1)
                        return true;

                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("QueryDesigner.Get.GetErr",m_iClientId), p_objException);
            }
            finally
            {
                if (objReader != null)
                {
                    if (!objReader.IsClosed)
                    {
                        objReader.Close();
                    }
                    objReader.Dispose();
                }
            }
            return false;
        }
       
		/// <summary>
		/// Gets the various query views
		/// </summary>
		/// <param name="p_objXmlDoc"></param>
		/// <returns></returns>
		public XmlDocument Get(XmlDocument p_objXmlDoc)
		{
			string sSQL;
			XmlElement objRoot;
            XmlElement objSearchNames;
            string sLangCode;
            const string SearchKeyword = "srh";
            string sPageId = string.Empty;
            Dictionary<string, string> strDictResourceValues = new Dictionary<string, string>();
            int iLangCode;
            XmlElement objElm;
            int pageSize;
            int start;
            string viewType = string.Empty;
            int CatId;
            try
            {
                sLangCode = ((XmlElement)p_objXmlDoc.SelectSingleNode("//LangId")).InnerText;
                iLangCode = Convert.ToInt32(sLangCode);
                objElm = ((XmlElement)p_objXmlDoc.SelectSingleNode("//PageId"));
                if (objElm != null)
                    sPageId = objElm.InnerText;

                if (p_objXmlDoc.SelectSingleNode("//ViewType") != null)
                {
                    viewType = Conversion.ConvertObjToStr(p_objXmlDoc.SelectSingleNode("//ViewType").InnerText);
                }
                pageSize = GetNode(p_objXmlDoc.SelectSingleNode("//PageSize"));
                start = GetNode(p_objXmlDoc.SelectSingleNode("//PageNo"));
                CatId = GetNode(p_objXmlDoc.SelectSingleNode("//CatId"));

                sSQL = string.Format("SELECT RESOURCE_KEY, RESOURCE_VALUE FROM LOCAL_RESOURCE WHERE PAGE_ID='{0}' AND LANGUAGE_ID={1}", sPageId, Convert.ToInt32(iLangCode));
                using (DbReader objRdr = DbFactory.ExecuteReader(m_sViewConnString, sSQL.ToString()))
                {
                    while (objRdr.Read())
                    {
                        strDictResourceValues.Add(Conversion.ConvertObjToStr(objRdr.GetValue(0)), Conversion.ConvertObjToStr(objRdr.GetValue(1)));
                    }
                }
                ColLobSettings objLobSettings = new ColLobSettings(m_sConStr, m_iClientId);
                bool usePolicyManagement = objLobSettings[241].UseEnhPolFlag == -1 || objLobSettings[242].UseEnhPolFlag == -1 || objLobSettings[243].UseEnhPolFlag == -1 || objLobSettings[845].UseEnhPolFlag == -1 || objLobSettings[844].UseEnhPolFlag == -1 || objLobSettings[847].UseEnhPolFlag == -1 || objLobSettings[846].UseEnhPolFlag == -1;

                objSearchNames = p_objXmlDoc.CreateElement("SearchNames");
                objRoot = (XmlElement)p_objXmlDoc.SelectSingleNode("//SearchView");
                if (CatId > 0)
                {
                    sSQL = "SELECT DISTINCT SEARCH_CAT.CAT_ID,SEARCH_CAT.CAT_NAME FROM SEARCH_CAT ,SEARCH_VIEW WHERE SEARCH_CAT.CAT_ID = SEARCH_VIEW.CAT_ID AND SEARCH_CAT.CAT_ID =" + CatId + "ORDER BY SEARCH_CAT.CAT_ID";
                }
                else
                {
                    sSQL = "SELECT DISTINCT SEARCH_CAT.CAT_ID,SEARCH_CAT.CAT_NAME FROM SEARCH_CAT ,SEARCH_VIEW WHERE SEARCH_CAT.CAT_ID = SEARCH_VIEW.CAT_ID ORDER BY SEARCH_CAT.CAT_ID";
                }

                GetSearchViews(p_objXmlDoc, sSQL, objRoot, SearchKeyword, strDictResourceValues, usePolicyManagement);
                if (string.IsNullOrEmpty(viewType) && CatId > 0)
                {
                    p_objXmlDoc = GetSearchNamesByCategory(p_objXmlDoc, objSearchNames, pageSize, start, CatId);
                }
                else
                {
                    
                    p_objXmlDoc = GetSearchNames(p_objXmlDoc, objSearchNames);
                }

                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("QueryDesigner.Get.GetErr",m_iClientId),p_objEx);
			}
			
		}

        public int GetNode(XmlNode node)
        {
            int value = 0;
            if (node != null)
            {
                value = Conversion.ConvertObjToInt(node.InnerText, m_iClientId);
            }
            return value;
        }

        private void GetSearchViews(XmlDocument p_objXmlDoc, string sSQL, XmlElement objRoot, string SearchKeyword, Dictionary<string, string> strDictResourceValues, bool usePolicyManagement)
        {
            string sResourceVal;
            using (DbReader objRdr = DbFactory.GetDbReader(m_sConStr, sSQL))
            {
                while (objRdr.Read())
                {
                    if (!usePolicyManagement && (objRdr.GetInt32("CAT_ID").ToString() == "21"))
                    {
                        continue;
                    }
                    XmlElement objNewElm = p_objXmlDoc.CreateElement("SearchCategory");
                    objNewElm.SetAttribute("CatId", objRdr.GetInt32("CAT_ID").ToString());
                    strDictResourceValues.TryGetValue(SearchKeyword + Regex.Replace(objRdr.GetString("CAT_NAME").ToString(), "[^a-zA-Z0-9]+", "").Replace(" ", ""), out sResourceVal);
                    objNewElm.SetAttribute("CatName", sResourceVal ?? Regex.Replace(objRdr.GetString("CAT_NAME").ToString(), "[^a-zA-Z0-9]+", string.Empty));
                    objNewElm.SetAttribute("CatTitle", sResourceVal ?? objRdr.GetString("CAT_NAME").ToString());
                    objRoot.AppendChild(objNewElm);
                }
            }
        }

        private XmlDocument GetSearchNamesByCategory(XmlDocument p_objXmlDoc, XmlElement objSearchNames, int pageSize, int start, int CatId)
        {
            string sSQL;
            bool bCaseInSens;
            bool isListView = true;
            using (DbConnection objDbconn = DbFactory.GetDbConnection(m_sConStr))
            {
                objDbconn.Open();
                if (objDbconn.DatabaseType.ToString() == Constants.DB_ORACLE)
                {
                    bCaseInSens = IsCaseInSensitveSearch();
                    sSQL = !bCaseInSens ? "SELECT CAT_ID,VIEW_ID,VIEW_NAME,DYNAMIC_SEARCH FROM SEARCH_VIEW WHERE CAT_ID=" + CatId + " ORDER BY VIEW_NAME" : "SELECT CAT_ID,VIEW_ID,VIEW_NAME,DYNAMIC_SEARCH FROM SEARCH_VIEW WHERE CAT_ID=" + CatId + " ORDER BY UPPER(VIEW_NAME)";
                }
                else
                {
                    sSQL = "SELECT CAT_ID,VIEW_ID,VIEW_NAME,DYNAMIC_SEARCH FROM SEARCH_VIEW WHERE CAT_ID=" + CatId + " ORDER BY VIEW_NAME";
                }
            }

            bool bMobileSearchOnUI = Conversion.ConvertObjToBool(RMConfigurationManager.GetAppSetting(configKeys, "DisplayMobileSearchOnUI", m_iClientId, langCode, authToken).ToString(), m_iClientId);
            bool bMobilityWindowsSearchOnUI = Conversion.ConvertObjToBool(RMConfigurationManager.GetAppSetting(configKeys, "DisplayMobileWindowsSearchOnUI", m_iClientId, langCode, authToken).ToString(), m_iClientId);
            sSQL = GetMobileSearchOnUI(sSQL, bMobileSearchOnUI, bMobilityWindowsSearchOnUI, isListView);
            sSQL = GetWorkflowQuery(sSQL);
            GetListViewSearchName(sSQL, p_objXmlDoc, objSearchNames,pageSize, start);
            p_objXmlDoc.DocumentElement.AppendChild(objSearchNames);
            return p_objXmlDoc;
        }

        private XmlDocument GetSearchNames(XmlDocument p_objXmlDoc, XmlElement objSearchNames)
        {
            string sSQL;
            bool bCaseInSens;
            using (DbConnection objDbconn = DbFactory.GetDbConnection(m_sConStr))
            {
                objDbconn.Open();
                if (objDbconn.DatabaseType.ToString() == Constants.DB_ORACLE)
                {
                    bCaseInSens = IsCaseInSensitveSearch();
                    sSQL = !bCaseInSens ? "SELECT CAT_ID,VIEW_ID,VIEW_NAME,DYNAMIC_SEARCH FROM SEARCH_VIEW ORDER BY VIEW_NAME" : "SELECT CAT_ID,VIEW_ID,VIEW_NAME,DYNAMIC_SEARCH FROM SEARCH_VIEW ORDER BY UPPER(VIEW_NAME)";
                }
                else
                    sSQL = "SELECT CAT_ID,VIEW_ID,VIEW_NAME,DYNAMIC_SEARCH FROM SEARCH_VIEW ORDER BY VIEW_NAME";
            }

            bool bMobileSearchOnUI = Conversion.ConvertObjToBool(RMConfigurationManager.GetAppSetting(configKeys, "DisplayMobileSearchOnUI", m_iClientId, langCode, authToken).ToString(), m_iClientId);
            bool bMobilityWindowsSearchOnUI = Conversion.ConvertObjToBool(RMConfigurationManager.GetAppSetting(configKeys, "DisplayMobileWindowsSearchOnUI", m_iClientId, langCode, authToken).ToString(), m_iClientId);
            sSQL = GetMobileSearchOnUI(sSQL, bMobileSearchOnUI, bMobilityWindowsSearchOnUI);
            sSQL = GetWorkflowQuery(sSQL);
            GetSearchName(sSQL, p_objXmlDoc, objSearchNames);
            p_objXmlDoc.DocumentElement.AppendChild(objSearchNames);
            return p_objXmlDoc;
        }

        private static string GetMobileSearchOnUI(string sSQL, bool bMobileSearchOnUI, bool bMobilityWindowsSearchOnUI, bool isListView = false)
        {
            int iIndexOfOrder;
            switch (bMobileSearchOnUI)
            {
                case false:
                    switch (bMobilityWindowsSearchOnUI)
                    {
                        case false:
                            iIndexOfOrder = sSQL.IndexOf("ORDER BY");
                            if (isListView)
                            {
                                sSQL = sSQL.Insert(iIndexOfOrder, "AND VIEW_ID > -100 ");
                            }
                            else
                            {
                                sSQL = sSQL.Insert(iIndexOfOrder, "WHERE VIEW_ID > -100 ");
                            }
                            break;
                        case true:
                            iIndexOfOrder = sSQL.IndexOf("ORDER BY");
                            if (isListView)
                            {
                                sSQL = sSQL.Insert(iIndexOfOrder, "AND (VIEW_ID <= -1000 OR VIEW_ID > -100)  ");
                            }
                            else
                            {
                                sSQL = sSQL.Insert(iIndexOfOrder, "WHERE (VIEW_ID <= -1000 OR VIEW_ID > -100)  ");
                            }
                            break;
                    }
                    break;
                case true:
                    switch (bMobilityWindowsSearchOnUI)
                    {
                        case false:
                        case true:
                            iIndexOfOrder = sSQL.IndexOf("ORDER BY");
                            sSQL = GetMobileSearchQuery(iIndexOfOrder, isListView, sSQL);
                            break;
                    }
                    break;
            }

            return sSQL;
        }

        private static string GetMobileSearchQuery(int iIndexOfOrder, bool isListView, string sSQL)
        {
            string sql;
            if (isListView)
            {
                sql = sSQL.Insert(iIndexOfOrder, "AND VIEW_ID > -1000 ");
            }
            else
            {
                sql = sSQL.Insert(iIndexOfOrder, "WHERE VIEW_ID > -1000 ");
            }
            return sql;
        }

        private static string GetWorkflowQuery(string sSQL)
        {
            int iIndexOfOrderByWorkflow;
            if (sSQL.IndexOf("WHERE") <= 0)
            {
                iIndexOfOrderByWorkflow = sSQL.IndexOf("ORDER BY");
                sSQL = sSQL.Insert(iIndexOfOrderByWorkflow, " WHERE VIEW_NAME NOT IN ('workflow_claims','workflow_events','workflow_transaction')  ");
            }
            else
            {
                iIndexOfOrderByWorkflow = sSQL.IndexOf("ORDER BY");
                sSQL = sSQL.Insert(iIndexOfOrderByWorkflow, " AND VIEW_NAME NOT IN ('workflow_claims','workflow_events','workflow_transaction')  ");
            }

            return sSQL;
        }

        /// <summary>
        /// Deleting a search view
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Input Structure</param>
        /// <param name="p_iViewId">View Id to be deleted</param>
        /// <returns>Xml Output structure</returns>
        public void Delete(string viewId)
        {
			DbConnection objCon=null;
			DbCommand objCmd=null;
			DbTransaction objTran=null;
            string sCodeIds = "";
			string [] arrCodes = {""};
			try
			{	
				sCodeIds = viewId;
				if (sCodeIds.Trim() != "")
				{
					objCon=DbFactory.GetDbConnection(m_sConStr);
					objCon.Open(); 
					objCmd=objCon.CreateCommand();
					objTran=objCon.BeginTransaction();
					objCmd.Transaction = objTran;
					objCmd.CommandType= CommandType.Text;  

					arrCodes = new string[1];
					if(sCodeIds.IndexOf(" ") >= 0)
						arrCodes = sCodeIds.Split(' ');
					else
						arrCodes[0] = sCodeIds;

					for(int i = 0; i < arrCodes.Length; i++)  
					{
						objCmd.CommandText  = "DELETE FROM SEARCH_VIEW WHERE VIEW_ID = " + Conversion.ConvertStrToInteger(arrCodes[i]);
						objCmd.ExecuteNonQuery();
						objCmd.CommandText  = "DELETE FROM SEARCH_VIEW_DEF WHERE VIEW_ID = " + Conversion.ConvertStrToInteger(arrCodes[i]);
						objCmd.ExecuteNonQuery();
						objCmd.CommandText  = "DELETE FROM SEARCH_VIEW_PERM WHERE VIEW_ID = " + Conversion.ConvertStrToInteger(arrCodes[i]);
						objCmd.ExecuteNonQuery();
					}
					objTran.Commit(); 
				}				
				
			}
			catch(Exception p_objEx)
			{
				if(objTran!=null) 
					objTran.Rollback();
				throw new RMAppException(Globalization.GetString("QueryDesigner.Get.GetErr",m_iClientId),p_objEx);
			}
			finally
			{
				objCmd =null;
                if(objTran != null)
				    objTran.Dispose();
				if(objCon!=null)
					objCon.Dispose();
               
            }
		}

        private void GetSearchName(string sSQL, XmlDocument p_objXmlDoc, XmlElement objSearchNames)
        {
            using (DbReader objRdr = DbFactory.GetDbReader(m_sConStr, sSQL))
            {
                int iPrevCatId = 0;
                int iCurCatId = 0;
                XmlElement objCatNod = null;
                XmlElement objNewElm = null;
                string sSearchInterface = string.Empty;

                try
                {
                    while (objRdr.Read())
                    {
                        objCatNod = (XmlElement)p_objXmlDoc.SelectSingleNode("//SearchCategory[@CatId='" + objRdr.GetInt32("CAT_ID") + "']");
                        if (objCatNod != null)
                        {
                            sSearchInterface = string.Empty;
                            objNewElm = p_objXmlDoc.CreateElement("Search");
                            objNewElm.SetAttribute("SearchId", objRdr.GetInt32("VIEW_ID").ToString());
                            objNewElm.SetAttribute("SearchName", objRdr.GetString("VIEW_NAME"));
                            sSearchInterface = GetSearchInterfaceName(objRdr, objNewElm, sSearchInterface);
                            objNewElm.SetAttribute("IsDynamicSearch", Conversion.ConvertObjToStr(objRdr.GetValue("DYNAMIC_SEARCH")));
                            objNewElm.SetAttribute("searchinterface", sSearchInterface);
                            objCatNod.AppendChild(objNewElm);
                            iCurCatId = objRdr.GetInt32("CAT_ID");
                            if (iCurCatId != iPrevCatId)
                            {
                                objSearchNames.InnerText = objSearchNames.InnerText == string.Empty ? objRdr.GetInt32("CAT_ID").ToString() + "*~~(^)~~*" +
                                                               objNewElm.Attributes["SearchName"].Value : objSearchNames.InnerText + "*~~(;)~~*" + objRdr.GetInt32("CAT_ID").ToString() + "*~~(^)~~*" +
                                                               objNewElm.Attributes["SearchName"].Value;
                            }
                            else
                            {
                                objSearchNames.InnerText = objSearchNames.InnerText + "*~~(!)~~*" + objNewElm.Attributes["SearchName"].Value;
                            }
                            iPrevCatId = iCurCatId;
                        }
                    }
                }
                catch (Exception p_objEx)
                {
                    throw new RMAppException(Globalization.GetString("QueryDesigner.Get.GetErr", m_iClientId), p_objEx);
                }

                finally
                {
                    objNewElm = null;
                    objCatNod = null;
                }
            }

        }

        private void GetListViewSearchName(string sSQL, XmlDocument p_objXmlDoc, XmlElement objSearchNames, int pageSize, int start)
        {
            using (DataSet objDataset = DbFactory.GetDataSet(m_sConStr, sSQL, m_iClientId))
            {
                int iPrevCatId = 0;
                int iCurCatId = 0;
                XmlElement objCatNod = null;
                XmlElement objNewElm = null;
                string sSearchInterface = string.Empty;
                try
                {
                    int totalRecords = objDataset.Tables[0].Rows.Count;
                    int iTotalPages = ((totalRecords - 1) / pageSize) + 1;
                    int iRowStart = (start - 1) * pageSize;
                    int iRowEnd = iRowStart + pageSize;
                    if (iRowEnd > (totalRecords - 1))
                    {
                        iRowEnd = totalRecords;
                    }
                    for (int i = iRowStart; i < iRowEnd; i++)
                    {
                        objCatNod = (XmlElement)p_objXmlDoc.SelectSingleNode("//SearchCategory[@CatId='" + objDataset.Tables[0].Rows[i]["CAT_ID"] + "']");
                        if (objCatNod != null)
                        {
                            sSearchInterface = string.Empty;
                            objNewElm = p_objXmlDoc.CreateElement("Search");
                            int viewId = Conversion.ConvertObjToInt(objDataset.Tables[0].Rows[i]["VIEW_ID"].ToString(), m_iClientId);
                            objNewElm.SetAttribute("SearchId", viewId.ToString());
                            string viewName = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["VIEW_NAME"]);
                            objNewElm.SetAttribute("SearchName", viewName);
                            string dynamicSearch = objDataset.Tables[0].Rows[i]["DYNAMIC_SEARCH"].ToString();
                            sSearchInterface = GetListViewSearchInterfaceName(dynamicSearch, viewId, viewName, objNewElm, sSearchInterface);
                            objNewElm.SetAttribute("IsDynamicSearch", Conversion.ConvertObjToStr(dynamicSearch));
                            objNewElm.SetAttribute("searchinterface", sSearchInterface);
                            objCatNod.AppendChild(objNewElm);
                            iCurCatId = Conversion.ConvertObjToInt(objDataset.Tables[0].Rows[i]["CAT_ID"], m_iClientId);
                            if (iCurCatId != iPrevCatId)
                            {
                                objSearchNames.InnerText = objSearchNames.InnerText == string.Empty ? iCurCatId.ToString() + "*~~(^)~~*" +
                                                               objNewElm.Attributes["SearchName"].Value : objSearchNames.InnerText + "*~~(;)~~*" + iCurCatId.ToString() + "*~~(^)~~*" +
                                                               objNewElm.Attributes["SearchName"].Value;
                            }
                            else
                            {
                                objSearchNames.InnerText = objSearchNames.InnerText + "*~~(!)~~*" + objNewElm.Attributes["SearchName"].Value;
                            }
                            iPrevCatId = iCurCatId;
                        }
                    }
                    if (objCatNod != null)
                    {
                        XmlElement objrow = p_objXmlDoc.CreateElement("RowStart");
                        objrow.InnerText = iRowStart.ToString();
                        objCatNod.AppendChild(objrow);
                        XmlElement RowEnd = p_objXmlDoc.CreateElement("RowEnd");
                        RowEnd.InnerText = iRowEnd.ToString();
                        objCatNod.AppendChild((XmlNode)RowEnd);
                        XmlElement objtotalRecord = p_objXmlDoc.CreateElement("TotalRecords");
                        objtotalRecord.InnerText = totalRecords.ToString();
                        objCatNod.AppendChild((XmlNode)objtotalRecord);
                        XmlElement objpageSize = p_objXmlDoc.CreateElement("PageSize");
                        objpageSize.InnerText = pageSize.ToString();
                        objCatNod.AppendChild((XmlNode)objpageSize);
                        XmlElement objstart = p_objXmlDoc.CreateElement("PageNumber");
                        objstart.InnerText = start.ToString();
                        objCatNod.AppendChild((XmlNode)objstart);
                        XmlElement TotalPages = p_objXmlDoc.CreateElement("TotalPages");
                        TotalPages.InnerText = iTotalPages.ToString();
                        objCatNod.AppendChild((XmlNode)TotalPages);
                    }
                }
                catch (Exception p_objEx)
                {
                    throw new RMAppException(Globalization.GetString("QueryDesigner.Get.GetErr", m_iClientId), p_objEx);
                }

                finally
                {
                    objNewElm = null;
                    objCatNod = null;
                }
            }
        }

        private string GetSearchInterfaceName(DbReader objRdr, XmlElement objNewElm, string sSearchInterface)
        {
            if (Conversion.ConvertObjToBool(objRdr.GetValue("DYNAMIC_SEARCH"), m_iClientId))
            {
                using DbReader objSubRdr = DbFactory.GetDbReader(m_sConStr, "SELECT INTERFACE_NAME FROM SEARCH_INTERFACE WHERE VIEW_ID=" + objRdr.GetInt32("VIEW_ID"));
                while (objSubRdr.Read())
                {
                    if (string.IsNullOrEmpty(sSearchInterface))
                    {
                        sSearchInterface = Conversion.ConvertObjToStr(objSubRdr.GetValue("INTERFACE_NAME"));
                        objNewElm.SetAttribute("SearchName", objRdr.GetString("VIEW_NAME") + "(" + Globalization.GetString("QueryDesigner.Get.GetInterfaceMessage", m_iClientId) + sSearchInterface + ")");

                    }
                    else
                    {
                        sSearchInterface = $"{sSearchInterface} , {Conversion.ConvertObjToStr(objSubRdr.GetValue("INTERFACE_NAME"))}";
                    }

                }

            }
            else
            {
                objNewElm.SetAttribute("SearchName", objRdr.GetString("VIEW_NAME"));
            }

            return sSearchInterface;
        }

        private string GetListViewSearchInterfaceName(string dynamicSearch, int viewId, string viewName, XmlElement objNewElm, string sSearchInterface)
        {
            if (Conversion.ConvertObjToBool(dynamicSearch, m_iClientId))
            {
                using DbReader objSubRdr = DbFactory.GetDbReader(m_sConStr, "SELECT INTERFACE_NAME FROM SEARCH_INTERFACE WHERE VIEW_ID=" + viewId);
                while (objSubRdr.Read())
                {
                    if (string.IsNullOrEmpty(sSearchInterface))
                    {
                        sSearchInterface = Conversion.ConvertObjToStr(objSubRdr.GetValue("INTERFACE_NAME"));
                        objNewElm.SetAttribute("SearchName", viewName + "(" + Globalization.GetString("QueryDesigner.Get.GetInterfaceMessage", m_iClientId) + sSearchInterface + ")");

                    }
                    else
                    {
                        sSearchInterface = $"{sSearchInterface} , {Conversion.ConvertObjToStr(objSubRdr.GetValue("INTERFACE_NAME"))}";
                    }

                }

            }
            else
            {
                objNewElm.SetAttribute("SearchName", viewName);
            }

            return sSearchInterface;
        }
    }
}