// <copyright file="DataModelColumnRoot.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "Root")]
    public class DataModelColumnRoot
    {
        [XmlElement(ElementName = "Column")]
        public List<DataModelColumn> Children { get; set; }
    }
}
