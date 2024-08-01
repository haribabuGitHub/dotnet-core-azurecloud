// <copyright file="EdiUS.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    public class EdiUS : OptionSetCommonModel
    {
        public EdiUS()
        {
            this.TaskManager = new TaskManagers();
        }

        [XmlIgnore]
        public TaskManagers TaskManager { get; set; }

        /// <summary>
        /// Gets or set Claim Number.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]
        public string ClaimNumber { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets FileName.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets ExportType.
        /// </summary>
        [OptionsetPropertyAttribute]
        public Codes ExportType { get; set; }

        /// <summary>
        /// Gets or sets ExportCriteria.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string ExportCriteria { get; set; }

        ///<summary>
        ///Gets or Sets Export Criteria List.
        ///</summary>
        [OptionsetPropertyAttribute]
        public List<SubTaskType> ExportCriteriaList { get; set; } = new List<SubTaskType>();

        /// <summary>
        /// Gets or sets ProductionIndicator.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool TestExport { get; set; }

        ///<summary>
        ///Gets or Sets Export Previous Claims
        ///</summary>
        [OptionsetPropertyAttribute]
        public bool ExportPreviousClaims { get; set; } = false;

        ///<summary>
        ///Gets or Sets Use Supplemental Field
        ///</summary>
        [OptionsetPropertyAttribute]
        public bool UseSupplementalField { get; set; } = false;

        /// <summary>
        /// Gets or sets File format.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]
        public Codes FileFormat { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets From Date.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string FromDate { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets To Date.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string ToDate { get; set; } = string.Empty;

        ///<summary>
        ///Gets or Sets Export Criteria
        ///</summary>
        [OptionsetPropertyAttribute]
        public List<SubTaskType> DateCriteriaList { get; set; } = new List<SubTaskType>();

        /// <summary>
        /// Gets or Sets DateCriteria.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string SelectedDateCriteria { get; set; }

        /// <summary>
        /// Gets or sets Org Hierarchy.
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> SelectedOrgHierarchyList { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Claim Types.
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> SelectedClaimTypesList { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets States.
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> SelectedStatesList { get; set; } = new List<Codes>();

        [OptionsetPropertyAttribute]
        public DASupplementals DynamicSupplementals { get; set; }

    }

}
