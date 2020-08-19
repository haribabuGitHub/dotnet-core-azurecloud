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
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;

    /// <summary>
    /// SqlHelper class.
    /// </summary>
    public class SqlHelper
    {
        /// <summary>
        /// The populate dictionary.
        /// </summary>
        private static Action<string, string, Dictionary<string, string>> populateDictionary = (key, value, dictionary) => { dictionary.Add(key, value); };

        /// <summary>
        /// The format resource key.
        /// </summary>
        private static Func<int, int, string, string> formatResourceKey = (pageId, reseorceType, resourceKey) => { return string.Format("{0}|^|{1}|^|{2}", pageId, reseorceType, resourceKey); };

        /// <summary>
        /// The append error code.
        /// </summary>
        private static Func<int, string> appendErrorCode = keyId => keyId.Equals(default(int)) ? string.Empty : string.Format("rmA-{0}", keyId);

        /// <summary>
        /// Gets the resources for page based on PageId.
        /// </summary>
        /// <param name="pageId">The page identifier.</param>
        /// <param name="pageName">The Page Name.</param>
        /// <param name="userLanguageCode">The user language code.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="configKeys">AppSetting Keys.</param>
        /// <param name="connectionStringKeys">Connnection StringKeys.</param>
        /// <returns>dictionary value.</returns>
        internal static Dictionary<string, string> GetResourcesForPage(ref int pageId, string pageName, string userLanguageCode, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            string sSQL = string.Empty;
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            string sBaseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split('|').First();
            if (pageId > 0)
            {
                sSQL = "SELECT PAGE_ID, LOCAL_RESOURCE_ID, RESOURCE_KEY, RESOURCE_VALUE, RESOURCE_TYPE, LANGUAGE_ID FROM LOCAL_RESOURCE WHERE PAGE_ID = ~PAGEID~ AND (LANGUAGE_ID = ~USERLANGUAGECODE~ OR LANGUAGE_ID = ~BASELANGUAGECODE~)";
                sqlParameters.Add("PAGEID", pageId);
                sqlParameters.Add("USERLANGUAGECODE", userLanguageCode);
                sqlParameters.Add("BASELANGUAGECODE", sBaseLangCode);
            }
            else
            {
                sSQL = "SELECT PAGE_ID, LOCAL_RESOURCE_ID, RESOURCE_KEY, RESOURCE_VALUE, RESOURCE_TYPE, LANGUAGE_ID FROM LOCAL_RESOURCE WHERE PAGE_NAME = ~PAGENAME~ AND (LANGUAGE_ID = ~USERLANGUAGECODE~ OR LANGUAGE_ID = ~BASELANGUAGECODE~)";
                sqlParameters.Add("PAGENAME", pageName);
                sqlParameters.Add("USERLANGUAGECODE", userLanguageCode);
                sqlParameters.Add("BASELANGUAGECODE", sBaseLangCode);
            }

            return PopulateUserLanguageDictionary(ref pageId, userLanguageCode, sSQL, sqlParameters, clientId, configKeys, connectionStringKeys);
        }

        /// <summary>
        /// Gets the global resources by language.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>the dictionary value.</returns>
        internal static List<ResourcesModel> GetGlobalResourcesByLanguage(UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            List<ResourcesModel> lstResourcesModel = new List<ResourcesModel>();
            string baseLanguageCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split('|').First();
            string showErrorCode = configKeys.GetValue<string>("ShowErrorCode");
            try
            {
                string sSQL = string.Format("SELECT GLOBAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0}", userLogin.objUser.NlsCode);
                using (DbReader reader = DbFactory.GetDbReader(connectionStringKeys.ViewDataSource, sSQL))
                {
                    while (reader.Read())
                    {
                        if (reader.GetInt32("RESOURCE_TYPE") == 0)
                        {
                            lstResourcesModel.Add(
                                new ResourcesModel()
                                {
                                    ResourceKey = reader.GetString("RESOURCE_KEY"),
                                    ResourceType = reader.GetInt32("RESOURCE_TYPE").ToString(),
                                    ResourceValue = reader.GetString("RESOURCE_VALUE"),
                                });
                        }
                        else
                        {
                            if (showErrorCode.ToUpper() == "TRUE")
                            {
                                lstResourcesModel.Add(
                                  new ResourcesModel()
                                  {
                                      ResourceKey = reader.GetString("RESOURCE_KEY"),
                                      ResourceType = reader.GetInt32("RESOURCE_TYPE").ToString(),
                                      ResourceValue = AppendErrorCode(reader.GetInt32("GLOBAL_RESOURCE_ID").ToString()) + ":" + reader.GetString("RESOURCE_VALUE"),
                                  });
                            }
                            else
                            {
                                lstResourcesModel.Add(
                                 new ResourcesModel()
                                 {
                                     ResourceKey = reader.GetString("RESOURCE_KEY"),
                                     ResourceType = reader.GetInt32("RESOURCE_TYPE").ToString(),
                                     ResourceValue = reader.GetString("RESOURCE_VALUE"),
                                 });
                            }
                        }
                    }
                }

                if (lstResourcesModel.Count == 0)
                {
                    sSQL = string.Format("SELECT GLOBAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0}", baseLanguageCode);
                    using (DbReader reader = DbFactory.GetDbReader(connectionStringKeys.ViewDataSource, sSQL))
                    {
                        while (reader.Read())
                        {
                            if (reader.GetInt32("RESOURCE_TYPE") == 0)
                            {
                                lstResourcesModel.Add(
                               new ResourcesModel()
                               {
                                   ResourceKey = reader.GetString("RESOURCE_KEY"),
                                   ResourceType = reader.GetInt32("RESOURCE_TYPE").ToString(),
                                   ResourceValue = reader.GetString("RESOURCE_VALUE"),
                               });
                            }
                            else
                            {
                                StringComparer strInvCmp = StringComparer.InvariantCultureIgnoreCase;
                                lstResourcesModel.Add(
                               new ResourcesModel()
                               {
                                   ResourceKey = reader.GetString("RESOURCE_KEY"),
                                   ResourceType = reader.GetInt32("RESOURCE_TYPE").ToString(),
                                   ResourceValue = strInvCmp.Equals(showErrorCode, "TRUE") ? AppendErrorCode(reader.GetInt32("GLOBAL_RESOURCE_ID").ToString()) + ":" + reader.GetString("RESOURCE_VALUE") : reader.GetString("RESOURCE_VALUE"),
                               });
                            }
                        }
                    }

                    return lstResourcesModel;
                }

                sSQL = string.Format("SELECT COUNT(RESOURCE_KEY) FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0}", baseLanguageCode);
                int iCount = Convert.ToInt32(DbFactory.ExecuteScalar(connectionStringKeys.ViewDataSource, sSQL));
                if (lstResourcesModel.Count != iCount)
                {
                    sSQL = string.Format("SELECT GLOBAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0} AND RESOURCE_KEY NOT IN (SELECT RESOURCE_KEY FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={1})", baseLanguageCode, userLogin.objUser.NlsCode);
                    using (DbReader reader = DbFactory.GetDbReader(connectionStringKeys.ViewDataSource, sSQL))
                    {
                        while (reader.Read())
                        {
                            if (reader.GetInt32("RESOURCE_TYPE") == 0)
                            {
                                lstResourcesModel.Add(
                              new ResourcesModel()
                              {
                                  ResourceKey = reader.GetString("RESOURCE_KEY"),
                                  ResourceType = reader.GetInt32("RESOURCE_TYPE").ToString(),
                                  ResourceValue = reader.GetString("RESOURCE_VALUE"),
                              });
                            }
                            else
                            {
                                lstResourcesModel.Add(
                                     new ResourcesModel()
                                     {
                                         ResourceKey = reader.GetString("RESOURCE_KEY"),
                                         ResourceType = reader.GetInt32("RESOURCE_TYPE").ToString(),
                                         ResourceValue = AppendErrorCode(reader.GetInt32("GLOBAL_RESOURCE_ID").ToString()) + ":" + reader.GetString("RESOURCE_VALUE"),
                                     });
                            }
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return lstResourcesModel;
        }

        /// <summary>
        /// Append Error Code to the Resource Value
        /// </summary>
        /// <param name="sKeyID"></param>
        /// <returns></returns>
        private static string AppendErrorCode(string sKeyID)
        {
            if (string.IsNullOrEmpty(sKeyID))
            {
                return string.Empty;
            }
            else
            {
                sKeyID = "rmA-" + sKeyID;
                return sKeyID;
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
                if (!object.ReferenceEquals(gridState, null))
                {
                    sGridState = gridState.Item4;
                }

                if (string.IsNullOrEmpty(sGridState))
                {
                    gridState = gridStates.FirstOrDefault(x => x.Item2 == userLogin.GroupId && x.Item3.Equals(userLogin.objUser.NlsCode));
                    if (!object.ReferenceEquals(gridState, null))
                    {
                        sGridState = gridState.Item4;
                    }
                }

                if (string.IsNullOrEmpty(sGridState))
                {
                    gridState = gridStates.FirstOrDefault(x => x.Item1 == -1 && x.Item2 == -1 && x.Item3.Equals(userLogin.objUser.NlsCode));
                    if (!object.ReferenceEquals(gridState, null))
                    {
                        sGridState = gridState.Item4;
                    }
                }

                if (string.IsNullOrEmpty(sGridState))
                {
                    sGridState = defaultGridState;
                }
                else
                {
                    if (!(gridId.Equals("errortracerdatabaseGrid", StringComparison.InvariantCultureIgnoreCase) || gridId.Equals("errortracerfileGrid", StringComparison.InvariantCultureIgnoreCase)))
                    {
                        sGridState = AddMissingColumns(sGridState, defaultGridState);
                    }
                }

                return sGridState;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Gets Resource values based on the resource key provided.
        /// </summary>
        /// <param name="objUserLogin">User Login instance.</param>
        /// <param name="configKeys">Configuration keys.</param>
        /// <param name="connectionStringKeys">Connection string keys.</param>
        /// <param name="resourceKey">resource key to search.</param>
        /// <param name="pageId">Page Id.</param>
        /// <param name="pageName">Optional Page Name, used when Page Id is 0.</param>
        /// <returns>Resource values for the corresponding resource key.</returns>
        public static Dictionary<string, string> GetResourceValues(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string resourceKey, int pageId, string pageName = "")
        {
            StringBuilder sbSql = new StringBuilder();
            Dictionary<string, object> dictParam = new Dictionary<string, object>();
            Dictionary<string, string> resourceList = new Dictionary<string, string>();
            DbReader objReader = null;
            string sBaseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0];
            dictParam.Add("NativeLanguage", objUserLogin.objUser.NlsCode);
            dictParam.Add("LanguageCode", sBaseLangCode);

            if (pageId > 0)
            {
                dictParam.Add("PageId", pageId);
                sbSql.Append("SELECT CASE WHEN LR2.LOCAL_RESOURCE_ID IS NOT NULL THEN LR2.LOCAL_RESOURCE_ID ELSE LR1.LOCAL_RESOURCE_ID END AS LOCAL_RESOURCE_ID,CASE WHEN LR2.RESOURCE_KEY IS NOT NULL THEN LR2.RESOURCE_KEY ELSE LR1.RESOURCE_KEY END AS RESOURCE_KEY, CASE WHEN LR2.RESOURCE_VALUE IS NOT NULL THEN LR2.RESOURCE_VALUE ELSE LR1.RESOURCE_VALUE END AS RESOURCE_VALUE");
                sbSql.AppendFormat(" FROM LOCAL_RESOURCE LR1 LEFT OUTER JOIN LOCAL_RESOURCE LR2 ON LR1.PAGE_ID = LR2.PAGE_ID AND LR1.RESOURCE_KEY = LR2.RESOURCE_KEY");
                sbSql.AppendFormat(" AND LR2.LANGUAGE_ID=~NativeLanguage~ WHERE LR1.PAGE_ID = ~PageId~ AND LR1.LANGUAGE_ID=~LanguageCode~ AND LR1.RESOURCE_KEY like '%{0}%'", resourceKey);
            }
            else
            {
                dictParam.Add("PageName", pageName);
                sbSql.Append("SELECT CASE WHEN LR2.LOCAL_RESOURCE_ID IS NOT NULL THEN LR2.LOCAL_RESOURCE_ID ELSE LR1.LOCAL_RESOURCE_ID END AS LOCAL_RESOURCE_ID,CASE WHEN LR2.RESOURCE_KEY IS NOT NULL THEN LR2.RESOURCE_KEY ELSE LR1.RESOURCE_KEY END AS RESOURCE_KEY, CASE WHEN LR2.RESOURCE_VALUE IS NOT NULL THEN LR2.RESOURCE_VALUE ELSE LR1.RESOURCE_VALUE END AS RESOURCE_VALUE");
                sbSql.AppendFormat(" FROM LOCAL_RESOURCE LR1 LEFT OUTER JOIN LOCAL_RESOURCE LR2 ON LR1.PAGE_NAME = LR2.PAGE_NAME AND LR1.RESOURCE_KEY = LR2.RESOURCE_KEY");
                sbSql.AppendFormat(" AND LR2.LANGUAGE_ID=~NativeLanguage~ WHERE LR1.PAGE_NAME = ~PageName~ AND LR1.LANGUAGE_ID=~LanguageCode~ AND LR1.RESOURCE_KEY like '%{0}%'", resourceKey);
            }

            using (objReader = DbFactory.ExecuteReader(connectionStringKeys.ViewDataSource, sbSql.ToString(), dictParam))
            {
                while (objReader.Read())
                {
                    resourceList.Add(objReader.GetString("RESOURCE_KEY"), objReader.GetString("RESOURCE_VALUE"));
                }
            }

            return resourceList;
        }

        /// <summary>
        /// Populates the user language dictionary.
        /// </summary>
        /// <param name="pageId">The page identifier.</param>
        /// <param name="userLanguageCode">The user language code.</param>
        /// <param name="sqlQuery">The SQL query.</param>
        /// <param name="sqlParameters">The SQL parameters.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <returns>the Dictionary value.</returns>
        private static Dictionary<string, string> PopulateUserLanguageDictionary(ref int pageId, string userLanguageCode, string sqlQuery, Dictionary<string, object> sqlParameters, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            Dictionary<string, string> languageCodes = new Dictionary<string, string>();
            Dictionary<string, string> baseLanguageCodes = new Dictionary<string, string>();
            string sBaseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split('|').First();
            string isShowErrorCode = configKeys.GetValue<string>("ShowErrorCode");
            string resourceKey = string.Empty;
            string resourceValue = string.Empty;
            bool success = default(bool);
            string viewConnectionString = string.Empty;
            try
            {
                viewConnectionString = connectionStringKeys.ViewDataSource;
                using (DbReader oDBReader = DbFactory.ExecuteReader(viewConnectionString, sqlQuery, sqlParameters))
                {
                    while (oDBReader.Read())
                    {
                        if (pageId == 0)
                        {
                            pageId = oDBReader.GetInt("PAGE_ID");
                        }

                        resourceKey = formatResourceKey(pageId, oDBReader.GetInt("RESOURCE_TYPE"), oDBReader.GetString("RESOURCE_KEY"));
                        resourceValue = oDBReader.GetInt("RESOURCE_TYPE").Equals(1) ?
                            string.Format("{0}:{1}", appendErrorCode(oDBReader.GetInt("LOCAL_RESOURCE_ID")), oDBReader.GetString("RESOURCE_VALUE")) :
                            oDBReader.GetString("RESOURCE_VALUE");
                        if (isShowErrorCode.ToUpper() != "TRUE")
                        {
                            if (resourceValue.StartsWith("rmA-"))
                            {
                                resourceValue = resourceValue.Substring(resourceValue.IndexOf(":") + 1);
                            }
                        }

                        populateDictionary(resourceKey, resourceValue, oDBReader.GetInt("LANGUAGE_ID").Equals(Conversion.CastToType<int>(userLanguageCode, out success)) ? languageCodes : baseLanguageCodes);
                    }
                }

                if (pageId.Equals(63))
                {
                    string sSQL = string.Format("SELECT GLOBAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE,LANGUAGE_ID FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0} AND RESOURCE_KEY IN ('AlreadyOpenedZone','sevenTabAlreadyOpened','threeTabAlreadyOpened')", userLanguageCode);

                    using (DbReader oDBReader = DbFactory.GetDbReader(viewConnectionString, sSQL))
                    {
                        while (oDBReader.Read())
                        {
                            resourceKey = formatResourceKey(pageId, oDBReader.GetInt("RESOURCE_TYPE"), oDBReader.GetString("RESOURCE_KEY"));
                            if (isShowErrorCode.ToUpper() == "TRUE")
                            {
                                resourceValue = string.Format("{0}:{1}", appendErrorCode(oDBReader.GetInt("GLOBAL_RESOURCE_ID")), oDBReader.GetString("RESOURCE_VALUE"));
                            }
                            else
                            {
                                resourceValue = oDBReader.GetString("RESOURCE_VALUE");
                            }

                            populateDictionary(resourceKey, resourceValue, oDBReader.GetInt("LANGUAGE_ID").Equals(Conversion.CastToType<int>(userLanguageCode, out success)) ? languageCodes : baseLanguageCodes);
                        }
                    }
                }

                baseLanguageCodes.ToList().FindAll(x => !languageCodes.ContainsKey(x.Key)).ForEach(keyPair => { languageCodes.Add(keyPair.Key, keyPair.Value); });
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return languageCodes;
        }

        public static NavigationLinks GetNavigationLinks(Dictionary<string, string> requestParams, int start, int pageSize, IHttpContextAccessor urlHelper, long total, IConfiguration configuration)
        {
            var linkBuilder = new PageLinkBuilder(requestParams, start, pageSize, urlHelper, total, configuration);
            NavigationLinks navigationLinks = new NavigationLinks();
            navigationLinks.First = new First() { Href = linkBuilder.FirstPage };
            navigationLinks.Last = new Last() { Href = linkBuilder.LastPage };
            navigationLinks.Next = new Next() { Href = linkBuilder.NextPage };
            navigationLinks.Prev = new Prev() { Href = linkBuilder.PreviousPage };
            navigationLinks.Self = new Self() { Href = linkBuilder.Self };
            return navigationLinks;
        }

        /// <summary>
        /// Adds the missing columns.
        /// </summary>
        /// <param name="sGridState">State of the s grid.</param>
        /// <param name="defaultGridState">Default state of the grid.</param>
        /// <returns>the string value.</returns>
        private static string AddMissingColumns(string sGridState, string defaultGridState)
        {
            if (string.IsNullOrEmpty(defaultGridState))
            {
                return sGridState;
            }

            string modifiedGridState = string.Empty;
            GridState userGridState = default(GridState);
            GridState gridState = default(GridState);

            userGridState = JsonConvert.DeserializeObject<GridState>(sGridState);
            gridState = JsonConvert.DeserializeObject<GridState>(defaultGridState);

            if (userGridState is GridState)
            {
                List<GridColumn> missingColumn = (gridState as GridState).Columns.Where(x => !(userGridState as GridState).Columns.Any(y => y.Field.Equals(x.Field, StringComparison.InvariantCultureIgnoreCase))).ToList();
                missingColumn.ForEach(column =>
                {
                    column.Hide = true;
                    (userGridState as GridState).Columns.Add(column);
                });
            }

            modifiedGridState = JsonConvert.SerializeObject(userGridState);
            return modifiedGridState;
        }
    }
}
