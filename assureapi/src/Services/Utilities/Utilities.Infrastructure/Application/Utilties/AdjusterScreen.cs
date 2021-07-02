using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using System;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Xml;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;
using Utilities = Claims.Common.Utilities;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   AdjusterScreen form
    /// </summary>
    public class AdjusterScreen : UtilitiesUIBase
    {
        /// <summary>
        /// Database fields mapping string array
        /// </summary>
        private string[,] arrFields = {
            {"RowId", "AUTO_ASSIGN_ID"},
            {"AutoAssignID","AUTO_ASSIGN_ID"},
            {"AdjusterEID","ADJ_EID"},
            {"AddedByUser","ADDED_BY_USER"},
            {"UpdatedByUser","UPDATED_BY_USER"},
            {"DateTimeRecordAdded","DTTM_RCD_ADDED"},
            {"DateTimeRecordLastUpdated","DTTM_RCD_LAST_UPD"},
            {"SkipWorkItems","SKIP_WORK_ITEMS"},
            {"ForceWorkItems","FORCE_WORK_ITEMS"},
            {"DeptEIds","DEPT_EIDS"},
            {"LOBCodes","LOB_CODES"},
            {"ClaimTypeCodes","CLAIM_TYPE_CODES"},
            {"JurisdictionCodes","JURISDICTION_CODES"}
          };

        private int m_iClientId = 0;
        private string m_LangCode = string.Empty;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        /// <summary>
        /// Default constructor with connection string
        /// </summary>
        /// <param name="p_sConnString">Connection String</param>
        public AdjusterScreen(string p_UserName, string p_Password, string p_sDatabaseName, string p_sConnString, int p_iClientId, string p_LangCode, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
        {
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;
            ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
            m_LangCode = p_LangCode;
            this.Initialize();
        }

        /// <summary>
        /// Initialize the variables and properties
        /// </summary>
        new private void Initialize()
        {
            TableName = "AUTO_ASSIGN_ADJ";
            KeyField = "AUTO_ASSIGN_ID";
            base.InitFields(arrFields);
            base.Initialize();
        }

        /// <summary>
        /// Ge the structure for a new record
        /// </summary>
        /// <param name="p_objXMLDocument">XML Doc</param>
        /// <returns>Xmldocument with structure</returns>
        public XmlDocument New(XmlDocument p_objXMLDocument)
        {
            try
            {
                return p_objXMLDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("NewError", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Get the data for a particular id
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document</param>
        /// <returns>xml data and structure</returns>
        public XmlDocument Get(XmlDocument p_objXmlDocument)
        {
            XmlNodeList objNodeList = null;
            string sControlType = "";
            string sValue = "";
            try
            {
                XMLDoc = p_objXmlDocument;
                base.Get();
                objNodeList = p_objXmlDocument.GetElementsByTagName("control");
                foreach (XmlElement objXmlElement in objNodeList)
                {
                    if (objXmlElement.GetAttribute("name") == "AdjusterEID")
                    {
                        sValue = objXmlElement.InnerText;
                        sControlType = objXmlElement.GetAttribute("type").ToLower();
                        switch (sControlType)
                        {
                            case "entitylookup":
                                objXmlElement.SetAttribute("codeid", sValue);
                                objXmlElement.InnerText = UTILITY.GetEmpDetails(sValue, base.ConnectString, m_iClientId);
                                break;
                        }
                    }
                }
                p_objXmlDocument = ReloadNonAvailPlan(p_objXmlDocument);
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("AdjusterGetError", m_iClientId), p_objEx);
            }
            finally
            {
                objNodeList = null;
            }

        }

        /// <summary>
        /// Deletes a particular record
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document</param>
        /// <returns>next record if any</returns>
        public XmlDocument Delete(XmlDocument p_objXmlDocument)
        {
            XmlElement objElm = null;
            try
            {
                XMLDoc = p_objXmlDocument;
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Org']");
                if (objElm != null)
                {
                    base.WhereClause = "ORG_EID=" + objElm.InnerText;
                }
                base.Delete();
                return XMLDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("AdjusterDeleteError", m_iClientId), p_objEx);
            }
            finally
            {
                objElm = null;
            }
        }

        /// <summary>
        /// Saves the current record
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document with data to save it</param>
        /// <param name="strLoggedInUser">Logged in user name</param>
        /// <returns>Saved data alogn with its xml structure</returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument, string strLoggedInUser)
        {
            string sAutoAdjID = string.Empty;
            string sOrgId = string.Empty;
            string sSkipWorkItems = string.Empty;
            string sForceWorkItems = string.Empty;
            string sAdjEId = string.Empty;
            string sDeptEIds = string.Empty;
            string sLOBCodes = string.Empty;
            string sClaimTypeCodes = string.Empty;
            string sJurisdictionCodes = string.Empty;
            StringBuilder strSQL = new StringBuilder();
            string sSQL = string.Empty;
            XmlElement objElm = null;
            bool bIsOracle = DbFactory.IsOracleDatabase(ConnectString);
            DbReader objDbReader = null;


            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='AutoAssignID']");
            sAutoAdjID = GetNodeValue(objElm);

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SkipWorkItems']");
            sSkipWorkItems = GetNodeValue(objElm);

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ForceWorkItems']");
            sForceWorkItems = GetNodeValue(objElm);

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='AdjusterEID']");
            
            sAdjEId = GetNodeAttribute(objElm);


            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name ='LOBCodes']");
            sLOBCodes = GetNodeAttributeValue(objElm);

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name ='DeptEIds']");
            sDeptEIds = GetNodeAttributeValue(objElm);

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name ='ClaimTypeCodes']");
            sClaimTypeCodes = GetNodeAttributeValue(objElm);

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name ='JurisdictionCodes']");
            sJurisdictionCodes = GetNodeAttributeValue(objElm);

            if (string.IsNullOrEmpty(sSkipWorkItems))
            {
                sSkipWorkItems = "0";
            }

            if (string.IsNullOrEmpty(sForceWorkItems))
            {
                sForceWorkItems = "0";
            }

            if (string.IsNullOrEmpty(sAdjEId) || sAdjEId == "0")
            {
                throw new RMAppException(Globalization.GetString("NoAdjusterSaveError", m_iClientId));
            }

            Dictionary<string, object> dictParams = new Dictionary<string, object>();

            strSQL.Append(String.Format("SELECT AUTO_ASSIGN_ID FROM AUTO_ASSIGN_ADJ WHERE ADJ_EID = {0}", "~ADJ_EID~"));
            dictParams.Add("ADJ_EID", sAdjEId);

            if (!string.IsNullOrEmpty(sAutoAdjID))
            {
                strSQL.Append(String.Format(" AND AUTO_ASSIGN_ID <> {0}", "~AUTO_ASSIGN_ID~"));
                dictParams.Add("AUTO_ASSIGN_ID", sAutoAdjID);
            }

            if (!string.IsNullOrEmpty(sDeptEIds))
            {
                strSQL.Append(String.Format(" AND (DEPT_EIDS IS NULL OR {0})", Claims.Common.Utilities.GetMultiCodeFieldWhereClauseSearchForAnyItem("DEPT_EIDS", sDeptEIds, bIsOracle)));
            }
            if (!string.IsNullOrEmpty(sLOBCodes))
            {
                strSQL.Append(String.Format(" AND (LOB_CODES IS NULL OR {0})", Claims.Common.Utilities.GetMultiCodeFieldWhereClauseSearchForAnyItem("LOB_CODES", sLOBCodes, bIsOracle)));
            }
            if (!string.IsNullOrEmpty(sClaimTypeCodes))
            {
                strSQL.Append(String.Format(" AND (CLAIM_TYPE_CODES IS NULL OR {0})", Claims.Common.Utilities.GetMultiCodeFieldWhereClauseSearchForAnyItem("CLAIM_TYPE_CODES", sClaimTypeCodes, bIsOracle)));
            }
            if (!string.IsNullOrEmpty(sJurisdictionCodes))
            {
                strSQL.Append(String.Format(" AND (JURISDICTION_CODES IS NULL OR {0})", Claims.Common.Utilities.GetMultiCodeFieldWhereClauseSearchForAnyItem("JURISDICTION_CODES", sJurisdictionCodes, bIsOracle)));
            }

            bool throwException = false;
            using (objDbReader = DbFactory.ExecuteReader(ConnectString, strSQL.ToString(), dictParams))
            {
                if (objDbReader != null && objDbReader.Read())
                {
                    throwException = true;
                }
            }
            if (throwException)
                throw new RMAppException(Globalization.GetString("AutoAdjNotUniqueSaveError", m_iClientId));

            if (!string.IsNullOrEmpty(sAutoAdjID) && sAutoAdjID != "0")
            {

                DbWriter writer = DbFactory.GetDbWriter(ConnectString);
                writer.Tables.Add("AUTO_ASSIGN_ADJ");
                writer.Where.Add(String.Format("AUTO_ASSIGN_ID={0}", sAutoAdjID));

                writer.Fields.Add("ADJ_EID", sAdjEId);
                writer.Fields.Add("SKIP_WORK_ITEMS", sSkipWorkItems);
                writer.Fields.Add("UPDATED_BY_USER", strLoggedInUser);
                writer.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
                writer.Fields.Add("DEPT_EIDS", " " + SortCodes(sDeptEIds) + " ");
                writer.Fields.Add("LOB_CODES", " " + SortCodes(sLOBCodes) + " ");
                writer.Fields.Add("FORCE_WORK_ITEMS", sForceWorkItems);
                writer.Fields.Add("CLAIM_TYPE_CODES", " " + SortCodes(sClaimTypeCodes) + " ");
                writer.Fields.Add("JURISDICTION_CODES", " " + SortCodes(sJurisdictionCodes) + " ");
                writer.Execute();
            }
            else
            {
                long lngAutoAssignID = Claims.Common.Utilities.GetNextUID(ConnectString, "AUTO_ASSIGN_ADJ", m_iClientId);

                DbWriter writer = DbFactory.GetDbWriter(ConnectString);
                writer.Tables.Add("AUTO_ASSIGN_ADJ");

                writer.Fields.Add("AUTO_ASSIGN_ID", lngAutoAssignID);
                writer.Fields.Add("ADJ_EID", sAdjEId);
                writer.Fields.Add("SKIP_WORK_ITEMS", sSkipWorkItems);
                writer.Fields.Add("ADDED_BY_USER", strLoggedInUser);
                writer.Fields.Add("UPDATED_BY_USER", strLoggedInUser);
                writer.Fields.Add("DTTM_RCD_ADDED", Conversion.ToDbDateTime(DateTime.Now));
                writer.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
                writer.Fields.Add("DEPT_EIDS", " " + SortCodes(sDeptEIds) + " ");
                writer.Fields.Add("LOB_CODES", " " + SortCodes(sLOBCodes) + " ");
                writer.Fields.Add("FORCE_WORK_ITEMS", sForceWorkItems);
                writer.Fields.Add("CLAIM_TYPE_CODES", " " + SortCodes(sClaimTypeCodes) + " ");
                writer.Fields.Add("JURISDICTION_CODES", " " + SortCodes(sJurisdictionCodes) + " ");
                writer.Execute();
            }
            return XMLDoc;
        }

        /// <summary>
        /// Get the data for a particular id
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document</param>
        /// <returns>xml data and structure</returns>
        public XmlDocument ReloadNonAvailPlan(XmlDocument p_objXmlDocument)
        {
            string sAdjusterID = string.Empty;
            DataSet objDs = null;
            XmlDocument subDoc = null;
            XmlElement objLstRow = null;
            XmlElement objRowTxt = null;
            XmlNode objNode = null;
            XmlNodeList objNodLst = null;
            XmlElement objElm = null;
            LocalCache objLocalCache = null;
            string sSQL = "";
            string sDeptEIds = string.Empty;
            string sLOBCodes = string.Empty;
            string sClaimTypeCodes = string.Empty;
            string sJurisdictionCodes = string.Empty;
            try
            {
                objLocalCache = new LocalCache(ConnectString, m_iClientId, localConfig, connectionStrings);
                subDoc = new XmlDocument();
                subDoc.LoadXml("<NonAvailPlan><listhead><RowId>Rowid</RowId><StartDateTime type='Date'>Start Date Time</StartDateTime><EndDateTime type='Date'>End Date Time</EndDateTime></listhead></NonAvailPlan>");

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='AdjusterEID']");
                if (objElm != null)
                {
                    sAdjusterID = objElm.GetAttribute("codeid");
                }

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DeptEIds']");
                if (HasChildNode(objElm))
                {
                    sDeptEIds = objElm.GetAttribute("codeid");
                    UTILITY.GetXmlMultiCodeInfo(ref objElm, ref p_objXmlDocument, sDeptEIds, ref objLocalCache, m_iClientId);
                }

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='LOBCodes']");
                if (HasChildNode(objElm))
                {
                    sLOBCodes = objElm.GetAttribute("codeid");
                    UTILITY.GetXmlMultiCodeInfo(ref objElm, ref p_objXmlDocument, sLOBCodes, ref objLocalCache, m_iClientId);
                }

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ClaimTypeCodes']");
                if (HasChildNode(objElm))
                {
                    sClaimTypeCodes = objElm.GetAttribute("codeid");
                    UTILITY.GetXmlMultiCodeInfo(ref objElm, ref p_objXmlDocument, sClaimTypeCodes, ref objLocalCache, m_iClientId);
                }

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='JurisdictionCodes']");
                if (HasChildNode(objElm))
                {
                    sJurisdictionCodes = objElm.GetAttribute("codeid");
                    UTILITY.GetXmlMultiCodeInfo(ref objElm, ref p_objXmlDocument, sJurisdictionCodes, ref objLocalCache, m_iClientId);
                }

                if (sAdjusterID != "")
                {
                    sSQL = string.Format("SELECT ROW_ID, ENTITY_NON_AVL_START, ENTITY_NON_AVL_END FROM ENTITY_NON_AVL WHERE ENTITY_ID = {0}", "~ENTITY_ID~");
                    Dictionary<string, object> dictParams = new Dictionary<string, object>();
                    dictParams.Add("ENTITY_ID", sAdjusterID);

                    using (objDs = DbFactory.ExecuteDataSet(ConnectString, sSQL, dictParams, m_iClientId))
                    {
                        objNode = p_objXmlDocument.SelectSingleNode("//*[name()='NonAvailPlan']");
                        objNodLst = objNode.ChildNodes;
                        int i = 0;
                        while (i < objNodLst.Count)
                        {
                            XmlNode objTempNode = objNodLst[i];
                            if (objTempNode.Name == "listrow")
                            {
                                objTempNode.ParentNode.RemoveChild(objTempNode);
                                i = i - 1;
                            }
                            i = i + 1;
                        }

                        subDoc.DocumentElement.InnerXml = objNode.InnerXml;

                        foreach (DataRow objRow in objDs.Tables[0].Rows)
                        {
                            objLstRow = subDoc.CreateElement("listrow");
                            objRowTxt = subDoc.CreateElement("RowId");
                            objRowTxt.InnerText = objRow["ROW_ID"].ToString();
                            objLstRow.AppendChild(objRowTxt);
                            objRowTxt = subDoc.CreateElement("StartDateTime");
                            objRowTxt.InnerText = objRow["ENTITY_NON_AVL_START"].ToString();
                            objRowTxt.InnerText = Conversion.GetUIDate((objRowTxt.InnerText).ToString(), m_LangCode, m_iClientId, localConfig, connectionStrings) + " " + Conversion.GetUITime((objRowTxt.InnerText).ToString(), m_LangCode, m_iClientId, localConfig, connectionStrings);
                            objLstRow.AppendChild(objRowTxt);
                            objRowTxt = subDoc.CreateElement("EndDateTime");
                            objRowTxt.InnerText = objRow["ENTITY_NON_AVL_END"].ToString();
                            objRowTxt.InnerText = Conversion.GetUIDate((objRowTxt.InnerText).ToString(), m_LangCode, m_iClientId, localConfig, connectionStrings) + " " + Conversion.GetUITime((objRowTxt.InnerText).ToString(), m_LangCode, m_iClientId, localConfig, connectionStrings);
                            objLstRow.AppendChild(objRowTxt);
                            subDoc.DocumentElement.AppendChild((XmlNode)objLstRow);
                        }
                    }
                }
                XmlDocumentFragment objDocFrag = p_objXmlDocument.CreateDocumentFragment();
                objDocFrag.InnerXml = subDoc.SelectSingleNode("//*[name()='NonAvailPlan']").InnerXml;

                XmlNode InsertLoc = p_objXmlDocument.DocumentElement.SelectSingleNode("NonAvailPlan");
                InsertLoc.InnerXml = objDocFrag.InnerXml;
                return p_objXmlDocument;
            }

            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("AdjusterReloadError", m_iClientId), p_objEx);
            }
            finally
            {
                objLstRow = null;
                objRowTxt = null;
                objNode = null;
                objNodLst = null;
                objElm = null;
                subDoc = null;
            }
        }

        private void GetXmlMultiCodeInfo(ref XmlElement objXmlElement, ref XmlDocument objXmlDoc, string sValue, ref LocalCache objLocalCache)
        {
            StringBuilder serializedStr = new StringBuilder();
            XmlElement objTempXmlElement = null;
            string[] splitItems = null;
            string sType = string.Empty;
            string sShortCode = string.Empty;
            string sDesc = string.Empty;
            if (!string.IsNullOrEmpty(sValue))
            {
                sType = objXmlElement.GetAttribute("type").ToLower();
                objXmlElement.SetAttribute("codeid", sValue);
                splitItems = sValue.Split((char)32);
                for (int i = 0; i < splitItems.Length; i++)
                {
                    if (serializedStr.Length > 0)
                    {
                        serializedStr.Remove(0, serializedStr.Length);
                    }
                    switch (sType)
                    {
                        case "multilob":
                        case "multiclaimtype":
                            objLocalCache.GetCodeInfo(Claims.Common.Conversion.ConvertObjToInt(splitItems[i], m_iClientId), ref sShortCode, ref sDesc);
                            serializedStr.Append(String.Format("{0} {1}", sShortCode, sDesc));
                            break;
                        case "multijurisdiction":
                            objLocalCache.GetStateInfo(Claims.Common.Conversion.ConvertObjToInt(splitItems[i], m_iClientId), ref sShortCode, ref sDesc);
                            serializedStr.Append(String.Format("{0} {1}", sShortCode, sDesc));
                            break;
                        case "multiorg":
                            serializedStr.Append(UTILITY.GetOrgName(splitItems[i], objLocalCache.DbConnectionString, m_iClientId, localConfig, connectionStrings));
                            break;
                        case "default":
                        case "":
                        default:
                            serializedStr.Append(splitItems[i]);
                            break;
                    }

                    objTempXmlElement = objXmlDoc.CreateElement("Types");
                    objTempXmlElement.SetAttribute("value", splitItems[i]);
                    objTempXmlElement.InnerText = serializedStr.ToString();

                    objXmlElement.AppendChild(objTempXmlElement);

                }
            }
        }

        private object SortCodes(string sCodes)
        {
            string[] splitItems = null;
            if (string.IsNullOrEmpty(sCodes))
            {
                return System.DBNull.Value;
            }
            else
            {
                splitItems = sCodes.Split(' ');
                Array.Sort(splitItems);
                for (int i = 0; i < splitItems.Length; i++)
                {
                    if (i == 0)
                    {
                        sCodes = splitItems[i];
                    }
                    else
                    {
                        sCodes = sCodes + ' ' + splitItems[i];
                    }
                }
            }
            return sCodes;
        }

        private bool HasChildNode(XmlElement objElm)
        {
            return objElm != null && objElm.ChildNodes.Count == 0;
        }

        private string GetNodeValue(XmlElement objElm)
        {
            if (objElm != null)
            {
                return objElm.InnerText;
            }
            else
            {
                return string.Empty;
            }
        }

        private string GetNodeAttribute(XmlElement objElm)
        {
            if (objElm != null)
            {
                return objElm.GetAttribute("codeid");
            }
            else
            {
                return string.Empty;
            }
        }

        private string GetNodeAttributeValue(XmlElement objElm)
        {
            if (objElm != null && objElm.Attributes["codeid"] != null)
            {
                return objElm.Attributes["codeid"].Value;
            }
            else
            {
                return string.Empty;
            }
        }
    }
}
