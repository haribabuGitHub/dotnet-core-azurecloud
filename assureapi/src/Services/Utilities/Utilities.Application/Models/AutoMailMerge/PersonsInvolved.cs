// <copyright file="AutoMailMergeHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    using Claims.Models;
    using System.Collections.Generic;

    /// <summary>
    /// PersonsInvolved Class.
    /// </summary>
    public class PersonsInvolved
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PersonsInvolved"/> class.
        /// </summary>
        public PersonsInvolved()
        {
			Codes = new List<Codes>();

		}

        /// <summary>
        /// Gets or sets the codes.
        /// </summary>
        /// <value>
        /// The codes.
        /// </value>
        public List<Codes> Codes { get; set; }
    }
}
