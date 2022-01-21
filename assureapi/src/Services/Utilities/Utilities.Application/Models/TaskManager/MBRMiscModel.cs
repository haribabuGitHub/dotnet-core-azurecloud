// <copyright file="MBRMiscModel.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using System.Data;

    /// <summary>
    /// MBR Class for Incoming Request.
    /// </summary>
    public class MBRMiscModel
    {
        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LOBModel> JurisdictionStates1 { get; set; }

        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LOBModel> EntityTableIds { get; set; }

        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LOBModel> PeopleTableIds { get; set; }

        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LOBModel> Entity_Category { get; set; }

        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LOBModel> JurisdictionStates2 { get; set; }

        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LOBModel> LOBCodes { get; set; }

        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LOBModel> ClaimStatus { get; set; }

        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LOBModel> ServiceCode { get; set; }

        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LOBModel> ClaimAjusterEx { get; set; }

        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LOBModel> OrgHier_To_Export { get; set; }

        /// <summary>
        /// Gets or sets the medical reserve.
        /// </summary>
        public List<LOBModel> LstmedReserve { get; set; }

        /// <summary>
        /// Gets or sets File Name.
        /// </summary>
        public string FileData { get; set; }

        /// <summary>
        /// Gets or sets the entity role.
        /// </summary>
        public string Claimlastrun { get; set; }

        /// <summary>
        /// Gets or sets the entity role.
        /// </summary>
        public string Entlastrun { get; set; }

        /// <summary>
        /// Gets or sets the non medical data.
        /// </summary>
        public List<LOBModel> LstotherReserve { get; set; }
    }
}