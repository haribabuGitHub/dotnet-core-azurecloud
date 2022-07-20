// <copyright file="PolSysCodes.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.PolicyCodeMapping
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// PolSysCodes class.
    /// </summary>
    [XmlRoot(ElementName = "PolSysCodes")]
    public class PolSysCodes
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PolSysCodes"/> class.
        /// </summary>
        public PolSysCodes()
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