// <copyright file="CodeRelationshipModel.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.NcciStates
{
    using Claims.Models;
    using System.Collections.Generic;

    /// <summary>
    /// CodeRelationshipModel.
    /// </summary>
    public class CodeRelationshipModel
    {
        /// <summary>
        /// Gets or sets the rowId.
        /// </summary>
        /// <value>
        /// The rowId.
        /// </value>
        public int RowId { get; set; }

        /// <summary>
        /// Gets or sets the Relationship id.
        /// </summary>
        /// <value>
        /// The RelationshipType Id.
        /// </value>
        public int RelationshipTypeId { get; set; }

        /// <summary>
        /// Gets or sets the RelationshipSub id.
        /// </summary>
        /// <value>
        /// The RelationshipSubType Id.
        /// </value>
        public int RelationshipSubTypeId { get; set; }

        /// <summary>
        /// Gets or sets the primaryCodeId.
        /// </summary>
        /// <value>
        /// The primaryCodeId.
        /// </value>
        public int PrimaryCodeId { get; set; }

        /// <summary>
        /// Gets or sets the primaryCodeId.
        /// </summary>
        /// <value>
        /// The primaryCodeId.
        /// </value>
        public string PrimaryCode { get; set; }

        /// <summary>
        /// Gets or sets the primaryCodeIds.
        /// </summary>
        /// <value>
        /// The primaryCodeIds.
        /// </value>
        public List<Codes> PrimaryCodeIds { get; set; }

        /// <summary>
        /// Gets or sets the NCCICodes.
        /// </summary>
        /// <value>
        /// The NCCICodes.
        /// </value>
        public Codes NCCICodes { get; set; }

        /// <summary>
        /// Gets or sets the StateCodes.
        /// </summary>
        /// <value>
        /// The StateCodes.
        /// </value>
        public Codes StateCodes { get; set; }

        /// <summary>
        /// Gets or sets the primaryCodeDesc.
        /// </summary>
        /// <value>
        /// The primaryCodeDesc.
        /// </value>
        public string PrimaryCodeDesc { get; set; }

        /// <summary>
        /// Gets or sets the primaryShortCode.
        /// </summary>
        /// <value>
        /// The primaryShortCode.
        /// </value>
        public string PrimaryShortCode { get; set; }

        /// <summary>
        /// Gets or sets the secondaryCodeId.
        /// </summary>
        /// <value>
        /// The secondaryCodeId.
        /// </value>
        public int SecondaryCodeId { get; set; }

        /// <summary>
        /// Gets or sets the secondaryCodeId.
        /// </summary>
        /// <value>
        /// The secondaryCodeId.
        /// </value>
        public string SecondaryCode { get; set; }

        /// <summary>
        /// Gets or sets the secondaryCodeIds.
        /// </summary>
        /// <value>
        /// The secondaryCodeIds.
        /// </value>
        public List<Codes> SecondaryCodeIds { get; set; }

        /// <summary>
        /// Gets or sets the secondaryCodeDesc.
        /// </summary>
        /// <value>
        /// The secondaryCodeDesc.
        /// </value>
        public string SecondaryCodeDesc { get; set; }

        /// <summary>
        /// Gets or sets the secondaryShortCode.
        /// </summary>
        /// <value>
        /// The secondaryShortCode.
        /// </value>
        public string SecondaryShortCode { get; set; }

        /// <summary>
        /// Gets or sets the effectiveDate.
        /// </summary>
        /// <value>
        /// The effectiveDate.
        /// </value>
        public string EffectiveDate { get; set; }

        /// <summary>
        /// Gets or sets the expirationDate.
        /// </summary>
        /// <value>
        /// The expirationDate.
        /// </value>
        public string ExpirationDate { get; set; }

        /// <summary>
        /// Gets or sets the allStateFlag.
        /// </summary>
        /// <value>
        /// The allStateFlag.
        /// </value>
        public bool AllState { get; set; }

        /// <summary>
        /// Gets or sets the secondaryToPrimary.
        /// </summary>
        /// <value>
        /// The secondaryToPrimary.
        /// </value>
        public bool SecondaryToPrimary { get; set; }

        /// <summary>
        /// Gets or sets the NcciMapping.
        /// </summary>
        /// <value>
        /// The NcciMapping.
        /// </value>
        public string NcciMapping { get; set; }
    }
}
