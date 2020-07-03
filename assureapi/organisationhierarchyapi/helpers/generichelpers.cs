// <copyright file="GenericHelpers.cs" company="DXC">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace OrganisationHierarchyAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using OrganisationHierarchyAPI.Models;

    /// <summary>
    /// GenericHelpers class.
    /// </summary>
    internal static class GenericHelpers
    {
        /// <summary>
        /// Generates the tree.
        /// </summary>
        /// <param name="collection">The collection.</param>
        /// <param name="id_selector">The id_selector.</param>
        /// <param name="parent_id_selector">The parent_id_selector.</param>
        /// <param name="nodeCatTableId">The node cat table identifier.</param>
        /// <param name="isLookup">if set to <c>true</c> [is lookup].</param>
        /// <param name="allowedLevel">The allowed level.</param>
        /// <param name="rootLoadToLevel">the rootLoadToLevel.</param>
        /// <param name="rootClientId">the rootClientId.</param>
        /// <param name="url">the url.</param>
        /// <param name="root_id">The root_id.</param>
        /// <returns>Tree of Items.</returns>
        public static IEnumerable<OrgHierarchyElement> GenerateTree(
            this IEnumerable<OrgHierarchyElement> collection,
            Func<OrgHierarchyElement, long> id_selector,
            Func<OrgHierarchyElement, long> parent_id_selector,
            int nodeCatTableId,
            bool isLookup,
            int allowedLevel,
            long rootLoadToLevel,
            long rootClientId,
            IUrlHelper url,
            long root_id = default(long))
        {
            foreach (var c in collection.Where(c => parent_id_selector(c).Equals(root_id)))
            {
                if (c.Code == "C" && c.Id != rootClientId)
                {
                    rootClientId = c.Id;
                }

                yield return new OrgHierarchyElement
                {
                    Id = c.Id,
                    LastName = c.LastName,
                    Text = c.Text,
                    ParentId = c.ParentId,
                    EntityTableId = c.EntityTableId,
                    SystemTableName = c.SystemTableName,
                    Code = c.Code,
                    State = new NodeState
                    {
                        Disabled = (isLookup && allowedLevel != -1 && allowedLevel != GetLevel(c.Code)) ? true : false,
                        Opened = rootLoadToLevel > 0 ? (rootLoadToLevel == rootClientId && c.EntityTableId < nodeCatTableId) : c.EntityTableId < nodeCatTableId,
                    },
                    Level = c.Level,
                    Links = !c.SystemTableName.Equals("DEPARTMENT") ? GetChildLink(url, Convert.ToInt32(c.Id)) : new ChildLink(),
                    Children = c.SystemTableName.Equals("DEPARTMENT") ? null : c.EntityTableId >= nodeCatTableId ? c.Children : collection.GenerateTree(id_selector, parent_id_selector, nodeCatTableId, isLookup, allowedLevel, rootLoadToLevel, rootClientId, url, id_selector(c)),
                };
            }
        }

        /// <summary>
        /// Generates the user tree.
        /// </summary>
        /// <param name="collection">The collection.</param>
        /// <param name="id_selector">The id_selector.</param>
        /// <param name="parent_id_selector">The parent_id_selector.</param>
        /// <param name="nodeCatTableId">The node cat table identifier.</param>
        /// <param name="isLookup">if set to <c>true</c> [is lookup].</param>
        /// <param name="allowedLevel">The allowed level.</param>
        /// <param name="rootLoadToLevel">rootLoadToLevel.</param>
        /// <param name="rootClientId">rootClientId.</param>
        /// <param name="entityid">entityid.</param>
        /// <param name="url">the url.</param>
        /// <param name="root_id">The root_id.</param>
        /// <returns>Tree of Items.</returns>
        public static IEnumerable<OrgHierarchyElement> GenerateUserTree(
            this IEnumerable<OrgHierarchyElement> collection,
            Func<OrgHierarchyElement, long> id_selector,
            Func<OrgHierarchyElement, long> parent_id_selector,
            int nodeCatTableId,
            bool isLookup,
            int allowedLevel,
            long rootLoadToLevel,
            long rootClientId,
            long entityid,
            IUrlHelper url,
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
                    Links = !c.SystemTableName.Equals("DEPARTMENT") ? GetChildLink(url, Convert.ToInt32(c.Id)) : new ChildLink(),
                    Children = c.SystemTableName.Equals("DEPARTMENT") ? null : collection.GenerateUserTree(id_selector, parent_id_selector, nodeCatTableId, isLookup, allowedLevel, rootLoadToLevel, rootClientId, c.Id, url, id_selector(c)),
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
        /// <param name="url">the url helper.</param>
        /// <param name="parentId">the parent id.</param>
        /// <returns>object of childLink class.</returns>
        public static ChildLink GetChildLink(IUrlHelper url, int parentId)
        {
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            ChildLink childLink = new ChildLink();
            LinkInfo linkInfo = new LinkInfo();
            linkInfo.Href = url.Link("OrganisationHierarchyChildren", new { entityid = parentId });
            childLink.Children = linkInfo;
            return childLink;
        }
    }
}