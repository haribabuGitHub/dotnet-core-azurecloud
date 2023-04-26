// <copyright file="AvailableTemplateList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// AvailableTemplateList Class.
    /// </summary>
    [XmlRoot(ElementName = "AvailableTemplateList")]
    public class AvailableTemplateList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AvailableTemplateList"/> class.
        /// </summary>
        public AvailableTemplateList()
        {
            Template = new List<Template>();
        }

        /// <summary>
        /// Gets or sets the template.
        /// </summary>
        /// <value>
        /// The template.
        /// </value>
        [XmlElement(ElementName = "Template")]
        public List<Template> Template { get; set; }
    }
}
