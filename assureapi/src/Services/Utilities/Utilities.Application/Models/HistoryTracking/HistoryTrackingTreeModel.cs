// <copyright file="HistoryTrackingTreeModel.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "Root")]
    public class HistoryTrackingTreeModel
    {
        [XmlElement(ElementName = "Table")]
        public List<DataModelTable> Client { get; set; }

        public List<DataModelColumn> selectedColumns { get; set; }
    }
}
