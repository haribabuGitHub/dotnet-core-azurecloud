// <copyright company="CSC" file="WIMSModel.cs">
// Copyright © 2017, CSC
// [Copyright]
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;

    /// <summary>
    /// WIMS Model Class for Incoming Request.
    /// </summary>
    public class WIMSModel
    {
        /// <summary>
        /// Gets or sets the Option Set ID.
        /// </summary>
        public string OptionsetId { get; set; }

        /// <summary>
        /// Gets or sets the Option set Name.
        /// </summary>
        public string OptionsetName { get; set; }

        /// <summary>
        /// Gets or sets File Name.
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets the From Date for Extract.
        /// </summary>
        public string FromDate { get; set; }

        /// <summary>
        /// Gets or sets the ToDate for the Extract.
        /// </summary>
        public string ToDate { get; set; }

        /// <summary>
        /// Gets or sets the LOB Selected Criteria.
        /// </summary>
        public int OptLOBCriteria { get; set; }

        /// <summary>
        /// Gets or sets the Organization Hierarchy Criteria.
        /// </summary>
        public int OptOrgHierCriteria { get; set; }

        /// <summary>
        /// Gets or sets the List of Selected LOB.
        /// </summary>
        public List<LOBModel> ListSelectedLob { get; set; }

        /// <summary>
        /// Gets or sets the List of Organization Hierarchy.
        /// </summary>
        public LOBModel ListSelectedOrgHier { get; set; }

        /// <summary>
        /// Gets or sets the Claim Search Criteria.
        /// </summary>
        public int OptClaimSearchCriteria { get; set; }
    }
}