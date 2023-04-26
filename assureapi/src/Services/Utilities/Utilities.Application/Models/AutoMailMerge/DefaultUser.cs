// <copyright file="DefaultUser.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Xml.Serialization;

    /// <summary>
    /// DefaultUser Class.
    /// </summary>
    [XmlRoot(ElementName = "DefaultUser")]
    public class DefaultUser
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultUser"/> class.
        /// </summary>
        public DefaultUser()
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
