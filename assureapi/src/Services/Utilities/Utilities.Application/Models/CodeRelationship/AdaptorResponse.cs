// <copyright file="AdaptorResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.CodeRelationship
{
    using System.Xml.Serialization;

    /// <summary>
    /// AdaptorResponse.
    /// </summary>
    [XmlRoot(ElementName = "ResultMessage")]
    public class AdaptorResponse
    {
        /// <summary>
        /// Gets or sets .
        /// </summary>
        [XmlElement(ElementName = "MsgStatus")]
        public MsgStatus MsgStatus { get; set; }

        /// <summary>
        /// Gets or sets .
        /// </summary>
        [XmlElement(ElementName = "Document")]
        public Document Document { get; set; }
    }
}