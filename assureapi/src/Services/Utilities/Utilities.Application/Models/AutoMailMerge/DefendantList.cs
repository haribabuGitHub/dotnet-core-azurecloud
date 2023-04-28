// <copyright file="DefendantList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// DefendantList Class.
    /// </summary>
    [XmlRoot(ElementName = "DefendantList")]
    public class DefendantList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DefendantList"/> class.
        /// </summary>
        public DefendantList()
        {
            Codes = new List<Codes>();
            Option = new List<Option2>();
        }

        /// <summary>
        /// Gets or sets the option.
        /// </summary>
        /// <value>
        /// The option.
        /// </value>
        [XmlElement(ElementName = "Option")]
        public List<Option2> Option { get; set; }

        /// <summary>
        /// Gets or sets the codes.
        /// </summary>
        /// <value>
        /// The codes.
        /// </value>
        public List<Codes> Codes { get; set; }

    }
}
