// <copyright file="PolicySystemTypeDetailList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.PolicyCodeMapping
{
    using System.Collections.Generic;
    using Utilities.Application.Models.Common;
    public class PolicySystemTypeDetailList
    {
        public PolicySystemTypeDetailList()
        {
            CodeTypeList = new List<ComboItems>();
            ClaimTypesList = new List<ComboItems>();
        }

        /// <summary>
        /// Gets or sets the Code Type list.
        /// </summary>
        /// <value>
        /// Code Type List list.
        /// </value>
        public List<ComboItems> CodeTypeList { get; set; }

        /// <summary>
        /// Gets or sets the Claim Types list.
        /// </summary>
        /// <value>
        /// Claim Types list.
        /// </value>
        public List<ComboItems> ClaimTypesList { get; set; }
    }
}
