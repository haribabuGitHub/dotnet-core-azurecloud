// <copyright file="SqlHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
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
        /// Gets the state of the grid.
        /// </summary>
        /// <param name="gridId">The grid identifier.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <param name="defaultState">if set to <c>true</c> [default state].</param>
        /// <returns>string value.</returns>
        internal static string GetGridState(string gridId, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, bool defaultState = false)
        {
            StringBuilder query = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string sGridState = string.Empty;
            string defaultGridState = string.Empty;
            Tuple<int, int, int, string> gridState = default(Tuple<int, int, int, string>);
            List<Tuple<int, int, int, string>> gridStates = new List<Tuple<int, int, int, string>>();
            try
            {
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
            catch (Exception)
            {
                throw;
            }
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
