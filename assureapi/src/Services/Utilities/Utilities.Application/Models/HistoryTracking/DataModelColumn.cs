// <copyright file="DataModelColumn.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using System;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "Column")]
    public class DataModelColumn : TreeNodeBase<DataModelColumn>
    {
        [XmlAttribute(AttributeName = "PrimaryKey")]
        public string PrimaryKey { get; set; }
        [XmlAttribute(AttributeName = "Track_FLAG")]
        public string Track_FLAG { get; set; }
        [XmlAttribute(AttributeName = "RequiredForReport_FLAG")]
        public string RequiredForReport_FLAG { get; set; }
        [XmlAttribute(AttributeName = "Icon")]
        public string Icon
        {
            get
            {
                string icon;

                if (PrimaryKey.Equals("-1"))
                {
                    icon = "material-icons mdi mdi-key-outline";
                }
                else if (RequiredForReport_FLAG.Equals("True"))
                {
                    icon = "material-icons mdi mdi-check-bold";
                }
                else
                {
                    icon = "material-icons mdi mdi-square-medium-outline";
                }

                return icon;
            }
        }
    }
}
