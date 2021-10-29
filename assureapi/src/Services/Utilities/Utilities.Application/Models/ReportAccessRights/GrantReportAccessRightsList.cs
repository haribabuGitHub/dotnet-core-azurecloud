// <copyright file="GrantReportAccessRightsList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ReportAccessRights
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "ReportsAccessList")]
    public class GrantReportAccessRightsList
    {
        /// <summary>
        /// Gets or sets Users.
        /// </summary>    
        [XmlElement(ElementName = "Users")]
        public List<GrantReportAccessRights> Users { get; set; }

        /// <summary>
        /// Gets or sets ReportsTM.
        /// </summary>        
        [XmlElement(ElementName = "ReportsTM")]
        public List<GrantReportAccessRights> ReportsTM { get; set; }
    }
}
