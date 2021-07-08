// <copyright file="generichelpers.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.OrganisationHierarchyAPI.Helpers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Models;
    using Claims.OrganisationHierarchyAPI.Models;
    using Claims.OrganisationHierarchyAPI.OrgHierarchy;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;
    using OrganisationHierarchy.API.models;

    /// <summary>
    /// GenericHelpers class.
    /// </summary>
    internal static class GenericHelpers
    {
        /// <summary>
        /// Generates the tree.
        /// </summary>
        /// <param name="collection">The collection.</param>
        /// <param name="id_selector">The identifier selector.</param>
        /// <param name="parent_id_selector">The parent identifier selector.</param>
        /// <param name="nodeCatTableId">The node cat table identifier.</param>
        /// <param name="isLookup">if set to <c>true</c> [is lookup].</param>
        /// <param name="allowedLevelCode">The allowed level code.</param>
        /// <param name="rootLoadToLevel">The root load to level.</param>
        /// <param name="rootClientId">The root client identifier.</param>
        /// <param name="url">The URL.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="format">The format.</param>
        /// <param name="isHttps">if set to <c>true</c> [is HTTPS].</param>
        /// <param name="root_id">The root identifier.</param>
        /// <returns></returns>
        public static IEnumerable<OrgHierarchyElement> GenerateTree(
            this IEnumerable<OrgHierarchyElement> collection,
            Func<OrgHierarchyElement, long> id_selector,
            Func<OrgHierarchyElement, long> parent_id_selector,
            int nodeCatTableId,
            bool isLookup,
            string allowedLevelCode,
            long rootLoadToLevel,
            long rootClientId,
            IUrlHelper url,
            IConfiguration configKeys,
            string format,
            bool isHttps,
            long root_id = default(long))
        {
            foreach (var c in collection.Where(c => parent_id_selector(c).Equals(root_id)))
            {
                if (c.Code == "C" && c.Id != rootClientId)
                {
                    rootClientId = c.Id;
                }

                if (string.IsNullOrEmpty(format) || format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
                {
                    yield return new OrgHierarchyElement
                    {
                        Id = c.Id,
                        LastName = c.LastName,
                        Abbreviation = c.Abbreviation,
                        Text = c.Text,
                        ParentId = c.ParentId,
                        EntityTableId = c.EntityTableId,
                        SystemTableName = c.SystemTableName,
                        Code = c.Code,
                        State = new NodeState()
                        {
                            Disabled = GetStateTree(isLookup, allowedLevelCode, c.Code),
                            Opened = GetTreeOpend(rootLoadToLevel, rootClientId, nodeCatTableId, c.EntityTableId),
                        },
                        Level = c.Level,
                        Format = DataFormat.TREE.ToString(),
                        Links = GetTreeLink(c.SystemTableName, configKeys, url, isHttps, c.Id),
                        Embedded = new OrganisationHierarchyDataChildren()
                        {
                            Items = c.SystemTableName.Equals("DEPARTMENT") ? null : c.EntityTableId >= nodeCatTableId ? c.Embedded.Items : collection.GenerateTree(id_selector, parent_id_selector, nodeCatTableId, isLookup, allowedLevelCode, rootLoadToLevel, rootClientId, url, configKeys, format, isHttps, id_selector(c))
                        },
                    };
                }
                else
                {
                    yield return new OrgHierarchyElement
                    {
                        Id = c.Id,
                        LastName = c.LastName,
                        Abbreviation = c.Abbreviation,
                        Text = c.Text,
                        ParentId = c.ParentId,
                        EntityTableId = c.EntityTableId,
                        SystemTableName = c.SystemTableName,
                        Code = c.Code,
                        State = new NodeState
                        {
                            Disabled = GetStateTree(isLookup, allowedLevelCode, c.Code),
                            Opened = GetTreeOpend(rootLoadToLevel, rootClientId, nodeCatTableId, c.EntityTableId),
                        },
                        Level = c.Level,
                        Format = DataFormat.UX.ToString(),
                        Links = GetTreeLink(c.SystemTableName, configKeys, url, isHttps, c.Id),
                        Children = GetOrghChildren(c.SystemTableName, c.EntityTableId, nodeCatTableId, c.Children, collection, id_selector, parent_id_selector, isLookup, allowedLevelCode, rootLoadToLevel, rootClientId, url, configKeys, format, isHttps, c),
                    };
                }
            }
        }
        /// <summary>
        /// GetOrghChildren.
        /// </summary>
        /// <param name="systemTableName"></param>
        /// <param name="entityTableId"></param>
        /// <param name="nodeCatTableId"></param>
        /// <param name="children"></param>
        /// <param name="collection"></param>
        /// <param name="id_selector"></param>
        /// <param name="parent_id_selector"></param>
        /// <param name="isLookup"></param>
        /// <param name="allowedLevelCode"></param>
        /// <param name="rootLoadToLevel"></param>
        /// <param name="rootClientId"></param>
        /// <param name="url"></param>
        /// <param name="configKeys"></param>
        /// <param name="format"></param>
        /// <param name="isHttps"></param>
        /// <param name="c"></param>
        /// <returns>Dynamic OrgElement.</returns>
        private static dynamic GetOrghChildren(string systemTableName, int entityTableId, int nodeCatTableId, dynamic children, IEnumerable<OrgHierarchyElement> collection, Func<OrgHierarchyElement, long> id_selector, Func<OrgHierarchyElement, long> parent_id_selector, bool isLookup, string allowedLevelCode, long rootLoadToLevel, long rootClientId, IUrlHelper url, IConfiguration configKeys, string format, bool isHttps, OrgHierarchyElement c)
        {
            return systemTableName.Equals("DEPARTMENT") ? null : entityTableId >= nodeCatTableId ? children : collection.GenerateTree(id_selector, parent_id_selector, nodeCatTableId, isLookup, allowedLevelCode, rootLoadToLevel, rootClientId, url, configKeys, format, isHttps, id_selector(c));
        }

        private static ChildLink GetTreeLink(string systemTableName, IConfiguration configKeys, IUrlHelper url, bool isHttps, long id)
        {
            return !systemTableName.Equals("DEPARTMENT") ? GetChildLink(configKeys, url, Convert.ToInt32(id), isHttps) : new ChildLink();
        }

        private static bool GetStateTree(bool isLookup, string allowedLevelCode, string code)
        {
            return (isLookup && !string.IsNullOrEmpty(allowedLevelCode) && !allowedLevelCode.Equals(code, StringComparison.InvariantCultureIgnoreCase)) ? true : false;
        }

        private static bool GetTreeOpend(long rootLoadToLevel, long rootClientId, int nodeCatTableId, int entityTableId)
        {
            return rootLoadToLevel > 0 ? (rootLoadToLevel == rootClientId && entityTableId < nodeCatTableId) : entityTableId < nodeCatTableId;
        }

        /// <summary>
        /// Generates the user tree.
        /// </summary>
        /// <param name="collection">The collection.</param>
        /// <param name="id_selector">The identifier selector.</param>
        /// <param name="parent_id_selector">The parent identifier selector.</param>
        /// <param name="nodeCatTableId">The node cat table identifier.</param>
        /// <param name="isLookup">if set to <c>true</c> [is lookup].</param>
        /// <param name="allowedLevelCode">The allowed level code.</param>
        /// <param name="rootLoadToLevel">The root load to level.</param>
        /// <param name="rootClientId">The root client identifier.</param>
        /// <param name="entityid">The entityid.</param>
        /// <param name="url">The URL.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="isHttps">if set to <c>true</c> [is HTTPS].</param>
        /// <param name="root_id">The root identifier.</param>
        /// <returns></returns>
        public static IEnumerable<OrgHierarchyElement> GenerateUserTree(
            this IEnumerable<OrgHierarchyElement> collection,
            Func<OrgHierarchyElement, long> id_selector,
            Func<OrgHierarchyElement, long> parent_id_selector,
            int nodeCatTableId,
            bool isLookup,
            string allowedLevelCode,
            long rootLoadToLevel,
            long rootClientId,
            long entityid,
            IUrlHelper url,
            IConfiguration configKeys,
            bool isHttps,
            long root_id = default(long))
        {
            foreach (var c in collection.Where(c => parent_id_selector(c).Equals(entityid)))
            {
                if (c.Code == "C" && c.Id != rootClientId)
                {
                    rootClientId = c.Id;
                }

                yield return new OrgHierarchyElement
                {
                    Id = c.Id,
                    LastName = c.LastName,
                    Abbreviation = c.Abbreviation,
                    Text = c.Text,
                    ParentId = c.ParentId,
                    EntityTableId = c.EntityTableId,
                    SystemTableName = c.SystemTableName,
                    Code = c.Code,
                    State = new NodeState
                    {
                        Disabled = c.SystemTableName.Equals("DEPARTMENT") ? false : true,
                        Opened = c.SystemTableName.Equals("DEPARTMENT") ? false : true,
                    },
                    Level = c.Level,
                    Links = !c.SystemTableName.Equals("DEPARTMENT") ? GetChildLink(configKeys, url, Convert.ToInt32(c.Id), isHttps) : new ChildLink(),
                    Embedded = new OrganisationHierarchyDataChildren() { Items = c.SystemTableName.Equals("DEPARTMENT") ? null : collection.GenerateUserTree(id_selector, parent_id_selector, nodeCatTableId, isLookup, allowedLevelCode, rootLoadToLevel, rootClientId, c.Id, url, configKeys, isHttps, id_selector(c)) },
                };
            }
        }

        /// <summary>
        /// Get Level.
        /// </summary>
        /// <param name="code">the code.</param>
        /// <returns>int value.</returns>
        public static int GetLevel(string code)
        {
            int returnValue = -1;
            switch (code)
            {
                case "C":
                    returnValue = 1;
                    break;
                case "CO":
                    returnValue = 2;
                    break;
                case "O":
                    returnValue = 3;
                    break;
                case "R":
                    returnValue = 4;
                    break;
                case "D":
                    returnValue = 5;
                    break;
                case "L":
                    returnValue = 6;
                    break;
                case "F":
                    returnValue = 7;
                    break;
                case "DT":
                    returnValue = 8;
                    break;
            }

            return returnValue;
        }

        /// <summary>
        /// Get Child Link.
        /// </summary>
        /// <param name="configKeys">the config keys.</param>
        /// <param name="url">the url helper.</param>
        /// <param name="parentId">the parent id.</param>
        /// <param name="isHttpsScheme">the isHttpsScheme.</param>
        /// <returns>object of childLink class.</returns>
        public static ChildLink GetChildLink(IConfiguration configKeys, IUrlHelper url, int parentId, bool isHttpsScheme)
        {
            ChildLink childLink = new ChildLink();
            LinkInfo linkInfo = new LinkInfo();
            linkInfo.Href = CommonFunctions.FormatHref(url.Link("OrganisationHierarchyChildren", new { entityid = parentId }), configKeys, isHttpsScheme);
            childLink.Children = linkInfo;
            return childLink;
        }

        internal static int GetRecordStartingNumber(Dictionary<string, string> requestParams, string startNumber, out int start)
        {
            int pageSize = requestParams.ContainsKey("_num") == true ? Convert.ToInt32(requestParams["_num"]) : 10;
            if (startNumber == string.Empty)
            {
                start = (startNumber != string.Empty ? Convert.ToInt32(startNumber) : 0) + 1;
            }
            else
            {
                if (pageSize == 1)
                {
                    int startPage = Convert.ToInt32(startNumber);
                    start = startPage - 1;
                }
                else
                {
                    start = Convert.ToInt32(startNumber) / pageSize == 0 ? 1 : (Convert.ToInt32(startNumber) / pageSize) + 1;
                }
            }

            return pageSize;
        }

        /// <summary>
        /// GetQyeryParameters.
        /// </summary>
        /// <param name="request">Request,</param>
        /// <param name="orgHierarchySettings">org Hierarchy Settings.</param>
        internal static OrgHierarchyQueryParams GetQueryParameters(HttpRequest request, Hashtable orgHierarchySettings, ref OrgHierarchyQueryParams orgHierarchyQueryParams)
        {
            bool effectivedatefilter = request.Query.TryGetValue("effdatefilter", out StringValues chkFilter) ? Convert.ToBoolean(chkFilter) : default(bool);
            orgHierarchyQueryParams = new OrgHierarchyQueryParams()
            {
                Format = request.Query.TryGetValue("format", out StringValues sformat) ? Convert.ToString(sformat) : string.Empty,
                DefaultLevel = request.Query.TryGetValue("defaultlevel", out StringValues defLevel) ? Convert.ToString(defLevel) : string.Empty,
                AllowedLevel = request.Query.TryGetValue("allowedlevel", out StringValues levelAllowed) ? Convert.ToString(levelAllowed) : string.Empty,
                SearchLevel = request.Query.TryGetValue("searchlevel", out StringValues searchlevel) ? Convert.ToString(searchlevel) : string.Empty,
                Isfromlookup = request.Query.TryGetValue("isfromlookup", out StringValues isFromLookup) ? Convert.ToBoolean(isFromLookup) : false,
                MaximumNumberItem = !string.IsNullOrEmpty(orgHierarchySettings["Maximum_Number_Item"].ToString()) ? Convert.ToInt64(orgHierarchySettings["Maximum_Number_Item"].ToString()) : 3500,
                SelectedEntityId = request.Query.TryGetValue("selectedentityid", out StringValues entityIdentifier) ? Convert.ToInt64(entityIdentifier) : default(long),
                StateId = request.Query.TryGetValue("stateid", out StringValues stateIdentifier) ? Convert.ToInt64(stateIdentifier) : default(long),
                CityName = request.Query.TryGetValue("cityname", out StringValues cityname) ? Convert.ToString(cityname) : string.Empty,
                SearchLookUp = request.Query.TryGetValue("lookupstring", out StringValues sLookup) ? Convert.ToString(sLookup) : string.Empty,
                ZipCode = request.Query.TryGetValue("zipcode", out StringValues zipcode) ? Convert.ToString(zipcode) : string.Empty,
                Effdatefilter = effectivedatefilter ? "1" : "0",
            };
            return orgHierarchyQueryParams;
        }

        /// <summary>
        /// FormatTreeResponse.
        /// </summary>
        /// <param name="httpContextAccessor">http Context Accessor.</param>
        /// <param name="configKeys">config Keys.</param>
        /// <param name="objOrgHierarchyHelper"Organization Helper.</param>
        /// <param name="objOrganizationHierarchy"Organization Hierarchy.</param>
        internal static void FormatTreeResponse(IHttpContextAccessor httpContextAccessor, IConfiguration configKeys, ref OrgHierarchyHelper objOrgHierarchyHelper, ref OrganisationHierarchyTree objOrganizationHierarchy)
        {
            if (objOrganizationHierarchy == null)
            {
                objOrganizationHierarchy = objOrgHierarchyHelper.NoDataFoundResponse(httpContextAccessor, configKeys);
            }
        }

        internal static async Task<OrgHierarchyList> OrgHierarchyListData(OrgHierarchyQueryParams orgHierarchyQueryParams, IOrganisationHierarchy organisationHierarchy, UserLogin userLogin,
            int start, Dictionary<string, string> filterData, string sortColumn, string sortOrder, int pageSize, IConfiguration configKeys, ConnectionStrings connectionStringKeys,
            LocalCache localCache, SysSettings systemSettings, bool isOracleDatabase)
        {
            if (orgHierarchyQueryParams.SelectedEntityId > 0)
            {
                return await organisationHierarchy.GetOrgHierarchyListByLevel(localCache, systemSettings, isOracleDatabase, orgHierarchyQueryParams.SelectedEntityId, orgHierarchyQueryParams.SearchLookUp, orgHierarchyQueryParams.CityName, orgHierarchyQueryParams.StateId, orgHierarchyQueryParams.ZipCode, start, filterData, sortColumn, sortOrder, pageSize);
            }
            else
            {
                OrgHierarchyHelper objOrgHierarchyHelper = new OrgHierarchyHelper(userLogin);
                orgHierarchyQueryParams.DefaultLevel = string.IsNullOrEmpty(orgHierarchyQueryParams.DefaultLevel) ? "C" : orgHierarchyQueryParams.DefaultLevel;
                int sortingOrder = Convert.ToInt32(objOrgHierarchyHelper.MapSortOrder(sortColumn, sortOrder));
                return await organisationHierarchy.GetOrgHierarchyGridView(configKeys, connectionStringKeys, localCache, systemSettings, isOracleDatabase, orgHierarchyQueryParams.DefaultLevel, orgHierarchyQueryParams.SearchLookUp, orgHierarchyQueryParams.CityName, orgHierarchyQueryParams.StateId, orgHierarchyQueryParams.ZipCode, 0, start, sortingOrder, filterData, pageSize);
            }
        }
    }
}