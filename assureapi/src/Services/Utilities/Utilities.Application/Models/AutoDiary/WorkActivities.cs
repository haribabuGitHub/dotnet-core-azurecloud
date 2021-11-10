// <copyright file="WorkActivities.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Collections.Generic;
using System.Xml.Serialization;

namespace Utilities.Application.Models.AutoDiary
{
    /// <summary>
    /// WorkActivities.
    /// </summary>
    [XmlRoot(ElementName = "WorkActivities")]
    public class WorkActivities
    {
        /// <summary>
        /// Gets or sets Activity.
        /// </summary>
        [XmlElement(ElementName = "activity")]
        public List<Activity> Activity { get; set; }

        /// <summary>
        /// Gets or sets Diaryid.
        /// </summary>
        [XmlAttribute(AttributeName = "diaryid")]
        public int Diaryid { get; set; }

        /// <summary>
        /// Gets or sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }
}
