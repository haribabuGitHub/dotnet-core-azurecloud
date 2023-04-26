namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Data;
    using System.Text;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities = Claims.Common.Utilities;

    /// <summary>
    /// Purpose :   Adjuster Screen List Form.
    /// </summary>
    public class AdjusterScreens : UtilitiesUIListBase
    {
        /// <summary>
        /// Private database field mapping string array
        /// </summary>
        private readonly string[,] arrFields =
        {
            { "AutoAssignID", "AUTO_ASSIGN_ID" },
            { "AdjusterEID", "ADJ_EID" },
            { "ClaimCounter", "CLAIM_COUNTER" },
            { "AddedByUser", "ADDED_BY_USER" },
            { "UpdatedByUser", "UPDATED_BY_USER" },
            { "DateTimeRecordAdded", "DTTM_RCD_ADDED" },
            { "DateTimeRecordLastUpdated", "DTTM_RCD_LAST_UPD" },
            { "ForceWorkItems", "FORCE_WORK_ITEMS" },
            { "SkipWorkItems", "SKIP_WORK_ITEMS" },
            { "LOBs", "LOB_CODES" },
            { "Departments", "DEPT_EIDS" },
            { "ClaimTypes", "CLAIM_TYPE_CODES" },
            { "Jurisdictions", "JURISDICTION_CODES" },
            { "CurrentlyAvailable", "AVAILABILITY" },
        };

        /// <summary>
        /// IConfiguration Service.
        /// </summary>
        private readonly IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdjusterScreens"/> class.
        /// </summary>
        /// <param name="p_sConnString">Input Connection String parameter</param>
        public AdjusterScreens(UserLogin userLogin) : base(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin, userLogin.Configuration, userLogin.ConnectionStrings)
        {
            ConnectString = userLogin.objRiskmasterDatabase.ConnectionString;
            m_iClientId = userLogin.ClientId;
            localConfig = userLogin.Configuration;
            connectionStrings = userLogin.ConnectionStrings;
            this.Initialize();
        }


        /// <summary>
        /// Initialize the variables and properties
        /// </summary>
        new private void Initialize()
        {
            base.TableName = "AUTO_ASSIGN_ADJ";
            base.KeyField = "AUTO_ASSIGN_ID";
            base.RadioName = "AdjusterScreensList";
            base.WhereClause = "";
            base.OrderByClause = "AUTO_ASSIGN_ID";
            base.InitFields(arrFields);
            base.Initialize();
        }
        readonly int m_iClientId = 0;

        /// <summary>
        /// Get the data for the holidays list
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document with data and structure</param>
        /// <returns>xml structure and data</returns>
        public XmlDocument Get(XmlDocument p_objXmlDocument)
        {
            try
            {
                XMLDoc = p_objXmlDocument;
                p_objXmlDocument = PopulateScreenXML(p_objXmlDocument);
                //End
                XmlNodeList objNodLst = p_objXmlDocument.SelectNodes("//listrow");
                LocalCache objCache;
                using (objCache = new LocalCache(base.ConnectString, m_iClientId, localConfig, connectionStrings))
                {
                    SetScreenXML(ref objNodLst, ref objCache);
                }
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                if (p_objEx.Message != string.Empty)
                {
                    throw new RMAppException(p_objEx.Message, p_objEx);
                }
                throw new RMAppException(Globalization.GetString("AdjustersGetError", m_iClientId), p_objEx);
            }
        }

        private void SetScreenXML(ref XmlNodeList objNodLst, ref LocalCache objCache)
        {
            foreach (XmlElement objElm in objNodLst)
            {
                bool skipToNext = false;
                foreach (XmlElement objChildElement in objElm.ChildNodes)
                {
                    switch (objChildElement.Name)
                    {
                        case "AdjusterEID":
                            string sAdjID = objChildElement.InnerText;
                            int lAdjID = sAdjID.Length;
                            objChildElement.InnerText = GetAdjusterEID(sAdjID, lAdjID, objChildElement);
                            break;
                        case "RowId":
                            if (objChildElement.InnerText == "0")
                                skipToNext = true;
                            break;
                        case "Departments":
                            objChildElement.InnerText = UTILITY.GetMultiCodeInfo("orgh", objChildElement.InnerText, ref objCache, m_iClientId);
                        SetInnerTextToAll(objChildElement);
                            break;
                        case "LOBs":
                            objChildElement.InnerText = UTILITY.GetMultiCodeInfo("LINE_OF_BUSINESS", objChildElement.InnerText, ref objCache, m_iClientId);
                        SetInnerTextToAll(objChildElement);
                            break;
                        case "ClaimTypes":
                            objChildElement.InnerText = UTILITY.GetMultiCodeInfo("CLAIM_TYPE", objChildElement.InnerText, ref objCache, m_iClientId);
                        SetInnerTextToAll(objChildElement);
                            break;
                        case "Jurisdictions":
                            objChildElement.InnerText = UTILITY.GetMultiCodeInfo("STATES", objChildElement.InnerText, ref objCache, m_iClientId);
                        SetInnerTextToAll(objChildElement);
                            break;
                    }
                    if (skipToNext)
                    {
                        break;
                    }
                }
            }
        }

        private string GetAdjusterEID(string sAdjID, int lAdjID, XmlElement objChildElement)
        {
            string returnValue = lAdjID > 0 && sAdjID.Substring(0, 1) == "*"
                                 ? UTILITY.GetEmpDetails(objChildElement.InnerText[1..lAdjID], base.ConnectString, m_iClientId) + " *"
                                 : UTILITY.GetEmpDetails(objChildElement.InnerText, base.ConnectString, m_iClientId);
            return returnValue;
        }

        private static void SetInnerTextToAll(XmlElement objChildElement)
        {
            if (string.IsNullOrEmpty(objChildElement.InnerText))
            {
                objChildElement.InnerText = "All";
            }
        }


        /// <summary>
        /// to populate the screen XML as per new requirement 
        /// grouped by department and then adjuster name
        /// </summary>
        protected XmlDocument PopulateScreenXML(XmlDocument p_objXmlDocument)
        {
            DataSet objDs2 = null;
            XmlNode objNode = null;
            XmlNodeList objNodLst = null;
            StringBuilder sbSQL = new StringBuilder();
            StringBuilder sbSQL2 = new StringBuilder();
            DataFieldList m_FieldList = new DataFieldList();
            bool bSeparateSameCriteria = true;
            string sSqlConcatenationIdentifier = "+";
            string sSqlOracleConcatenationIdentifier = "||";
            string sUniqueCombination = string.Empty;
            string sNextAdj = string.Empty;
            StringBuilder strSql = new StringBuilder();
            this.SetFieldList(m_FieldList);

            try
            {
                GetSeparateSameCriteria(p_objXmlDocument, ref objNode, ref bSeparateSameCriteria);

                string sDefaultOrderBy = "DEPT_EIDS, CLAIM_TYPE_CODES, LOB_CODES, JURISDICTION_CODES";
                sDefaultOrderBy = bSeparateSameCriteria ? sDefaultOrderBy + " ,ADJ_NAME" : "ADJ_NAME " + " ," + sDefaultOrderBy;
                bool bIsOracle = DbFactory.IsOracleDatabase(ConnectString);

                if (bIsOracle)
                {
                    sSqlConcatenationIdentifier = sSqlOracleConcatenationIdentifier;
                }
                sbSQL.Append("SELECT AUTO_ASSIGN_ID, ADJ_EID, SKIP_WORK_ITEMS, FORCE_WORK_ITEMS, LOB_CODES, DEPT_EIDS, CLAIM_TYPE_CODES, JURISDICTION_CODES");
                GetClaimAdjusterCountQuery(sbSQL, bIsOracle);

                sbSQL.Append(string.Format(", ( SELECT LAST_NAME {0} ', ' {0} FIRST_NAME FROM ENTITY EN WHERE EN.ENTITY_ID=ADJ.ADJ_EID) ADJ_NAME", sSqlConcatenationIdentifier));
                sbSQL.Append(string.Format(" FROM AUTO_ASSIGN_ADJ ADJ ORDER BY {0}", sDefaultOrderBy));

                sbSQL2.Append(string.Format("SELECT ENTITY_ID, (CASE WHEN {0} >= ENTITY_NON_AVL_START AND {0} <= ENTITY_NON_AVL_END THEN '1No' ELSE CASE WHEN {0} < ENTITY_NON_AVL_START THEN '2Yes; till ' {1} ENTITY_NON_AVL_START ELSE '3Yes' END END) AVL FROM ENTITY_NON_AVL ORDER BY AVL", Claims.Common.Conversion.ToDbDateTime(DateTime.Now), sSqlConcatenationIdentifier));

                using (DataSet objDs = DbFactory.GetDataSet(ConnectString, sbSQL.ToString(), m_iClientId))
                using (objDs2 = DbFactory.GetDataSet(ConnectString, sbSQL2.ToString(), m_iClientId))
                {
                    objNode = p_objXmlDocument.SelectSingleNode("//*[name()='" + base.RadioName + "']");
                    objNodLst = objNode.ChildNodes.Item(0).ChildNodes;

                    foreach (DataRow objRow in objDs.Tables[0].Rows)
                    {
                        string sDept_EIds = objRow["DEPT_EIDS"].ToString().Trim();
                        string sClaimType_Codes = objRow["CLAIM_TYPE_CODES"].ToString().Trim();
                        string sLOB_Codes = objRow["LOB_CODES"].ToString().Trim();
                        string sJurisdiction_Codes = objRow["JURISDICTION_CODES"].ToString().Trim();
                        XmlElement objLstRow;
                        XmlElement objRowTxt;
                        string uniqueCombination = sDept_EIds + sClaimType_Codes + sLOB_Codes + sJurisdiction_Codes + " ";
                        if (bSeparateSameCriteria && sUniqueCombination != uniqueCombination)
                        {
                            sNextAdj = string.Empty;
                            long lastDTTM = 0;
                            int SWI = 0;
                            sUniqueCombination = sDept_EIds + sClaimType_Codes + sLOB_Codes + sJurisdiction_Codes + " ";
                            CreateListRow(p_objXmlDocument, objNode, objNodLst, strSql);

                            strSql.AppendFormat("SELECT {0}, {1}, {2}, {3}, {4} FROM {5} WHERE ({6} OR {7}) AND ({8} OR {9}) AND ({8} OR {9}) AND ({10} OR {11}) AND ({12} OR {13}) AND {1} NOT IN"
                                , "AUTO_ASSIGN_ID" //0
                                , "ADJ_EID" //1
                                , "FORCE_WORK_ITEMS" //2
                                , "SKIP_WORK_ITEMS" //3
                                , "DTTM_LAST_ASSIGNED" //4
                                , "AUTO_ASSIGN_ADJ" //5
                                , "LOB_CODES IS NULL" //6
                                , Utilities.GetMultiCodeFieldWhereClauseSearchForAnyItem("LOB_CODES", sLOB_Codes, bIsOracle) //7
                                , "DEPT_EIDS IS NULL" //8
                                , Utilities.GetMultiCodeFieldWhereClauseSearchForAnyItem("DEPT_EIDS", sDept_EIds, bIsOracle) //9
                                , "CLAIM_TYPE_CODES IS NULL" //10
                                , Utilities.GetMultiCodeFieldWhereClauseSearchForAnyItem("CLAIM_TYPE_CODES", sClaimType_Codes, bIsOracle) //11
                                , "JURISDICTION_CODES IS NULL" //12
                                , Utilities.GetMultiCodeFieldWhereClauseSearchForAnyItem("JURISDICTION_CODES", sJurisdiction_Codes, bIsOracle) //13
                            );
                            strSql.AppendFormat(" (SELECT {0} FROM {1} WHERE {2} >= {3} AND {2} <= {4}) ORDER BY {5} DESC, {6} ASC"
                                , "DISTINCT ENTITY_ID" //0
                                , "ENTITY_NON_AVL" //1
                                , Conversion.ToDbDateTime(DateTime.Now) //2
                                , "ENTITY_NON_AVL_START" //3
                                , "ENTITY_NON_AVL_END" //4
                                , "FORCE_WORK_ITEMS" //5
                                , "DTTM_LAST_ASSIGNED" //6
                            );
                            this.SetNextAdjuster(ref sNextAdj, strSql, ref SWI, ref lastDTTM);
                        }
                        objLstRow = p_objXmlDocument.CreateElement("listrow");
                        string sColumnName = base.KeyField.IndexOf('.') != -1 ? (base.KeyField.ToString().Split('.'))[1].ToString() : base.KeyField.ToString();

                        objRowTxt = p_objXmlDocument.CreateElement("RowId");
                        objRowTxt.InnerText = objRow[sColumnName].ToString();
                        objLstRow.AppendChild(objRowTxt);

                        string adjEId = string.Empty;
                        for (int i = 1; i < objNodLst.Count; i++)
                        {
                            XmlElement objElm = (XmlElement)objNodLst[i];
                            objRowTxt = p_objXmlDocument.CreateElement(objNodLst[i].Name);
                            adjEId = CheckCurrentAvailibility(objDs2, m_FieldList, sNextAdj, objRow, objRowTxt, adjEId, objElm);
                            objLstRow.AppendChild(objRowTxt);
                        }

                        objNode.AppendChild((XmlNode)objLstRow);
                    }
                }

                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("AdjustersPopulateError", m_iClientId), p_objEx);
            }
        }

        private static string CheckCurrentAvailibility(DataSet objDs2, DataFieldList m_FieldList, string sNextAdj, DataRow objRow, XmlElement objRowTxt, string adjEId, XmlElement objElm)
        {
            if (m_FieldList.ContainsField(objElm.Name))
            {
                if (objElm.Name == "CurrentlyAvailable")
                {
                    GetAvailabilityFromDataSet(objDs2, objRowTxt, adjEId);
                    SetInnerTextToYes(objRowTxt);
                }
                else
                {
                    adjEId = SetAdjusterEid(m_FieldList, sNextAdj, objRow, objRowTxt, adjEId, objElm);
                }
            }

            return adjEId;
        }

        private static void SetInnerTextToYes(XmlElement objRowTxt)
        {
            if (string.IsNullOrEmpty(objRowTxt.InnerText))
            {
                objRowTxt.InnerText = "Yes";
            }
        }

        private static void GetAvailabilityFromDataSet(DataSet objDs2, XmlElement objRowTxt, string adjEId)
        {
            foreach (DataRow objRow2 in objDs2.Tables[0].Rows)
            {
                if (objRow2[0].ToString() == adjEId)
                {
                    GetAvailability(objRowTxt, objRow2);
                    break;
                }
            }
        }

        private static void GetAvailability(XmlElement objRowTxt, DataRow objRow2)
        {
            string availability = objRow2[1].ToString();
            if (availability.Length > 14)
            {
                DateTime DTTM = Conversion.ToDate(availability.Substring(availability.Length - 14, 14));
                objRowTxt.InnerText = availability[1..^14] + string.Format("{0:MM/dd/yyyy hh:mm:ss tt}", DTTM);
            }
            else if (availability.Length > 1)
            {
                objRowTxt.InnerText = availability[1..];
            }
        }

        private static void CreateListRow(XmlDocument p_objXmlDocument, XmlNode objNode, XmlNodeList objNodLst, StringBuilder strSql)
        {
            if (strSql.Length > 0)
            {
                strSql.Remove(0, strSql.Length);
                XmlElement objLstRow = p_objXmlDocument.CreateElement("listrow");
                XmlElement objRowTxt = p_objXmlDocument.CreateElement("RowId");
                objRowTxt.InnerText = "0";
                objLstRow.AppendChild(objRowTxt);
                for (int i = 1; i < objNodLst.Count; i++)
                {
                    objRowTxt = p_objXmlDocument.CreateElement(objNodLst[i].Name);
                    objLstRow.AppendChild(objRowTxt);
                }
                objNode.AppendChild(objLstRow);
            }
        }

        

        private static string SetAdjusterEid(DataFieldList m_FieldList, string sNextAdj, DataRow objRow, XmlElement objRowTxt, string adjEId, XmlElement objElm)
        {
            objRowTxt.InnerText = objRow[m_FieldList[objElm.Name].ToString()].ToString();
            if (objElm.Name == "AdjusterEID")
            {
                adjEId = objRowTxt.InnerText;
                if (objRow["AUTO_ASSIGN_ID"].ToString() == sNextAdj)
                {
                    objRowTxt.InnerText = "*" + objRowTxt.InnerText;
                }
            }

            return adjEId;
        }

        private static void GetClaimAdjusterCountQuery(StringBuilder sbSQL, bool bIsOracle)
        {
            if (!bIsOracle)
            {
                sbSQL.Append(",(SELECT COUNT(CAJ.CLAIM_ID) FROM CLAIM_ADJUSTER CAJ  INNER JOIN CLAIM CLM ON CAJ.CLAIM_ID = CLM.CLAIM_ID  INNER JOIN CODES  CDS ON CLM.CLAIM_STATUS_CODE = CDS.CODE_ID  INNER JOIN EVENT  EVT ON CLM.EVENT_ID = EVT.EVENT_ID  WHERE CDS.SHORT_CODE <> 'C' AND CAJ.ADJUSTER_EID = ADJ.ADJ_EID  AND (ADJ.DEPT_EIDS IS NULL OR ADJ.DEPT_EIDS = '' OR (CHARINDEX(CONVERT(varchar,EVT.DEPT_EID), ADJ.DEPT_EIDS) > 0))  AND (ADJ.LOB_CODES IS NULL OR ADJ.LOB_CODES = '' OR (CHARINDEX(CONVERT(varchar,CLM.LINE_OF_BUS_CODE), ADJ.LOB_CODES) > 0))  AND (ADJ.CLAIM_TYPE_CODES IS NULL OR ADJ.CLAIM_TYPE_CODES='' OR (CHARINDEX(convert(varchar,CLM.CLAIM_TYPE_CODE) , ADJ.CLAIM_TYPE_CODES) > 0))  AND (ADJ.JURISDICTION_CODES IS NULL OR ADJ.JURISDICTION_CODES = '' OR (CHARINDEX(convert(varchar ,CLM.FILING_STATE_ID) , ADJ.JURISDICTION_CODES) > 0)) ) CLAIM_COUNTER ");
            }
            else
            {
                sbSQL.Append(",(SELECT COUNT(CAJ.CLAIM_ID) FROM CLAIM_ADJUSTER CAJ INNER JOIN CLAIM CLM ON CAJ.CLAIM_ID = CLM.CLAIM_ID INNER JOIN CODES  CDS ON CLM.CLAIM_STATUS_CODE = CDS.CODE_ID INNER JOIN EVENT  EVT ON CLM.EVENT_ID = EVT.EVENT_ID WHERE CDS.SHORT_CODE <> 'C' AND CAJ.ADJUSTER_EID = ADJ.ADJ_EID AND (Trim(ADJ.DEPT_EIDS) IS NULL OR (INSTR(ADJ.DEPT_EIDS,EVT.DEPT_EID)>0)) AND (TRIM(ADJ.LOB_CODES) IS NULL OR (INSTR(ADJ.LOB_CODES,CLM.LINE_OF_BUS_CODE)>0)) AND (TRIM(ADJ.CLAIM_TYPE_CODES) IS NULL OR (INSTR(ADJ.CLAIM_TYPE_CODES,CLM.CLAIM_TYPE_CODE)>0)) AND (TRIM(ADJ.JURISDICTION_CODES) IS NULL OR (INSTR(ADJ.JURISDICTION_CODES,CLM.FILING_STATE_ID)>0)) ) CLAIM_COUNTER ");
            }
        }

        private void GetSeparateSameCriteria(XmlDocument p_objXmlDocument, ref XmlNode objNode, ref bool bSeparateSameCriteria)
        {
            using DbReader objReader = DbFactory.GetDbReader(ConnectString, "SELECT PARM_NAME, STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME IN ('AAA_LOB_FLG', 'AAA_DEP_FLG', 'AAA_WRI_FLG', 'AAA_FWI_FLG', 'AAA_SWI_FLG', 'AAA_AVL_FLG', 'AAA_CLT_FLG', 'AAA_JUR_FLG', 'AAA_SSC_FLG')");
            if (objReader != null)
            {
                objNode = p_objXmlDocument.SelectSingleNode("//AdjusterScreensList/listhead");
                while (objReader.Read())
                {
                    if (!Claims.Common.Conversion.ConvertObjToBool(objReader[1], m_iClientId))
                    {
                        bSeparateSameCriteria = RemoveChildNode(objNode, bSeparateSameCriteria, objReader[0].ToString());
                    }
                }
            }
        }

        private void SetFieldList(DataFieldList m_FieldList)
        {
            for (int i = 0; i < arrFields.GetLength(0); i++)
            {
                m_FieldList[arrFields[i, 0]] = arrFields[i, 1];
            }
        }

        private void SetNextAdjuster(ref string sNextAdj, StringBuilder strSql, ref int SWI, ref long lastDTTM)
        {
            using DbReader objReader = DbFactory.GetDbReader(ConnectString, strSql.ToString());
            while (objReader != null && objReader.Read())
            {
                if (Conversion.ConvertObjToInt(objReader[3], m_iClientId) > 0)
                {
                    if (SWI == 0)
                    {
                        sNextAdj = Conversion.ConvertObjToStr(objReader[0]);
                        SWI = Conversion.ConvertObjToInt(objReader[3], m_iClientId);
                        lastDTTM = Conversion.ConvertObjToInt64(objReader[4], m_iClientId);
                    }
                    else
                    {
                        if (Conversion.ConvertObjToInt(objReader[3], m_iClientId) < SWI)
                        {
                            sNextAdj = Conversion.ConvertObjToStr(objReader[0]);
                            SWI = Conversion.ConvertObjToInt(objReader[3], m_iClientId);
                            lastDTTM = Conversion.ConvertObjToInt64(objReader[4], m_iClientId);
                        }
                        else if (Conversion.ConvertObjToInt(objReader[3], m_iClientId) == SWI && Conversion.ConvertObjToInt64(objReader[4], m_iClientId) < lastDTTM)
                        {
                            sNextAdj = Conversion.ConvertObjToStr(objReader[0]);
                            lastDTTM = Conversion.ConvertObjToInt64(objReader[4], m_iClientId);
                        }
                    }
                }
                else
                {
                    sNextAdj = Claims.Common.Conversion.ConvertObjToStr(objReader[0]);
                    break;
                }
            }
        }

        private static bool RemoveChildNode(XmlNode objNode, bool bSeparateSameCriteria, string paramName)
        {
            switch (paramName)
            {
                case "AAA_LOB_FLG":
                    objNode.RemoveChild(objNode.SelectSingleNode("//LOBs"));
                    break;
                case "AAA_DEP_FLG":
                    objNode.RemoveChild(objNode.SelectSingleNode("//Departments"));
                    break;
                case "AAA_WRI_FLG":
                    objNode.RemoveChild(objNode.SelectSingleNode("//ClaimCounter"));
                    break;
                case "AAA_FWI_FLG":
                    objNode.RemoveChild(objNode.SelectSingleNode("//ForceWorkItems"));
                    break;
                case "AAA_SWI_FLG":
                    objNode.RemoveChild(objNode.SelectSingleNode("//SkipWorkItems"));
                    break;
                case "AAA_AVL_FLG":
                    objNode.RemoveChild(objNode.SelectSingleNode("//CurrentlyAvailable"));
                    break;
                case "AAA_CLT_FLG":
                    objNode.RemoveChild(objNode.SelectSingleNode("//ClaimTypes"));
                    break;
                case "AAA_JUR_FLG":
                    objNode.RemoveChild(objNode.SelectSingleNode("//Jurisdictions"));
                    break;
                case "AAA_SSC_FLG":
                    bSeparateSameCriteria = false;
                    break;
            }

            return bSeparateSameCriteria;
        }
    }
}
