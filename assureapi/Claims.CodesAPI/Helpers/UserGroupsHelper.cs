// <copyright file="UserGroupsHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.Application.CodeList.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Claims.Common;
    using Claims.Db;
    using Claims.Security;

    /// <summary>
    /// User Groups Helper.
    /// </summary>
    public class UserGroupsHelper
    {
        /// <summary>
        /// Get User Type Id.
        /// </summary>
        /// <param name="m_objUserLogin">m_objUserLogin.</param>
        /// <param name="p_sLookupString">p_sLookupString.</param>
        /// <param name="objUserId">objUserId.</param>
        internal void GetUserTypeId(UserLogin m_objUserLogin, string p_sLookupString, ref List<int> objUserId)
        {
            StringBuilder sUserId = new StringBuilder();
            objUserId = new List<int>();
            string sSQL = string.Empty;
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            try
            {
                if (DbFactory.IsOracleDatabase(m_objUserLogin.objRiskmasterDatabase.ConnectionString))
                {
                    sSQL = "SELECT USER_MEMBERSHIP.USER_ID,USER_GROUPS.GROUP_ID,USER_GROUPS.GROUP_NAME FROM USER_GROUPS,USER_MEMBERSHIP WHERE UPPER(USER_GROUPS.GROUP_NAME) LIKE '%' || UPPER(~p_sLookupString~) || '%' AND USER_GROUPS.GROUP_ID = USER_MEMBERSHIP.GROUP_ID";
                }
                else
                {
                    sSQL = "SELECT USER_MEMBERSHIP.USER_ID,USER_GROUPS.GROUP_ID,USER_GROUPS.GROUP_NAME FROM USER_GROUPS,USER_MEMBERSHIP WHERE USER_GROUPS.GROUP_NAME LIKE '%' + ~p_sLookupString~ + '%' AND USER_GROUPS.GROUP_ID = USER_MEMBERSHIP.GROUP_ID";
                }

                sqlParameters.Add("p_sLookupString", p_sLookupString);
                using (DbReader objReader = DbFactory.ExecuteReader(m_objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL, sqlParameters))
                {
                    while (objReader.Read())
                    {
                        if (sUserId.Length != 0)
                        {
                            sUserId.Append(',');
                        }

                        objUserId.Add(objReader.GetInt32("USER_ID"));
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Get Group Detail.
        /// </summary>
        /// <param name="userID">userID.</param>
        /// <param name="m_objUserLogin">m_objUserLogin.</param>
        /// <returns>string.</returns>
        internal string GetGroupDetail(int userID, UserLogin m_objUserLogin)
        {
            string sGroupIdAndName = string.Empty;
            string sSQL = string.Empty;
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            try
            {
                sqlParameters.Add("p_lUserId", userID);
                sSQL = "SELECT USER_GROUPS.GROUP_ID,GROUP_NAME FROM USER_GROUPS,USER_MEMBERSHIP WHERE USER_MEMBERSHIP.GROUP_ID= USER_GROUPS.GROUP_ID AND USER_MEMBERSHIP.USER_ID = ~p_lUserId~";
                using (DbReader objReader = DbFactory.ExecuteReader(m_objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL, sqlParameters))
                {
                    while (objReader.Read())
                    {
                        sGroupIdAndName = Conversion.ConvertObjToStr(objReader.GetValue("GROUP_ID")) + "|" + Conversion.ConvertObjToStr(objReader.GetValue("GROUP_NAME"));
                    }
                }

                return sGroupIdAndName;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Get Single Long.
        /// </summary>
        /// <param name="p_sFieldName">p_sFieldName.</param>
        /// <param name="p_sTableName">p_sTableName.</param>
        /// <param name="p_sCriteria">p_sCriteria.</param>
        /// <param name="p_sConnectString">p_sConnectString.</param>
        /// <returns>long.</returns>
        internal long GetSingleLong(string p_sFieldName, string p_sTableName, string p_sCriteria, string p_sConnectString)
        {
            long lGetSingleLong = 0;
            string sSql = string.Empty;
            try
            {
                p_sCriteria = p_sCriteria.Trim().Length == 0 ? string.Empty : " WHERE " + p_sCriteria;

                sSql = "SELECT " + p_sFieldName + " FROM " + p_sTableName + p_sCriteria;
                using (DbReader objReader = DbFactory.GetDbReader(p_sConnectString, sSql))
                {
                    if (objReader.Read())
                    {
                        lGetSingleLong = objReader.GetValue(0) is System.DBNull ? 0 : Conversion.ConvertStrToLong(Conversion.ConvertObjToStr(objReader.GetValue(0)));
                    }
                }
            }
            catch (Exception p_objException)
            {
                throw p_objException;
            }

            return lGetSingleLong;
        }

        /// <summary>
        /// GetFilterString.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="filterString">filterString.</param>
        /// <param name="filterKey">filterKey.</param>
        /// <returns>string.</returns>
        internal string GetFilterString(Dictionary<string, string> requestParams, string filterString, out string filterKey)
        {
            List<string> filterColumns = new List<string>();
            filterColumns = filterString.Split(",").ToList();
            string value = string.Empty;
            filterKey = string.Empty;
            foreach (var filterPair in filterColumns)
            {
                if (requestParams.Any(x => x.Key.ToLower() == filterPair.ToLower()))
                {
                    string key = requestParams.Where(x => x.Key.ToLower() == filterPair.ToLower()).FirstOrDefault().Key;
                    value = requestParams.Where(x => x.Key.ToLower() == filterPair.ToLower()).FirstOrDefault().Value;
                    if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                    {
                        filterKey = key.ToLower();
                    }
                }
            }

            return value;
        }

        /// <summary>
        /// GetPageSize.
        /// </summary>
        /// <param name="pageNumber">pageNumber.</param>
        /// <param name="maxRecordsPerPage">maxRecordsPerPage.</param>
        /// <param name="recordCount">recordCount.</param>
        /// <param name="pageCount">pageCount.</param>
        /// <returns>startAt.</returns>
        internal int GetPageSize(long pageNumber, long maxRecordsPerPage, long recordCount, out long pageCount)
        {
            int startAt = 0;
            long lPageCount = recordCount / maxRecordsPerPage;
            if ((recordCount % maxRecordsPerPage) != 0)
            {
                lPageCount += 1;
            }

            if (pageNumber == 1)
            {
                startAt = 0;
            }
            else
            {
                startAt = ((pageNumber - 1) * maxRecordsPerPage) > int.MaxValue ? int.MaxValue : Convert.ToInt32((pageNumber - 1) * maxRecordsPerPage);
            }

            pageCount = lPageCount;
            return startAt;
        }
    }
}
