// <copyright file="GrantReportAccessRights.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ReportAccessRights
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "ReportsAccess")]
    public class GrantReportAccessRights
    {
        /// <summary>
        /// Gets or sets Value.
        /// </summary>        
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets Label.
        /// </summary>        
        public string Label { get; set; }
    }
}


