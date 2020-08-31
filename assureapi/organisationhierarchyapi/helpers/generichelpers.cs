// <copyright file="generichelpers.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.OrganisationHierarchyAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Claims.Common;
    using Claims.OrganisationHierarchyAPI.Models;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;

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
                        State = new NodeState
                        {
                            Disabled = (isLookup && !string.IsNullOrEmpty(allowedLevelCode) && !allowedLevelCode.Equals(c.Code, StringComparison.InvariantCultureIgnoreCase)) ? true : false,
                            Opened = rootLoadToLevel > 0 ? (rootLoadToLevel == rootClientId && c.EntityTableId < nodeCatTableId) : c.EntityTableId < nodeCatTableId,
                        },
                        Level = c.Level,
                        Format = DataFormat.TREE.ToString(),
                        Links = !c.SystemTableName.Equals("DEPARTMENT") ? GetChildLink(configKeys, url, Convert.ToInt32(c.Id), isHttps) : new ChildLink(),
                        Embedded = new OrganisationHierarchyDataChildren() { Items = c.SystemTableName.Equals("DEPARTMENT") ? null : c.EntityTableId >= nodeCatTableId ? c.Embedded.Items : collection.GenerateTree(id_selector, parent_id_selector, nodeCatTableId, isLookup, allowedLevelCode, rootLoadToLevel, rootClientId, url, configKeys, format, isHttps, id_selector(c)) },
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
                            Disabled = (isLookup && !string.IsNullOrEmpty(allowedLevelCode) && !allowedLevelCode.Equals(c.Code, StringComparison.InvariantCultureIgnoreCase)) ? true : false,
                            Opened = rootLoadToLevel > 0 ? (rootLoadToLevel == rootClientId && c.EntityTableId < nodeCatTableId) : c.EntityTableId < nodeCatTableId,
                        },
                        Level = c.Level,
                        Format = DataFormat.UX.ToString(),
                        Links = !c.SystemTableName.Equals("DEPARTMENT") ? GetChildLink(configKeys, url, Convert.ToInt32(c.Id), isHttps) : new ChildLink(),
                        Children = c.SystemTableName.Equals("DEPARTMENT") ? null : c.EntityTableId >= nodeCatTableId ? c.Children : collection.GenerateTree(id_selector, parent_id_selector, nodeCatTableId, isLookup, allowedLevelCode, rootLoadToLevel, rootClientId, url, configKeys, format, isHttps, id_selector(c)),
                    };
                }
            }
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
    }
}