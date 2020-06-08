using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Settings;
using System;
using Microsoft.Extensions.Configuration;
using System.Collections;
using System.Data;
using System.Text;
using System.Xml;
using Claims.Model;

namespace Claims.Application.RMUtilities
{
    /// <summary>
    ///Purpose :   Contains the methods for Code Relationships.
    /// </summary>
    public class CodeRelationships:UtilitiesBase
    {
        private string m_sDBOUserId = "";
        private int m_iLangCode = 0;
        private int m_iClientId = 0;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration localConfig;

        public CodeRelationships(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
		    {
            localConfig = configJson;
            ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
            connectionStrings = ConnectionStringKeys;
            this.Initialize(); 
		    }

        public CodeRelationships(string p_sConnString, string p_sUserName, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_sUserName, p_iClientId, configJson, ConnectionStringKeys)
            {
            localConfig = configJson;
            ConnectString = p_sConnString;
                m_iClientId = p_iClientId;
            connectionStrings = ConnectionStringKeys;
            m_sDBOUserId = p_sUserName;
                this.Initialize();
            }

        private enum TableIDs
        {
            ROLE = 1,
            COMPONENT = 2,
            ROLE_TO_EXCLUDE = 3
        }
        private void SetRoleRelation(XmlNode objNode, XmlDocument objXmlDocument, string sConditions)
        {
            StringBuilder sbSql = null;
            DataSet objDS = null;
            XmlElement objElement = null;
            SysSettings objsettings = null;
            try
            {
                objsettings = new SysSettings(ConnectString, m_iClientId, localConfig, connectionStrings);
                sbSql = new StringBuilder();

                sbSql.Append("SELECT G.TABLE_ID, GT.TABLE_NAME ");
                sbSql.Append(" FROM GLOSSARY G ");
                sbSql.Append(" INNER JOIN GLOSSARY_TEXT GT ON GT.TABLE_ID = G.TABLE_ID ");
                if (string.Equals(sConditions, TableIDs.ROLE.ToString()) || string.Equals(sConditions, TableIDs.ROLE_TO_EXCLUDE.ToString()))
                    sbSql.Append(" WHERE G.GLOSSARY_TYPE_CODE IN (4,5,7) ");
                else if (string.Equals(sConditions, TableIDs.COMPONENT.ToString()))
                {
                    if (objsettings.UsePolicyInterface)
                        sbSql.Append(" WHERE G.SYSTEM_TABLE_NAME IN ('EVENT','CLAIM', 'POLICY', 'CLAIM_X_LITIGATION') ");
                    else
                        sbSql.Append(" WHERE G.SYSTEM_TABLE_NAME IN ('EVENT','CLAIM', 'CLAIM_X_LITIGATION') ");
                }
                sbSql.Append(" ORDER BY GT.TABLE_NAME ");
                objDS = DbFactory.GetDataSet(ConnectString, sbSql.ToString(), m_iClientId);
                foreach (DataRow dr in objDS.Tables[0].Rows)
                {
                    objElement = objXmlDocument.CreateElement("option");
                    objElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["TABLE_ID"]));
                    objElement.InnerText = Conversion.ConvertObjToStr(dr["TABLE_NAME"]).ToUpper().Trim();
                    objNode.AppendChild(objElement);
                }
            }
            finally
            {
                objElement = null;
                objDS = null;
                sbSql = null;

            }
        }
       
       
        #region Properties
        public int LanguageCode
        {
            get
            {
                return m_iLangCode;
            }
            set
            {
                m_iLangCode = value;
            }
        }
        #endregion
       
