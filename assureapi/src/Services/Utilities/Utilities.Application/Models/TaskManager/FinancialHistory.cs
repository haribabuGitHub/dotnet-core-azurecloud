// <copyright file="FinancialHistory.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class FinancialHistory : ViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FinancialHistory"/> class.
        /// </summary>
        public FinancialHistory()
        {
            this.TaskManager = new TaskManagers();
            this.UserArguments = string.Empty;
            this.ZeroBasedFinHist = string.Empty;
            this.ReCreateFinHist = string.Empty;
            this.ClaimBasedFinHist = string.Empty;
            this.EventBasedFinHist = string.Empty;
        }

        /// <summary>
        /// Gets or sets the TaskManager.
        /// </summary>
        /// <value>
        /// The TaskManager.
        /// </value>
        public TaskManagers TaskManager;

        /// <summary>
        /// Gets or sets the user arguments.
        /// </summary>
        /// <value>
        /// The user arguments.
        /// </value>
        [JsonIgnore]
        public string UserArguments { get; set; }

        /// <summary>
        /// Gets or sets the zero based fin hist.
        /// </summary>
        /// <value>
        /// The zero based fin hist.
        /// </value>
        public string ZeroBasedFinHist { get; set; }

        /// <summary>
        /// Gets or sets the re create fin hist.
        /// </summary>
        /// <value>
        /// The re create fin hist.
        /// </value>
        public string ReCreateFinHist { get; set; }

        /// <summary>
        /// Gets or sets the claim based fin hist.
        /// </summary>
        /// <value>
        /// The claim based fin hist.
        /// </value>
        public string ClaimBasedFinHist { get; set; }

        /// <summary>
        /// Gets or sets the event based fin hist.
        /// </summary>
        /// <value>
        /// The event based fin hist.
        /// </value>
        public string EventBasedFinHist { get; set; }

        //[JsonProperty("_options")]
        //public Options Options { get; set; } = new Options();

        [JsonProperty(PropertyName = "_links")]
        public Dictionary<string, LinkObject> HalLinks { get; set; } = new Dictionary<string, LinkObject>();
        
    }
    public class LinkObject
    {
        public LinkObject(string href)
        {
            this.Href = href;
        }
        public string Href { get; set; }
    }
    public class HalOptions
    {
        /// <summary>
        /// Create the options class instance.
        /// </summary>
        /// <param name="links"></param>
        public HalOptions(List<Claims.Models.Link> links)
        {
            this.Links = links;
        }
        /// <summary>
        /// List of links for related object.
        /// </summary>
        public List<Claims.Models.Link> Links { get; set; }

        /// <summary>
        /// The schema of resource.
        /// </summary>
        public object properties { get; set; }

        /// <summary>
        /// The resource title.
        /// </summary>
        public string Title { get; set; }

        public bool ShouldSerializeproperties()
        {
            return !(this.properties is null);
        }

        public bool ShouldSerializeTitle()
        {
            return !string.IsNullOrEmpty(this.Title);
        }
    }
}
