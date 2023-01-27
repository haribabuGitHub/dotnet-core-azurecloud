// <copyright file="ClaimLetterSetup.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;
using System.Collections.Generic;
using Utilities.Application.Models.Common;

namespace Utilities.Application.Models.ClaimLetterSetup
{
    public class ClaimLetterSetup : ViewModel
    {
        /// <summary>
        /// Gets or sets IncAdjustersList.
        /// </summary>
        public List<SearchControlItem> IncAdjustersList { get; set; }

        /// <summary>
        /// Gets or sets ExcludedClaimTypesList.
        /// </summary>
        public List<Codes> ExcludedClaimTypesList { get; set; }

        /// <summary>
        /// Gets or sets AckClaimLetter.
        /// </summary>
        public List<ComboItems> AckClaimLetter { get; set; }

        /// <summary>
        /// Gets or sets AckClaimLetterValue.
        /// </summary>
        public string AckClaimLetterValue { get; set; }

        /// <summary>
        /// Gets or sets ClosedClaimLetter.
        /// </summary>
        public List<ComboItems> ClosedClaimLetter { get; set; }

        /// <summary>
        /// Gets or sets ClosedClaimLetterValue.
        /// </summary>
        public string ClosedClaimLetterValue { get; set; }

        /// <summary>
        /// Gets or sets ClaimStatusList.
        /// </summary>
        public List<Codes> ClaimStatusList { get; set; }

    }
}