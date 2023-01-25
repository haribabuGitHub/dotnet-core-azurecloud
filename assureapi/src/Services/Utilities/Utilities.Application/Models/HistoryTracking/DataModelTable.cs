// <copyright file="DataModelTable.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using System;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "Table")]
    public class DataModelTable : TreeNodeBase<DataModelColumn>
    {
        [XmlAttribute(AttributeName = "Track_FLAG")]
        public string Track_FLAG { get; set; }
        [XmlAttribute(AttributeName = "RequiredForReport_FLAG")]
        public string RequiredForReport_FLAG { get; set; }
        [XmlAttribute(AttributeName = "Icon")]
        public string Icon
        {
            get
            {
                if (RequiredForReport_FLAG.Equals("True"))
                {
                    return "material-icons mdi mdi-check-bold";
                }
                else
                {
                    return "material-icons mdi mdi-square-medium";
                }
            }
        }
    }
}