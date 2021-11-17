// <copyright file="NcciStateRequestParam.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.NcciStates
{
    using Newtonsoft.Json;

    /// <summary>
    /// NcciStateRequestParam.
    /// </summary>
    public class NcciStateRequestParam
    {
        /// <summary>
        /// Gets or sets the PrimaryCodeDesc.
        /// </summary>
        public string PrimaryCodeDesc { get; set; }

        /// <summary>
        /// Gets or sets the SecondaryCodeDesc.
        /// </summary>
        public string SecondaryCodeDesc { get; set; }

        /// <summary>
        /// Gets or sets the EffectiveDate.
        /// </summary>
        public string EffectiveDate { get; set; }

        /// <summary>
        /// Gets or sets the ExpirationDate.
        /// </summary>
        public string ExpirationDate { get; set; }

        /// <summary>
        /// Gets or sets the TableId.
        /// </summary>
        /// <value>
        /// The Relationship Desc.
        /// </value>
        public string TableId { get; set; }

        /// <summary>
        ///  Gets or sets the ShortCode.
        /// </summary>
        public string ShortCode { get; set; }

        /// <summary>
        ///  Gets or sets the RelationTypeId.
        /// </summary>
        public string RelationTypeId { get; set; }

        /// <summary>
        ///  Gets or sets the RelationTypeCode.
        /// </summary>
        public string RelationTypeCode { get; set; }

        /// <summary>
        ///  Gets or sets the RelationTypeDesc.
        /// </summary>
        public string RelationTypeDesc { get; set; }

        /// <summary>
        ///  Gets or sets the Sort.
        /// </summary>
        public string Sort { get; set; }

        /// <summary>
        ///  Gets or sets the SortColumn.
        /// </summary>
        [JsonIgnore]
        public string SortColumn { get; set; }

        /// <summary>
        ///  Gets or sets the SortOrder.
        /// </summary>
        [JsonIgnore]
        public string SortOrder { get; set; }

        /// <summary>
        ///  Gets or sets the Num.
        /// </summary>
        [JsonProperty("_num")]
        public int Num { get; set; }

        /// <summary>
        ///  Gets or sets the Start.
        /// </summary>
        [JsonProperty("_start")]
        public int Start { get; set; }
    }
}
