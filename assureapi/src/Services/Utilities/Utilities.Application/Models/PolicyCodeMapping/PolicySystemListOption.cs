// <copyright file="PolicySystemListOption.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.PolicyCodeMapping
{
    using System.Xml.Serialization;

    /// <summary>
    /// PolicySystemListOption class.
    /// </summary>
    [XmlRoot(ElementName = "option")]
    public class PolicySystemListOption
    {

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [XmlAttribute(AttributeName = "value")]
        public int Value { get; set; }

        /// <summary>
        /// Gets or sets the type of the policy system.
        /// </summary>
        /// <value>
        /// The type of the policy system.
        /// </value>
        [XmlAttribute(AttributeName = "policy_system_type")]
        public int PolicySystemType { get; set; }

        /// <summary>
        /// Gets or sets the default policy flag.
        /// </summary>
        /// <value>
        /// The default policy flag.
        /// </value>
        [XmlAttribute(AttributeName = "default_policy_flag")]
        public int DefaultPolicyFlag { get; set; }

        /// <summary>
        /// Gets or sets the cf lc value.
        /// </summary>
        /// <value>
        /// The cf lc value.
        /// </value>
        [XmlAttribute(AttributeName = "cf_lc_value")]
        public string CfLcValue { get; set; }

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