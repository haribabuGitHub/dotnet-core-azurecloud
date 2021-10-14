// <copyright file="LeavePlanList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.LeavePlan
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Claims.Models;
    using Newtonsoft.Json;
    using Utilities.Application.Models;
    using Options = Options;

    [XmlRoot(ElementName = "LeavePlanList")]
    public class LeavePlanList
    {
        /// <summary>
        /// Gets or sets LeavePlansList.
        /// </summary>
        [XmlElement(ElementName = "listrow")]
        public List<LeavePlan> LeavePlansList { get; set; }

        /// <summary>
        /// Gets or sets link options.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
        
        /// <summary>
        /// Plan id
        /// </summary>
        public int PlanId { get; set; }
    }
}