        /// <summary>
        /// Gets the data for code Realtionship Load screen
        /// </summary>
        /// <param name="p_objDoc"></param>
        /// <returns>XmlDocument</returns>
        public XmlDocument Get(XmlDocument p_objDoc)
        {

            DbConnection objCon = null;
            LocalCache objCache = null;
            XmlNode objNode = null;
            DbReader objReader = null;
            string sAdjusterList = string.Empty;
            int iTableId = 0;
            int iTableId1 = 0;
            int iTableId2 = 0;
            string sEmailFROIACORD = string.Empty;
            XmlElement objElement = null;
            DataSet objDS = null;
            StringBuilder sbSql = null;
            XmlDocument objXmlDocument = null;
            string sRelationshipId = string.Empty;
            string sSubRelationShipId = string.Empty;
            int isubTableId = 0;
            int iNone=0, iNotDet=0, iDedTypeTable=0, iReserveType=0;
            bool bCoverageToReserve = false;
            SysSettings objsettings = null;
            try
            {
                objsettings = new SysSettings(ConnectString, m_iClientId, localConfig, connectionStrings);
                using (objCon = DbFactory.GetDbConnection(ConnectString))
                {
                    objCon.Open();
                    objCache = new LocalCache(ConnectString, m_iClientId, localConfig, connectionStrings);

                    iDedTypeTable = objCache.GetTableId("DEDUCTIBLE_TYPE");
                    iNotDet = objCache.GetCodeId("None", "DEDUCTIBLE_TYPE");
                    iNone = objCache.GetCodeId("ND", "DEDUCTIBLE_TYPE");
                    iReserveType = objCache.GetTableId("RESERVE_TYPE");
                    int iStateTableId = objCache.GetTableId("STATES");

                    objXmlDocument = new XmlDocument();
                    objXmlDocument = p_objDoc;

                    objNode = objXmlDocument.SelectSingleNode("//control[@name='cvgToRsvTypeShortId']");
                    if (objNode != null)
                        objNode.InnerText = objCache.GetCodeId("CTTORT", "CODE_REL_TYPE").ToString();

                    objNode = objXmlDocument.SelectSingleNode("//control[@name='cvgToTransTypeShortId']");
                    if (objNode != null)
                        objNode.InnerText = objCache.GetCodeId("CTTOTT", "CODE_REL_TYPE").ToString();

                    objNode = objXmlDocument.SelectSingleNode("//control[@name='cboRelationshipType']");

                    sRelationshipId = objNode.Attributes["value"].Value;

                    sbSql = new StringBuilder();

                    iTableId = objCache.GetTableId("CODE_REL_TYPE");
                    sbSql.Append(" SELECT CODES.CODE_ID,CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
                    sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
                    sbSql.Append(" AND DELETED_FLAG = 0 AND CODES.TABLE_ID =" + iTableId);
                    if (!objsettings.UseEntityRole)
                        sbSql.Append(" AND CODES.SHORT_CODE NOT IN('RECRT','NCCTOST') ");
                    else
                        sbSql.Append(" AND CODES.SHORT_CODE NOT IN('NCCTOST') ");
                    sbSql.Append(" ORDER BY CODES.SHORT_CODE");

                    objDS = DbFactory.GetDataSet(ConnectString, sbSql.ToString(), m_iClientId);
                    foreach (DataRow dr in objDS.Tables[0].Rows)
                    {
                        objElement = objXmlDocument.CreateElement("option");
                        objElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                        objElement.InnerText = Conversion.ConvertObjToStr(dr["CODE_DESC"]).Trim();
                        objNode.AppendChild(objElement);

                    }

                    if (string.Equals(sRelationshipId, ""))
                    {
                        iTableId1 = objCache.GetTableId("CLAIM_TYPE");
                        iTableId2 = objCache.GetTableId("LOSS_COMPONENT");
                        isubTableId = objCache.GetTableId("CLAIM_AND_LOSS_COMPONENT");
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("CTTOLC", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        iTableId1 = objCache.GetTableId("CLAIM_TYPE");
                        iTableId2 = objCache.GetTableId("LOSS_COMPONENT");
                        isubTableId = objCache.GetTableId("CLAIM_AND_LOSS_COMPONENT");
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("POLTOCT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        iTableId1 = objCache.GetTableId("CLAIM_TYPE");
                        iTableId2 = objCache.GetTableId("POLICY_CLAIM_LOB");
                        isubTableId = objCache.GetTableId("POLICY_LOB_AND_CLAIM_TYPE");
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("RCCRT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        iTableId1 = (int)TableIDs.COMPONENT;
                        iTableId2 = (int)TableIDs.ROLE;
                        isubTableId = objCache.GetTableId("ROL_AND_COMP");
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("RCCRTN", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        iTableId1 = (int)TableIDs.COMPONENT;
                        iTableId2 = (int)TableIDs.ROLE;
                        isubTableId = objCache.GetTableId("ROL_AND_COMP");
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("CTTORT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        iTableId1 = objCache.GetTableId("COVERAGE_TYPE");
                        iTableId2 = objCache.GetTableId("RESERVE_TYPE");
                        isubTableId = objCache.GetTableId("CVG_TYPE_AND_RSV_TYPE");
                        bCoverageToReserve = true;
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("CTTOTT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        iTableId1 = objCache.GetTableId("COVERAGE_TYPE");
                        iTableId2 = objCache.GetTableId("TRANS_TYPES");
                        isubTableId = objCache.GetTableId("CVG_TYPE_AND_TRANS_TYPE");
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("CTTOTT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        iTableId1 = objCache.GetTableId("COVERAGE_TYPE");
                        iTableId2 = objCache.GetTableId("TRANS_TYPES");
                        isubTableId = objCache.GetTableId("CVG_TYPE_AND_TRANS_TYPE");
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("RECRT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        iTableId1 = (int)TableIDs.ROLE;
                        iTableId2 = (int)TableIDs.ROLE_TO_EXCLUDE;
                        isubTableId = objCache.GetTableId("ROL_AND_EXC");
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("POLTOPT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        iTableId1 = objCache.GetTableId("POLICY_CLAIM_LOB");
                        iTableId2 = objCache.GetTableId("POLICY_TYPES");
                        isubTableId = objCache.GetTableId("POLICY_LOB_AND_POLICY_TYPE");
                    }
                    else if (string.Compare(sRelationshipId, objCache.GetCodeId("DEDTOCOVT", "CODE_REL_TYPE").ToString(), true) == 0)
                    {
                        iTableId1 = objCache.GetTableId("DEDUCTIBLE_TYPE");
                        iTableId2 = objCache.GetTableId("COVERAGE_TYPE");
                        isubTableId = objCache.GetTableId("DED_TYPE_AND_COV_TYPE");
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("JDTOAIA12", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        iTableId1 = objCache.GetTableId("AIA_CODE_12");
                        iTableId2 = objCache.GetTableId("STATES");
                        isubTableId = objCache.GetTableId("STATES_AND_AIA_CODE_12");
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("JDTOAIA34", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        iTableId1 = objCache.GetTableId("AIA_CODE_34");
                        iTableId2 = objCache.GetTableId("STATES");
                        isubTableId = objCache.GetTableId("STATES_AND_AIA_CODE_34");
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("JDTOAIA56", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        iTableId1 = objCache.GetTableId("AIA_CODE_56");
                        iTableId2 = objCache.GetTableId("STATES");
                        isubTableId = objCache.GetTableId("STATES_AND_AIA_CODE_56");
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("RTTOLT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        iTableId2 = objCache.GetTableId("RESERVE_TYPE");
                        iTableId1 = objCache.GetTableId("LIMIT_TYPE_CODE");
                        isubTableId = objCache.GetTableId("RSV_TYPE_AND_LIMIT_TYPE");
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("RTTODC", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                    iTableId1 = objCache.GetTableId("DAYS_CALC_METHOD_CODE");
                    iTableId2 = objCache.GetTableId("RESERVE_TYPE");
                    isubTableId = objCache.GetTableId("RESERVE_TYP_AND_DAYS_CAL_METH");
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("RETOFM", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        iTableId1 = objCache.GetTableId("RULE_ENGINE_TYPE");
                        iTableId2 = objCache.GetTableId("BUSSINESS_FUNCTIONS");
                        isubTableId = objCache.GetTableId("RULE_ENGINE_FUNCTIONALITY");                        
                    }
                    objNode = objXmlDocument.SelectSingleNode("//control[@name='cboRelationshipSubType']");

                    sRelationshipId = objNode.Attributes["value"].Value;

                    sbSql = new StringBuilder();

                    sbSql = new StringBuilder();
                    sbSql.Append(" SELECT CODES.CODE_ID,CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
                    sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
                    sbSql.Append(" AND DELETED_FLAG = 0 AND CODES.TABLE_ID =" + isubTableId);
                    sbSql.Append(" ORDER BY CODES.SHORT_CODE");
                    objDS = DbFactory.GetDataSet(ConnectString, sbSql.ToString(), m_iClientId);
                    foreach (DataRow dr in objDS.Tables[0].Rows)
                    {
                        objElement = objXmlDocument.CreateElement("option");
                        objElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                        objElement.InnerText = Conversion.ConvertObjToStr(dr["CODE_DESC"]).Trim();
                        objNode.AppendChild(objElement);

                    }

                    objNode = objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']");
                    sbSql = new StringBuilder();
                    if (iTableId1 == iStateTableId)
                    {
                        sbSql.Append("SELECT STATE_ROW_ID,STATE_ID,STATE_NAME FROM STATES WHERE DELETED_FLAG = 0 AND STATE_NAME IS NOT NULL");
                        sbSql.Append(" UNION SELECT STATE_ROW_ID,STATE_ID,STATE_NAME FROM STATES WHERE DELETED_FLAG = 0");
                        sbSql.Append(" AND STATE_ID NOT IN (SELECT STATE_ID FROM STATES)");
                        objDS = DbFactory.GetDataSet(ConnectString, sbSql.ToString(), m_iClientId);
                        foreach (DataRow dr in objDS.Tables[0].Rows)
                        {
                            objElement = objXmlDocument.CreateElement("option");
                            objElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["STATE_ROW_ID"]));
                            objElement.InnerText = Conversion.ConvertObjToStr(dr["STATE_ID"]).Trim() + " - "
                                + Conversion.ConvertObjToStr(dr["STATE_NAME"]).Trim();
                            objNode.AppendChild(objElement);
                        }
                    }
                    else if (iTableId1 == (int)TableIDs.ROLE)
                        SetRoleRelation(objNode, objXmlDocument, TableIDs.ROLE.ToString());
                    else if (iTableId1 == (int)TableIDs.COMPONENT)
                        SetRoleRelation(objNode, objXmlDocument, TableIDs.COMPONENT.ToString());
                    else
                    {
                        sbSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
                        sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
                        sbSql.Append(" AND DELETED_FLAG = 0 AND CODES.TABLE_ID =" + iTableId1);
                        sbSql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033"); 
                        if (iTableId1 == objCache.GetTableId("RULE_ENGINE_TYPE"))
                            sbSql.Append(" AND CODES.SHORT_CODE NOT IN ('RMA','SCRIPT-EDITOR')");
                        sbSql = CommonFunctions.PrepareMultilingualQuery(sbSql.ToString(), objCache.GetTableName(iTableId1), this.LanguageCode, localConfig);
                        objDS = DbFactory.GetDataSet(ConnectString, sbSql.ToString(), m_iClientId);
                        foreach (DataRow dr in objDS.Tables[0].Rows)
                        {
                            objElement = objXmlDocument.CreateElement("option");
                            objElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                            objElement.InnerText = Conversion.ConvertObjToStr(dr["SHORT_CODE"]).Trim() + " - "
                                + Conversion.ConvertObjToStr(dr["CODE_DESC"]).Trim();
                            if (iTableId1 == iDedTypeTable && Conversion.ConvertObjToInt(dr["CODE_ID"], m_iClientId) == iNotDet)
                            {
                                continue;
                            }
                            objNode.AppendChild(objElement);
                        }
                    }
                    objNode = objXmlDocument.SelectSingleNode("//control[@name='lstAvailableLossComponents']");

                    sbSql = new StringBuilder();
                    if (iTableId2 == iStateTableId)
                    {
                        sbSql.Append("SELECT STATE_ROW_ID,STATE_ID,STATE_NAME FROM STATES WHERE DELETED_FLAG = 0 AND STATE_NAME IS NOT NULL");
                        sbSql.Append(" UNION SELECT STATE_ROW_ID,STATE_ID,STATE_NAME FROM STATES WHERE DELETED_FLAG = 0");
                        sbSql.Append(" AND STATE_ID NOT IN (SELECT STATE_ID FROM STATES)");
                        objDS = DbFactory.GetDataSet(ConnectString, sbSql.ToString(), m_iClientId);
                        foreach (DataRow dr in objDS.Tables[0].Rows)
                        {
                            objElement = objXmlDocument.CreateElement("option");
                            objElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["STATE_ROW_ID"]));
                            objElement.InnerText = Conversion.ConvertObjToStr(dr["STATE_ID"]).Trim() + " - "
                                + Conversion.ConvertObjToStr(dr["STATE_NAME"]).Trim();
                            objNode.AppendChild(objElement);
                        }
                    }
                    else if (iTableId2 == (int)TableIDs.ROLE)
                        SetRoleRelation(objNode, objXmlDocument, TableIDs.ROLE.ToString());
                    else if (iTableId2 == (int)TableIDs.COMPONENT)
                        SetRoleRelation(objNode, objXmlDocument, TableIDs.COMPONENT.ToString());
                    else if (iTableId2 == (int)TableIDs.ROLE_TO_EXCLUDE)
                        SetRoleRelation(objNode, objXmlDocument, TableIDs.ROLE_TO_EXCLUDE.ToString());
                    else
                    {
                        sbSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
                        sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
                        sbSql.Append(" AND DELETED_FLAG = 0 AND CODES.TABLE_ID =" + iTableId2);
                        sbSql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033"); 
                        if (iTableId2 == iReserveType && bCoverageToReserve == true)
                        {
                            sbSql.Append(" AND RELATED_CODE_ID NOT IN (SELECT CODE_ID FROM CODES_TEXT WHERE SHORT_CODE = 'R')");
                        }
                        sbSql = CommonFunctions.PrepareMultilingualQuery(sbSql.ToString(), objCache.GetTableName(iTableId2), this.LanguageCode, localConfig);
                        objDS = DbFactory.GetDataSet(ConnectString, sbSql.ToString(), m_iClientId);
                        foreach (DataRow dr in objDS.Tables[0].Rows)
                        {
                            objElement = objXmlDocument.CreateElement("option");
                            objElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                            objElement.InnerText = Conversion.ConvertObjToStr(dr["SHORT_CODE"]).Trim() + " - "
                                + Conversion.ConvertObjToStr(dr["CODE_DESC"]).Trim();
                            objNode.AppendChild(objElement);
                        }
                    }
                    objCon.Close();
                }

                return objXmlDocument;
            }

            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CodeRelationships.Get.Error", m_iClientId), p_objEx);
            }
            finally
            {
                objElement = null;
                objNode = null;
                if (objReader != null)
                    objReader.Dispose();

                if (objCache != null)
                {
                    objCache.Dispose();
                }
                objCache = null;
                sbSql = null;
               
            }
           
        }

        public XmlDocument GetSubData(XmlDocument p_objDoc)
        {

            DbConnection objCon = null;
            LocalCache objCache = null;
            XmlNode objNode = null;
            string sAdjusterList = string.Empty;
            int iTableId1 = 0;
            int iTableId2 = 0;
            string sEmailFROIACORD = string.Empty;
            XmlElement objElement = null;
            DataSet objDS = null;
            StringBuilder sbSql = null;
            XmlDocument objXmlDocument = null;
            string sRelationshipId = string.Empty;
            string sSubRelationShipId = string.Empty;
            int isubTableId = 0;
            try
            {
                using (objCon = DbFactory.GetDbConnection(ConnectString))
                {

                    objCache = new LocalCache(ConnectString, m_iClientId, localConfig, connectionStrings);
                    int iStateTableId = objCache.GetTableId("STATES");

                    objXmlDocument = new XmlDocument();
                    objXmlDocument = p_objDoc;


                    objNode = objXmlDocument.SelectSingleNode("//control[@name='cboRelationshipType']");

                    sRelationshipId = objNode.Attributes["value"].Value;

                   
                    objNode = objXmlDocument.SelectSingleNode("//control[@name='cboRelationshipSubType']");

                    sSubRelationShipId = objNode.Attributes["value"].Value;

                    if (string.Equals(sRelationshipId, ""))
                    {
                        iTableId1 = objCache.GetTableId("CLAIM_TYPE");
                        iTableId2 = objCache.GetTableId("LOSS_COMPONENT");
                        isubTableId = objCache.GetTableId("CLAIM_AND_LOSS_COMPONENT");
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("CTTOLC", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipId, objCache.GetCodeId("CTTOLC", "CLAIM_AND_LOSS_COMPONENT").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = objCache.GetTableId("CLAIM_TYPE");
                            iTableId2 = objCache.GetTableId("LOSS_COMPONENT");
                            isubTableId = objCache.GetTableId("CLAIM_AND_LOSS_COMPONENT");
                        }
                        else if (string.Equals(sSubRelationShipId, objCache.GetCodeId("LCTOCT", "CLAIM_AND_LOSS_COMPONENT").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = objCache.GetTableId("LOSS_COMPONENT");
                            iTableId2 = objCache.GetTableId("CLAIM_TYPE");
                            isubTableId = objCache.GetTableId("CLAIM_AND_LOSS_COMPONENT");
                        }
                    }
                    
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("POLTOCT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipId, objCache.GetCodeId("POLTOCT", "POLICY_LOB_AND_CLAIM_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = objCache.GetTableId("POLICY_CLAIM_LOB");
                            iTableId2 = objCache.GetTableId("CLAIM_TYPE");
                            isubTableId = objCache.GetTableId("POLICY_LOB_AND_CLAIM_TYPE");
                        }
                        else if (string.Equals(sSubRelationShipId, objCache.GetCodeId("CTTOPOL", "POLICY_LOB_AND_CLAIM_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = objCache.GetTableId("CLAIM_TYPE");
                            iTableId2 = objCache.GetTableId("POLICY_CLAIM_LOB");
                            isubTableId = objCache.GetTableId("POLICY_LOB_AND_CLAIM_TYPE");
                        }
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("RCCRT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipId, objCache.GetCodeId("RLTCO", "ROL_AND_COMP").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = (int)TableIDs.ROLE;
                            iTableId2 = (int)TableIDs.COMPONENT;
                            isubTableId = objCache.GetTableId("ROL_AND_COMP");
                        }
                        else if (string.Equals(sSubRelationShipId, objCache.GetCodeId("COTRL", "ROL_AND_COMP").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = (int)TableIDs.COMPONENT;
                            iTableId2 = (int)TableIDs.ROLE;
                            isubTableId = objCache.GetTableId("ROL_AND_COMP");
                        }
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("RCCRTN", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipId, objCache.GetCodeId("RLTCO", "ROL_AND_COMP").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = (int)TableIDs.ROLE;
                            iTableId2 = (int)TableIDs.COMPONENT;
                            isubTableId = objCache.GetTableId("ROL_AND_COMP");
                        }
                        else if (string.Equals(sSubRelationShipId, objCache.GetCodeId("COTRL", "ROL_AND_COMP").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = (int)TableIDs.COMPONENT;
                            iTableId2 = (int)TableIDs.ROLE;
                            isubTableId = objCache.GetTableId("ROL_AND_COMP");
                        }
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("RECRT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        iTableId1 = (int)TableIDs.ROLE;
                        iTableId2 = (int)TableIDs.ROLE_TO_EXCLUDE;
                        isubTableId = objCache.GetTableId("ROL_AND_EXC");
                    }
                    
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("POLTOPT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipId, objCache.GetCodeId("POLTOPT", "POLICY_LOB_AND_POLICY_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = objCache.GetTableId("POLICY_CLAIM_LOB");
                            iTableId2 = objCache.GetTableId("POLICY_TYPES");
                            isubTableId = objCache.GetTableId("POLICY_LOB_AND_POLICY_TYPE");
                        }
                        else if (string.Equals(sSubRelationShipId, objCache.GetCodeId("PTTOPOL", "POLICY_LOB_AND_POLICY_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = objCache.GetTableId("POLICY_TYPES");
                            iTableId2 = objCache.GetTableId("POLICY_CLAIM_LOB");
                            isubTableId = objCache.GetTableId("POLICY_LOB_AND_POLICY_TYPE");
                        }
                    }
					
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("JDTOAIA12", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipId, objCache.GetCodeId("JDTOAIA12", "STATES_AND_AIA_CODE_12").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = objCache.GetTableId("STATES");
                            iTableId2 = objCache.GetTableId("AIA_CODE_12");
                            isubTableId = objCache.GetTableId("STATES_AND_AIA_CODE_12");
                        }
                        else if (string.Equals(sSubRelationShipId, objCache.GetCodeId("AIA12TOJD", "STATES_AND_AIA_CODE_12").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = objCache.GetTableId("AIA_CODE_12");
                            iTableId2 = objCache.GetTableId("STATES");
                            isubTableId = objCache.GetTableId("STATES_AND_AIA_CODE_12");
                        }

                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("JDTOAIA34", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipId, objCache.GetCodeId("JDTOAIA34", "STATES_AND_AIA_CODE_34").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = objCache.GetTableId("STATES");
                            iTableId2 = objCache.GetTableId("AIA_CODE_34");
                            isubTableId = objCache.GetTableId("STATES_AND_AIA_CODE_34");
                        }
                        else if (string.Equals(sSubRelationShipId, objCache.GetCodeId("AIA34TOJD", "STATES_AND_AIA_CODE_34").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = objCache.GetTableId("AIA_CODE_34");
                            iTableId2 = objCache.GetTableId("STATES");
                            isubTableId = objCache.GetTableId("STATES_AND_AIA_CODE_34");
                        }

                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("JDTOAIA56", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipId, objCache.GetCodeId("JDTOAIA56", "STATES_AND_AIA_CODE_56").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = objCache.GetTableId("STATES");
                            iTableId2 = objCache.GetTableId("AIA_CODE_56");
                            isubTableId = objCache.GetTableId("STATES_AND_AIA_CODE_56");
                        }
                        else if (string.Equals(sSubRelationShipId, objCache.GetCodeId("AIA56TOJD", "STATES_AND_AIA_CODE_56").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = objCache.GetTableId("AIA_CODE_56");
                            iTableId2 = objCache.GetTableId("STATES");
                            isubTableId = objCache.GetTableId("STATES_AND_AIA_CODE_56");
                        }

                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("RTTOLT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipId, objCache.GetCodeId("RLTOLL", "RSV_TYPE_AND_LIMIT_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = objCache.GetTableId("RESERVE_TYPE");
                            iTableId2 = objCache.GetTableId("LIMIT_TYPE_CODE");
                            isubTableId = objCache.GetTableId("RSV_TYPE_AND_LIMIT_TYPE");
                        }
                        else if (string.Equals(sSubRelationShipId, objCache.GetCodeId("LLTORL", "RSV_TYPE_AND_LIMIT_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = objCache.GetTableId("LIMIT_TYPE_CODE");
                            iTableId2 = objCache.GetTableId("RESERVE_TYPE");
                            isubTableId = objCache.GetTableId("STATES_AND_AIA_CODE_56");
                        }

                    }
                   
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("RTTODC", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                         if (string.Equals(sSubRelationShipId, objCache.GetCodeId("DCTORT", "RESERVE_TYP_AND_DAYS_CAL_METH").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = objCache.GetTableId("DAYS_CALC_METHOD_CODE");
                            iTableId2 = objCache.GetTableId("RESERVE_TYPE");
                            isubTableId = objCache.GetTableId("RESERVE_TYP_AND_DAYS_CAL_METH");
                        }
                    }
                    else if (string.Equals(sRelationshipId, objCache.GetCodeId("RETOFM", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipId, objCache.GetCodeId("RETOF", "RULE_ENGINE_FUNCTIONALITY").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            iTableId1 = objCache.GetTableId("RULE_ENGINE_TYPE");
                            iTableId2 = objCache.GetTableId("BUSSINESS_FUNCTIONS");
                            isubTableId = objCache.GetTableId("RULE_ENGINE_FUNCTIONALITY");
                        }                        
                    }
                    objNode = objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']");
                    sbSql = new StringBuilder();
                    if (iTableId1 == iStateTableId)
                    {
                        sbSql.Append("SELECT STATE_ROW_ID,STATE_ID,STATE_NAME FROM STATES WHERE DELETED_FLAG = 0 AND STATE_NAME IS NOT NULL");
                        sbSql.Append(" UNION SELECT STATE_ROW_ID,STATE_ID,STATE_NAME FROM STATES WHERE DELETED_FLAG = 0");
                        sbSql.Append(" AND STATE_ID NOT IN (SELECT STATE_ID FROM STATES)");
                        objDS = DbFactory.GetDataSet(ConnectString, sbSql.ToString(),m_iClientId);
                        foreach (DataRow dr in objDS.Tables[0].Rows)
                        {
                            objElement = objXmlDocument.CreateElement("option");
                            objElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["STATE_ROW_ID"]));
                            objElement.InnerText = Conversion.ConvertObjToStr(dr["STATE_ID"]).Trim() + " - "
                                + Conversion.ConvertObjToStr(dr["STATE_NAME"]).Trim();
                            objNode.AppendChild(objElement);
                        }
                    }
                    else if (iTableId1 == (int)TableIDs.ROLE)
                        SetRoleRelation(objNode, objXmlDocument, TableIDs.ROLE.ToString());
                    else if (iTableId1 == (int)TableIDs.COMPONENT)
                        SetRoleRelation(objNode, objXmlDocument, TableIDs.COMPONENT.ToString());
                    
                    else
                    {
                    sbSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
                    sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
                    sbSql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033");  
                    sbSql.Append(" AND DELETED_FLAG = 0 AND CODES.TABLE_ID =" + iTableId1);
                    sbSql = CommonFunctions.PrepareMultilingualQuery(sbSql.ToString(), objCache.GetTableName(iTableId1), this.LanguageCode, localConfig);
                    objCon.Open();
                    objDS = DbFactory.GetDataSet(ConnectString, sbSql.ToString(), m_iClientId);
                    foreach (DataRow dr in objDS.Tables[0].Rows)
                    {
                        objElement = objXmlDocument.CreateElement("option");
                        objElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                        objElement.InnerText = Conversion.ConvertObjToStr(dr["SHORT_CODE"]).Trim() + " - "
                            + Conversion.ConvertObjToStr(dr["CODE_DESC"]).Trim();
                        objNode.AppendChild(objElement);
                    }
                    }
                    objNode = objXmlDocument.SelectSingleNode("//control[@name='lstAvailableLossComponents']");
                  

                    sbSql = new StringBuilder();
                    if (iTableId2 == iStateTableId)
                    {
                        sbSql.Append("SELECT STATE_ROW_ID,STATE_ID,STATE_NAME FROM STATES WHERE DELETED_FLAG = 0 AND STATE_NAME IS NOT NULL");
                        sbSql.Append(" UNION SELECT STATE_ROW_ID,STATE_ID,STATE_NAME FROM STATES WHERE DELETED_FLAG = 0");
                        sbSql.Append(" AND STATE_ID NOT IN (SELECT STATE_ID FROM STATES)");
                        objDS = DbFactory.GetDataSet(ConnectString, sbSql.ToString(),m_iClientId);
                        foreach (DataRow dr in objDS.Tables[0].Rows)
                        {
                            objElement = objXmlDocument.CreateElement("option");
                            objElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["STATE_ROW_ID"]));
                            objElement.InnerText = Conversion.ConvertObjToStr(dr["STATE_ID"]).Trim() + " - "
                                + Conversion.ConvertObjToStr(dr["STATE_NAME"]).Trim();
                            objNode.AppendChild(objElement);
                        }
                    }
                    else if (iTableId2 == (int)TableIDs.ROLE)
                        SetRoleRelation(objNode, objXmlDocument, TableIDs.ROLE.ToString());
                    else if (iTableId2 == (int)TableIDs.COMPONENT)
                        SetRoleRelation(objNode, objXmlDocument, TableIDs.COMPONENT.ToString());
                    else if (iTableId2 == (int)TableIDs.ROLE_TO_EXCLUDE)
                        SetRoleRelation(objNode, objXmlDocument, TableIDs.ROLE_TO_EXCLUDE.ToString());
                    
                    else
                    {
                    sbSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
                    sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
                    sbSql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033");  
                    sbSql.Append(" AND DELETED_FLAG = 0 AND CODES.TABLE_ID =" + iTableId2);
                    sbSql = CommonFunctions.PrepareMultilingualQuery(sbSql.ToString(), objCache.GetTableName(iTableId2), this.LanguageCode, localConfig);
                    objDS = DbFactory.GetDataSet(ConnectString, sbSql.ToString(), m_iClientId);
                    foreach (DataRow dr in objDS.Tables[0].Rows)
                    {
                        objElement = objXmlDocument.CreateElement("option");
                        objElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                        objElement.InnerText = Conversion.ConvertObjToStr(dr["SHORT_CODE"]).Trim() + " - "
                            + Conversion.ConvertObjToStr(dr["CODE_DESC"]).Trim();
                        objNode.AppendChild(objElement);
                    }
                    }
                    objCon.Close();
                }

                return objXmlDocument;
            }

            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CodeRelationships.GetSubData.Error", m_iClientId), p_objEx);
            }
            finally
            {
                objElement = null;
                objNode = null;
            
                if (objCache != null)
                {
                    objCache.Dispose();
                }
                objCache = null;
                sbSql = null;

            }

        }
        /// <summary>
        /// Gets the data on the selection of Code1.
        /// </summary>
        /// <param name="p_objDoc"></param>
        /// <returns></returns>
        public XmlDocument GetRelatedLossComponents(XmlDocument p_objDoc)
        {
            DbConnection objCon = null;
            LocalCache objCache = null;
            XmlNode objNode = null;
            DbReader objReader = null;
            string sSelectedCode = string.Empty;
            string sTempVal = string.Empty;
            DataSet objDS = null;
            StringBuilder sbSql = null;
            XmlDocument objXmlDocument = null;
            string sRelationshipCode = null;
            string sPageType = null;
            string sSubRelationShipType = null;
            XmlNode xToRemove = null;
            XmlNode xToAdd = null;
            bool bOneToMany = false;
            try
            {
                using (objCon = DbFactory.GetDbConnection(ConnectString))
                {
                    objCon.Open();
                    objCache = new LocalCache(ConnectString, m_iClientId, localConfig, connectionStrings);


                    objXmlDocument = new XmlDocument();
                    objXmlDocument = p_objDoc;

                    sRelationshipCode = objXmlDocument.SelectSingleNode("//control[@name='cboRelationshipType']").InnerText;
                    sSubRelationShipType = objXmlDocument.SelectSingleNode("//control[@name='cboRelationshipSubType']").InnerText;

                    if (string.Equals(sRelationshipCode, "") || string.Equals(sRelationshipCode, objCache.GetCodeId("CTTOLC", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipType, objCache.GetCodeId("LCTOCT", "CLAIM_AND_LOSS_COMPONENT").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            sPageType = "O";
                        }
                    }
                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("RCCRT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipType, objCache.GetCodeId("RLTCO", "ROL_AND_COMP").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            sPageType = "O";
                    }
                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("RCCRTN", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipType, objCache.GetCodeId("RLTCO", "ROL_AND_COMP").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            sPageType = "O";
                    }
                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("RECRT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipType, objCache.GetCodeId("RLTEX", "ROL_AND_EXC").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            sPageType = "U";

                            xToRemove = objXmlDocument.SelectSingleNode("//control[@name='txtRemoveComponents']");
                            if (xToRemove != null)
                            {
                                xToRemove.InnerText = string.Empty;
                                xToRemove.InnerText = objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;
                            }
                        }
                    }

                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("POLTOCT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipType, objCache.GetCodeId("CTTOPOL", "POLICY_LOB_AND_CLAIM_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            sPageType = "O";
                        }
                    }
                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("POLTOPT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipType, objCache.GetCodeId("PTTOPOL", "POLICY_LOB_AND_POLICY_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            sPageType = "O";
                        }
                    }
                    else if (string.Compare(sRelationshipCode, objCache.GetCodeId("DEDTOCOVT", "CODE_REL_TYPE").ToString(), true) == 0)
                    {
                        if (string.Compare(sSubRelationShipType, objCache.GetCodeId("DEDTOCOVT", "DED_TYPE_AND_COV_TYPE").ToString(), true) == 0)
                        {
                            sPageType = string.Empty;
                            bOneToMany = true;
                        }
                    }

                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("JDTOAIA12", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipType, objCache.GetCodeId("AIA12TOJD", "STATES_AND_AIA_CODE_12").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            sPageType = "O";
                        }
                    }
                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("JDTOAIA34", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipType, objCache.GetCodeId("AIA34TOJD", "STATES_AND_AIA_CODE_34").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            sPageType = "O";
                        }
                    }
                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("JDTOAIA56", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipType, objCache.GetCodeId("AIA56TOJD", "STATES_AND_AIA_CODE_56").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            sPageType = "O";
                        }
                    }
                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("RTTOLT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.Equals(sSubRelationShipType, objCache.GetCodeId("LLTORL", "RSV_TYPE_AND_LIMIT_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            sPageType = "O";
                        }

                    }

                    else if (string.Compare(sRelationshipCode, objCache.GetCodeId("RTTODC", "CODE_REL_TYPE").ToString(), true) == 0)
                    {
                        if (string.Compare(sSubRelationShipType, objCache.GetCodeId("DCTORT", "RESERVE_TYP_AND_DAYS_CAL_METH").ToString(), true) == 0)
                        {
                            sPageType = string.Empty;
                            bOneToMany = true;
                        }
                    }
                    sSelectedCode = objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;
                    objXmlDocument.SelectSingleNode("//control[@name='hndPagetype']").RemoveAll();
                    objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").RemoveAll();
                    objXmlDocument.SelectSingleNode("//control[@name='cboRelationshipType']").RemoveAll();
                    objXmlDocument.SelectSingleNode("//control[@name='cboRelationshipSubType']").RemoveAll();
                    objNode = objXmlDocument.SelectSingleNode("//control[@name='txtRelatedComponents']");

                    sbSql = new StringBuilder();
                    if (sPageType == "O")
                    {
                        sbSql.Append(" SELECT CODE1 AS CODE FROM CODE_X_CODE ");
                        sbSql.Append(" WHERE CODE2 = " + sSelectedCode);
                        sbSql.Append(" AND REL_TYPE_CODE =" + sRelationshipCode);
                       sbSql.Append(" AND  DELETED_FLAG = 0 ");
                    }
                    else
                    {
                        sbSql.Append(" SELECT CODE2 AS CODE FROM CODE_X_CODE ");
                        sbSql.Append(" WHERE CODE1 = " + sSelectedCode);
                        sbSql.Append(" AND REL_TYPE_CODE =" + sRelationshipCode);
                        sbSql.Append(" AND  DELETED_FLAG = 0 ");
                        if (string.Equals(sPageType, "U"))
                        {
                            sbSql.Append(" UNION ");
                            sbSql.Append(" SELECT CODE1 AS CODE FROM CODE_X_CODE ");
                            sbSql.Append(" WHERE CODE2 = " + sSelectedCode);
                            sbSql.Append(" AND REL_TYPE_CODE =" + sRelationshipCode);
                            sbSql.Append(" AND  DELETED_FLAG = 0 ");
                        }
                        
                    }
                    objDS = DbFactory.GetDataSet(ConnectString, sbSql.ToString(), m_iClientId);
                    foreach (DataRow dr in objDS.Tables[0].Rows)
                    {
                        if (sTempVal == "")
                        {
                            sTempVal = dr["CODE"].ToString();
                        }
                        else
                        {
                            sTempVal = sTempVal + "," + dr["CODE"];
                        }
                        
                    }
                    if (bOneToMany)
                    {
                        xToRemove = objXmlDocument.SelectSingleNode("//control[@name='txtRemoveComponents']");
                        xToAdd = objXmlDocument.SelectSingleNode("//control[@name='txtAddComponents']");

                        if (xToRemove != null && xToAdd != null)
                        {
                            xToAdd.InnerText = xToRemove.InnerText;
                            xToRemove.InnerText = string.Empty;
                        
                            sbSql.Remove(0, sbSql.Length);
                            if ((string.Compare(sPageType, "O", StringComparison.InvariantCultureIgnoreCase) == 0))
                            {
                                sbSql.Append(" SELECT CODE1 AS CODE FROM CODE_X_CODE ");
                                sbSql.Append(" WHERE CODE2 <> ").Append(sSelectedCode);
                            }
                            else
                            {
                                sbSql.Append(" SELECT CODE2 AS CODE FROM CODE_X_CODE ");
                                sbSql.Append(" WHERE CODE1 <> ").Append(sSelectedCode);
                            }
                            sbSql.Append(" AND REL_TYPE_CODE =").Append(sRelationshipCode);
                            sbSql.Append(" AND  DELETED_FLAG = 0 ");

                            using (objReader = objCon.ExecuteReader(sbSql.ToString()))
                            {
                                while (objReader.Read())
                                {
                                     xToRemove.InnerText = (string.IsNullOrEmpty(xToRemove.InnerText) ? objReader["CODE"].ToString()
                                        : string.Concat(xToRemove.InnerText , "," , objReader["CODE"].ToString()));
                                }
                            }
                        }
                    }

                    objNode.InnerText = sTempVal;
                    objCon.Close();
                }

                return objXmlDocument;
            }

            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CodeRelationships.GetRelatedLossComponents.Error", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
                if (objReader != null)
                    objReader.Dispose();

                if (objCache != null)
                {
                    objCache.Dispose();
                }
                objCache = null;
                sbSql = null;

            }
        }

        /// <summary>
        /// Saves the relationship Into Database
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <returns></returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument)
        {
            DbConnection objCon = null;
            XmlElement objElm = null;
            int iRowID = 0;
            string sSQL = string.Empty;
            string[] sCodeList;
            string sCode1 = null;
            string sCode2 = null;
            StringBuilder sbSql = null;
            DataSet objDS = null;
            string sUpdateList = null;
            ArrayList sInsertList = new ArrayList();
            bool bIsPresent = true;
            LocalCache objCache;
            string sRelationshipCode = null;
            string sSubRelationShipType = null;
            try
            {
                using (objCon = DbFactory.GetDbConnection(ConnectString))
                {
                    objCon.Open();
                    objCache = new LocalCache(ConnectString, m_iClientId, localConfig, connectionStrings);

                    XMLDoc = p_objXmlDocument;

                    sRelationshipCode = p_objXmlDocument.SelectSingleNode("//control[@name='cboRelationshipType']").InnerText;
                    sSubRelationShipType = p_objXmlDocument.SelectSingleNode("//control[@name='cboRelationshipSubType']").InnerText;

                    if (sRelationshipCode.EndsWith("-O"))
                    {
                        sRelationshipCode = sRelationshipCode.Remove(sRelationshipCode.Length - 2, 2);
                    }

                    if (string.Equals(sRelationshipCode, "") || string.Equals(sRelationshipCode, objCache.GetCodeId("CTTOLC", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {

                        if (string.IsNullOrEmpty(sSubRelationShipType) || string.Equals(sSubRelationShipType, objCache.GetCodeId("CTTOLC", "CLAIM_AND_LOSS_COMPONENT").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode1 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;

                        }
                        else if (string.Equals(sSubRelationShipType, objCache.GetCodeId("LCTOCT", "CLAIM_AND_LOSS_COMPONENT").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode2 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;

                        }
                    }
                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("RCCRT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (p_objXmlDocument.SelectSingleNode("//control[@name='ClearPICache']") != null)
                            p_objXmlDocument.SelectSingleNode("//control[@name='ClearPICache']").InnerText = "true";

                        if (string.Equals(sSubRelationShipType, objCache.GetCodeId("COTRL", "ROL_AND_COMP").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode1 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;
                        }
                        else if (string.Equals(sSubRelationShipType, objCache.GetCodeId("RLTCO", "ROL_AND_COMP").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode2 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;
                        }
                    }
                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("RCCRTN", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (p_objXmlDocument.SelectSingleNode("//control[@name='ClearPICache']") != null)
                            p_objXmlDocument.SelectSingleNode("//control[@name='ClearPICache']").InnerText = "true";

                        if (string.Equals(sSubRelationShipType, objCache.GetCodeId("COTRL", "ROL_AND_COMP").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode1 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;
                        }
                        else if (string.Equals(sSubRelationShipType, objCache.GetCodeId("RLTCO", "ROL_AND_COMP").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode2 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;
                        }
                    }
                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("RECRT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                        {
                            sCode1 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;
                            sCode2 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;
                        }
                    }

                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("POLTOCT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {

                        if (string.IsNullOrEmpty(sSubRelationShipType) || string.Equals(sSubRelationShipType, objCache.GetCodeId("POLTOCT", "POLICY_LOB_AND_CLAIM_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode1 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;

                        }
                        else if (string.Equals(sSubRelationShipType, objCache.GetCodeId("CTTOPOL", "POLICY_LOB_AND_CLAIM_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode2 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;
                        }
                    }

                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("POLTOPT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (string.IsNullOrEmpty(sSubRelationShipType) || string.Equals(sSubRelationShipType, objCache.GetCodeId("POLTOPT", "POLICY_LOB_AND_POLICY_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode1 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;
                        }
                        else if (string.Equals(sSubRelationShipType, objCache.GetCodeId("PTTOPOL", "POLICY_LOB_AND_POLICY_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode2 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;

                        }

                    }
                    else if (string.Compare(sRelationshipCode, objCache.GetCodeId("DEDTOCOVT", "CODE_REL_TYPE").ToString(), true) == 0)
                    {
                        if (string.Compare(sSubRelationShipType, objCache.GetCodeId("DEDTOCOVT", "DED_TYPE_AND_COV_TYPE").ToString(), true) == 0)
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode1 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;
                        }
                    }
                    else if (string.Compare(sRelationshipCode, objCache.GetCodeId("CTTORT", "CODE_REL_TYPE").ToString(), true) == 0)
                    {
                        if (string.Compare(sSubRelationShipType, objCache.GetCodeId("CLTORL", "CVG_TYPE_AND_RSV_TYPE").ToString(), true) == 0)
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode1 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;
                        }
                    }
                    else if (string.Compare(sRelationshipCode, objCache.GetCodeId("CTTOTT", "CODE_REL_TYPE").ToString(), true) == 0)
                    {
                        if (string.Compare(sSubRelationShipType, objCache.GetCodeId("CLTOTL", "CVG_TYPE_AND_TRANS_TYPE").ToString(), true) == 0)
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode1 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;
                        }
                    }

                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("JDTOAIA12", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {

                        if (string.IsNullOrEmpty(sSubRelationShipType) || string.Equals(sSubRelationShipType, objCache.GetCodeId("JDTOAIA12", "STATES_AND_AIA_CODE_12").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode1 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;

                        }
                        else if (string.Equals(sSubRelationShipType, objCache.GetCodeId("AIA12TOJD", "STATES_AND_AIA_CODE_12").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode2 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;

                        }


                    }
                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("JDTOAIA34", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {

                        if (string.IsNullOrEmpty(sSubRelationShipType) || string.Equals(sSubRelationShipType, objCache.GetCodeId("JDTOAIA34", "STATES_AND_AIA_CODE_34").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode1 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;

                        }
                        else if (string.Equals(sSubRelationShipType, objCache.GetCodeId("AIA34TOJD", "STATES_AND_AIA_CODE_34").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode2 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;

                        }


                    }
                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("JDTOAIA56", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {

                        if (string.IsNullOrEmpty(sSubRelationShipType) || string.Equals(sSubRelationShipType, objCache.GetCodeId("JDTOAIA56", "STATES_AND_AIA_CODE_56").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode1 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;

                        }
                        else if (string.Equals(sSubRelationShipType, objCache.GetCodeId("AIA56TOJD", "STATES_AND_AIA_CODE_56").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode2 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;

                        }


                    }
                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("RTTOLT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {

                        if (string.IsNullOrEmpty(sSubRelationShipType) || string.Equals(sSubRelationShipType, objCache.GetCodeId("RLTOLL", "RSV_TYPE_AND_LIMIT_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode1 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;

                        }
                        else if (string.Equals(sSubRelationShipType, objCache.GetCodeId("LLTORL", "RSV_TYPE_AND_LIMIT_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode2 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;

                        }


                    }
                    else if (string.Equals(sRelationshipCode, objCache.GetCodeId("RTTODC", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {

                        if (string.IsNullOrEmpty(sSubRelationShipType) || string.Equals(sSubRelationShipType, objCache.GetCodeId("DCTORT", "RESERVE_TYP_AND_DAYS_CAL_METH").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']") != null)
                                sCode1 = p_objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']").InnerText;

                        }
                    }

                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='txtRelatedComponents']");
                    objElm.InnerText = objElm.InnerText.Trim();
                    sCodeList = objElm.InnerText.Split(',');


                    if (sCode1 != null)
                    {
                        sbSql = new StringBuilder();
                        sbSql.Append(" SELECT CODE2 FROM CODE_X_CODE");
                        sbSql.Append(" WHERE CODE1 =" + sCode1);
                        sbSql.Append(" AND REL_TYPE_CODE =" + sRelationshipCode);


                        objDS = DbFactory.GetDataSet(ConnectString, sbSql.ToString(), m_iClientId);


                        sUpdateList = "";
                        sInsertList.Clear(); 
                        foreach (string sCodeEid in sCodeList)
                        {
                            bIsPresent = true;
                            foreach (DataRow dr in objDS.Tables[0].Rows)
                            {
                                if (dr["CODE2"].ToString() == sCodeEid)
                                {
                                    sUpdateList = sUpdateList + dr["CODE2"] + ",";
                                    bIsPresent = false;
                                    break;
                                }
                            }
                            if (bIsPresent)
                            {
                                sInsertList.Add(sCodeEid);

                            }
                        }
                        sbSql = null;
                        if (sUpdateList.Length > 1)
                        {
                            sbSql = new StringBuilder();
                            sUpdateList = sUpdateList.Remove(sUpdateList.Length - 1);
                            sbSql.Append(" UPDATE CODE_X_CODE SET DELETED_FLAG = -1, UPDATED_BY_USER='" + m_sDBOUserId + "',DTTM_RCD_LAST_UPD=" + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()));
                            sbSql.Append(" WHERE CODE2 NOT IN (" + sUpdateList + ")");
                            sbSql.Append(" AND CODE1 =" + sCode1);
                            sbSql.Append(" AND REL_TYPE_CODE =" + sRelationshipCode);
                            objCon.ExecuteNonQuery(sbSql.ToString());
                            sbSql = new StringBuilder();
                            sbSql.Append(" UPDATE CODE_X_CODE SET DELETED_FLAG = 0, UPDATED_BY_USER='" + m_sDBOUserId + "',DTTM_RCD_LAST_UPD=" + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()));
                            sbSql.Append(" WHERE CODE2 IN (" + sUpdateList + ")");
                            sbSql.Append(" AND CODE1 =" + sCode1);
                            sbSql.Append(" AND REL_TYPE_CODE =" + sRelationshipCode);
                            objCon.ExecuteNonQuery(sbSql.ToString());
                        }
                        else
                        {
                            sbSql = new StringBuilder();
                            sbSql.Append(" UPDATE CODE_X_CODE SET DELETED_FLAG = -1, UPDATED_BY_USER='" + m_sDBOUserId + "',DTTM_RCD_LAST_UPD=" + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()));
                            sbSql.Append(" WHERE CODE1 =" + sCode1);
                            sbSql.Append(" AND REL_TYPE_CODE =" + sRelationshipCode);
                            objCon.ExecuteNonQuery(sbSql.ToString());

                        }

                        sbSql = null;
                        if ((sInsertList != null) && sInsertList.Count > 0)
                        {
                            objCache = new LocalCache(ConnectString, m_iClientId, localConfig, connectionStrings);

                            foreach (string sCodeEid in sInsertList)
                            {
                                if (sCodeEid != "")
                                {
                                    sbSql = new StringBuilder();
                                    iRowID = Utilities.GetNextUID(ConnectString, "CODE_X_CODE", m_iClientId);
                                    sbSql.Append(" INSERT INTO CODE_X_CODE(ROW_ID,CODE1,CODE2,REL_TYPE_CODE,DELETED_FLAG,ADDED_BY_USER,UPDATED_BY_USER,DTTM_RCD_ADDED,DTTM_RCD_LAST_UPD) VALUES ");
                                    sbSql.Append("(" + iRowID + "," + sCode1 + "," + sCodeEid + "," + sRelationshipCode + ",0,'" + m_sDBOUserId + "',NULL," + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()) + ",NULL)");
                                    objCon.ExecuteNonQuery(sbSql.ToString());
                                }
                            }

                        }
                    }
                    if (sCode2 != null)
                    {



                        sbSql = new StringBuilder();
                        sbSql.Append(" SELECT CODE1 FROM CODE_X_CODE");
                        sbSql.Append(" WHERE CODE2 =" + sCode2);
                        
                        sbSql.Append(" AND REL_TYPE_CODE =" + sRelationshipCode);


                        objDS = DbFactory.GetDataSet(ConnectString, sbSql.ToString(), m_iClientId);


                        sUpdateList = "";
                        sInsertList.Clear(); 
                        foreach (string sCodeEid in sCodeList)
                        {
                            bIsPresent = true;
                            foreach (DataRow dr in objDS.Tables[0].Rows)
                            {
                                if (dr["CODE1"].ToString() == sCodeEid)
                                {
                                    sUpdateList = sUpdateList + dr["CODE1"] + ",";
                                    bIsPresent = false;
                                    break;
                                }
                            }
                            if (bIsPresent)
                            {
                                sInsertList.Add(sCodeEid);

                            }
                        }
                        sbSql = null;
                        if ((sUpdateList != null) && sUpdateList.Length > 1)
                        {
                            sbSql = new StringBuilder();
                            sUpdateList = sUpdateList.Remove(sUpdateList.Length - 1);
                            sbSql.Append(" UPDATE CODE_X_CODE SET DELETED_FLAG = -1, UPDATED_BY_USER='" + m_sDBOUserId + "',DTTM_RCD_LAST_UPD=" + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()));
                            sbSql.Append(" WHERE CODE1 NOT IN (" + sUpdateList + ")");
                            sbSql.Append(" AND CODE2 =" + sCode2);
                            
                            sbSql.Append(" AND REL_TYPE_CODE =" + sRelationshipCode);
                            objCon.ExecuteNonQuery(sbSql.ToString());
                            sbSql = new StringBuilder();

                            sbSql.Append(" UPDATE CODE_X_CODE SET DELETED_FLAG = 0, UPDATED_BY_USER='" + m_sDBOUserId + "',DTTM_RCD_LAST_UPD=" + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()));
                            sbSql.Append(" WHERE CODE1 IN (" + sUpdateList + ")");
                            sbSql.Append(" AND CODE2 =" + sCode2);
                            
                            sbSql.Append(" AND REL_TYPE_CODE =" + sRelationshipCode);
                            objCon.ExecuteNonQuery(sbSql.ToString());
                        }
                        else
                        {
                            sbSql = new StringBuilder();
                            sbSql.Append(" UPDATE CODE_X_CODE SET DELETED_FLAG = -1, UPDATED_BY_USER='" + m_sDBOUserId + "',DTTM_RCD_LAST_UPD=" + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()));
                            sbSql.Append(" WHERE CODE2 =" + sCode2);
                            
                            sbSql.Append(" AND REL_TYPE_CODE =" + sRelationshipCode);
                            objCon.ExecuteNonQuery(sbSql.ToString());

                        }
                        sbSql = null;
                        if ((sInsertList != null) && sInsertList.Count > 0)
                        {
                            objCache = new LocalCache(ConnectString, m_iClientId, localConfig, connectionStrings);

                            foreach (string sCodeEid in sInsertList)
                            {
                                if (sCodeEid != "")
                                {
                                    sbSql = new StringBuilder();
                                    iRowID = Utilities.GetNextUID(ConnectString, "CODE_X_CODE", m_iClientId);
                                    sbSql.Append(" INSERT INTO CODE_X_CODE(ROW_ID,CODE1,CODE2,REL_TYPE_CODE,DELETED_FLAG,ADDED_BY_USER,UPDATED_BY_USER,DTTM_RCD_ADDED,DTTM_RCD_LAST_UPD) VALUES ");
                                    sbSql.Append("(" + iRowID + "," + sCodeEid + "," + sCode2 + "," +  sRelationshipCode + ",0,'" + m_sDBOUserId + "',NULL," + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()) + ",NULL)");
                                    objCon.ExecuteNonQuery(sbSql.ToString());
                                }
                            }

                        }
                    }
                    objCon.Close();
                }
                return XMLDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CodeRelationships.Save.Error", m_iClientId), p_objEx);
            }
        }
       
    }
}
