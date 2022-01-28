// <copyright file="JobsRequestParam.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Newtonsoft.Json;

    /// <summary>
    /// JobsRequestParam.
    /// </summary>
    public class JobsRequestParam
    {
        /// <summary>
        /// Gets or sets the PrimaryCodeDesc.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the SecondaryCodeDesc.
        /// </summary>
        public string StartDateTime { get; set; }

        /// <summary>
        /// Gets or sets the EffectiveDate.
        /// </summary>
        public string EndDateTime { get; set; }

        /// <summary>
        /// Gets or sets the ExpirationDate.
        /// </summary>
        public string TaskName { get; set; }

        /// <summary>
        /// Gets or sets the TableId.
        /// </summary>
        /// <value>
        /// The Relationship Desc.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        ///  Gets or sets the ShortCode.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        ///  Gets or sets the RelationTypeId.
        /// </summary>
        public string NextRunDateTime { get; set; }

        /// <summary>
        ///  Gets or sets the RelationTypeCode.
        /// </summary>
        public string CronDescription { get; set; }

        /// <summary>
        ///  Gets or sets the Sort.
        /// </summary>
        [JsonProperty("_sort")]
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
