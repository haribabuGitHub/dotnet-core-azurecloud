// <copyright company="DXC" file="GenericHelpers.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace OrganisationHierarchyAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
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
        /// <param name="IsLookup">if set to <c>true</c> [is lookup].</param>
        /// <param name="AllowedLevel">The allowed level.</param>
        /// <param name="root_id">The root_id.</param>
        /// <returns>Tree of Items</returns>
        public static IEnumerable<OrgHierarchyElement> GenerateTree(this IEnumerable<OrgHierarchyElement> collection
            , Func<OrgHierarchyElement, long> id_selector
            , Func<OrgHierarchyElement, long> parent_id_selector
            , int nodeCatTableId
            , bool IsLookup
            , int AllowedLevel
            , long rootLoadToLevel
            , long rootClientId
            , long root_id = default(long))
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
                        Disabled = (IsLookup && AllowedLevel != -1 && AllowedLevel != GetLevel(c.Code)) ? true : false,
                        Opened = rootLoadToLevel > 0 ? (rootLoadToLevel == rootClientId && c.EntityTableId < nodeCatTableId) : c.EntityTableId < nodeCatTableId
                    },
                    Level = c.Level,
                    Children = c.SystemTableName.Equals("DEPARTMENT") ? null : c.EntityTableId >= nodeCatTableId ? c.Children :
                                                collection.GenerateTree(id_selector, parent_id_selector, nodeCatTableId, IsLookup, AllowedLevel, rootLoadToLevel, rootClientId, id_selector(c))
                };
            }
        }

        /// <summary>
        /// Generates the tree.
        /// </summary>
        /// <param name="collection">The collection.</param>
        /// <param name="id_selector">The id_selector.</param>
        /// <param name="parent_id_selector">The parent_id_selector.</param>
        /// <param name="nodeCatTableId">The node cat table identifier.</param>
        /// <param name="IsLookup">if set to <c>true</c> [is lookup].</param>
        /// <param name="AllowedLevel">The allowed level.</param>
        /// <param name="root_id">The root_id.</param>
        /// <returns>Tree of Items</returns>
        public static IEnumerable<OrgHierarchyElement> GenerateTreeCustom(this IEnumerable<OrgHierarchyElement> collection
            , Func<OrgHierarchyElement, long> id_selector
            , Func<OrgHierarchyElement, long> parent_id_selector
            , int nodeCatTableId
            , bool IsLookup
            , int AllowedLevel
            , long rootLoadToLevel
            , long rootClientId
            , long entityid
            , long root_id = default(long))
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
                        Opened = rootLoadToLevel > 0 ? (rootLoadToLevel == rootClientId && c.EntityTableId < nodeCatTableId) : c.EntityTableId < nodeCatTableId
                    },
                    Level = c.Level,
                    Children = c.SystemTableName.Equals("DEPARTMENT") ? null :
                    //c.EntityTableId >= nodeCatTableId ? c.Children :
                                                collection.GenerateTreeCustom(id_selector, parent_id_selector, nodeCatTableId, IsLookup, AllowedLevel, rootLoadToLevel, rootClientId, c.Id, id_selector(c))
                };
            }
        }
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
    }
}