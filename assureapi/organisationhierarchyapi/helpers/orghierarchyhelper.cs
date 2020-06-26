// <copyright file="OrgHierarchyHelper.cs" company="DXC">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace OrganisationHierarchyAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.Model;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using OrganisationHierarchyAPI.Models;

    /// <summary>
    /// OrgHierarchy Helper class.
    /// </summary>
    public class OrgHierarchyHelper
    {
        /// <summary>
        /// The language code.
        /// </summary>
        private string sLanguageCode = string.Empty;

        /// <summary>
        /// No entity.
        /// </summary>
        private const string NO_ENTITY = "no entity";

        private bool IsBesEnabled = default(bool);

        /// <summary>
        /// User id.
        /// </summary>
        private long m_lUserId = 0;

        /// <summary>
        /// The object document.
        /// </summary>
        private XmlDocument m_objXDoc;

        /// <summary>
        /// Flag indicating error in processing.
        /// </summary>
        private bool m_bIsError = false;

        /// <summary>
        /// Database Type.
        /// </summary>
        private string m_sDBType = string.Empty;

        /// <summary>
        /// ClientId.
        /// </summary>
        int ClientId = default(int);

        /// <summary>
        /// Filter by Effective Date status.
        /// </summary>
        private string m_sFilter = string.Empty;

        private int clientId = 0;

        /// <summary>
        /// Row id
        /// </summary>
        private long m_lRowId = 0;

        /// <summary>
        /// Level of the Organization Hierarchy.
        /// </summary>
        private long m_lLevel = 0;

        /// <summary>
        /// Represents the connection string.
        /// </summary>
        private string m_sConnectionString = string.Empty;

        /// <summary>
        /// Table name.
        /// </summary>
        private string m_sTable = string.Empty;

        /// <summary>
        /// Event Date.
        /// </summary>
        private string m_sEventDate = string.Empty;

        /// <summary>
        /// Policy Date.
        /// </summary>
        private string m_sPolicyDate = string.Empty;

        /// <summary>
        /// Claim Date.
        /// </summary>
        private string m_sClaimDate = string.Empty;

        /// <summary>
        /// System Date.
        /// </summary>
        private string m_sSystemDate = string.Empty;

        /// <summary>
        /// Node category.
        /// </summary>
        private string m_sNodCat = string.Empty;

        /// <summary>
        /// sSQL Variable.
        /// </summary>
        private string sSQL = string.Empty;

        /// <summary>
        /// The claim.
        /// </summary>
        private const string CLAIM = "CLAIM";

        /// <summary>
        /// The event.
        /// </summary>
        private const string EVENT = "EVENT";

        /// <summary>
        /// The policy.
        /// </summary>
        private const string POLICY = "POLICY";

        /// <summary>
        /// Policy Enhanced.
        /// </summary>
        private const string POLICYENH = "POLICYENH";

        /// <summary>
        /// Client short name.
        /// </summary>
        private const string CLIENT = "C";

        /// <summary>
        /// Company short name.
        /// </summary>
        private const string COMPANY = "CO";

        /// <summary>
        /// Operation short name.
        /// </summary>
        private const string OPERATION = "O";

        /// <summary>
        /// Region short name.
        /// </summary>
        private const string REGION = "R";

        /// <summary>
        /// Location short name.
        /// </summary>
        private const string LOCATION = "L";

        /// <summary>
        /// Division short name.
        /// </summary>
        private const string DIVISION = "D";

        /// <summary>
        /// Facility short name.
        /// </summary>
        private const string FACILITY = "F";

        /// <summary>
        /// Department short name.
        /// </summary>
        private const string DEPARTMENT = "DT";

        /// <summary>
        /// All levels of Organization Hierarchy.
        /// </summary>
        private const string ALL = "A";

        /// <summary>
        /// Array of entity table id.
        /// </summary>
        string[] arrTableEntId = { "1005", "1006", "1007", "1008", "1009", "1010", "1011", "1012" };

        /// <summary>
        /// Connection object.
        /// </summary>
        DbConnection objConn = null;

        /// <summary>
        /// Command Object.
        /// </summary>
        DbCommand objCommand = null;

        /// <summary>
        /// Parameter object.
        /// </summary>
        DbParameter objParam = null;

        /// <summary>
        /// The SQL parameters.
        /// </summary>
        Dictionary<string, object> sqlParameters = new Dictionary<string, object>();

        /// <summary>
        /// Method to return Entity Table Id.
        /// </summary>
        /// <param name="sConnString">Connection String.</param>
        /// <param name="sSelectedLevel">Selected Level.</param>
        /// <returns>entity table id.</returns>
        private int GetEntityTableId(string sConnString, string sSelectedLevel)
        {
            try
            {
                this.sSQL = string.Format("SELECT ENTITY_TABLE_ID FROM ENTITY WHERE DELETED_FLAG=0 AND ENTITY_ID = '{0}'", sSelectedLevel);
                return Convert.ToInt32(DbFactory.ExecuteScalar(sConnString, this.sSQL));
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to update Entity.
        /// </summary>
        /// <param name="sConnString">Connection String.</param>
        /// <param name="sEntityId">Entity Id.</param>
        private void CreateEntity(string sConnString, string sEntityId)
        {
            try
            {
                this.sSQL = string.Format("UPDATE ENTITY SET ABBREVIATION = '{0}' WHERE ENTITY_ID = '{0}'", sEntityId);
                DbFactory.ExecuteNonQuery(sConnString, this.sSQL);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to get tree node.
        /// </summary>
        /// <param name="sConnString">Connection String.</param>
        /// <param name="sFilter">Filter.</param>
        /// <param name="sTableName">Table Name.</param>
        /// <param name="sqlParameters">SQL Parameters.</param>
        /// <param name="iClientId">Client Id.</param>
        /// <param name="sSystemDate">System Date.</param>
        /// <param name="sClaimDate">Claim Date.</param>
        /// <param name="sEventDate">Event Date.</param>
        /// <param name="sPolicyDate">Policy Date.</param>
        /// <returns></returns>
        private DataSet GetTreeNode(string sConnString, string sFilter, string sTableName, Dictionary<string, object> sqlParameters, int iClientId, string sSystemDate, string sClaimDate, string sEventDate, string sPolicyDate)
        {
            StringBuilder objBuildSQL = null;
            DataSet ds = null;
            try
            {
                objBuildSQL.Append(@"SELECT DISTINCT B.LAST_NAME,B.ABBREVIATION,B.ENTITY_ID FROM  ENTITY B WHERE B.PARENT_EID= ~p_lNode~ AND B.DELETED_FLAG=0 ");
                if (string.Compare(sFilter, "1", true) == 0)
                {
                    objBuildSQL.Append(this.GetTriggerSQL("B", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate));
                }

                objBuildSQL.Append(" ORDER BY B.LAST_NAME");
                ds = DbFactory.ExecuteDataSet(sConnString, objBuildSQL.ToString(), sqlParameters, iClientId);
                return ds;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to return user pref xml.
        /// </summary>
        /// <param name="sConnstring">Conn String.</param>
        /// <param name="userID">User Id Parameter.</param>
        /// <returns>returns string xml user preference.</returns>
        private string GetUserPrefXml(string sConnstring, long userID)
        {
            try
            {
                this.sSQL = "SELECT PREF_XML FROM USER_PREF_XML WHERE USER_ID=" + userID;
                return Convert.ToString(DbFactory.ExecuteScalar(sConnstring, this.sSQL));
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to delete user preference xml.
        /// </summary>
        /// <param name="sConnstring">Connection String.</param>
        /// <param name="lUserID">User ID.</param>
        private void DeleteUserPrefXML(string sConnstring, long lUserID)
        {
            try
            {
                this.sSQL = "DELETE FROM USER_PREF_XML WHERE USER_ID=" + lUserID;
                DbFactory.ExecuteNonQuery(sConnstring, this.sSQL);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to update user pref xml.
        /// </summary>
        /// <param name="sConnstring">Conn string.</param>
        /// <param name="lUserID">User id.</param>
        private void UpdateUserPrefXML(string sConnstring, long lUserID, string sXml)
        {
            try
            {
                using (this.objConn = DbFactory.GetDbConnection(sConnstring))
                {
                    this.objConn.Open();
                    using (this.objCommand = this.objConn.CreateCommand())
                    {
                        this.sSQL = "UPDATE USER_PREF_XML SET PREF_XML=~PXML~ WHERE USER_ID=" + lUserID;
                        this.objCommand.Parameters.Clear();
                        this.objParam = this.objCommand.CreateParameter();
                        this.objParam.Direction = ParameterDirection.Input;
                        this.objParam.Value = sXml;
                        this.objParam.ParameterName = "PXML";
                        this.objParam.SourceColumn = "PREF_XML";
                        this.objCommand.Parameters.Add(this.objParam);
                        this.objCommand.CommandText = this.sSQL;
                        this.objCommand.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to insert user pref xml.
        /// </summary>
        /// <param name="sConnstring">Conn string.</param>
        /// <param name="sXml">Xml.</param>
        /// <param name="lUserID">User ID.</param>
        private void InsertUserPrefXML(string sConnstring, string sXml, long lUserID)
        {
            try
            {
                using (this.objConn = DbFactory.GetDbConnection(sConnstring))
                {
                    this.objConn.Open();
                    using (this.objCommand = this.objConn.CreateCommand())
                    {
                        this.sSQL = "INSERT INTO USER_PREF_XML(USER_ID,PREF_XML) VALUES(" + lUserID + ", ~PXML~)";
                        this.objCommand.Parameters.Clear();
                        this.objParam = this.objCommand.CreateParameter();
                        this.objParam.Direction = ParameterDirection.Input;
                        this.objParam.Value = sXml;
                        this.objParam.ParameterName = "PXML";
                        this.objParam.SourceColumn = "PREF_XML";
                        this.objCommand.Parameters.Add(this.objParam);
                        this.objCommand.CommandText = this.sSQL;
                        this.objCommand.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to return the tree level wise data.
        /// </summary>
        /// <param name="sConnString">Connection string.</param>
        /// <param name="sNodCat">Nod Cat.</param>
        /// <param name="isBesEnabled">Is Bes Enabled Flag.</param>
        /// <param name="iUserId">User Id.</param>
        /// <param name="sTableName">Table Name.</param>
        /// <param name="sFilter">Filter.</param>
        /// <param name="sSystemDate">System Date.</param>
        /// <param name="sClaimDate">Claim Date.</param>
        /// <param name="sEventDate">Event Date.</param>
        /// <param name="sPolicyDate">Policy date.</param>
        /// <param name="iClientId">Client Id.</param>
        /// <param name="sqlParameters">Sql parameters.</param>
        /// <returns>datatset.</returns>
        private DataSet GetTreeLevelWiseData(string sConnString, string sNodCat, bool isBesEnabled, long iUserId, string sTableName, string sFilter, string sSystemDate, string sClaimDate, string sEventDate, string sPolicyDate, int iClientId, Dictionary<string, object> sqlParameters)
        {
            DataSet ds = null;
            string sBesQuery = string.Empty;
            try
            {
                int iLevel = 0;
                this.sSQL = "SELECT ENTITY_ID, LAST_NAME LastName, ABBREVIATION , PARENT_EID ,ENTITY_TABLE_ID , SYSTEM_TABLE_NAME" +
                    " FROM ENTITY JOIN GLOSSARY ON ENTITY.ENTITY_TABLE_ID = GLOSSARY.TABLE_ID" +
                    " WHERE ENTITY_ID<>0 AND ENTITY.DELETED_FLAG<>-1 AND ENTITY_TABLE_ID IN (";
                iLevel = GetLevel(sNodCat);
                for (int iCnt = 0; iCnt < iLevel; iCnt++)
                {
                    this.sSQL = this.sSQL + this.arrTableEntId[iCnt];
                    if (iCnt != iLevel - 1)
                    {
                        this.sSQL = this.sSQL + ",";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + ")";
                    }
                }

                if (isBesEnabled)
                {
                    string sCountEntityMap = string.Empty;
                    sBesQuery = "SELECT COUNT(ENTITY_ID) FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND GROUP_MAP.DELETED_FLAG = 0 AND ORG_SECURITY_USER.USER_ID= " + iUserId;
                    sCountEntityMap = Convert.ToString(DbFactory.ExecuteScalar(sConnString, sBesQuery));
                    if (Conversion.ConvertStrToInteger(sCountEntityMap) > 1)
                    {
                        this.sSQL = this.sSQL + " AND ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + iUserId + ")";
                    }
                }

                if (string.Compare(sFilter, "1", true) == 0)
                {
                    this.sSQL = this.sSQL + this.GetTriggerSQL(string.Empty, sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                }

                ds = DbFactory.ExecuteDataSet(sConnString, this.sSQL, sqlParameters, iClientId);
                return ds;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to return the tree level wise data.
        /// </summary>
        /// <param name="sConnString">Connection string.</param>
        /// <param name="isBesEnabled">Is Bes Enabled Flag.</param>
        /// <param name="iUserId">User Id.</param>
        /// <param name="sTableName">Table Name.</param>
        /// <param name="sFilter">Filter.</param>
        /// <param name="sSystemDate">System Date.</param>
        /// <param name="sClaimDate">Claim Date.</param>
        /// <param name="sEventDate">Event Date.</param>
        /// <param name="sPolicyDate">Policy date.</param>
        /// <param name="iClientId">Client Id.</param>
        /// <param name="sqlParameters">Sql parameters.</param>
        /// <returns>datatset</returns>
        private DataSet GetTreeLevelWiseDataCustom(int entityTableid, string sConnString, bool isBesEnabled, long iUserId, string sTableName, string sFilter, string sSystemDate, string sClaimDate, string sEventDate, string sPolicyDate, int iClientId, Dictionary<string, object> sqlParameters)
        {
            DataSet ds = null;
            string sBesQuery = string.Empty;

            try
            {
                this.sSQL = "SELECT ENTITY_ID, LAST_NAME LastName, ABBREVIATION , PARENT_EID ,ENTITY_TABLE_ID , SYSTEM_TABLE_NAME" +
                    " FROM ENTITY JOIN GLOSSARY ON ENTITY.ENTITY_TABLE_ID = GLOSSARY.TABLE_ID" +
                    " WHERE ENTITY_ID<>0 AND ENTITY.DELETED_FLAG<>-1 AND ENTITY_TABLE_ID between " + (entityTableid + 1) + " and 1012";

                if (isBesEnabled)
                {
                    string sCountEntityMap = string.Empty;
                    sBesQuery = "SELECT COUNT(ENTITY_ID) FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND GROUP_MAP.DELETED_FLAG = 0 AND ORG_SECURITY_USER.USER_ID= " + iUserId;
                    sCountEntityMap = Convert.ToString(DbFactory.ExecuteScalar(sConnString, sBesQuery));
                    if (Conversion.ConvertStrToInteger(sCountEntityMap) > 1)
                    {
                        this.sSQL = this.sSQL + " AND ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + iUserId + ")";
                    }
                }

                if (string.Compare(sFilter, "1", true) == 0)
                {
                    this.sSQL = this.sSQL + this.GetTriggerSQL(string.Empty, sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                }

                ds = DbFactory.ExecuteDataSet(sConnString, this.sSQL, sqlParameters, iClientId);
                return ds;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to Fetch Group Security.
        /// </summary>
        /// <param name="sConnStirng">Connection String.</param>
        /// <param name="iUserId">UserId.</param>
        /// <returns></returns>
        private string GetGroupSecurity(string sConnStirng, long iUserId)
        {
            try
            {
                this.sSQL = "SELECT GROUP_ENTITIES FROM ORG_SECURITY INNER JOIN GROUP_MAP ON ORG_SECURITY.GROUP_ID = GROUP_MAP.SUPER_GROUP_ID INNER JOIN ORG_SECURITY_USER ON GROUP_MAP.GROUP_ID = ORG_SECURITY_USER.GROUP_ID WHERE USER_ID = " + iUserId; ;
                return Convert.ToString(DbFactory.ExecuteScalar(sConnStirng, this.sSQL, this.sqlParameters));
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to fetch child nodes by parent id
        /// </summary>
        /// <param name="sConnString">Connection string</param>
        /// <param name="sFilter">Filter</param>
        /// <param name="sTableName">Table Name</param>
        /// <param name="isBesEnabled">Bes Enabled</param>
        /// <param name="bAdmin">Admin flag</param>
        /// <param name="iUserId">UserId</param>
        /// <param name="sTempConcinnateString">Temp Concatenate variable</param>
        /// <param name="sSystemDate">System date</param>
        /// <param name="sClaimDate">Claim Date</param>
        /// <param name="sEventDate">Event Date</param>
        /// <param name="sPolicyDate">Policy Date</param>
        /// <returns></returns>
        private DataTable GetChildNodesByParent(string sConnString, string sFilter, string sTableName, bool isBesEnabled, bool bAdmin, long iUserId, string sTempConcinnateString, string sSystemDate, string sClaimDate, string sEventDate, string sPolicyDate, Dictionary<string, object> sqlParameters)
        {
            DataTable childTable = null;

            try
            {
                this.sSQL = "SELECT DISTINCT B.ENTITY_TABLE_ID,B.LAST_NAME LastName,B.ABBREVIATION,ABBREVIATION " + sTempConcinnateString + " LAST_NAME DISPLAY,B.ENTITY_ID, PARENT_EID, ENTITY_TABLE_ID,'' SYSTEM_TABLE_NAME "
                                      + "FROM  ENTITY B WHERE B.PARENT_EID= ~p_iParentId~ "
                                      + " AND B.DELETED_FLAG=0";

                if (string.Compare(sFilter, "1", true) == 0)
                {
                    this.sSQL = this.sSQL + this.GetTriggerSQL("B", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                }

                if (isBesEnabled && !bAdmin)
                {
                    this.sSQL = this.sSQL + " AND B.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + iUserId + ")";
                }

                this.sSQL = this.sSQL + " ORDER BY B.ABBREVIATION";
                childTable = DbFactory.ExecuteDataSet(sConnString, this.sSQL, sqlParameters, 0).Tables[0];
                return childTable;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to return SQL for client level.
        /// </summary>
        /// <param name="p_lEntityId">entity id.</param>
        /// <param name="sOperator">Operator.</param>
        /// <param name="sSearch">Search.</param>
        /// <param name="bCaseInSens">Case Insensititve Flag.</param>
        /// <param name="p_sNodCat">Nod Category.</param>
        /// <param name="sCity">City.</param>
        /// <param name="lState">State.</param>
        /// <param name="sZip">Zip.</param>
        /// <param name="p_sTreeNode">Tree node.</param>
        /// <param name="p_lNode">Node.</param>
        /// <param name="bchkFilter">Chk filter.</param>
        /// <param name="isBesEnabled">Bes Enabled flag.</param>
        /// <param name="bAdmin">Admin flag.</param>
        /// <param name="m_iUserId">User id.</param>
        /// <param name="sTableName">table name.</param>
        /// <param name="sSystemDate">System date.</param>
        /// <param name="sClaimDate">Claim date.</param>
        /// <param name="sEventDate">Event Date.</param>
        /// <param name="sPolicyDate">Policy Date.</param>
        /// <returns>SQL for client.</returns>
        private string GetOrgClientLevelSQL(long p_lEntityId, string sOperator, string sSearch, bool bCaseInSens, string p_sNodCat, string sCity, long lState, string sZip, string p_sTreeNode, long p_lNode, bool bchkFilter, bool isBesEnabled, bool bAdmin, long m_iUserId, string sTableName, string sSystemDate, string sClaimDate, string sEventDate, string sPolicyDate)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB FROM ENTITY H WHERE H.ENTITY_TABLE_ID=1005 AND H.DELETED_FLAG=0 AND H.ENTITY_ID>0";

                if (p_lEntityId != 0)
                {
                    this.sSQL = this.sSQL + " AND H.ENTITY_ID = " + p_lEntityId;
                }

                if (string.Compare(sSearch, string.Empty, true) != 0)
                {
                    if (bCaseInSens == false)
                    {
                        this.sSQL = this.sSQL + " AND (H.ABBREVIATION " + sOperator + " '" + sSearch + "' OR H.LAST_NAME " + sOperator + " '" + sSearch + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(H.ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(H.LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(sCity, lState, sZip, p_sNodCat.ToUpper(), bCaseInSens);

                if (p_lNode != 0)
                {
                    this.sSQL = this.GetSqlForLevel(this.sSQL, p_sTreeNode, p_lNode);
                }

                if (bchkFilter)
                {
                    this.sSQL = this.AppendDateTriggerSql(this.sSQL, p_sNodCat, sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                }

                if (isBesEnabled && !bAdmin)
                {
                    this.sSQL = this.sSQL + " AND H.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + m_iUserId + ")";
                }

                this.sSQL = this.sSQL + " ORDER BY H.ENTITY_ID";
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return SQL for company level .
        /// </summary>
        /// <param name="p_lEntityId">entity id.</param>
        /// <param name="sOperator">Operator.</param>
        /// <param name="sSearch">Search.</param>
        /// <param name="bCaseInSens">Case Insensititve Flag.</param>
        /// <param name="p_sNodCat">Nod Category.</param>
        /// <param name="sCity">City.</param>
        /// <param name="lState">State.</param>
        /// <param name="sZip">Zip.</param>
        /// <param name="p_sTreeNode">Tree node.</param>
        /// <param name="p_lNode">Node.</param>
        /// <param name="bchkFilter">Chk filter.</param>
        /// <param name="IsBesEnabled">Bes Enabled flag.</param>
        /// <param name="bAdmin">Admin flag.</param>
        /// <param name="m_iUserId">User id.</param>
        /// <param name="sTableName">table name.</param>
        /// <param name="sSystemDate">System date.</param>
        /// <param name="sClaimDate">Claim date.</param>
        /// <param name="sEventDate">Event Date.</param>
        /// <param name="sPolicyDate">Policy Date.</param>
        /// <returns>SQL for company.</returns>
        private string GetOrgCompanyLevelSQL(long p_lEntityId, string sOperator, string sSearch, bool bCaseInSens, string p_sNodCat, string sCity, long lState, string sZip, string p_sTreeNode, long p_lNode, bool bchkFilter, bool IsBesEnabled, bool bAdmin, long m_iUserId, string sTableName, string sSystemDate, string sClaimDate, string sEventDate, string sPolicyDate)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT G.LAST_NAME CO_NAME,G.ENTITY_ID COID,G.ABBREVIATION CO_AB,H.LAST_NAME C_NAME," +
                                 "H.ENTITY_ID CID,H.ABBREVIATION C_AB FROM ENTITY G,ENTITY H WHERE G.ENTITY_TABLE_ID=1006 AND " +
                                 "G.PARENT_EID=H.ENTITY_ID AND G.ENTITY_ID>0 AND H.ENTITY_ID>0 AND " +
                                 "H.DELETED_FLAG=0 AND G.DELETED_FLAG=0";

                if (p_lEntityId != 0)
                {
                    this.sSQL = this.sSQL + " AND G.ENTITY_ID = " + p_lEntityId;
                }

                if (string.Compare(sSearch, string.Empty, true) != 0)
                {
                    if (bCaseInSens == false)
                    {
                        this.sSQL = this.sSQL + " AND (G.ABBREVIATION " + sOperator + " '" + sSearch + "' OR G.LAST_NAME " + sOperator + " '" + sSearch + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(G.ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(G.LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(sCity, lState, sZip, p_sNodCat.ToUpper(), bCaseInSens);

                if (p_lNode != 0)
                {
                    this.sSQL = this.GetSqlForLevel(this.sSQL, p_sTreeNode, p_lNode);
                }

                if (bchkFilter)
                {
                    this.sSQL = this.AppendDateTriggerSql(this.sSQL, p_sNodCat, sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                }

                if (IsBesEnabled && !bAdmin)
                {
                    this.sSQL = this.sSQL + " AND G.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + m_iUserId + ")";
                }

                this.sSQL = this.sSQL + " ORDER BY H.ENTITY_ID,G.ENTITY_ID";
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return SQL for Opeartion level .
        /// </summary>
        /// <param name="p_lEntityId">entity id.</param>
        /// <param name="sOperator">Operator.</param>
        /// <param name="sSearch">Search.</param>
        /// <param name="bCaseInSens">Case Insensititve Flag.</param>
        /// <param name="p_sNodCat">Nod Category.</param>
        /// <param name="sCity">City.</param>
        /// <param name="lState">State.</param>
        /// <param name="sZip">Zip.</param>
        /// <param name="p_sTreeNode">Tree node.</param>
        /// <param name="p_lNode">Node.</param>
        /// <param name="bchkFilter">Chk filter.</param>
        /// <param name="IsBesEnabled">Bes Enabled flag.</param>
        /// <param name="bAdmin">Admin flag.</param>
        /// <param name="m_iUserId">User id.</param>
        /// <param name="sTableName">table name.</param>
        /// <param name="sSystemDate">System date.</param>
        /// <param name="sClaimDate">Claim date.</param>
        /// <param name="sEventDate">Event Date.</param>
        /// <param name="sPolicyDate">Policy Date.</param>
        /// <returns>SQL for opeartion.</returns>
        private string GetOrgOpeartionLevelSQL(long p_lEntityId, string sOperator, string sSearch, bool bCaseInSens, string p_sNodCat, string sCity, long lState, string sZip, string p_sTreeNode, long p_lNode, bool bchkFilter, bool IsBesEnabled, bool bAdmin, long m_iUserId, string sTableName, string sSystemDate, string sClaimDate, string sEventDate, string sPolicyDate)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB,G.LAST_NAME CO_NAME," +
                                 "G.ENTITY_ID COID,G.ABBREVIATION CO_AB,H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB " +
                                 "FROM ENTITY F,ENTITY G,ENTITY H WHERE F.ENTITY_TABLE_ID=1007 AND F.PARENT_EID=G.ENTITY_ID AND " +
                                 "G.PARENT_EID=H.ENTITY_ID AND H.ENTITY_ID>0 AND G.ENTITY_ID>0 AND " +
                                 "F.ENTITY_ID>0 AND H.DELETED_FLAG=0 AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 ";

                if (p_lEntityId != 0)
                {
                    this.sSQL = this.sSQL + " AND F.ENTITY_ID = " + p_lEntityId;
                }

                if (string.Compare(sSearch, string.Empty, true) != 0)
                {
                    if (bCaseInSens == false)
                    {
                        this.sSQL = this.sSQL + " AND (F.ABBREVIATION " + sOperator + " '" + sSearch + "' OR F.LAST_NAME " + sOperator + " '" + sSearch + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(F.ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(F.LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(sCity, lState, sZip, p_sNodCat.ToUpper(), bCaseInSens);

                if (p_lNode != 0)
                {
                    this.sSQL = this.GetSqlForLevel(this.sSQL, p_sTreeNode, p_lNode);
                }

                if (bchkFilter)
                {
                    this.sSQL = this.AppendDateTriggerSql(this.sSQL, p_sNodCat, sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                }

                if (IsBesEnabled && !bAdmin)
                {
                    this.sSQL = this.sSQL + " AND F.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + m_iUserId + ")";
                }

                this.sSQL = this.sSQL + " ORDER BY H.ENTITY_ID,G.ENTITY_ID,F.ENTITY_ID";
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return SQL for Region level .
        /// </summary>
        /// <param name="p_lEntityId">entity id.</param>
        /// <param name="sOperator">Operator.</param>
        /// <param name="sSearch">Search.</param>
        /// <param name="bCaseInSens">Case Insensititve Flag.</param>
        /// <param name="p_sNodCat">Nod Category.</param>
        /// <param name="sCity">City.</param>
        /// <param name="lState">State.</param>
        /// <param name="sZip">Zip.</param>
        /// <param name="p_sTreeNode">Tree node.</param>
        /// <param name="p_lNode">Node.</param>
        /// <param name="bchkFilter">Chk filter.</param>
        /// <param name="IsBesEnabled">Bes Enabled flag.</param>
        /// <param name="bAdmin">Admin flag.</param>
        /// <param name="m_iUserId">User id.</param>
        /// <param name="sTableName">table name.</param>
        /// <param name="sSystemDate">System date.</param>
        /// <param name="sClaimDate">Claim date.</param>
        /// <param name="sEventDate">Event Date.</param>
        /// <param name="sPolicyDate">Policy Date.</param>
        /// <returns>SQL for region.</returns>
        private string GetOrgRegionLevelSQL(long p_lEntityId, string sOperator, string sSearch, bool bCaseInSens, string p_sNodCat, string sCity, long lState, string sZip, string p_sTreeNode, long p_lNode, bool bchkFilter, bool IsBesEnabled, bool bAdmin, long m_iUserId, string sTableName, string sSystemDate, string sClaimDate, string sEventDate, string sPolicyDate)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT E.LAST_NAME R_NAME,E.ENTITY_ID RID,E.ABBREVIATION R_AB," +
                                    "F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB, " +
                                    "G.LAST_NAME CO_NAME,G.ENTITY_ID COID,G.ABBREVIATION CO_AB, " +
                                    "H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB " +
                                    "FROM ENTITY E,ENTITY F,ENTITY G,ENTITY H " +
                                    "WHERE E.ENTITY_TABLE_ID=1008 AND E.PARENT_EID=F.ENTITY_ID  AND " +
                                    "F.PARENT_EID=G.ENTITY_ID  AND G.PARENT_EID=H.ENTITY_ID  AND " +
                                    "H.ENTITY_ID>0 AND G.ENTITY_ID>0 AND F.ENTITY_ID>0 " +
                                    "AND H.DELETED_FLAG=0 AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 " +
                                    "AND E.DELETED_FLAG=0 ";

                if (p_lEntityId != 0)
                {
                    this.sSQL = this.sSQL + " AND E.ENTITY_ID = " + p_lEntityId;
                }

                if (string.Compare(sSearch, string.Empty, true) != 0)
                {
                    if (bCaseInSens == false)
                    {
                        this.sSQL = this.sSQL + " AND (E.ABBREVIATION " + sOperator + " '" + sSearch + "' OR E.LAST_NAME " + sOperator + " '" + sSearch + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(E.ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(E.LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(sCity, lState, sZip, p_sNodCat.ToUpper(), bCaseInSens);

                if (p_lNode != 0)
                {
                    this.sSQL = this.GetSqlForLevel(this.sSQL, p_sTreeNode, p_lNode);
                }

                if (bchkFilter)
                {
                    this.sSQL = this.AppendDateTriggerSql(this.sSQL, p_sNodCat, sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                }

                if (IsBesEnabled && !bAdmin)
                {
                    this.sSQL = this.sSQL + " AND E.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + m_iUserId + ")";
                }

                this.sSQL = this.sSQL + " ORDER BY H.ENTITY_ID,G.ENTITY_ID,F.ENTITY_ID,E.ENTITY_ID";
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return SQL for division level.
        /// </summary>
        /// <param name="p_lEntityId">entity id.</param>
        /// <param name="sOperator">Operator.</param>
        /// <param name="sSearch">Search.</param>
        /// <param name="bCaseInSens">Case Insensititve Flag.</param>
        /// <param name="p_sNodCat">Nod Category.</param>
        /// <param name="sCity">City.</param>
        /// <param name="lState">State.</param>
        /// <param name="sZip">Zip.</param>
        /// <param name="p_sTreeNode">Tree node.</param>
        /// <param name="p_lNode">Node.</param>
        /// <param name="bchkFilter">Chk filter.</param>
        /// <param name="IsBesEnabled">Bes Enabled flag.</param>
        /// <param name="bAdmin">Admin flag.</param>
        /// <param name="m_iUserId">User id.</param>
        /// <param name="sTableName">table name.</param>
        /// <param name="sSystemDate">System date.</param>
        /// <param name="sClaimDate">Claim date.</param>
        /// <param name="sEventDate">Event Date.</param>
        /// <param name="sPolicyDate">Policy Date.</param>
        /// <returns>SQL for division.</returns>
        private string GetOrgDivisionLevelSQL(long p_lEntityId, string sOperator, string sSearch, bool bCaseInSens, string p_sNodCat, string sCity, long lState, string sZip, string p_sTreeNode, long p_lNode, bool bchkFilter, bool IsBesEnabled, bool bAdmin, long m_iUserId, string sTableName, string sSystemDate, string sClaimDate, string sEventDate, string sPolicyDate)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT D.LAST_NAME D_NAME,D.ENTITY_ID DID,D.ABBREVIATION D_AB,E.LAST_NAME R_NAME,E.ENTITY_ID RID, " +
                                  "E.ABBREVIATION R_AB,F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB,G.LAST_NAME CO_NAME,G.ENTITY_ID COID, " +
                                  "G.ABBREVIATION CO_AB,H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB " +
                                  "FROM ENTITY D,ENTITY E,ENTITY F,ENTITY G,ENTITY H WHERE " +
                                  "D.ENTITY_TABLE_ID=1009 AND D.PARENT_EID=E.ENTITY_ID AND E.PARENT_EID=F.ENTITY_ID AND " +
                                  "F.PARENT_EID=G.ENTITY_ID AND G.PARENT_EID=H.ENTITY_ID AND D.ENTITY_ID>0 AND " +
                                  "E.ENTITY_ID>0 AND F.ENTITY_ID>0 AND G.ENTITY_ID>0 AND H.ENTITY_ID>0 AND H.DELETED_FLAG=0 " +
                                  "AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 AND E.DELETED_FLAG=0 AND D.DELETED_FLAG=0 ";

                if (p_lEntityId != 0)
                {
                    this.sSQL = this.sSQL + " AND D.ENTITY_ID = " + p_lEntityId;
                }

                if (string.Compare(sSearch, string.Empty, true) != 0)
                {
                    if (bCaseInSens == false)
                    {
                        this.sSQL = this.sSQL + " AND (D.ABBREVIATION " + sOperator + " '" + sSearch + "' OR D.LAST_NAME " + sOperator + " '" + sSearch + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(D.ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(D.LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(sCity, lState, sZip, p_sNodCat.ToUpper(), bCaseInSens);

                if (p_lNode != 0)
                {
                    this.sSQL = this.GetSqlForLevel(this.sSQL, p_sTreeNode, p_lNode);
                }

                if (bchkFilter)
                {
                    this.sSQL = this.AppendDateTriggerSql(this.sSQL, p_sNodCat, sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                }

                if (IsBesEnabled && !bAdmin)
                {
                    this.sSQL = this.sSQL + " AND D.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + m_iUserId + ")";
                }

                this.sSQL = this.sSQL + " ORDER BY H.ENTITY_ID,G.ENTITY_ID,F.ENTITY_ID,E.ENTITY_ID,D.ENTITY_ID";
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return SQL for location level.
        /// </summary>
        /// <param name="p_lEntityId">entity id.</param>
        /// <param name="sOperator">Operator.</param>
        /// <param name="sSearch">Search.</param>
        /// <param name="bCaseInSens">Case Insensititve Flag.</param>
        /// <param name="p_sNodCat">Nod Category.</param>
        /// <param name="sCity">City.</param>
        /// <param name="lState">State.</param>
        /// <param name="sZip">Zip.</param>
        /// <param name="p_sTreeNode">Tree node.</param>
        /// <param name="p_lNode">Node.</param>
        /// <param name="bchkFilter">Chk filter.</param>
        /// <param name="IsBesEnabled">Bes Enabled flag.</param>
        /// <param name="bAdmin">Admin flag.</param>
        /// <param name="m_iUserId">User id.</param>
        /// <param name="sTableName">table name.</param>
        /// <param name="sSystemDate">System date.</param>
        /// <param name="sClaimDate">Claim date.</param>
        /// <param name="sEventDate">Event Date.</param>
        /// <param name="sPolicyDate">Policy Date.</param>
        /// <returns>SQL for location.</returns>
        private string GetOrgLocationLevelSQL(long p_lEntityId, string sOperator, string sSearch, bool bCaseInSens, string p_sNodCat, string sCity, long lState, string sZip, string p_sTreeNode, long p_lNode, bool bchkFilter, bool IsBesEnabled, bool bAdmin, long m_iUserId, string sTableName, string sSystemDate, string sClaimDate, string sEventDate, string sPolicyDate)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT C.LAST_NAME L_NAME,C.ENTITY_ID LID,C.ABBREVIATION L_AB,D.LAST_NAME D_NAME,D.ENTITY_ID DID,D.ABBREVIATION D_AB," +
                                "E.LAST_NAME R_NAME,E.ENTITY_ID RID,E.ABBREVIATION R_AB,F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB, G.LAST_NAME CO_NAME," +
                                "G.ENTITY_ID COID,G.ABBREVIATION CO_AB,H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB FROM ENTITY C,ENTITY D," +
                                "ENTITY E,ENTITY F,ENTITY G,ENTITY H WHERE C.ENTITY_TABLE_ID=1010 AND C.PARENT_EID=D.ENTITY_ID AND " +
                                "D.PARENT_EID=E.ENTITY_ID AND E.PARENT_EID=F.ENTITY_ID AND F.PARENT_EID=G.ENTITY_ID AND " +
                                "G.PARENT_EID=H.ENTITY_ID AND H.ENTITY_ID>0 AND G.ENTITY_ID>0 AND F.ENTITY_ID>0 AND " +
                                "E.ENTITY_ID>0 AND D.ENTITY_ID>0 AND C.ENTITY_ID>0 AND H.DELETED_FLAG=0 AND " +
                                "G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 AND E.DELETED_FLAG=0 AND D.DELETED_FLAG=0 AND C.DELETED_FLAG=0";

                if (p_lEntityId != 0)
                {
                    this.sSQL = this.sSQL + " AND C.ENTITY_ID = " + p_lEntityId;
                }

                if (string.Compare(sSearch, string.Empty, true) != 0)
                {
                    if (bCaseInSens == false)
                    {
                        this.sSQL = this.sSQL + " AND (C.ABBREVIATION " + sOperator + " '" + sSearch + "' OR C.LAST_NAME " + sOperator + " '" + sSearch + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(C.ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(C.LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(sCity, lState, sZip, p_sNodCat.ToUpper(), bCaseInSens);

                if (p_lNode != 0)
                {
                    this.sSQL = this.GetSqlForLevel(this.sSQL, p_sTreeNode, p_lNode);
                }

                if (bchkFilter)
                {
                    this.sSQL = this.AppendDateTriggerSql(this.sSQL, p_sNodCat, sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                }

                if (IsBesEnabled && !bAdmin)
                {
                    this.sSQL = this.sSQL + " AND C.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + m_iUserId + ")";
                }

                this.sSQL = this.sSQL + " ORDER BY H.ENTITY_ID,G.ENTITY_ID,F.ENTITY_ID,E.ENTITY_ID,D.ENTITY_ID,C.ENTITY_ID";
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return SQL for facility level.
        /// </summary>
        /// <param name="p_lEntityId">entity id.</param>
        /// <param name="sOperator">Operator.</param>
        /// <param name="sSearch">Search.</param>
        /// <param name="bCaseInSens">Case Insensititve Flag.</param>
        /// <param name="p_sNodCat">Nod Category.</param>
        /// <param name="sCity">City.</param>
        /// <param name="lState">State.</param>
        /// <param name="sZip">Zip.</param>
        /// <param name="p_sTreeNode">Tree node.</param>
        /// <param name="p_lNode">Node.</param>
        /// <param name="bchkFilter">Chk filter.</param>
        /// <param name="IsBesEnabled">Bes Enabled flag.</param>
        /// <param name="bAdmin">Admin flag.</param>
        /// <param name="m_iUserId">User id.</param>
        /// <param name="sTableName">table name.</param>
        /// <param name="sSystemDate">System date.</param>
        /// <param name="sClaimDate">Claim date.</param>
        /// <param name="sEventDate">Event Date.</param>
        /// <param name="sPolicyDate">Policy Date.</param>
        /// <returns>SQL for facility.</returns>
        private string GetOrgFacilityLevelSQL(long p_lEntityId, string sOperator, string sSearch, bool bCaseInSens, string p_sNodCat, string sCity, long lState, string sZip, string p_sTreeNode, long p_lNode, bool bchkFilter, bool IsBesEnabled, bool bAdmin, long m_iUserId, string sTableName, string sSystemDate, string sClaimDate, string sEventDate, string sPolicyDate)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT B.LAST_NAME F_NAME,B.ENTITY_ID FID,B.ABBREVIATION F_AB,C.LAST_NAME L_NAME,C.ENTITY_ID LID,C.ABBREVIATION C_AB," +
                               "D.LAST_NAME D_NAME,D.ENTITY_ID DID,D.ABBREVIATION D_AB,E.LAST_NAME R_NAME,E.ENTITY_ID RID,E.ABBREVIATION R_AB,F.LAST_NAME O_NAME," +
                               "F.ENTITY_ID OID,F.ABBREVIATION O_AB,G.LAST_NAME CO_NAME,G.ENTITY_ID COID,G.ABBREVIATION CO_AB,H.LAST_NAME C_NAME,H.ENTITY_ID CID," +
                               "H.ABBREVIATION L_AB FROM ENTITY B,ENTITY C,ENTITY D,ENTITY E,ENTITY F,ENTITY G,ENTITY H WHERE " +
                               "B.ENTITY_TABLE_ID=1011 AND B.PARENT_EID=C.ENTITY_ID AND C.PARENT_EID=D.ENTITY_ID AND D.PARENT_EID=E.ENTITY_ID AND " +
                               "E.PARENT_EID=F.ENTITY_ID AND F.PARENT_EID=G.ENTITY_ID AND G.PARENT_EID=H.ENTITY_ID AND H.ENTITY_ID>0 AND " +
                               "G.ENTITY_ID>0 AND F.ENTITY_ID>0 AND E.ENTITY_ID>0 AND D.ENTITY_ID>0 AND C.ENTITY_ID>0 AND B.ENTITY_ID>0 AND H.DELETED_FLAG=0" +
                               " AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 AND E.DELETED_FLAG=0 AND D.DELETED_FLAG=0 AND C.DELETED_FLAG=0 AND B.DELETED_FLAG=0";

                if (p_lEntityId != 0)
                {
                    this.sSQL = this.sSQL + " AND B.ENTITY_ID = " + p_lEntityId;
                }

                if (string.Compare(sSearch, string.Empty, true) != 0)
                {
                    if (bCaseInSens == false)
                    {
                        this.sSQL = this.sSQL + " AND (B.ABBREVIATION " + sOperator + " '" + sSearch + "' OR B.LAST_NAME " + sOperator + " '" + sSearch + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(B.ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(B.LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(sCity, lState, sZip, p_sNodCat.ToUpper(), bCaseInSens);

                if (p_lNode != 0)
                {
                    this.sSQL = this.GetSqlForLevel(this.sSQL, p_sTreeNode, p_lNode);
                }

                if (bchkFilter)
                {
                    this.sSQL = this.AppendDateTriggerSql(this.sSQL, p_sNodCat, sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                }

                if (IsBesEnabled && !bAdmin)
                {
                    this.sSQL = this.sSQL + " AND B.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + m_iUserId + ")";
                }

                this.sSQL = this.sSQL + " ORDER BY H.ENTITY_ID,G.ENTITY_ID,F.ENTITY_ID,E.ENTITY_ID,D.ENTITY_ID,C.ENTITY_ID,B.ENTITY_ID";
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return SQL for department level.
        /// </summary>
        /// <param name="p_lEntityId">entity id.</param>
        /// <param name="sOperator">Operator.</param>
        /// <param name="sSearch">Search.</param>
        /// <param name="bCaseInSens">Case Insensititve Flag.</param>
        /// <param name="p_sNodCat">Nod Category.</param>
        /// <param name="sCity">City.</param>
        /// <param name="lState">State.</param>
        /// <param name="sZip">Zip.</param>
        /// <param name="p_sTreeNode">Tree node.</param>
        /// <param name="p_lNode">Node.</param>
        /// <param name="bchkFilter">Chk filter.</param>
        /// <param name="IsBesEnabled">Bes Enabled flag.</param>
        /// <param name="bAdmin">Admin flag.</param>
        /// <param name="m_iUserId">User id.</param>
        /// <param name="sTableName">table name.</param>
        /// <param name="sSystemDate">System date.</param>
        /// <param name="sClaimDate">Claim date.</param>
        /// <param name="sEventDate">Event Date.</param>
        /// <param name="sPolicyDate">Policy Date.</param>
        /// <returns>SQL for department.</returns>
        private string GetOrgDepartmentLevelSQL(long p_lEntityId, string sOperator, string sSearch, bool bCaseInSens, string p_sNodCat, string sCity, long lState, string sZip, string p_sTreeNode, long p_lNode, bool bchkFilter, bool IsBesEnabled, bool bAdmin, long m_iUserId, string sTableName, string sSystemDate, string sClaimDate, string sEventDate, string sPolicyDate)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT B1.LAST_NAME DT_NAME,B1.ENTITY_ID DTID,B1.ABBREVIATION DT_AB,B.LAST_NAME F_NAME,B.ENTITY_ID FID,B.ABBREVIATION F_AB," +
                                "C.LAST_NAME L_NAME,C.ENTITY_ID LID,C.ABBREVIATION L_AB,D.LAST_NAME D_NAME,D.ENTITY_ID DID,D.ABBREVIATION D_AB,E.LAST_NAME R_NAME," +
                                "E.ENTITY_ID RID,E.ABBREVIATION R_AB,F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB,G.LAST_NAME CO_NAME,G.ENTITY_ID COID," +
                                "G.ABBREVIATION CO_AB,H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB FROM ENTITY B1,ENTITY B,ENTITY C," +
                                "ENTITY D,ENTITY E,ENTITY F,ENTITY G,ENTITY H WHERE B1.ENTITY_TABLE_ID=1012 AND B1.PARENT_EID=B.ENTITY_ID AND " +
                                "B.PARENT_EID= C.ENTITY_ID AND C.PARENT_EID=D.ENTITY_ID AND D.PARENT_EID=E.ENTITY_ID AND E.PARENT_EID=F.ENTITY_ID AND " +
                                "F.PARENT_EID= G.ENTITY_ID AND G.PARENT_EID=H.ENTITY_ID AND H.ENTITY_ID>0 AND G.ENTITY_ID>0 AND F.ENTITY_ID>0 AND E.ENTITY_ID>0 AND " +
                                "D.ENTITY_ID>0 AND C.ENTITY_ID>0 AND B.ENTITY_ID>0 AND B1.ENTITY_ID>0 AND  H.DELETED_FLAG=0 AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 " +
                                "AND E.DELETED_FLAG=0 AND D.DELETED_FLAG=0 AND C.DELETED_FLAG=0 AND B.DELETED_FLAG=0 AND B1.DELETED_FLAG=0";

                if (p_lEntityId != 0)
                {
                    this.sSQL = this.sSQL + " AND B1.ENTITY_ID = " + p_lEntityId;
                }

                if (string.Compare(sSearch, string.Empty, true) != 0)
                {
                    if (bCaseInSens == false)
                    {
                        this.sSQL = this.sSQL + " AND (B1.ABBREVIATION " + sOperator + " '" + sSearch + "' OR B1.LAST_NAME " + sOperator + " '" + sSearch + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(B1.ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(B1.LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(sCity, lState, sZip, p_sNodCat.ToUpper(), bCaseInSens);

                if (p_lNode != 0)
                {
                    this.sSQL = this.GetSqlForLevel(this.sSQL, p_sTreeNode, p_lNode);
                }

                if (bchkFilter)
                {
                    this.sSQL = this.AppendDateTriggerSql(this.sSQL, p_sNodCat, sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                }

                if (IsBesEnabled && !bAdmin)
                {
                    this.sSQL = this.sSQL + " AND B1.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + m_iUserId + ")";
                }

                this.sSQL = this.sSQL + " ORDER BY H.ENTITY_ID,G.ENTITY_ID,F.ENTITY_ID,E.ENTITY_ID,D.ENTITY_ID,C.ENTITY_ID,B.ENTITY_ID,B1.ENTITY_ID";
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return grid view sql
        /// </summary>
        /// <param name="p_lEntityId">Entity id</param>
        /// <param name="p_sRecordId">Record id</param>
        /// <param name="sOperator">Operator</param>
        /// <param name="sSearch">Search</param>
        /// <param name="bCaseInSens">Case Sensitive flag</param>
        /// <param name="isBesEnabled">Bes Enabled flag</param>
        /// <param name="bAdmin">Admin flag</param>
        /// <param name="p_sCity">City</param>
        /// <param name="p_lState">State</param>
        /// <param name="p_sZip">Zip</param>
        /// <param name="m_iUserId">User id</param>
        /// <returns>Returns grid view sql</returns>
        private string GetGridViewSQL(long p_lEntityId, long p_sRecordId, string sOperator, string sSearch, bool bCaseInSens, bool isBesEnabled, bool bAdmin, string p_sCity, long p_lState, string p_sZip, long m_iUserId)
        {
            int iLevel = 0;
            try
            {
                if (p_lEntityId != 0)
                {
                    if (string.Compare(sSearch, string.Empty, true) != 0)
                    {
                        if (!bCaseInSens)
                        {
                            if (p_lEntityId != 1012)
                            {
                                this.sSQL = "SELECT ENTITY_ID,ENTITY_TABLE_ID,ABBREVIATION,LAST_NAME,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE ENTITY_TABLE_ID=" + p_lEntityId + " AND DELETED_FLAG = 0  AND (ABBREVIATION " + sOperator + " '" + sSearch + "' OR LAST_NAME " + sOperator + " '" + sSearch + "')"; // ORDER BY ABBREVIATION";
                                if (p_sRecordId > 0)
                                {
                                    this.sSQL = this.sSQL + " AND ENTITY_ID = " + p_sRecordId;
                                }
                            }
                            else
                            {
                                this.sSQL = "SELECT A.*,B.ENTITY_TABLE_ID,B.ABBREVIATION,B.LAST_NAME,B.ENTITY_ID,B.ADDR1,B.ADDR2,B.CITY,B.STATE_ID,B.COUNTRY_CODE,B.ZIP_CODE,B.DELETED_FLAG, B.EFFECTIVE_DATE, B.EXPIRATION_DATE, B.ADDED_BY_USER, B.UPDATED_BY_USER, B.DTTM_RCD_ADDED, B.DTTM_RCD_LAST_UPD FROM ORG_HIERARCHY A INNER JOIN ENTITY B ON A.DEPARTMENT_EID = B.ENTITY_ID WHERE B.ENTITY_TABLE_ID=" + p_lEntityId + " AND B.DELETED_FLAG = 0  AND (B.ABBREVIATION " + sOperator + " '" + sSearch + "' OR B.LAST_NAME " + sOperator + " '" + sSearch + "')"; // ORDER BY B.ABBREVIATION";

                                if (p_sRecordId > 0)
                                {
                                    this.sSQL = this.sSQL + " AND ENTITY_ID = " + p_sRecordId;
                                }
                            }
                        }
                        else
                        {
                            if (p_lEntityId != 1012)
                            {
                                this.sSQL = "SELECT ENTITY_ID,ENTITY_TABLE_ID,ABBREVIATION,LAST_NAME,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE ENTITY_TABLE_ID=" + p_lEntityId + " AND DELETED_FLAG = 0  AND (UPPER(ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";// ORDER BY ABBREVIATION";
                                if (p_sRecordId > 0)
                                {
                                    this.sSQL = this.sSQL + " AND ENTITY_ID = " + p_sRecordId;
                                }
                            }
                            else
                            {
                                this.sSQL = "SELECT A.*,B.ENTITY_TABLE_ID,B.ABBREVIATION,B.LAST_NAME,B.ENTITY_ID,B.ADDR1,B.ADDR2,B.CITY,B.STATE_ID,B.COUNTRY_CODE,B.ZIP_CODE,B.DELETED_FLAG, B.EFFECTIVE_DATE, B.EXPIRATION_DATE, B.ADDED_BY_USER, B.UPDATED_BY_USER, B.DTTM_RCD_ADDED, B.DTTM_RCD_LAST_UPD FROM ORG_HIERARCHY A INNER JOIN ENTITY B ON A.DEPARTMENT_EID = B.ENTITY_ID WHERE B.ENTITY_TABLE_ID=" + p_lEntityId + " AND B.DELETED_FLAG = 0  AND (UPPER(B.ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(B.LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";// ORDER BY B.ABBREVIATION";
                                if (p_sRecordId > 0)
                                {
                                    this.sSQL = this.sSQL + " AND ENTITY_ID = " + p_sRecordId;
                                }
                            }
                        }
                    }
                    else
                    {
                        if (p_lEntityId != 1012)
                        {
                            switch (p_lEntityId)
                            {
                                case 1005:
                                    this.sSQL = "SELECT ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE ENTITY_TABLE_ID=" + p_lEntityId + " AND DELETED_FLAG = 0 ";
                                    break;
                                case 1006:
                                    this.sSQL = "SELECT ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG=0" + "AND ENTITY_TABLE_ID IN (";
                                    iLevel = GetListLevel(p_lEntityId);
                                    for (int iCnt = 0; iCnt < iLevel; iCnt++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[iCnt];
                                        if (iCnt != iLevel - 1)
                                        {
                                            this.sSQL = this.sSQL + ",";
                                        }
                                        else
                                        {
                                            this.sSQL = this.sSQL + ")) T ";
                                        }
                                    }

                                    this.sSQL = this.sSQL + "WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (";
                                    iLevel = GetListLevel(p_lEntityId);
                                    for (int iCnt = 0; iCnt < iLevel; iCnt++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[iCnt];
                                        if (iCnt != iLevel - 1)
                                        {
                                            this.sSQL = this.sSQL + ",";
                                        }
                                        else
                                        {
                                            this.sSQL = this.sSQL + "))";
                                        }
                                    }

                                    break;
                                case 1007:
                                    this.sSQL = "SELECT ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 " + "AND ENTITY_TABLE_ID IN (";
                                    iLevel = GetListLevel(p_lEntityId);
                                    for (int iCnt = 0; iCnt < iLevel; iCnt++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[iCnt];
                                        if (iCnt != iLevel - 1)
                                        {
                                            this.sSQL = this.sSQL + ",";
                                        }
                                        else
                                        {
                                            this.sSQL = this.sSQL + ")) T ";
                                        }
                                    }

                                    this.sSQL = this.sSQL + "WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (";
                                    iLevel = GetListLevel(p_lEntityId);
                                    for (int iCnt = 0; iCnt < iLevel; iCnt++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[iCnt];
                                        if (iCnt != iLevel - 1)
                                        {
                                            this.sSQL = this.sSQL + ",";
                                        }
                                        else
                                        {
                                            this.sSQL = this.sSQL + "))) T1 ";
                                        }
                                    }
                                    this.sSQL = this.sSQL + "WHERE T1.PARENT_EID IN (SELECT  ENTITY_ID FROM (SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE ENTITY_TABLE_ID IN (1005,1006)AND DELETED_FLAG = 0 ) t where t.PARENT_EID in (SELECT ENTITY_ID FROM ENTITY WHERE ENTITY_TABLE_ID IN (1005,1006) AND DELETED_FLAG = 0 ))";
                                    break;
                                case 1008:
                                    this.sSQL = "SELECT ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 " + "AND ENTITY_TABLE_ID IN (";
                                    iLevel = GetListLevel(p_lEntityId);
                                    for (int iCnt = 0; iCnt < iLevel; iCnt++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[iCnt];
                                        if (iCnt != iLevel - 1)
                                            this.sSQL = this.sSQL + ",";
                                        else
                                            this.sSQL = this.sSQL + ")) T ";
                                    }

                                    this.sSQL = this.sSQL + "WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (";
                                    iLevel = GetListLevel(p_lEntityId);
                                    for (int iCnt = 0; iCnt < iLevel; iCnt++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[iCnt];
                                        if (iCnt != iLevel - 1)
                                        {
                                            this.sSQL = this.sSQL + ",";
                                        }
                                        else
                                        {
                                            this.sSQL = this.sSQL + "))) T1 ";
                                        }
                                    }

                                    this.sSQL = this.sSQL + "WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM ( SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007) )  T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007))) T1  WHERE T1.PARENT_EID IN  (SELECT  ENTITY_ID FROM  (SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY  WHERE ENTITY_TABLE_ID IN (1005,1006)AND DELETED_FLAG = 0 ) t where t.PARENT_EID in  (SELECT ENTITY_ID FROM ENTITY WHERE ENTITY_TABLE_ID IN (1005,1006) AND DELETED_FLAG = 0 )))";
                                    break;
                                case 1009:
                                    this.sSQL = "SELECT ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 " + "AND ENTITY_TABLE_ID IN (";
                                    iLevel = GetListLevel(p_lEntityId);
                                    for (int iCnt = 0; iCnt < iLevel; iCnt++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[iCnt];
                                        if (iCnt != iLevel - 1)
                                        {
                                            this.sSQL = this.sSQL + ",";
                                        }
                                        else
                                        {
                                            this.sSQL = this.sSQL + ")) T ";
                                        }
                                    }

                                    this.sSQL = this.sSQL + "WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (";
                                    iLevel = GetListLevel(p_lEntityId);
                                    for (int iCnt = 0; iCnt < iLevel; iCnt++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[iCnt];
                                        if (iCnt != iLevel - 1)
                                            this.sSQL = this.sSQL + ",";
                                        else
                                            this.sSQL = this.sSQL + "))) T1 ";
                                    }

                                    this.sSQL = this.sSQL + "WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM ( SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007) )  T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007))) T1  WHERE T1.PARENT_EID IN  (SELECT  ENTITY_ID FROM  (SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY  WHERE ENTITY_TABLE_ID IN (1005,1006)AND DELETED_FLAG = 0 ) t where t.PARENT_EID in  (SELECT ENTITY_ID FROM ENTITY WHERE ENTITY_TABLE_ID IN (1005,1006) AND DELETED_FLAG = 0 ))))";
                                    break;
                                case 1010:
                                    this.sSQL = "SELECT ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 " + "AND ENTITY_TABLE_ID IN (";
                                    iLevel = GetListLevel(p_lEntityId);
                                    for (int iCnt = 0; iCnt < iLevel; iCnt++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[iCnt];
                                        if (iCnt != iLevel - 1)
                                        {
                                            this.sSQL = this.sSQL + ",";
                                        }
                                        else
                                        {
                                            this.sSQL = this.sSQL + ")) T ";
                                        }
                                    }

                                    this.sSQL = this.sSQL + "WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (";
                                    iLevel = GetListLevel(p_lEntityId);
                                    for (int iCnt = 0; iCnt < iLevel; iCnt++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[iCnt];
                                        if (iCnt != iLevel - 1)
                                        {
                                            this.sSQL = this.sSQL + ",";
                                        }
                                        else
                                        {
                                            this.sSQL = this.sSQL + "))) T1 ";
                                        }
                                    }

                                    this.sSQL = this.sSQL + "WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM ( SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007) )  T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007))) T1  WHERE T1.PARENT_EID IN  (SELECT  ENTITY_ID FROM  (SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY  WHERE ENTITY_TABLE_ID IN (1005,1006)AND DELETED_FLAG = 0 ) t where t.PARENT_EID in  (SELECT ENTITY_ID FROM ENTITY WHERE ENTITY_TABLE_ID IN (1005,1006) AND DELETED_FLAG = 0 )))))";
                                    break;
                                case 1011:
                                    this.sSQL = "SELECT ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 " + "AND ENTITY_TABLE_ID IN (";
                                    iLevel = GetListLevel(p_lEntityId);
                                    for (int iCnt = 0; iCnt < iLevel; iCnt++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[iCnt];
                                        if (iCnt != iLevel - 1)
                                        {
                                            this.sSQL = this.sSQL + ",";
                                        }
                                        else
                                        {
                                            this.sSQL = this.sSQL + ")) T ";
                                        }
                                    }

                                    this.sSQL = this.sSQL + "WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (";
                                    iLevel = GetListLevel(p_lEntityId);
                                    for (int iCnt = 0; iCnt < iLevel; iCnt++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[iCnt];
                                        if (iCnt != iLevel - 1)
                                        {
                                            this.sSQL = this.sSQL + ",";
                                        }
                                        else
                                        {
                                            this.sSQL = this.sSQL + "))) T1 ";
                                        }
                                    }

                                    this.sSQL = this.sSQL + "WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009,1010)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009,1010))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM ( SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007) )  T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007))) T1  WHERE T1.PARENT_EID IN  (SELECT  ENTITY_ID FROM  (SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY  WHERE ENTITY_TABLE_ID IN (1005,1006)AND DELETED_FLAG = 0 ) t where t.PARENT_EID in  (SELECT ENTITY_ID FROM ENTITY WHERE ENTITY_TABLE_ID IN (1005,1006) AND DELETED_FLAG = 0 ))))))";
                                    break;
                                default:
                                    this.sSQL = "SELECT ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE ENTITY_TABLE_ID=" + p_lEntityId + " AND DELETED_FLAG = 0 ";
                                    break;
                            }// end switch case
                            if (p_sRecordId > 0)
                            {
                                this.sSQL = this.sSQL + " AND ENTITY_ID = " + p_sRecordId;
                            }
                        }
                        else
                        {
                            if (p_sRecordId > 0)
                            {
                                this.sSQL = "SELECT A.*,B.ABBREVIATION,B.LAST_NAME,B.ENTITY_ID,B.ENTITY_TABLE_ID,B.ADDR1,B.ADDR2,B.CITY,B.STATE_ID,B.COUNTRY_CODE,B.ZIP_CODE,B.DELETED_FLAG, B.EFFECTIVE_DATE, B.EXPIRATION_DATE, B.ADDED_BY_USER, B.UPDATED_BY_USER, B.DTTM_RCD_ADDED, B.DTTM_RCD_LAST_UPD FROM ORG_HIERARCHY A INNER JOIN ENTITY B ON A.DEPARTMENT_EID = B.ENTITY_ID WHERE B.ENTITY_TABLE_ID=" + p_lEntityId + " AND (B.DELETED_FLAG = 0 OR B.DELETED_FLAG IS NULL)"; //ORDER BY B.ABBREVIATION";RMA-26345
                                this.sSQL = this.sSQL + "AND DEPARTMENT_EID=" + p_sRecordId;
                            }
                            else
                            {
                                this.sSQL = "SELECT ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 " + "AND ENTITY_TABLE_ID IN (";
                                iLevel = GetListLevel(p_lEntityId);
                                for (int iCnt = 0; iCnt < iLevel; iCnt++)
                                {
                                    this.sSQL = this.sSQL + this.arrTableEntId[iCnt];
                                    if (iCnt != iLevel - 1)
                                    {
                                        this.sSQL = this.sSQL + ",";
                                    }
                                    else
                                    {
                                        this.sSQL = this.sSQL + ")) T ";
                                    }
                                }

                                this.sSQL = this.sSQL + "WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (";
                                iLevel = GetListLevel(p_lEntityId);
                                for (int iCnt = 0; iCnt < iLevel; iCnt++)
                                {
                                    this.sSQL = this.sSQL + this.arrTableEntId[iCnt];
                                    if (iCnt != iLevel - 1)
                                        this.sSQL = this.sSQL + ",";
                                    else
                                        this.sSQL = this.sSQL + "))) T1 ";
                                }

                                this.sSQL = this.sSQL + "WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009,1010,1011)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009,1010,1011))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009,1010)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009,1010))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM ( SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007) )  T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007))) T1  WHERE T1.PARENT_EID IN  (SELECT  ENTITY_ID FROM  (SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY  WHERE ENTITY_TABLE_ID IN (1005,1006)AND DELETED_FLAG = 0 ) t where t.PARENT_EID in  (SELECT ENTITY_ID FROM ENTITY WHERE ENTITY_TABLE_ID IN (1005,1006) AND DELETED_FLAG = 0 )))))))";
                            }
                        }
                    }
                }
                // If user has selected "ALL" option
                else
                {
                    {
                        if (!bCaseInSens)
                        {
                            this.sSQL = "SELECT A.*,B.ABBREVIATION,B.LAST_NAME,B.ENTITY_ID,B.ENTITY_TABLE_ID,B.ADDR1,B.ADDR2,B.CITY,B.STATE_ID,B.COUNTRY_CODE,B.ZIP_CODE,B.DELETED_FLAG, B.EFFECTIVE_DATE, B.EXPIRATION_DATE, B.ADDED_BY_USER, B.UPDATED_BY_USER, B.DTTM_RCD_ADDED, B.DTTM_RCD_LAST_UPD FROM ORG_HIERARCHY A INNER JOIN ENTITY B ON A.DEPARTMENT_EID = B.ENTITY_ID WHERE B.ENTITY_TABLE_ID=1012 AND (B.DELETED_FLAG = 0 OR B.DELETED_FLAG IS NULL) AND (B.ABBREVIATION " + sOperator + " '" + sSearch + "' OR B.LAST_NAME " + sOperator + " '" + sSearch + "')";
                        }
                        else
                        {
                            this.sSQL = "SELECT A.*,B.ABBREVIATION,B.LAST_NAME,B.ENTITY_ID,B.ENTITY_TABLE_ID,B.ADDR1,B.ADDR2,B.CITY,B.STATE_ID,B.COUNTRY_CODE,B.ZIP_CODE,B.DELETED_FLAG, B.EFFECTIVE_DATE, B.EXPIRATION_DATE, B.ADDED_BY_USER, B.UPDATED_BY_USER, B.DTTM_RCD_ADDED, B.DTTM_RCD_LAST_UPD FROM ORG_HIERARCHY A INNER JOIN ENTITY B ON A.DEPARTMENT_EID = B.ENTITY_ID WHERE B.ENTITY_TABLE_ID=1012 AND (B.DELETED_FLAG = 0 OR B.DELETED_FLAG IS NULL) AND (UPPER(B.ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(B.LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";
                        }
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(p_sCity, p_lState, p_sZip, "GRID_VIEW", bCaseInSens);
                if (this.sSQL.Contains("B.ABBREVIATION"))
                {
                    if (isBesEnabled && !bAdmin)
                    {
                        this.sSQL = this.sSQL + " AND B.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + m_iUserId + ")";
                    }
                }
                else
                {
                    if (isBesEnabled && !bAdmin)
                    {
                        this.sSQL = this.sSQL + " AND ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + m_iUserId + ")";
                    }
                }
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return client level sql for grid view.
        /// </summary>
        /// <param name="p_lEntityId">Entity id.</param>
        /// <param name="sOperator">Operator.</param>
        /// <param name="sNodeCat">Nod category.</param>
        /// <param name="sSearch">Search text.</param>
        /// <param name="p_sCity">City.</param>
        /// <param name="p_lState">State.</param>
        /// <param name="p_sZip">Zip Code.</param>
        /// <param name="bCaseInSens">Case Sensitive flag.</param>
        /// <param name="IsBesEnabled">Bes Enabled flag.</param>
        /// <param name="bAdmin">Admin flag.</param>
        /// <param name="m_iUserId">Userid.</param>
        /// <returns>sql for client level for grid view.</returns>
        private string GetGridViewClientSQL(long p_lEntityId, string sOperator, string sNodeCat, string sSearch, string p_sCity, long p_lState, string p_sZip, bool bCaseInSens, bool IsBesEnabled, bool bAdmin, long m_iUserId)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB,H.ENTITY_TABLE_ID C_ETBL,H.ADDR1 C_ADDR1,H.ADDR2 C_ADDR2,H.CITY C_CITY,H.STATE_ID C_STATE,H.COUNTRY_CODE C_COUNTRY,H.ZIP_CODE C_ZIP,H.DELETED_FLAG C_ACTIVE FROM ENTITY H WHERE H.ENTITY_TABLE_ID=1005 AND H.DELETED_FLAG=0 AND H.ENTITY_ID>0";

                if (p_lEntityId != 0)
                {
                    this.sSQL = this.sSQL + " AND H.ENTITY_ID = " + p_lEntityId;
                }

                if (string.Compare(sSearch, string.Empty, true) != 0)
                {
                    if (bCaseInSens == false)
                    {
                        this.sSQL = this.sSQL + " AND (H.ABBREVIATION " + sOperator + " '" + sSearch + "' OR H.LAST_NAME " + sOperator + " '" + sSearch + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(H.ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(H.LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(p_sCity, p_lState, p_sZip, sNodeCat.ToUpper(), bCaseInSens);

                if (IsBesEnabled && !bAdmin)
                {
                    this.sSQL = this.sSQL + " AND H.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + m_iUserId + ")";
                }
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return company level sql for grid view.
        /// </summary>
        /// <param name="p_lEntityId">Entity id.</param>
        /// <param name="sOperator">Operator.</param>
        /// <param name="sNodeCat">Nod category.</param>
        /// <param name="sSearch">Search text.</param>
        /// <param name="p_sCity">City.</param>
        /// <param name="p_lState">State.</param>
        /// <param name="p_sZip">Zip Code.</param>
        /// <param name="bCaseInSens">Case Sensitive flag.</param>
        /// <param name="IsBesEnabled">Bes Enabled flag.</param>
        /// <param name="bAdmin">Admin flag.</param>
        /// <param name="m_iUserId">Userid.</param>
        /// <returns>sql for company level for grid view.</returns>
        private string GetGridViewCompanySQL(long p_lEntityId, string sOperator, string sNodeCat, string sSearch, string p_sCity, long p_lState, string p_sZip, bool bCaseInSens, bool IsBesEnabled, bool bAdmin, long m_iUserId)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT G.LAST_NAME CO_NAME,G.ENTITY_ID COID,G.ABBREVIATION CO_AB,G.ENTITY_TABLE_ID CO_ETBL,G.ADDR1 CO_ADDR1,G.ADDR2 CO_ADDR2,G.CITY CO_CITY,G.STATE_ID CO_STATE,G.COUNTRY_CODE CO_COUNTRY,G.ZIP_CODE CO_ZIP,G.DELETED_FLAG CO_ACTIVE,H.LAST_NAME C_NAME," +
                                "H.ENTITY_ID CID,H.ABBREVIATION C_AB,H.ENTITY_TABLE_ID C_ETBL,H.ADDR1 C_ADDR1,H.ADDR2 C_ADDR2,H.CITY C_CITY,H.STATE_ID C_STATE,H.COUNTRY_CODE C_COUNTRY,H.ZIP_CODE C_ZIP,H.DELETED_FLAG C_ACTIVE FROM ENTITY G,ENTITY H WHERE G.ENTITY_TABLE_ID=1006 AND " +
                                "G.PARENT_EID=H.ENTITY_ID AND G.ENTITY_ID>0 AND H.ENTITY_ID>0 AND " +
                                "H.DELETED_FLAG=0 AND G.DELETED_FLAG=0";

                if (p_lEntityId != 0)
                {
                    this.sSQL = this.sSQL + " AND G.ENTITY_ID = " + p_lEntityId;
                }

                if (string.Compare(sSearch, string.Empty, true) != 0)
                {
                    if (bCaseInSens == false)
                    {
                        this.sSQL = this.sSQL + " AND (G.ABBREVIATION " + sOperator + " '" + sSearch + "' OR G.LAST_NAME " + sOperator + " '" + sSearch + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(G.ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(G.LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(p_sCity, p_lState, p_sZip, sNodeCat.ToUpper(), bCaseInSens);

                if (IsBesEnabled && !bAdmin)
                {
                    this.sSQL = this.sSQL + " AND G.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + m_iUserId + ")";
                }
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return operation level sql for grid view.
        /// </summary>
        /// <param name="p_lEntityId">Entity id.</param>
        /// <param name="sOperator">Operator.</param>
        /// <param name="sNodeCat">Nod category.</param>
        /// <param name="sSearch">Search text.</param>
        /// <param name="p_sCity">City.</param>
        /// <param name="p_lState">State.</param>
        /// <param name="p_sZip">Zip Code.</param>
        /// <param name="bCaseInSens">Case Sensitive flag.</param>
        /// <param name="IsBesEnabled">Bes Enabled flag.</param>
        /// <param name="bAdmin">Admin flag.</param>
        /// <param name="m_iUserId">Userid.</param>
        /// <returns>sql for operation level for grid view.</returns>
        private string GetGridViewOperationSQL(long p_lEntityId, string sOperator, string sNodeCat, string sSearch, string p_sCity, long p_lState, string p_sZip, bool bCaseInSens, bool IsBesEnabled, bool bAdmin, long m_iUserId)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB,F.ENTITY_TABLE_ID O_ETBL,F.ADDR1 O_ADDR1,F.ADDR2 O_ADDR2,F.CITY O_CITY,F.STATE_ID O_STATE,F.COUNTRY_CODE O_COUNTRY,F.ZIP_CODE O_ZIP,F.DELETED_FLAG O_ACTIVE,G.LAST_NAME CO_NAME," +
                              "G.ENTITY_ID COID,G.ABBREVIATION CO_AB,G.ENTITY_TABLE_ID CO_ETBL,G.ADDR1 CO_ADDR1,G.ADDR2 CO_ADDR2,G.CITY CO_CITY,G.STATE_ID CO_STATE,G.COUNTRY_CODE CO_COUNTRY,G.ZIP_CODE CO_ZIP,G.DELETED_FLAG CO_ACTIVE,H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB,H.ENTITY_TABLE_ID C_ETBL,H.ADDR1 C_ADDR1,H.ADDR2 C_ADDR2,H.CITY C_CITY,H.STATE_ID C_STATE,H.COUNTRY_CODE C_COUNTRY,H.ZIP_CODE C_ZIP,H.DELETED_FLAG C_ACTIVE " +
                              "FROM ENTITY F,ENTITY G,ENTITY H WHERE F.ENTITY_TABLE_ID=1007 AND F.PARENT_EID=G.ENTITY_ID AND " +
                              "G.PARENT_EID=H.ENTITY_ID AND H.ENTITY_ID>0 AND G.ENTITY_ID>0 AND " +
                              "F.ENTITY_ID>0 AND H.DELETED_FLAG=0 AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 ";

                if (p_lEntityId != 0)
                {
                    this.sSQL = this.sSQL + " AND F.ENTITY_ID = " + p_lEntityId;
                }

                if (string.Compare(sSearch, string.Empty, true) != 0)
                {
                    if (bCaseInSens == false)
                    {
                        this.sSQL = this.sSQL + " AND (F.ABBREVIATION " + sOperator + " '" + sSearch + "' OR F.LAST_NAME " + sOperator + " '" + sSearch + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(F.ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(F.LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(p_sCity, p_lState, p_sZip, sNodeCat.ToUpper(), bCaseInSens);

                if (IsBesEnabled && !bAdmin)
                {
                    this.sSQL = this.sSQL + " AND F.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + m_iUserId + ")";
                }
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return region level sql for grid view.
        /// </summary>
        /// <param name="p_lEntityId">Entity id.</param>
        /// <param name="sOperator">Operator.</param>
        /// <param name="sNodeCat">Nod category.</param>
        /// <param name="sSearch">Search text.</param>
        /// <param name="p_sCity">City.</param>
        /// <param name="p_lState">State.</param>
        /// <param name="p_sZip">Zip Code.</param>
        /// <param name="bCaseInSens">Case Sensitive flag.</param>
        /// <param name="IsBesEnabled">Bes Enabled flag.</param>
        /// <param name="bAdmin">Admin flag.</param>
        /// <param name="m_iUserId">Userid.</param>
        /// <returns>sql for region level for grid view.</returns>
        private string GetGridViewRegionSQL(long p_lEntityId, string sOperator, string sNodeCat, string sSearch, string p_sCity, long p_lState, string p_sZip, bool bCaseInSens, bool IsBesEnabled, bool bAdmin, long m_iUserId)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT E.LAST_NAME R_NAME,E.ENTITY_ID RID,E.ABBREVIATION R_AB,E.ENTITY_TABLE_ID R_ETBL,E.ADDR1 R_ADDR1,E.ADDR2 R_ADDR2,E.CITY R_CITY,E.STATE_ID R_STATE,E.COUNTRY_CODE R_COUNTRY,E.ZIP_CODE R_ZIP,E.DELETED_FLAG R_ACTIVE, " +
                                    "F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB,F.ENTITY_TABLE_ID O_ETBL,F.ADDR1 O_ADDR1,F.ADDR2 O_ADDR2,F.CITY O_CITY,F.STATE_ID O_STATE,F.COUNTRY_CODE O_COUNTRY,F.ZIP_CODE O_ZIP,F.DELETED_FLAG O_ACTIVE, " +
                                    "G.LAST_NAME CO_NAME,G.ENTITY_ID COID,G.ABBREVIATION CO_AB,G.ENTITY_TABLE_ID CO_ETBL,G.ADDR1 CO_ADDR1,G.ADDR2 CO_ADDR2,G.CITY CO_CITY,G.STATE_ID CO_STATE,G.COUNTRY_CODE CO_COUNTRY,G.ZIP_CODE CO_ZIP,G.DELETED_FLAG CO_ACTIVE, " +
                                    "H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB,H.ENTITY_TABLE_ID C_ETBL,H.ADDR1 C_ADDR1,H.ADDR2 C_ADDR2,H.CITY C_CITY,H.STATE_ID C_STATE,H.COUNTRY_CODE C_COUNTRY,H.ZIP_CODE C_ZIP,H.DELETED_FLAG C_ACTIVE " +
                                    "FROM ENTITY E,ENTITY F,ENTITY G,ENTITY H " +
                                    "WHERE E.ENTITY_TABLE_ID=1008 AND E.PARENT_EID=F.ENTITY_ID  AND " +
                                    "F.PARENT_EID=G.ENTITY_ID  AND G.PARENT_EID=H.ENTITY_ID  AND " +
                                    "H.ENTITY_ID>0 AND G.ENTITY_ID>0 AND F.ENTITY_ID>0 " +
                                    "AND H.DELETED_FLAG=0 AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 " +
                                    "AND E.DELETED_FLAG=0 ";

                if (p_lEntityId != 0)
                {
                    this.sSQL = this.sSQL + " AND E.ENTITY_ID = " + p_lEntityId;
                }

                if (string.Compare(sSearch, string.Empty, true) != 0)
                {
                    if (bCaseInSens == false)
                    {
                        this.sSQL = this.sSQL + " AND (E.ABBREVIATION " + sOperator + " '" + sSearch + "' OR E.LAST_NAME " + sOperator + " '" + sSearch + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(E.ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(E.LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(p_sCity, p_lState, p_sZip, sNodeCat.ToUpper(), bCaseInSens);

                if (IsBesEnabled && !bAdmin)
                {
                    this.sSQL = this.sSQL + " AND E.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + m_iUserId + ")";
                }
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return division level sql for grid view.
        /// </summary>
        /// <param name="p_lEntityId">Entity id.</param>
        /// <param name="sOperator">Operator.</param>
        /// <param name="sNodeCat">Nod category.</param>
        /// <param name="sSearch">Search text.</param>
        /// <param name="p_sCity">City.</param>
        /// <param name="p_lState">State.</param>
        /// <param name="p_sZip">Zip Code.</param>
        /// <param name="bCaseInSens">Case Sensitive flag.</param>
        /// <param name="IsBesEnabled">Bes Enabled flag.</param>
        /// <param name="bAdmin">Admin flag.</param>
        /// <param name="m_iUserId">Userid.</param>
        /// <returns>sql for divison level for grid view.</returns>
        private string GetGridViewDivisionSQL(long p_lEntityId, string sOperator, string sNodeCat, string sSearch, string p_sCity, long p_lState, string p_sZip, bool bCaseInSens, bool IsBesEnabled, bool bAdmin, long m_iUserId)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT D.LAST_NAME D_NAME,D.ENTITY_ID DID,D.ABBREVIATION D_AB,D.ENTITY_TABLE_ID D_ETBL,D.ADDR1 D_ADDR1,D.ADDR2 D_ADDR2,D.CITY D_CITY,D.STATE_ID D_STATE,D.COUNTRY_CODE D_COUNTRY,D.ZIP_CODE D_ZIP,D.DELETED_FLAG D_ACTIVE,E.LAST_NAME R_NAME,E.ENTITY_ID RID, " +
                                    "E.ABBREVIATION R_AB,E.ENTITY_TABLE_ID R_ETBL,E.ADDR1 R_ADDR1,E.ADDR2 R_ADDR2,E.CITY R_CITY,E.STATE_ID R_STATE,E.COUNTRY_CODE R_COUNTRY,E.ZIP_CODE R_ZIP,E.DELETED_FLAG R_ACTIVE,F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB,F.ENTITY_TABLE_ID O_ETBL,F.ADDR1 O_ADDR1,F.ADDR2 O_ADDR2,F.CITY O_CITY,F.STATE_ID O_STATE,F.COUNTRY_CODE O_COUNTRY,F.ZIP_CODE O_ZIP,F.DELETED_FLAG O_ACTIVE,G.LAST_NAME CO_NAME,G.ENTITY_ID COID, " +
                                    "G.ABBREVIATION CO_AB,G.ENTITY_TABLE_ID CO_ETBL,G.ADDR1 CO_ADDR1,G.ADDR2 CO_ADDR2,G.CITY CO_CITY,G.STATE_ID CO_STATE,G.COUNTRY_CODE CO_COUNTRY,G.ZIP_CODE CO_ZIP,G.DELETED_FLAG CO_ACTIVE,H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB,H.ENTITY_TABLE_ID C_ETBL,H.ADDR1 C_ADDR1,H.ADDR2 C_ADDR2,H.CITY C_CITY,H.STATE_ID C_STATE,H.COUNTRY_CODE C_COUNTRY,H.ZIP_CODE C_ZIP,H.DELETED_FLAG C_ACTIVE " +
                                    "FROM ENTITY D,ENTITY E,ENTITY F,ENTITY G,ENTITY H WHERE " +
                                    "D.ENTITY_TABLE_ID=1009 AND D.PARENT_EID=E.ENTITY_ID AND E.PARENT_EID=F.ENTITY_ID AND " +
                                    "F.PARENT_EID=G.ENTITY_ID AND G.PARENT_EID=H.ENTITY_ID AND D.ENTITY_ID>0 AND " +
                                    "E.ENTITY_ID>0 AND F.ENTITY_ID>0 AND G.ENTITY_ID>0 AND H.ENTITY_ID>0 AND H.DELETED_FLAG=0 " +
                                    "AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 AND E.DELETED_FLAG=0 AND D.DELETED_FLAG=0 ";

                if (p_lEntityId != 0)
                {
                    this.sSQL = this.sSQL + " AND D.ENTITY_ID = " + p_lEntityId;
                }

                if (string.Compare(sSearch, string.Empty, true) != 0)
                {
                    if (bCaseInSens == false)
                    {
                        this.sSQL = this.sSQL + " AND (D.ABBREVIATION " + sOperator + " '" + sSearch + "' OR D.LAST_NAME " + sOperator + " '" + sSearch + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(D.ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(D.LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(p_sCity, p_lState, p_sZip, sNodeCat.ToUpper(), bCaseInSens);

                if (IsBesEnabled && !bAdmin)
                {
                    this.sSQL = this.sSQL + " AND D.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + m_iUserId + ")";
                }
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return location level sql for grid view
        /// </summary>
        /// <param name="p_lEntityId">Entity id</param>
        /// <param name="sOperator">Operator</param>
        /// <param name="sNodeCat">Nod category</param>
        /// <param name="sSearch">Search text</param>
        /// <param name="p_sCity">City</param>
        /// <param name="p_lState">State</param>
        /// <param name="p_sZip">Zip Code</param>
        /// <param name="bCaseInSens">Case Sensitive flag</param>
        /// <param name="IsBesEnabled">Bes Enabled flag</param>
        /// <param name="bAdmin">Admin flag</param>
        /// <param name="m_iUserId">Userid</param>
        /// <returns>sql for location level for grid view</returns>
        private string GetGridViewLocationSQL(long p_lEntityId, string sOperator, string sNodeCat, string sSearch, string p_sCity, long p_lState, string p_sZip, bool bCaseInSens, bool IsBesEnabled, bool bAdmin, long m_iUserId)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT C.LAST_NAME L_NAME,C.ENTITY_ID LID,C.ABBREVIATION L_AB,C.ENTITY_TABLE_ID L_ETBL,C.ADDR1 L_ADDR1,C.ADDR2 L_ADDR2,C.CITY L_CITY,C.STATE_ID L_STATE,C.COUNTRY_CODE L_COUNTRY,C.ZIP_CODE L_ZIP,C.DELETED_FLAG L_ACTIVE,D.LAST_NAME D_NAME,D.ENTITY_ID DID,D.ABBREVIATION D_AB,D.ENTITY_TABLE_ID D_ETBL,D.ADDR1 D_ADDR1,D.ADDR2 D_ADDR2,D.CITY D_CITY,D.STATE_ID D_STATE,D.COUNTRY_CODE D_COUNTRY,D.ZIP_CODE D_ZIP,D.DELETED_FLAG D_ACTIVE, " +
                               "E.LAST_NAME R_NAME,E.ENTITY_ID RID,E.ABBREVIATION R_AB,E.ENTITY_TABLE_ID R_ETBL,E.ADDR1 R_ADDR1,E.ADDR2 R_ADDR2,E.CITY R_CITY,E.STATE_ID R_STATE,E.COUNTRY_CODE R_COUNTRY,E.ZIP_CODE R_ZIP,E.DELETED_FLAG R_ACTIVE,F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB,F.ENTITY_TABLE_ID O_ETBL,F.ADDR1 O_ADDR1,F.ADDR2 O_ADDR2,F.CITY O_CITY,F.STATE_ID O_STATE,F.COUNTRY_CODE O_COUNTRY,F.ZIP_CODE O_ZIP,F.DELETED_FLAG O_ACTIVE, G.LAST_NAME CO_NAME, " +
                               "G.ENTITY_ID COID,G.ABBREVIATION CO_AB,G.ENTITY_TABLE_ID CO_ETBL,G.ADDR1 CO_ADDR1,G.ADDR2 CO_ADDR2,G.CITY CO_CITY,G.STATE_ID CO_STATE,G.COUNTRY_CODE CO_COUNTRY,G.ZIP_CODE CO_ZIP,G.DELETED_FLAG CO_ACTIVE,H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB,H.ENTITY_TABLE_ID C_ETBL,H.ADDR1 C_ADDR1,H.ADDR2 C_ADDR2,H.CITY C_CITY,H.STATE_ID C_STATE,H.COUNTRY_CODE C_COUNTRY,H.ZIP_CODE C_ZIP,H.DELETED_FLAG C_ACTIVE FROM ENTITY C,ENTITY D, " +
                               "ENTITY E,ENTITY F,ENTITY G,ENTITY H WHERE C.ENTITY_TABLE_ID=1010 AND C.PARENT_EID=D.ENTITY_ID AND " +
                               "D.PARENT_EID=E.ENTITY_ID AND E.PARENT_EID=F.ENTITY_ID AND F.PARENT_EID=G.ENTITY_ID AND " +
                               "G.PARENT_EID=H.ENTITY_ID AND H.ENTITY_ID>0 AND G.ENTITY_ID>0 AND F.ENTITY_ID>0 AND " +
                               "E.ENTITY_ID>0 AND D.ENTITY_ID>0 AND C.ENTITY_ID>0 AND H.DELETED_FLAG=0 AND " +
                               "G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 AND E.DELETED_FLAG=0 AND D.DELETED_FLAG=0 AND C.DELETED_FLAG=0";

                if (p_lEntityId != 0)
                {
                    this.sSQL = this.sSQL + " AND C.ENTITY_ID = " + p_lEntityId;
                }

                if (string.Compare(sSearch, string.Empty, true) != 0)
                {
                    if (bCaseInSens == false)
                    {
                        this.sSQL = this.sSQL + " AND (C.ABBREVIATION " + sOperator + " '" + sSearch + "' OR C.LAST_NAME " + sOperator + " '" + sSearch + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(C.ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(C.LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(p_sCity, p_lState, p_sZip, sNodeCat.ToUpper(), bCaseInSens);

                if (IsBesEnabled && !bAdmin)
                {
                    this.sSQL = this.sSQL + " AND C.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + m_iUserId + ")";
                }
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return facility level sql for grid view
        /// </summary>
        /// <param name="p_lEntityId">Entity id</param>
        /// <param name="sOperator">Operator</param>
        /// <param name="sNodeCat">Nod category</param>
        /// <param name="sSearch">Search text</param>
        /// <param name="p_sCity">City</param>
        /// <param name="p_lState">State</param>
        /// <param name="p_sZip">Zip Code</param>
        /// <param name="bCaseInSens">Case Sensitive flag</param>
        /// <param name="IsBesEnabled">Bes Enabled flag</param>
        /// <param name="bAdmin">Admin flag</param>
        /// <param name="m_iUserId">Userid</param>
        /// <returns>sql for facility level for grid view</returns>
        private string GetGridViewFacilitySQL(long p_lEntityId, string sOperator, string sNodeCat, string sSearch, string p_sCity, long p_lState, string p_sZip, bool bCaseInSens, bool IsBesEnabled, bool bAdmin, long m_iUserId)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT B.LAST_NAME F_NAME,B.ENTITY_ID FID,B.ABBREVIATION F_AB,B.ENTITY_TABLE_ID F_ETBL,B.ADDR1 F_ADDR1,B.ADDR2 F_ADDR2,B.CITY F_CITY,B.STATE_ID F_STATE,B.COUNTRY_CODE F_COUNTRY,B.ZIP_CODE F_ZIP,B.DELETED_FLAG F_ACTIVE,C.LAST_NAME L_NAME,C.ENTITY_ID LID,C.ABBREVIATION L_AB,C.ENTITY_TABLE_ID L_ETBL,C.ADDR1 L_ADDR1,C.ADDR2 L_ADDR2,C.CITY L_CITY,C.STATE_ID L_STATE,C.COUNTRY_CODE L_COUNTRY,C.ZIP_CODE L_ZIP,C.DELETED_FLAG L_ACTIVE," +
                                "D.LAST_NAME D_NAME,D.ENTITY_ID DID,D.ABBREVIATION D_AB,D.ENTITY_TABLE_ID D_ETBL,D.ADDR1 D_ADDR1,D.ADDR2 D_ADDR2,D.CITY D_CITY,D.STATE_ID D_STATE,D.COUNTRY_CODE D_COUNTRY,D.ZIP_CODE D_ZIP,D.DELETED_FLAG D_ACTIVE,E.LAST_NAME R_NAME,E.ENTITY_ID RID,E.ABBREVIATION R_AB,E.ENTITY_TABLE_ID R_ETBL,E.ADDR1 R_ADDR1,E.ADDR2 R_ADDR2,E.CITY R_CITY,E.STATE_ID R_STATE,E.COUNTRY_CODE R_COUNTRY,E.ZIP_CODE R_ZIP,E.DELETED_FLAG R_ACTIVE,F.LAST_NAME O_NAME," +
                                "F.ENTITY_ID OID,F.ABBREVIATION O_AB,F.ENTITY_TABLE_ID O_ETBL,F.ADDR1 O_ADDR1,F.ADDR2 O_ADDR2,F.CITY O_CITY,F.STATE_ID O_STATE,F.COUNTRY_CODE O_COUNTRY,F.ZIP_CODE O_ZIP,F.DELETED_FLAG O_ACTIVE,G.LAST_NAME CO_NAME,G.ENTITY_ID COID,G.ABBREVIATION CO_AB,G.ENTITY_TABLE_ID CO_ETBL,G.ADDR1 CO_ADDR1,G.ADDR2 CO_ADDR2,G.CITY CO_CITY,G.STATE_ID CO_STATE,G.COUNTRY_CODE CO_COUNTRY,G.ZIP_CODE CO_ZIP,G.DELETED_FLAG CO_ACTIVE,H.LAST_NAME C_NAME,H.ENTITY_ID CID," +
                                "H.ABBREVIATION C_AB,H.ENTITY_TABLE_ID C_ETBL,H.ADDR1 C_ADDR1,H.ADDR2 C_ADDR2,H.CITY C_CITY,H.STATE_ID C_STATE,H.COUNTRY_CODE C_COUNTRY,H.ZIP_CODE C_ZIP,H.DELETED_FLAG C_ACTIVE FROM ENTITY B,ENTITY C,ENTITY D,ENTITY E,ENTITY F,ENTITY G,ENTITY H WHERE " +
                                "B.ENTITY_TABLE_ID=1011 AND B.PARENT_EID=C.ENTITY_ID AND C.PARENT_EID=D.ENTITY_ID AND D.PARENT_EID=E.ENTITY_ID AND " +
                                "E.PARENT_EID=F.ENTITY_ID AND F.PARENT_EID=G.ENTITY_ID AND G.PARENT_EID=H.ENTITY_ID AND H.ENTITY_ID>0 AND " +
                                "G.ENTITY_ID>0 AND F.ENTITY_ID>0 AND E.ENTITY_ID>0 AND D.ENTITY_ID>0 AND C.ENTITY_ID>0 AND B.ENTITY_ID>0 AND H.DELETED_FLAG=0" +
                                " AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 AND E.DELETED_FLAG=0 AND D.DELETED_FLAG=0 AND C.DELETED_FLAG=0 AND B.DELETED_FLAG=0";

                if (p_lEntityId != 0)
                {
                    this.sSQL = this.sSQL + " AND B.ENTITY_ID = " + p_lEntityId;
                }

                if (string.Compare(sSearch, string.Empty, true) != 0)
                {
                    if (bCaseInSens == false)
                    {
                        this.sSQL = this.sSQL + " AND (B.ABBREVIATION " + sOperator + " '" + sSearch + "' OR B.LAST_NAME " + sOperator + " '" + sSearch + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(B.ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(B.LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(p_sCity, p_lState, p_sZip, sNodeCat.ToUpper(), bCaseInSens);
                if (IsBesEnabled && !bAdmin)
                {
                    this.sSQL = this.sSQL + " AND B.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + m_iUserId + ")";
                }
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return department level sql for grid view.
        /// </summary>
        /// <param name="p_lEntityId">Entity id.</param>
        /// <param name="sOperator">Operator.</param>
        /// <param name="sNodeCat">Nod category.</param>
        /// <param name="sSearch">Search text.</param>
        /// <param name="p_sCity">City.</param>
        /// <param name="p_lState">State.</param>
        /// <param name="p_sZip">Zip Code.</param>
        /// <param name="bCaseInSens">Case Sensitive flag.</param>
        /// <param name="IsBesEnabled">Bes Enabled flag.</param>
        /// <param name="bAdmin">Admin flag.</param>
        /// <param name="m_iUserId">Userid.</param>
        /// <returns>sql for department level for grid view.</returns>
        private string GetGridViewDepartmentSQL(long p_lEntityId, string sOperator, string sNodeCat, string sSearch, string p_sCity, long p_lState, string p_sZip, bool bCaseInSens, bool IsBesEnabled, bool bAdmin, long m_iUserId)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT B1.LAST_NAME DT_NAME,B1.ENTITY_ID DTID,B1.ABBREVIATION DT_AB,B1.ENTITY_TABLE_ID DT_ETBL,B1.ADDR1 DT_ADDR1,B1.ADDR2 DT_ADDR2,B1.CITY DT_CITY,B1.STATE_ID DT_STATE,B1.COUNTRY_CODE DT_COUNTRY,B1.ZIP_CODE DT_ZIP,B1.DELETED_FLAG DT_ACTIVE,B.LAST_NAME F_NAME,B.ENTITY_ID FID,B.ABBREVIATION F_AB,B.ENTITY_TABLE_ID F_ETBL,B.ADDR1 F_ADDR1,B.ADDR2 F_ADDR2,B.CITY F_CITY,B.STATE_ID F_STATE,B.COUNTRY_CODE F_COUNTRY,B.ZIP_CODE F_ZIP,B.DELETED_FLAG F_ACTIVE," +
                               "C.LAST_NAME L_NAME,C.ENTITY_ID LID,C.ABBREVIATION L_AB,C.ENTITY_TABLE_ID L_ETBL,C.ADDR1 L_ADDR1,C.ADDR2 L_ADDR2,C.CITY L_CITY,C.STATE_ID L_STATE,C.COUNTRY_CODE L_COUNTRY,C.ZIP_CODE L_ZIP,C.DELETED_FLAG L_ACTIVE,D.LAST_NAME D_NAME,D.ENTITY_ID DID,D.ABBREVIATION D_AB,D.ENTITY_TABLE_ID D_ETBL,D.ADDR1 D_ADDR1,D.ADDR2 D_ADDR2,D.CITY D_CITY,D.STATE_ID D_STATE,D.COUNTRY_CODE D_COUNTRY,D.ZIP_CODE D_ZIP,D.DELETED_FLAG D_ACTIVE,E.LAST_NAME R_NAME," +
                               "E.ENTITY_ID RID,E.ABBREVIATION R_AB,E.ENTITY_TABLE_ID R_ETBL,E.ADDR1 R_ADDR1,E.ADDR2 R_ADDR2,E.CITY R_CITY,E.STATE_ID R_STATE,E.COUNTRY_CODE R_COUNTRY,E.ZIP_CODE R_ZIP,E.DELETED_FLAG R_ACTIVE,F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB,F.ENTITY_TABLE_ID O_ETBL,F.ADDR1 O_ADDR1,F.ADDR2 O_ADDR2,F.CITY O_CITY,F.STATE_ID O_STATE,F.COUNTRY_CODE O_COUNTRY,F.ZIP_CODE O_ZIP,F.DELETED_FLAG O_ACTIVE,G.LAST_NAME CO_NAME,G.ENTITY_ID COID," +
                               "G.ABBREVIATION CO_AB,G.ENTITY_TABLE_ID CO_ETBL,G.ADDR1 CO_ADDR1,G.ADDR2 CO_ADDR2,G.CITY CO_CITY,G.STATE_ID CO_STATE,G.COUNTRY_CODE CO_COUNTRY,G.ZIP_CODE CO_ZIP,G.DELETED_FLAG CO_ACTIVE,H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB,H.ENTITY_TABLE_ID C_ETBL,H.ADDR1 C_ADDR1,H.ADDR2 C_ADDR2,H.CITY C_CITY,H.STATE_ID C_STATE,H.COUNTRY_CODE C_COUNTRY,H.ZIP_CODE C_ZIP,H.DELETED_FLAG C_ACTIVE FROM ENTITY B1,ENTITY B,ENTITY C," +
                               "ENTITY D,ENTITY E,ENTITY F,ENTITY G,ENTITY H WHERE B1.ENTITY_TABLE_ID=1012 AND B1.PARENT_EID=B.ENTITY_ID AND " +
                               "B.PARENT_EID= C.ENTITY_ID AND C.PARENT_EID=D.ENTITY_ID AND D.PARENT_EID=E.ENTITY_ID AND E.PARENT_EID=F.ENTITY_ID AND " +
                               "F.PARENT_EID= G.ENTITY_ID AND G.PARENT_EID=H.ENTITY_ID AND H.ENTITY_ID>0 AND G.ENTITY_ID>0 AND F.ENTITY_ID>0 AND E.ENTITY_ID>0 AND " +
                               "D.ENTITY_ID>0 AND C.ENTITY_ID>0 AND B.ENTITY_ID>0 AND B1.ENTITY_ID>0 AND  H.DELETED_FLAG=0 AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 " +
                               "AND E.DELETED_FLAG=0 AND D.DELETED_FLAG=0 AND C.DELETED_FLAG=0 AND B.DELETED_FLAG=0 AND B1.DELETED_FLAG=0";

                if (p_lEntityId != 0)
                {
                    this.sSQL = this.sSQL + " AND B1.ENTITY_ID = " + p_lEntityId;
                }

                if (string.Compare(sSearch, string.Empty, true) != 0)
                {
                    if (bCaseInSens == false)
                    {
                        this.sSQL = this.sSQL + " AND (B1.ABBREVIATION " + sOperator + " '" + sSearch + "' OR B1.LAST_NAME " + sOperator + " '" + sSearch + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(B1.ABBREVIATION) " + sOperator + " '" + sSearch.ToUpper() + "' OR UPPER(B1.LAST_NAME) " + sOperator + " '" + sSearch.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(p_sCity, p_lState, p_sZip, sNodeCat.ToUpper(), bCaseInSens);

                if (IsBesEnabled && !bAdmin)
                {
                    this.sSQL = this.sSQL + " AND B1.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + m_iUserId + ")";
                }
            }
            catch
            {
                throw;
            }

            return this.sSQL;

        }

        /// <summary>
        /// Method to fetch the client id .
        /// </summary>
        /// <param name="sConnString">Connection string.</param>
        /// <param name="p_sSelectedLevel">Selected level.</param>
        /// <param name="lSelectedId">selected id(entity id).</param>
        /// <returns></returns>
        private long GetRoot(string sConnString, string p_sSelectedLevel, long lSelectedId)
        {
            string sSQL = string.Empty;
            long sRoot = default(long);
            try
            {
                if (p_sSelectedLevel != string.Empty)
                {
                    switch (p_sSelectedLevel.ToUpper())
                    {
                        case CLIENT:
                            sSQL = "SELECT ENTITY_ID FROM ENTITY C WHERE C.ENTITY_ID = " + lSelectedId;
                            break;

                        case COMPANY:
                            sSQL = "SELECT C.ENTITY_ID FROM ENTITY C,ENTITY CO WHERE C.ENTITY_ID=CO.PARENT_EID AND CO.ENTITY_ID = " + lSelectedId;
                            break;

                        case OPERATION:
                            sSQL = "SELECT C.ENTITY_ID FROM ENTITY C,ENTITY CO,ENTITY OP WHERE C.ENTITY_ID=CO.PARENT_EID AND CO.ENTITY_ID=OP.PARENT_EID AND OP.ENTITY_ID = " + lSelectedId;
                            break;

                        case REGION:
                            sSQL = "SELECT C.ENTITY_ID FROM ENTITY C,ENTITY CO,ENTITY OP,ENTITY R WHERE C.ENTITY_ID=CO.PARENT_EID AND CO.ENTITY_ID=OP.PARENT_EID AND OP.ENTITY_ID=R.PARENT_EID AND R.ENTITY_ID = " + lSelectedId;
                            break;

                        case DIVISION:
                            sSQL = "SELECT C.ENTITY_ID FROM ENTITY C,ENTITY CO,ENTITY OP,ENTITY R,ENTITY D WHERE C.ENTITY_ID=CO.PARENT_EID AND CO.ENTITY_ID=OP.PARENT_EID AND OP.ENTITY_ID=R.PARENT_EID AND R.ENTITY_ID=D.PARENT_EID AND D.ENTITY_ID = " + lSelectedId;
                            break;

                        case LOCATION:
                            sSQL = "SELECT C.ENTITY_ID FROM ENTITY C,ENTITY CO,ENTITY OP,ENTITY R,ENTITY D,ENTITY L WHERE C.ENTITY_ID=CO.PARENT_EID AND CO.ENTITY_ID=OP.PARENT_EID AND OP.ENTITY_ID=R.PARENT_EID AND R.ENTITY_ID=D.PARENT_EID AND D.ENTITY_ID=L.PARENT_EID AND L.ENTITY_ID = " + lSelectedId;
                            break;

                        case FACILITY:
                            sSQL = "SELECT C.ENTITY_ID FROM ENTITY C,ENTITY CO,ENTITY OP,ENTITY R,ENTITY D,ENTITY L,ENTITY F WHERE C.ENTITY_ID=CO.PARENT_EID AND CO.ENTITY_ID=OP.PARENT_EID AND OP.ENTITY_ID=R.PARENT_EID AND R.ENTITY_ID=D.PARENT_EID AND D.ENTITY_ID=L.PARENT_EID AND L.ENTITY_ID=F.PARENT_EID AND F.ENTITY_ID = " + lSelectedId;
                            break;

                        case DEPARTMENT:
                            sSQL = "SELECT C.ENTITY_ID FROM ENTITY C,ENTITY CO,ENTITY OP,ENTITY R,ENTITY D,ENTITY L,ENTITY F,ENTITY DT WHERE C.ENTITY_ID=CO.PARENT_EID AND CO.ENTITY_ID=OP.PARENT_EID AND OP.ENTITY_ID=R.PARENT_EID AND R.ENTITY_ID=D.PARENT_EID AND D.ENTITY_ID=L.PARENT_EID AND L.ENTITY_ID=F.PARENT_EID AND F.ENTITY_ID=DT.PARENT_EID AND DT.ENTITY_ID = " + lSelectedId;
                            break;
                    }

                    if (!string.IsNullOrEmpty(sSQL))
                    {
                        sRoot = Conversion.ConvertObjToInt64(DbFactory.ExecuteScalar(sConnString, sSQL), 0);
                    }
                }
            }
            catch
            {
                throw;
            }

            return sRoot;
        }

        /// <summary>
        /// Method to add filter criteria.
        /// </summary>
        /// <param name="filterData">filter data.</param>
        /// <returns>the string value.</returns>
        private string GetFilterCriteria(string m_sConnectionString, int clientId, bool isOracleDatabase, SysSettings systemSettings, Dictionary<string, string> filterData)
        {
            string sSql = string.Empty;
            string sIds = string.Empty;
            DbReader odbreader = null;
            int caseSensitive = 0;
            caseSensitive = systemSettings.OracleCaseIns;
            if (object.ReferenceEquals(filterData, null))
            {
                return string.Empty;
            }

            if (filterData.Count.Equals(default(int)))
            {
                return string.Empty;
            }

            if (isOracleDatabase && caseSensitive != 0)
            {
                return string.Format(" AND {0}", string.Join(" AND ", filterData.Select(item =>
                {
                    if (string.Compare(item.Key.ToUpper(), "ABBREVIATION", true) == 0)
                    {
                        return string.Format(" UPPER(ABBREVIATION) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "NAME", true) == 0)
                    {
                        return string.Format(" ( UPPER(ABBREVIATION) LIKE '%{0}%' OR UPPER(LAST_NAME) LIKE '%{1}%' ) ", item.Value.ToUpper(), item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "LEVEL", true) == 0)
                    {
                        odbreader = null;
                        sSql = string.Format(@"SELECT TABLE_ID FROM GLOSSARY WHERE TABLE_ID BETWEEN 1005 AND 1012 AND Upper(SYSTEM_TABLE_NAME) LIKE '{0}'", item.Value.ToUpper());
                        odbreader = DbFactory.ExecuteReader(m_sConnectionString, sSql);
                        while (odbreader.Read())
                        {
                            sIds = sIds + odbreader["TABLE_ID"].ToString() + ",";
                        }

                        sIds = sIds.TrimEnd(',');
                        sIds = "(" + sIds + ")";
                        return string.Format(" UPPER(ENTITY_TABLE_ID) IN {0} ", sIds.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ADDR1", true) == 0)
                    {
                        return string.Format(" UPPER(ADDR1) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ADDR2", true) == 0)
                    {
                        return string.Format(" UPPER(ADDR2) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "CITY", true) == 0)
                    {
                        return string.Format(" UPPER(CITY) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "STATE", true) == 0)
                    {
                        sSql = string.Format(@"SELECT STATE_ROW_ID FROM STATES WHERE UPPER(STATE_ID) LIKE '%{0}%' OR UPPER(STATE_NAME) LIKE '%{1}%'", item.Value.ToUpper(), item.Value.ToUpper());
                        odbreader = DbFactory.ExecuteReader(m_sConnectionString, sSql);
                        while (odbreader.Read())
                        {
                            sIds = sIds + odbreader["STATE_ROW_ID"].ToString() + ",";
                        }

                        sIds = sIds.TrimEnd(',');
                        sIds = "(" + sIds + ")";
                        return string.Format(" UPPER(STATE_ID) IN {0} ", sIds.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ZIP", true) == 0)
                    {
                        return string.Format(" UPPER(ZIP_CODE) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "COUNTRY", true) == 0)
                    {
                        sSql = string.Format(@"SELECT CODE_ID FROM CODES_TEXT WHERE UPPER(SHORT_CODE) LIKE '%{0}%' OR UPPER(CODE_DESC) LIKE '%{1}%'", item.Value.ToUpper(), item.Value.ToUpper());
                        odbreader = DbFactory.ExecuteReader(m_sConnectionString, sSql);
                        while (odbreader.Read())
                        {
                            sIds = sIds + odbreader["TABLE_ID"].ToString() + ",";
                        }

                        sIds = sIds.TrimEnd(',');
                        sIds = "(" + sIds + ")";
                        return string.Format(" UPPER(COUNTRY_CODE) IN {0} ", sIds.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ISACTIVE", true) == 0)
                    {
                        if (string.Compare(item.Value.ToUpper(), "YES", true) > 0)
                        {
                            return string.Format(" (DELETED_FLAG = {0} OR DELETED_FLAG IS NULL) ", 0);
                        }
                        else
                        {
                            return string.Format(" DELETED_FLAG = {0} ", -1);
                        }
                    }
                    else if (string.Compare(item.Key.ToUpper(), "UPDATEDBYUSER", true) == 0)
                    {
                        return string.Format(" UPPER(UPDATED_BY_USER) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ADDEDBYUSER", true) == 0)
                    {
                        return string.Format(" UPPER(ADDED_BY_USER) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "UPDATEDATE", true) == 0)
                    {
                        return string.Format(" UPPER(DTTM_RCD_LAST_UPD) LIKE '%{0}%' ", DateTime.ParseExact(item.Value, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("yyyyMMdd"));
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ADDDATE", true) == 0)
                    {
                        return string.Format(" UPPER(DTTM_RCD_ADDED) LIKE '%{0}%' ", DateTime.ParseExact(item.Value, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("yyyyMMdd"));
                    }
                    else
                    {
                        return string.Format(" UPPER({0}) LIKE '%{1}%'", item.Key, item.Value.ToUpper());
                    }
                })));
            }
            else
            {
                return string.Format(" AND {0}", string.Join(" AND ", filterData.Select(item =>
                {
                    if (string.Compare(item.Key.ToUpper(), "ABBREVIATION", true) == 0)
                    {
                        return string.Format(" UPPER(ABBREVIATION) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "NAME", true) == 0)
                    {
                        return string.Format(" ( UPPER(ABBREVIATION) LIKE '%{0}%' OR UPPER(LAST_NAME) LIKE '%{1}%' ) ", item.Value.ToUpper(), item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "LEVEL", true) == 0)
                    {
                        string stableIds = string.Empty;
                        odbreader = null;
                        sSql = string.Format(@"SELECT TABLE_ID FROM GLOSSARY WHERE TABLE_ID BETWEEN 1005 AND 1012 AND Upper(SYSTEM_TABLE_NAME) LIKE '{0}'", item.Value.ToUpper());
                        odbreader = DbFactory.ExecuteReader(m_sConnectionString, sSql);
                        while (odbreader.Read())
                        {
                            sIds = sIds + odbreader["TABLE_ID"].ToString() + ",";
                        }

                        sIds = sIds.TrimEnd(',');
                        return string.Format(" UPPER(ENTITY_TABLE_ID) LIKE '%{0}%' ", stableIds.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ADDR1", true) == 0)
                    {
                        return string.Format(" UPPER(ADDR1) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ADDR2", true) == 0)
                    {
                        return string.Format(" UPPER(ADDR2) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "CITY", true) == 0)
                    {
                        return string.Format(" UPPER(CITY) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "STATE", true) == 0)
                    {
                        sSql = string.Format(@"SELECT STATE_ROW_ID FROM STATES WHERE UPPER(STATE_ID) LIKE '%{0}%' OR UPPER(STATE_NAME) LIKE '%{1}%'", item.Value.ToUpper(), item.Value.ToUpper());
                        odbreader = DbFactory.ExecuteReader(m_sConnectionString, sSql);
                        while (odbreader.Read())
                        {
                            sIds = sIds + odbreader["STATE_ROW_ID"].ToString() + ",";
                        }

                        sIds = sIds.TrimEnd(',');
                        sIds = "(" + sIds + ")";

                        return string.Format(" UPPER(STATE_ID) IN {0} ", sIds.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ZIP", true) == 0)
                    {
                        return string.Format(" UPPER(ZIP_CODE) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "COUNTRY", true) == 0)
                    {
                        sSql = string.Format(@"SELECT CODE_ID FROM CODES_TEXT WHERE UPPER(SHORT_CODE) LIKE '%{0}%' OR UPPER(CODE_DESC) LIKE '%{1}%'", item.Value.ToUpper(), item.Value.ToUpper());
                        odbreader = DbFactory.ExecuteReader(m_sConnectionString, sSql);
                        while (odbreader.Read())
                        {
                            sIds = sIds + odbreader["TABLE_ID"].ToString() + ",";
                        }

                        sIds = sIds.TrimEnd(',');
                        return string.Format(" UPPER(COUNTRY_CODE) LIKE '%{0}%' ", sIds.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ISACTIVE", true) == 0)
                    {
                        if (string.Compare(item.Value.ToUpper(), "YES", true) > 0)
                        {
                            return string.Format(" (DELETED_FLAG LIKE '%{0}%' OR DELETED_FLAG IS NULL)", 0);
                        }
                        else
                        {
                            return string.Format(" DELETED_FLAG LIKE '%{0}%' ", -1);
                        }
                    }
                    else if (string.Compare(item.Key.ToUpper(), "UPDATEDBYUSER", true) == 0)
                    {
                        return string.Format(" UPPER(UPDATED_BY_USER) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ADDEDBYUSER", true) == 0)
                    {
                        return string.Format(" UPPER(ADDED_BY_USER) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "UPDATEDATE", true) == 0)
                    {
                        return string.Format(" UPPER(DTTM_RCD_LAST_UPD) LIKE '%{0}%' ", DateTime.ParseExact(item.Value, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("yyyyMMdd"));
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ADDDATE", true) == 0)
                    {
                        return string.Format(" UPPER(DTTM_RCD_ADDED) LIKE '%{0}%' ", DateTime.ParseExact(item.Value, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("yyyyMMdd"));
                    }
                    else
                    {
                        return string.Format("{0} LIKE '%{1}%'", item.Key, item.Value);
                    }
                })));
            }
        }

        /// <summary>
        /// Method to add query for pagination
        /// </summary>
        /// <param name="selectClause">sleect clause</param>
        /// <param name="orderByClause">order by clause</param>
        /// <param name="startIndex">start index</param>
        /// <param name="endIndex">end index</param>
        /// <returns>the string value.</returns>
        private string GetPagingSQL(string selectClause, string orderByClause, long startIndex, long endIndex, bool isOracleDatabase)
        {
            StringBuilder returnValue = new StringBuilder();
            if (isOracleDatabase)
            {
                returnValue.AppendFormat("SELECT * FROM ( SELECT ROWNUM RCOUNT, A.* FROM ( ")
                    .Append(selectClause)
                    .Append(orderByClause)
                    .AppendFormat(") A ) WHERE RCOUNT BETWEEN {0} AND {1}", startIndex, endIndex);
            }
            else
            {
                returnValue.AppendFormat("SELECT * FROM (SELECT ROW_NUMBER()  OVER ({0}) AS RCount,", orderByClause)
                    .Append("* FROM (")
                    .Append(selectClause)
                    .AppendFormat(") AS ROWRESULTS) A WHERE RCOUNT BETWEEN {0} AND {1}", startIndex, endIndex);
            }

            return returnValue.ToString();
        }

        /// <summary>
        /// Fetches the level of the Org Hierarchy according to ID.
        /// </summary>
        /// <param name="p_sNodCat">Level.</param>
        /// <returns>Level depending upon the given parameter.</returns>
        private static int GetListLevel(long p_sNodCat)
        {
            switch (p_sNodCat)
            {
                case 1005:
                    return 1;
                case 1006:
                    return 2;
                case 1007:
                    return 3;
                case 1008:
                    return 4;
                case 1009:
                    return 5;
                case 1010:
                    return 6;
                case 1011:
                    return 7;
                case 1012:
                    return 8;
                default:
                    return 1;
            }
        }

        /// <summary>
        /// Adds filter clause to the main search query
        /// </summary>
        /// <param name="p_sCity">City Filter</param>
        /// <param name="p_lState">State Filter</param>
        /// <param name="p_sZip">Zip Filter</param>
        /// <param name="p_sLevel">Level</param>
        /// <param name="p_bCaseInSens">Case Ins</param>
        /// <returns>Filter clause</returns>
        private string AddAdditionalFilter(string p_sCity, long p_lState, string p_sZip, string p_sLevel, bool p_bCaseInSens)
        {
            string sSQL = string.Empty;
            string sOperator = "=";
            try
            {
                if (p_sCity.Trim() != string.Empty)
                {
                    if (p_sCity.IndexOf("*", 0) > -1)
                    {
                        sOperator = "LIKE ";
                        p_sCity = p_sCity.Replace("*", "%").Replace("%%", "%");
                    }
                    else
                    {
                        sOperator = "=";
                    }

                    if (p_bCaseInSens == false)
                    {
                        sSQL = " AND *.CITY " + sOperator + "'" + p_sCity + "'";
                    }
                    else
                    {
                        sSQL = " AND UPPER(*.CITY) " + sOperator + "'" + p_sCity.ToUpper() + "'";
                    }
                }

                if (p_sZip.Trim() != string.Empty)
                {
                    if (p_sZip.IndexOf("*", 0) > -1)
                    {
                        sOperator = "LIKE ";
                        p_sZip = p_sZip.Replace("*", "%").Replace("%%", "%");
                    }
                    else
                    {
                        sOperator = "=";
                    }

                    if (p_bCaseInSens == false)
                    {
                        sSQL = sSQL + " AND *.ZIP_CODE " + sOperator + "'" + p_sZip + "'";
                    }
                    else
                    {
                        sSQL = sSQL + " AND UPPER(*.ZIP_CODE) " + sOperator + "'" + p_sZip.ToUpper() + "'";
                    }
                }

                if (p_lState > 0)
                {
                    sSQL = sSQL + " AND *.STATE_ID =" + p_lState;
                }

                switch (p_sLevel)
                {
                    case "GRID_VIEW":
                        sSQL = sSQL.Replace("*.", string.Empty);
                        break;
                    case CLIENT:
                        sSQL = sSQL.Replace("*", "H");
                        break;
                    case COMPANY:
                        sSQL = sSQL.Replace("*", "G");
                        break;
                    case OPERATION:
                        sSQL = sSQL.Replace("*", "F");
                        break;
                    case REGION:
                        sSQL = sSQL.Replace("*", "E");
                        break;
                    case DIVISION:
                        sSQL = sSQL.Replace("*", "D");
                        break;
                    case LOCATION:
                        sSQL = sSQL.Replace("*", "C");
                        break;
                    case FACILITY:
                        sSQL = sSQL.Replace("*", "B");
                        break;
                    case DEPARTMENT:
                        sSQL = sSQL.Replace("*", "B1");
                        break;
                }
            }
            catch (Exception p_objEx)
            {
                throw p_objEx;
            }

            return sSQL;
        }

        /// <summary>
        /// Gets the SQL for level.
        /// </summary>
        /// <param name="p_sSql">The SQL.</param>
        /// <param name="p_sTreeNode">The tree node.</param>
        /// <param name="p_lNode">The node.</param>
        /// <returns>the string value.</returns>
        private string GetSqlForLevel(string p_sSql, string p_sTreeNode, long p_lNode)
        {
            return this.GetSqlForLevel(p_sSql, p_sTreeNode, p_lNode, string.Empty);
        }

        /// <summary>
        /// Gets the SQL for level overloaded method.
        /// </summary>
        /// <param name="p_sSql">The SQL.</param>
        /// <param name="p_sTreeNode">The tree node.</param>
        /// <param name="p_lNode">The node.</param>
        /// <param name="p_sAliasName">Name of the alias.</param>
        /// <returns>the string value.</returns>
        private string GetSqlForLevel(string p_sSql, string p_sTreeNode, long p_lNode, string p_sAliasName)
        {
            string sTableName = string.Empty;

            try
            {
                if (p_sAliasName == string.Empty)
                {
                    sTableName = "A";
                }
                else
                {
                    sTableName = p_sAliasName;
                }

                switch (p_sTreeNode)
                {
                    case CLIENT:
                        p_sSql = p_sSql + " AND H.ENTITY_ID=" + p_lNode;
                        break;
                    case COMPANY:
                        p_sSql = p_sSql + " AND G.ENTITY_ID=" + p_lNode;
                        break;
                    case OPERATION:
                        p_sSql = p_sSql + " AND F.ENTITY_ID=" + p_lNode;
                        break;
                    case REGION:
                        p_sSql = p_sSql + " AND E.ENTITY_ID=" + p_lNode;
                        break;
                    case DIVISION:
                        p_sSql = p_sSql + " AND D.ENTITY_ID=" + p_lNode;
                        break;
                    case LOCATION:
                        p_sSql = p_sSql + " AND C.ENTITY_ID=" + p_lNode;
                        break;
                    case FACILITY:
                        p_sSql = p_sSql + " AND B.ENTITY_ID=" + p_lNode;
                        break;
                    case DEPARTMENT:
                        p_sSql = p_sSql + " AND B1.ENTITY_ID=" + p_lNode;
                        break;
                }
            }
            catch (Exception p_objException)
            {
                throw p_objException;
            }

            return p_sSql;
        }

        /// <summary>
        /// Fetches the level of the Org Hierarchy
        /// </summary>
        /// <param name="p_sNodCat">Level</param>
        /// <returns>Level depending upon the given parameter</returns>
        private static int GetLevel(string p_sNodCat)
        {
            switch (p_sNodCat.ToUpper())
            {
                case CLIENT:
                    return 1;
                case COMPANY:
                    return 2;
                case OPERATION:
                    return 3;
                case REGION:
                    return 4;
                case DIVISION:
                    return 5;
                case LOCATION:
                    return 6;
                case FACILITY:
                    return 7;
                case DEPARTMENT:
                    return 8;
                default:
                    return 1;
            }
        }

        /// <summary>
        ///  used to get appended SQL query.
        /// </summary>
        /// <param name="p_sCode">the p_sCode.</param>
        /// <param name="p_sTname">the p_sTname.</param>
        /// <param name="sSystemDate">the sSystemDate.</param>
        /// <param name="sClaimDate">the sClaimDate.</param>
        /// <param name="sEventDate">the sEventDate.</param>
        /// <param name="sPolicyDate">the sPolicyDate.</param>
        /// <returns>the string value.</returns>
        private string GetTriggerSQL(string p_sCode, string p_sTname, string sSystemDate, string sClaimDate, string sEventDate, string sPolicyDate)
        {
            string sSQL = string.Empty;
            try
            {
                if (string.Compare(p_sCode, string.Empty, true) != 0)
                {
                    p_sCode = p_sCode + ".";
                }

                switch (p_sTname.ToUpper())
                {
                    case "":
                    case "NOTHING":
                        sSQL = " AND ((" + p_sCode + "TRIGGER_DATE_FIELD IS NULL OR " + p_sCode + "TRIGGER_DATE_FIELD = 'NULL') "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE IS NULL) "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE<='" + sSystemDate + "' AND " + p_sCode + "EFF_END_DATE IS NULL) "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE>='" + sSystemDate + "') "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE<='" + sSystemDate + "' AND " + p_sCode + "EFF_END_DATE>='" + sSystemDate + "') "
                            + " OR " + p_sCode + "TRIGGER_DATE_FIELD NOT IN ('SYSTEM_DATE'))";
                        break;
                    case CLAIM:
                    case "CLAIMGC":
                    case "CLAIMWC":
                    case "CLAIMVA":
                    case "CLAIMDI":
                    case "CLAIMHC":
                    case "CLAIMLC":
                        sSQL = " AND ((" + p_sCode + "TRIGGER_DATE_FIELD IS NULL OR " + p_sCode + "TRIGGER_DATE_FIELD = 'NULL') "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE IS NULL)"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND " + p_sCode + "EFF_START_DATE<='" + sEventDate + "' AND " + p_sCode + "EFF_END_DATE IS NULL)"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE>='" + sEventDate + "')"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND " + p_sCode + "EFF_START_DATE<='" + sEventDate + "' AND " + p_sCode + "EFF_END_DATE>='" + sEventDate + "')"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE IS NULL) "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND " + p_sCode + "EFF_START_DATE<='" + sClaimDate + "' AND " + p_sCode + "EFF_END_DATE IS NULL) "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE>='" + sClaimDate + "') "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND " + p_sCode + "EFF_START_DATE<='" + sClaimDate + "' AND " + p_sCode + "EFF_END_DATE>='" + sClaimDate + "') "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE IS NULL) "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE<='" + sSystemDate + "' AND " + p_sCode + "EFF_END_DATE IS NULL) "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE>='" + sSystemDate + "') "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE<='" + sSystemDate + "' AND " + p_sCode + "EFF_END_DATE>='" + sSystemDate + "'))";
                        break;
                    case EVENT:

                        sSQL = " AND ((" + p_sCode + "TRIGGER_DATE_FIELD IS NULL OR " + p_sCode + "TRIGGER_DATE_FIELD = 'NULL') "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE IS NULL)"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND " + p_sCode + "EFF_START_DATE<='" + sEventDate + "' AND " + p_sCode + "EFF_END_DATE IS NULL)"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE>='" + sEventDate + "')"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND " + p_sCode + "EFF_START_DATE<='" + sEventDate + "' AND " + p_sCode + "EFF_END_DATE>='" + sEventDate + "')"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE IS NULL)"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE<='" + sSystemDate + "' AND " + p_sCode + "EFF_END_DATE IS NULL)"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE>='" + sSystemDate + "')"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE<='" + sSystemDate + "' AND " + p_sCode + "EFF_END_DATE>='" + sSystemDate + "'))";
                        break;
                    case POLICYENH:
                    case POLICY:

                        sSQL = " AND ((" + p_sCode + "TRIGGER_DATE_FIELD IS NULL OR " + p_sCode + "TRIGGER_DATE_FIELD = 'NULL') "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD LIKE '%POLICY.EFFECTIVE_DATE%' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE IS NULL) "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD LIKE '%POLICY.EFFECTIVE_DATE%' AND " + p_sCode + "EFF_START_DATE<='" + sPolicyDate + "' AND " + p_sCode + "EFF_END_DATE IS NULL) "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD LIKE '%POLICY.EFFECTIVE_DATE%' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE>='" + sPolicyDate + "')"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD LIKE '%POLICY.EFFECTIVE_DATE%' AND " + p_sCode + "EFF_START_DATE<='" + sPolicyDate + "' AND " + p_sCode + "EFF_END_DATE>='" + sPolicyDate + "')"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE IS NULL)"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE<='" + sSystemDate + "' AND " + p_sCode + "EFF_END_DATE IS NULL)"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE>='" + sSystemDate + "')"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE<='" + sSystemDate + "' AND " + p_sCode + "EFF_END_DATE>='" + sSystemDate + "'))";
                        break;
                }
            }
            catch
            {
                throw;
            }

            return sSQL;
        }

        /// <summary>
        /// Appends the date trigger SQL.
        /// </summary>
        /// <param name="p_sSql">SQL to be modified</param>
        /// <param name="p_sNodcat">Node category</param>
        /// <returns>Updated SQL string</returns>
        private string AppendDateTriggerSql(string p_sSql, string p_sNodcat, string sTableName, string sSystemDate, string sClaimDate, string sEventDate, string sPolicyDate)
        {
            string sSql = string.Empty;
            try
            {
                switch (p_sNodcat)
                {
                    case CLIENT:
                        sSql = sSql + this.GetTriggerSQL("H", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                        break;
                    case COMPANY:
                        sSql = this.GetTriggerSQL("G", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                            + this.GetTriggerSQL("H", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                        break;
                    case OPERATION:
                        sSql = this.GetTriggerSQL("F", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                            + this.GetTriggerSQL("G", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                            + this.GetTriggerSQL("H", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                        break;
                    case REGION:
                        sSql = this.GetTriggerSQL("E", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                            + this.GetTriggerSQL("F", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                            + this.GetTriggerSQL("G", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                            + this.GetTriggerSQL("H", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                        break;
                    case DIVISION:
                        sSql = this.GetTriggerSQL("D", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                            + this.GetTriggerSQL("E", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                            + this.GetTriggerSQL("F", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                            + this.GetTriggerSQL("G", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                            + this.GetTriggerSQL("H", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                        break;
                    case LOCATION:
                        sSql = this.GetTriggerSQL("C", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                         + this.GetTriggerSQL("D", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                         + this.GetTriggerSQL("E", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                         + this.GetTriggerSQL("F", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                         + this.GetTriggerSQL("G", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                         + this.GetTriggerSQL("H", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                        break;
                    case FACILITY:
                        sSql = this.GetTriggerSQL("B", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                         + this.GetTriggerSQL("C", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                         + this.GetTriggerSQL("D", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                         + this.GetTriggerSQL("E", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                         + this.GetTriggerSQL("F", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                         + this.GetTriggerSQL("G", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                         + this.GetTriggerSQL("H", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                        break;
                    case DEPARTMENT:
                    case ALL:
                        sSql = this.GetTriggerSQL("B1", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                            + this.GetTriggerSQL("B", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                            + this.GetTriggerSQL("C", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                            + this.GetTriggerSQL("D", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                            + this.GetTriggerSQL("E", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                            + this.GetTriggerSQL("F", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                            + this.GetTriggerSQL("G", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate)
                            + this.GetTriggerSQL("H", sTableName, sSystemDate, sClaimDate, sEventDate, sPolicyDate);
                        break;
                }

                p_sSql = p_sSql + sSql;
            }
            catch (Exception p_objException)
            {
                throw p_objException;
            }

            return p_sSql;
        }

        /// <summary>
        /// Method to fetch organisation sorting order.
        /// </summary>
        /// <param name="sortId">sort id.</param>
        /// <param name="systemSettings">the SystemSettings.</param>
        /// <returns>the string value.</returns>
        private string GetOrgSortingOrder(int sortId, SysSettings systemSettings)
        {
            string returnValue = string.Empty;

            switch (sortId)
            {
                case 1:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                        ? " ORDER BY UPPER(ENTITY_ID) ASC"
                        : " ORDER BY ENTITY_ID ASC";
                    break;
                case 2:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                        ? " ORDER BY UPPER(ENTITY_TABLE_ID) ASC"
                        : " ORDER BY ENTITY_TABLE_ID ASC";
                    break;
                case 3:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                        ? " ORDER BY UPPER(ABBREVIATION) ASC"
                        : " ORDER BY ABBREVIATION ASC";
                    break;
                case 4:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ABBREVIATION) ASC, UPPER(LAST_NAME) ASC"
                      : " ORDER BY ABBREVIATION ASC, LAST_NAME ASC";
                    break;
                case 5:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                       ? " ORDER BY UPPER(ADDR1) ASC"
                       : " ORDER BY ADDR1 ASC";
                    break;
                case 6:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                       ? " ORDER BY UPPER(ADDR2) ASC"
                       : " ORDER BY ADDR2 ASC";
                    break;
                case 7:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(CITY) ASC"
                      : " ORDER BY CITY ASC";
                    break;
                case 8:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(STATE_ID) ASC"
                      : " ORDER BY STATE_ID ASC";
                    break;
                case 9:

                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ZIP_CODE) ASC"
                      : " ORDER BY ZIP_CODE ASC";
                    break;
                case 10:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(COUNTRY_CODE) ASC"
                      : " ORDER BY COUNTRY_CODE ASC";
                    break;
                case 11:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(DELETED_FLAG) ASC"
                      : " ORDER BY DELETED_FLAG ASC";
                    break;
                case 12:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(EFFECTIVE_DATE) ASC"
                      : " ORDER BY EFFECTIVE_DATE ASC";
                    break;
                case 13:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(EXPIRATION_DATE) ASC"
                      : " ORDER BY EXPIRATION_DATE ASC";
                    break;
                case 14:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ADDED_BY_USER) ASC"
                      : " ORDER BY ADDED_BY_USER ASC";
                    break;
                case 15:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(UPDATED_BY_USER) ASC"
                      : " ORDER BY UPDATED_BY_USER ASC";
                    break;
                case 16:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(DTTM_RCD_ADDED) ASC"
                      : " ORDER BY DTTM_RCD_ADDED ASC";
                    break;
                case 17:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(DTTM_RCD_LAST_UPD) ASC"
                      : " ORDER BY DTTM_RCD_LAST_UPD ASC";
                    break;
                case 18:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ENTITY_ID) DESC"
                      : " ORDER BY ENTITY_ID DESC";
                    break;
                case 19:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ENTITY_TABLE_ID) DESC"
                      : " ORDER BY ENTITY_TABLE_ID DESC";
                    break;
                case 20:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ABBREVIATION) DESC"
                      : " ORDER BY ABBREVIATION DESC";
                    break;
                case 21:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ABBREVIATION) DESC, UPPER(LAST_NAME) DESC"
                      : " ORDER BY ABBREVIATION DESC, LAST_NAME DESC";
                    break;
                case 22:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ADDR1) DESC"
                      : " ORDER BY ADDR1 DESC";
                    break;
                case 23:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ADDR2) DESC"
                      : " ORDER BY ADDR2 DESC";
                    break;
                case 24:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(CITY) DESC"
                      : " ORDER BY CITY DESC";
                    break;
                case 25:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(STATE_ID) DESC"
                      : " ORDER BY STATE_ID DESC";
                    break;
                case 26:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ZIP_CODE) DESC"
                      : " ORDER BY ZIP_CODE DESC";
                    break;
                case 27:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(COUNTRY_CODE) DESC"
                      : " ORDER BY COUNTRY_CODE DESC";
                    break;
                case 28:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(DELETED_FLAG) DESC"
                      : " ORDER BY DELETED_FLAG DESC";
                    break;
                case 29:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(EFFECTIVE_DATE) DESC"
                      : " ORDER BY EFFECTIVE_DATE DESC";
                    break;
                case 30:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(EXPIRATION_DATE) DESC"
                      : " ORDER BY EXPIRATION_DATE DESC";
                    break;
                case 31:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ADDED_BY_USER) DESC"
                      : " ORDER BY ADDED_BY_USER DESC";
                    break;
                case 32:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(UPDATED_BY_USER) DESC"
                      : " ORDER BY UPDATED_BY_USER DESC";
                    break;
                case 33:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(DTTM_RCD_ADDED) DESC"
                      : " ORDER BY DTTM_RCD_ADDED DESC";
                    break;
                case 34:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(DTTM_RCD_LAST_UPD) DESC"
                      : " ORDER BY DTTM_RCD_LAST_UPD DESC";
                    break;
                default:
                    returnValue = " ORDER BY ABBREVIATION ASC ";
                    break;
            }

            return returnValue;
        }

        /// <summary>
        /// Used to Set Effective Date.
        /// </summary>
        /// <param name="p_sTableName">the p_sTableName.</param>
        /// <param name="p_lRowId">the p_lRowId.</param>
        private void SetEffectiveDate(string p_sTableName, long p_lRowId)
        {
            string sSql = string.Empty;
            DbReader objReader = null;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                switch (p_sTableName.ToUpper())
                {
                    case EVENT:
                        sSql = "SELECT DATE_OF_EVENT FROM EVENT WHERE EVENT_ID= ~p_lRowId1~";

                        if (string.Compare(this.m_sEventDate, string.Empty, true) == 0)
                        {
                            dictParams.Add("p_lRowId1", p_lRowId);
                            objReader = DbFactory.ExecuteReader(this.m_sConnectionString, sSql, dictParams);
                            dictParams.Clear();

                            if (objReader != null)
                            {
                                if (objReader.Read())
                                {
                                    this.m_sEventDate = Convert.ToString(objReader.GetValue("date_of_event"));
                                }
                            }
                        }

                        break;

                    case POLICYENH:
                        if (string.Compare(this.m_sPolicyDate, string.Empty, true) == 0)
                        {
                            sSql = "SELECT EFFECTIVE_DATE FROM POLICY_X_TERM_ENH WHERE POLICY_ID= ~p_lRowId2~ ORDER BY TERM_ID DESC";
                            dictParams.Add("p_lRowId2", p_lRowId);
                            objReader = DbFactory.ExecuteReader(this.m_sConnectionString, sSql, dictParams);
                            dictParams.Clear();

                            if (objReader != null)
                            {
                                if (objReader.Read())
                                {
                                    this.m_sPolicyDate = Convert.ToString(objReader.GetValue("EFFECTIVE_DATE"));
                                }
                            }
                        }

                        break;
                    case POLICY:
                        if (string.Compare(this.m_sPolicyDate, string.Empty, true) == 0)
                        {

                            sSql = "SELECT EFFECTIVE_DATE FROM POLICY WHERE POLICY_ID= ~p_lRowId3~";
                            dictParams.Add("p_lRowId3", p_lRowId);
                            objReader = DbFactory.ExecuteReader(this.m_sConnectionString, sSql, dictParams);
                            dictParams.Clear();

                            if (objReader != null)
                            {
                                if (objReader.Read())
                                {
                                    this.m_sPolicyDate = Convert.ToString(objReader.GetValue("EFFECTIVE_DATE"));
                                }
                            }
                        }

                        break;

                    case CLAIM:
                    case "CLAIMGC":
                    case "CLAIMWC":
                    case "CLAIMVA":
                    case "CLAIMDI":
                    case "CLAIMHC":
                    case "CLAIMLC":
                        sSql = "SELECT A.DATE_OF_CLAIM,B.DATE_OF_EVENT FROM CLAIM A,EVENT B WHERE A.EVENT_ID=B.EVENT_ID AND A.CLAIM_ID= ~p_lRowId4~";

                        if ((string.Compare(this.m_sEventDate, string.Empty, true) == 0) && (string.Compare(this.m_sClaimDate, string.Empty, true) == 0))
                        {
                            dictParams.Add("p_lRowId4", p_lRowId);
                            objReader = DbFactory.ExecuteReader(this.m_sConnectionString, sSql, dictParams);
                            dictParams.Clear();

                            if (objReader != null)
                            {
                                if (objReader.Read())
                                {
                                    this.m_sClaimDate = Convert.ToString(objReader.GetValue("DATE_OF_CLAIM"));
                                    this.m_sEventDate = Convert.ToString(objReader.GetValue("DATE_OF_EVENT"));
                                }
                            }
                        }

                        break;
                }

                this.m_sSystemDate = Conversion.GetDate(DateTime.Now.ToShortDateString());
            }
            catch (Exception ex)
            {
                throw ex;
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
        }

        /// <summary>
        /// Used to Set Effective Date.
        /// </summary>
        /// <param name="entity_id">the entity_id.</param>
        /// <returns>0 or 1.</returns>
        private int GetEntityTableId(int entity_id)
        {
            string sSql = string.Empty;
            int tableID = default(int);
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                sSql = "SELECT ENTITY_TABLE_ID FROM ENTITY WHERE ENTITY_ID= ~entity_id~";

                dictParams.Add("entity_id", entity_id);
                using (DbReader reader = DbFactory.ExecuteReader(this.m_sConnectionString, sSql, dictParams))
                {
                    dictParams.Clear();
                    if (reader != null)
                    {
                        if (reader.Read())
                        {
                            tableID = reader.GetInt32("ENTITY_TABLE_ID");
                        }
                    }
                }

                return tableID;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private OrganizationHierarchy MakeJSON(DataSet p_objDtSet, string p_sNodeCat, string p_sErrorMessage, bool isLookup, int allowedLevel, long rootLoadToLevel = -1)
        {
            IEnumerable<OrgHierarchyElement> root = new List<OrgHierarchyElement>();
            OrganizationHierarchy orghStructure = new OrganizationHierarchy();
            orghStructure.Client = new List<OrgHierarchyElement>();
            int nodeCatTableId = default(int);
            try
            {
                if (p_objDtSet.Tables[0].Rows.Count > 0)
                {
                    long rootClientId = default(long);
                    nodeCatTableId = this.GetCodeTableId(p_sNodeCat);
                    DataTable table = p_objDtSet.Tables[0];
                    List<OrgHierarchyElement> rows = table.AsEnumerable().Select(row => new OrgHierarchyElement
                    {
                        Id = Conversion.ConvertObjToInt64(row["ENTITY_ID"], this.ClientId),
                        LastName = Conversion.ConvertObjToStr(row["LastName"]),
                        Text = string.Format("{0}{1}", string.IsNullOrEmpty(Conversion.ConvertObjToStr(row["ABBREVIATION"])) ? string.Empty : Conversion.ConvertObjToStr(row["ABBREVIATION"]) + " - ", Conversion.ConvertObjToStr(row["LastName"])),
                        ParentId = Conversion.ConvertObjToInt64(row["PARENT_EID"], this.ClientId),
                        EntityTableId = Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.ClientId),
                        SystemTableName = Conversion.ConvertObjToStr(row["SYSTEM_TABLE_NAME"]),
                        Code = this.GetCode(Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.ClientId)),
                        Level = this.GetLevel(Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.ClientId)),
                        Children = Conversion.ConvertObjToInt64(row["ENTITY_TABLE_ID"], ClientId) >= nodeCatTableId,
                    }).ToList();

                    orghStructure.Client = rows.GenerateTree(c => c.Id, c => c.ParentId, nodeCatTableId, isLookup, allowedLevel, rootLoadToLevel, rootClientId);
                    orghStructure.Selectedlevel = p_sNodeCat;
                    orghStructure.FilterSelected = this.m_sFilter;
                }
                else
                {
                    orghStructure.ErrorText = p_sErrorMessage;
                }

                return orghStructure;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private CustomOrganizationHierarchy MakeJSONCustom(long entityid, int entityTableId, DataSet p_objDtSet, string p_sErrorMessage, bool isLookup, int allowedLevel, long rootLoadToLevel = -1)
        {
            IEnumerable<OrgHierarchyElement> root = new List<OrgHierarchyElement>();
            CustomOrganizationHierarchy orghStructure = new CustomOrganizationHierarchy();
            orghStructure.Data = new List<OrgHierarchyElement>();
            int nodeCatTableId = default(int);
            try
            {
                if (p_objDtSet.Tables[0].Rows.Count > 0)
                {
                    long rootClientId = default(long);
                    nodeCatTableId = entityTableId;
                    DataTable table = p_objDtSet.Tables[0];
                    List<OrgHierarchyElement> rows = table.AsEnumerable().Select(row => new OrgHierarchyElement
                    {
                        Id = Conversion.ConvertObjToInt64(row["ENTITY_ID"], this.ClientId),
                        LastName = Conversion.ConvertObjToStr(row["LastName"]),
                        Text = string.Format("{0}{1}", string.IsNullOrEmpty(Conversion.ConvertObjToStr(row["ABBREVIATION"])) ? string.Empty : Conversion.ConvertObjToStr(row["ABBREVIATION"]) + " - ", Conversion.ConvertObjToStr(row["LastName"])),
                        ParentId = Conversion.ConvertObjToInt64(row["PARENT_EID"], this.ClientId),
                        EntityTableId = Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.ClientId),
                        SystemTableName = Conversion.ConvertObjToStr(row["SYSTEM_TABLE_NAME"]),
                        Code = this.GetCode(Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.ClientId)),
                        Level = this.GetLevel(Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.ClientId)),
                        Children = Conversion.ConvertObjToInt64(row["ENTITY_TABLE_ID"], this.ClientId) >= nodeCatTableId,
                    }).ToList();
                    orghStructure.Data = rows.GenerateTreeCustom(c => c.Id, c => c.ParentId, nodeCatTableId, isLookup, allowedLevel, rootLoadToLevel, rootClientId, entityid);
                    orghStructure.FilterSelected = this.m_sFilter;
                }
                else
                {
                    orghStructure.ErrorText = p_sErrorMessage;
                }

                return orghStructure;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private int GetCodeTableId(string nodeCat)
        {
            int returnValue = 1012;
            switch (nodeCat)
            {
                case "C":
                    returnValue = 1005;
                    break;
                case "CO":
                    returnValue = 1006;
                    break;
                case "O":
                    returnValue = 1007;
                    break;
                case "R":
                    returnValue = 1008;
                    break;
                case "D":
                    returnValue = 1009;
                    break;
                case "L":
                    returnValue = 1010;
                    break;
                case "F":
                    returnValue = 1011;
                    break;
                case "DT":
                    returnValue = 1012;
                    break;
            }

            return returnValue;
        }

        private string GetCode(int tableId)
        {
            string code = string.Empty;
            switch (tableId)
            {
                case 1005:
                    code = "C";
                    break;
                case 1006:
                    code = "CO";
                    break;
                case 1007:
                    code = "O";
                    break;
                case 1008:
                    code = "R";
                    break;
                case 1009:
                    code = "D";
                    break;
                case 1010:
                    code = "L";
                    break;
                case 1011:
                    code = "F";
                    break;
                case 1012:
                    code = "DT";
                    break;
                default:
                    code = "DT";
                    break;
            }

            return code;
        }

        private string GetLevel(int tableId)
        {
            string level = string.Empty;
            switch (tableId)
            {
                case 1005:
                    level = "1";
                    break;
                case 1006:
                    level = "2";
                    break;
                case 1007:
                    level = "3";
                    break;
                case 1008:
                    level = "4";
                    break;
                case 1009:
                    level = "5";
                    break;
                case 1010:
                    level = "6";
                    break;
                case 1011:
                    level = "7";
                    break;
                case 1012:
                    level = "8";
                    break;
                default:
                    level = "8";
                    break;
            }

            return level;
        }

        private OrganizationHierarchy OpenToThisLevel(long iMax_Number_Item, string p_sNodCat, long p_lLevel, string p_sTableName, long p_lRowId, bool isLookup, int allowedLevel, long rootLoadToLevel = -1)
        {
            OrganizationHierarchy objOrg = null;
            DataSet objDataSet = null;
            bool bFirstTime = true;
            string p_sErrorMessage = string.Empty;
            int iCount = 0;
            try
            {
                this.m_lLevel = p_lLevel;
                this.m_sNodCat = p_sNodCat;
                this.m_sTable = p_sTableName;
                this.m_lRowId = p_lRowId;

                while (bFirstTime)
                {
                    if (string.Compare(p_sTableName, string.Empty, true) != 0 && string.Compare(p_sTableName, "nothing", true) != 0)
                    {
                        if (p_lRowId != 0)
                        {
                            this.SetEffectiveDate(p_sTableName, p_lRowId);
                        }
                        else
                        {
                            this.m_sSystemDate = Conversion.GetDate(DateTime.Now.ToShortDateString());
                        }
                    }

                    if (string.Compare(this.m_sNodCat, string.Empty, true) != 0)
                    {
                        objDataSet = this.GetTreeLevelWiseData(this.m_sConnectionString, this.m_sNodCat, this.IsBesEnabled, this.m_lUserId, p_sTableName, this.m_sFilter, this.m_sSystemDate, this.m_sClaimDate, this.m_sEventDate, this.m_sPolicyDate, this.ClientId, this.sqlParameters);
                        iCount = objDataSet.Tables[0].Rows.Count;

                        if (iCount > iMax_Number_Item)
                        {
                            if (bFirstTime)
                            {
                                p_sErrorMessage = Globalization.GetString("OrgHierarchy.TooManyNodes", this.ClientId);
                                this.m_bIsError = true;
                            }

                            objDataSet.Clear();
                            this.GetOrgPreferenceXml(p_sNodCat, false);
                        }

                        bFirstTime = false;
                    }
                }

                objOrg = this.MakeJSON(objDataSet, this.m_sNodCat, p_sErrorMessage, isLookup, allowedLevel, rootLoadToLevel);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (objDataSet != null)
                {
                    objDataSet.Dispose();
                }
            }

            return objOrg;
        }

        private CustomOrganizationHierarchy OpenToThisLevelCustom(int entityid, long p_lLevel, string p_sTableName, long p_lRowId, bool IsLookup, int allowedLevel, long maximumNumberItem, long rootLoadToLevel = -1)
        {
            CustomOrganizationHierarchy objOrg = null;
            bool bFirstTime = true;
            string p_sErrorMessage = string.Empty;
            int entityTableId = 0;
            try
            {
                this.m_lLevel = p_lLevel;
                this.m_sTable = p_sTableName;
                this.m_lRowId = p_lRowId;
                entityTableId = this.GetEntityTableId(entityid);
                using (DataSet objDataSet = this.GetTreeLevelWiseDataCustom(entityTableId, this.m_sConnectionString, this.IsBesEnabled, this.m_lUserId, p_sTableName, this.m_sFilter, this.m_sSystemDate, this.m_sClaimDate, this.m_sEventDate, this.m_sPolicyDate, this.ClientId, this.sqlParameters))
                {
                    if (objDataSet.Tables[0].Rows.Count > maximumNumberItem)
                    {
                        if (bFirstTime)
                        {
                            p_sErrorMessage = Globalization.GetString("OrgHierarchy.TooManyNodes", this.ClientId);
                            this.m_bIsError = true;
                        }

                        objDataSet.Clear();
                    }

                    objOrg = this.MakeJSONCustom(Convert.ToInt64(entityid), entityTableId, objDataSet, p_sErrorMessage, IsLookup, allowedLevel, rootLoadToLevel);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return objOrg;
        }

        /// <summary>
        /// used to get Get OrgPreference Xml.
        /// </summary>
        /// <param name="sNodeCat">Node Cat.</param>
        /// <returns>0 or 1.</returns>
        private int GetOrgPreferenceXml(string sNodeCat, bool bLoadLevel)
        {
            int iPrefXml = 0;
            string sSql = string.Empty;
            string sXml = string.Empty;
            XmlElement objElem = null;
            XmlDocument objPrefXml = null;
            XmlElement objNewElem = null;
            try
            {
                objPrefXml = new XmlDocument();
                if (this.m_bIsError == false)
                {
                    this.m_sNodCat = sNodeCat;
                }

                sXml = this.GetUserPrefXml(this.m_sConnectionString, this.m_lUserId);
                if (string.Compare(sXml, string.Empty, true) != 0)
                {
                    try
                    {
                        objPrefXml.LoadXml(sXml);
                    }
                    catch (Exception)
                    {
                        this.DeleteUserPrefXML(this.m_sConnectionString, this.m_lUserId);

                        sXml = string.Empty;
                    }
                }

                if (string.Compare(this.m_sNodCat, string.Empty, true) == 0)
                {
                    // coming from database
                    if (string.Compare(sXml, string.Empty, true) != 0)
                    {
                        objElem = (XmlElement)objPrefXml.SelectSingleNode("//OrgViewNet");
                        if (objElem != null)
                        {
                            this.m_sNodCat = objElem.GetAttribute("vid");
                            if (string.IsNullOrWhiteSpace(this.m_sFilter) || string.Compare(this.m_sFilter, "0", true) == 0)
                            {
                                this.m_sFilter = objElem.GetAttribute("filter");
                            }

                            iPrefXml = 1;
                        }

                        if (string.Compare(this.m_sFilter, string.Empty, true) != 0)
                        {
                            objElem = (XmlElement)objPrefXml.SelectSingleNode("//OrgViewNet");
                            if (objElem != null)
                            {
                                objElem.SetAttribute("filter", this.m_sFilter);
                            }
                            else
                            {
                                objElem = (XmlElement)objPrefXml.SelectSingleNode("setting");
                                objNewElem = (XmlElement)objPrefXml.ImportNode(this.GetNewElement("OrgViewNet"), true);
                                objNewElem.SetAttribute("vid", this.m_sNodCat);
                                objNewElem.SetAttribute("filter", this.m_sFilter);
                                objElem.AppendChild(objNewElem);
                            }

                            sXml = objPrefXml.InnerXml;
                            if (!bLoadLevel)
                            {
                                this.UpdateUserPrefXML(this.m_sConnectionString, this.m_lUserId, sXml);
                            }
                        }

                        if (string.Compare(this.m_sNodCat, string.Empty, true) == 0)
                        {
                            this.m_sNodCat = "C";
                        }
                    }
                }
                else
                {
                    iPrefXml = 1;
                    if (sXml != string.Empty)
                    {
                        objElem = (XmlElement)objPrefXml.SelectSingleNode("//OrgViewNet");
                        if (objElem != null)
                        {
                            if (this.m_sFilter == string.Empty)
                            {
                                this.m_sFilter = objElem.GetAttribute("filter");
                            }

                            objElem.SetAttribute("vid", this.m_sNodCat);
                            objElem.SetAttribute("filter", this.m_sFilter);
                        }
                        else
                        {
                            objElem = (XmlElement)objPrefXml.SelectSingleNode("setting");
                            objNewElem = (XmlElement)objPrefXml.ImportNode(this.GetNewElement("OrgViewNet"), true);
                            objNewElem.SetAttribute("vid", this.m_sNodCat);
                            objNewElem.SetAttribute("filter", this.m_sFilter);
                            objElem.AppendChild(objNewElem);
                        }

                        sXml = objPrefXml.InnerXml;
                        if (!bLoadLevel)
                        {
                            this.UpdateUserPrefXML(this.m_sConnectionString, this.m_lUserId, sXml);
                        }
                    }
                    else
                    {
                        if (!bLoadLevel)
                        {
                            this.InsertUserPrefXML(this.m_sConnectionString, sXml, this.m_lUserId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return iPrefXml;
        }

        /// <summary>
        /// Creats a new XMLElement with the nodename passed as parameter.
        /// </summary>
        /// <param name="p_sNodeName">Node Name.</param>
        /// <returns>XML element to be added in the DOM.</returns>
        private XmlElement GetNewElement(string p_sNodeName)
        {
            this.m_objXDoc = new XmlDocument();
            return this.m_objXDoc.CreateElement(p_sNodeName);
        }

        /// <summary>
        /// Gets the Org Hierarchy JSON.
        /// </summary>
        /// <param name="s_sql">The SQL.</param>
        /// <param name="p_sNodcat">The nodcat.</param>
        /// <param name="entityId">The entity identifier.</param>
        /// <returns>list of Organisation Hierarchy.</returns>
        private async Task<OrganizationHierarchy> GetJSONbyName(long iMax_Number_Item, string s_sql, string p_sNodcat, long entityId, bool isLookup, int allowedLevel)
        {
            int iNodeCount = 0;
            long lDepartment = 0;
            long lClientId = 0;
            long lCompanyId = 0;
            long lOperationId = 0;
            long lRegionId = 0;
            long lDivisionId = 0;
            long lLocationId = 0;
            long lFacilityId = 0;
            long lDepartmentId = 0;
            string sClientName = string.Empty;

            OrganizationHierarchy objOrg = null;
            try
            {
                objOrg = new OrganizationHierarchy();
                objOrg.Client = new List<OrgHierarchyElement>();

                this.m_bIsError = false;
                using (System.Data.Common.DbDataReader oDbReader = await DbFactory.ExecuteReaderAsync(this.m_sConnectionString, s_sql))
                {
                    if (oDbReader == null || !oDbReader.HasRows)
                    {
                        p_sNodcat = string.Empty;
                        this.m_sNodCat = p_sNodcat;
                        int iResult = this.GetOrgPreferenceXml(p_sNodcat, false);
                        objOrg = this.OpenToThisLevel(iMax_Number_Item, this.m_sNodCat, this.m_lLevel, this.m_sTable, this.m_lRowId, isLookup, allowedLevel);
                        objOrg.ErrorText = Globalization.GetString("OrgHierarchyNoSearch", this.ClientId, this.sLanguageCode);
                        return objOrg;
                    }
                    else
                    {
                        while (await oDbReader.ReadAsync())
                        {
                            switch (p_sNodcat)
                            {
                                case CLIENT:
                                    {
                                        lClientId = Convert.ToInt64(oDbReader["CID"]);
                                        OrgHierarchyElement objClient = this.GetClientJSON(ref iNodeCount, lClientId, ref sClientName, objOrg, oDbReader, isLookup, allowedLevel, this.ClientId, false);
                                        objClient.Children = true;
                                        objOrg.Selectedlevel = p_sNodcat;
                                    }

                                    break;
                                case COMPANY:
                                    {
                                        lClientId = Convert.ToInt64(oDbReader["CID"]);
                                        OrgHierarchyElement objClient = this.GetClientJSON(ref iNodeCount, lClientId, ref sClientName, objOrg, oDbReader, isLookup, allowedLevel, this.ClientId);
                                        objClient.Children = new List<OrgHierarchyElement>();
                                        lCompanyId = Convert.ToInt64(oDbReader["COID"]);
                                        OrgHierarchyElement objCompany = this.GetCompanyJSON(ref iNodeCount, lCompanyId, oDbReader, objClient, isLookup, allowedLevel, this.ClientId, false);
                                        objCompany.Children = true;
                                        objOrg.Selectedlevel = p_sNodcat;
                                    }

                                    break;
                                case OPERATION:
                                    {
                                        lClientId = Convert.ToInt64(oDbReader["CID"]);
                                        OrgHierarchyElement objClient = this.GetClientJSON(ref iNodeCount, lClientId, ref sClientName, objOrg, oDbReader, isLookup, allowedLevel, this.ClientId);

                                        lCompanyId = Convert.ToInt64(oDbReader["COID"]);
                                        OrgHierarchyElement objCompany = this.GetCompanyJSON(ref iNodeCount, lCompanyId, oDbReader, objClient, isLookup, allowedLevel, this.ClientId);

                                        lOperationId = Convert.ToInt64(oDbReader["OID"]);
                                        OrgHierarchyElement objOperation = this.GetOperationJSON(ref iNodeCount, lOperationId, oDbReader, objCompany, isLookup, allowedLevel, this.ClientId, false);
                                        objOperation.Children = true;

                                        objOrg.Selectedlevel = p_sNodcat;
                                    }

                                    break;
                                case REGION:
                                    {
                                        lClientId = Convert.ToInt64(oDbReader["CID"]);
                                        OrgHierarchyElement objClient = this.GetClientJSON(ref iNodeCount, lClientId, ref sClientName, objOrg, oDbReader, isLookup, allowedLevel, this.ClientId);

                                        lCompanyId = Convert.ToInt64(oDbReader["COID"]);
                                        OrgHierarchyElement objCompany = this.GetCompanyJSON(ref iNodeCount, lCompanyId, oDbReader, objClient, isLookup, allowedLevel, this.ClientId);

                                        lOperationId = Convert.ToInt64(oDbReader["OID"]);
                                        OrgHierarchyElement objOperation = this.GetOperationJSON(ref iNodeCount, lOperationId, oDbReader, objCompany, isLookup, allowedLevel, this.ClientId);

                                        lRegionId = Convert.ToInt64(oDbReader["RID"]);
                                        OrgHierarchyElement objRegion = this.GetRegionJSON(ref iNodeCount, lRegionId, oDbReader, objOperation, isLookup, allowedLevel, this.ClientId, false);
                                        objRegion.Children = true;
                                        objOrg.Selectedlevel = p_sNodcat;
                                    }

                                    break;
                                case DIVISION:
                                    {
                                        lClientId = Convert.ToInt64(oDbReader["CID"]);
                                        OrgHierarchyElement objClient = this.GetClientJSON(ref iNodeCount, lClientId, ref sClientName, objOrg, oDbReader, isLookup, allowedLevel, this.ClientId);

                                        lCompanyId = Convert.ToInt64(oDbReader["COID"]);
                                        OrgHierarchyElement objCompany = this.GetCompanyJSON(ref iNodeCount, lCompanyId, oDbReader, objClient, isLookup, allowedLevel, this.ClientId);

                                        lOperationId = Convert.ToInt64(oDbReader["OID"]);
                                        OrgHierarchyElement objOperation = this.GetOperationJSON(ref iNodeCount, lOperationId, oDbReader, objCompany, isLookup, allowedLevel, this.ClientId);

                                        lRegionId = Convert.ToInt64(oDbReader["RID"]);
                                        OrgHierarchyElement objRegion = this.GetRegionJSON(ref iNodeCount, lRegionId, oDbReader, objOperation, isLookup, allowedLevel, this.ClientId);

                                        lDivisionId = Convert.ToInt64(oDbReader["DID"]);
                                        OrgHierarchyElement objDivision = this.GetDivisionJSON(ref iNodeCount, lDivisionId, oDbReader, objRegion, isLookup, allowedLevel, this.ClientId, false);
                                        objDivision.Children = true;
                                        objOrg.Selectedlevel = p_sNodcat;
                                    }

                                    break;
                                case LOCATION:
                                    {
                                        lClientId = Convert.ToInt64(oDbReader["CID"]);
                                        OrgHierarchyElement objClient = this.GetClientJSON(ref iNodeCount, lClientId, ref sClientName, objOrg, oDbReader, isLookup, allowedLevel, this.ClientId);

                                        lCompanyId = Convert.ToInt64(oDbReader["COID"]);
                                        OrgHierarchyElement objCompany = this.GetCompanyJSON(ref iNodeCount, lCompanyId, oDbReader, objClient, isLookup, allowedLevel, this.ClientId);

                                        lOperationId = Convert.ToInt64(oDbReader["OID"]);
                                        OrgHierarchyElement objOperation = this.GetOperationJSON(ref iNodeCount, lOperationId, oDbReader, objCompany, isLookup, allowedLevel, this.ClientId);

                                        lRegionId = Convert.ToInt64(oDbReader["RID"]);
                                        OrgHierarchyElement objRegion = this.GetRegionJSON(ref iNodeCount, lRegionId, oDbReader, objOperation, isLookup, allowedLevel, this.ClientId);

                                        lDivisionId = Convert.ToInt64(oDbReader["DID"]);
                                        OrgHierarchyElement objDivision = this.GetDivisionJSON(ref iNodeCount, lDivisionId, oDbReader, objRegion, isLookup, allowedLevel, this.ClientId);

                                        lLocationId = Convert.ToInt64(oDbReader["LID"]);
                                        OrgHierarchyElement objLocation = this.GetLocationJSON(ref iNodeCount, lLocationId, oDbReader, objDivision, isLookup, allowedLevel, this.ClientId, false);
                                        objLocation.Children = true;
                                        objOrg.Selectedlevel = p_sNodcat;
                                    }

                                    break;
                                case FACILITY:
                                    {
                                        lClientId = Convert.ToInt64(oDbReader["CID"]);
                                        OrgHierarchyElement objClient = this.GetClientJSON(ref iNodeCount, lClientId, ref sClientName, objOrg, oDbReader, isLookup, allowedLevel, this.ClientId);

                                        lCompanyId = Convert.ToInt64(oDbReader["COID"]);
                                        OrgHierarchyElement objCompany = this.GetCompanyJSON(ref iNodeCount, lCompanyId, oDbReader, objClient, isLookup, allowedLevel, this.ClientId);

                                        lOperationId = Convert.ToInt64(oDbReader["OID"]);
                                        OrgHierarchyElement objOperation = this.GetOperationJSON(ref iNodeCount, lOperationId, oDbReader, objCompany, isLookup, allowedLevel, this.ClientId);

                                        lRegionId = Convert.ToInt64(oDbReader["RID"]);
                                        OrgHierarchyElement objRegion = this.GetRegionJSON(ref iNodeCount, lRegionId, oDbReader, objOperation, isLookup, allowedLevel, this.ClientId);

                                        lDivisionId = Convert.ToInt64(oDbReader["DID"]);
                                        OrgHierarchyElement objDivision = this.GetDivisionJSON(ref iNodeCount, lDivisionId, oDbReader, objRegion, isLookup, allowedLevel, this.ClientId);

                                        lLocationId = Convert.ToInt64(oDbReader["LID"]);
                                        OrgHierarchyElement objLocation = this.GetLocationJSON(ref iNodeCount, lLocationId, oDbReader, objDivision, isLookup, allowedLevel, this.ClientId);

                                        lFacilityId = Convert.ToInt64(oDbReader["FID"]);
                                        OrgHierarchyElement objFacility = this.GetFacilityJSON(ref iNodeCount, lFacilityId, oDbReader, objLocation, isLookup, allowedLevel, this.ClientId, false);
                                        objFacility.Children = true;
                                        objOrg.Selectedlevel = p_sNodcat;
                                    }

                                    break;
                                case DEPARTMENT:
                                case ALL:
                                    {
                                        lClientId = Convert.ToInt64(oDbReader["CID"]);
                                        OrgHierarchyElement objClient = this.GetClientJSON(ref iNodeCount, lClientId, ref sClientName, objOrg, oDbReader, isLookup, allowedLevel, this.ClientId);

                                        lCompanyId = Convert.ToInt64(oDbReader["COID"]);
                                        OrgHierarchyElement objCompany = this.GetCompanyJSON(ref iNodeCount, lCompanyId, oDbReader, objClient, isLookup, allowedLevel, this.ClientId);

                                        lOperationId = Convert.ToInt64(oDbReader["OID"]);
                                        OrgHierarchyElement objOperation = this.GetOperationJSON(ref iNodeCount, lOperationId, oDbReader, objCompany, isLookup, allowedLevel, this.ClientId);

                                        lRegionId = Convert.ToInt64(oDbReader["RID"]);
                                        OrgHierarchyElement objRegion = this.GetRegionJSON(ref iNodeCount, lRegionId, oDbReader, objOperation, isLookup, allowedLevel, this.ClientId);

                                        lDivisionId = Convert.ToInt64(oDbReader["DID"]);
                                        OrgHierarchyElement objDivision = this.GetDivisionJSON(ref iNodeCount, lDivisionId, oDbReader, objRegion, isLookup, allowedLevel, this.ClientId);

                                        lLocationId = Convert.ToInt64(oDbReader["LID"]);
                                        OrgHierarchyElement objLocation = this.GetLocationJSON(ref iNodeCount, lLocationId, oDbReader, objDivision, isLookup, allowedLevel, this.ClientId);

                                        lFacilityId = Convert.ToInt64(oDbReader["FID"]);
                                        OrgHierarchyElement objFacility = this.GetFacilityJSON(ref iNodeCount, lFacilityId, oDbReader, objLocation, isLookup, allowedLevel, this.ClientId);

                                        lDepartmentId = Convert.ToInt64(oDbReader["DTID"]);
                                        if (lDepartmentId != lDepartment || lDepartmentId == 0)
                                        {
                                            OrgHierarchyElement objDepartment = new OrgHierarchyElement();
                                            objDepartment.Text = (oDbReader["DT_NAME"].ToString() != string.Empty && oDbReader["DT_NAME"].ToString() != null) ?
                                                                      oDbReader["DT_AB"].ToString() + "-" + oDbReader["DT_NAME"].ToString() : NO_ENTITY;
                                            objDepartment.Code = "DT";
                                            objDepartment.Id = Conversion.ConvertObjToInt64(oDbReader["DTID"].ToString(), this.ClientId); ;
                                            objDepartment.Children = null;
                                            iNodeCount = iNodeCount + 1;
                                            objFacility.Children.Add(objDepartment);
                                        }

                                        objOrg.Selectedlevel = p_sNodcat;
                                    }

                                    break;
                            }

                            // if Org tree contains node more than 3500 then add result too large attribute
                            if (iNodeCount > iMax_Number_Item)
                            {
                                this.m_sNodCat = "C";
                                int iResult = this.GetOrgPreferenceXml(this.m_sNodCat, false);
                                objOrg = this.OpenToThisLevel(iMax_Number_Item, "C", this.m_lLevel, string.Empty, 0, isLookup, allowedLevel);
                                objOrg.ErrorText = Globalization.GetString("OrgHierarchy.TooManyItems", this.ClientId);
                                return objOrg;
                            }
                        }
                    }
                }

                return objOrg;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Gets the facility json.
        /// </summary>
        /// <param name="iNodeCount">The node count.</param>
        /// <param name="lFacilityId">The facility identifier.</param>
        /// <param name="oDbReader">The database reader.</param>
        /// <param name="objLocation">The object location.</param>
        /// <param name="isChild">if set to <c>true</c> [is child].</param>
        /// <returns>the object of OrgHierarchyElement.</returns>
        private OrgHierarchyElement GetFacilityJSON(ref int iNodeCount, long lFacilityId, System.Data.Common.DbDataReader oDbReader, OrgHierarchyElement objLocation, bool isLookup, int allowedLevel, int clientId, bool isChild = true)
        {
            IEnumerable<dynamic> topAgents = objLocation.Children;

            OrgHierarchyElement objFacility = topAgents.FirstOrDefault(x => x.Id.Equals(lFacilityId)) ?? new OrgHierarchyElement();
            if (objFacility.Id == 0)
            {
                objFacility.Text = !string.IsNullOrEmpty(oDbReader["F_NAME"].ToString()) ?
                                          oDbReader["F_AB"].ToString() + "-" + oDbReader["F_NAME"].ToString() : NO_ENTITY;
                objFacility.Id = Conversion.ConvertObjToInt64(oDbReader["FID"], clientId);
                objFacility.Code = "F";
                objFacility.Children = new List<OrgHierarchyElement>();
                objFacility.State = new NodeState();
                objFacility.State.Opened = isChild;
                objFacility.State.Disabled = (isLookup && allowedLevel != -1 && allowedLevel != 7) ? true : false;
                iNodeCount = iNodeCount + 1;
                objLocation.Children.Add(objFacility);
            }

            return objFacility;
        }

        /// <summary>
        /// Gets the location json.
        /// </summary>
        /// <param name="iNodeCount">The node count.</param>
        /// <param name="lLocationId">The location identifier.</param>
        /// <param name="oDbReader">The database reader.</param>
        /// <param name="objDivision">The object division.</param>
        /// <param name="isChild">if set to <c>true</c> [is child].</param>
        /// <returns>the object of OrgHierarchyElement.</returns>
        private OrgHierarchyElement GetLocationJSON(ref int iNodeCount, long lLocationId, System.Data.Common.DbDataReader oDbReader, OrgHierarchyElement objDivision, bool isLookup, int allowedLevel, int clientId, bool isChild = true)
        {
            IEnumerable<dynamic> topAgents = objDivision.Children;

            OrgHierarchyElement objLocation = topAgents.FirstOrDefault(x => x.Id.Equals(lLocationId)) ?? new OrgHierarchyElement();
            if (objLocation.Id == 0)
            {
                objLocation.Text = !string.IsNullOrEmpty(oDbReader["L_NAME"].ToString()) ?
                                          oDbReader["L_AB"].ToString() + "-" + oDbReader["L_NAME"].ToString() : NO_ENTITY;
                objLocation.Code = "L";
                objLocation.Id = Conversion.ConvertObjToInt64(oDbReader["LID"], clientId);
                objLocation.Children = new List<OrgHierarchyElement>();
                objLocation.State = new NodeState();
                objLocation.State.Opened = isChild;
                objLocation.State.Disabled = (isLookup && allowedLevel != -1 && allowedLevel != 6) ? true : false;
                iNodeCount = iNodeCount + 1;
                objDivision.Children.Add(objLocation);
            }

            return objLocation;
        }

        /// <summary>
        /// Gets the division json.
        /// </summary>
        /// <param name="iNodeCount">The node count.</param>
        /// <param name="lDivisionId">The division identifier.</param>
        /// <param name="oDbReader">The database reader.</param>
        /// <param name="objRegion">The object region.</param>
        /// <param name="isChild">if set to <c>true</c> [is child].</param>
        /// <returns>the object of OrgHierarchyElement.</returns>
        private OrgHierarchyElement GetDivisionJSON(ref int iNodeCount, long lDivisionId, System.Data.Common.DbDataReader oDbReader, OrgHierarchyElement objRegion, bool isLookup, int allowedLevel, int clientId, bool isChild = true)
        {
            IEnumerable<dynamic> topAgents = objRegion.Children;

            OrgHierarchyElement objDivision = topAgents.FirstOrDefault(x => x.Id.Equals(lDivisionId)) ?? new OrgHierarchyElement();
            if (objDivision.Id == 0)
            {
                objDivision.Text = !string.IsNullOrEmpty(oDbReader["D_NAME"].ToString()) ?
                                          oDbReader["D_AB"].ToString() + "-" + oDbReader["D_NAME"].ToString() : NO_ENTITY;
                objDivision.Code = "D";
                objDivision.Id = Conversion.ConvertObjToInt64(oDbReader["DID"], clientId);
                objDivision.Children = new List<OrgHierarchyElement>();
                objDivision.State = new NodeState();
                objDivision.State.Opened = isChild;
                objDivision.State.Disabled = (isLookup && allowedLevel != -1 && allowedLevel != 5) ? true : false;
                iNodeCount = iNodeCount + 1;
                objRegion.Children.Add(objDivision);
            }

            return objDivision;
        }

        /// <summary>
        /// Gets the region json.
        /// </summary>
        /// <param name="iNodeCount">The node count.</param>
        /// <param name="lRegionId">The region identifier.</param>
        /// <param name="oDbReader">The database reader.</param>
        /// <param name="objOperation">The object operation.</param>
        /// <param name="isChild">if set to <c>true</c> [is child].</param>
        /// <returns>the object of OrgHierarchyElement.</returns>
        private OrgHierarchyElement GetRegionJSON(ref int iNodeCount, long lRegionId, System.Data.Common.DbDataReader oDbReader, OrgHierarchyElement objOperation, bool isLookup, int allowedLevel, int clientId, bool isChild = true)
        {
            IEnumerable<dynamic> topAgents = objOperation.Children;

            OrgHierarchyElement objRegion = topAgents.FirstOrDefault(x => x.Id.Equals(lRegionId)) ?? new OrgHierarchyElement();
            if (objRegion.Id == 0)
            {
                objRegion.Text = !string.IsNullOrEmpty(oDbReader["R_NAME"].ToString()) ?
                                          oDbReader["R_AB"].ToString() + "-" + oDbReader["R_NAME"].ToString() : NO_ENTITY;
                objRegion.Code = "R";
                objRegion.Id = Conversion.ConvertObjToInt64(oDbReader["RID"], clientId);
                objRegion.Children = new List<OrgHierarchyElement>();
                objRegion.State = new NodeState();
                objRegion.State.Opened = isChild;
                objRegion.State.Disabled = (isLookup && allowedLevel != -1 && allowedLevel != 4) ? true : false;
                iNodeCount = iNodeCount + 1;
                objOperation.Children.Add(objRegion);
            }

            return objRegion;
        }

        /// <summary>
        /// Gets the operation json.
        /// </summary>
        /// <param name="iNodeCount">The node count.</param>
        /// <param name="lOperationId">The operation identifier.</param>
        /// <param name="oDbReader">The database reader.</param>
        /// <param name="objCompany">The object company.</param>
        /// <param name="isChild">if set to <c>true</c> [is child].</param>
        /// <returns>the object of OrgHierarchyElement.</returns>
        private OrgHierarchyElement GetOperationJSON(ref int iNodeCount, long lOperationId, System.Data.Common.DbDataReader oDbReader, OrgHierarchyElement objCompany, bool isLookup, int allowedLevel, int clientId, bool isChild = true)
        {
            IEnumerable<dynamic> topAgents = objCompany.Children;

            OrgHierarchyElement objOperation = topAgents.FirstOrDefault(x => x.Id.Equals(lOperationId)) ?? new OrgHierarchyElement();
            if (objOperation.Id == 0)
            {
                objOperation.Text = !string.IsNullOrEmpty(oDbReader["O_NAME"].ToString()) ?
                                          oDbReader["O_AB"].ToString() + "-" + oDbReader["O_NAME"].ToString() : NO_ENTITY;
                objOperation.Code = "O";
                objOperation.Id = Conversion.ConvertObjToInt64(oDbReader["OID"], clientId);
                objOperation.State = new NodeState();
                objOperation.State.Opened = isChild;
                objOperation.State.Disabled = (isLookup && allowedLevel != -1 && allowedLevel != 3) ? true : false;
                objOperation.Children = new List<OrgHierarchyElement>();
                objCompany.Children.Add(objOperation);
            }

            return objOperation;
        }

        /// <summary>
        /// Gets the company json.
        /// </summary>
        /// <param name="iNodeCount">The node count.</param>
        /// <param name="lCompanyId">The company identifier.</param>
        /// <param name="oDbReader">The database reader.</param>
        /// <param name="objClient">The object client.</param>
        /// <param name="isChild">if set to <c>true</c> [is child].</param>
        /// <returns>the object of OrgHierarchyElement.</returns>
        private OrgHierarchyElement GetCompanyJSON(ref int iNodeCount, long lCompanyId, System.Data.Common.DbDataReader oDbReader, OrgHierarchyElement objClient, bool isLookup, int allowedLevel, int clientId, bool isChild = true)
        {
            IEnumerable<dynamic> topAgents = objClient.Children;
            OrgHierarchyElement objCompany = topAgents.FirstOrDefault(x => x.Id.Equals(lCompanyId)) ?? new OrgHierarchyElement();
            if (objCompany.Id == 0)
            {
                objCompany.Text = !string.IsNullOrEmpty(oDbReader["CO_NAME"].ToString()) ?
                                          oDbReader["CO_AB"].ToString() + "-" + oDbReader["CO_NAME"].ToString() : NO_ENTITY;
                objCompany.Code = "CO";
                objCompany.Id = Conversion.ConvertObjToInt64(oDbReader["COID"], clientId);
                objCompany.State = new NodeState();
                objCompany.State.Opened = isChild;
                objCompany.State.Disabled = (isLookup && allowedLevel != -1 && allowedLevel != 2) ? true : false;
                objCompany.Children = new List<OrgHierarchyElement>();
                iNodeCount = iNodeCount + 1;

                objClient.Children.Add(objCompany);
            }

            return objCompany;
        }

        /// <summary>
        /// Fetches the code of the Org Hierarchy.
        /// </summary>
        /// <param name="p_sNodCat">Level.</param>
        /// <returns>Code depending upon the given parameter</returns>
        private string GetCode(string p_sNodCat)
        {
            switch (p_sNodCat.ToUpper())
            {
                case "CLIENT":
                    return "C";
                case "COMPANY":
                    return "CO";
                case "OPERATION":
                    return "O";
                case "REGION":
                    return "R";
                case "DIVISION":
                    return "D";
                case "LOCATION":
                    return "L";
                case "FACILITY":
                    return "F";
                case "DEPARTMENT":
                    return "DT";
                default:
                    return string.Empty;
            }
        }

        private string GetCodeBySearchLevel(long level)
        {
            switch (level)
            {
                case 0:
                    return "C";
                case 1:
                    return "CO";
                case 2:
                    return "O";
                case 3:
                    return "R";
                case 4:
                    return "D";
                case 5:
                    return "L";
                case 6:
                    return "F";
                case 7:
                    return "DT";
                default:
                    return "DT";
            }
        }

        /// <summary>
        /// Gets the client json.
        /// </summary>
        /// <param name="iNodeCount">The node count.</param>
        /// <param name="lClientId">The client identifier.</param>
        /// <param name="sClientName">Name of the client.</param>
        /// <param name="objOrg">The object org.</param>
        /// <param name="oDbReader">The o database reader.</param>
        /// <param name="isChild">if set to <c>true</c> [is child].</param>
        /// <returns>the object of OrgHierarchyElement.</returns>
        private OrgHierarchyElement GetClientJSON(ref int iNodeCount, long lClientId, ref string sClientName, OrganizationHierarchy objOrg, System.Data.Common.DbDataReader oDbReader, bool isLookup, int allowedLevel, int clientId, bool isChild = true)
        {
            OrgHierarchyElement objClient = objOrg.Client.FirstOrDefault(x => x.Id.Equals(lClientId)) ?? new OrgHierarchyElement();
            if (objClient.Id == 0)
            {
                sClientName = oDbReader["C_NAME"].ToString();
                objClient.Text = !string.IsNullOrEmpty(sClientName) ? oDbReader["C_AB"].ToString() + "-" + sClientName : NO_ENTITY;
                objClient.Code = this.GetCode("CLIENT");
                objClient.Id = lClientId;
                objClient.State = new NodeState();
                objClient.State.Opened = isChild;
                objClient.State.Disabled = (isLookup && allowedLevel != -1 && allowedLevel != 1) ? true : false;
                objClient.Children = new List<OrgHierarchyElement>();
                iNodeCount = iNodeCount + 1;
                IList<OrgHierarchyElement> clientList = objOrg.Client.ToList();
                clientList.Add(objClient);
                objOrg.Client = clientList;
            }

            return objClient;
        }

        /// <summary>
        /// Fetches the code Name of the Org Hierarchy by Code ID
        /// </summary>
        /// <param name="p_sCatId">Level</param>
        /// <returns>Code name depending upon the given parameter</returns>
        private string GetCodeNameByCodeId(string p_sCatId)
        {
            switch (p_sCatId)
            {
                case "1005":
                    return "C";
                case "1006":
                    return "CO";
                case "1007":
                    return "O";
                case "1008":
                    return "R";
                case "1009":
                    return "D";
                case "1010":
                    return "L";
                case "1011":
                    return "F";
                case "1012":
                    return "DT";
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// Method to add client data in grid view list
        /// </summary>
        /// <param name="oDbReader">Data reader</param>
        /// <param name="objCache">Local Cache object</param>
        /// <returns>List of client</returns>
        private OrganisationHierarchyListView AddClientData(System.Data.Common.DbDataReader oDbReader, LocalCache objCache)
        {
            bool isNull = false;
            OrganisationHierarchyListView objChild = new OrganisationHierarchyListView();
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            objChild.Entityid = oDbReader["CID"].ToString();
            objChild.Level = objCache.GetUserTableName(Convert.ToInt64(oDbReader["C_ETBL"]));
            objChild.Abbreviation = oDbReader["C_AB"].ToString();
            objChild.Name = oDbReader["C_AB"].ToString() + " - " + oDbReader["C_NAME"].ToString();
            objChild.Address1 = oDbReader["C_ADDR1"].ToString();
            objChild.Address2 = oDbReader["C_ADDR2"].ToString();
            objChild.City = oDbReader["C_CITY"].ToString();
            objCache.GetStateInfo(Conversion.CastToType<int>(Convert.ToString(oDbReader["C_STATE"]), out isNull), ref tmp, ref tmpResult);
            if (tmp != string.Empty && tmpResult != string.Empty)
            {
                filler = " - ";
            }

            objChild.State = tmp + filler + tmpResult;
            objChild.Zip = oDbReader["C_ZIP"].ToString();
            objChild.Country = objCache.GetCodeDesc(Conversion.CastToType<int>(Convert.ToString(oDbReader["C_COUNTRY"]), out isNull), this.clientId);
            objChild.IsActive = oDbReader["C_ACTIVE"].ToString() == "0" ? "Yes" : "No";
            return objChild;
        }

        /// <summary>
        /// Method to add company data in grid view list
        /// </summary>
        /// <param name="oDbReader">Data reader</param>
        /// <param name="objCache">Local Cache object</param>
        /// <returns>List of company</returns>
        private OrganisationHierarchyListView AddCompanyData(System.Data.Common.DbDataReader oDbReader, LocalCache objCache)
        {
            bool isNull = false;
            OrganisationHierarchyListView objChild = new OrganisationHierarchyListView();
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            objChild.Entityid = oDbReader["COID"].ToString();
            objChild.Level = objCache.GetUserTableName(Convert.ToInt64(oDbReader["CO_ETBL"]));
            objChild.Abbreviation = oDbReader["CO_AB"].ToString();
            objChild.Name = oDbReader["CO_AB"].ToString() + " - " + oDbReader["CO_NAME"].ToString();
            objChild.Address1 = oDbReader["CO_ADDR1"].ToString();
            objChild.Address2 = oDbReader["CO_ADDR2"].ToString();
            objChild.City = oDbReader["CO_CITY"].ToString();
            objCache.GetStateInfo(Conversion.CastToType<int>(Convert.ToString(oDbReader["CO_STATE"]), out isNull), ref tmp, ref tmpResult);
            if (tmp != string.Empty && tmpResult != string.Empty)
            {
                filler = " - ";
            }

            objChild.State = tmp + filler + tmpResult;
            objChild.Zip = oDbReader["CO_ZIP"].ToString();
            objChild.Country = objCache.GetCodeDesc(Conversion.CastToType<int>(Convert.ToString(oDbReader["CO_COUNTRY"]), out isNull), this.clientId);
            objChild.IsActive = oDbReader["CO_ACTIVE"].ToString() == "0" ? "Yes" : "No";
            return objChild;
        }

        /// <summary>
        /// Method to add Opeartion data in grid view list
        /// </summary>
        /// <param name="oDbReader">Data reader</param>
        /// <param name="objCache">Local Cache object</param>
        /// <returns>List of Opeartion</returns>
        private OrganisationHierarchyListView AddOperationData(System.Data.Common.DbDataReader oDbReader, LocalCache objCache)
        {
            bool isNull = false;
            OrganisationHierarchyListView objChild = new OrganisationHierarchyListView();
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            objChild.Entityid = oDbReader["OID"].ToString();
            objChild.Level = objCache.GetUserTableName(Convert.ToInt64(oDbReader["O_ETBL"]));
            objChild.Abbreviation = oDbReader["O_AB"].ToString();
            objChild.Name = oDbReader["O_AB"].ToString() + " - " + oDbReader["O_NAME"].ToString();
            objChild.Address1 = oDbReader["O_ADDR1"].ToString();
            objChild.Address2 = oDbReader["O_ADDR2"].ToString();
            objChild.City = oDbReader["O_CITY"].ToString();
            objCache.GetStateInfo(Conversion.CastToType<int>(Convert.ToString(oDbReader["O_COUNTRY"]), out isNull), ref tmp, ref tmpResult);
            if (tmp != string.Empty && tmpResult != string.Empty)
            {
                filler = " - ";
            }

            objChild.State = tmp + filler + tmpResult;
            objChild.Zip = oDbReader["O_ZIP"].ToString();
            objChild.Country = objCache.GetCodeDesc(Conversion.CastToType<int>(Convert.ToString(oDbReader["O_COUNTRY"]), out isNull), this.clientId);
            objChild.IsActive = oDbReader["O_ACTIVE"].ToString() == "0" ? "Yes" : "No";
            return objChild;
        }

        /// <summary>
        /// Method to add region data in grid view list
        /// </summary>
        /// <param name="oDbReader">Data reader</param>
        /// <param name="objCache">Local Cache object</param>
        /// <returns>List of region</returns>
        private OrganisationHierarchyListView AddRegionData(System.Data.Common.DbDataReader oDbReader, LocalCache objCache)
        {
            OrganisationHierarchyListView objChild = new OrganisationHierarchyListView();
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            bool isnull = false;
            objChild.Entityid = oDbReader["RID"].ToString();
            objChild.Level = objCache.GetUserTableName(Convert.ToInt64(oDbReader["R_ETBL"]));
            objChild.Abbreviation = oDbReader["R_AB"].ToString();
            objChild.Name = oDbReader["R_AB"].ToString() + " - " + oDbReader["R_NAME"].ToString();
            objChild.Address1 = oDbReader["R_ADDR1"].ToString();
            objChild.Address2 = oDbReader["R_ADDR2"].ToString();
            objChild.City = oDbReader["R_CITY"].ToString();
            objCache.GetStateInfo(Conversion.CastToType<int>(Convert.ToString(oDbReader["R_STATE"]), out isnull), ref tmp, ref tmpResult);
            if (tmp != string.Empty && tmpResult != string.Empty)
            {
                filler = " - ";
            }

            objChild.State = tmp + filler + tmpResult;
            objChild.Zip = oDbReader["R_ZIP"].ToString();
            objChild.Country = objCache.GetCodeDesc(Conversion.CastToType<int>(Convert.ToString(oDbReader["R_COUNTRY"]), out isnull), this.clientId);
            objChild.IsActive = oDbReader["R_ACTIVE"].ToString() == "0" ? "Yes" : "No";
            return objChild;
        }

        /// <summary>
        /// Method to add division data in grid view list
        /// </summary>
        /// <param name="oDbReader">Data reader</param>
        /// <param name="objCache">Local Cache object</param>
        /// <returns>List of divison</returns>
        private OrganisationHierarchyListView AddDivisonData(System.Data.Common.DbDataReader oDbReader, LocalCache objCache)
        {
            OrganisationHierarchyListView objChild = new OrganisationHierarchyListView();
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            bool isnull = false;
            objChild.Entityid = oDbReader["DID"].ToString();
            objChild.Level = objCache.GetUserTableName(Convert.ToInt64(oDbReader["D_ETBL"]));
            objChild.Abbreviation = oDbReader["D_AB"].ToString();
            objChild.Name = oDbReader["D_AB"].ToString() + " - " + oDbReader["D_NAME"].ToString();
            objChild.Address1 = oDbReader["D_ADDR1"].ToString();
            objChild.Address2 = oDbReader["D_ADDR2"].ToString();
            objChild.City = oDbReader["D_CITY"].ToString();
            objCache.GetStateInfo(Conversion.CastToType<int>(Convert.ToString(oDbReader["D_STATE"]), out isnull), ref tmp, ref tmpResult);
            if (tmp != string.Empty && tmpResult != string.Empty)
            {
                filler = " - ";
            }

            objChild.State = tmp + filler + tmpResult;
            objChild.Zip = oDbReader["D_ZIP"].ToString();
            objChild.Country = objCache.GetCodeDesc(Conversion.CastToType<int>(Convert.ToString(oDbReader["D_COUNTRY"]), out isnull), this.clientId);
            objChild.IsActive = oDbReader["D_ACTIVE"].ToString() == "0" ? "Yes" : "No";
            return objChild;
        }

        /// <summary>
        /// Method to add location data in grid view list
        /// </summary>
        /// <param name="oDbReader">Data reader</param>
        /// <param name="objCache">Local Cache object</param>
        /// <returns>List of location</returns>
        private OrganisationHierarchyListView AddLocationData(System.Data.Common.DbDataReader oDbReader, LocalCache objCache)
        {
            bool isnull = false;
            OrganisationHierarchyListView objChild = new OrganisationHierarchyListView();
            string result = string.Empty;
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            objChild.Entityid = oDbReader["LID"].ToString();
            objChild.Level = objCache.GetUserTableName(Convert.ToInt64(oDbReader["L_ETBL"]));
            objChild.Abbreviation = oDbReader["L_AB"].ToString();
            objChild.Name = oDbReader["L_AB"].ToString() + " - " + oDbReader["L_NAME"].ToString();
            objChild.Address1 = oDbReader["L_ADDR1"].ToString();
            objChild.Address2 = oDbReader["L_ADDR2"].ToString();
            objChild.City = oDbReader["L_CITY"].ToString();
            objCache.GetStateInfo(Conversion.CastToType<int>(Convert.ToString(oDbReader["L_STATE"]), out isnull), ref tmp, ref tmpResult);
            if (tmp != string.Empty && tmpResult != string.Empty)
            {
                filler = " - ";
            }

            result = tmp + filler + tmpResult;
            objChild.State = result;
            objChild.Zip = oDbReader["L_ZIP"].ToString();
            objChild.Country = objCache.GetCodeDesc(Conversion.CastToType<int>(Convert.ToString(oDbReader["L_COUNTRY"]), out isnull), this.clientId);
            objChild.IsActive = oDbReader["L_ACTIVE"].ToString() == "0" ? "Yes" : "No";
            return objChild;
        }

        /// <summary>
        /// Method to add facility data in grid view list
        /// </summary>
        /// <param name="oDbReader">Data reader</param>
        /// <param name="objCache">Local Cache object</param>
        /// <returns>List of facility</returns>
        private OrganisationHierarchyListView AddFacilityData(System.Data.Common.DbDataReader oDbReader, LocalCache objCache)
        {
            bool isnull = false;
            OrganisationHierarchyListView objChild = new OrganisationHierarchyListView();
            string result = string.Empty;
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            objChild.Entityid = oDbReader["FID"].ToString();
            objChild.Level = objCache.GetUserTableName(Convert.ToInt64(oDbReader["F_ETBL"]));
            objChild.Abbreviation = oDbReader["F_AB"].ToString();
            objChild.Name = oDbReader["F_AB"].ToString() + " - " + oDbReader["F_NAME"].ToString();
            objChild.Address1 = oDbReader["F_ADDR1"].ToString();
            objChild.Address2 = oDbReader["F_ADDR2"].ToString();
            objChild.City = oDbReader["F_CITY"].ToString();
            objCache.GetStateInfo(Conversion.CastToType<int>(Convert.ToString(oDbReader["F_STATE"]), out isnull), ref tmp, ref tmpResult);
            if (tmp != string.Empty && tmpResult != string.Empty)
            {
                filler = " - ";
            }

            result = tmp + filler + tmpResult;
            objChild.State = result;
            objChild.Zip = oDbReader["F_ZIP"].ToString();
            objChild.Country = objCache.GetCodeDesc(Conversion.CastToType<int>(Convert.ToString(oDbReader["F_COUNTRY"]), out isnull), this.clientId);
            objChild.IsActive = oDbReader["F_ACTIVE"].ToString() == "0" ? "Yes" : "No";
            return objChild;
        }

        /// <summary>
        /// Method to add department data in grid view list
        /// </summary>
        /// <param name="oDbReader">Data reader</param>
        /// <param name="objCache">Local Cache object</param>
        /// <returns>List of department</returns>
        private OrganisationHierarchyListView AddDepartmentData(System.Data.Common.DbDataReader oDbReader, LocalCache objCache)
        {
            bool isnull = false;
            OrganisationHierarchyListView objChild = new OrganisationHierarchyListView();
            string result = string.Empty;
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            objChild.Entityid = oDbReader["DTID"].ToString();
            objChild.Level = objCache.GetUserTableName(Convert.ToInt64(oDbReader["DT_ETBL"]));
            objChild.Abbreviation = oDbReader["DT_AB"].ToString();
            objChild.Name = oDbReader["DT_AB"].ToString() + " - " + oDbReader["DT_NAME"].ToString();
            objChild.Address1 = oDbReader["DT_ADDR1"].ToString();
            objChild.Address2 = oDbReader["DT_ADDR2"].ToString();
            objChild.City = oDbReader["DT_CITY"].ToString();
            objCache.GetStateInfo(Conversion.CastToType<int>(Convert.ToString(oDbReader["DT_STATE"]), out isnull), ref tmp, ref tmpResult);
            if (tmp != string.Empty && tmpResult != string.Empty)
            {
                filler = " - ";
            }

            result = tmp + filler + tmpResult;
            objChild.State = result;
            objChild.Zip = oDbReader["DT_ZIP"].ToString();
            objChild.Country = objCache.GetCodeDesc(Conversion.CastToType<int>(Convert.ToString(oDbReader["DT_COUNTRY"]), out isnull), this.clientId);
            objChild.IsActive = oDbReader["DT_ACTIVE"].ToString() == "0" ? "Yes" : "No";
            return objChild;
        }

        /// <summary>
        /// Get Grid Json for all level.
        /// </summary>
        /// <param name="s_sql">sql string.</param>
        /// <param name="p_sNodcat">Node Category.</param>
        /// <param name="entityId">entity id.</param>
        /// <param name="objCache">the objCache.</param>
        /// <returns>the object of OrgHierarchyList.</returns>
        private async Task<OrgHierarchyList> GetGridJSONbyName(string s_sql, string p_sNodcat, long entityId, LocalCache objCache)
        {
            OrgHierarchyList objReturn = new OrgHierarchyList();
            try
            {
                using (System.Data.Common.DbDataReader oDbReader = await DbFactory.ExecuteReaderAsync(this.m_sConnectionString, s_sql))
                {
                    if (oDbReader == null || !oDbReader.HasRows)
                    {
                        // to show the error message, no data found
                        p_sNodcat = string.Empty;// to get records by saved selected node in user pref xml
                        this.m_sNodCat = p_sNodcat;
                        int iResult = this.GetOrgPreferenceXml(p_sNodcat, false);
                        objReturn.Errortext = Globalization.GetString("OrgHierarchyNoSearch", this.clientId, this.sLanguageCode);
                        return objReturn;
                    }
                    else
                    {
                        while (await oDbReader.ReadAsync())
                        {
                            switch (p_sNodcat)
                            {
                                case CLIENT:
                                    {
                                        objReturn.List = new List<OrganisationHierarchyListView>();
                                        objReturn.List.Add(this.AddClientData(oDbReader, objCache));
                                    }

                                    break;
                                case COMPANY:
                                    {
                                        objReturn.List = new List<OrganisationHierarchyListView>();
                                        objReturn.List.Add(this.AddClientData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddCompanyData(oDbReader, objCache));
                                    }

                                    break;
                                case OPERATION:
                                    {
                                        objReturn.List = new List<OrganisationHierarchyListView>();
                                        objReturn.List.Add(this.AddClientData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddCompanyData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddOperationData(oDbReader, objCache));
                                    }

                                    break;
                                case REGION:
                                    {
                                        objReturn.List = new List<OrganisationHierarchyListView>();
                                        objReturn.List.Add(this.AddClientData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddCompanyData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddOperationData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddRegionData(oDbReader, objCache));
                                    }

                                    break;
                                case DIVISION:
                                    {
                                        objReturn.List = new List<OrganisationHierarchyListView>();
                                        objReturn.List.Add(this.AddClientData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddCompanyData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddOperationData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddRegionData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddDivisonData(oDbReader, objCache));
                                    }

                                    break;
                                case LOCATION:
                                    {
                                        objReturn.List = new List<OrganisationHierarchyListView>();
                                        objReturn.List.Add(this.AddClientData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddCompanyData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddOperationData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddRegionData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddDivisonData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddLocationData(oDbReader, objCache));
                                    }

                                    break;
                                case FACILITY:
                                    {
                                        objReturn.List = new List<OrganisationHierarchyListView>();
                                        objReturn.List.Add(this.AddClientData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddCompanyData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddOperationData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddRegionData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddDivisonData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddLocationData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddFacilityData(oDbReader, objCache));
                                    }

                                    break;
                                case DEPARTMENT:
                                case ALL:
                                    {
                                        objReturn.List = new List<OrganisationHierarchyListView>();
                                        objReturn.List.Add(this.AddClientData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddCompanyData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddOperationData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddRegionData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddDivisonData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddLocationData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddFacilityData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddDepartmentData(oDbReader, objCache));
                                    }

                                    break;
                            }
                        }
                    }
                }

                return objReturn;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                objReturn = null;
            }
        }

        /// <summary>
        /// Maps the sort order.
        /// </summary>
        /// <param name="sortColumn">The s sort column.</param>
        /// <param name="sortOrder">The s sort order.</param>
        /// <returns>The sort order integer.</returns>
        internal string MapSortOrder(string sortColumn, string sortOrder)
        {
            string returnValue = "0";
            if (sortOrder.Equals("ASC", StringComparison.InvariantCultureIgnoreCase))
            {
                switch (sortColumn)
                {
                    // Ascending order
                    case "entityid":
                        returnValue = "1";
                        break;
                    case "level":
                        returnValue = "2";
                        break;
                    case "abbreviation":
                        returnValue = "3";
                        break;
                    case "name":
                        returnValue = "4";
                        break;
                    case "addr1":
                        returnValue = "5";
                        break;
                    case "addr2":
                        returnValue = "6";
                        break;
                    case "city":
                        returnValue = "7";
                        break;
                    case "state":
                        returnValue = "8";
                        break;
                    case "zip":
                        returnValue = "9";
                        break;
                    case "country":
                        returnValue = "10";
                        break;
                    case "isactive":
                        returnValue = "11";
                        break;
                    case "effectivedate":
                        returnValue = "12";
                        break;
                    case "expirationdate":
                        returnValue = "13";
                        break;
                    case "addedbyuser":
                        returnValue = "14";
                        break;
                    case "updatedbyuser":
                        returnValue = "15";
                        break;
                    case "dttmrcdadded":
                    case "adddate":
                        returnValue = "16";
                        break;
                    case "dttmrcdlastupd":
                    case "updatedate":
                        returnValue = "17";
                        break;
                }
            }
            else
            {
                // Descending order
                switch (sortColumn)
                {
                    case "entityid":
                        returnValue = "18";
                        break;
                    case "level":
                        returnValue = "19";
                        break;
                    case "abbreviation":
                        returnValue = "20";
                        break;
                    case "name":
                        returnValue = "21";
                        break;
                    case "addr1":
                        returnValue = "22";
                        break;
                    case "addr2":
                        returnValue = "23";
                        break;
                    case "city":
                        returnValue = "24";
                        break;
                    case "state":
                        returnValue = "25";
                        break;
                    case "zip":
                        returnValue = "26";
                        break;
                    case "country":
                        returnValue = "27";
                        break;
                    case "isactive":
                        returnValue = "28";
                        break;
                    case "effectivedate":
                        returnValue = "29";
                        break;
                    case "expirationdate":
                        returnValue = "30";
                        break;
                    case "addedbyuser":
                        returnValue = "31";
                        break;
                    case "updatedbyuser":
                        returnValue = "32";
                        break;
                    case "dttmrcdadded":
                    case "adddate":
                        returnValue = "33";
                        break;
                    case "dttmrcdlastupd":
                    case "updatedate":
                        returnValue = "34";
                        break;
                }
            }

            return returnValue;
        }

        /// <summary>
        /// Fetches the results of Org Hierarchy Grid View search.
        /// </summary>
        /// <param name="configJson">the config json.</param>
        /// <param name="connectionStringKeys">the connectionStringKeys.</param>
        /// <param name="objCache">the objCache.</param>
        /// <param name="userlogin">the userlogin.</param>
        /// <param name="systemSettings">the systemSettings.</param>
        /// <param name="isOracleDatabase">the IsOracleDatabase.</param>
        /// <param name="entityId">the entity id.</param>
        /// <param name="p_sLookUp">the p_sLookUp.</param>
        /// <param name="p_sCity">the p_sCity.</param>
        /// <param name="p_lState">the p_lState.</param>
        /// <param name="p_sZip">the p_sZip.</param>
        /// <param name="p_sRecordId">the p_sRecordId.</param>
        /// <param name="start">the start.</param>
        /// <param name="sortOrder">the sort order.</param>
        /// <param name="objFilterData">the objFilterData.</param>
        /// <returns>the object of OrgHierarchyList.</returns>
        internal async Task<OrgHierarchyList> GetOrgHierarchyGridView(IConfiguration configJson, ConnectionStrings connectionStringKeys, LocalCache objCache, UserLogin userlogin, SysSettings systemSettings, bool isOracleDatabase, long entityId, string p_sLookUp, string p_sCity, long p_lState, string p_sZip, long p_sRecordId, int start, int sortOrder, Dictionary<string, string> objFilterData)
        {
            bool isBesEnabled = userlogin.objRiskmasterDatabase.OrgSecFlag;
            string connectionString = userlogin.objRiskmasterDatabase.ConnectionString;
            bool bCaseInSens = false;
            string sOperator = "=";
            string sSearch = p_sLookUp;
            bool bAdmin = false;
            OrgHierarchyList objReturn = new OrgHierarchyList();
            objReturn.List = new List<OrganisationHierarchyListView>();
            long startIndex;
            long endIndex;
            StringBuilder sbsql = new StringBuilder();
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            try
            {
                if (sSearch.IndexOf("*", 0) > -1)
                {
                    sOperator = "LIKE";
                    sSearch = sSearch.Replace("*", "%").Replace("%%", "%");
                }

                sSearch = sSearch.Replace("'", "''");
                p_sCity = p_sCity.Replace("'", "''");
                p_sZip = p_sZip.Replace("'", "''");
                string currentDate = DateTime.Now.ToString("MM/dd/yyyy");
                startIndex = (start * 10) + 1;
                endIndex = (start + 1) * 10;

                if (isOracleDatabase)
                {
                    bCaseInSens = systemSettings.OracleCaseIns != default(int) ? true : false;
                }

                if (isBesEnabled)
                {
                    bAdmin = this.GetGroupSecurity(connectionString, userlogin.UserId) == "<ALL>";
                }

                sbsql.AppendFormat(this.GetGridViewSQL(entityId, p_sRecordId, sOperator, sSearch, bCaseInSens, isBesEnabled, bAdmin, p_sCity, p_lState, p_sZip, userlogin.UserId));

                sbsql.AppendFormat(this.GetFilterCriteria(connectionString, userlogin.ClientId, isOracleDatabase, systemSettings, objFilterData));

                string finalquery = this.GetPagingSQL(sbsql.ToString(), this.GetOrgSortingOrder(sortOrder, systemSettings), startIndex, endIndex, isOracleDatabase);
                StringBuilder countQuery = new StringBuilder();
                countQuery.AppendFormat("SELECT COUNT(1) AS TOTALCOUNT ");
                string count = sbsql.ToString();
                if (count.IndexOf("FROM") >= 0)
                {
                    count = count.Substring(count.IndexOf("FROM"));
                }

                countQuery.Append(count);
                objReturn.TotalCount = Convert.ToInt64(DbFactory.ExecuteScalar(connectionString, countQuery.ToString()));
                using (System.Data.Common.DbDataReader reader = await DbFactory.ExecuteReaderAsync(connectionString, finalquery))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        objReturn.Errortext = Globalization.GetString("OrgHierarchyNoRecords", userlogin.ClientId, userlogin.objUser.NlsCode.ToString());
                        return objReturn;
                    }
                    else
                    {
                        while (await reader.ReadAsync())
                        {
                            OrganisationHierarchyListView objChild = new OrganisationHierarchyListView();
                            objChild.Entityid = Convert.ToString(reader["ENTITY_ID"]);
                            objChild.Level = objCache.GetUserTableName(Convert.ToInt64(reader["ENTITY_TABLE_ID"]));
                            objChild.Abbreviation = reader.GetString("ABBREVIATION");
                            objChild.Name = reader.GetString("ABBREVIATION") + " - " + reader.GetString("LAST_NAME");
                            objChild.Address1 = Convert.ToString(reader["ADDR1"]);
                            objChild.Address2 = Convert.ToString(reader["ADDR2"]);
                            objChild.City = Convert.ToString(reader["CITY"]);
                            objCache.GetStateInfo(reader.GetInt32("STATE_ID"), ref tmp, ref tmpResult);

                            if (tmp != string.Empty && tmpResult != string.Empty)
                            {
                                filler = " - ";
                            }

                            objChild.State = tmp + filler + tmpResult;
                            objChild.Zip = Convert.ToString(reader["ZIP_CODE"]);
                            objChild.Country = objCache.GetCodeDesc(reader.GetInt32("COUNTRY_CODE"), userlogin.objUser.NlsCode);
                            if (!string.IsNullOrEmpty(Convert.ToString(reader["EFFECTIVE_DATE"])))
                            {
                                objChild.EffectiveDate = Conversion.ToDate(reader.GetString("EFFECTIVE_DATE").Substring(0, 8), userlogin.objUser.NlsCode.ToString(), userlogin.ClientId, configJson, connectionStringKeys);
                            }

                            if (!string.IsNullOrEmpty(Convert.ToString(reader["EXPIRATION_DATE"])))
                            {
                                objChild.ExpirationDate = Conversion.ToDate(reader.GetString("EXPIRATION_DATE").Substring(0, 8), userlogin.objUser.NlsCode.ToString(), userlogin.ClientId, configJson, connectionStringKeys);
                            }

                            if (!string.IsNullOrEmpty(Convert.ToString(reader["EFFECTIVE_DATE"])) && !string.IsNullOrEmpty(Convert.ToString(reader["EXPIRATION_DATE"])))
                            {
                                objChild.IsActive = Convert.ToString((Convert.ToDateTime(objChild.EffectiveDate) <= Convert.ToDateTime(currentDate)) && (Convert.ToDateTime(objChild.ExpirationDate) >= Convert.ToDateTime(currentDate)) ? "Yes" : "No");
                            }
                            else
                            {
                                objChild.IsActive = "Yes";
                            }

                            objChild.AddedByUser = Convert.ToString(reader["ADDED_BY_USER"]);
                            objChild.UpdatedByUser = Convert.ToString(reader["UPDATED_BY_USER"]);
                            if (!string.IsNullOrEmpty(Convert.ToString(reader["DTTM_RCD_ADDED"])))
                            {
                                objChild.AddDate = Conversion.ToDate(reader.GetString("DTTM_RCD_ADDED").Substring(0, 8), userlogin.objUser.NlsCode.ToString(), userlogin.ClientId, configJson, connectionStringKeys);
                            }

                            if (!string.IsNullOrEmpty(Convert.ToString(reader["DTTM_RCD_LAST_UPD"])))
                            {
                                objChild.UpdateDate = Conversion.ToDate(reader.GetString("DTTM_RCD_LAST_UPD").Substring(0, 8), userlogin.objUser.NlsCode.ToString(), userlogin.ClientId, configJson, connectionStringKeys);
                            }

                            objReturn.List.Add(objChild);
                        }
                    }
                }

                return objReturn;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal OrganizationHierarchy GetOrgHierarchyTreeView(int allowedLevel, string p_sOrgCat, string p_sChkFilter, bool bLookup, long m_OrgHierarchySettings, UserLogin userLogin, bool p_bLoadLevel = false,
            string p_sTableName = "", bool p_bExpand = true, long p_lLevel = 0, long p_lNode = 0, long p_lRowId = 0, string sSelectedLevel = "", string p_sNodCat = "", string p_sParent = "",
            string p_sEventDate = "", string p_sClaimDate = "", string p_sPolicyDate = "", long lSelectedId = default(long))
        {
            OrganizationHierarchy objOrg = null;
            XmlNode objNod = null;
            string p_sErrorMessage = string.Empty;
            int levelAllowed = -1;
            long rootLoadToLevel = default(long);
            try
            {
                this.m_lLevel = p_lLevel;
                this.m_sEventDate = p_sEventDate;
                this.m_sClaimDate = p_sClaimDate;
                this.m_sPolicyDate = p_sPolicyDate;

                if (allowedLevel > 0)
                {
                    levelAllowed = allowedLevel;
                }

                this.m_sConnectionString = userLogin.objRiskmasterDatabase.ConnectionString;
                this.m_lUserId = userLogin.objUser.UserId;
                this.ClientId = userLogin.ClientId;
                this.IsBesEnabled = userLogin.objRiskmasterDatabase.OrgSecFlag;

                if (lSelectedId > 0 && sSelectedLevel != null)
                {
                    rootLoadToLevel = this.GetRoot(this.m_sConnectionString, sSelectedLevel, lSelectedId);
                }

                this.sqlParameters.Add("m_sEventDate", this.m_sEventDate);
                this.sqlParameters.Add("m_sSystemDate", this.m_sSystemDate);
                this.sqlParameters.Add("m_sClaimDate", this.m_sClaimDate);
                this.sqlParameters.Add("m_sPolicyDate", this.m_sPolicyDate);
                this.sqlParameters.Add("p_lNode", p_lNode);
                this.m_sFilter = p_sChkFilter;
                this.m_sTable = p_sTableName;
                this.m_lRowId = p_lRowId;
                this.sqlParameters.Add("p_lRowId", p_lRowId);

                if (p_lRowId == 0)
                {
                    this.m_sSystemDate = Conversion.GetDate(DateTime.Now.ToShortDateString());
                }
                else
                {
                    this.SetEffectiveDate(p_sTableName, p_lRowId);
                }

                if ((string.Compare(p_sNodCat, string.Empty, true) != 0) && (p_bExpand == true))
                {
                    using (DataSet objDataSet = this.GetTreeNode(this.m_sConnectionString, this.m_sFilter, p_sTableName, this.sqlParameters, this.ClientId, this.m_sSystemDate, this.m_sClaimDate, this.m_sEventDate, this.m_sPolicyDate))
                    {
                        objOrg = this.MakeJSON(objDataSet, p_sNodCat, p_sErrorMessage, bLookup, levelAllowed, rootLoadToLevel);
                    }
                }

                // if user wants to see Org Tree for the first time
                else if ((string.Compare(p_sNodCat, string.Empty, true) == 0) && (p_bExpand == true))
                {
                    if (this.GetOrgPreferenceXml(p_sOrgCat, p_bLoadLevel) == 1)
                    {
                        objOrg = this.OpenToThisLevel(m_OrgHierarchySettings, this.m_sNodCat, p_lLevel, p_sTableName, p_lRowId, bLookup, levelAllowed, rootLoadToLevel);
                        return objOrg;
                    }
                    else
                    {
                        objOrg = this.OpenToThisLevel(m_OrgHierarchySettings, "C", 1, p_sTableName, p_lRowId, bLookup, levelAllowed, rootLoadToLevel);
                        return objOrg;
                    }
                }

                if (objNod != null)
                {
                    objNod.InnerText = this.m_sFilter;
                }
            }
            catch
            {
                throw;
            }

            return objOrg;
        }

        internal async Task<OrganizationHierarchy> GetOrgHierarchySearchData(long m_OrgHierarchySettings, SysSettings sysSettings, UserLogin userLogin, bool isOracleDatabase, long level, string p_sSearch, string p_sCity, long p_lState, string p_sZip, string p_sChkFilter, bool isLookup = false, int allowedLevel = -1, long p_lEntityId = 0, long p_lNode = 0, string p_sTreeNode = "", string p_sTableName = "", long p_lRowId = 0)
        {
            OrganizationHierarchy objOrg = null;
            bool bCaseInSens = false;
            string sZip, sCity, sSearch, sSql = string.Empty;
            string sOperator = string.Empty;
            bool bAdmin = false;
            try
            {
                string p_sNodCat = this.GetCodeBySearchLevel(level);
                this.IsBesEnabled = userLogin.objRiskmasterDatabase.OrgSecFlag;
                this.ClientId = userLogin.ClientId;
                this.sLanguageCode = userLogin.objUser.NlsCode.ToString();
                this.m_sConnectionString = userLogin.objRiskmasterDatabase.ConnectionString;

                sSearch = p_sSearch.Replace("'", "''");
                sCity = p_sCity.Replace("'", "''");
                sZip = p_sZip.Replace("'", "''");

                sOperator = "=";
                if (sSearch.IndexOf("*", 0) > -1)
                {
                    sOperator = "LIKE";
                    sSearch = sSearch.Replace("*", "%").Replace("%%", "%");
                }

                this.m_lLevel = level;
                this.m_lUserId = userLogin.UserId;
                this.m_sTable = p_sTableName;
                this.m_lRowId = p_lRowId;

                bool bchkFilter = p_sChkFilter == "1" ? true : false;

                if (p_sTableName != string.Empty & p_sTableName != null & p_sTableName != "nothing")
                {
                    this.SetEffectiveDate(p_sTableName, p_lRowId);
                }

                if (string.IsNullOrEmpty(p_sNodCat) && p_lEntityId > 0)
                {
                    p_sNodCat = this.GetCodeNameByCodeId(Convert.ToString(this.GetEntityTableId(this.m_sConnectionString, p_lEntityId.ToString())));
                }

                if (this.IsBesEnabled)
                {
                    bAdmin = this.GetGroupSecurity(this.m_sConnectionString, this.m_lUserId) == "<ALL>";
                }

                if (string.Compare(p_sNodCat, string.Empty, true) != 0)
                {
                    // look for case sensitiveness in case of Oracle database
                    if (isOracleDatabase)
                    {
                        bCaseInSens = sysSettings.OracleCaseIns != default(int) ? true : false;
                    }

                    switch (p_sNodCat.ToUpper())
                    {
                        case CLIENT:
                            sSql = this.GetOrgClientLevelSQL(p_lEntityId, sOperator, sSearch, bCaseInSens, p_sNodCat, sCity, p_lState, sZip, p_sTreeNode, p_lNode, bchkFilter, this.IsBesEnabled, bAdmin, this.m_lUserId, this.m_sTable, this.m_sSystemDate, this.m_sClaimDate, this.m_sEventDate, this.m_sPolicyDate);
                            break;

                        case COMPANY:
                            sSql = this.GetOrgCompanyLevelSQL(p_lEntityId, sOperator, sSearch, bCaseInSens, p_sNodCat, sCity, p_lState, sZip, p_sTreeNode, p_lNode, bchkFilter, this.IsBesEnabled, bAdmin, this.m_lUserId, this.m_sTable, this.m_sSystemDate, this.m_sClaimDate, this.m_sEventDate, this.m_sPolicyDate);
                            break;

                        case OPERATION:
                            sSql = this.GetOrgOpeartionLevelSQL(p_lEntityId, sOperator, sSearch, bCaseInSens, p_sNodCat, sCity, p_lState, sZip, p_sTreeNode, p_lNode, bchkFilter, this.IsBesEnabled, bAdmin, this.m_lUserId, this.m_sTable, this.m_sSystemDate, this.m_sClaimDate, this.m_sEventDate, this.m_sPolicyDate);
                            break;

                        case REGION:
                            sSql = this.GetOrgRegionLevelSQL(p_lEntityId, sOperator, sSearch, bCaseInSens, p_sNodCat, sCity, p_lState, sZip, p_sTreeNode, p_lNode, bchkFilter, this.IsBesEnabled, bAdmin, this.m_lUserId, this.m_sTable, this.m_sSystemDate, this.m_sClaimDate, this.m_sEventDate, this.m_sPolicyDate);
                            break;

                        case DIVISION:
                            sSql = this.GetOrgDivisionLevelSQL(p_lEntityId, sOperator, sSearch, bCaseInSens, p_sNodCat, sCity, p_lState, sZip, p_sTreeNode, p_lNode, bchkFilter, this.IsBesEnabled, bAdmin, this.m_lUserId, this.m_sTable, this.m_sSystemDate, this.m_sClaimDate, this.m_sEventDate, this.m_sPolicyDate);
                            break;

                        case LOCATION:
                            sSql = this.GetOrgLocationLevelSQL(p_lEntityId, sOperator, sSearch, bCaseInSens, p_sNodCat, sCity, p_lState, sZip, p_sTreeNode, p_lNode, bchkFilter, this.IsBesEnabled, bAdmin, this.m_lUserId, this.m_sTable, this.m_sSystemDate, this.m_sClaimDate, this.m_sEventDate, this.m_sPolicyDate);
                            break;

                        case FACILITY:
                            sSql = this.GetOrgFacilityLevelSQL(p_lEntityId, sOperator, sSearch, bCaseInSens, p_sNodCat, sCity, p_lState, sZip, p_sTreeNode, p_lNode, bchkFilter, this.IsBesEnabled, bAdmin, this.m_lUserId, this.m_sTable, this.m_sSystemDate, this.m_sClaimDate, this.m_sEventDate, this.m_sPolicyDate);
                            break;

                        case DEPARTMENT:
                            sSql = this.GetOrgDepartmentLevelSQL(p_lEntityId, sOperator, sSearch, bCaseInSens, p_sNodCat, sCity, p_lState, sZip, p_sTreeNode, p_lNode, bchkFilter, this.IsBesEnabled, bAdmin, this.m_lUserId, this.m_sTable, this.m_sSystemDate, this.m_sClaimDate, this.m_sEventDate, this.m_sPolicyDate);
                            break;
                    }

                    objOrg = await this.GetJSONbyName(m_OrgHierarchySettings, sSql, p_sNodCat, p_lEntityId, isLookup, allowedLevel);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return objOrg;
        }

        /// <summary>
        /// Get OrgHierarchy Children.
        /// </summary>
        /// <param name="userLogin">the user login.</param>
        /// <param name="isFromLookup">the is from lookup.</param>
        /// <param name="chkFilter">the chkFilter.</param>
        /// <param name="iParentID">the parent id.</param>
        /// <param name="allowedLevel">the allowed level.</param>
        /// <param name="rowId">the row identifier.</param>
        /// <param name="tablename">the table name.</param>
        /// <param name="claimDate">the claim date.</param>
        /// <param name="eventDate">the event date.</param>
        /// <param name="policyDate">the policy date.</param>
        /// <returns>The object of OrgHierarchyElement.</returns>
        internal async Task<List<OrgHierarchyElement>> GetOrgHierarchyChildren(UserLogin userLogin, bool isFromLookup, string chkFilter, int iParentID = 0, int allowedLevel = -1, long rowId = 0, string tablename = "", string claimDate = "", string eventDate = "", string policyDate = "")
        {
            string sChildCodeID = string.Empty;
            string sTempConcinnateString = string.Empty;
            bool bAdmin = false;
            int nodeCatTableId = 1012;
            int userID = userLogin.UserId;
            DataTable childTable = null;
            List<int> orgList = new List<int> { 1005, 1006, 1007, 1008, 1009, 1010, 1011, 1012 };
            List<OrgHierarchyElement> rows = new List<OrgHierarchyElement>();
            try
            {
                this.m_sFilter = chkFilter;
                this.m_sTable = tablename;
                this.m_lRowId = rowId;
                this.m_sClaimDate = claimDate;
                this.m_sEventDate = eventDate;
                this.m_sPolicyDate = policyDate;
                this.m_sConnectionString = userLogin.objRiskmasterDatabase.ConnectionString;
                this.IsBesEnabled = userLogin.objRiskmasterDatabase.OrgSecFlag;
                this.m_lUserId = userLogin.UserId;
                this.SetEffectiveDate(this.m_sTable, this.m_lRowId);

                if (this.IsBesEnabled)
                {
                    this.sqlParameters.Add("p_sUserId", this.m_lUserId);
                    bAdmin = this.GetGroupSecurity(this.m_sConnectionString, this.m_lUserId) == "<ALL>";
                }

                if (DbFactory.IsOracleDatabase(this.m_sConnectionString))
                {
                    sTempConcinnateString = "|| '-' ||";
                }
                else
                {
                    sTempConcinnateString = "+ '-' +";
                }

                // if user has clicked on one of the org tree node
                if (iParentID != 0)
                {
                    switch (this.GetCodeNameByCodeId(Convert.ToString(this.GetEntityTableId(iParentID))))
                    {
                        case CLIENT:
                            this.sqlParameters.Add("p_iParentId", iParentID);
                            childTable = this.GetChildNodesByParent(this.m_sConnectionString, this.m_sFilter, this.m_sTable, this.IsBesEnabled, bAdmin, userID, sTempConcinnateString, this.m_sSystemDate, this.m_sClaimDate, this.m_sEventDate, this.m_sPolicyDate, this.sqlParameters);
                            sChildCodeID = COMPANY;
                            break;
                        case COMPANY:
                            this.sqlParameters.Add("p_iParentId", iParentID);
                            childTable = this.GetChildNodesByParent(this.m_sConnectionString, this.m_sFilter, this.m_sTable, this.IsBesEnabled, bAdmin, userID, sTempConcinnateString, this.m_sSystemDate, this.m_sClaimDate, this.m_sEventDate, this.m_sPolicyDate, this.sqlParameters);
                            sChildCodeID = OPERATION;
                            break;
                        case OPERATION:
                            this.sqlParameters.Add("p_iParentId", iParentID);
                            childTable = this.GetChildNodesByParent(this.m_sConnectionString, this.m_sFilter, this.m_sTable, this.IsBesEnabled, bAdmin, userID, sTempConcinnateString, this.m_sSystemDate, this.m_sClaimDate, this.m_sEventDate, this.m_sPolicyDate, this.sqlParameters);
                            sChildCodeID = REGION;
                            break;
                        case REGION:
                            this.sqlParameters.Add("p_iParentId", iParentID);
                            childTable = this.GetChildNodesByParent(this.m_sConnectionString, this.m_sFilter, this.m_sTable, this.IsBesEnabled, bAdmin, userID, sTempConcinnateString, this.m_sSystemDate, this.m_sClaimDate, this.m_sEventDate, this.m_sPolicyDate, this.sqlParameters);
                            sChildCodeID = DIVISION;
                            break;
                        case DIVISION:
                            this.sqlParameters.Add("p_iParentId", iParentID);
                            childTable = this.GetChildNodesByParent(this.m_sConnectionString, this.m_sFilter, this.m_sTable, this.IsBesEnabled, bAdmin, userID, sTempConcinnateString, this.m_sSystemDate, this.m_sClaimDate, this.m_sEventDate, this.m_sPolicyDate, this.sqlParameters);
                            sChildCodeID = LOCATION;
                            break;
                        case LOCATION:
                            this.sqlParameters.Add("p_iParentId", iParentID);
                            childTable = this.GetChildNodesByParent(this.m_sConnectionString, this.m_sFilter, this.m_sTable, this.IsBesEnabled, bAdmin, userID, sTempConcinnateString, this.m_sSystemDate, this.m_sClaimDate, this.m_sEventDate, this.m_sPolicyDate, this.sqlParameters);
                            sChildCodeID = FACILITY;
                            break;
                        case FACILITY:
                            this.sqlParameters.Add("p_iParentId", iParentID);
                            childTable = this.GetChildNodesByParent(this.m_sConnectionString, this.m_sFilter, this.m_sTable, this.IsBesEnabled, bAdmin, userID, sTempConcinnateString, this.m_sSystemDate, this.m_sClaimDate, this.m_sEventDate, this.m_sPolicyDate, this.sqlParameters);
                            sChildCodeID = DEPARTMENT;
                            break;
                    }
                }
                else
                {
                    sChildCodeID = CLIENT;
                }

                if (childTable != null && childTable.Rows.Count > 0)
                {
                    nodeCatTableId = this.GetCodeTableId(sChildCodeID);
                    rows = childTable.AsEnumerable().Select(row => new OrgHierarchyElement
                    {
                        Id = Conversion.ConvertObjToInt64(row["ENTITY_ID"], this.ClientId),
                        LastName = Conversion.ConvertObjToStr(row["LastName"]),
                        Text = Conversion.ConvertObjToStr(row["DISPLAY"]),
                        ParentId = Conversion.ConvertObjToInt64(row["PARENT_EID"], this.ClientId),
                        EntityTableId = Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.ClientId),
                        SystemTableName = Conversion.ConvertObjToStr(row["SYSTEM_TABLE_NAME"]),
                        Code = sChildCodeID,
                        State = new NodeState { Disabled = (isFromLookup && allowedLevel != -1 && GetLevel(sChildCodeID) != allowedLevel) ? true : false },
                        Children = (Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.ClientId) == 1012) ? false : Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.ClientId) >= nodeCatTableId,
                    }).ToList();
                }

                return rows;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Get advance search org hierarchy data.
        /// </summary>
        /// <param name="localCache">the local cache.</param>
        /// <param name="userLogin">the userlogin.</param>
        /// <param name="systemSettings">the system settings.</param>
        /// <param name="isOracleDatabase">The is oracle database.</param>
        /// <param name="entityId">entity id.</param>
        /// <param name="p_sLookUp">search text.</param>
        /// <param name="p_sCity">city.</param>
        /// <param name="p_lState">state.</param>
        /// <param name="p_sZip">zip code.</param>
        /// <param name="start">the start.</param>
        /// <param name="objFilterData">filter data.</param>
        /// <param name="sortColumn">sort column.</param>
        /// <param name="sortOrder">sort order.</param>
        /// <returns>the object of OrgHierarchyList.</returns>
        internal async Task<OrgHierarchyList> GetOrgHierarchyListByLevel(LocalCache localCache, UserLogin userLogin, SysSettings systemSettings, bool isOracleDatabase, long entityId, string p_sLookUp, string p_sCity, long p_lState, string p_sZip, int start, Dictionary<string, string> objFilterData, string sortColumn, string sortOrder)
        {
            string sSQL = string.Empty;
            bool bCaseInSens = false;
            string sOperator = "=";
            string sSearch = p_sLookUp;
            string sSqlAdmin = string.Empty;
            bool bAdmin = false;
            OrgHierarchyList objReturn = new OrgHierarchyList();
            objReturn.List = new List<OrganisationHierarchyListView>();
            long startIndex;
            long endIndex;
            StringBuilder sbsql = new StringBuilder();
            string sTempCode = string.Empty;
            string sEntitySql = string.Empty;
            string sNodeCat = string.Empty;
            string finalquery = string.Empty;
            StringBuilder countQuery = new StringBuilder();
            int iCountFrom = 0;
            string count = string.Empty;
            string orderByClause = string.Empty;
            try
            {
                this.m_sConnectionString = userLogin.objRiskmasterDatabase.ConnectionString;
                this.clientId = userLogin.ClientId;
                this.m_lUserId = userLogin.UserId;
                if (sSearch.IndexOf("*", 0) > -1)
                {
                    sOperator = "LIKE";
                    sSearch = sSearch.Replace("*", "%").Replace("%%", "%");
                }

                sSearch = sSearch.Replace("'", "''");
                p_sCity = p_sCity.Replace("'", "''");
                p_sZip = p_sZip.Replace("'", "''");

                startIndex = (start * 10) + 1;
                endIndex = (start + 1) * 10;

                if (isOracleDatabase)
                {
                    bCaseInSens = systemSettings.OracleCaseIns != default(int) ? true : false;
                }

                // start: case when user comes from advance search screen.
                if (entityId > 0)
                {
                    sTempCode = Convert.ToString(this.GetEntityTableId(this.m_sConnectionString, entityId.ToString()));
                    sNodeCat = this.GetCodeNameByCodeId(sTempCode);
                }

                // end
                orderByClause = "ORDER BY CID";
                if (this.IsBesEnabled)
                {
                    bAdmin = this.GetGroupSecurity(this.m_sConnectionString, this.m_lUserId) == "<ALL>";
                }

                if (string.Compare(sNodeCat, string.Empty, true) != 0)
                {
                    // look for case sensitiveness in case of Oracle database
                    if (isOracleDatabase)
                    {
                        bCaseInSens = systemSettings.OracleCaseIns != default(int) ? true : false;
                    }

                    switch (sNodeCat.ToUpper())
                    {
                        case CLIENT:
                            sSQL = this.GetGridViewClientSQL(entityId, sOperator, sNodeCat, sSearch, p_sCity, p_lState, p_sZip, bCaseInSens, this.IsBesEnabled, bAdmin, this.m_lUserId);

                            sbsql.AppendFormat(sSQL);
                            sbsql.AppendFormat(this.GetFilterCriteria(this.m_sConnectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                            finalquery = this.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                            countQuery = new StringBuilder();
                            countQuery.AppendFormat("SELECT COUNT(1) AS TOTALCOUNT ");
                            count = sbsql.ToString();
                            iCountFrom = count.IndexOf("FROM");
                            if (iCountFrom >= 0)
                            {
                                count = count.Substring(iCountFrom);
                            }

                            countQuery.Append(count);
                            objReturn = await this.GetGridJSONbyName(finalquery, sNodeCat, entityId, localCache);
                            objReturn.TotalCount = objReturn.List != null ? objReturn.List.Count : 0;
                            break;

                        case COMPANY:
                            sSQL = this.GetGridViewCompanySQL(entityId, sOperator, sNodeCat, sSearch, p_sCity, p_lState, p_sZip, bCaseInSens, this.IsBesEnabled, bAdmin, this.m_lUserId);
                            sbsql.AppendFormat(sSQL);
                            sbsql.AppendFormat(this.GetFilterCriteria(this.m_sConnectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                            finalquery = this.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                            countQuery = new StringBuilder();
                            countQuery.AppendFormat("SELECT COUNT(1) AS TOTALCOUNT ");
                            count = sbsql.ToString();
                            iCountFrom = count.IndexOf("FROM");
                            if (iCountFrom >= 0)
                            {
                                count = count.Substring(iCountFrom);
                            }

                            countQuery.Append(count);
                            objReturn = await this.GetGridJSONbyName(finalquery, sNodeCat, entityId, localCache);
                            objReturn.TotalCount = objReturn.List != null ? objReturn.List.Count : 0;
                            break;

                        case OPERATION:

                            sSQL = this.GetGridViewOperationSQL(entityId, sOperator, sNodeCat, sSearch, p_sCity, p_lState, p_sZip, bCaseInSens, this.IsBesEnabled, bAdmin, this.m_lUserId);
                            sbsql.AppendFormat(sSQL);
                            sbsql.AppendFormat(this.GetFilterCriteria(this.m_sConnectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                            finalquery = this.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                            countQuery = new StringBuilder();
                            countQuery.AppendFormat("SELECT COUNT(1) AS TOTALCOUNT ");
                            count = sbsql.ToString();
                            iCountFrom = count.IndexOf("FROM");
                            if (iCountFrom >= 0)
                            {
                                count = count.Substring(iCountFrom);
                            }

                            countQuery.Append(count);
                            objReturn = await this.GetGridJSONbyName(finalquery, sNodeCat, entityId, localCache);
                            objReturn.TotalCount = objReturn.List != null ? objReturn.List.Count : 0;
                            break;

                        case REGION:
                            sSQL = this.GetGridViewRegionSQL(entityId, sOperator, sNodeCat, sSearch, p_sCity, p_lState, p_sZip, bCaseInSens, this.IsBesEnabled, bAdmin, this.m_lUserId);
                            sbsql.AppendFormat(sSQL);
                            sbsql.AppendFormat(this.GetFilterCriteria(this.m_sConnectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                            finalquery = this.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                            countQuery = new StringBuilder();
                            countQuery.AppendFormat("SELECT COUNT(1) AS TOTALCOUNT ");
                            count = sbsql.ToString();
                            iCountFrom = count.IndexOf("FROM");
                            if (iCountFrom >= 0)
                            {
                                count = count.Substring(iCountFrom);
                            }

                            countQuery.Append(count);
                            objReturn = await this.GetGridJSONbyName(finalquery, sNodeCat, entityId, localCache);
                            if (!string.IsNullOrEmpty(sortColumn))
                            {
                                if (string.Compare(sortOrder, "asc", true) == 0)
                                {
                                    objReturn.List = objReturn.List.OrderBy(o => sortColumn).ToList();
                                }
                                else
                                {
                                    objReturn.List = objReturn.List.OrderByDescending(o => sortColumn).ToList();
                                }
                            }

                            objReturn.TotalCount = objReturn.List != null ? objReturn.List.Count : 0;

                            break;

                        case DIVISION:
                            sSQL = this.GetGridViewDivisionSQL(entityId, sOperator, sNodeCat, sSearch, p_sCity, p_lState, p_sZip, bCaseInSens, this.IsBesEnabled, bAdmin, this.m_lUserId);
                            sbsql.AppendFormat(sSQL);
                            sbsql.AppendFormat(this.GetFilterCriteria(this.m_sConnectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                            finalquery = this.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                            countQuery = new StringBuilder();
                            countQuery.AppendFormat("Select Count(1) As TotalCount ");
                            count = sbsql.ToString();
                            iCountFrom = count.IndexOf("FROM");
                            if (iCountFrom >= 0)
                            {
                                count = count.Substring(iCountFrom);
                            }

                            countQuery.Append(count);
                            objReturn = await this.GetGridJSONbyName(finalquery, sNodeCat, entityId, localCache);
                            objReturn.TotalCount = objReturn.List != null ? objReturn.List.Count : 0;
                            break;

                        case LOCATION:
                            sSQL = this.GetGridViewLocationSQL(entityId, sOperator, sNodeCat, sSearch, p_sCity, p_lState, p_sZip, bCaseInSens, this.IsBesEnabled, bAdmin, this.m_lUserId);
                            sbsql.AppendFormat(sSQL);
                            sbsql.AppendFormat(this.GetFilterCriteria(this.m_sConnectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                            finalquery = this.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                            countQuery = new StringBuilder();
                            countQuery.AppendFormat("Select Count(1) As TotalCount ");
                            count = sbsql.ToString();
                            iCountFrom = count.IndexOf("FROM");
                            if (iCountFrom >= 0)
                            {
                                count = count.Substring(iCountFrom);
                            }

                            countQuery.Append(count);
                            objReturn = await this.GetGridJSONbyName(finalquery, sNodeCat, entityId, localCache);
                            objReturn.TotalCount = objReturn.List != null ? objReturn.List.Count : 0;
                            break;

                        case FACILITY:
                            sSQL = this.GetGridViewFacilitySQL(entityId, sOperator, sNodeCat, sSearch, p_sCity, p_lState, p_sZip, bCaseInSens, this.IsBesEnabled, bAdmin, this.m_lUserId);
                            sbsql.AppendFormat(sSQL);
                            sbsql.AppendFormat(this.GetFilterCriteria(this.m_sConnectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                            finalquery = this.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                            countQuery = new StringBuilder();
                            countQuery.AppendFormat("Select Count(1) As TotalCount ");
                            count = sbsql.ToString();
                            iCountFrom = count.IndexOf("FROM");
                            if (iCountFrom >= 0)
                            {
                                count = count.Substring(iCountFrom);
                            }

                            countQuery.Append(count);
                            objReturn = await this.GetGridJSONbyName(finalquery, sNodeCat, entityId, localCache);
                            objReturn.TotalCount = objReturn.List != null ? objReturn.List.Count : 0;
                            break;

                        case DEPARTMENT:
                            sSQL = this.GetGridViewDepartmentSQL(entityId, sOperator, sNodeCat, sSearch, p_sCity, p_lState, p_sZip, bCaseInSens, this.IsBesEnabled, bAdmin, this.m_lUserId);
                            sbsql.AppendFormat(sSQL);
                            sbsql.AppendFormat(this.GetFilterCriteria(this.m_sConnectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                            finalquery = this.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                            countQuery = new StringBuilder();
                            countQuery.AppendFormat("Select Count(1) As TotalCount ");
                            count = sbsql.ToString();
                            iCountFrom = count.IndexOf("FROM");

                            if (iCountFrom >= 0)
                            {
                                count = count.Substring(iCountFrom);
                            }

                            countQuery.Append(count);
                            objReturn = await this.GetGridJSONbyName(finalquery, sNodeCat, entityId, localCache);
                            objReturn.TotalCount = objReturn.List != null ? objReturn.List.Count : 0;
                            break;
                    }
                }

                return objReturn;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Method to create clone of selected node.
        /// </summary>
        /// <param name="p_bCloneMultipleLevels">Is Cloning needs to be done at multiple levels?.</param>
        /// <param name="p_lDesiredCloningLevel">Desired cloning level.</param>
        /// <param name="p_lSelectedLevelId">Selected Level id.</param>
        /// <param name="p_sUserName">User Name.</param>
        /// <param name="p_sPassword">Password.</param>
        /// <param name="p_sDsnName">DSN Name.</param>
        /// <param name="p_sConnectionString">Connection String.</param>
        /// <returns>the XmlDocument.</returns>
        internal XmlDocument CreateClone(UserLogin UserLogin, bool p_bCloneMultipleLevels, long p_lDesiredCloningLevel, long p_lSelectedLevelId, string p_sUserName, string p_sPassword, string p_sDsnName, string p_sConnectionString)
        {
            long lNextTableID = 0;
            long lTableID = 0;
            XmlDocument objXMLOut = null;
            string sSQL = string.Empty;
            string sConnString = string.Empty;
            try
            {
                sConnString = UserLogin.objRiskmasterDatabase.ConnectionString;
                lTableID = this.GetEntityTableId(sConnString, p_lSelectedLevelId.ToString());
                if (p_bCloneMultipleLevels == false)
                {
                    p_lDesiredCloningLevel = lTableID + 1;
                }

                for (int i = 1; i <= (p_lDesiredCloningLevel - lTableID); i++)
                {
                    lNextTableID = lTableID + i;

                    objXMLOut = new XmlDocument();

                    if (p_lSelectedLevelId != 0)
                    {
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return objXMLOut;
        }

        internal CustomOrganizationHierarchy GetOrgHierarchyCustomTreeView(int entityid, int allowedLevel, string p_sChkFilter, bool bLookup, long maximumNumberItem, UserLogin UserLogin, bool p_bLoadLevel = false, string p_sTableName = "", bool p_bExpand = true, long p_lLevel = 0, long p_lNode = 0, long p_lRowId = 0, string sSelectedLevel = "", string p_sNodCat = "", string p_sParent = "", string p_sEventDate = "", string p_sClaimDate = "", string p_sPolicyDate = "", long lSelectedId = default(long))
        {
            CustomOrganizationHierarchy objOrg = null;
            string sOrgHierarchy = string.Empty;
            int levelAllowed = -1;
            long rootLoadToLevel = default(long);
            try
            {
                this.m_lLevel = p_lLevel;
                this.m_sEventDate = p_sEventDate;
                this.m_sClaimDate = p_sClaimDate;
                this.m_sPolicyDate = p_sPolicyDate;

                if (allowedLevel > 0)
                {
                    levelAllowed = allowedLevel;
                }

                this.m_sConnectionString = UserLogin.objRiskmasterDatabase.ConnectionString;
                this.m_lUserId = UserLogin.objUser.UserId;
                this.ClientId = UserLogin.ClientId;
                this.IsBesEnabled = UserLogin.objRiskmasterDatabase.OrgSecFlag;

                if (lSelectedId > 0 && sSelectedLevel != null)
                {
                    rootLoadToLevel = this.GetRoot(this.m_sConnectionString, sSelectedLevel, lSelectedId);
                }

                this.sqlParameters.Add("m_sEventDate", this.m_sEventDate);
                this.sqlParameters.Add("m_sSystemDate", this.m_sSystemDate);
                this.sqlParameters.Add("m_sClaimDate", this.m_sClaimDate);
                this.sqlParameters.Add("m_sPolicyDate", this.m_sPolicyDate);
                this.sqlParameters.Add("p_lNode", p_lNode);
                this.m_sFilter = p_sChkFilter;
                this.m_sTable = p_sTableName;
                this.m_lRowId = p_lRowId;
                this.sqlParameters.Add("p_lRowId", p_lRowId);
                this.m_sSystemDate = Conversion.GetDate(DateTime.Now.ToShortDateString());
                objOrg = this.OpenToThisLevelCustom(entityid, p_lLevel, p_sTableName, p_lRowId, bLookup, levelAllowed, maximumNumberItem, rootLoadToLevel);
                return objOrg;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Update Custom OrgHierarchy Selected Node.
        /// </summary>
        /// <param name="entityId">the entity id.</param>
        /// <param name="userLogin">the user login.</param>
        /// <returns>true/false.</returns>
        internal bool UpdateCustomOrgHierarchySelectedNode(int entityId, UserLogin userLogin)
        {
            bool success = default(bool);
            string sXml = string.Empty;
            XmlElement objElem = null;
            XmlDocument objPrefXml = null;
            XmlElement objNewElem = null;
            try
            {
                objPrefXml = new XmlDocument();
                if (entityId > 0)
                {
                    sXml = this.GetUserPrefXml(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.UserId);
                    if (string.Compare(sXml, string.Empty, true) != 0)
                    {
                        try
                        {
                            objPrefXml.LoadXml(sXml);
                        }
                        catch (Exception)
                        {
                            sXml = string.Empty;
                        }
                    }

                    if (!string.IsNullOrEmpty(sXml))
                    {
                        objElem = (XmlElement)objPrefXml.SelectSingleNode("//CustomOrgView");
                        if (objElem != null)
                        {
                            string eid = objElem.GetAttribute("eid");
                            if (string.IsNullOrEmpty(eid))
                            {
                                objElem.SetAttribute("eid", entityId.ToString());
                            }
                            else
                            {
                                eid = string.Format("{0},{1}", eid, entityId);
                                objElem.SetAttribute("eid", eid.TrimEnd(','));
                            }
                        }
                        else
                        {
                            objElem = (XmlElement)objPrefXml.SelectSingleNode("setting");
                            objNewElem = (XmlElement)objPrefXml.ImportNode(this.GetNewElement("CustomOrgView"), true);
                            objNewElem.SetAttribute("eid", entityId.ToString());
                            objElem.AppendChild(objNewElem);
                        }

                        sXml = objPrefXml.InnerXml;
                        this.UpdateUserPrefXML(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.UserId, sXml);
                        success = true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return success;
        }

        /// <summary>
        /// Load Custom OrganizationHierarchy List.
        /// </summary>
        /// <param name="userLogin">the userlogin.</param>
        /// <returns>object of CustomOrganizationHierarchyList class.</returns>
        internal CustomOrganizationHierarchyList LoadCustomOrganizationHierarchyList(UserLogin userLogin)
        {
            CustomOrganizationHierarchyList objCustomOrganizationHierarchyList = null;
            string sSql = string.Empty;
            string entity_id = string.Empty;
            string sXml = string.Empty;
            XmlElement objElem = null;
            XmlDocument objPrefXml = null;
            try
            {
                objPrefXml = new XmlDocument();
                sXml = this.GetUserPrefXml(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.UserId);
                if (string.Compare(sXml, string.Empty, true) != 0)
                {
                    try
                    {
                        objPrefXml.LoadXml(sXml);
                    }
                    catch (Exception)
                    {
                        return objCustomOrganizationHierarchyList;
                    }
                }

                if (!string.IsNullOrEmpty(sXml))
                {
                    objElem = (XmlElement)objPrefXml.SelectSingleNode("//CustomOrgView");
                    if (objElem != null)
                    {
                        entity_id = objElem.GetAttribute("eid");
                    }
                }

                if (!string.IsNullOrEmpty(entity_id))
                {
                    objCustomOrganizationHierarchyList = new CustomOrganizationHierarchyList();
                    sSql = string.Format("SELECT ENTITY_ID, LAST_NAME, ABBREVIATION , SYSTEM_TABLE_NAME FROM ENTITY JOIN GLOSSARY ON ENTITY.ENTITY_TABLE_ID = GLOSSARY.TABLE_ID WHERE ENTITY_ID <> 0 AND ENTITY.DELETED_FLAG<>-1 AND ENTITY_ID IN ({0})", entity_id.TrimEnd(','));

                    using (DbReader reader = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sSql))
                    {
                        if (reader != null)
                        {
                            while (reader.Read())
                            {
                                objCustomOrganizationHierarchyList.List.Add(
                                    new CustomOrgHierarchy
                                    {
                                        Id = reader.GetInt32("ENTITY_ID"),
                                        Level = reader.GetString("SYSTEM_TABLE_NAME"),
                                        Text = string.Format("{0} {1}", reader.GetString("ABBREVIATION"), reader.GetString("LAST_NAME")),
                                    });
                            }
                        }
                    }
                }

                return objCustomOrganizationHierarchyList;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Delete Custom OrgHierarchy Selected Node.
        /// </summary>
        /// <param name="entityId">the entity id.</param>
        /// <param name="userLogin">the userlogin.</param>
        /// <returns>true/false.</returns>
        internal bool DeleteCustomOrgHierarchySelectedNode(int entityId, UserLogin userLogin)
        {
            bool success = default(bool);
            string sXml = string.Empty;
            XmlElement objElem = null;
            XmlDocument objPrefXml = null;
            try
            {
                objPrefXml = new XmlDocument();
                if (entityId > 0)
                {
                    sXml = this.GetUserPrefXml(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.UserId);
                    if (string.Compare(sXml, string.Empty, true) != 0)
                    {
                        try
                        {
                            objPrefXml.LoadXml(sXml);
                        }
                        catch (Exception)
                        {
                            sXml = string.Empty;
                        }
                    }

                    if (!string.IsNullOrEmpty(sXml))
                    {
                        objElem = (XmlElement)objPrefXml.SelectSingleNode("//CustomOrgView");
                        if (objElem != null)
                        {
                            string eid = objElem.GetAttribute("eid");
                            if (!string.IsNullOrEmpty(eid))
                            {
                                objElem.SetAttribute("eid", string.Join(",", eid.Split(',').Where(i => i != entityId.ToString())));
                            }
                        }
                        sXml = objPrefXml.InnerXml;
                        this.UpdateUserPrefXML(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.UserId, sXml);
                        success = true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return success;
        }

        /// <summary>
        /// Set Filter Data.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userLogin"></param>
        /// <param name="configJson"></param>
        /// <param name="connectionStringKeys"></param>
        /// <param name="filterData"></param>
        /// <param name="gridState"></param>
        /// <param name="sortColumn"></param>
        /// <param name="sortOrder"></param>
        internal void SetFilterData(HttpRequest request, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, Dictionary<string, string> filterData, string gridState, ref string sortColumn, ref string sortOrder)
        {
            // fill out the sorting pair(sort column and sort order)
            foreach (var sortPair in request.Query.Where(x => x.Key.Contains("sort")))
            {
                sortColumn = sortPair.Key.Split(new string[] { "|^|" }, StringSplitOptions.RemoveEmptyEntries).First();
                sortOrder = sortPair.Value;
            }

            if (string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(gridState))
            {
                State model = JsonConvert.DeserializeObject<State>(gridState);
                Column column = model.Columns.FirstOrDefault(x => x.Sort != null && x.Sort.Priority != null);
                if (column != null)
                {
                    sortColumn = column.Name;
                    sortOrder = column.Sort.Direction.ToString();
                }
            }

            // Fill out the filter pair(filter key and filter data)
            foreach (var filterPair in request.Query.Where(x => x.Key.Contains("filter")))
            {
                string filterKey = filterPair.Key.Split(new string[] { "|^|" }, StringSplitOptions.RemoveEmptyEntries).First();
                if (filterKey.Contains("create_Date"))
                {
                    filterData.Add(filterKey, Conversion.GetUIDate(Convert.ToString(filterPair.Value.ToString()), userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, configJson, connectionStringKeys));
                }
                else
                {
                    filterData.Add(filterPair.Key.Split(new string[] { "|^|" }, StringSplitOptions.RemoveEmptyEntries).First(), filterPair.Value);
                }
            }
        }
    }
}
