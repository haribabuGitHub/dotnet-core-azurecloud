// <copyright file="CodeDetailsList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.PolicyCodeMapping
{
    using System.Collections.Generic;

    /// <summary>
    /// CodeDetailsList class.
    /// </summary>
    public class CodeDetailsList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CodeDetailsList"/> class.
        /// </summary>
        public CodeDetailsList()
        {
            MappedCodes = new List<MappedCodes>();
        }

        /// <summary>
        /// Gets or sets the mapped codes.
        /// </summary>
        /// <value>
        /// The mapped codes.
        /// </value>
        public List<MappedCodes> MappedCodes { get; set; }

    }
}