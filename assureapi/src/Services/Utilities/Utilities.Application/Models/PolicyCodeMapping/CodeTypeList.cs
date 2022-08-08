// <copyright file="CodeTypeList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.PolicyCodeMapping
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// CodeTypeList class.
    /// </summary>
    [XmlRoot(ElementName = "CodeTypes")]
    public class CodeTypeList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CodeTypeList"/> class.
        /// </summary>
        public CodeTypeList()
        {
            Option = new List<ListOption>();
        }

        /// <summary>
        /// Gets or sets the option.
        /// </summary>
        /// <value>
        /// The option.
        /// </value>
        [XmlElement(ElementName = "option")]
        public List<ListOption> Option { get; set; }
    }
}