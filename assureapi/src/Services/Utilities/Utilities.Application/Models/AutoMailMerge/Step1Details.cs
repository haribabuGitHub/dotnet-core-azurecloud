// <copyright file="AutoMailMergeHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Collections.Generic;
    using Utilities.Application.Models.Common;

    /// <summary>
    /// AutoMailMergeHelper Class.
    /// </summary>
    public class Step1Details
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Step1Details"/> class.
        /// </summary>
        public Step1Details()
        {
            AutoMailMergeTemplate = new List<ComboItems>();
        }

        /// <summary>
        /// Gets or sets the automatic mail merge date.
        /// </summary>
        /// <value>
        /// The automatic mail merge date.
        /// </value>
        public string AutoMailMergeDate { get; set; }

        /// <summary>
        /// Gets or sets the automatic mail merge template.
        /// </summary>
        /// <value>
        /// The automatic mail merge template.
        /// </value>
        public List<ComboItems> AutoMailMergeTemplate { get; set; }

    }
}
