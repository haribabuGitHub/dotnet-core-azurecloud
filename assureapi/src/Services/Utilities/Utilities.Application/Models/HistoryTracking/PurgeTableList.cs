// <copyright file="PurgeTableList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "PurgeTableList")]
    public class PurgeTableList
    {

        [XmlElement(ElementName = "Table")]
        public List<PurgeTableNode> Table { get; set; }
    }
}
