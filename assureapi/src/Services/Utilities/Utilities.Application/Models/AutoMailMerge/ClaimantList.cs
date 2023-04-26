// <copyright file="ClaimantList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// ClaimantList Class.
    /// </summary>
    [XmlRoot(ElementName = "ClaimantList")]
    public class ClaimantList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ClaimantList"/> class.
        /// </summary>
        public ClaimantList()
        {
            Option = new List<Option2>();
            Codes = new List<Codes>();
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
