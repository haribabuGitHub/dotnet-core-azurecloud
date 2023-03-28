// <copyright file="WorkersCompTransList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>


namespace Utilities.Application.Models.WorkersCompTrans
{
    using System.Collections.Generic;
    /// <summary>
    /// The WorkersCompTransList Class.
    /// </summary>
    public class WorkersCompTransList : ViewModel
    {

        public WorkersCompTransList()
        {
            this.WCJurisdictionList = new List<WorkersCompTransOptions>();
            this.WCTransactionTypeList = new List<WorkersCompTransOptions>();
            this.WCBenefitTypeList = new List<WorkersCompTransOptions>();
            this.BenefitsList = new List<WorkersCompTransRow>();
        }
        /// <summary>
        /// Gets or sets the WCJurisdictionList List.
        /// </summary>
        /// <value>
        /// The WCJurisdictionList List.
        /// </value>
        public List<WorkersCompTransOptions> WCJurisdictionList { get; set; }

        /// <summary>
        /// Gets or sets the WCTransactionTypeList List.
        /// </summary>
        /// <value>
        /// The WCTransactionTypeList List.
        /// </value>
        public List<WorkersCompTransOptions> WCTransactionTypeList { get; set; }

        /// <summary>
        /// Gets or sets the WCBenefitTypeList List.
        /// </summary>
        /// <value>
        /// The WCBenefitTypeList List.
        /// </value>
        public List<WorkersCompTransOptions> WCBenefitTypeList { get; set;}

        /// <summary>
        /// Gets or sets the BenefitsList List.
        /// </summary>
        /// <value>
        /// The BenefitsList List.
        /// </value>
        public List<WorkersCompTransRow> BenefitsList { get; set; }
    }
}
