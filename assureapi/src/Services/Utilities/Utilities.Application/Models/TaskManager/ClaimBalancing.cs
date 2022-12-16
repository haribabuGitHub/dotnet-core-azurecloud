// <copyright file="ClaimBalancing.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    /// <summary>
    /// Claim Balancing.
    /// </summary>
    public class ClaimBalancing : ViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ClaimBalancing"/> class.
        /// </summary>
        public ClaimBalancing()
        {
            this.TaskManager = new TaskManagers();
            this.ClmBalanceDate = string.Empty;
            this.AdminLogin = string.Empty;
            this.AdminPassword = string.Empty;
            this.RowsPerSheet = default;
            this.ShowClosedClaimsInGrey = false;
            this.OnlyOOBSheetNoPull = false;
            this.ExcludeMasterCo = false;
            this.BatchSize = default;
            this.AdditionalEmailId = string.Empty;
            this.ClaimBalancingClaimType = new Codes();
            this.PolicySystemsClaimsBalancing = string.Empty;
            this.PolicySystemsClaimsBalancingList = new List<TaskType>();


        }

        /// <summary>
        /// Gets or sets the Policy Systems ClaimsBalancingList.
        /// </summary>
        /// <value>
        /// The Policy Systems ClaimsBalancingList.
        /// </value>
        public List<TaskType> PolicySystemsClaimsBalancingList { get; set; }

        /// <summary>
        /// Gets or sets the ClmBalanceDate.
        /// </summary>
        /// <value>
        /// The ClmBalanceDate.
        /// </value>
        public string ClmBalanceDate { get; set; }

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


        /// <summary>
        /// Gets or sets the RowsPerSheet.
        /// </summary>
        /// <value>
        /// The RowsPerSheet.
        /// </value>
        public int RowsPerSheet { get; set; }


        /// <summary>
        /// Gets or sets the PolicySystemsClaimsBalancing.
        /// </summary>
        /// <value>
        /// The PolicySystemsClaimsBalancing.
        /// </value>
        public string PolicySystemsClaimsBalancing { get; set; }

        /// <summary>
        /// Gets or sets the TaskManager.
        /// </summary>
        /// <value>
        /// The TaskManager.
        /// </value>
        public TaskManagers TaskManager { get; set; }
		
		 /// <summary>
        /// Gets or Sets ClaimBalancingClaimType.
        /// </summary>
        public Codes ClaimBalancingClaimType { get; set; }

        /// <summary>
        /// Gets or Sets ClaimBalancingClaimType.
        /// </summary>
        public string ClaimType { get; set; }

        /// <summary>
        /// Gets or sets the ShowClosedClaimsInGrey.
        /// </summary>
        /// <value>
        /// The ShowClosedClaimsInGrey.
        /// </value>
        public bool ShowClosedClaimsInGrey { get; set; }

        /// <summary>
        /// Gets or sets the OnlyOOBSheetNoPull.
        /// </summary>
        /// <value>
        /// The OnlyOOBSheetNoPull.
        /// </value>
        public bool OnlyOOBSheetNoPull { get; set; }

        /// <summary>
        /// Gets or sets the ExcludeMasterCo.
        /// </summary>
        /// <value>
        /// The ExcludeMasterCo.
        /// </value>
        public bool ExcludeMasterCo { get; set; }

        /// <summary>
        /// Gets or sets the BatchSize.
        /// </summary>
        /// <value>
        /// The BatchSize.
        /// </value>
        public int BatchSize { get; set; }


        /// <summary>
        /// Gets or sets the AdditionalEmailId.
        /// </summary>
        /// <value>
        /// The AdditionalEmailId.
        /// </value>
        public string AdditionalEmailId { get; set; }

        [JsonProperty(PropertyName = "_links")]
        public Dictionary<string, LinkObject> HalLinks { get; set; } = new Dictionary<string, LinkObject>();

        /// <summary>
        /// Gets or sets the view.
        /// </summary>
        /// <value>
        /// The option set view.
        /// </value>
        public dynamic View { get; set; }
    }
}
