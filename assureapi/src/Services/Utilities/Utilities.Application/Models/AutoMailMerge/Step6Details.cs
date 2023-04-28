// <copyright file="Step6Details.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    using Claims.Models;
    using System.Collections.Generic;

    /// <summary>
    /// Step6Details Class.
    /// </summary>
    public class Step6Details
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Step6Details"/> class.
        /// </summary>
        public Step6Details()
        {
            ClaimaintList = new List<Codes>();
            ExpertWitnessList = new List<Codes>();
            DefendantList = new List<Codes>();
            PersonInvolvedList = new List<Codes>();
        }

        /// <summary>
        /// Gets or sets the claimaint list.
        /// </summary>
        /// <value>
        /// The claimaint list.
        /// </value>
        public List<Codes> ClaimaintList { get; set; }

        /// <summary>
        /// Gets or sets the expert witness list.
        /// </summary>
        /// <value>
        /// The expert witness list.
        /// </value>
        public List<Codes> ExpertWitnessList { get; set; }

        /// <summary>
        /// Gets or sets the defendant list.
        /// </summary>
        /// <value>
        /// The defendant list.
        /// </value>
        public List<Codes> DefendantList { get; set; }

        /// <summary>
        /// Gets or sets the person involved list.
        /// </summary>
        /// <value>
        /// The person involved list.
        /// </value>
        public List<Codes> PersonInvolvedList { get; set; }

        /// <summary>
        /// Gets or sets the claimaint values.
        /// </summary>
        /// <value>
        /// The claimaint values.
        /// </value>
        public string ClaimaintValues { get; set; }

        /// <summary>
        /// Gets or sets the expert witness values.
        /// </summary>
        /// <value>
        /// The expert witness values.
        /// </value>
        public string ExpertWitnessValues { get; set; }

        /// <summary>
        /// Gets or sets the defendant values.
        /// </summary>
        /// <value>
        /// The defendant values.
        /// </value>
        public string DefendantValues { get; set; }

        /// <summary>
        /// Gets or sets the person involved values.
        /// </summary>
        /// <value>
        /// The person involved values.
        /// </value>
        public string PersonInvolvedValues { get; set; }

    }
}
