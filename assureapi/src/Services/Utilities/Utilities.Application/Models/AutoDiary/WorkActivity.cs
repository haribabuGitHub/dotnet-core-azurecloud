// <copyright file="WorkActivity.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Xml.Serialization;

    /// <summary>
    /// The WorkActivity Class.
    /// </summary>
    [XmlRoot(ElementName = "WorkActivity")]
    public class WorkActivity
    {
        /// <summary>
        /// Gets or sets WorkActivityLevelList.
        /// </summary>
        [XmlElement(ElementName = "WorkActivityLevelList")]
        public WorkActivityLevelList WorkActivityLevelList { get; set; }

        /// <summary>
        /// Gets or sets WorkActivityIdList.
        /// </summary>
        [XmlElement(ElementName = "WorkActivityIdList")]
        public string WorkActivityIdList { get; set; }

        /// <summary>
        /// Gets or sets WorkActivityNameList.
        /// </summary>
        [XmlElement(ElementName = "WorkActivityNameList")]
        public string WorkActivityNameList { get; set; }
    }



}
