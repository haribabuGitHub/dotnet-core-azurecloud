// <copyright file="ReserveTypes.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Utilities.Application.Models.Common;

    [XmlRoot(ElementName = "LossCodeMapping")]
    public class MappingReserveTypes : ViewModel
    {
        public MappingReserveTypes()
        {
            ReserveTypeList = new List<ComboItems>();
            ReserveTypeList.Add(new ComboItems { Label = string.Empty, Value = "-1" });
        }

        [XmlElement(ElementName = "CodeTypes")]
        public MappingCodeTypes Reserves { get; set; }

        public List<ComboItems> ReserveTypeList { get; set; }

        /// <summary>
        /// Reserve type identifier.
        /// </summary>
        public int ReserveType { get; set; }

        /// <summary>
        /// Reserve amount.
        /// </summary>
        public float ReserveAmount { get; set; }

        /// <summary>
        /// Coverage loss mapping row identifier.
        /// </summary>
        public int RowID { get; set; }

        public CaptionData CaptionData { get; set; }
    }
}
