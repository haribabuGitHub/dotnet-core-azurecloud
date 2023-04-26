// <copyright file="DefaultTemplateForFollowup.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Xml.Serialization;

    /// <summary>
    /// DefaultTemplateForFollowup Class.
    /// </summary>
    [XmlRoot(ElementName = "DefaultTemplateForFollowup")]
    public class DefaultTemplateForFollowup
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultTemplateForFollowup"/> class.
        /// </summary>
        public DefaultTemplateForFollowup()
        {
            Selectedname = string.Empty;
            Selectedid = string.Empty;
        }

        /// <summary>
        /// Gets or sets the selectedname.
        /// </summary>
        /// <value>
        /// The selectedname.
        /// </value>
        [XmlAttribute(AttributeName = "selectedname")]
        public string Selectedname { get; set; }

        /// <summary>
        /// Gets or sets the selectedid.
        /// </summary>
        /// <value>
        /// The selectedid.
        /// </value>
        [XmlAttribute(AttributeName = "selectedid")]
        public string Selectedid { get; set; }
    }
}
