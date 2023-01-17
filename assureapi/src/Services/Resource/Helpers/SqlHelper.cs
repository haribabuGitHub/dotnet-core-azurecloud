// <copyright file="SqlHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.ResourceAPI.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;

    /// <summary>
    /// SqlHelper class.
    /// </summary>
    public static class SqlHelper
    {
        /// <summary>
        /// Set Grid State.
        /// </summary>
        /// <param name="gridId">The grid identifier.</param>
        /// <param name="gridState">The grid State.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <param name="clientId">The clientId.</param>
        public static void SaveGridState(string gridId, string gridState, UserLogin userLogin, ConnectionStrings connectionStringKeys, int clientId)
        {
            DbWriter objWriter = null;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            StringBuilder strSQL = new StringBuilder();
            dictParams.Add("USERID", userLogin.UserId);
            dictParams.Add("DSNID", userLogin.objRiskmasterDatabase.DataSourceId);
            dictParams.Add("GRIDID", gridId);
            dictParams.Add("LANG_ID", userLogin.objUser.NlsCode);

            strSQL.AppendFormat("SELECT Count(ROW_ID) from USER_GRID_STATE Where USERID = {0} AND DSNID={1} AND GRIDID = {2} AND LANG_ID = {3}", "~USERID~", "~DSNID~", "~GRIDID~", "~LANG_ID~");
            int iCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(connectionStringKeys.ViewDataSource, strSQL.ToString(), dictParams), clientId);

            if (iCount > 0)
            {
                objWriter = DbFactory.GetDbWriter(connectionStringKeys.ViewDataSource);
                objWriter.Tables.Add("USER_GRID_STATE");
                objWriter.Fields.Add("GRID_STATE", gridState);
                objWriter.Where.Add(string.Format("USERID={0} AND DSNID={1} AND GRIDID='{2}' AND LANG_ID = {3}", userLogin.UserId, userLogin.objRiskmasterDatabase.DataSourceId, gridId, userLogin.objUser.NlsCode));
                objWriter.Execute();
            }
            else
            {
                objWriter = DbFactory.GetDbWriter(connectionStringKeys.ViewDataSource);
                objWriter.Tables.Add("USER_GRID_STATE");
                if (DbFactory.GetDatabaseType(connectionStringKeys.ViewDataSource) == eDatabaseType.DBMS_IS_ORACLE)
                {
                    objWriter.Fields.Add("ROW_ID", DbFactory.ExecuteScalar(connectionStringKeys.ViewDataSource, "SELECT SEQ_GRID_ROWID.NEXTVAL FROM DUAL"));
                }

                objWriter.Fields.Add("USERID", userLogin.UserId);
                objWriter.Fields.Add("GRIDID", gridId);
                objWriter.Fields.Add("DSNID", userLogin.objRiskmasterDatabase.DataSourceId);
                objWriter.Fields.Add("GRID_STATE", gridState);
                objWriter.Fields.Add("LANG_ID", userLogin.objUser.NlsCode);
                objWriter.Execute();
            }
        }

        /// <summary>
        /// Gets the state of the grid.
        /// </summary>
        /// <param name="gridId">The grid identifier.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <param name="defaultState">if set to <c>true</c> [default state].</param>
        /// <returns>string value.</returns>
        public static string GetGridState(string gridId, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, bool defaultState = false)
        {
            StringBuilder query = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string sGridState = string.Empty;
            string defaultGridState = string.Empty;
            Tuple<int, int, int, string> gridState = default(Tuple<int, int, int, string>);
            List<Tuple<int, int, int, string>> gridStates = new List<Tuple<int, int, int, string>>();

            dictParams.Add("GRIDID", gridId);
            dictParams.Add("USERID", userLogin.UserId);
            dictParams.Add("GROUPID", userLogin.GroupId);
            dictParams.Add("DSNID", userLogin.objRiskmasterDatabase.DataSourceId);

            query.Append("SELECT USERID, GROUPID, LANG_ID, GRID_STATE FROM USER_GRID_STATE")
                                .Append(" WHERE GRIDID = ~GRIDID~")
                                .Append(" AND (USERID = ~USERID~ OR USERID = -1 OR USERID = 0)")
                                .Append(" AND (GROUPID = ~GROUPID~ OR GROUPID = -1 OR GROUPID = 0 OR GROUPID IS NULL)")
                                .Append(" AND (DSNID = ~DSNID~ OR DSNID = 0 )");
            using (DbReader oDBReader = DbFactory.ExecuteReader(connectionStringKeys.ViewDataSource, query.ToString(), dictParams))
                {
                    while (oDBReader.Read())
                    {
                        gridState = new Tuple<int, int, int, string>(oDBReader.GetInt("USERID"), oDBReader.GetInt("GROUPID"), oDBReader.GetInt("LANG_ID"), oDBReader.GetString("GRID_STATE"));
                        gridStates.Add(gridState);
                    }
                }

            gridState = gridStates.FirstOrDefault(x => x.Item1 == 0 && x.Item2 == 0);
            if (!object.ReferenceEquals(gridState, null))
                 {
                    defaultGridState = gridState.Item4;
                }

            if (defaultState)
                {
                    return defaultGridState;
                }

            gridState = gridStates.FirstOrDefault(x => x.Item1 == userLogin.UserId && x.Item3.Equals(userLogin.objUser.NlsCode));
            sGridState = SetGridState(sGridState, gridState, userLogin, gridStates);

            if (string.IsNullOrEmpty(sGridState))
                {
                    sGridState = defaultGridState;
                }
                else
                {
                    if (!(gridId.Equals("errortracerdatabaseGrid", StringComparison.InvariantCultureIgnoreCase) || gridId.Equals("errortracerfileGrid", StringComparison.InvariantCultureIgnoreCase)) && (!sGridState.Contains("displayName") && sGridState.Contains("headerName")))
                    {
                          sGridState = AddMissingColumns<ClaimsGridState>(sGridState, defaultGridState);
                    }
                }

            return sGridState;
        }

        /// <summary>
        /// Adds the missing columns.
        /// </summary>
        /// <param name="sGridState">State of the s grid.</param>
        /// <param name="defaultGridState">Default state of the grid.</param>
        /// <returns>the string value.</returns>
        private static string AddMissingColumns<T>(string sGridState, string defaultGridState)
        {
            if (string.IsNullOrEmpty(defaultGridState))
            {
                return sGridState;
            }

            string modifiedGridState = string.Empty;
            T userGridState = default(T);
            T gridState = default(T);

            userGridState = JsonConvert.DeserializeObject<T>(sGridState);
            gridState = JsonConvert.DeserializeObject<T>(defaultGridState);

            if (userGridState is ClaimsGridState)
            {
                List<ClaimsGridColumns> missingColumn = (gridState as ClaimsGridState).Columns.Where(x => !(userGridState as ClaimsGridState).Columns.Any(y => y.Field.Equals(x.Field, StringComparison.InvariantCultureIgnoreCase))).ToList();
                missingColumn.ForEach(column =>
                {
                    column.Hide = true;
                    (userGridState as ClaimsGridState).Columns.Add(column);
                });
            }

            modifiedGridState = JsonConvert.SerializeObject(userGridState);
            return modifiedGridState;
        }

        /// <summary>
        /// Set Grid State.
        /// </summary>
        /// <param name="sGridState">Grid State.</param>
        /// <param name="gridState">grid State List.</param>
        /// <param name="userLogin">User Login.</param>
        /// <param name="gridStates">grid States List.</param>
        /// <returns>string Grid State.</returns>
        private static string SetGridState(string sGridState, Tuple<int, int, int, string> gridState, UserLogin userLogin, List<Tuple<int, int, int, string>> gridStates)
        {
            if (!object.ReferenceEquals(gridState, null))
            {
                return gridState.Item4;
            }

            if (string.IsNullOrEmpty(sGridState))
            {
                gridState = gridStates.FirstOrDefault(x => x.Item2 == userLogin.GroupId && x.Item3.Equals(userLogin.objUser.NlsCode));
                if (!object.ReferenceEquals(gridState, null))
                {
                    return gridState.Item4;
                }
            }

            if (string.IsNullOrEmpty(sGridState))
            {
                gridState = gridStates.FirstOrDefault(x => x.Item1 == -1 && x.Item2 == -1 && x.Item3.Equals(userLogin.objUser.NlsCode));
                if (!object.ReferenceEquals(gridState, null))
                {
                    return gridState.Item4;
                }
            }

            return sGridState;
        }
    }
}
