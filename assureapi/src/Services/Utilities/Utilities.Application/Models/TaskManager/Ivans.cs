// <copyright file="Ivans.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    public class Ivans : ViewModel
    {
        public Ivans()
        {
            this.TaskManager = new TaskManagers();
        }

        [XmlIgnore]
        public TaskManagers TaskManager { get; set; }

        /// <summary>
        /// Gets or Sets FromDate.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty]
        public string FromDate { get; set; }

        /// <summary>
        /// Gets or Sets FileFormat.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute] //sbose34 changes for RMA-100727
        public List<Codes> ActivityIds { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or Sets FromDate.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty]
        public string DiaryName { get; set; }

        /// <summary>
        /// Gets or Sets FileFormat.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute] //sbose34 changes for RMA-100727
        public List<Codes> NoteTypeIds { get; set; } = new List<Codes>();


        /// <summary>
        /// Gets or sets the view.
        /// </summary>
        /// <value>
        /// The option set view.
        /// </value>
        public dynamic View { get; set; }

        /// <summary>
        /// Gets or Sets _links.
        /// </summary>

        [JsonProperty(PropertyName = "_links")]
        public Dictionary<string, LinkObject> HalLinks { get; set; } = new Dictionary<string, LinkObject>();


        /// <summary>
        /// Gets or sets the is DateFormat.
        /// </summary>
        /// <value>
        /// The is DateFormat.
        /// </value>
        [XmlIgnore]
        public string DateFormat { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the is OptionSetName.
        /// </summary>
        /// <value>
        /// The is OptionSetName.
        /// </value>
        [XmlIgnore]
        [ImportOptionsetPropertyAttribute] 
        public string OptionSetName { get; set; } = string.Empty;
    }
}
