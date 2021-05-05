// <copyright file="GlobalizationConfig.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.LocalizationSetup
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using Utilities.Application.Models;

    /// <summary>
    /// Global Configuration modal class.
    /// </summary>
    public class GlobalizationConfig : ViewModel
    {
        /// <summary>
        /// Gets or sets the Mask Direction options.
        /// </summary>
        /// <value>
        /// The Mask Direction options.
        /// </value>
        public List<RegionalFormat> RegionalFormatList { get; set; }
    }
}
