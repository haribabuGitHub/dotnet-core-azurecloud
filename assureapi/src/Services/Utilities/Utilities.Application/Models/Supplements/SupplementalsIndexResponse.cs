// <copyright file="SupplementalsIndexResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// SupplementalsIndexResponse.
    /// </summary>
    [XmlRoot(ElementName = "form")]
    public class SupplementalsIndexResponse
    {
        private List<CodeType> objCodes = new List<CodeType>();

        public List<CodeType> Codes
        {
            get
            {
                return objCodes;
            }
            set
            {
                objCodes = value;
            }
        }
        /// <summary>
        /// Gets or sets Group.
        /// </summary>
        [XmlElement(ElementName = "group")]
        public GroupSuppIndex Group { get; set; }
    }

}
