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
        private readonly string[,] arrFields = {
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

        private readonly int m_iClientId = 0;
        private readonly string m_LangCode;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Default constructor with connection string
        /// </summary>
        /// <param name="p_sConnString">Connection String</param>
        public AdjusterScreen( string p_sConnString, int p_iClientId, string p_LangCode, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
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
            XmlNodeList objNodeList;
            try
            {
                XMLDoc = p_objXmlDocument;
                base.Get();
                objNodeList = p_objXmlDocument.GetElementsByTagName("control");
                foreach (XmlElement objXmlElement in objNodeList)
                {
                    if (objXmlElement.GetAttribute("name") == "AdjusterEID")
                    {
                        string sValue = objXmlElement.InnerText;
                        string sControlType = objXmlElement.GetAttribute("type").ToLower();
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

        }

        /// <summary>
        /// Deletes a particular record
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document</param>
        /// <returns>next record if any</returns>
        public XmlDocument Delete(XmlDocument p_objXmlDocument)
        {
            XmlElement objElm;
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
        }

        /// <summary>
        /// Saves the current record
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document with data to save it</param>
        /// <param name="strLoggedInUser">Logged in user name</param>
        /// <returns>Saved data alogn with its xml structure</returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument, string strLoggedInUser)
        {
            StringBuilder strSQL = new StringBuilder();
            bool bIsOracle = DbFactory.IsOracleDatabase(ConnectString);
            XmlElement objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='AutoAssignID']");
            string sAutoAdjID = GetNodeValue(objElm);

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SkipWorkItems']");
            string sSkipWorkItems = GetNodeValue(objElm);

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ForceWorkItems']");
            string sForceWorkItems = GetNodeValue(objElm);

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='AdjusterEID']");

            string sAdjEId = GetNodeAttribute(objElm);


            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name ='LOBCodes']");
            string sLOBCodes = GetNodeAttributeValue(objElm);

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name ='DeptEIds']");
            string sDeptEIds = GetNodeAttributeValue(objElm);

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name ='ClaimTypeCodes']");
            string sClaimTypeCodes = GetNodeAttributeValue(objElm);

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name ='JurisdictionCodes']");
            string sJurisdictionCodes = GetNodeAttributeValue(objElm);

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
            DbReader objDbReader;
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
            XmlDocument subDoc;
            XmlElement objRowTxt;
            XmlElement objLstRow;
            XmlNode objNode;
            XmlNodeList objNodLst;
            XmlElement objElm;
            try
            {
                LocalCache objLocalCache = new LocalCache(ConnectString, m_iClientId, localConfig, connectionStrings);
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
                    string sDeptEIds = objElm.GetAttribute("codeid");
                    UTILITY.GetXmlMultiCodeInfo(ref objElm, ref p_objXmlDocument, sDeptEIds, ref objLocalCache, m_iClientId);
                }

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='LOBCodes']");
                if (HasChildNode(objElm))
                {
                    string sLOBCodes = objElm.GetAttribute("codeid");
                    UTILITY.GetXmlMultiCodeInfo(ref objElm, ref p_objXmlDocument, sLOBCodes, ref objLocalCache, m_iClientId);
                }

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ClaimTypeCodes']");
                if (HasChildNode(objElm))
                {
                    string sClaimTypeCodes = objElm.GetAttribute("codeid");
                    UTILITY.GetXmlMultiCodeInfo(ref objElm, ref p_objXmlDocument, sClaimTypeCodes, ref objLocalCache, m_iClientId);
                }

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='JurisdictionCodes']");
                if (HasChildNode(objElm))
                {
                    string sJurisdictionCodes = objElm.GetAttribute("codeid");
                    UTILITY.GetXmlMultiCodeInfo(ref objElm, ref p_objXmlDocument, sJurisdictionCodes, ref objLocalCache, m_iClientId);
                }

                if (sAdjusterID != "")
                {
                    string sSQL = string.Format("SELECT ROW_ID, ENTITY_NON_AVL_START, ENTITY_NON_AVL_END FROM ENTITY_NON_AVL WHERE ENTITY_ID = {0}", "~ENTITY_ID~");
                    Dictionary<string, object> dictParams = new Dictionary<string, object>
                    {
                        { "ENTITY_ID", sAdjusterID },
                    };

                    DataSet objDs;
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
                                i--;
                            }
                            i++;
                        }

                        subDoc.DocumentElement.InnerXml = objNode.InnerXml;

                        foreach (DataRow objRow in objDs.Tables[0].Rows)
                        {
                            string sValueStartDate = objRow["ENTITY_NON_AVL_START"].ToString();
                            string sValueEndDate = objRow["ENTITY_NON_AVL_END"].ToString();
                            objLstRow = subDoc.CreateElement("listrow");
                            objRowTxt = subDoc.CreateElement("RowId");
                            objRowTxt.InnerText = objRow["ROW_ID"].ToString();
                            objLstRow.AppendChild(objRowTxt);
                            objRowTxt = subDoc.CreateElement("StartDateTime");
                            objRowTxt.InnerText = Conversion.GetUIDate((sValueStartDate).ToString(), m_LangCode, m_iClientId, localConfig, connectionStrings) + " " + Conversion.GetUITime((sValueStartDate).ToString(), m_LangCode, m_iClientId, localConfig, connectionStrings);
                            objLstRow.AppendChild(objRowTxt);
                            objRowTxt = subDoc.CreateElement("EndDateTime");
                            objRowTxt.InnerText = Conversion.GetUIDate((sValueEndDate).ToString(), m_LangCode, m_iClientId, localConfig, connectionStrings) + " " + Conversion.GetUITime((sValueEndDate).ToString(), m_LangCode, m_iClientId, localConfig, connectionStrings);
                            objLstRow.AppendChild(objRowTxt);
                            objRowTxt = subDoc.CreateElement("sDate");
                            objRowTxt.InnerText = Conversion.GetDate(sValueStartDate.Substring(0, 8).ToString());
                            objLstRow.AppendChild(objRowTxt);
                            objRowTxt = subDoc.CreateElement("sTime");
                            objRowTxt.InnerText = Conversion.GetTime(sValueStartDate.Substring(8).ToString()).ToString();
                            objLstRow.AppendChild(objRowTxt);
                            objRowTxt = subDoc.CreateElement("eDate");
                            objRowTxt.InnerText = Conversion.GetDate(sValueEndDate.Substring(0, 8).ToString());
                            objLstRow.AppendChild(objRowTxt);
                            objRowTxt = subDoc.CreateElement("eTime");
                            objRowTxt.InnerText = Conversion.GetTime(sValueEndDate.Substring(8).ToString()).ToString();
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
        }

        private static object SortCodes(string sCodes)
        {
            StringBuilder codes = new StringBuilder();
            if (string.IsNullOrEmpty(sCodes))
            {
                return System.DBNull.Value;
            }
            else
            {
                string[] splitItems = sCodes.Split(' ');
                Array.Sort(splitItems);
                for (int i = 0; i < splitItems.Length; i++)
                {

                    if (i == 0)
                    {
                        codes = codes.Append(splitItems[i]);
                    }
                    else
                    {
                        codes = codes.Append(" " + splitItems[i]);
                    }
                }
            }
            return codes;
        }

        private static bool HasChildNode(XmlElement objElm)
        {
            return objElm != null && objElm.ChildNodes.Count == 0;
        }

        private static string GetNodeValue(XmlElement objElm)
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

        private static string GetNodeAttribute(XmlElement objElm)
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

        private static string GetNodeAttributeValue(XmlElement objElm)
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
