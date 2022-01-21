// <copyright file="ClaimBalancing.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;

    /// <summary>
    /// ClaimBalancing model class.
    /// </summary>
    public class ClaimBalancing
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ClaimBalancing"/> class.
        /// </summary>
        public ClaimBalancing()
        {
            this.PolicySystemList = new List<ListDataBindModel>();
            this.PolicySystemId = string.Empty;
            this.ClmBalanceDate = string.Empty;
            this.AdminLogin = string.Empty;
            this.AdminPassword = string.Empty;
            this.ClaimType = new Codes();
            this.ClaimTypeCodeId = string.Empty;
        }

        /// <summary>
        /// Gets or sets the policy system list.
        /// </summary>
        /// <value>
        /// The policy system list.
        /// </value>
        public List<ListDataBindModel> PolicySystemList { get; set; }

        /// <summary>
        /// Gets or sets the policy system identifier.
        /// </summary>
        /// <value>
        /// The policy system identifier.
        /// </value>
        public string PolicySystemId { get; set; }

        /// <summary>
        /// Gets or sets the CLM balance date.
        /// </summary>
        /// <value>
        /// The CLM balance date.
        /// </value>
        public string ClmBalanceDate { get; set; }

        /// <summary>
        /// Gets or sets the claim type code identifier.
        /// </summary>
        /// <value>
        /// The claim type code identifier.
        /// </value>
        public string ClaimTypeCodeId { get; set; }

        /// <summary>
        /// Gets or sets the type of the claim.
        /// </summary>
        /// <value>
        /// The type of the claim.
        /// </value>
        public Codes ClaimType { get; set; }

        /// <summary>
        /// Gets or sets the admin login.
        /// </summary>
        /// <value>
        /// The admin login.
        /// </value>
        public string AdminLogin { get; set; }

        /// <summary>
        /// Gets or sets the admin password.
        /// </summary>
        /// <value>
        /// The admin password.
        /// </value>
        public string AdminPassword { get; set; }
    }
}
