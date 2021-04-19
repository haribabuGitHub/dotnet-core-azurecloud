// <copyright file="CodeRelationships.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// CodeRelationships Model Class.
    /// </summary>
    public class CodeRelationships : ViewModel
    {
        /// <summary>
        /// Gets or sets the Relationship Type List.
        /// </summary>
        /// <value>
        ///   The Relationship Type List.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/CodeRelationships/control[@name='lstRelationshipType']", RowNodeName = "label")]
        public List<Dictionary<string, object>> RelationshipTypeList { get; set; }

        /// <summary>
        /// Gets or sets the Selected RelationshipType.
        /// </summary>
        /// <value>
        ///   The Selected RelationshipType.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/CodeRelationships/control[@name='cboRelationshipType']")]
        public int RelationshipType { get; set; }

        /// <summary>
        /// Gets or sets the Relationship Sub Type List.
        /// </summary>
        /// <value>
        ///   The Relationship Sub Type List.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/CodeRelationships/control[@name='lstRelationshipSubType']", RowNodeName = "label")]
        public List<Dictionary<string, object>> RelationshipSubTypeList { get; set; }

        /// <summary>
        /// Gets or sets the Selected Relationship Sub Type.
        /// </summary>
        /// <value>
        ///   The Selected Relationship Sub Type.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/CodeRelationships/control[@name='cboRelationshipSubType']")]
        public int RelationshipSubType { get; set; }

        /// <summary>
        /// Gets or sets the Claim Type Code List.
        /// </summary>
        /// <value>
        ///   The Claim Code Type List.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/CodeRelationships/control[@name='lstClaimType']", RowNodeName = "label")]
        public List<Dictionary<string, object>> ClaimTypeCodeList { get; set; }

        /// <summary>
        /// Gets or sets the Selected ClaimType Code.
        /// </summary>
        /// <value>
        ///   The Selected ClaimType Code.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/CodeRelationships/control[@name='SelectedClaimType']")]
        public int SelectedClaimTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the Available LossComponents List.
        /// </summary>
        /// <value>
        ///   The Available LossComponents List.
        /// </value>
        [JsonIgnore]
        [Mapping(rmARef = "/Instance/Document/CodeRelationships/control[@name='lstComponentsCode']", RowNodeName = "option")]
        public List<Codes> ComponentsCodeList { get; set; }

        /// <summary>
        /// Gets or sets the Available LossComponents List.
        /// </summary>
        /// <value>
        ///   The Available LossComponents List.
        /// </value>
        public List<Codes> AvailableLossComponentsList { get; set; }

        /// <summary>
        /// Gets or sets the Related LossComponents List.
        /// </summary>
        /// <value>
        ///   The Related LossComponents List.
        /// </value>
        public List<Codes> RelatedLossComponentsList { get; set; }

        /// <summary>
        /// Gets or sets the Related LossComponents Ids.
        /// </summary>
        /// <value>
        ///   The Related LossComponents Ids.
        /// </value>
        [JsonIgnore]
        [Mapping(rmARef = "/Instance/Document/CodeRelationships/control[@name='txtRelatedComponents']")]
        public string RelatedLossComponentsIds { get; set; }

        /// <summary>
        /// Gets or sets Coverage To ReserveType ShortId.
        /// </summary>
        /// <value>
        ///   The Coverage To ReserveType ShortId.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/CodeRelationships/control[@name='cvgToRsvTypeShortId']")]
        public string CoverageToRsvTypeShortId { get; set; }

        /// <summary>
        /// Gets or sets Coverage To TransType ShortId.
        /// </summary>
        /// <value>
        ///   The Coverage To TransType ShortId.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/CodeRelationships/control[@name='cvgToTransTypeShortId']")]
        public string CoverageToTransTypeShortId { get; set; }

        /// <summary>
        /// Gets or sets MappingTo.
        /// </summary>
        public string MappingTo { get; set; }

        /// <summary>
        /// Gets or sets MappingWith.
        /// </summary>
        public string MappingWith { get; set; }

        /// <summary>
        /// Gets or sets RemoveComponents.
        /// </summary>
        [Mapping(rmARef = "/Instance/Document/CodeRelationships/control[@name='txtRemoveComponents']")]
        public string RemoveComponents { get; set; }

        /// <summary>
        /// Gets or sets AddComponents.
        /// </summary>
        [Mapping(rmARef = "/Instance/Document/CodeRelationships/control[@name='txtAddComponents']")]
        public string AddComponents { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets ClearPICache.
        /// </summary>
        [JsonIgnore]

        [Mapping(rmARef = "/Instance/Document/CodeRelationships/control[@name='ClearPICache']")]
        public bool IsClearPICache { get; set; }
    }
}
