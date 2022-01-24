// <copyright file="MBRMiscModel.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;

    /// <summary>
    /// MBR Class for Incoming Request.
    /// </summary>
    public class MBbrMiscModel
    {
        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LobModel> JurisdictionStates1 { get; set; }

        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LobModel> EntityTableIds { get; set; }

        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LobModel> PeopleTableIds { get; set; }

        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LobModel> Entity_Category { get; set; }

        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LobModel> JurisdictionStates2 { get; set; }

        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LobModel> LOBCodes { get; set; }

        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LobModel> ClaimStatus { get; set; }

        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LobModel> ServiceCode { get; set; }

        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LobModel> ClaimAjusterEx { get; set; }

        /// <summary>
        /// Gets or sets the states.
        /// </summary>
        public List<LobModel> OrgHier_To_Export { get; set; }

        /// <summary>
        /// Gets or sets the medical reserve.
        /// </summary>
        public List<LobModel> LstmedReserve { get; set; }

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
        public List<LobModel> LstotherReserve { get; set; }
    }
}