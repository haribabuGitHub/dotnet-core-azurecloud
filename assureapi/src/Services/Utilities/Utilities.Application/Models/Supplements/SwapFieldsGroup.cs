// <copyright file="SwapFieldsControl.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// GroupSwapFields.
    /// </summary>
    [XmlRoot(ElementName = "group")]
    public class GroupSwapFields
    {
        /// <summary>
        ///  Gets or sets Control.
        /// </summary>
        [XmlElement(ElementName = "control")]
        public List<ControlSwapFields> Control { get; set; }

        /// <summary>
        ///  Gets or sets Name.
        /// </summary>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }
    }

}
