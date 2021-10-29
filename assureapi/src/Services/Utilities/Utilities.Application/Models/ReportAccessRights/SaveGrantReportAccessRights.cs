// <copyright file="SaveGrantReportAccessRights.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ReportAccessRights
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "SaveGrantReportAccessRights")]
    public class SaveGrantReportAccessRights
    {
        /// <summary>
        /// Gets or sets Users.
        /// </summary>    
        [XmlElement(ElementName = "Users")]
        public string Users { get; set; }

        /// <summary>
        /// Gets or sets ReportsTM.
        /// </summary>        
        [XmlElement(ElementName = "ReportsTM")]
        public string ReportsTM { get; set; }
    }
}
