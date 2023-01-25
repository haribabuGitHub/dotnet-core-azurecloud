// <copyright file="HistoryTrackingView.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "Root")]
    public class HistoryTrackingView
    {
        [XmlElement(ElementName = "Table")]
        public List<HistoryTrackingTables> Tables { get; set; }
    }
}
