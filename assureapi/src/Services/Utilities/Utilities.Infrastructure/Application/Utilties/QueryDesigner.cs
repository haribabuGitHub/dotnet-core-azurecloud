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
using Claims.Models;
using Conversion = Claims.Common.Conversion;
using RMConfigurationManager = Claims.Common.RMConfigurationManager;
using Claims.Settings;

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
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration configKeys;

        /// <summary>
        /// Default Constructor
        /// </summary>
        /// <param name="p_sConnStr">Connection String</param>
        /// //dvatsa
        public QueryDesigner(string p_sConnStr,int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			m_sConStr=p_sConnStr;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            ConfigurationInfo objConf = new ConfigurationInfo(configJson, ConnectionStringKeys);
            m_sViewConnString = objConf.GetViewConnectionString(m_iClientId);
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
			string sSQL="";
			DbReader objRdr=null;
			XmlElement objNewElm=null;
			XmlElement objRoot=null;
            XmlElement objSearchNames = null;
            bool bCaseInSens = false;
            string sLangCode = string.Empty;
            const string SearchKeyword = "srh";
            string sPageId = string.Empty;
            Dictionary<string, string> strDictResourceValues = new Dictionary<string, string>();
            string sResourceVal = string.Empty;
            int iLangCode = 0;
            XmlElement objElm = null;
			try
            {
                sLangCode = ((XmlElement)p_objXmlDoc.SelectSingleNode("//LangId")).InnerText;
                iLangCode = Convert.ToInt32(sLangCode);
                objElm = ((XmlElement)p_objXmlDoc.SelectSingleNode("//PageId"));
                if (objElm != null)
                    sPageId = objElm.InnerText;

                sSQL = string.Format("SELECT RESOURCE_KEY, RESOURCE_VALUE FROM LOCAL_RESOURCE WHERE PAGE_ID='{0}' AND LANGUAGE_ID={1}", sPageId, Convert.ToInt32(iLangCode));
                using (objRdr = DbFactory.ExecuteReader(m_sViewConnString, sSQL.ToString()))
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
                sSQL = "SELECT DISTINCT SEARCH_CAT.CAT_ID,SEARCH_CAT.CAT_NAME FROM SEARCH_CAT ,SEARCH_VIEW WHERE SEARCH_CAT.CAT_ID = SEARCH_VIEW.CAT_ID ORDER BY SEARCH_CAT.CAT_ID";
                using (objRdr = DbFactory.GetDbReader(m_sConStr, sSQL))
                {
                    while (objRdr.Read())
                    {
                        if (!usePolicyManagement && (objRdr.GetInt32("CAT_ID").ToString() == "21"))
                        {
                            continue;
                        }
                        objNewElm = p_objXmlDoc.CreateElement("SearchCategory");
                        objNewElm.SetAttribute("CatId", objRdr.GetInt32("CAT_ID").ToString());
                        strDictResourceValues.TryGetValue(SearchKeyword + Regex.Replace(objRdr.GetString("CAT_NAME").ToString(), "[^a-zA-Z0-9]+", "").Replace(" ", ""), out sResourceVal);
                        objNewElm.SetAttribute("CatName", sResourceVal ?? objRdr.GetString("CAT_NAME").ToString());
                        objRoot.AppendChild(objNewElm);
                    }
                }

                using (DbConnection objDbconn = DbFactory.GetDbConnection(m_sConStr))
                {
                    objDbconn.Open();
                    if (objDbconn.DatabaseType.ToString() == Constants.DB_ORACLE)
                    {
                        bCaseInSens = IsCaseInSensitveSearch();
                        sSQL = !bCaseInSens ? "SELECT CAT_ID,VIEW_ID,VIEW_NAME,SYSTEM_SEARCH FROM SEARCH_VIEW ORDER BY VIEW_NAME" : "SELECT CAT_ID,VIEW_ID,VIEW_NAME,SYSTEM_SEARCH FROM SEARCH_VIEW ORDER BY UPPER(VIEW_NAME)";
                    }
                    else
                        sSQL = "SELECT CAT_ID,VIEW_ID,VIEW_NAME,SYSTEM_SEARCH FROM SEARCH_VIEW ORDER BY VIEW_NAME";
                }

                bool.TryParse(RMConfigurationManager.GetAppSetting(configKeys, "DisplayMobileSearchOnUI", m_sConStr, m_iClientId).ToString(), out bool bMobileSearchOnUI);
                bool.TryParse(RMConfigurationManager.GetAppSetting(configKeys, "DisplayMobileWindowsSearchOnUI", m_sConStr, m_iClientId).ToString(), out bool bMobilityWindowsSearchOnUI);
                sSQL = GetMobileSearchOnUI(sSQL, bMobileSearchOnUI, bMobilityWindowsSearchOnUI);

                bool.TryParse(RMConfigurationManager.GetAppSetting(configKeys, "DisplaySystemSearch", m_sConStr, m_iClientId).ToString(), out bool bDisplaySystemSearch);
                sSQL = DisplaySystemSearchQuery(sSQL, bDisplaySystemSearch);

                sSQL = GetWorkflowQuery(sSQL);

                GetSearchName(sSQL, p_objXmlDoc, objSearchNames);

                p_objXmlDoc.DocumentElement.AppendChild(objSearchNames);
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("QueryDesigner.Get.GetErr",m_iClientId),p_objEx);
			}
			
		}

        private static string GetMobileSearchOnUI(string sSQL, bool bMobileSearchOnUI, bool bMobilityWindowsSearchOnUI)
        {
            int iIndexOfOrder;
            switch (bMobileSearchOnUI)
            {
                case false:
                    switch (bMobilityWindowsSearchOnUI)
                    {
                        case false:
                            iIndexOfOrder = sSQL.IndexOf("ORDER BY");
                            sSQL = sSQL.Insert(iIndexOfOrder, "WHERE VIEW_ID > -100 ");
                            break;
                        case true:
                            iIndexOfOrder = sSQL.IndexOf("ORDER BY");
                            sSQL = sSQL.Insert(iIndexOfOrder, "WHERE (VIEW_ID <= -1000 OR VIEW_ID > -100)  ");
                            break;
                    }
                    break;
                case true:
                    switch (bMobilityWindowsSearchOnUI)
                    {
                        case false:
                        case true:
                            iIndexOfOrder = sSQL.IndexOf("ORDER BY");
                            sSQL = sSQL.Insert(iIndexOfOrder, "WHERE VIEW_ID > -1000 ");
                            break;
                    }
                    break;
            }

            return sSQL;
        }

        private static string DisplaySystemSearchQuery(string sSQL, bool bDisplaySystemSearch)
        {
            if (!bDisplaySystemSearch)
            {
                int indexOfOrder;
                if (sSQL.IndexOf("WHERE") <= 0)
                {
                    indexOfOrder = sSQL.IndexOf("ORDER BY");
                    sSQL = sSQL.Insert(indexOfOrder, " WHERE (SYSTEM_SEARCH IS NULL OR SYSTEM_SEARCH =0)  ");
                }
                else
                {
                    indexOfOrder = sSQL.IndexOf("ORDER BY");
                    sSQL = sSQL.Insert(indexOfOrder, "  AND (SYSTEM_SEARCH IS NULL OR SYSTEM_SEARCH =0)  ");
                }
            }

            return sSQL;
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
                            objNewElm.SetAttribute("SystemSearch", Conversion.ConvertObjToStr(objRdr.GetValue("SYSTEM_SEARCH")));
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

        private string GetSearchInterfaceName(DbReader objRdr, XmlElement objNewElm, string sSearchInterface)
        {
            if (Conversion.ConvertObjToBool(objRdr.GetValue("SYSTEM_SEARCH"), m_iClientId))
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
    }
}