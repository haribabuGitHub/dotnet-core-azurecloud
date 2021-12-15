using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Xml;
using Utilities.Application.Models.NcciStates;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    /// Summary description for NcciStateManager.
    /// </summary>
    public class NcciStateManager 
    {
        private readonly string ConnectString;
        private readonly int clientId;
        readonly UserLogin objUserLogin = null;
        private readonly IConfiguration configKeys;
        private readonly ConnectionStrings connectionStrings;
        public NcciStateManager(UserLogin userLogin, ConnectionStrings connectionstring, int p_iClientId, string p_sConnString, IConfiguration configJson)
        {
            this.objUserLogin = userLogin;
            this.ConnectString = p_sConnString;
            this.clientId = p_iClientId;
            this.configKeys = configJson;
            this.connectionStrings = connectionstring;
        }

        /// <summary>
        /// Get RelationshipType.
        /// </summary>
        /// <param name="p_objXmlDocIn">p_objXmlDocIn.</param>
        /// <param name="relTypeList">relTypeList.</param>        
        /// <returns>relTypeList.</returns>
        public bool GetRelationshipType(XmlDocument p_objXmlDocIn, ref MappingLists relTypeList)
        {
            string relationShipType = string.Empty;
            string relationShipTypeShortCode = string.Empty;
            string relationShipSubType = string.Empty;
            string relationShipSubTypeShortCode = string.Empty;

            XmlElement objSMXMLEle;
            try
            {
                if (p_objXmlDocIn.SelectSingleNode("//RelationShipType") != null)
                {
                    objSMXMLEle = (XmlElement)p_objXmlDocIn.SelectSingleNode("//RelationShipType");
                    relationShipType = objSMXMLEle.InnerText.Trim();
                }
                if (p_objXmlDocIn.SelectSingleNode("//RelationShipTypeShortCode") != null)
                {
                    objSMXMLEle = (XmlElement)p_objXmlDocIn.SelectSingleNode("//RelationShipTypeShortCode");
                    relationShipTypeShortCode = objSMXMLEle.InnerText.Trim();
                }
                if (p_objXmlDocIn.SelectSingleNode("//RelationShipSubType") != null)
                {
                    objSMXMLEle = (XmlElement)p_objXmlDocIn.SelectSingleNode("//RelationShipSubType");
                    relationShipSubType = objSMXMLEle.InnerText.Trim();
                }
                if (p_objXmlDocIn.SelectSingleNode("//RelationShipSubTypeShortCode") != null)
                {
                    objSMXMLEle = (XmlElement)p_objXmlDocIn.SelectSingleNode("//RelationShipSubTypeShortCode");
                    relationShipSubTypeShortCode = objSMXMLEle.InnerText.Trim();
                }

                relTypeList.RelationshipType = GetRelationshipTypeAll(relationShipType, relationShipTypeShortCode);
                relTypeList.RelationshipSubType = GetRelationshipTypeAll(relationShipSubType, relationShipSubTypeShortCode);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("AssignLayouts.Save.Error", this.clientId), p_objEx);
            }
            return true;
        }

        /// <summary>
        /// Get Relationship Type All.
        /// </summary>
        /// <param name="table_id">table_id.</param>
        /// <param name="short_code">short_code.</param>
        /// <returns>dictionary object.</returns>
        public List<IDictionary<string, object>> GetRelationshipTypeAll(string table_id, string short_code)
        {
            List<IDictionary<string, object>> relationshipList = new List<IDictionary<string, object>>();
            _ = new TabelName();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            TabelName tableName = this.GetTablesNameByRelTypCode(short_code);
            if (table_id.Equals("SUBRELTYPE", StringComparison.InvariantCultureIgnoreCase) || string.IsNullOrEmpty(table_id))
            {
                table_id = tableName.Subtable;
                short_code = string.Empty;
            }

            string sbSQL = GetRelationshipTypeSql(short_code);
            dictParams.Add("SYSTEM_TABLE_NAME", table_id);
            if (!string.IsNullOrEmpty(short_code))
            {
                dictParams.Add("SHORT_CODE", short_code);
            }

            using (DbReader objRdr = DbFactory.ExecuteReader(this.objUserLogin.objRiskmasterDatabase.ConnectionString, sbSQL.ToString(), dictParams))
            {
                while (objRdr.Read())
                {
                    dynamic objItem = new ExpandoObject() as IDictionary<string, object>;
                    objItem.value = objRdr.GetInt32("CODE_ID");
                    objItem.label = objRdr.GetString("CODE_DESC");
                    relationshipList.Add(objItem);
                }
            }

            return relationshipList;
        }

        /// <summary>
        /// Get tables NameBy RelTyp Code.
        /// </summary>
        /// <param name="shortcode">shortcode.</param>
        /// <returns>object of TabelName.</returns>
        public TabelName GetTablesNameByRelTypCode(string shortcode)
        {
            TabelName table = new TabelName();
            switch (shortcode.ToUpper())
            {
                case "CTTOLC":
                    table.Table1 = "CLAIM_TYPE";
                    table.Table2 = "LOSS_COMPONENT";
                    table.Subtable = "CLAIM_AND_LOSS_COMPONENT";
                    break;

                case "POLTOCT":
                    table.Table1 = "CLAIM_TYPE";
                    table.Table2 = "POLICY_CLAIM_LOB";
                    table.Subtable = "POLICY_LOB_AND_CLAIM_TYPE";
                    break;

                case "RCCRT":
                case "RCCRTN":
                    table.Table1 = "COMPONENT";
                    table.Table2 = "ROLE";
                    table.Subtable = "ROL_AND_COMP";
                    break;

                case "RECRT":
                    table.Table1 = "ROLE";
                    table.Table2 = "ROLE_TO_EXCLUDE";
                    table.Subtable = "ROL_AND_EXC";
                    break;

                case "POLTOPT":
                    table.Table1 = "POLICY_CLAIM_LOB";
                    table.Table2 = "POLICY_TYPES";
                    table.Subtable = "POLICY_LOB_AND_POLICY_TYPE";
                    break;

                case "DEDTOCOVT":
                    table.Table1 = "DEDUCTIBLE_TYPE";
                    table.Table2 = "COVERAGE_TYPE";
                    table.Subtable = "DED_TYPE_AND_COV_TYPE";
                    break;

                case "JDTOAIA12":
                    table.Table1 = "AIA_CODE_12";
                    table.Table2 = "STATES";
                    table.Subtable = "STATES_AND_AIA_CODE_12";
                    break;

                case "JDTOAIA34":
                    table.Table1 = "AIA_CODE_34";
                    table.Table2 = "STATES";
                    table.Subtable = "STATES_AND_AIA_CODE_34";
                    break;

                case "JDTOAIA56":
                    table.Table1 = "AIA_CODE_56";
                    table.Table2 = "STATES";
                    table.Subtable = "STATES_AND_AIA_CODE_56";
                    break;

                case "RTTOLT":
                    table.Table1 = "RESERVE_TYPE";
                    table.Table2 = "LIMIT_TYPE_CODE";
                    table.Subtable = "RSV_TYPE_AND_LIMIT_TYPE";
                    break;

                default:
                    table.Table1 = "NCCI_CLASS_CODE";
                    table.Table2 = "STATES";
                    table.Subtable = "NCCI_CLASS_CODE_AND_STATE";
                    break;
            }

            return table;
        }

        /// <summary>
        /// GetRelationshipTypeSql.
        /// </summary>
        /// <param name="shortCode">the shortCode.</param>
        /// <returns>string value.</returns>
        internal static string GetRelationshipTypeSql(string shortCode)
        {
            StringBuilder sbSQL = new StringBuilder();
            sbSQL.Append("   SELECT CO.CODE_ID,CO.SHORT_CODE,CT.CODE_DESC FROM CODES_TEXT CT INNER JOIN CODES CO ON CT.CODE_ID = CO.CODE_ID  INNER JOIN GLOSSARY GL ON CO.TABLE_ID = GL.TABLE_ID ");
            sbSQL.Append("WHERE GL.SYSTEM_TABLE_NAME = ~SYSTEM_TABLE_NAME~ AND CO.DELETED_FLAG = 0 ");
            if (!string.IsNullOrEmpty(shortCode))
            {
                sbSQL.Append(" AND CO.SHORT_CODE = ~SHORT_CODE~  ");
            }

            sbSQL.Append(" ORDER BY CT.CODE_ID");
            return sbSQL.ToString();
        }

        /// <summary>
        /// Get CodeRelationship.
        /// </summary>
        /// <param name="p_objXmlDocIn">p_objXmlDocIn.</param>
        /// <param name="p_objXmlDocOut">p_objXmlDocOut.</param>
        /// <param name="pagingOptions">pagingOptions.</param>
        /// <returns></returns>
        public bool GetCodeRelationship(XmlDocument p_objXmlDocIn, ref CodeRelationship p_objXmlDocOut, PagingOptions pagingOptions)
        {
            string requestTypeid = string.Empty;
            string requestTypeCode = string.Empty;

            XmlElement objSMXMLEle;
            try
            {
                if (p_objXmlDocIn.SelectSingleNode("//RelationTypeId") != null)
                {
                    objSMXMLEle = (XmlElement)p_objXmlDocIn.SelectSingleNode("//RelationTypeId");
                    requestTypeid = objSMXMLEle.InnerText.Trim();
                }
                if (p_objXmlDocIn.SelectSingleNode("//RelationTypeCode") != null)
                {
                    objSMXMLEle = (XmlElement)p_objXmlDocIn.SelectSingleNode("//RelationTypeCode");
                    requestTypeCode = objSMXMLEle.InnerText.Trim();
                }
                int pageSize = pagingOptions.PageSize;
                int pageNumber = pagingOptions.PageNumber;
                string sortExpression = pagingOptions.SortExpression;
                string lookupSearchFilter = pagingOptions.LookupSearchFilter;
                long recordCount = 10;
                StringBuilder sSelect = new StringBuilder();
                int allRec = 0;
                if (!string.IsNullOrEmpty(requestTypeCode) && requestTypeCode.Equals("NCCTOST", StringComparison.InvariantCultureIgnoreCase))
                {
                    sSelect.Append(" SELECT  CXC.ROW_ID , CXC.CODE1, CXC.CODE2,  CT.CODE_DESC , COD.SHORT_CODE AS SHORTCODE1, ST.STATE_NAME, ST.STATE_ID AS SHORTCODE2,  CXC.REL_TYPE_CODE, CXC.EFFECTIVE_DATE , CXC.EXPIRATION_DATE  FROM CODE_X_CODE CXC ");
                    sSelect.Append(" INNER JOIN CODES_TEXT CT ON CXC.CODE1 = CT.CODE_ID INNER JOIN CODES COD  ON CXC.CODE1 = COD.CODE_ID  INNER JOIN   STATES ST ON CXC.CODE2= ST.STATE_ROW_ID  ");
                    sSelect.Append(" WHERE CXC.REL_TYPE_CODE = ~REL_TYPE_CODE~ AND CXC.DELETED_FLAG= 0 ORDER BY CXC.ROW_ID DESC");
                }
                else
                {
                    sSelect.Append("SELECT  CXC.ROW_ID , CXC.CODE1,CXC.CODE2,  CT.CODE_DESC , COD.SHORT_CODE AS SHORTCODE1, CTC.CODE_DESC AS STATE_NAME, COD2.SHORT_CODE AS SHORTCODE2,  CXC.REL_TYPE_CODE, CXC.EFFECTIVE_DATE , CXC.EXPIRATION_DATE  FROM CODE_X_CODE CXC ");
                    sSelect.Append(" INNER JOIN CODES_TEXT CT ON CXC.CODE1 = CT.CODE_ID INNER JOIN CODES COD  ON CXC.CODE1 = COD.CODE_ID  INNER JOIN   CODES_TEXT CTC ON CXC.CODE2= CTC.CODE_ID  ");
                    sSelect.Append(" INNER JOIN CODES COD2  ON CXC.CODE2 = COD2.CODE_ID WHERE CXC.REL_TYPE_CODE = ~REL_TYPE_CODE~ AND CXC.DELETED_FLAG= 0 ORDER BY CXC.ROW_ID DESC");
                }

                Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "REL_TYPE_CODE", requestTypeid },
            };
                string sqlFinalQuery = sSelect.ToString();
                List<CodeRelationshipModel> listcodeRelationship = new List<CodeRelationshipModel>();
                DataSet dstNcciMapping = DbFactory.ExecuteDataSet(this.ConnectString, sqlFinalQuery.ToString(), dictParams, this.clientId);
                DataTable dtNcciMapping = dstNcciMapping.Tables[0];
                DataTable dtAllDBRecords = new DataTable();
                dtAllDBRecords.Columns.Add("ROWNO", typeof(int));
                dtAllDBRecords.Columns.Add("ROW_ID", typeof(int));
                dtAllDBRecords.Columns.Add("REL_TYPE_CODE", typeof(int));
                dtAllDBRecords.Columns.Add("CODE1", typeof(int));
                dtAllDBRecords.Columns.Add("CODE2", typeof(int));
                dtAllDBRecords.Columns.Add("CODE_DESC", typeof(string));
                dtAllDBRecords.Columns.Add("STATE_NAME", typeof(string));
                dtAllDBRecords.Columns.Add("EFFECTIVE_DATE", typeof(string));
                dtAllDBRecords.Columns.Add("EXPIRATION_DATE", typeof(string));
                dtAllDBRecords.Columns.Add("SHORTCODE1", typeof(string));
                dtAllDBRecords.Columns.Add("SHORTCODE2", typeof(string));

                string allState = Globalization.GetString("CodeRelationshipController.GetCodeRelationshipData.AllState", this.clientId, this.objUserLogin.objUser.NlsCode.ToString());
                foreach (var objRdr in dtNcciMapping.AsEnumerable())
                {
                    DataRow newRow = this.IterateDataRow(allRec, dtAllDBRecords, allState, objRdr);
                    dtAllDBRecords.Rows.Add(newRow);
                    allRec++;
                }

                if (dtAllDBRecords.Rows.Count > 0)
                {
                    this.ProcessNCCI(pageSize, ref pageNumber, sortExpression, lookupSearchFilter, ref recordCount, listcodeRelationship, ref dtAllDBRecords);
                }

                p_objXmlDocOut.TotalCount = recordCount;
                p_objXmlDocOut.NCCI = listcodeRelationship;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("AssignLayouts.Save.Error", this.clientId), p_objEx);
            }
            return true;
        }


        /// <summary>
        /// ProcessNCCI.
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="pageNumber"></param>
        /// <param name="sortExpression"></param>
        /// <param name="lookupSearchFilter"></param>
        /// <param name="recordCount"></param>
        /// <param name="listcodeRelationship"></param>
        /// <param name="dtAllDBRecords"></param>
        private void ProcessNCCI(int pageSize, ref int pageNumber, string sortExpression, string lookupSearchFilter, ref long recordCount, List<CodeRelationshipModel> listcodeRelationship, ref DataTable dtAllDBRecords)
        {
            int filterRec = 0;
            DataRow[] drselect = dtAllDBRecords.Select(lookupSearchFilter);
            if (drselect.Any())
            {
                dtAllDBRecords = drselect.CopyToDataTable();
                foreach (DataRow oDr in dtAllDBRecords.Rows)
                {
                    oDr["ROWNO"] = filterRec + 1;
                    filterRec++;
                }

                pageNumber = this.ApplyPaging(pageSize, pageNumber, out recordCount, dtAllDBRecords, out long startAt, out long uppercount);

                string inBtwfilterExpression = "ROWNO >=" + startAt.ToString() + " AND ROWNO <=" + uppercount.ToString();
                drselect = dtAllDBRecords.Select(inBtwfilterExpression, sortExpression);
                dtAllDBRecords = drselect.CopyToDataTable();
                dtAllDBRecords.AcceptChanges();
                foreach (DataRow q in drselect)
                {
                    CodeRelationshipModel codeRelationshipModel = new CodeRelationshipModel
                    {
                        RowId = Convert.ToInt32(q["ROW_ID"]),
                        RelationshipTypeId = Convert.ToInt32(q["REL_TYPE_CODE"]),
                        PrimaryCodeId = Convert.ToInt32(q["CODE1"]),
                    };
                    List<Codes> list = new List<Codes>();
                    Codes codes = new Codes { Id = Convert.ToInt32(q["CODE1"]), Desc = Convert.ToString(q["CODE_DESC"]), ShortCode = Convert.ToString(q["SHORTCODE1"]) };
                    list.Add(codes);
                    codeRelationshipModel.PrimaryCodeIds = list;
                    codeRelationshipModel.NCCICodes = codes;
                    codeRelationshipModel.SecondaryCodeId = Convert.ToInt32(q["CODE2"]);
                    codeRelationshipModel.PrimaryCodeDesc = Convert.ToString(q["CODE_DESC"]);
                    list = new List<Codes>
                        {
                            new Codes { Id = Convert.ToInt32(q["CODE1"]), Desc = Convert.ToString(q["CODE_DESC"]) },
                        };
                    codeRelationshipModel.PrimaryCodeIds = list;
                    codeRelationshipModel.AllState = Globalization.GetString("CodeRelationshipController.GetCodeRelationshipData.AllState", this.clientId, this.objUserLogin.objUser.NlsCode.ToString()) == Convert.ToString(q["STATE_NAME"]);
                    codeRelationshipModel.SecondaryCodeDesc = Convert.ToString(q["STATE_NAME"]);
                    codeRelationshipModel.EffectiveDate = Convert.ToString(q["EFFECTIVE_DATE"]);
                    codeRelationshipModel.ExpirationDate = Convert.ToString(q["EXPIRATION_DATE"]);
                    codeRelationshipModel.PrimaryShortCode = Convert.ToString(q["SHORTCODE1"]);
                    codeRelationshipModel.SecondaryShortCode = Convert.ToString(q["SHORTCODE2"]);
                    list = new List<Codes>();
                    codes = new Codes { Id = Convert.ToInt32(q["CODE2"]), Desc = Convert.ToString(q["STATE_NAME"]), ShortCode = Convert.ToString(q["SHORTCODE2"]) };
                    list.Add(codes);
                    codeRelationshipModel.SecondaryCodeIds = list;
                    codeRelationshipModel.StateCodes = codes;
                    listcodeRelationship.Add(codeRelationshipModel);
                }
            }
        }

        /// <summary>
        /// Deletes Mapping information
        /// </summary>
        /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
        /// <returns>True/False</returns>
        public bool Delete(XmlDocument p_objXmlDocIn)
        {
            string rowId = string.Empty;
            XmlElement objSMXMLEle;

            string user = objUserLogin.LoginName;
            bool returnResult;
            string sbSQL = "UPDATE CODE_X_CODE SET DELETED_FLAG = -1, DTTM_RCD_LAST_UPD = ~DTTM_RCD_LAST_UPD~, UPDATED_BY_USER = ~UPDATED_BY_USER~ WHERE ROW_ID = ~ROW_ID~ ";
            string date = Conversion.ToDbDateTime(DateTime.Now);
            if (p_objXmlDocIn.SelectSingleNode("//RowId") != null)
            {
                objSMXMLEle = (XmlElement)p_objXmlDocIn.SelectSingleNode("//RowId");
                rowId = objSMXMLEle.InnerText.Trim();
            }
            Dictionary<string, object> dictParams = new Dictionary<string, object>
                {
                    { "DTTM_RCD_LAST_UPD", date },
                    { "UPDATED_BY_USER", user },
                    { "ROW_ID", rowId },
                };
            DbFactory.ExecuteNonQuery(this.ConnectString, sbSQL, dictParams);
            returnResult = true;

            return returnResult;
        }

        /// <summary>
        /// Add CodeRelationship Data.
        /// </summary>
        /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
        /// <returns>True/False</returns>
        public XmlDocument AddCodeRelationshipData(XmlDocument p_objXmlDocument)
        {
            CodeRelationshipModel objCodeRelationshipModel;
            try
            {
                string message = string.Empty;
                objCodeRelationshipModel = new CodeRelationshipModel
                {
                    NcciMapping = "NCCTOST"
                };
                List<IDictionary<string, object>> relationshipType = GetRelationshipTypeAll("CODE_REL_TYPE", "NCCTOST");
                objCodeRelationshipModel.RelationshipTypeId = relationshipType != null && relationshipType.Count > 0 ? relationshipType[0].Values.OfType<int>().Single() : 0;

                XmlNode objPrimaryIdNode = p_objXmlDocument.SelectSingleNode("//control[@name='PrimaryCodeId']");
                string s_Primary = objPrimaryIdNode.Attributes["codeid"].Value;                
                int[] ncciIdsParams = s_Primary.Split(',').Select(int.Parse).ToArray();

                XmlNode objSecondaryIdNode = p_objXmlDocument.SelectSingleNode("//control[@name='SecondaryCodeId']");
                string s_Secondary = objSecondaryIdNode.Attributes["codeid"].Value;
                int[] stateIdsParams = s_Secondary.Split(',').Select(int.Parse).ToArray();

                XmlNode objEffectiveDateNode = p_objXmlDocument.SelectSingleNode("//control[@name='EffectiveDate']");
                objCodeRelationshipModel.EffectiveDate = objEffectiveDateNode.InnerText;

                XmlNode objExpirationDateNode = p_objXmlDocument.SelectSingleNode("//control[@name='ExpirationDate']");
                objCodeRelationshipModel.ExpirationDate = objExpirationDateNode.InnerText;

                XmlNode objAllStateFlagNode = p_objXmlDocument.SelectSingleNode("//control[@name='AllStateFlag']");
                objCodeRelationshipModel.AllState = Conversion.ConvertStrToBool(objAllStateFlagNode.InnerText);

                XmlNode objSecondaryToPrimaryNode = p_objXmlDocument.SelectSingleNode("//control[@name='SecondaryToPrimary']");
                objCodeRelationshipModel.SecondaryToPrimary = Conversion.ConvertStrToBool(objSecondaryToPrimaryNode.InnerText);

                XmlNode objRowIdNode = p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                objCodeRelationshipModel.RowId = Conversion.ConvertStrToInteger(objRowIdNode.InnerText);

                this.ValidateDates(objCodeRelationshipModel.EffectiveDate, objCodeRelationshipModel.ExpirationDate);

                if (!ValidateCodeRelationship(objCodeRelationshipModel, this.objUserLogin, ncciIdsParams, stateIdsParams, ref message) && message == string.Empty)
                {
                    AddCodeRelationship(objCodeRelationshipModel, ncciIdsParams, stateIdsParams, ref message);
                }

                if (!string.IsNullOrEmpty(message))
                {
                    throw new RMAppException(message);
                }
                
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("MultiCurrency.Save.Error", clientId), p_objEx);
            }
        }

        /// <summary>
        /// Update CodeRelationship Data.
        /// </summary>
        /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
        /// <returns>True/False</returns>
        public XmlDocument UpdateCodeRelationshipData(XmlDocument p_objXmlDocument)
        {
            CodeRelationshipModel objCodeRelationshipModel;            
            try
            {
                string message = string.Empty;
                objCodeRelationshipModel = new CodeRelationshipModel
                {
                    NcciMapping = "NCCTOST"
                };
                List<IDictionary<string, object>> relationshipType = GetRelationshipTypeAll("CODE_REL_TYPE", "NCCTOST");
                objCodeRelationshipModel.RelationshipTypeId = relationshipType != null && relationshipType.Count > 0 ? relationshipType[0].Values.OfType<int>().Single() : 0;

                XmlNode objPrimaryIdNode = p_objXmlDocument.SelectSingleNode("//control[@name='PrimaryCodeId']");
                string s_Primary = objPrimaryIdNode.Attributes["codeid"].Value;
                int[] ncciIdsParams = s_Primary.Split(',').Select(int.Parse).ToArray();

                XmlNode objSecondaryIdNode = p_objXmlDocument.SelectSingleNode("//control[@name='SecondaryCodeId']");
                string s_Secondary = objSecondaryIdNode.Attributes["codeid"].Value;
                int[] stateIdsParams = s_Secondary.Split(',').Select(int.Parse).ToArray();

                XmlNode objEffectiveDateNode = p_objXmlDocument.SelectSingleNode("//control[@name='EffectiveDate']");
                objCodeRelationshipModel.EffectiveDate = objEffectiveDateNode.InnerText;

                XmlNode objExpirationDateNode = p_objXmlDocument.SelectSingleNode("//control[@name='ExpirationDate']");
                objCodeRelationshipModel.ExpirationDate = objExpirationDateNode.InnerText;

                XmlNode objAllStateFlagNode = p_objXmlDocument.SelectSingleNode("//control[@name='AllStateFlag']");
                objCodeRelationshipModel.AllState = Conversion.ConvertStrToBool(objAllStateFlagNode.InnerText);

                XmlNode objSecondaryToPrimaryNode = p_objXmlDocument.SelectSingleNode("//control[@name='SecondaryToPrimary']");
                objCodeRelationshipModel.SecondaryToPrimary = Conversion.ConvertStrToBool(objSecondaryToPrimaryNode.InnerText);

                XmlNode objRowIdNode = p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                objCodeRelationshipModel.RowId = Conversion.ConvertStrToInteger(objRowIdNode.InnerText);

                this.ValidateDates(objCodeRelationshipModel.EffectiveDate, objCodeRelationshipModel.ExpirationDate);

                if (!ValidateCodeRelationshipUpdate(objCodeRelationshipModel, this.objUserLogin, ncciIdsParams, stateIdsParams, ref message) && message == string.Empty)
                {
                    UpdateCodeRelationship(objCodeRelationshipModel, ncciIdsParams, stateIdsParams, ref message);
                }

                if (!string.IsNullOrEmpty(message))
                {
                    throw new RMAppException(message);
                }

                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("MultiCurrency.Save.Error", clientId), p_objEx);
            }
        }

        /// <summary>
        /// ValidateDates.
        /// </summary>
        /// <param name="effectiveDate">effectiveDate.</param>
        /// <param name="expirationDate">expirationDate.</param>
        /// <exception cref="RMAppException">NCCI.Date.Error.</exception>
        public void ValidateDates(string effectiveDate, string expirationDate)
        {
            if(!string.IsNullOrEmpty(effectiveDate) && !string.IsNullOrEmpty(expirationDate) && (Conversion.ToDate(effectiveDate) > Conversion.ToDate(expirationDate)))
            {
                throw new RMAppException(Globalization.GetString("NCCI.Date.Error", clientId));
            }
        }

        /// <summary>
        /// UpdateCodeRelationship.
        /// </summary>
        /// <param name="objCodeRelationshipModel">objCodeRelationshipModel.</param>
        /// <param name="primaryIdsParams">primaryIdsParams.</param>
        /// <param name="secondaryIdsParams">secondaryIdsParams.</param>
        /// <param name="message">message.</param>
        /// <returns>true/false.</returns>
        public bool UpdateCodeRelationship(CodeRelationshipModel objCodeRelationshipModel, int[] primaryIdsParams, int[] secondaryIdsParams, ref string message)
        {
            string user = this.objUserLogin.LoginName;
            bool returnResult;
            try
            {
                string sbSQL = UpdateCodeRelationshipSql();
                string date = Conversion.ToDbDateTime(DateTime.Now);
                Dictionary<string, object> dictParams = new Dictionary<string, object>
                {
                    { "CODE1", primaryIdsParams[0] },
                };
                if (objCodeRelationshipModel.AllState)
                {
                    dictParams.Add("CODE2", "0");
                }
                else
                {
                    dictParams.Add("CODE2", secondaryIdsParams[0]);
                }

                dictParams.Add("DELETED_FLAG", 0);
                dictParams.Add("DTTM_RCD_LAST_UPD", date);
                dictParams.Add("UPDATED_BY_USER", user);
                dictParams.Add("EFFECTIVE_DATE", objCodeRelationshipModel.EffectiveDate);
                dictParams.Add("EXPIRATION_DATE", objCodeRelationshipModel.ExpirationDate);
                dictParams.Add("ROW_ID", Convert.ToInt32(objCodeRelationshipModel.RowId));
                DbFactory.ExecuteNonQuery(this.ConnectString, sbSQL, dictParams);
                returnResult = true;
            }
            catch
            {
                message = Globalization.GetString("CodeRelationshipController.UpdateCodeRelationship.errorMessage", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString());
                throw;
            }

            return returnResult;
        }

        /// <summary>
        /// Update  CodeRelationship.
        /// </summary>
        /// <returns>string value.</returns>
        private string UpdateCodeRelationshipSql()
        {
            string sbSQL = " UPDATE CODE_X_CODE SET CODE1 = ~CODE1~, CODE2 = ~CODE2~ ,DELETED_FLAG = ~DELETED_FLAG~ , DTTM_RCD_LAST_UPD = ~DTTM_RCD_LAST_UPD~, UPDATED_BY_USER = ~UPDATED_BY_USER~ ,EFFECTIVE_DATE =~EFFECTIVE_DATE~ , EXPIRATION_DATE = ~EXPIRATION_DATE~ WHERE ROW_ID = ~ROW_ID~ ";
            return sbSQL;
        }

        /// <summary>
        ///  Validate Code Relationship Update.
        /// </summary>
        /// <param name="objCodeRelationshipModel">objCodeRelationshipModel.</param>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <param name="message">message.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionstring">connectionstring.</param>
        /// <returns>true/false.</returns>
        public bool ValidateCodeRelationshipUpdate(CodeRelationshipModel objCodeRelationshipModel, UserLogin objUserLogin, int[] ncciIdsParams, int[] stateIdsParams, ref string message)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            Dictionary<string, object> dictParamsNcci = new Dictionary<string, object>();
            
            try
            {
                StringBuilder sbSQL = ValidateCodeRelationshipSql();

                if (objCodeRelationshipModel.NcciMapping.Equals("NCCTOST", StringComparison.InvariantCultureIgnoreCase))
                {
                    dictParams.Add("CODE1", ncciIdsParams[0]);
                    this.AddDictionary(objCodeRelationshipModel, dictParams, stateIdsParams);
                    dictParams.Add("REL_TYPE_CODE", objCodeRelationshipModel.RelationshipTypeId);
                    string effectiveDate = objCodeRelationshipModel.EffectiveDate;
                    string expireDate = objCodeRelationshipModel.ExpirationDate;
                    sbSQL.Append(" AND ROW_ID != ");
                    sbSQL.Append(objCodeRelationshipModel.RowId);

                    sbSQL.Append(" AND (EFFECTIVE_DATE BETWEEN '");
                    sbSQL.Append(effectiveDate);
                    sbSQL.Append("' AND '");
                    sbSQL.Append(expireDate);
                    sbSQL.Append("' OR EXPIRATION_DATE BETWEEN '");
                    sbSQL.Append(effectiveDate);
                    sbSQL.Append("' AND '");
                    sbSQL.Append(expireDate);
                    sbSQL.Append("' OR ");
                    sbSQL.Append("(EFFECTIVE_DATE > '");
                    sbSQL.Append(effectiveDate);
                    sbSQL.Append("' AND EXPIRATION_DATE <  '");
                    sbSQL.Append(effectiveDate);
                    sbSQL.Append("') OR ( EFFECTIVE_DATE < '");
                    sbSQL.Append(expireDate);
                    sbSQL.Append("' AND EXPIRATION_DATE > '");
                    sbSQL.Append(expireDate);
                    sbSQL.Append("' )) ");
                    int countcheck = Convert.ToInt32(DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, sbSQL.ToString(), dictParams));
                    if (!countcheck.Equals(0))
                    {
                        message = Globalization.GetString("CodeRelationshipController.ValidateCodeRelationship.errorMessage1", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString());
                        return true;
                    }
                    
                        DataTable dtable = new DataTable();
                        string ncciSql = ValidateNcciDatesSql("ALL");
                        dictParamsNcci.Add("CODE1", ncciIdsParams[0]);
                        DbReader objRdrSel = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, ncciSql.ToString(), dictParams);
                        dtable.Load(objRdrSel);
                        if (dtable.Rows.Count > 0)
                        {
                            string effStartDate = Conversion.ConvertObjToStr(dtable.Rows[0]["EFF_START_DATE"]);
                            string effEndDate = Conversion.ConvertObjToStr(dtable.Rows[0]["EFF_END_DATE"]);
                            string effStartDateUI = Conversion.GetUIDate(effStartDate, objUserLogin.objUser.NlsCode.ToString(), objUserLogin.ClientId, this.configKeys, this.connectionStrings);
                            string effEndDateUI = Conversion.GetUIDate(effEndDate, objUserLogin.objUser.NlsCode.ToString(), objUserLogin.ClientId, this.configKeys, this.connectionStrings);
                            return this.ValidateData(effStartDate, effEndDate, effStartDateUI, effEndDateUI, objCodeRelationshipModel, dtable, ref message);
                        }    
                }
            }
            catch
            {
                message = Globalization.GetString("CodeRelationshipController.ValidateCodeRelationship.errorMessage3", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString());
                throw;
            }

            return false;
        }

        private void AddDictionary(CodeRelationshipModel objCodeRelationshipModel, Dictionary<string, object> dictParams, int[] stateIdsParams)
        {
            if (objCodeRelationshipModel.AllState && stateIdsParams.Length == 0)
            {
                dictParams.Add("CODE2", "0");
            }
            else
            {
                dictParams.Add("CODE2", stateIdsParams[0]);
            }
        }

        /// <summary>
        /// Add CodeRelationship.
        /// </summary>
        /// <param name="objCodeRelationshipModel">objCodeRelationshipModel.</param>
        /// <param name="primaryIdsParams">primaryIdsParams.</param>
        /// <param name="secondaryIdsParams">secondaryIdsParams.</param>
        /// <param name="message">message.</param>
        /// <returns>true/false.</returns>
        public bool AddCodeRelationship(CodeRelationshipModel objCodeRelationshipModel, int[] primaryIdsParams, int[] secondaryIdsParams, ref string message)
        {
            string user = objUserLogin.LoginName;
            bool returnResult;
            try
            {
                string sbSQL = AddCodeRelationshipSql();
                string date = Conversion.ToDbDateTime(DateTime.Now);
                int recordId;
                Dictionary<string, dynamic> dictParams;
                if (objCodeRelationshipModel.SecondaryToPrimary)
                {
                    for (int i = 0; i <= primaryIdsParams.Length - 1; i++)
                    {
                        dictParams = new Dictionary<string, dynamic>();
                        recordId = Claims.Common.Utilities.GetNextUID(objUserLogin.objRiskmasterDatabase.ConnectionString, "CODE_X_CODE", objUserLogin.ClientId);
                        dictParams.Add("ROW_ID", recordId);
                        dictParams.Add("CODE1", primaryIdsParams[i]);
                        dictParams.Add("CODE2", secondaryIdsParams[0]);
                        dictParams.Add("REL_TYPE_CODE", objCodeRelationshipModel.RelationshipTypeId);
                        dictParams.Add("DELETED_FLAG", 0);
                        dictParams.Add("ADDED_BY_USER", user);
                        dictParams.Add("UPDATED_BY_USER", user);
                        dictParams.Add("DTTM_RCD_ADDED", date);
                        dictParams.Add("DTTM_RCD_LAST_UPD", date);
                        dictParams.Add("EFFECTIVE_DATE", objCodeRelationshipModel.EffectiveDate);
                        dictParams.Add("EXPIRATION_DATE", objCodeRelationshipModel.ExpirationDate);
                        DbFactory.ExecuteNonQuery(objUserLogin.objRiskmasterDatabase.ConnectionString, sbSQL, dictParams);
                    }
                }
                else
                {
                    int length = objCodeRelationshipModel.AllState || secondaryIdsParams.Length == 0 ? 0 : secondaryIdsParams.Length - 1;

                    for (int i = 0; i <= length; i++)
                    {
                        dictParams = new Dictionary<string, dynamic>();
                        recordId = Claims.Common.Utilities.GetNextUID(objUserLogin.objRiskmasterDatabase.ConnectionString, "CODE_X_CODE", objUserLogin.ClientId);

                        dictParams.Add("ROW_ID", recordId);
                        dictParams.Add("CODE1", primaryIdsParams[0]);
                        if (objCodeRelationshipModel.AllState || secondaryIdsParams.Length == 0)
                        {
                            dictParams.Add("CODE2", "0");
                        }
                        else
                        {
                            dictParams.Add("CODE2", secondaryIdsParams[i]);
                        }

                        dictParams.Add("REL_TYPE_CODE", objCodeRelationshipModel.RelationshipTypeId);
                        dictParams.Add("DELETED_FLAG", 0);
                        dictParams.Add("ADDED_BY_USER", user);
                        dictParams.Add("UPDATED_BY_USER", user);
                        dictParams.Add("DTTM_RCD_ADDED", date);
                        dictParams.Add("DTTM_RCD_LAST_UPD", date);
                        dictParams.Add("EFFECTIVE_DATE", objCodeRelationshipModel.EffectiveDate);
                        dictParams.Add("EXPIRATION_DATE", objCodeRelationshipModel.ExpirationDate);
                        DbFactory.ExecuteNonQuery(objUserLogin.objRiskmasterDatabase.ConnectionString, sbSQL, dictParams);
                    }
                }

                returnResult = true;
            }
            catch
            {
                message = Globalization.GetString("CodeRelationshipController.AddCodeRelationship.errorMessage", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString());
                throw;
            }

            return returnResult;
        }

        /// <summary>
        /// Validate CodeRelationship.
        /// </summary>
        /// <param name="objCodeRelationshipModel">objCodeRelationshipModel.</param>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <param name="message">message.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionstring">connectionstring.</param>
        /// <returns>true/false.</returns>
        public bool ValidateCodeRelationship(CodeRelationshipModel objCodeRelationshipModel, UserLogin objUserLogin,int[] ncciIdsParams, int[] stateIdsParams, ref string message)
        {
            bool hasMapping = false;
            _ = new Dictionary<string, object>();
            try
            {
                StringBuilder sbSQL = ValidateCodeRelationshipSql();

                int countcheck;
                Dictionary<string, object> dictParams;

                if (this.IsNCCIToast(objCodeRelationshipModel))
                {
                    hasMapping = this.ProcessPrimaryToSecondary(sbSQL, ncciIdsParams, stateIdsParams, objCodeRelationshipModel, ref message);
                }
                else if (!objCodeRelationshipModel.SecondaryToPrimary && objCodeRelationshipModel.NcciMapping.Equals("NCCTOST", StringComparison.InvariantCultureIgnoreCase))
                {
                    hasMapping = this.ProcessSecondaryToPrimary(sbSQL, ncciIdsParams, stateIdsParams, objCodeRelationshipModel, ref message);
                }
                else if (objCodeRelationshipModel.SecondaryToPrimary)
                {
                    this.ProcessSecondaryToPrimary(objCodeRelationshipModel, ref message, ref hasMapping, ncciIdsParams, stateIdsParams, sbSQL);
                }
                else
                {
                    for (int i = 0; i <= stateIdsParams.Length - 1; i++)
                    {
                        dictParams = new Dictionary<string, object>
                        {
                            { "CODE1", ncciIdsParams[0] },
                            { "CODE2", stateIdsParams[i] },
                            { "REL_TYPE_CODE", objCodeRelationshipModel.RelationshipTypeId },
                        };
                        countcheck = Convert.ToInt32(DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, sbSQL.ToString(), dictParams));

                        if (!countcheck.Equals(0))
                        {
                            hasMapping = true;
                            message = Globalization.GetString("CodeRelationshipController.ValidateCodeRelationship.errorMessage2", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString());
                            break;
                        }
                    }
                }
            }
            catch
            {
                message = Globalization.GetString("CodeRelationshipController.ValidateCodeRelationship.errorMessage3", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString());
                throw;
            }

            return hasMapping;
        }
        

        /// <summary>
        /// Validate Code Relationship.
        /// </summary>
        /// <returns>string value.</returns>
        private StringBuilder ValidateCodeRelationshipSql()
        {
            StringBuilder sbSQL = new StringBuilder();
            sbSQL.Append(" SELECT COUNT(*) AS COUNT_ROW FROM CODE_X_CODE WHERE CODE1 = ~CODE1~ AND CODE2 = ~CODE2~ AND REL_TYPE_CODE = ~REL_TYPE_CODE~ AND  DELETED_FLAG =0 ");
            return sbSQL;
        }

        /// <summary>
        ///  Add Code Relationship.
        /// </summary>
        /// <returns>string value.</returns>
        internal static string AddCodeRelationshipSql()
        {
            StringBuilder sbSQL = new StringBuilder();
            sbSQL.Append(" INSERT INTO CODE_X_CODE(ROW_ID,CODE1,CODE2,REL_TYPE_CODE,DELETED_FLAG,ADDED_BY_USER,UPDATED_BY_USER,DTTM_RCD_ADDED,DTTM_RCD_LAST_UPD,EFFECTIVE_DATE,EXPIRATION_DATE) ");
            sbSQL.Append(" VALUES (~ROW_ID~,~CODE1~,~CODE2~,~REL_TYPE_CODE~,~DELETED_FLAG~,~ADDED_BY_USER~, ");
            sbSQL.Append(" ~UPDATED_BY_USER~,~DTTM_RCD_ADDED~,~DTTM_RCD_LAST_UPD~,~EFFECTIVE_DATE~,~EXPIRATION_DATE~)");
            return sbSQL.ToString();
        }

        /// <summary>
        /// IsNCCIToast
        /// </summary>
        /// <param name="objCodeRelationshipModel">objCodeRelationshipModel.</param>
        /// <returns>true/flase.</returns>
        private bool IsNCCIToast(CodeRelationshipModel objCodeRelationshipModel)
        {
            return objCodeRelationshipModel.SecondaryToPrimary && objCodeRelationshipModel.NcciMapping.Equals("NCCTOST", StringComparison.InvariantCultureIgnoreCase);
        }

        /// <summary>
        /// ProcessSecondaryToPrimary
        /// </summary>
        /// <param name="sbSQL">sbSQL</param>
        /// <param name="ncciIdsParams">ncciIdsParams</param>
        /// <param name="stateIdsParams">stateIdsParams</param>
        /// <param name="objCodeRelationshipModel">objCodeRelationshipModel</param>
        /// <param name="message">message</param>
        /// <returns>true/false</returns>
        private bool ProcessSecondaryToPrimary(StringBuilder sbSQL, int[] ncciIdsParams, int[] stateIdsParams, CodeRelationshipModel objCodeRelationshipModel, ref string message)
        {
            DataTable dtable = new DataTable();
            bool hasMapping = false;
            int length = objCodeRelationshipModel.AllState && stateIdsParams.Length == 0 ? 0 : stateIdsParams.Length - 1;

            for (int i = 0; i <= length; i++)
            {
                Dictionary<string, object> dictParams = new Dictionary<string, object>
                        {
                            { "CODE1", ncciIdsParams[0] },
                        };
                object o = objCodeRelationshipModel.AllState && stateIdsParams.Length == 0 ? "0" : stateIdsParams[i].ToString();
                dictParams.Add("CODE2", o);

                dictParams.Add("REL_TYPE_CODE", objCodeRelationshipModel.RelationshipTypeId);
                string effectiveDate = objCodeRelationshipModel.EffectiveDate;
                string expireDate = objCodeRelationshipModel.ExpirationDate;
                sbSQL.Append(" AND (EFFECTIVE_DATE BETWEEN '");
                sbSQL.Append(effectiveDate);
                sbSQL.Append("' AND '");
                sbSQL.Append(expireDate);
                sbSQL.Append("' OR EXPIRATION_DATE BETWEEN '");
                sbSQL.Append(effectiveDate);
                sbSQL.Append("' AND '");
                sbSQL.Append(expireDate);
                sbSQL.Append("' OR ");
                sbSQL.Append("(EFFECTIVE_DATE > '");
                sbSQL.Append(effectiveDate);
                sbSQL.Append("' AND EXPIRATION_DATE <  '");
                sbSQL.Append(effectiveDate);
                sbSQL.Append("') OR ( EFFECTIVE_DATE < '");
                sbSQL.Append(expireDate);
                sbSQL.Append("' AND EXPIRATION_DATE > '");
                sbSQL.Append(expireDate);
                sbSQL.Append("' )) ");
                int countcheck = Convert.ToInt32(DbFactory.ExecuteScalar(this.objUserLogin.objRiskmasterDatabase.ConnectionString, sbSQL.ToString(), dictParams));
                if (!countcheck.Equals(0))
                {
                    hasMapping = true;
                    message = Globalization.GetString("CodeRelationshipController.ValidateCodeRelationship.errorMessage1", this.objUserLogin.ClientId, this.objUserLogin.objUser.NlsCode.ToString());
                    break;
                }

                if (!hasMapping)
                {
                    DbReader objRdrSel = DbFactory.ExecuteReader(this.objUserLogin.objRiskmasterDatabase.ConnectionString, ValidateNcciDatesSql("ALL"), dictParams);
                    dtable.Load(objRdrSel);
                    if (dtable.Rows.Count > 0)
                    {
                        string effStartDate = Conversion.ConvertObjToStr(dtable.Rows[0]["EFF_START_DATE"]);
                        string effEndDate = Conversion.ConvertObjToStr(dtable.Rows[0]["EFF_END_DATE"]);
                        string effStartDateUI = Conversion.GetUIDate(effStartDate, this.objUserLogin.objUser.NlsCode.ToString(), this.objUserLogin.ClientId, this.configKeys, this.connectionStrings);
                        string effEndDateUI = Conversion.GetUIDate(effEndDate, this.objUserLogin.objUser.NlsCode.ToString(), this.objUserLogin.ClientId, this.configKeys, this.connectionStrings);
                        return this.ValidateData(effStartDate, effEndDate, effStartDateUI, effEndDateUI, objCodeRelationshipModel, dtable, ref message);
                    }
                }
            }

            return hasMapping;
        }

        /// <summary>
        /// ProcessSecondaryToPrimary.
        /// </summary>
        /// <param name="objCodeRelationshipModel">objCodeRelationshipModel.</param>
        /// <param name="message">message.</param>
        /// <param name="hasMapping">hasMapping.</param>
        /// <param name="ncciIdsParams">ncciIdsParams.</param>
        /// <param name="stateIdsParams">stateIdsParams.</param>
        /// <param name="sbSQL">sbSQL.</param>
        private void ProcessSecondaryToPrimary(CodeRelationshipModel objCodeRelationshipModel, ref string message, ref bool hasMapping, int[] ncciIdsParams, int[] stateIdsParams, StringBuilder sbSQL)
        {
            for (int i = 0; i <= ncciIdsParams.Length - 1; i++)
            {
                Dictionary<string, object> dictParams = new Dictionary<string, object>
                        {
                            { "CODE1", ncciIdsParams[i] },
                            { "CODE2", stateIdsParams[0] },
                            { "REL_TYPE_CODE", objCodeRelationshipModel.RelationshipTypeId },
                        };

                if (!Convert.ToInt32(DbFactory.ExecuteScalar(this.objUserLogin.objRiskmasterDatabase.ConnectionString, sbSQL.ToString(), dictParams)).Equals(0))
                {
                    hasMapping = true;
                    message = Globalization.GetString("CodeRelationshipController.ValidateCodeRelationship.errorMessage2", this.objUserLogin.ClientId, this.objUserLogin.objUser.NlsCode.ToString());
                    break;
                }
            }
        }

        private bool ValidateData(string effStartDate, string effEndDate, string effStartDateUI, string effEndDateUI, CodeRelationshipModel objCodeRelationshipModel, DataTable dtable, ref string message)
        {
            string effectiveDate = objCodeRelationshipModel.EffectiveDate;
            string expireDate = objCodeRelationshipModel.ExpirationDate;
            bool hasMapping = false;
            if ((!string.IsNullOrEmpty(effStartDate) && !effStartDate.Equals("NULL")) && (!string.IsNullOrEmpty(effEndDate) && !effEndDate.Equals("NULL")) && (Convert.ToInt32(effStartDate) > Convert.ToInt32(effectiveDate) || Convert.ToInt32(expireDate) > Convert.ToInt32(effEndDate)))
            {
                hasMapping = true;
                message = Globalization.GetString("CodeRelationshipController.ValidateCodeRelationship.errorMessage4", this.objUserLogin.ClientId, this.objUserLogin.objUser.NlsCode.ToString());
                message = string.Format(message, effStartDateUI, effEndDateUI, Conversion.ConvertObjToStr(dtable.Rows[0]["CODE_DESC"]));
                return hasMapping;
            }
            else if (!string.IsNullOrEmpty(effStartDate) && !effStartDate.Equals("NULL") && (string.IsNullOrEmpty(effEndDate) || effEndDate.Equals("NULL")) && (Convert.ToInt32(effStartDate) > Convert.ToInt32(effectiveDate)))
            {
                hasMapping = true;
                message = Globalization.GetString("CodeRelationshipController.ValidateCodeRelationship.errorMessage5", this.objUserLogin.ClientId, this.objUserLogin.objUser.NlsCode.ToString());
                message = string.Format(message, effStartDateUI, Conversion.ConvertObjToStr(dtable.Rows[0]["CODE_DESC"]));
                return hasMapping;
            }
            else if ((!string.IsNullOrEmpty(effEndDate) && !effEndDate.Equals("NULL")) && (string.IsNullOrEmpty(effStartDate) || effStartDate.Equals("NULL")) && Convert.ToInt32(expireDate) > Convert.ToInt32(effEndDate))
            {
                hasMapping = true;
                message = Globalization.GetString("CodeRelationshipController.ValidateCodeRelationship.errorMessage6", this.objUserLogin.ClientId, this.objUserLogin.objUser.NlsCode.ToString());
                message = string.Format(message, effEndDateUI, Conversion.ConvertObjToStr(dtable.Rows[0]["CODE_DESC"]));
                return hasMapping;
            }

            return hasMapping;
        }

        /// <summary>
        /// Validate Ncci Dates Sql.
        /// </summary>
        /// <param name="mode">mode.</param>
        /// <returns>string value.</returns>
        internal static string ValidateNcciDatesSql(string mode)
        {
            string sbSQL;
            if (mode.Equals("COUNT", StringComparison.InvariantCultureIgnoreCase))
            {
                sbSQL = " SELECT COUNT(*) AS COUNT_ROW  FROM CODES WHERE CODE_ID = ~CODE1~ AND (EFF_START_DATE <= ~EFFECTIVE_DATE~ AND  EFF_END_DATE >= ~EXPIRATION_DATE~) ";
            }
            else
            {
                sbSQL = " SELECT CO.CODE_ID, CO.EFF_START_DATE, CO.EFF_END_DATE, CT.CODE_DESC FROM CODES CO INNER JOIN CODES_TEXT CT  ON CO.CODE_ID = CT.CODE_ID WHERE  CO.CODE_ID = ~CODE1~ ";
            }

            return sbSQL;
        }

        /// <summary>
        /// ProcessPrimaryToSecondary.
        /// </summary>
        /// <param name="sbSQL">sbSQL.</param>
        /// <param name="ncciIdsParams">ncciIdsParams.</param>
        /// <param name="stateIdsParams">stateIdsParams.</param>
        /// <param name="objCodeRelationshipModel">objCodeRelationshipModel.</param>
        /// <param name="message">message.</param>
        /// <returns>true/false.</returns>
        private bool ProcessPrimaryToSecondary(StringBuilder sbSQL, int[] ncciIdsParams, int[] stateIdsParams, CodeRelationshipModel objCodeRelationshipModel, ref string message)
        {
            DataTable dtable = new DataTable();
            bool hasMapping = false;
            for (int i = 0; i <= ncciIdsParams.Length - 1; i++)
            {
                Dictionary<string, object> dictParams = new Dictionary<string, object>
                        {
                            { "CODE1", ncciIdsParams[i] },
                            { "CODE2", stateIdsParams[0] },
                            { "REL_TYPE_CODE", objCodeRelationshipModel.RelationshipTypeId },
                        };
                sbSQL.Append(" AND (EFFECTIVE_DATE BETWEEN '");
                sbSQL.Append(objCodeRelationshipModel.EffectiveDate);
                sbSQL.Append("' AND '");
                sbSQL.Append(objCodeRelationshipModel.ExpirationDate);
                sbSQL.Append("' OR EXPIRATION_DATE BETWEEN '");
                sbSQL.Append(objCodeRelationshipModel.EffectiveDate);
                sbSQL.Append("' AND '");
                sbSQL.Append(objCodeRelationshipModel.ExpirationDate);
                sbSQL.Append("' OR ");
                sbSQL.Append("(EFFECTIVE_DATE > '");
                sbSQL.Append(objCodeRelationshipModel.EffectiveDate);
                sbSQL.Append("' AND EXPIRATION_DATE <  '");
                sbSQL.Append(objCodeRelationshipModel.ExpirationDate);
                sbSQL.Append("') OR ( EFFECTIVE_DATE < '");
                sbSQL.Append(objCodeRelationshipModel.EffectiveDate);
                sbSQL.Append("' AND EXPIRATION_DATE > '");
                sbSQL.Append(objCodeRelationshipModel.ExpirationDate);
                sbSQL.Append("' )) ");
                if (!Convert.ToInt32(DbFactory.ExecuteScalar(this.objUserLogin.objRiskmasterDatabase.ConnectionString, sbSQL.ToString(), dictParams)).Equals(0))
                {
                    hasMapping = true;
                    message = Globalization.GetString("CodeRelationshipController.ValidateCodeRelationship.errorMessage1", this.objUserLogin.ClientId, this.objUserLogin.objUser.NlsCode.ToString());
                    return hasMapping;
                }

                DbReader objRdrSel = DbFactory.ExecuteReader(this.objUserLogin.objRiskmasterDatabase.ConnectionString, ValidateNcciDatesSql("ALL"), dictParams);
                dtable.Load(objRdrSel);
                if (dtable.Rows.Count > 0)
                {
                    string effStartDate = Conversion.ConvertObjToStr(dtable.Rows[0]["EFF_START_DATE"]);
                    string effEndDate = Conversion.ConvertObjToStr(dtable.Rows[0]["EFF_END_DATE"]);
                    string effStartDateUI = Conversion.GetUIDate(effStartDate, this.objUserLogin.objUser.NlsCode.ToString(), this.objUserLogin.ClientId, this.configKeys, this.connectionStrings);
                    string effEndDateUI = Conversion.GetUIDate(effEndDate, this.objUserLogin.objUser.NlsCode.ToString(), this.objUserLogin.ClientId, this.configKeys, this.connectionStrings);
                    return this.ValidateData(effStartDate, effEndDate, effStartDateUI, effEndDateUI, objCodeRelationshipModel, dtable, ref message);
                }
            }

            return hasMapping;
        }

        /// <summary>
        /// ApplyPaging.
        /// </summary>
        /// <param name="pageSize">pageSize.</param>
        /// <param name="pageNumber">pageNumber.</param>
        /// <param name="recordCount">recordCount.</param>
        /// <param name="dtAllDBRecords">dtAllDBRecords.</param>
        /// <param name="startAt">startAt.</param>
        /// <param name="uppercount">uppercount.</param>
        /// <returns></returns>
        private int ApplyPaging(int pageSize, int pageNumber, out long recordCount, DataTable dtAllDBRecords, out long startAt, out long uppercount)
        {
            recordCount = dtAllDBRecords.Rows.Count;
            int pageStart = pageNumber - 1;
            pageNumber = pageStart + 1;
            long pageCount = (int)(recordCount / pageSize);
            float calPages = (float)recordCount / (float)pageSize;
            if ((float)pageCount < calPages)
            {
                pageCount++;
            }

            startAt = pageNumber == 1 ? 1 : ((pageNumber - 1) * pageSize) + 1;

            long counter = startAt + pageSize;
            _ = pageNumber != 1 ? 0 : recordCount;
            if (pageCount > 1)
            {
                uppercount = pageNumber == pageCount ? recordCount : counter - 1;
            }
            else
            {
                uppercount = recordCount;
            }

            return pageNumber;
        }

        /// <summary>
        /// Iterate DataRow
        /// </summary>
        /// <param name="allRec">allRec.</param>
        /// <param name="dtAllDBRecords">dtAllDBRecords.</param>
        /// <param name="allState">allState.</param>
        /// <param name="objRdr">objRdr.</param>
        /// <returns>Data row.</returns>
        private DataRow IterateDataRow(int allRec, DataTable dtAllDBRecords, string allState, DataRow objRdr)
        {
            DataRow newRow = dtAllDBRecords.NewRow();
            newRow["ROWNO"] = allRec + 1;
            newRow["ROW_ID"] = objRdr["ROW_ID"] == DBNull.Value ? 0 : Convert.ToInt32(objRdr["ROW_ID"]);
            newRow["REL_TYPE_CODE"] = objRdr["REL_TYPE_CODE"] == DBNull.Value ? 0 : Convert.ToInt32(objRdr["REL_TYPE_CODE"]);
            newRow["CODE1"] = objRdr["CODE1"] == DBNull.Value ? 0 : Convert.ToInt32(objRdr["CODE1"]);
            newRow["CODE2"] = objRdr["CODE2"] == DBNull.Value ? 0 : Convert.ToInt32(objRdr["CODE2"]);
            newRow["CODE_DESC"] = objRdr["CODE_DESC"] == DBNull.Value ? string.Empty : Conversion.ConvertObjToStr(objRdr["CODE_DESC"]);
            newRow["SHORTCODE1"] = objRdr["SHORTCODE1"] == DBNull.Value ? string.Empty : Conversion.ConvertObjToStr(objRdr["SHORTCODE1"]);
            newRow["SHORTCODE2"] = objRdr["SHORTCODE2"] == DBNull.Value ? string.Empty : Conversion.ConvertObjToStr(objRdr["SHORTCODE2"]);
            newRow["STATE_NAME"] = string.IsNullOrEmpty(Conversion.ConvertObjToStr(objRdr["STATE_NAME"])) ? allState : Conversion.ConvertObjToStr(objRdr["STATE_NAME"]);
            newRow["EFFECTIVE_DATE"] = objRdr["EFFECTIVE_DATE"] == DBNull.Value ? string.Empty : Conversion.ConvertObjToStr(objRdr["EFFECTIVE_DATE"]).Trim();
            newRow["EXPIRATION_DATE"] = objRdr["EXPIRATION_DATE"] == DBNull.Value ? string.Empty : Conversion.ConvertObjToStr(objRdr["EXPIRATION_DATE"]).Trim();
            return newRow;
        }

    }
}
