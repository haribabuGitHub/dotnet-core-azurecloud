// <copyright file="ClaimsActivityLogHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.ClaimActivityLog;

    /// <summary>
    ///   ClaimsActivityLogHelper Class.
    /// </summary>
    public class ClaimsActivityLogHelper : IClaimsActivityLog
    {
        /// <summary>Gets the claims activity logs.</summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="objCache">The object cache.</param>
        /// <returns>
        ///   ClaimsActivityLog List.
        /// </returns>
        /// <exception cref="RMAppException">ClaimActLog.GetClaimActivityLog.GeneralError.</exception>
        public List<ClaimsActivityLog> GetClaimsActivityLogs(UserLogin userLogin, LocalCache objCache)
        {
            List<ClaimsActivityLog> claimsActivityLogList = new List<ClaimsActivityLog>();
            string shortCode = string.Empty;
            string description = string.Empty;
            StringBuilder sql = new StringBuilder();
            List<ClaimsActivityLogTable> claimsActivityLogTables = this.GetClaimsActivityLogTables(userLogin);
            try
            {
                sql.Append("SELECT LOG_ID, TABLE_ID, OPERATION_CODE, ACTIVITY_TYPE_CODE, LOG_TEXT, LOG_TEXT_HTMLCOMMENTS, READY_FOR_EXTRACT FROM CLAIM_ACT_LOG_DEF ORDER BY LOG_ID ASC");
                using DbReader rd = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql.ToString());
                while (rd.Read())
                {
                    ClaimsActivityLog claimsActivityLog = new ClaimsActivityLog
                    {
                        LogId = rd.GetInt32("LOG_ID"),
                        TableId = rd.GetInt32("TABLE_ID"),
                        LogText = rd.GetString("LOG_TEXT"),
                        LogTextHtmlComments = rd.GetString("LOG_TEXT_HTMLCOMMENTS"),
                        ReadyForExtract = rd.GetBoolean("READY_FOR_EXTRACT"),
                    };
                    ClaimsActivityLogTable table = claimsActivityLogTables.FirstOrDefault(x => x.Value == claimsActivityLog.TableId);
                    claimsActivityLog.TableName = $"{table?.Label} [{objCache.GetTableName(claimsActivityLog.TableId)}]";
                    claimsActivityLog.OperationCode = rd.GetInt32("OPERATION_CODE");
                    objCache.GetCodeInfo(rd.GetInt32("OPERATION_CODE"), ref shortCode, ref description);
                    claimsActivityLog.Operation = shortCode + " " + description;
                    shortCode = description = string.Empty;
                    claimsActivityLog.ActivityTypeCode = rd.GetInt32("ACTIVITY_TYPE_CODE");
                    objCache.GetCodeInfo(rd.GetInt32("ACTIVITY_TYPE_CODE"), ref shortCode, ref description);
                    claimsActivityLog.ActivityType = this.SetActivityData(shortCode, description);
                    claimsActivityLog.ReadyForExtractValue = claimsActivityLog.ReadyForExtract ? "Yes" : "No";
                    claimsActivityLogList.Add(claimsActivityLog);
                }

                return claimsActivityLogList;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ClaimActLog.GetClaimActivityLog.GeneralError", userLogin.ClientId), p_objEx);
            }
        }

        /// <summary>Gets the claims activity log.</summary>
        /// <param name="logId">The log identifier.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="objCache">The object cache.</param>
        /// <returns>
        ///   ClaimsActivityLog object.
        /// </returns>
        /// <exception cref="RMAppException">ClaimActLog.GetClaimActivityLog.GeneralError.</exception>
        public ClaimsActivityLog GetClaimsActivityLog(int logId, UserLogin userLogin, LocalCache objCache)
        {
            string shortCode = string.Empty;
            string description = string.Empty;
            StringBuilder sql = new StringBuilder();
            Dictionary<string, int> dictParams = new Dictionary<string, int>();
            ClaimsActivityLog claimsActivityLog = new ClaimsActivityLog();
            List<ClaimsActivityLogTable> claimsActivityLogTables = this.GetClaimsActivityLogTables(userLogin);
            try
            {
                sql.Append("SELECT LOG_ID, TABLE_ID, OPERATION_CODE, ACTIVITY_TYPE_CODE, LOG_TEXT, LOG_TEXT_HTMLCOMMENTS, READY_FOR_EXTRACT FROM CLAIM_ACT_LOG_DEF WHERE LOG_ID =  ~logid~");
                dictParams.Add("logid", logId);
                using DbReader rd = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql.ToString(), dictParams);
                while (rd.Read())
                {
                    claimsActivityLog.LogId = rd.GetInt32("LOG_ID");
                    claimsActivityLog.TableId = rd.GetInt32("TABLE_ID");
                    ClaimsActivityLogTable table = claimsActivityLogTables.FirstOrDefault(x => x.Value == claimsActivityLog.TableId);
                    claimsActivityLog.TableName = $"{table?.Label} [{objCache.GetTableName(claimsActivityLog.TableId)}]";
                    claimsActivityLog.OperationCode = rd.GetInt32("OPERATION_CODE");
                    objCache.GetCodeInfo(rd.GetInt32("OPERATION_CODE"), ref shortCode, ref description);
                    claimsActivityLog.Operation = shortCode + " " + description;
                    shortCode = description = string.Empty;
                    claimsActivityLog.ActivityTypeCode = rd.GetInt32("ACTIVITY_TYPE_CODE");
                    objCache.GetCodeInfo(rd.GetInt32("ACTIVITY_TYPE_CODE"), ref shortCode, ref description);
                    claimsActivityLog.ActivityType = this.SetActivityData(shortCode, description);
                    claimsActivityLog.LogText = rd.GetString("LOG_TEXT");
                    claimsActivityLog.LogTextHtmlComments = rd.GetString("LOG_TEXT_HTMLCOMMENTS");
                    claimsActivityLog.ReadyForExtract = rd.GetBoolean("READY_FOR_EXTRACT");
                }

                return claimsActivityLog;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ClaimActLog.GetClaimActivityLog.GeneralError", userLogin.ClientId), p_objEx);
            }
        }

        /// <summary>Gets the claims activity log tables.</summary>
        /// <param name="userLogin">The user login.</param>
        /// <returns>
        ///   ClaimsActivityLogTable List.
        /// </returns>
        /// <exception cref="RMAppException">ClaimActLog.GetConfigDetails.Err.</exception>
        public List<ClaimsActivityLogTable> GetClaimsActivityLogTables(UserLogin userLogin)
        {
            List<ClaimsActivityLogTable> claimsActivityLogTables = new List<ClaimsActivityLogTable>();
            StringBuilder sql = new StringBuilder();
            try
            {
                sql.Append("SELECT TABLE_NAME, GLOSSARY.TABLE_ID FROM GLOSSARY, GLOSSARY_TEXT WHERE GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID AND SYSTEM_TABLE_NAME IN" +
                    "('CLAIM', 'CLAIMANT', 'FUNDS', 'FUNDS_TRANS_SPLIT', 'RESERVE_CURRENT', 'RESERVE_HISTORY', 'CLAIM_ADJUSTER', 'CLAIM_STATUS_HIST', 'CLAIM_X_LITIGATION', 'SALVAGE', 'POLICY_X_CVG_ENH', 'FUNDS_AUTO', 'CLAIM_X_ARB', 'CLAIM_X_PROPERTYLOSS', 'CLAIM_X_SUBRO', 'DEFENDANT', 'PERSON_INVOLVED', 'CLAIM_X_POLICY', 'UNIT_X_CLAIM', 'POLICY_X_CVG_TYPE', 'POLICY_X_UNIT', 'DOCUMENT', 'PMT_APPROVAL_HIST', 'MERGE_FORM','WPA_DIARY_ENTRY','NOTE_TYPE_CODE') ORDER BY TABLE_NAME");
                using DbReader rd = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql.ToString());
                while (rd.Read())
                {
                    ClaimsActivityLogTable claimsActivityLogtable = new ClaimsActivityLogTable
                    {
                        Label = rd.GetString("TABLE_NAME"),
                        Value = rd.GetInt32("TABLE_ID"),
                    };
                    claimsActivityLogTables.Add(claimsActivityLogtable);
                }

                return claimsActivityLogTables;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ClaimActLog.GetConfigDetails.Err", userLogin.ClientId), p_objEx);
            }
        }

        /// <summary>Duplicates the entry check.</summary>
        /// <param name="claimsActivityLog">The claims activity log.</param>
        /// <param name="userLogin">The user login.</param>
        /// <exception cref="RMAppException">ClaimActLog.Duplicate.Err.</exception>
        public void DuplicateEntryCheck(ClaimsActivityLog claimsActivityLog, UserLogin userLogin)
        {
            StringBuilder sql = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            sql.Append("SELECT LOG_ID, TABLE_ID, OPERATION_CODE, ACTIVITY_TYPE_CODE, LOG_TEXT FROM CLAIM_ACT_LOG_DEF WHERE TABLE_ID = ~tableId~ AND OPERATION_CODE = ~operation_Code~");
            dictParams.Add("tableId", claimsActivityLog.TableId);
            dictParams.Add("operation_Code", claimsActivityLog.OperationCode);
            using DbReader rd = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql.ToString(), dictParams);
            if (rd.Read() && claimsActivityLog.LogId != Conversion.ConvertObjToInt(rd.GetValue("LOG_ID"), userLogin.ClientId))
            {
                throw new RMAppException(Globalization.GetString("ClaimActLog.Duplicate.Err", userLogin.ClientId));
            }
        }

        /// <summary>Creates the claims activity log.</summary>
        /// <param name="claimsActivityLog">The claims activity log.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns>
        ///   New ClaimsActivityLog Object.
        /// </returns>
        /// <exception cref="RMAppException">ClaimActLog.Save.Err.</exception>
        public ClaimsActivityLog CreateClaimsActivityLog(ClaimsActivityLog claimsActivityLog, UserLogin userLogin)
        {
            this.DuplicateEntryCheck(claimsActivityLog, userLogin);
            StringBuilder sqlQuery = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                sqlQuery.Append("INSERT INTO CLAIM_ACT_LOG_DEF(LOG_ID, TABLE_ID, OPERATION_CODE, ACTIVITY_TYPE_CODE, " +
                    "ADDED_BY_USER, DTTM_RCD_ADDED, UPDATED_BY_USER, DTTM_RCD_UPDATED, LOG_TEXT, LOG_TEXT_HTMLCOMMENTS, READY_FOR_EXTRACT) VALUES" +
                    "(~logid~,~tableid~, ~operationcode~,~activiytypecode~,~addedbyuser~,~dttmrcdadded~,~updatedbyuser~,~dttmrcdupdated~,~logtext~,~logtexthtml~,~readyforextract~)");

                claimsActivityLog.LogId = Claims.Common.Utilities.GetNextUID(userLogin.objRiskmasterDatabase.ConnectionString, "CLAIM_ACT_LOG_DEF", userLogin.ClientId);
                string username = userLogin.LoginName;
                string dttmrc = Conversion.ToDbDateTime(DateTime.Now);

                dictParams.Add("logid", claimsActivityLog.LogId);
                dictParams.Add("tableid", claimsActivityLog.TableId);
                dictParams.Add("operationcode", claimsActivityLog.OperationCode);
                dictParams.Add("activiytypecode", claimsActivityLog.ActivityTypeCode);
                dictParams.Add("addedbyuser", username);
                dictParams.Add("dttmrcdadded", dttmrc);
                dictParams.Add("updatedbyuser", username);
                dictParams.Add("dttmrcdupdated", dttmrc);
                dictParams.Add("logtext", claimsActivityLog.LogText?.Replace("'", "''"));
                dictParams.Add("logtexthtml", claimsActivityLog.LogTextHtmlComments?.Replace("'", "''"));
                dictParams.Add("readyforextract", claimsActivityLog.ReadyForExtract);

                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sqlQuery.ToString(), dictParams);
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ClaimActLog.Save.Err", userLogin.ClientId), p_objEx);
            }

            return claimsActivityLog;
        }

        /// <summary>Edits the claims activity log.</summary>
        /// <param name="logId">The log identifier.</param>
        /// <param name="claimsActivityLog">The claims activity log.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns>
        ///   New ClaimsActivityLog Object.
        /// </returns>
        /// <exception cref="RMAppException">ClaimActLog.Save.Err.</exception>
        public ClaimsActivityLog EditClaimsActivityLog(int logId, ClaimsActivityLog claimsActivityLog, UserLogin userLogin)
        {
            claimsActivityLog.LogId = logId;
            this.DuplicateEntryCheck(claimsActivityLog, userLogin);
            StringBuilder sqlQuery = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                sqlQuery.Append("UPDATE CLAIM_ACT_LOG_DEF SET TABLE_ID = ~tableid~, OPERATION_CODE = ~operationcode~, ACTIVITY_TYPE_CODE = ~activiytypecode~ " +
                    ", UPDATED_BY_USER = ~updatedbyuser~, DTTM_RCD_UPDATED = ~dttmrcdupdated~, LOG_TEXT = ~logtext~, LOG_TEXT_HTMLCOMMENTS = ~logtexthtml~, READY_FOR_EXTRACT = ~readyforextract~ " +
                    "WHERE LOG_ID = ~logid~");

                string username = userLogin.LoginName;
                string dttmrc = Conversion.ToDbDateTime(DateTime.Now);

                dictParams.Add("tableid", claimsActivityLog.TableId);
                dictParams.Add("operationcode", claimsActivityLog.OperationCode);
                dictParams.Add("activiytypecode", claimsActivityLog.ActivityTypeCode);
                dictParams.Add("updatedbyuser", username);
                dictParams.Add("dttmrcdupdated", dttmrc);
                dictParams.Add("logtext", claimsActivityLog.LogText?.Replace("'", "''"));
                dictParams.Add("logtexthtml", claimsActivityLog.LogTextHtmlComments?.Replace("'", "''"));                
                dictParams.Add("readyforextract", claimsActivityLog.ReadyForExtract);
                dictParams.Add("logid", logId);

                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sqlQuery.ToString(), dictParams);
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ClaimActLog.Save.Err", userLogin.ClientId), p_objEx);
            }

            return claimsActivityLog;
        }

        /// <summary>Deletes the claims activity log.</summary>
        /// <param name="logId">The log identifier.</param>
        /// <param name="userLogin">The user login.</param>
        /// <exception cref="RMAppException">ClaimActLog.Delete.Err.</exception>
        public void DeleteClaimsActivityLog(int logId, UserLogin userLogin)
        {
            StringBuilder deleteSqlQuery = new StringBuilder();
            Dictionary<string, int> dictParams = new Dictionary<string, int>();
            try
            {
                deleteSqlQuery = deleteSqlQuery.Append("DELETE FROM CLAIM_ACT_LOG_DEF WHERE LOG_ID = ~logid~");
                dictParams.Add("logid", logId);
                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, deleteSqlQuery.ToString(), dictParams);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ClaimActLog.Delete.Err", userLogin.ClientId), p_objEx);
            }
        }

        private string SetActivityData(string shortCode, string description)
        {
            string activityData = string.Empty;
            if (!string.IsNullOrEmpty(shortCode) && !string.IsNullOrEmpty(description))
            {
                activityData = shortCode + " " + description;
            }
            else
            {
                if (!string.IsNullOrEmpty(shortCode))
                {
                    activityData = shortCode;
                }
                else if (!string.IsNullOrEmpty(description))
                {
                    activityData = description;
                }
            }

            return activityData;
        }
    }
}
