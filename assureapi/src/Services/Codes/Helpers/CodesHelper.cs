// <copyright file="CodesHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.CodesAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Configuration.Internal;
    using System.Data;
    using System.Linq;
    using System.Reflection;
    using System.Text;
    using Amazon.Runtime;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Settings;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Org.BouncyCastle.Asn1.Cmp;
    using Conversion = Common.Conversion;
    using RMConfigurationManager = Common.RMConfigurationManager;

    /// <summary>
    /// CodesHelper.
    /// </summary>
    internal class CodesHelper
    {
        /// <summary>
        /// CodesHelper.
        /// </summary>
        /// <param name="connectionString">The connectionString.</param>
        /// <param name="clientId">The clientId.</param>
        /// <param name="langCode">The Lang Code.</param>
        /// <param name="authToken">The Auth Token.</param>
        public CodesHelper(string connectionString, int clientId, int langCode, string authToken)
        {
            this.m_sConnectionString = connectionString;
            this.m_iClientId = clientId;
            this.langCode = langCode;
            this.authToken = authToken;
        }

        private readonly string m_sConnectionString = string.Empty;
        private readonly int m_iClientId = 0;
        private readonly int langCode = 0;
        private readonly string authToken = string.Empty;

        /// <summary>
        /// DatafieldString.
        /// </summary>
        /// <returns>string.</returns>
        internal static string DatafieldString()
        {
            return "AND CODES.IS_DATA_FIELD =-1";
        }

        /// <summary>
        /// EvaluateTriggerDatesFunds.
        /// </summary>
        /// <param name="sSQL">query.</param>
        /// <param name="p_objRequest">request.</param>
        /// <param name="sToday">today.</param>
        /// <param name="p_sSessionClaimId">sess claim Id.</param>
        /// <param name="sqlParameters">params.</param>
        internal static void EvaluateTriggerDatesFunds(
            StringBuilder sSQL,
            CodeTypeRequestParam p_objRequest,
            string sToday,
            string p_sSessionClaimId,
            Dictionary<string, object> sqlParameters)
        {
            int sessionClaimId = 0;
            bool bSuccess = false;
            sessionClaimId = Conversion.CastToType<int>(p_sSessionClaimId, out bSuccess);
            if (!string.IsNullOrEmpty(p_objRequest.ClaimId))
            {
                sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");

                AppendDateFilter(sSQL, p_objRequest, sToday, sqlParameters, sessionClaimId);
            }
            else if (!string.IsNullOrEmpty(p_objRequest.TransId) && string.IsNullOrEmpty(p_objRequest.ClaimId))
            {
                sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='FUNDS.TRANS_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='FUNDS.TRANS_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.SplitDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='FUNDS.TRANS_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + p_objRequest.SplitDate + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='FUNDS.TRANS_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.SplitDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.SplitDate + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "'))");
            }
            else if (string.IsNullOrEmpty(p_objRequest.ClaimId) && !string.IsNullOrEmpty(p_objRequest.EventId))
            {
                sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "'))");
            }
            else if (string.IsNullOrEmpty(p_objRequest.ClaimId) && !string.IsNullOrEmpty(p_objRequest.PolicyId))
            {
                sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "'))");
            }
            else
            {
                sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "')) ");
            }
        }

        /// <summary>
        /// AppendDateFilter.
        /// </summary>
        /// <param name="sSQL">query.</param>
        /// <param name="p_objRequest">request.</param>
        /// <param name="sToday">today date.</param>
        /// <param name="sqlParameters">parametes.</param>
        /// <param name="sessionClaimId">session Claim Id.</param>
        internal static void AppendDateFilter(StringBuilder sSQL, CodeTypeRequestParam p_objRequest, string sToday, Dictionary<string, object> sqlParameters, int sessionClaimId)
        {
            if (!string.IsNullOrEmpty(p_objRequest.EventDate) && p_objRequest.EventDate.Length > 0)
            {
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<=~p_sEventDate~ AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>=~p_sEventDate~) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<=~p_sEventDate~ AND CODES.EFF_END_DATE>=~p_sEventDate~) ");
                sqlParameters.Add("p_sEventDate", p_objRequest.EventDate);
            }

            if ((sessionClaimId > 0 && !string.IsNullOrEmpty(p_objRequest.SessionClaimId)) || (!string.IsNullOrEmpty(p_objRequest.PolicyId)))
            {
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
            }

            if (!string.IsNullOrEmpty(p_objRequest.SplitDate))
            {
                sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='FUNDS.TRANS_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='FUNDS.TRANS_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.SplitDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='FUNDS.TRANS_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + p_objRequest.SplitDate + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='FUNDS.TRANS_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.SplitDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.SplitDate + "')) ");
            }

            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "'))");
        }

        /// <summary>
        /// EvaluateTriggerDatesClaimEvent.
        /// </summary>
        /// <param name="sSQL">qyery.</param>
        /// <param name="p_objRequest">request.</param>
        /// <param name="sToday">today.</param>
        /// <param name="p_sSessionClaimId">session cliam id.</param>
        /// <param name="sqlParameters">parameters.</param>
        internal static void EvaluateTriggerDatesClaimEvent(
            StringBuilder sSQL,
            CodeTypeRequestParam p_objRequest,
            string sToday,
            string p_sSessionClaimId,
            Dictionary<string, object> sqlParameters)
        {
            int sessionClaimId = 0;
            bool bSuccess = false;
            sessionClaimId = Conversion.CastToType<int>(p_sSessionClaimId, out bSuccess);
            if (!string.IsNullOrEmpty(p_objRequest.ClaimId))
            {
                sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");

                if (!string.IsNullOrEmpty(p_objRequest.EventDate) && p_objRequest.EventDate.Length > 0)
                {
                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<=~p_sEventDate~ AND CODES.EFF_END_DATE IS NULL) ");
                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>=~p_sEventDate~) ");
                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<=~p_sEventDate~ AND CODES.EFF_END_DATE>=~p_sEventDate~) ");
                    sqlParameters.Add("p_sEventDate", p_objRequest.EventDate);
                }

                if ((sessionClaimId > 0 && !string.IsNullOrEmpty(p_objRequest.SessionClaimId)) || (!string.IsNullOrEmpty(p_objRequest.PolicyId)))
                {
                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                }

                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "'))");
            }
            else if (string.IsNullOrEmpty(p_objRequest.ClaimId) && !string.IsNullOrEmpty(p_objRequest.EventId))
            {
                sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "'))");
            }
            else if (string.IsNullOrEmpty(p_objRequest.ClaimId) && !string.IsNullOrEmpty(p_objRequest.PolicyId))
            {
                sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "'))");
            }
            else
            {
                sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "')) ");
            }
        }

        /// <summary>
        /// GetExtraFilter.
        /// </summary>
        /// <param name="p_sTableName">table name.</param>
        /// <param name="sSQL">query.</param>
        /// <param name="m_sConnectionString">connection.</param>
        /// <param name="m_userid">userid.</param>
        internal static void GetExtraFilter(string p_sTableName, StringBuilder sSQL, string m_sConnectionString, int m_userid)
        {
            string sField = string.Empty;
            DbReader objReader = null;
            switch (p_sTableName)
            {
                case "ADJ_TEXT_TYPE":
                    sField = "ORG_SECURITY.GROUP_ADJ_TEXT_TYPES";
                    break;
                case "NOTE_TYPE_CODE":
                    sField = "ORG_SECURITY.GROUP_ENH_NOTES_TYPES";
                    break;
                default:
                    break;
            }

            if (!string.IsNullOrEmpty(sField))
            {
                StringBuilder besSql = new StringBuilder();
                besSql.AppendFormat("select {0} from ORG_SECURITY ", sField);
                besSql.AppendFormat(" where group_id in (select GROUP_MAP.SUPER_GROUP_ID from ORG_SECURITY_USER inner join GROUP_MAP on ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID and  USER_ID IN (" + m_userid + "))");
                using (objReader = DbFactory.GetDbReader(m_sConnectionString, besSql.ToString()))
                {
                    while (objReader.Read())
                    {
                        string sReturn = string.Empty;
                        sReturn = objReader.GetValue(0).ToString().Trim();
                        if (!string.IsNullOrEmpty(sReturn))
                        {
                            string substr = sReturn.Substring(0, 1);
                            if (substr == "-")
                            {
                                sReturn = sReturn.Substring(1);
                                sSQL.Append(" AND CODES.CODE_ID NOT IN" + "(" + sReturn + ")");
                            }
                            else
                            {
                                sSQL.Append(" AND CODES.CODE_ID IN" + "(" + sReturn + ")");
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// PrepareMultilingualQuery.
        /// </summary>
        /// <param name="p_sSQL">query.</param>
        /// <param name="p_sTableName">table name.</param>
        /// <param name="m_sLanguageCode">language code.</param>
        /// <param name="configuration">config.</param>
        /// <param name="clientId">client id.</param>
        /// <param name="authToken">auth token.</param>
        /// <returns>String builder object.</returns>
        internal static StringBuilder PrepareMultilingualQuery(string p_sSQL, string p_sTableName, string m_sLanguageCode, IConfiguration configuration, int clientId, string authToken)
        {
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            StringBuilder sReturn = new StringBuilder();
            string sBaseLangCode = RMConfigurationManager.GetAppSetting(configuration, "RMABaseLangCodeWithCulture", string.Empty, clientId, 0, authToken).ToString().Split('|')[0];
            int iIndex = p_sSQL.IndexOf("ORDER BY");
            int iOrderIndex = -1;
            string sOrderByCmd = p_sSQL.Substring(iIndex);
            string sOrderByQuery = string.Empty;
            string[] arrOrderByQueries = null;
            p_sSQL = p_sSQL.Replace(sOrderByCmd, "");
            string sOrderBy = string.Empty;
            sqlParameters.Add("p_sTableName", p_sTableName);
            if (!string.IsNullOrEmpty(sOrderByCmd))
            {
                arrOrderByQueries = sOrderByCmd.Split(',');
                int i = 1;
                foreach (string sQuery in arrOrderByQueries)
                {
                    sOrderByQuery = sQuery.Replace("ORDER BY", "");
                    sOrderByQuery = sOrderByQuery.Trim();
                    iOrderIndex = p_sSQL.IndexOf(sOrderByQuery, 0);
                    sOrderByQuery = p_sSQL.Substring(iOrderIndex, sOrderByQuery.Length);
                    p_sSQL = p_sSQL.Remove(iOrderIndex, sOrderByQuery.Length);
                    p_sSQL = p_sSQL.Insert(iOrderIndex, sOrderByQuery + " CODE" + i);
                    sOrderBy = sOrderBy + sQuery.Replace(sOrderByQuery, " CODE" + i) + ",";
                    i++;
                }
            }

            sReturn.Append(p_sSQL.Replace("1033", m_sLanguageCode.ToString()) + " UNION " + p_sSQL.Replace("1033", sBaseLangCode) + @" AND CODES.CODE_ID NOT IN (SELECT CODES.CODE_ID FROM CODES INNER JOIN CODES_TEXT
                                          ON CODES.CODE_ID = CODES_TEXT.CODE_ID WHERE CODES.TABLE_ID = (SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = '~p_sTableName~') AND CODES_TEXT.LANGUAGE_CODE = " + m_sLanguageCode.ToString() + ")");
            if (!string.IsNullOrEmpty(sOrderBy))
            {
                string sComma = sOrderBy.Substring(sOrderBy.Length - 1, 1);
                if (!string.IsNullOrEmpty(sComma))
                {
                    sOrderBy.Substring(0, sOrderBy.Length - 1);
                }
                else
                {
                    sReturn.Append(sOrderBy);
                }
            }

            return sReturn;
        }

        /// <summary>
        /// The SortingAndPaging.
        /// </summary>
        /// <param name="dtCodes">data table.</param>
        /// <param name="lStartAt">start at.</param>
        /// <param name="p_sSortColumn">sort column.</param>
        /// <param name="p_sSortOrder">sort order.</param>
        /// <param name="p_bShowCodesInMultiplePages">pages.</param>
        /// <param name="mAX_CODES_PER_PAGE">max record per page.</param>
        internal static void SortingAndPaging(
            ref DataTable dtCodes,
            long lStartAt,
            string p_sSortColumn,
            string p_sSortOrder,
            bool p_bShowCodesInMultiplePages,
            int mAX_CODES_PER_PAGE)
        {
            if (string.IsNullOrEmpty(p_sSortColumn) == false)
            {
                dtCodes.DefaultView.Sort = p_sSortColumn + " " + p_sSortOrder;
                dtCodes = dtCodes.DefaultView.ToTable();
            }

            for (int i = 0; i < dtCodes.Rows.Count; i++)
            {
                dtCodes.Rows[i][0] = i + 1;
            }

            if (p_bShowCodesInMultiplePages)
            {
                dtCodes.DefaultView.RowFilter = "AutoID >=" + Convert.ToString(lStartAt) + " and AutoID <=" + Convert.ToString(lStartAt + mAX_CODES_PER_PAGE - 1);
            }

            dtCodes = dtCodes.DefaultView.ToTable();
        }

        /// <summary>
        /// GetLookupString.
        /// </summary>
        /// <param name="lookupString">lookup string.</param>
        /// <param name="objSysSetting">sys settings.</param>
        /// <param name="p_sLookupTemp">temp lookup.</param>
        /// <param name="escapeSeq">escape sequence.</param>
        /// <param name="p_sLookupDesc">description.</param>
        /// <param name="pDescSearch">desc search.</param>
        /// <returns>lookup string.</returns>
        internal static string GetLookupString(string lookupString, SysSettings objSysSetting, out string p_sLookupTemp, out string escapeSeq, out string p_sLookupDesc, out bool pDescSearch)
        {
            string sLookupCode = string.Empty;
            string sLookupDesc = string.Empty;
            string escapeSequence = string.Empty;
            string outLookupString = string.Empty;
            string sLookupTemp = string.Empty;
            outLookupString = CommonFunctions.HTMLCustomDecode(lookupString);
            bool searchDesc = true;

            if (lookupString.Contains("_"))
            {
                escapeSequence = " ESCAPE '/'";
                outLookupString = outLookupString.Insert(outLookupString.IndexOf("_"), "/");
            }

            if (outLookupString.Contains("\",\""))
            {
                sLookupTemp = outLookupString;
                sLookupCode = outLookupString.Substring(1, outLookupString.IndexOf("\",\"")).Replace("\"", "");
                sLookupDesc = outLookupString.Substring(outLookupString.IndexOf("\",\"") + 3).Replace("\"", "");
                outLookupString = sLookupCode;
                outLookupString = outLookupString.Trim();
                outLookupString = outLookupString.Replace("'", "''");
                outLookupString = outLookupString.Replace("%", "");
                sLookupDesc = sLookupDesc.Trim();
                sLookupDesc = sLookupDesc.Replace("'", "''");
                sLookupDesc = sLookupDesc.Replace("%", "");

                outLookupString = "%" + outLookupString + "%";
                sLookupDesc = "%" + sLookupDesc + "%";
            }
            else if (outLookupString.StartsWith("*") && outLookupString.EndsWith("*"))
            {
                outLookupString = outLookupString.Trim();
                outLookupString = outLookupString.Replace("'", "''");
                outLookupString = outLookupString.Replace("%", "");
                outLookupString = outLookupString.Replace("*", "%");
                searchDesc = false;
            }
            else
            {
                outLookupString = outLookupString.Trim();
                outLookupString = outLookupString.Replace("'", "''");
                outLookupString = outLookupString.Replace("%", "");
                searchDesc = Convert.ToBoolean(objSysSetting.SearchCodeDescription);
                if (objSysSetting.SearchCodeDescription != 0)
                {
                    outLookupString = "%" + outLookupString + "%";
                }
                else
                {
                    outLookupString = outLookupString + "%";
                    if (outLookupString.StartsWith("*"))
                    {
                        outLookupString = outLookupString.Remove(0, 1);
                        outLookupString = "%" + outLookupString;
                    }
                }
            }

            pDescSearch = searchDesc;
            p_sLookupDesc = sLookupDesc;
            p_sLookupTemp = sLookupTemp;
            escapeSeq = escapeSequence;
            return outLookupString;
        }

        /// <summary>
        /// AppendSearchLobLimit.
        /// </summary>
        /// <param name="p_sLookupString">lookup string.</param>
        /// <param name="p_bDescriptionSearch">Description Search.</param>
        /// <param name="escapeSequence">escape Sequence.</param>
        /// <param name="sLOBSQL">LOB SQL.</param>
        /// <param name="sLimitsSQL">Limit SQL.</param>
        /// <param name="bOracleCaseInSensitive">Oracle Case InSensitive.</param>
        /// <param name="sSQL">query.</param>
        /// <param name="sLookupTemp">Lookup Temp.</param>
        /// <param name="m_bIsOracle">Is Oracle.</param>
        /// <param name="sLookupDesc">Lookup Desc.</param>
        /// <param name="sysSettings">sys Settings.</param>
        /// <param name="p_objRequest">request.</param>
        /// <param name="sqlParameters">query Parameters.</param>
        internal static void AppendSearchLobLimit(
            string p_sLookupString,
            bool p_bDescriptionSearch,
            string escapeSequence,
            string sLOBSQL,
            string sLimitsSQL,
            bool bOracleCaseInSensitive,
            StringBuilder sSQL,
            string sLookupTemp,
            bool m_bIsOracle,
            string sLookupDesc,
            SysSettings sysSettings,
            CodeTypeRequestParam p_objRequest,
            Dictionary<string, object> sqlParameters)
        {
            if (!string.IsNullOrEmpty(p_sLookupString))
            {
                if (p_bDescriptionSearch)
                {
                    CreateQueryWithDecSearch(p_sLookupString, escapeSequence, sLOBSQL, sLimitsSQL, bOracleCaseInSensitive, sSQL, m_bIsOracle, p_objRequest, sqlParameters);
                }
                else
                {
                    if (sLookupTemp.Contains("\",\""))
                    {
                        CreateQueryWithEscape(p_sLookupString, sLookupDesc, escapeSequence, sLOBSQL, sLimitsSQL, bOracleCaseInSensitive, sSQL, p_objRequest, sqlParameters);
                    }
                    else
                    {
                        OracleCaseQuery(p_sLookupString, escapeSequence, sLOBSQL, sLimitsSQL, bOracleCaseInSensitive, sSQL, sysSettings, p_objRequest, sqlParameters);
                    }
                }
            }
            else
            {
                AddLimitLobQuery(sSQL, sLOBSQL, sLimitsSQL, p_objRequest, sqlParameters);
            }
        }

        /// <summary>
        /// CreateQueryWithEscape.
        /// </summary>
        /// <param name="p_sLookupString">Lookup String.</param>
        /// <param name="sLookupDesc">Lookup Desc.</param>
        /// <param name="escapeSequence">escape Sequence.</param>
        /// <param name="sLOBSQL">LOB SQL.</param>
        /// <param name="sLimitsSQL">Limits SQL.</param>
        /// <param name="bOracleCaseInSensitive">Oracle Case InSensitive.</param>
        /// <param name="sSQL">query.</param>
        /// <param name="p_objRequest">reques.</param>
        /// <param name="sqlParameters">parameters.</param>
        internal static void CreateQueryWithEscape(string p_sLookupString, string sLookupDesc, string escapeSequence, string sLOBSQL, string sLimitsSQL, bool bOracleCaseInSensitive, StringBuilder sSQL, CodeTypeRequestParam p_objRequest, Dictionary<string, object> sqlParameters)
        {
            {
                if (bOracleCaseInSensitive)
                {
                    sSQL.Append(" AND ((UPPER(CODES.SHORT_CODE) LIKE '" + p_sLookupString + "'" + escapeSequence + " AND UPPER(CODES_TEXT.CODE_DESC) LIKE '" + sLookupDesc + "' ) OR (UPPER(CODES.SHORT_CODE) LIKE '" + sLookupDesc + "' AND UPPER(CODES_TEXT.CODE_DESC) LIKE '" + p_sLookupString + "'" + escapeSequence + " ) ) " + sLOBSQL + sLimitsSQL + " AND UPPER(CODES.SHORT_CODE) >= ~p_sIndexupper~ ");
                    if (!string.IsNullOrEmpty(sLOBSQL))
                    {
                        sqlParameters.Add("p_sLOB", p_objRequest.LOB);
                    }

                    sqlParameters.Add("p_sIndexupper", p_objRequest.Index.ToUpper());
                }
                else
                {
                    sSQL.Append(" AND ((CODES.SHORT_CODE LIKE '" + p_sLookupString + "'" + escapeSequence + " AND CODES_TEXT.CODE_DESC LIKE '" + sLookupDesc + "' ) OR (CODES.SHORT_CODE LIKE '" + sLookupDesc + "' AND CODES_TEXT.CODE_DESC LIKE '" + p_sLookupString + "'" + escapeSequence + " ) )  " + sLOBSQL + sLimitsSQL + " AND CODES.SHORT_CODE >= ~p_sIndex~ ");
                    if (!string.IsNullOrEmpty(sLOBSQL))
                    {
                        sqlParameters.Add("p_sLOB", p_objRequest.LOB);
                    }

                    sqlParameters.Add("p_sIndex", p_objRequest.Index);
                }
            }
        }

        /// <summary>
        /// CreateQueryWithDecSearch.
        /// </summary>
        /// <param name="p_sLookupString">Lookup String.</param>
        /// <param name="escapeSequence">escape Sequence.</param>
        /// <param name="sLOBSQL">LOB SQL.</param>
        /// <param name="sLimitsSQL">Limits SQL.</param>
        /// <param name="bOracleCaseInSensitive">Oracle Case InSensitive.</param>
        /// <param name="sSQL">query.</param>
        /// <param name="m_bIsOracle">IsOracle.</param>
        /// <param name="p_objRequest">reques.</param>
        /// <param name="sqlParameters">parameters.</param>
        internal static void CreateQueryWithDecSearch(
            string p_sLookupString,
            string escapeSequence,
            string sLOBSQL,
            string sLimitsSQL,
            bool bOracleCaseInSensitive,
            StringBuilder sSQL,
            bool m_bIsOracle,
            CodeTypeRequestParam p_objRequest,
            Dictionary<string, object> sqlParameters)
        {
            if (bOracleCaseInSensitive)
            {
                sSQL.Append(" AND UPPER(CODES.SHORT_CODE || ' ' ||CODES_TEXT.CODE_DESC) LIKE '" + p_sLookupString + "'" + escapeSequence + " " + sLOBSQL + sLimitsSQL + " AND UPPER(CODES.SHORT_CODE) >= ~p_sIndexupper~ ");
                if (!string.IsNullOrEmpty(sLOBSQL))
                {
                    sqlParameters.Add("p_sLOB", p_objRequest.LOB);
                }

                sqlParameters.Add("p_sIndexupper", p_objRequest.Index.ToUpper());
            }
            else if (m_bIsOracle)
            {
                sSQL.Append(" AND CODES.SHORT_CODE || ' ' || CODES_TEXT.CODE_DESC LIKE '" + p_sLookupString + "'" + escapeSequence + " " + sLOBSQL + sLimitsSQL + " AND CODES.SHORT_CODE >= ~p_sIndex~ ");
                if (!string.IsNullOrEmpty(sLOBSQL))
                {
                    sqlParameters.Add("p_sLOB", p_objRequest.LOB);
                }

                sqlParameters.Add("p_sIndex", p_objRequest.Index);
            }
            else
            {
                sSQL.Append(" AND CODES.SHORT_CODE + ' ' + CODES_TEXT.CODE_DESC LIKE '" + p_sLookupString + "'" + escapeSequence + " " + sLOBSQL + sLimitsSQL + " AND CODES.SHORT_CODE >= ~p_sIndex~ ");
                if (!string.IsNullOrEmpty(sLOBSQL))
                {
                    sqlParameters.Add("p_sLOB", p_objRequest.LOB);
                }

                sqlParameters.Add("p_sIndex", p_objRequest.Index);
            }
        }

        /// <summary>
        /// OracleCaseQuery.
        /// </summary>
        /// <param name="p_sLookupString">p_sLookup String.</param>
        /// <param name="escapeSequence">escape Sequence.</param>
        /// <param name="sLOBSQL">sLOB SQL.</param>
        /// <param name="sLimitsSQL">sLimits SQL.</param>
        /// <param name="bOracleCaseInSensitive">bOracle CaseInSensitive.</param>
        /// <param name="sSQL">SQL.</param>
        /// <param name="sysSettings">sys Settings.</param>
        /// <param name="p_objRequest">p_obj Request.</param>
        /// <param name="sqlParameters">sql Parameters.</param>
        internal static void OracleCaseQuery(string p_sLookupString,
            string escapeSequence,
            string sLOBSQL,
            string sLimitsSQL,
            bool bOracleCaseInSensitive,
            StringBuilder sSQL,
            SysSettings sysSettings,
            CodeTypeRequestParam p_objRequest,
            Dictionary<string, object> sqlParameters)
        {
            if (bOracleCaseInSensitive)
            {
                if (sysSettings.SearchCodeDescription == 0)
                {
                    sSQL.Append(" AND UPPER(CODES.SHORT_CODE) LIKE '" + p_sLookupString + "'" + escapeSequence + " " + sLOBSQL + sLimitsSQL + " AND UPPER(CODES.SHORT_CODE) >= ~p_sIndexupper~ ");
                    if (!string.IsNullOrEmpty(sLOBSQL))
                    {
                        sqlParameters.Add("p_sLOB", p_objRequest.LOB);
                    }

                    sqlParameters.Add("p_sIndexupper", p_objRequest.Index.ToUpper());
                }
                else
                {
                    sSQL.Append(" AND ((UPPER(CODES.SHORT_CODE) LIKE '" + p_sLookupString + "'" + escapeSequence + " " + sLOBSQL + sLimitsSQL + " AND UPPER(CODES.SHORT_CODE) >= ~p_sIndexupper~ ) OR (UPPER(CODES_TEXT.CODE_DESC) LIKE '%" + p_sLookupString + "'" + escapeSequence + ")) ");
                    if (!string.IsNullOrEmpty(sLOBSQL))
                    {
                        sqlParameters.Add("p_sLOB", p_objRequest.LOB);
                    }

                    sqlParameters.Add("p_sIndexupper", p_objRequest.Index.ToUpper());
                }
            }
            else
            {
                OracleCaseInsenstive(p_sLookupString, escapeSequence, sLOBSQL, sLimitsSQL, sSQL, sysSettings, p_objRequest, sqlParameters);
            }
        }

        /// <summary>
        /// OracleCaseInsenstive.
        /// </summary>
        /// <param name="p_sLookupString">p_sLookup String.</param>
        /// <param name="escapeSequence">escape Sequence.</param>
        /// <param name="sLOBSQL">sLOB SQL.</param>
        /// <param name="sLimitsSQL">sLimits SQL.</param>
        /// <param name="sSQL">SQL.</param>
        /// <param name="sysSettings">sys Settings.</param>
        /// <param name="p_objRequest">p_obj Request.</param>
        /// <param name="sqlParameters">sql Parameters.</param>
        internal static void OracleCaseInsenstive(string p_sLookupString, string escapeSequence, string sLOBSQL, string sLimitsSQL, StringBuilder sSQL, SysSettings sysSettings, CodeTypeRequestParam p_objRequest, Dictionary<string, object> sqlParameters)
        {
            {
                if (sysSettings.SearchCodeDescription == 0)
                {
                    sSQL.Append(" AND CODES.SHORT_CODE LIKE '" + p_sLookupString + "'" + escapeSequence + " " + sLOBSQL + sLimitsSQL + " AND CODES.SHORT_CODE >= ~p_sIndex~ ");
                    if (!string.IsNullOrEmpty(sLOBSQL))
                    {
                        sqlParameters.Add("p_sLOB", p_objRequest.LOB);
                    }

                    sqlParameters.Add("p_sIndex", p_objRequest.Index);
                }
                else
                {
                    sSQL.Append(" AND ((CODES.SHORT_CODE LIKE '" + p_sLookupString + "'" + escapeSequence + " " + sLOBSQL + sLimitsSQL + " AND CODES.SHORT_CODE >= ~p_sIndex~ ) OR (CODES_TEXT.CODE_DESC LIKE '%" + p_sLookupString + "'" + escapeSequence + "))");
                    if (!string.IsNullOrEmpty(sLOBSQL))
                    {
                        sqlParameters.Add("p_sLOB", p_objRequest.LOB);
                    }

                    sqlParameters.Add("p_sIndex", p_objRequest.Index);
                }
            }
        }

        /// <summary>
        /// the AppendSearchString.
        /// </summary>
        /// <param name="p_sLookupString">Lookup String.</param>
        /// <param name="p_bDescriptionSearch">Description Search.</param>
        /// <param name="escapeSequence">escape Sequence.</param>
        /// <param name="sSQL">sql.</param>
        /// <param name="sLookupTemp">Lookup Temp.</param>
        /// <param name="sLookupDesc">Lookup Desc.</param>
        /// <param name="bOracleCaseInSensitive">Oracle Case InSensitive.</param>
        /// <param name="m_bIsOracle">IsOracle.</param>
        /// <param name="sysSettings">sys Settings.</param>
        /// <param name="p_objRequest">request.</param>
        /// <param name="sqlParameters">parameters.</param>
        internal static void AppendSearchString(
            string p_sLookupString,
            bool p_bDescriptionSearch,
            string escapeSequence,
            StringBuilder sSQL,
            string sLookupTemp,
            string sLookupDesc,
            bool bOracleCaseInSensitive,
            bool m_bIsOracle,
            SysSettings sysSettings,
            CodeTypeRequestParam p_objRequest,
            Dictionary<string, object> sqlParameters)
        {
            if (p_bDescriptionSearch)
            {
                if (bOracleCaseInSensitive)
                {
                    sSQL.Append(" AND UPPER(CODES.SHORT_CODE || ' ' ||CODES_TEXT.CODE_DESC) LIKE '" + p_sLookupString + "'" + escapeSequence + " AND UPPER(CODES.SHORT_CODE) >= ~p_sIndexupper~ ");
                    sqlParameters.Add("p_sIndexupper", p_objRequest.Index.ToUpper());
                }
                else if (m_bIsOracle)
                {
                    sSQL.Append(" AND CODES.SHORT_CODE || ' ' || CODES_TEXT.CODE_DESC LIKE '" + p_sLookupString + "'" + escapeSequence + " AND CODES.SHORT_CODE >= ~p_sIndex~ ");
                    sqlParameters.Add("p_sIndex", p_objRequest.Index);
                }
                else
                {
                    sSQL.Append(" AND CODES.SHORT_CODE + ' ' + CODES_TEXT.CODE_DESC LIKE '" + p_sLookupString + "'" + escapeSequence + " AND CODES.SHORT_CODE >= ~p_sIndex~ ");
                    sqlParameters.Add("p_sIndex", p_objRequest.Index);
                }
            }
            else
            {
                AppendEscapeSequenceDescription(p_objRequest, sLookupTemp, bOracleCaseInSensitive, sSQL, p_sLookupString, escapeSequence, sLookupDesc, sqlParameters, sysSettings);
            }
        }

        /// <summary>
        /// AppendEscapeSequenceDescription.
        /// </summary>
        /// <param name="p_objRequest">CodeType Request Param.</param>
        /// <param name="sLookupTemp">Lookup Temp.</param>
        /// <param name="bOracleCaseInSensitive">Oracle CaseInSensitive.</param>
        /// <param name="sSQL">qyery</param>
        /// <param name="p_sLookupString">search string.</param>
        /// <param name="escapeSequence">escape sequence.</param>
        /// <param name="sLookupDesc">desc.</param>
        /// <param name="sqlParameters">parameters.</param>
        /// <param name="sysSettings">settings.</param>
        private static void AppendEscapeSequenceDescription(CodeTypeRequestParam p_objRequest, string sLookupTemp, bool bOracleCaseInSensitive, StringBuilder sSQL, string p_sLookupString, string escapeSequence, string sLookupDesc, Dictionary<string, object> sqlParameters, SysSettings sysSettings)
        {
            if (sLookupTemp.Contains("\",\""))
            {
                AddEscapeSecquence(p_objRequest, bOracleCaseInSensitive, sSQL, p_sLookupString, escapeSequence, sLookupDesc, sqlParameters, sysSettings);
            }
            else
            {
                if (bOracleCaseInSensitive)
                {
                    if (sysSettings.SearchCodeDescription == 0)
                    {
                        sSQL.Append(" AND UPPER(CODES.SHORT_CODE) LIKE '" + p_sLookupString + "'" + escapeSequence + " AND UPPER(CODES.SHORT_CODE) >= ~p_sIndexupper~ ");
                        sqlParameters.Add("p_sIndexupper", p_objRequest.Index.ToUpper());
                    }
                    else
                    {
                        sSQL.Append(" AND ((UPPER(CODES.SHORT_CODE) LIKE '" + p_sLookupString + "'" + escapeSequence + " AND UPPER(CODES.SHORT_CODE) >= ~p_sIndexupper~ ) OR (UPPER(CODES_TEXT.CODE_DESC) LIKE '%" + p_sLookupString + "'" + escapeSequence + ")) ");
                        sqlParameters.Add("p_sIndexupper", p_objRequest.Index.ToUpper());
                    }
                }
                else
                {
                    if (sysSettings.SearchCodeDescription == 0)
                    {
                        sSQL.Append(" AND CODES.SHORT_CODE LIKE '" + p_sLookupString + "'" + escapeSequence + " AND CODES.SHORT_CODE >= ~p_sIndex~ ");
                        sqlParameters.Add("p_sIndex", p_objRequest.Index);
                    }
                    else
                    {
                        sSQL.Append(" AND ((CODES.SHORT_CODE LIKE '" + p_sLookupString + "'" + escapeSequence + " AND CODES.SHORT_CODE >= ~p_sIndex~ ) OR (CODES_TEXT.CODE_DESC LIKE '%" + p_sLookupString + "'" + escapeSequence + "))");
                        sqlParameters.Add("p_sIndex", p_objRequest.Index);
                    }
                }
            }
        }

        /// <summary>
        /// AddEscapeSecquence.
        /// </summary>
        /// <param name="p_objRequest">CodeType Request Param.</param>
        /// <param name="bOracleCaseInSensitive">Oracle CaseInSensitive.</param>
        /// <param name="sSQL">qyery</param>
        /// <param name="p_sLookupString">search string.</param>
        /// <param name="escapeSequence">escape sequence.</param>
        /// <param name="sLookupDesc">desc.</param>
        /// <param name="sqlParameters">parameters.</param>
        /// <param name="sysSettings">settings.</param>
        private static void AddEscapeSecquence(CodeTypeRequestParam p_objRequest, bool bOracleCaseInSensitive, StringBuilder sSQL, string p_sLookupString, string escapeSequence, string sLookupDesc, Dictionary<string, object> sqlParameters, SysSettings sysSettings)
        {
            if (bOracleCaseInSensitive)
            {
                sSQL.Append(" AND ((UPPER(CODES.SHORT_CODE) LIKE '" + p_sLookupString + "'" + escapeSequence + " AND UPPER(CODES_TEXT.CODE_DESC) LIKE '" + sLookupDesc + "' ) OR (UPPER(CODES.SHORT_CODE) LIKE '" + sLookupDesc + "' AND UPPER(CODES_TEXT.CODE_DESC) LIKE '" + p_sLookupString + "'" + escapeSequence + " ) ) AND UPPER(CODES.SHORT_CODE) >= ~p_sIndexupper~ ");
                sqlParameters.Add("p_sIndexupper", p_objRequest.Index.ToUpper());
            }
            else
            {
                sSQL.Append(" AND ((CODES.SHORT_CODE LIKE '" + p_sLookupString + "'" + escapeSequence + " AND CODES_TEXT.CODE_DESC LIKE '" + sLookupDesc + "' ) OR (CODES.SHORT_CODE LIKE '" + sLookupDesc + "' AND CODES_TEXT.CODE_DESC LIKE '" + p_sLookupString + "'" + escapeSequence + " ) )  AND CODES.SHORT_CODE >= ~p_sIndex~ ");
                sqlParameters.Add("p_sIndex", p_objRequest.Index);
            }
        }

        /// <summary>
        /// TriggerDateCovGroup.
        /// </summary>
        /// <param name="date">date.</param>
        /// <param name="triggerOn">trigger On.</param>
        /// <param name="sSQL">sql.</param>
        internal static void TriggerDateCovGroup(string date, string triggerOn, StringBuilder sSQL)
        {
            switch (triggerOn.ToLower())
            {
                case "today":
                    sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND (CG.EFF_START_DATE IS NULL OR CG.EFF_START_DATE='') AND (CG.EFF_END_DATE IS NULL OR CG.EFF_END_DATE='')) ");
                    sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CG.EFF_START_DATE<='" + date + "' AND (CG.EFF_END_DATE IS NULL OR CG.EFF_END_DATE='')) ");
                    sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND (CG.EFF_START_DATE IS NULL OR CG.EFF_START_DATE='') AND CG.EFF_END_DATE>='" + date + "') ");
                    sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CG.EFF_START_DATE<='" + date + "' AND CG.EFF_END_DATE>='" + date + "') ");
                    break;
                case "eventdate":
                    sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND (CG.EFF_START_DATE IS NULL OR CG.EFF_START_DATE='') AND (CG.EFF_END_DATE IS NULL OR CG.EFF_END_DATE='')) ");
                    sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CG.EFF_START_DATE<='" + date + "' AND (CG.EFF_END_DATE IS NULL OR CG.EFF_END_DATE='')) ");
                    sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND (CG.EFF_START_DATE IS NULL OR CG.EFF_START_DATE='') AND CG.EFF_END_DATE>='" + date + "') ");
                    sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CG.EFF_START_DATE<='" + date + "' AND CG.EFF_END_DATE>='" + date + "') ");
                    break;
                case "claimdate":
                    sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND (CG.EFF_START_DATE IS NULL OR CG.EFF_START_DATE='') AND (CG.EFF_END_DATE IS NULL OR CG.EFF_END_DATE='')) ");
                    sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CG.EFF_START_DATE<='" + date + "' AND (CG.EFF_END_DATE IS NULL OR CG.EFF_END_DATE='')) ");
                    sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND (CG.EFF_START_DATE IS NULL OR CG.EFF_START_DATE='') AND CG.EFF_END_DATE>='" + date + "') ");
                    sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CG.EFF_START_DATE<='" + date + "' AND CG.EFF_END_DATE>='" + date + "') ");
                    break;
                case "policydate":
                    sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CG.EFF_START_DATE IS NULL OR CG.EFF_START_DATE='') AND (CG.EFF_END_DATE IS NULL OR CG.EFF_END_DATE='')) ");
                    sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CG.EFF_START_DATE<='" + date + "' AND (CG.EFF_END_DATE IS NULL OR CG.EFF_END_DATE='')) ");
                    sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CG.EFF_START_DATE IS NULL OR CG.EFF_START_DATE='') AND CG.EFF_END_DATE>='" + date + "') ");
                    sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CG.EFF_START_DATE<='" + date + "' AND CG.EFF_END_DATE>='" + date + "') ");
                    break;
            }
        }

        /// <summary>
        /// AddLimitLobQuery.
        /// </summary>
        /// <param name="sSQL">sql.</param>
        /// <param name="sLOBSQL">lob sql.</param>
        /// <param name="sLimitsSQL">limit sql.</param>
        /// <param name="p_objRequest">request.</param>
        /// <param name="sqlParameters">parameters.</param>
        private static void AddLimitLobQuery(StringBuilder sSQL, string sLOBSQL, string sLimitsSQL, CodeTypeRequestParam p_objRequest, Dictionary<string, object> sqlParameters)
        {
            if (!string.IsNullOrEmpty(sLOBSQL))
            {
                sSQL.Append(sLOBSQL);
                sqlParameters.Add("p_sLOB", p_objRequest.LOB);
            }

            sSQL.Append(sLimitsSQL);
        }

        /// <summary>
        /// ToListof.
        /// </summary>
        /// <typeparam name="T">T.</typeparam>
        /// <param name="table">table.</param>
        /// <returns>List.<T>.</returns>
        private static List<T> ToListof<T>(DataTable table) where T : new()
        {
            List<T> list = new List<T>();
            var typeProperties = typeof(T).GetProperties().Select(propertyInfo => new
            {
                PropertyInfo = propertyInfo,
                Type = Nullable.GetUnderlyingType(propertyInfo.PropertyType) ?? propertyInfo.PropertyType,
            }).ToList();

            foreach (var row in table.Rows.Cast<DataRow>())
            {
                T obj = new T();
                foreach (var typeProperty in typeProperties)
                {
                    object value = row[typeProperty.PropertyInfo.Name];
                    object safeValue = value == null || DBNull.Value.Equals(value)
                        ? null
                        : Convert.ChangeType(value, typeProperty.Type);

                    typeProperty.PropertyInfo.SetValue(obj, safeValue, null);
                }

                list.Add(obj);
            }

            return list;
        }

        /// <summary>
        /// Get Insured Eid.
        /// </summary>
        /// <param name="primaryPolicyId">primaryPolicyId.</param>
        /// <param name="m_sConnectionString">m_sConnectionString.</param>
        /// <returns>string.</returns>
        private string GetInsuredEid(string primaryPolicyId, string m_sConnectionString)
        {
            if (!string.IsNullOrEmpty(primaryPolicyId) && Conversion.ConvertStrToInteger(primaryPolicyId) > 0)
            {
                Dictionary<string, object> sqlParameter = new Dictionary<string, object>
                {
                    { "policyId", primaryPolicyId },
                };
                string query = "SELECT INSURED_EID FROM POLICY_X_INSURED WHERE POLICY_ID = ~policyId~";
                List<string> insuredIds = new List<string>();
                using (DbReader objReader = DbFactory.ExecuteReader(m_sConnectionString, query, sqlParameter))
                {
                    while (objReader.Read())
                    {
                        insuredIds.Add(Conversion.ConvertObjToStr(objReader.GetValue("INSURED_EID")));
                    }
                }

                return string.Join(',', insuredIds);
            }

            return string.Empty;
        }

        /// <summary>
        /// GetLossCode.
        /// </summary>
        /// <param name="policyCovId">policy Cov Id.</param>
        /// <param name="m_sConnectionString">Connection String.</param>
        /// <returns></returns>
        private string GetLossCode(string policyCovId, string m_sConnectionString)
        {
            if (!string.IsNullOrEmpty(policyCovId) && Conversion.ConvertStrToInteger(policyCovId) > 0)
            {
                Dictionary<string, object> sqlParameter = new Dictionary<string, object>();
                sqlParameter.Add("policyCovId", policyCovId);
                string query = "SELECT LOSS_CODE FROM COVERAGE_X_LOSS WHERE POLCVG_ROW_ID = ~policyCovId~";
                using DbReader objReader = DbFactory.ExecuteReader(m_sConnectionString, query, sqlParameter);
                if (objReader.Read())
                {
                    return Conversion.ConvertObjToStr(objReader.GetValue("LOSS_CODE"));
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// GetFundSplitData.
        /// </summary>
        /// <param name="transId">trans Id.</param>
        /// <param name="p_objRequest">request.</param>
        internal void GetFundSplitData(int transId, CodeTypeRequestParam p_objRequest)
        {
            Dictionary<string, object> sqlParameter = new Dictionary<string, object>
            {
                { "txnId", transId },
            };
            string query = "SELECT CLAIM_ID, FUNDS.TRANS_ID, IS_FIRST_FINAL, RC_ROW_ID, FUNDS.TRANS_DATE FROM FUNDS INNER JOIN FUNDS_TRANS_SPLIT ON FUNDS.TRANS_ID = FUNDS_TRANS_SPLIT.TRANS_ID WHERE FUNDS.TRANS_ID = ~txnId~";
            using DbReader objReader = DbFactory.ExecuteReader(this.m_sConnectionString, query, sqlParameter);
            if (objReader.Read())
            {
                p_objRequest.IsFFPmt = Conversion.ConvertObjToStr(objReader.GetValue("IS_FIRST_FINAL"));
                p_objRequest.RcRowId = Conversion.ConvertObjToStr(objReader.GetValue("RC_ROW_ID"));
                p_objRequest.SplitDate = Conversion.ConvertObjToStr(objReader.GetValue("TRANS_DATE"));
            }
        }

        /// <summary>
        /// GetPageSize.
        /// </summary>
        /// <param name="p_lPageNumber">Page Number.</param>
        /// <param name="mAX_CODES_PER_PAGE">max record per page.</param>
        /// <param name="lRecordCount">record count.</param>
        /// <param name="pageCount">page count.</param>
        /// <returns>page size.</returns>
        private long GetPageSize(long p_lPageNumber, long mAX_CODES_PER_PAGE, long lRecordCount, out long pageCount)
        {
            long lStartAt = 0;
            long lPageCount = lRecordCount / mAX_CODES_PER_PAGE;
            if ((lRecordCount % mAX_CODES_PER_PAGE) != 0)
            {
                lPageCount += 1;
            }

            if (p_lPageNumber == 1)
            {
                lStartAt = 1;
            }
            else
            {
                lStartAt = ((p_lPageNumber - 1) * mAX_CODES_PER_PAGE) + 1;
            }

            pageCount = lPageCount;
            return lStartAt;
        }

        /// <summary>
        /// ToDataTable.
        /// </summary>
        /// <typeparam name="T">T.</typeparam>
        /// <param name="items">items.</param>
        /// <returns>DataTable.</returns>
        private DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            PropertyInfo[] props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in props)
            {
                dataTable.Columns.Add(prop.Name);
            }

            foreach (T item in items)
            {
                var values = new object[props.Length];
                for (int i = 0; i < props.Length; i++)
                {
                    values[i] = props[i].GetValue(item, null);
                }

                dataTable.Rows.Add(values);
            }

            return dataTable;
        }

        /// <summary>
        /// CodeRelation.
        /// </summary>
        /// <param name="dependent">dependent.</param>
        /// <param name="relPkey">relPkey.</param>
        /// <returns>string.</returns>
        internal string CodeRelation(string dependent, out string relPkey)
        {
            string[] relation = dependent.Split(':');
            StringBuilder pkey = new StringBuilder();
            StringBuilder pcode = new StringBuilder();
            for (int i = 0; i < relation.Length; i++)
            {
                if (i % 2 == 0)
                {
                    pkey.Append(relation[i] + ",");
                }
                else
                {
                    pcode.Append(relation[i] + ",");
                }
            }

            relPkey = pkey.ToString().TrimEnd(',');
            return pcode.ToString().TrimEnd(',');
        }

        /// <summary>
        /// CodeListType.
        /// </summary>
        /// <param name="iClaimid">Claimid.</param>
        /// <param name="p_sSQL">sql.</param>
        /// <param name="p_lRecordCount">Record Count.</param>
        /// <param name="p_lPageNumber">Page Number.</param>
        /// <param name="p_sTableName">Table Name.</param>
        /// <param name="p_sTriggerDate">Trigger Date.</param>
        /// <param name="p_sFormName">Form Name.</param>
        /// <param name="p_sShowCheckBox">Show CheckBox.</param>
        /// <param name="p_sSortColumn">Sort Column.</param>
        /// <param name="p_sSortOrder">Sort Order.</param>
        /// <param name="p_ObjCache">Obj Cache.</param>
        /// <param name="p_bShowCodesInMultiplePages">Show Codes In Multiple Pages.</param>
        /// <param name="mAX_CODES_PER_PAGE">mAX CODES PER PAGE.</param>
        /// <param name="iPolSystemId">Pol System Id.</param>
        /// <param name="bIsMobileAdjuster">Is Mobile Adjuster.</param>
        /// <param name="m_bIsSecurityDatabase">IsSecurityDatabase.</param>
        /// <param name="isCodesTable">is Codes Table.</param>
        /// <param name="sqlParameters">parameters.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connection Strings.</param>
        /// <param name="parentCodefilter">parent Code filter.</param>
        /// <param name="bOracleCaseInSensitive">Oracle Case InSensitive.</param>
        /// <param name="isOracleDb">is OracleDb.</param>
        /// <returns>Code List Type.</returns>
        internal CodeListType GetCodesList(
            int iClaimid,
            string p_sSQL,
            long p_lRecordCount,
            long p_lPageNumber,
            string p_sTableName,
            string p_sTriggerDate,
            string p_sFormName,
            string p_sShowCheckBox,
            string p_sSortColumn,
            string p_sSortOrder,
            LocalCache p_ObjCache,
            bool p_bShowCodesInMultiplePages,
            int mAX_CODES_PER_PAGE,
            int iPolSystemId,
            bool bIsMobileAdjuster,
            bool m_bIsSecurityDatabase,
            bool isCodesTable,
            Dictionary<string, object> sqlParameters,
            IConfiguration configuration,
            ConnectionStrings connectionStrings,
            string parentCodefilter,
            bool bOracleCaseInSensitive,
            bool isOracleDb)
        {
            long lPageCount = 0;
            long lStartAt = 0;
            DbReader objReader = null;
            long lCounter = 0;
            CodeListType retCodes = null;
            DataTable dtCodes = null;
            long pageCount = 0;
            long lRecordCount = 0;
            try
            {
                this.GetLocalCache(ref p_ObjCache, configuration, connectionStrings);
                retCodes = new CodeListType();
                retCodes.Codes = new List<CodeType>();
                retCodes.Displayname = this.GetDisplayName(p_sTableName);
                lRecordCount = this.LoadCodes(configuration, isCodesTable, p_sSQL, m_bIsSecurityDatabase, connectionStrings, sqlParameters, ref dtCodes);

                if (lRecordCount == 0)
                {
                    return retCodes;
                }

                p_sSortColumn = GetSortColumn(p_sSortColumn, p_sSQL, p_sTableName, bIsMobileAdjuster);

                lPageCount = this.GetPageCountStart(p_bShowCodesInMultiplePages, p_sTableName, p_sSortColumn, parentCodefilter, p_lPageNumber, mAX_CODES_PER_PAGE, lRecordCount, out lStartAt);

                lCounter = 0;
                string sCodeId = string.Empty;
                string sCodeDesc = string.Empty;
                string sFirstName = string.Empty;
                string sShortCode = string.Empty;
                string sEfDate = string.Empty;
                string sExDate = string.Empty;
                string sParentCode = string.Empty;
                string sSql = string.Empty;
                string sCovgSeqNum = string.Empty;
                string sTransSeqNum = string.Empty;
                string sCoverageKey = string.Empty;
                switch (p_sTableName.ToLower())
                {
                    case "rm_sys_users":
                        this.RMSysUsers(dtCodes, lStartAt, p_sSortColumn, p_sSortOrder, p_bShowCodesInMultiplePages, mAX_CODES_PER_PAGE, ref retCodes);
                        break;
                    case "user_groups":
                    case "ssn_format_list":
                        this.UserGroups(dtCodes, lStartAt, p_sSortColumn, p_sSortOrder, p_bShowCodesInMultiplePages, mAX_CODES_PER_PAGE, ref retCodes);
                        break;
                    case "cust_rate":
                        this.CustRate(dtCodes, lStartAt, p_sSortColumn, p_sSortOrder, p_bShowCodesInMultiplePages, mAX_CODES_PER_PAGE, ref retCodes);
                        break;
                    case "entity":
                    case "orgh":
                    case "customhierarchy":
                        this.OrgOrEntity(dtCodes, lStartAt, p_sSortColumn, p_sSortOrder, p_bShowCodesInMultiplePages, mAX_CODES_PER_PAGE, ref retCodes);
                        break;
                    case "states":
                        this.StateCodes(dtCodes, lStartAt, p_sSortColumn, p_sSortOrder, p_bShowCodesInMultiplePages, mAX_CODES_PER_PAGE, parentCodefilter, p_ObjCache, iClaimid, bOracleCaseInSensitive, isOracleDb, p_lPageNumber, out lPageCount, out lRecordCount, ref retCodes);
                        break;
                    case "coverage_group":
                        if (this.NotMobileAduCount(bIsMobileAdjuster, lCounter, mAX_CODES_PER_PAGE))
                        {
                            break;
                        }

                        for (int i = 0; i < dtCodes.Rows.Count; i++)
                        {
                            CodeType tmpcode = new CodeType();
                            sCodeId = Conversion.ConvertObjToStr(dtCodes.Rows[i][2]);
                            sShortCode = Conversion.ConvertObjToStr(dtCodes.Rows[i][3]);
                            sCodeDesc = Conversion.ConvertObjToStr(dtCodes.Rows[i][4]);
                            sCodeDesc = sCodeDesc.Replace((char)34, ' ');
                            tmpcode.Id = Conversion.ConvertStrToInteger(sCodeId);
                            tmpcode.Desc = sCodeDesc;
                            tmpcode.ShortCode = sShortCode;
                            retCodes.Codes.Add(tmpcode);
                        }

                        break;
                    default:
                        this.LineOfBusCodeSelfInsured(p_sFormName, lCounter, p_ObjCache, ref retCodes);

                        for (int i = 0; i < dtCodes.Rows.Count; i++)
                        {
                            sCodeDesc = Conversion.ConvertObjToStr(dtCodes.Rows[i][4]);
                            sCodeDesc = sCodeDesc.Replace((char)34, ' ');
                            dtCodes.Rows[i][1] = sCodeDesc;
                        }

                        SortingAndPagingDefault(ref dtCodes, lStartAt, p_sSortOrder, p_bShowCodesInMultiplePages, mAX_CODES_PER_PAGE, p_sSortColumn, "short_code1", parentCodefilter);
                        for (int i = 0; i < dtCodes.Rows.Count; i++)
                        {
                            dynamic tmpcode = new CodeType();
                            this.DynamicColumns(i, p_sTableName, iPolSystemId, ref dtCodes, ref tmpcode);

                            sCodeId = Conversion.ConvertObjToStr(dtCodes.Rows[i][2]);
                            sShortCode = Conversion.ConvertObjToStr(dtCodes.Rows[i][3]);
                            sCodeDesc = Conversion.ConvertObjToStr(dtCodes.Rows[i][4]);
                            sParentCode = Conversion.ConvertObjToStr(dtCodes.Rows[i][5]);
                            sCodeDesc = sCodeDesc.Replace((char)34, ' ');
                            sParentCode = sParentCode.Replace((char)34, ' ');
                            tmpcode.Id = Conversion.ConvertStrToInteger(sCodeId);
                            tmpcode.Desc = sCodeDesc;
                            this.BillReviewTranType(p_sFormName, p_sTableName, p_ObjCache, sCodeId, ref tmpcode);
                            tmpcode.ParentShortCode = sParentCode;
                            tmpcode.parentDesc = p_ObjCache.GetCodeDesc(p_ObjCache.GetRelatedCodeId(Conversion.ConvertStrToInteger(sCodeId)));
                            tmpcode.ShortCode = sShortCode;
                            tmpcode.Parent = sParentCode + " " + tmpcode.parentDesc;
                            retCodes.Codes.Add(tmpcode);
                        }

                        if (this.IsSortColumnWithFilter(parentCodefilter, p_sSortColumn))
                        {
                            this.StateCodeListWithFilter(bOracleCaseInSensitive, isOracleDb, parentCodefilter, ref retCodes);
                            lStartAt = this.GetPageSize(p_lPageNumber, mAX_CODES_PER_PAGE, retCodes.Codes.Count, out pageCount);
                            lPageCount = pageCount;
                            lRecordCount = retCodes.Codes.Count;
                            dtCodes = this.ToDataTable(retCodes.Codes);
                            this.GetSortColumn(ref p_sSortColumn);
                            SortingAndPaging(ref dtCodes, lStartAt, p_sSortColumn, p_sSortOrder, p_bShowCodesInMultiplePages, mAX_CODES_PER_PAGE);
                            retCodes.Codes = ToListof<CodeType>(dtCodes);
                        }

                        break;
                }

                retCodes.RecordCount = lRecordCount.ToString();
                retCodes.PageCount = lPageCount.ToString();
                retCodes.TableName = p_sTableName;
                retCodes.TriggerDate = p_sTriggerDate;
                retCodes.FormName = p_sFormName;
                this.SetPages(lPageCount, p_lPageNumber, ref retCodes);
            }
            catch (DataModelException)
            {
                throw;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("CodesListManager.GetCodesXML.Error", this.m_iClientId), p_objExp);
            }
            finally
            {
                DisposeObjects(p_ObjCache);
            }

            return retCodes;
        }

        private void DisposeObjects(LocalCache p_ObjCache)
        {
            if (p_ObjCache != null)
            {
                p_ObjCache.Dispose();
            }
        }

        private bool NotMobileAduCount(bool bIsMobileAdjuster, long lCounter, int mAX_CODES_PER_PAGE)
        {
            return !bIsMobileAdjuster && lCounter >= mAX_CODES_PER_PAGE;
        }

        private void BillReviewTranType(string p_sFormName, string p_sTableName, LocalCache p_ObjCache, string sCodeId, ref dynamic tmpcode)
        {
            if (p_sFormName == "billreviewsystem" && p_sTableName.ToLower() == "trans_types")
            {
                tmpcode.RelatedCodeId = p_ObjCache.GetRelatedCodeId(Conversion.ConvertStrToInteger(sCodeId));
            }
        }

        private void GetSortColumn(ref string p_sSortColumn)
        {
            if (!string.IsNullOrEmpty(p_sSortColumn))
            {
                switch (p_sSortColumn.ToLower())
                {
                    case "short_code":
                        p_sSortColumn = "ShortCode";
                        break;
                    case "code_desc":
                        p_sSortColumn = "Desc";
                        break;
                    case "short_code1":
                        p_sSortColumn = "Parent";
                        break;
                }
            }
        }

        private void GetLocalCache(ref LocalCache p_ObjCache, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            if (p_ObjCache == null)
            {
                p_ObjCache = new LocalCache(this.m_sConnectionString, this.m_iClientId, configuration, connectionStrings);
            }
        }

        private long GetPageCountStart(bool p_bShowCodesInMultiplePages, string p_sTableName, string p_sSortColumn, string parentCodefilter, long p_lPageNumber, long mAX_CODES_PER_PAGE,
            long lRecordCount, out long lStartAt)
        {
            long pageCount = 0;
            long lPageCount = 0;
            lStartAt = 0;
            if (!p_bShowCodesInMultiplePages)
            {
                lPageCount = default(long);
            }
            else
            {
                if (p_sTableName.ToLower() == "states")
                {
                    if (IsSortColumn(p_sSortColumn, "country_id"))
                    {
                        if (string.IsNullOrEmpty(parentCodefilter))
                        {
                            lStartAt = this.GetPageSize(p_lPageNumber, mAX_CODES_PER_PAGE, lRecordCount, out pageCount);
                            lPageCount = pageCount;
                        }
                    }
                }
                else if (IsSortColumn(p_sSortColumn, "short_code1"))
                {
                    if (string.IsNullOrEmpty(parentCodefilter))
                    {
                        lStartAt = this.GetPageSize(p_lPageNumber, mAX_CODES_PER_PAGE, lRecordCount, out pageCount);
                        lPageCount = pageCount;
                    }
                }
            }

            return lPageCount;
        }

        private bool IsSortColumn(string p_sSortColumn, string column)
        {
            return (!string.IsNullOrEmpty(p_sSortColumn) && p_sSortColumn.ToLower() != column) || string.IsNullOrEmpty(p_sSortColumn);
        }

        private bool IsSortColumnWithFilter(string parentCodefilter, string p_sSortColumn)
        {
            return (!string.IsNullOrEmpty(parentCodefilter)) || (!string.IsNullOrEmpty(p_sSortColumn) && p_sSortColumn.ToLower() == "short_code1");
        }

        private bool IsSortColumn(string p_sSortColumn, string column, string parentCodefilter)
        {
            return !string.IsNullOrEmpty(parentCodefilter) && (!string.IsNullOrEmpty(p_sSortColumn) && p_sSortColumn.ToLower() != column) || string.IsNullOrEmpty(p_sSortColumn);
        }

        private void SortingAndPagingDefault(ref DataTable dtCodes, long lStartAt, string p_sSortOrder, bool p_bShowCodesInMultiplePages, int mAX_CODES_PER_PAGE, string p_sSortColumn, string column, string parentCodefilter)
        {
            if (this.IsSortColumn(p_sSortColumn, column, parentCodefilter))
            {
                SortingAndPaging(ref dtCodes, lStartAt, p_sSortColumn, p_sSortOrder, p_bShowCodesInMultiplePages, mAX_CODES_PER_PAGE);
            }
        }

        private void DynamicColumns(int i, string p_sTableName, int iPolSystemId, ref DataTable dtCodes, ref dynamic tmpcode)
        {
            if (dtCodes.Columns.Count > 6 && p_sTableName.ToLower() == "coverage_type" && (iPolSystemId > 0))
            {
                tmpcode = new PolicyCodeType();
                tmpcode.CovgSeqNum = Conversion.ConvertObjToStr(dtCodes.Rows[i][6]);
            }

            if (dtCodes.Columns.Count > 7)
            {
                tmpcode = new TransSeqNumCodeType();
                tmpcode.TransSeqNum = Conversion.ConvertObjToStr(dtCodes.Rows[i][7]);
            }

            if (dtCodes.Columns.Count > 8)
            {
                tmpcode = new CoverageKeyCodeType();
                tmpcode.CoverageKey = Conversion.ConvertObjToStr(dtCodes.Rows[i][8]);
            }
        }

        private void LineOfBusCodeSelfInsured(string p_sFormName, long lCounter, LocalCache p_ObjCache, ref CodeListType retCodes)
        {
            if (p_sFormName == "LineOfBusCodeSelfInsured" && lCounter == 0)
            {
                CodeType tmpcode = new CodeType();
                string sCodeId = "-3";
                string sShortCode = "All";
                string sCodeDesc = "All";
                string sParentCode = "\" \"";
                sCodeDesc = sCodeDesc.Replace((char)34, ' ');
                sParentCode = sParentCode.Replace((char)34, ' ');
                tmpcode.Id = Conversion.ConvertStrToInteger(sCodeId);
                tmpcode.Desc = sCodeDesc;
                tmpcode.ParentShortCode = sParentCode;
                tmpcode.parentDesc = p_ObjCache.GetCodeDesc(p_ObjCache.GetRelatedCodeId(Conversion.ConvertStrToInteger(sCodeId)));
                tmpcode.ShortCode = sShortCode;
                tmpcode.Parent = sParentCode + " " + tmpcode.parentDesc;
                retCodes.Codes.Add(tmpcode);
            }
        }

        private long LoadCodes(IConfiguration configuration, bool isCodesTable, string p_sSQL,
                     bool m_bIsSecurityDatabase, ConnectionStrings connectionStrings, Dictionary<string, object> sqlParameters, ref DataTable dtCodes)
        {
            DbCommand objCommand = null;
            string sCountSQL = string.Empty;
            DbConnection p_ObjConn = null;
            long p_lRecordCount = 0;
            long lRecordCount = 0;
            DataColumn column = null;
            DataColumn columnDesc = null;
            DbReader objReader = null;
            int iStart = 0;
            int iLength = 0;
            if (p_lRecordCount == 0)
            {
                iStart = p_sSQL.IndexOf("FROM");

                iLength = GetLenght(configuration, isCodesTable, p_sSQL, iStart);

                sCountSQL = CountSQL(iLength, iStart, p_sSQL);
                using (p_ObjConn = DbFactory.GetDbConnection(this.m_sConnectionString))
                {
                    p_ObjConn.Open();

                    if (m_bIsSecurityDatabase == true)
                    {
                        if (p_ObjConn != null)
                        {
                            p_ObjConn.Close();
                            p_ObjConn = null;
                        }

                        p_ObjConn = DbFactory.GetDbConnection(connectionStrings.RMXSecurity.ToString());
                        p_ObjConn.Open();
                    }

                    objCommand = p_ObjConn.CreateCommand();
                    objCommand.CommandText = sCountSQL;
                    lRecordCount = Conversion.ConvertObjToInt64(DbFactory.ExecuteScalar(p_ObjConn.ConnectionString, sCountSQL, sqlParameters), this.m_iClientId);

                    if (this.IsMultiLingual(configuration) && isCodesTable)
                    {
                        iStart = p_sSQL.IndexOf("FROM", p_sSQL.IndexOf("UNION"));
                        iLength = p_sSQL.IndexOf("ORDER BY") - iStart;
                        sCountSQL = iLength > 0 ? "SELECT COUNT(*) " + p_sSQL.Substring(iStart, iLength) : "SELECT COUNT(*) " + p_sSQL.Substring(iStart);

                        objCommand = p_ObjConn.CreateCommand();
                        objCommand.CommandText = sCountSQL;
                        lRecordCount = Conversion.ConvertObjToInt64(DbFactory.ExecuteScalar(p_ObjConn.ConnectionString, sCountSQL, sqlParameters), this.m_iClientId);
                    }
                }

                if (lRecordCount > 0)
                {
                    using (objReader = DbFactory.ExecuteReader(p_ObjConn.ConnectionString, p_sSQL, sqlParameters))
                    {
                        dtCodes = new System.Data.DataTable();
                        column = new System.Data.DataColumn();
                        column.DataType = System.Type.GetType("System.Int32");
                        column.ColumnName = "AutoID";
                        dtCodes.Columns.Add(column);
                        columnDesc = new System.Data.DataColumn();
                        columnDesc.DataType = System.Type.GetType("System.String");
                        columnDesc.ColumnName = "Description";
                        dtCodes.Columns.Add(columnDesc);
                        dtCodes.Load(objReader);
                    }
                }
            }

            return lRecordCount;
        }

        private int GetLenght(IConfiguration configuration, bool isCodesTable, string p_sSQL, int iStart)
        {

            if (this.IsMultiLingual(configuration))
            {
                return isCodesTable == true ? p_sSQL.IndexOf("UNION") - iStart : p_sSQL.IndexOf("ORDER BY") - iStart;
            }
            else
            {

                return p_sSQL.IndexOf("ORDER BY") - iStart;
            }


        }

        private string CountSQL(int iLength, int iStart, string p_sSQL)
        {
            return iLength > 0 ? "SELECT COUNT(*) " + p_sSQL.Substring(iStart, iLength) : "SELECT COUNT(*) " + p_sSQL.Substring(iStart);
        }

        private void SetPages(long lPageCount, long p_lPageNumber, ref CodeListType retCodes)
        {
            if (lPageCount > 1)
            {
                if (p_lPageNumber == 1)
                {
                    retCodes.PreviousPage = "-1";
                }
                else
                {
                    retCodes.PreviousPage = Convert.ToString(p_lPageNumber - 1);
                }

                if (p_lPageNumber > 1)
                {
                    retCodes.FirstPage = "1";
                }
                else
                {
                    retCodes.FirstPage = "-1";
                }

                if (p_lPageNumber == lPageCount)
                {
                    retCodes.NextPage = "-1";
                }
                else
                {
                    retCodes.NextPage = Convert.ToString(p_lPageNumber + 1);
                }

                retCodes.ThisPage = p_lPageNumber.ToString();
                retCodes.PageCount = lPageCount.ToString();
                if (p_lPageNumber < lPageCount)
                {
                    retCodes.LastPage = lPageCount.ToString();
                }
                else
                {
                    retCodes.LastPage = "-1";
                }
            }
        }

        private void RMSysUsers(DataTable dtCodes, long lStartAt, string p_sSortColumn, string p_sSortOrder,
                    bool p_bShowCodesInMultiplePages, int mAX_CODES_PER_PAGE, ref CodeListType retCodes)
        {
            string sCodeDesc = string.Empty;
            string sFirstName = string.Empty;
            string sCodeId = string.Empty;
            string sShortCode = string.Empty;
            for (int i = 0; i < dtCodes.Rows.Count; i++)
            {
                sCodeDesc = Conversion.ConvertObjToStr(dtCodes.Rows[i][3]);
                sFirstName = Conversion.ConvertObjToStr(dtCodes.Rows[i][4]);

                if (!sFirstName.Equals(string.Empty))
                {
                    sCodeDesc = sFirstName + " " + sCodeDesc;
                }

                dtCodes.Rows[i][1] = sCodeDesc;
            }

            SortingAndPaging(ref dtCodes, lStartAt, p_sSortColumn, p_sSortOrder, p_bShowCodesInMultiplePages, mAX_CODES_PER_PAGE);
            for (int i = 0; i < dtCodes.Rows.Count; i++)
            {
                CodeType tmpcode = new CodeType();
                sCodeId = Conversion.ConvertObjToStr(dtCodes.Rows[i][2]);
                sCodeDesc = Conversion.ConvertObjToStr(dtCodes.Rows[i][3]);
                sFirstName = Conversion.ConvertObjToStr(dtCodes.Rows[i][4]);
                sShortCode = Conversion.ConvertObjToStr(dtCodes.Rows[i][5]);
                if (!sFirstName.Equals(string.Empty))
                {
                    sCodeDesc = sFirstName + " " + sCodeDesc;
                }

                sCodeDesc = sCodeDesc.Replace((char)34, ' ');
                tmpcode.Id = Conversion.ConvertStrToInteger(sCodeId);
                tmpcode.Desc = sCodeDesc;
                tmpcode.ShortCode = sShortCode;
                retCodes.Codes.Add(tmpcode);
            }
        }

        private void UserGroups(DataTable dtCodes, long lStartAt, string p_sSortColumn, string p_sSortOrder,
                    bool p_bShowCodesInMultiplePages, int mAX_CODES_PER_PAGE, ref CodeListType retCodes)
        {
            string sCodeDesc = string.Empty;
            string sCodeId = string.Empty;
            string sShortCode = string.Empty;
            for (int i = 0; i < dtCodes.Rows.Count; i++)
            {
                sCodeDesc = Conversion.ConvertObjToStr(dtCodes.Rows[i][3]);
                sCodeDesc = sCodeDesc.Replace((char)34, ' ');
                dtCodes.Rows[i][1] = sCodeDesc;
            }

            SortingAndPaging(ref dtCodes, lStartAt, p_sSortColumn, p_sSortOrder, p_bShowCodesInMultiplePages, mAX_CODES_PER_PAGE);
            for (int i = 0; i < dtCodes.Rows.Count; i++)
            {
                CodeType tmpcode = new CodeType();
                sCodeId = Conversion.ConvertObjToStr(dtCodes.Rows[i][2]);
                sCodeDesc = Conversion.ConvertObjToStr(dtCodes.Rows[i][3]);
                sCodeDesc = sCodeDesc.Replace((char)34, ' ');
                tmpcode.Id = Conversion.ConvertStrToInteger(sCodeId);
                tmpcode.Desc = sCodeDesc;
                tmpcode.ShortCode = sShortCode;
                retCodes.Codes.Add(tmpcode);
            }
        }

        private void CustRate(DataTable dtCodes, long lStartAt, string p_sSortColumn, string p_sSortOrder,
                    bool p_bShowCodesInMultiplePages, int mAX_CODES_PER_PAGE, ref CodeListType retCodes)
        {
            string sCodeDesc = string.Empty;
            string sCodeId = string.Empty;
            string sEfDate = string.Empty;
            string sExDate = string.Empty;
            string sShortCode = string.Empty;
            for (int i = 0; i < dtCodes.Rows.Count; i++)
            {
                sCodeDesc = Conversion.ConvertObjToStr(dtCodes.Rows[i][5]);
                sEfDate = Conversion.ConvertObjToStr(dtCodes.Rows[i][3]);
                sExDate = Conversion.ConvertObjToStr(dtCodes.Rows[i][4]);
                sCodeDesc = sCodeDesc.Replace((char)34, ' ') + " - Effective Date " + Conversion.GetDBDateFormat(sEfDate, "short date") + " Expiration Date " + Conversion.GetDBDateFormat(sExDate, "short date");
                dtCodes.Rows[i][1] = sCodeDesc;
            }

            SortingAndPaging(ref dtCodes, lStartAt, p_sSortColumn, p_sSortOrder, p_bShowCodesInMultiplePages, mAX_CODES_PER_PAGE);

            for (int i = 0; i < dtCodes.Rows.Count; i++)
            {
                CodeType tmpcode = new CodeType();
                sCodeId = Conversion.ConvertObjToStr(dtCodes.Rows[i][2]);
                sShortCode = Conversion.ConvertObjToStr(dtCodes.Rows[i][5]);
                sCodeDesc = Conversion.ConvertObjToStr(dtCodes.Rows[i][5]);
                sEfDate = Conversion.ConvertObjToStr(dtCodes.Rows[i][3]);
                sExDate = Conversion.ConvertObjToStr(dtCodes.Rows[i][4]);
                sCodeDesc = sCodeDesc.Replace((char)34, ' ') + " - Effective Date " + Conversion.GetDBDateFormat(sEfDate, "short date") + " Expiration Date " + Conversion.GetDBDateFormat(sExDate, "short date");
                tmpcode.Id = Conversion.ConvertStrToInteger(sCodeId);
                tmpcode.Desc = sCodeDesc;
                tmpcode.ShortCode = sShortCode;
                retCodes.Codes.Add(tmpcode);
            }
        }

        private void OrgOrEntity(DataTable dtCodes, long lStartAt, string p_sSortColumn, string p_sSortOrder,
                    bool p_bShowCodesInMultiplePages, int mAX_CODES_PER_PAGE, ref CodeListType retCodes)
        {
            string sCodeDesc = string.Empty;
            string sFirstName = string.Empty;
            string sCodeId = string.Empty;
            string sShortCode = string.Empty;
            for (int i = 0; i < dtCodes.Rows.Count; i++)
            {
                sCodeDesc = Conversion.ConvertObjToStr(dtCodes.Rows[i][3]);
                sCodeDesc = sCodeDesc.Replace((char)34, ' ');
                dtCodes.Rows[i][1] = sCodeDesc;
            }

            SortingAndPaging(ref dtCodes, lStartAt, p_sSortColumn, p_sSortOrder, p_bShowCodesInMultiplePages, mAX_CODES_PER_PAGE);
            for (int i = 0; i < dtCodes.Rows.Count; i++)
            {
                CodeType tmpcode = new CodeType();
                sCodeId = Conversion.ConvertObjToStr(dtCodes.Rows[i][2]);
                sCodeDesc = Conversion.ConvertObjToStr(dtCodes.Rows[i][3]);
                sCodeDesc = sCodeDesc.Replace((char)34, ' ');
                tmpcode.Id = Conversion.ConvertStrToInteger(sCodeId);
                tmpcode.Desc = sCodeDesc;
                tmpcode.ShortCode = sShortCode;
                retCodes.Codes.Add(tmpcode);
            }
        }

        private void StateCodes(DataTable dtCodes, long lStartAt, string p_sSortColumn, string p_sSortOrder,
                    bool p_bShowCodesInMultiplePages, int mAX_CODES_PER_PAGE, string parentCodefilter, LocalCache p_ObjCache, int iClaimid,
                   bool bOracleCaseInSensitive, bool isOracleDb, long p_lPageNumber, out long lPageCount, out long lRecordCount, ref CodeListType retCodes)
        {
            object oReserveStatus = null;
            string sCodeDesc = string.Empty;
            string sFirstName = string.Empty;
            string sCodeId = string.Empty;
            string sShortCode = string.Empty;
            string sParentCode = string.Empty;
            string sShortCodeStatus = string.Empty;
            long pageCount = 0;
            lPageCount = 0;
            lRecordCount = 0;
            for (int i = 0; i < dtCodes.Rows.Count; i++)
            {
                sCodeDesc = Conversion.ConvertObjToStr(dtCodes.Rows[i][4]);
                sCodeDesc = sCodeDesc.Replace((char)34, ' ');
                dtCodes.Rows[i][1] = sCodeDesc;
            }

            if (this.IsSortColumn(p_sSortColumn, "country_id") && string.IsNullOrEmpty(parentCodefilter))
            {
                SortingAndPaging(ref dtCodes, lStartAt, p_sSortColumn, p_sSortOrder, p_bShowCodesInMultiplePages, mAX_CODES_PER_PAGE);
            }

            int codeCountry = 0;
            for (int i = 0; i < dtCodes.Rows.Count; i++)
            {
                CodeType tmpcode = new CodeType();
                sCodeId = Conversion.ConvertObjToStr(dtCodes.Rows[i][2]);
                sShortCode = Conversion.ConvertObjToStr(dtCodes.Rows[i][3]);
                sCodeDesc = Conversion.ConvertObjToStr(dtCodes.Rows[i][4]);
                sCodeDesc = sCodeDesc.Replace((char)34, ' ');
                sParentCode = Conversion.ConvertObjToStr(dtCodes.Rows[i][5]);
                tmpcode.Id = Conversion.ConvertStrToInteger(sCodeId);
                tmpcode.Desc = sCodeDesc;
                tmpcode.ParentShortCode = sParentCode.ToString();
                codeCountry = p_ObjCache.GetCodeId(sParentCode, "COUNTRY");
                tmpcode.parentDesc = p_ObjCache.GetCodeDesc(codeCountry);
                oReserveStatus = DbFactory.ExecuteScalar(this.m_sConnectionString, "SELECT RES_STATUS_CODE FROM RESERVE_CURRENT WHERE CLAIM_ID=" + iClaimid + " AND RESERVE_TYPE_CODE=" + p_ObjCache.GetRelatedCodeId(Conversion.ConvertStrToInteger(sCodeId)));
                if (oReserveStatus != null)
                {
                    oReserveStatus = Conversion.ConvertObjToStr(oReserveStatus);
                    sShortCodeStatus = p_ObjCache.GetShortCode(Conversion.ConvertObjToInt(oReserveStatus, this.m_iClientId));
                }

                tmpcode.Parent = tmpcode.ParentShortCode + " " + tmpcode.parentDesc;
                tmpcode.ShortCode = sShortCode;
                retCodes.Codes.Add(tmpcode);
            }

            if ((!string.IsNullOrEmpty(parentCodefilter)) || this.IsSortColumn(p_sSortColumn, "country_id"))
            {
                if (!string.IsNullOrEmpty(parentCodefilter))
                {
                    this.StateCodeList(bOracleCaseInSensitive, isOracleDb, parentCodefilter, ref retCodes);
                }

                lStartAt = this.GetPageSize(p_lPageNumber, mAX_CODES_PER_PAGE, retCodes.Codes.Count, out pageCount);
                lPageCount = pageCount;
                lRecordCount = retCodes.Codes.Count;
                dtCodes = this.ToDataTable(retCodes.Codes);
                if (!string.IsNullOrEmpty(p_sSortColumn))
                {
                    switch (p_sSortColumn.ToLower())
                    {
                        case "state_id":
                            p_sSortColumn = "ShortCode";
                            break;
                        case "statename":
                            p_sSortColumn = "Desc";
                            break;
                        case "country_id":
                            p_sSortColumn = "Parent";
                            break;
                    }
                }

                SortingAndPaging(ref dtCodes, lStartAt, p_sSortColumn, p_sSortOrder, p_bShowCodesInMultiplePages, mAX_CODES_PER_PAGE);
                retCodes.Codes = ToListof<CodeType>(dtCodes);
            }
        }

        private void StateCodeList(bool bOracleCaseInSensitive, bool isOracleDb, string parentCodefilter, ref CodeListType retCodes)
        {
            if (bOracleCaseInSensitive || !isOracleDb)
            {
                retCodes.Codes = retCodes.Codes.Where(x => x.Parent.IndexOf(parentCodefilter, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            }
            else
            {
                retCodes.Codes = retCodes.Codes.Where(x => x.Parent.Contains(parentCodefilter)).ToList();
            }
        }

        private void StateCodeListWithFilter(bool bOracleCaseInSensitive, bool isOracleDb, string parentCodefilter, ref CodeListType retCodes)
        {
            if (!string.IsNullOrEmpty(parentCodefilter))
            {
                if (bOracleCaseInSensitive || !isOracleDb)
                {
                    retCodes.Codes = retCodes.Codes.Where(x => x.Parent.IndexOf(parentCodefilter, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                }
                else
                {
                    retCodes.Codes = retCodes.Codes.Where(x => x.Parent.Contains(parentCodefilter)).ToList();
                }
            }
        }

        private string GetDisplayName(string p_sTableName)
        {
            if (p_sTableName.Equals("RM_SYS_USERS"))
            {
                return "System Users";
            }
            else if (p_sTableName.Equals("USER_GROUPS"))
            {
                return "User Groups";
            }
            else
            {
                return "Cause";
            }
        }

        private static string GetSortColumn(string p_sSortColumn, string p_sSQL, string p_sTableName, bool bIsMobileAdjuster)
        {
            switch (p_sSortColumn)
            {
                case "1":

                    if (p_sSQL.Contains("STATE_NAME"))
                    {
                        return "STATE_NAME";
                    }
                    else if (p_sSQL.Contains("USER_GROUPS"))
                    {
                        return "GROUP_NAME";
                    }
                    else if (p_sTableName.ToLower().Equals("entity") || p_sTableName.ToLower().Equals("orgh") || p_sTableName.ToLower().Equals("customhierarchy"))
                    {
                        return "Description";
                    }
                    else
                    {
                        return "SHORT_CODE";
                    }

                case "2":
                    return "Description";
                case "3":
                    return "SHORT_CODE1";
                case "4":
                    if (bIsMobileAdjuster)
                    {
                        return "SYSTEM_TABLE_NAME";
                    }

                    break;
            }

            return p_sSortColumn;
        }

        /// <summary>
        /// GetResTypeCodeId.
        /// </summary>
        /// <param name="iRcRowId"></param>
        /// <returns></returns>
        internal string GetResTypeCodeId(string iRcRowId)
        {
            int iDestReserveTypeCode = 0;
            string sSQL = "SELECT RESERVE_TYPE_CODE FROM RESERVE_CURRENT WHERE RC_ROW_ID =" + iRcRowId;

            using (DbReader objReader = DbFactory.GetDbReader(this.m_sConnectionString, sSQL))
            {
                if (objReader.Read())
                {
                    iDestReserveTypeCode = objReader.GetInt("RESERVE_TYPE_CODE");
                }
            }

            return iDestReserveTypeCode.ToString();
        }

        /// <summary>
        /// GetPolicyInfo.
        /// </summary>
        /// <param name="sPolicyId"></param>
        /// <param name="objconn"></param>
        /// <returns></returns>
        internal DbReader GetPolicyInfo(string sPolicyId, DbConnection objconn)
        {
            try
            {
                if (objconn == null)
                {
                    objconn = DbFactory.GetDbConnection(this.m_sConnectionString);
                    objconn.Open();
                }

                return objconn.ExecuteReader(string.Format("SELECT POLICY_LOB_CODE,POLICY_SYSTEM_ID FROM POLICY WHERE POLICY_ID={0}", sPolicyId));
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// GetCoverageType.
        /// </summary>
        /// <param name="sPolXCvgId"></param>
        /// <returns></returns>
        internal int GetCoverageType(string sPolXCvgId)
        {
            int iReturn = 0;
            int iPolXCvgId = 0;
            try
            {
                iPolXCvgId = Conversion.ConvertStrToInteger(sPolXCvgId.Split('#')[0]);
                using DbReader objReader = DbFactory.GetDbReader(this.m_sConnectionString, "SELECT COVERAGE_TYPE_CODE FROM POLICY_X_CVG_TYPE WHERE POLCVG_ROW_ID =" + iPolXCvgId);
                if (objReader.Read())
                {
                    iReturn = Conversion.ConvertObjToInt(objReader.GetValue("COVERAGE_TYPE_CODE"), this.m_iClientId);
                }
            }
            catch (Exception)
            {
                throw;
            }

            return iReturn;
        }

        /// <summary>
        /// GetOrgEid.
        /// </summary>
        /// <param name="p_lDeptEId"></param>
        /// <param name="p_lFacEId"></param>
        /// <param name="p_lLocEId"></param>
        /// <param name="p_lDivEId"></param>
        /// <param name="p_lRegEId"></param>
        /// <param name="p_lOprEId"></param>
        /// <param name="p_lComEId"></param>
        /// <param name="p_lCliEId"></param>
        internal void GetOrgEid(
            long p_lDeptEId,
            ref long p_lFacEId,
            ref long p_lLocEId,
            ref long p_lDivEId,
            ref long p_lRegEId,
            ref long p_lOprEId,
            ref long p_lComEId,
            ref long p_lCliEId)
        {
            string sSQL = string.Empty;
            DbReader objReader = null;
            DbConnection objConn = null;
            sSQL = "SELECT FACILITY_EID, LOCATION_EID, DIVISION_EID, REGION_EID, OPERATION_EID, COMPANY_EID, CLIENT_EID FROM ORG_HIERARCHY WHERE DEPARTMENT_EID=" + p_lDeptEId;
            try
            {
                using (objConn = DbFactory.GetDbConnection(this.m_sConnectionString))
                {
                    objConn.Open();
                    using (objReader = objConn.ExecuteReader(sSQL))
                    {
                        if (objReader.Read())
                        {
                            p_lFacEId = Conversion.ConvertObjToInt64(objReader.GetValue("FACILITY_EID"), this.m_iClientId);
                            p_lLocEId = Conversion.ConvertObjToInt64(objReader.GetValue("LOCATION_EID"), this.m_iClientId);
                            p_lDivEId = Conversion.ConvertObjToInt64(objReader.GetValue("DIVISION_EID"), this.m_iClientId);
                            p_lRegEId = Conversion.ConvertObjToInt64(objReader.GetValue("REGION_EID"), this.m_iClientId);
                            p_lOprEId = Conversion.ConvertObjToInt64(objReader.GetValue("OPERATION_EID"), this.m_iClientId);
                            p_lComEId = Conversion.ConvertObjToInt64(objReader.GetValue("COMPANY_EID"), this.m_iClientId);
                            p_lCliEId = Conversion.ConvertObjToInt64(objReader.GetValue("CLIENT_EID"), this.m_iClientId);
                        }
                    }
                }
            }
            catch (DataModelException)
            {
                throw;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("CodesListManager.GetOrgEid.Error", this.m_iClientId), p_objExp);
            }
        }

        /// <summary>
        /// GetParentEid.
        /// </summary>
        /// <param name="sInsEid"></param>
        /// <returns></returns>
        internal string GetParentEid(string sInsEid)
        {
            string sTempIns = string.Empty;
            string sParent = string.Empty;
            string sRet = string.Empty;
            string[] sInsList = null;
            List<string> listParentEid = new List<string>();
            try
            {
                if (!string.IsNullOrEmpty(sInsEid))
                {
                    sInsList = sInsEid.Split(',');
                    foreach (string sInsId in sInsList)
                    {
                        sTempIns = sInsId;
                        if (sTempIns != "0" && !string.IsNullOrEmpty(sTempIns))
                        {
                            listParentEid.Add(sTempIns);
                        }

                        while (sTempIns != "0" && !string.IsNullOrEmpty(sTempIns))
                        {
                            sTempIns = AppendParentId(sTempIns, this.m_sConnectionString, ref listParentEid);
                        }
                    }

                    sRet = string.Join(',', listParentEid);
                }
            }
            catch (DataModelException)
            {
                throw;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("CodesListManager.GetParentEid.Error", this.m_iClientId), p_objExp);
            }

            return sRet;
        }

        /// <summary>
        /// AppendParentId.
        /// </summary>
        /// <param name="sTempIns">Temp Ins.</param>
        /// <param name="connectionString">connection String.</param>
        /// <param name="listParentEid">Ref list Parent Eid.</param>
        /// <returns></returns>
        private static string AppendParentId(string sTempIns, string connectionString, ref List<string> listParentEid)
        {
            string sSQL = string.Empty;
            string sParent = string.Empty;
            DbReader objReader = null;
            sSQL.Remove(0, sSQL.Length);
            sSQL = "SELECT PARENT_EID FROM ENTITY WHERE ENTITY_ID =" + sTempIns;
            using (objReader = DbFactory.GetDbReader(connectionString, sSQL))
            {
                if (objReader.Read())
                {
                    sParent = Conversion.ConvertObjToStr(objReader.GetValue("PARENT_EID"));
                    if (sParent != "0" && !string.IsNullOrEmpty(sParent))
                    {
                        sTempIns = sParent;
                        listParentEid.Add(sParent);
                    }
                    else if (sParent == "0")
                    {
                        sTempIns = sParent;
                    }
                }
            }

            return sTempIns;
        }

        /// <summary>
        /// GetDetailsByID.
        /// </summary>
        /// <typeparam name="T">T.</typeparam>
        /// <param name="request">request.</param>
        /// <param name=id">id.</param>
        /// <returns>Generic T.</returns>
        internal T GetDetailsByID<T>(T request, string id)
        {
            Dictionary<string, object> sqlParameter = new Dictionary<string, object>();
            dynamic result = request;
            sqlParameter.Add("p_sRecordId", id);
            StringBuilder getQuery = new StringBuilder();
            getQuery.Append(" SELECT PRIMARY_POLICY_ID , POLICY.POLICY_LOB_CODE, INSURED_EID, EVENT.COUNTRY_CODE, ");
            getQuery.Append(" CLAIMANT.CLAIMANT_EID, LINE_OF_BUS_CODE, EVENT.DEPT_EID, CLAIM_TYPE_CODE, CLAIM.EVENT_ID, EVENT.DATE_OF_EVENT, ");
            getQuery.Append(" COVERAGE_TYPE_CODE, CVG_SEQUENCE_NO, COVERAGE_KEY, POLICY_UNIT_ROW_ID,TRANS_SEQ_NO, ");
            getQuery.Append(" CLAIM.DATE_OF_CLAIM, POLICY.EFFECTIVE_DATE, FUNDS.TRANS_DATE, POLCVG_ROW_ID, ");
            getQuery.Append(" CLAIM.EVENT_ID, EVENT.DATE_OF_EVENT FROM CLAIM ");
            getQuery.Append(" LEFT JOIN EVENT on EVENT.EVENT_ID = CLAIM.EVENT_ID ");
            getQuery.Append(" LEFT JOIN CLAIMANT on CLAIM.CLAIM_ID = CLAIMANT.CLAIM_ID");
            getQuery.Append(" LEFT JOIN CLAIM_X_POLICY ON CLAIM_X_POLICY.CLAIM_ID =  CLAIM.CLAIM_ID");
            getQuery.Append(" LEFT JOIN POLICY_X_CVG_TYPE ON POLICY_X_CVG_TYPE.POLICY_ID = CLAIM_X_POLICY.POLICY_ID");
            getQuery.Append(" LEFT JOIN POLICY_X_INSURED ON POLICY_X_INSURED.POLICY_ID = CLAIM.PRIMARY_POLICY_ID ");
            getQuery.Append(" LEFT JOIN POLICY ON POLICY.POLICY_ID = CLAIM.PRIMARY_POLICY_ID ");
            getQuery.Append(" LEFT JOIN FUNDS ON FUNDS.CLAIM_ID = CLAIM.CLAIM_ID ");

            getQuery.Append(" WHERE CLAIM.CLAIM_ID = ~p_sRecordId~ ");
            using DbReader objReader = DbFactory.ExecuteReader(this.m_sConnectionString, getQuery.ToString(), sqlParameter);
            if (objReader.Read())
            {
                result.ClaimantEid = Conversion.ConvertObjToStr(objReader.GetValue("CLAIMANT_EID"));
                result.LOB = Conversion.ConvertObjToStr(objReader.GetValue("LINE_OF_BUS_CODE"));
                result.DeptEId = Conversion.ConvertObjToStr(objReader.GetValue("DEPT_EID"));
                result.ClaimType = Conversion.ConvertObjToStr(objReader.GetValue("CLAIM_TYPE_CODE"));
                result.EventId = Conversion.ConvertObjToStr(objReader.GetValue("EVENT_ID"));
                result.EventDate = Conversion.ConvertObjToStr(objReader.GetValue("DATE_OF_EVENT"));
                result.ClaimDate = Conversion.ConvertObjToStr(objReader.GetValue("DATE_OF_CLAIM"));
                result.PolicyDate = Conversion.ConvertObjToStr(objReader.GetValue("EFFECTIVE_DATE"));
                result.SplitDate = Conversion.ConvertObjToStr(objReader.GetValue("TRANS_DATE"));
                result.PolicyId = Conversion.ConvertObjToStr(objReader.GetValue("PRIMARY_POLICY_ID"));
                result.InsuredEid = this.GetInsuredEid(result.PolicyId, this.m_sConnectionString);
                result.CountryID = Conversion.ConvertObjToStr(objReader.GetValue("COUNTRY_CODE")) == "0" ? string.Empty : Conversion.ConvertObjToStr(objReader.GetValue("COUNTRY_CODE"));
                result.PolicyLOB = Conversion.ConvertObjToStr(objReader.GetValue("POLICY_LOB_CODE"));
                result.CovTypeCodeId = Conversion.ConvertObjToStr(objReader.GetValue("COVERAGE_TYPE_CODE"));
                result.CovgSeqNum = Conversion.ConvertObjToStr(objReader.GetValue("CVG_SEQUENCE_NO"));
                result.CoverageKey = Conversion.ConvertObjToStr(objReader.GetValue("COVERAGE_KEY"));
                result.PolUnitRowId = Conversion.ConvertObjToStr(objReader.GetValue("POLICY_UNIT_ROW_ID"));
                result.TransSeqNum = Conversion.ConvertObjToStr(objReader.GetValue("TRANS_SEQ_NO"));
                result.LossTypeCodeId = this.GetLossCode(Conversion.ConvertObjToStr(objReader.GetValue("POLCVG_ROW_ID")), this.m_sConnectionString);
            }

            return request = (T)result;
        }

        /// <summary>
        /// GetPolicyDate.
        /// </summary>
        /// <param name="p_sClaimId"></param>
        /// <param name="objSys"></param>
        /// <param name="p_sLOB"></param>
        /// <param name="configuration"></param>
        /// <param name="connectionStrings"></param>
        /// <returns></returns>
        internal string GetPolicyDate(
            string p_sClaimId,
            SysSettings objSys,
            string p_sLOB,
            IConfiguration configuration,
            ConnectionStrings connectionStrings)
        {
            if (string.IsNullOrEmpty(p_sClaimId) || p_sClaimId == "0")
            {
                return string.Empty;
            }

            string sSQL = string.Empty;
            string dateOfPolicy = string.Empty;
            DbReader objReader = null;
            bool bEnhPolicySystem = false;
            DbConnection objConn = null;
            try
            {
                using (objConn = DbFactory.GetDbConnection(this.m_sConnectionString))
                {
                    objConn.Open();
                    int iEnhPol = objConn.ExecuteInt("SELECT USE_ENH_POL_FLAG FROM SYS_PARMS_LOB WHERE LINE_OF_BUS_CODE=" + p_sLOB);
                    if (iEnhPol == -1)
                    {
                        bEnhPolicySystem = true;
                    }

                    if (bEnhPolicySystem)
                    {
                        int iPolicyId = 0;
                        sSQL = "SELECT PRIMARY_POLICY_ID FROM CLAIM WHERE CLAIM_ID =" + p_sClaimId;
                        iPolicyId = objConn.ExecuteInt(sSQL);
                        sSQL = "SELECT EFFECTIVE_DATE FROM POLICY_X_TERM_ENH WHERE POLICY_ID = " + iPolicyId + " AND TERM_NUMBER = (SELECT MAX(POLICY_X_TERM_ENH.TERM_NUMBER) FROM POLICY_X_TERM_ENH,POLICY_ENH,CLAIM WHERE POLICY_X_TERM_ENH.POLICY_ID = POLICY_ENH.POLICY_ID AND CLAIM.PRIMARY_POLICY_ID = POLICY_ENH.POLICY_ID AND CLAIM.CLAIM_ID =" + p_sClaimId + ")";
                        object oDate = objConn.ExecuteScalar(sSQL);
                        dateOfPolicy = Conversion.ConvertObjToStr(oDate);
                    }
                    else
                    {
                        sSQL = "SELECT P.EFFECTIVE_DATE FROM POLICY P INNER JOIN CLAIM C ON C.PRIMARY_POLICY_ID = P.POLICY_ID INNER JOIN EVENT E ON C.EVENT_ID=E.EVENT_ID WHERE C.CLAIM_ID =" + p_sClaimId;
                        using (objReader = objConn.ExecuteReader(sSQL))
                        {
                            if (objReader.Read())
                            {
                                dateOfPolicy = Conversion.ConvertObjToStr(objReader.GetValue("EFFECTIVE_DATE"));
                            }

                        }
                    }
                }

                return dateOfPolicy;
            }
            catch (DataModelException)
            {
                throw;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("CodesListManager.GetClaimEventAndPolicyDate.Error", this.m_iClientId), p_objExp);
            }
        }

        /// <summary>
        /// IsMultiLingual.
        /// </summary>
        /// <param name="configuration">configuration.</param>
        /// <returns>bool.</returns>
        internal bool IsMultiLingual(IConfiguration configuration)
        {
            string useMultiLingual = "false";
            try
            {
                useMultiLingual = RMConfigurationManager.GetAppSetting(configuration, "UseMultiLingual", this.m_sConnectionString, this.m_iClientId, this.langCode, this.authToken).ToString();
                if (useMultiLingual == "false")
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception) { }

            return false;
        }
    }
}