// <copyright file="IOrganisationHierarchy.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Claims.OrganisationHierarchyAPI.OrgHierarchy
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Models;
    using Claims.OrganisationHierarchyAPI.Models;
    using Claims.Settings;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;   

    /// <summary>
    /// IOrganisationHierarchy model class.
    /// </summary>
    public interface IOrganisationHierarchy
    {
        /// <summary>
        /// Deletes the custom org hierarchy selected node.
        /// </summary>
        /// <param name="entityId">The entity identifier.</param>
        /// <returns></returns>
        public bool DeleteCustomOrgHierarchySelectedNode(int entityId);

        /// <summary>
        /// Updates the custom org hierarchy selected node.
        /// </summary>
        /// <param name="entityId">The entity identifier.</param>
        /// <returns></returns>
        public bool UpdateCustomOrgHierarchySelectedNode(int entityId);

        /// <summary>
        /// Loads the custom organization hierarchy list.
        /// </summary>
        /// <returns></returns>
        public CustomOrganizationHierarchyList LoadCustomOrganizationHierarchyList();

        /// <summary>
        /// Gets the org hierarchy children.
        /// </summary>
        /// <param name="configKeys">the config keys.</param>
        /// <param name="url">The URL.</param>        
        /// <param name="userLogin">The user login.</param>
        /// <param name="isFromLookup">if set to <c>true</c> [is from lookup].</param>
        /// <param name="chkFilter">The CHK filter.</param>
        /// <param name="iParentID">The i parent identifier.</param>
        /// <param name="allowedLevel">The allowed level.</param>
        /// <param name="rowId">The row identifier.</param>
        /// <param name="tablename">The tablename.</param>
        /// <param name="claimDate">The claim date.</param>
        /// <param name="eventDate">The event date.</param>
        /// <param name="policyDate">The policy date.</param>
        /// <returns></returns>
        public Task<List<OrgHierarchyElement>> GetOrgHierarchyChildren(IConfiguration configKeys, IHttpContextAccessor httpContextAccessor, IUrlHelper url, bool isFromLookup, string chkFilter, int iParentID = 0, int allowedLevel = -1, long rowId = 0, string tablename = "", string claimDate = "", string eventDate = "", string policyDate = "");

        /// <summary>
        /// Gets the org hierarchy list by level.
        /// </summary>
        /// <param name="localCache">The local cache.</param>
        /// <param name="systemSettings">The system settings.</param>
        /// <param name="isOracleDatabase">if set to <c>true</c> [is oracle database].</param>
        /// <param name="entityId">The entity identifier.</param>
        /// <param name="p_sLookUp">The p s look up.</param>
        /// <param name="cityName">Name of the city.</param>
        /// <param name="stateId">The state identifier.</param>
        /// <param name="zipCode">The zip code.</param>
        /// <param name="start">The start.</param>
        /// <param name="objFilterData">The object filter data.</param>
        /// <param name="sortColumn">The sort column.</param>
        /// <param name="sortOrder">The sort order.</param>
        /// <returns></returns>
        public Task<OrgHierarchyList> GetOrgHierarchyListByLevel(LocalCache localCache, SysSettings systemSettings, bool isOracleDatabase, long entityId, string p_sLookUp, string cityName, long stateId, string zipCode, int start, Dictionary<string, string> objFilterData, string sortColumn, string sortOrder, int pageSize);

        /// <summary>
        /// Gets the org hierarchy grid view.
        /// </summary>
        /// <param name="configJson">The configuration json.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <param name="objCache">The object cache.</param>
        /// <param name="userlogin">The userlogin.</param>
        /// <param name="systemSettings">The system settings.</param>
        /// <param name="isOracleDatabase">if set to <c>true</c> [is oracle database].</param>
        /// <param name="nodeCat">The node cat.</param>
        /// <param name="p_sLookUp">The p s look up.</param>
        /// <param name="cityName">Name of the city.</param>
        /// <param name="stateId">The state identifier.</param>
        /// <param name="zipCode">The zip code.</param>
        /// <param name="recordId">The record identifier.</param>
        /// <param name="start">The start.</param>
        /// <param name="sortOrder">The sort order.</param>
        /// <param name="objFilterData">The object filter data.</param>
        /// <returns></returns>
        public Task<OrgHierarchyList> GetOrgHierarchyGridView(IConfiguration configJson, ConnectionStrings connectionStringKeys, LocalCache objCache, SysSettings systemSettings, bool isOracleDatabase, string nodeCat, string p_sLookUp, string cityName, long stateId, string zipCode, long recordId, int start, int sortOrder, Dictionary<string, string> objFilterData, int pageSize);

        /// <summary>
        /// Gets the org hierarchy search data.
        /// </summary>
        /// <param name="format">the format.</param>
        /// <param name="urlHelper">The URL helper.</param>
        /// <param name="m_OrgHierarchySettings">The m org hierarchy settings.</param>
        /// <param name="sysSettings">The system settings.</param>
        /// <param name="isOracleDatabase">if set to <c>true</c> [is oracle database].</param>
        /// <param name="nodeCategory">The node category.</param>
        /// <param name="p_searchCriteria">The p search criteria.</param>
        /// <param name="cityName">Name of the city.</param>
        /// <param name="stateId">The state identifier.</param>
        /// <param name="zipCode">The zip code.</param>
        /// <param name="p_sChkFilter">The p s CHK filter.</param>
        /// <param name="isLookup">if set to <c>true</c> [is lookup].</param>
        /// <param name="entityId">The entity identifier.</param>
        /// <param name="nodeId">The node identifier.</param>
        /// <param name="treeNode">The tree node.</param>
        /// <param name="p_tableName">Name of the p table.</param>
        /// <param name="p_lRowId">The p l row identifier.</param>
        /// <returns></returns>
        public Task<OrganisationHierarchyTree> GetOrgHierarchySearchData(IConfiguration configKeys, IHttpContextAccessor httpContextAccessor, string format, IUrlHelper urlHelper, long m_OrgHierarchySettings, SysSettings sysSettings, bool isOracleDatabase, string nodeCategory, string p_searchCriteria, string cityName, long stateId, string zipCode, string p_sChkFilter, long nodeId = 0, string treeNode = "", bool isLookup = false, long entityId = 0, string p_tableName = "", long p_lRowId = 0);

        /// <summary>
        /// Gets the org hierarchy TreeView.
        /// </summary>
        /// <param name="format">the format.</param>
        /// <param name="urlHelper">The URL helper.</param>
        /// <param name="allowedLevel">The allowed level.</param>
        /// <param name="p_sOrgCat">The p s org cat.</param>
        /// <param name="p_sChkFilter">The p s CHK filter.</param>
        /// <param name="bLookup">if set to <c>true</c> [b lookup].</param>
        /// <param name="m_OrgHierarchySettings">The m org hierarchy settings.</param>
        /// <param name="p_bLoadLevel">if set to <c>true</c> [p b load level].</param>
        /// <param name="p_tableName">Name of the p table.</param>
        /// <param name="p_bExpand">if set to <c>true</c> [p b expand].</param>
        /// <param name="p_lLevel">The p l level.</param>
        /// <param name="nodeId">The node identifier.</param>
        /// <param name="p_lRowId">The p l row identifier.</param>
        /// <param name="sSelectedLevel">The s selected level.</param>
        /// <param name="nodeCategory">The node category.</param>
        /// <param name="p_sParent">The p s parent.</param>
        /// <param name="p_eventDate">The p event date.</param>
        /// <param name="p_claimDate">The p claim date.</param>
        /// <param name="p_policyDate">The p policy date.</param>
        /// <param name="lSelectedId">The l selected identifier.</param>
        /// <returns></returns>
        public OrganisationHierarchyTree GetOrgHierarchyTreeView(IConfiguration configKeys, IHttpContextAccessor httpContextAccessor, string format, IUrlHelper urlHelper, string allowedLevel, string p_sOrgCat, string p_sChkFilter, bool bLookup, long m_OrgHierarchySettings, bool p_bLoadLevel = false, string p_tableName = "", bool p_bExpand = true, long p_lLevel = 0, long nodeId = 0, long p_lRowId = 0, string sSelectedLevel = "", string nodeCategory = "", string p_sParent = "", string p_eventDate = "", string p_claimDate = "", string p_policyDate = "", long lSelectedId = default(long));

        /// <summary>
        /// Gets the org hierarchy custom TreeView.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="entityid">The entityid.</param>
        /// <param name="allowedLevel">The allowed level.</param>
        /// <param name="p_sChkFilter">The p s CHK filter.</param>
        /// <param name="bLookup">if set to <c>true</c> [b lookup].</param>
        /// <param name="maximumNumberItem">The maximum number item.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="p_bLoadLevel">if set to <c>true</c> [p b load level].</param>
        /// <param name="p_tableName">Name of the p table.</param>
        /// <param name="p_bExpand">if set to <c>true</c> [p b expand].</param>
        /// <param name="p_lLevel">The p l level.</param>
        /// <param name="nodeId">The node identifier.</param>
        /// <param name="p_lRowId">The p l row identifier.</param>
        /// <param name="sSelectedLevel">The s selected level.</param>
        /// <param name="nodeCategory">The node category.</param>
        /// <param name="p_sParent">The p s parent.</param>
        /// <param name="p_eventDate">The p event date.</param>
        /// <param name="p_claimDate">The p claim date.</param>
        /// <param name="p_policyDate">The p policy date.</param>
        /// <param name="lSelectedId">The l selected identifier.</param>
        /// <returns></returns>
        public CustomOrganizationHierarchy GetOrgHierarchyCustomTreeView(IConfiguration configKeys, IHttpContextAccessor httpContextAccessor, IUrlHelper url, int entityid, string allowedLevel, string p_sChkFilter, bool bLookup, long maximumNumberItem, bool p_bLoadLevel = false, string p_tableName = "", bool p_bExpand = true, long p_lLevel = 0, long nodeId = 0, long p_lRowId = 0, string sSelectedLevel = "", string nodeCategory = "", string p_sParent = "", string p_eventDate = "", string p_claimDate = "", string p_policyDate = "", long lSelectedId = default(long));
    }
}
