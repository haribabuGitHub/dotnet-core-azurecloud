// <copyright file="SupplementalsIndexResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// OptionSuppIndexResponse.
    /// </summary>
    public class OptionSuppIndexResponse
    {
        /// <summary>
        /// Gets or sets Index value.
        /// </summary>
        public string Value { get; set; }

        [XmlText]
        public string Text { get; set; }
    }


}
