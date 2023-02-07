// <copyright file="HistoryTrackingTreeModel.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "Root")]
    public class HistoryTrackingTreeModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OshaReportsSetups"/> class.
        /// </summary>
        public HistoryTrackingTreeModel()
        {
            this.Options = new Options();
        }

        [XmlElement(ElementName = "Table")]
        public List<DataModelTable> Client { get; set; }

        public List<DataModelColumn> selectedColumns { get; set; }

        /// <summary>Gets or sets the options.</summary>
        /// <value>The options.</value>
        [JsonProperty("_options")]
        public Options Options { get; set; }
    }
}
