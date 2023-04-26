// <copyright file="SelectedTemplateList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// SelectedTemplateList Class.
    /// </summary>
    [XmlRoot(ElementName = "SelectedTemplateList")]
    public class SelectedTemplateList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SelectedTemplateList"/> class.
        /// </summary>
        public SelectedTemplateList()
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
