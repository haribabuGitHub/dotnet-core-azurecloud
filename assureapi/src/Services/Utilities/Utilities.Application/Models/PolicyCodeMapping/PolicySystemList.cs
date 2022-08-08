// <copyright file="PolicySystemList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.PolicyCodeMapping
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// PolicySystemList class.
    /// </summary>
    [XmlRoot(ElementName = "PolicySystemList")]
    public class PolicySystemList
    {

        /// <summary>
        /// Gets or sets the option.
        /// </summary>
        /// <value>
        /// The option.
        /// </value>
        [XmlElement(ElementName = "option")]
        public List<PolicySystemListOption> Option { get; set; }

        /// <summary>
        /// Gets or sets the no required field.
        /// </summary>
        /// <value>
        /// The no required field.
        /// </value>
        [XmlAttribute(AttributeName = "NoRequiredField")]
        public string NoRequiredField { get; set; }

        /// <summary>
        /// Gets or sets the claim event setting.
        /// </summary>
        /// <value>
        /// The claim event setting.
        /// </value>
        [XmlAttribute(AttributeName = "ClaimEventSetting")]
        public int ClaimEventSetting { get; set; }

        /// <summary>
        /// Gets or sets the point code identifier.
        /// </summary>
        /// <value>
        /// The point code identifier.
        /// </value>
        [XmlAttribute(AttributeName = "POINTCodeId")]
        public int POINTCodeId { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        [XmlText]
        public string Text { get; set; }
    }
}