// <copyright file="MBR.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    public class Mbr : ViewModel
    {
        public Mbr()
        {
            this.TaskManager = new TaskManagers();
            this.OptionSetName = string.Empty;            
            this.ExportDateOnUIForEntity = default;
            this.ExportFromDate = string.Empty;            
        }

        /// <summary>
        /// Gets or sets the admin login.
        /// </summary>
        /// <value>
        /// The admin login.
        /// </value>
        public string OptionSetName { get; set; }
        /// <summary>
        /// Gets or sets the admin password.
        /// </summary>
        /// <value>
        /// The admin password.
        /// </value>
        /// 
        #region MBR Extract Fields
        [XmlIgnore]
        public Codes ExportTypeA { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets the admin password.
        /// </summary>
        /// <value>
        /// The admin password.
        /// </value>
        public string ExportDateOnUIForEntity { get; set; }

        /// <summary>
        /// Gets or sets the admin password.
        /// </summary>
        /// <value>
        /// The admin password.
        /// </value>
        [XmlElement("ExportDateOnUI")]
        public string ExportFromDate { get; set; }

        /// <summary>
        /// Gets or sets the EntityCategory.
        /// </summary>
        /// <value>
        /// TheEntityCategory.
        /// </value>
        public string EntityCategory { get; set; }

        /// <summary>
        /// Gets or sets the EntityCPeopleTypeategory.
        /// </summary>
        /// <value>
        /// PeopleType.
        /// </value>
        [XmlElement("PeopleTableIds")]
        public string PeopleType { get; set; }

        /// <summary>
        /// Gets or sets the EntityType.
        /// </summary>
        /// <value>
        /// EntityType.
        /// </value>
        [XmlElement("EntityTableIds")]
        public string EntityType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Suffix].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Suffix]; otherwise, <c>false</c>.
        /// </value>
        
        [XmlElement("IncludeSuffix")]
        public bool IncludeSuffix { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Suffix].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Suffix]; otherwise, <c>false</c>.
        /// </value>
        /// 
        [XmlElement("UpdAllSuffixes")]
        public bool UpdAllSuffixes { get; set; }

        /// <summary>
        /// Gets or sets Bank Accounts.
        /// </summary>
        [XmlIgnore]
        public List<Codes> Entity_Category { get; set; } = new List<Codes>();
        /// <summary>
        /// Gets or sets Bank Accounts.
        /// </summary>
        [XmlIgnore]
        public List<Codes> PeopleTableIds { get; set; } = new List<Codes>();
        /// <summary>
        /// Gets or sets Bank Accounts.
        /// </summary>
        [XmlIgnore]
        public List<Codes> EntityTableIds { get; set; } = new List<Codes>();

        #endregion
        /// <summary>
        ///  Gets or sets Bank ServiceCodeA.
        /// </summary>
        public List<Codes> ServiceCodeA { get; set; } = new List<Codes>();

        /// <summary>
        ///  Gets or sets Bank DeptEid.
        /// </summary>
        public List<Codes> DeptEid { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets ClaimExportLastRunDate
        /// </summary>
        public string ClaimExportLastRunDate { get; set; }

        /// <summary>
        /// Gets or sets ExportDateOnUIForClaim
        /// </summary>
        public string ExportDateOnUIForClaim { get; set; }

        /// <summary>
        /// Gets or sets LOBCodeA
        /// </summary>
        public List<Codes> LOBCodeA { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets RemoveSSN
        /// </summary>
        public bool RemoveSSN { get; set; }

        /// <summary>
        /// Gets or sets ClaimStatusA
        /// </summary>
        public List<Codes> ClaimStatusA { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets ClaimAjusterA
        /// </summary>
        public List<Codes> ClaimAjusterA { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets OrganizationHirearchyA
        /// </summary>
        public List<Codes> OrganizationHirearchyA { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets TaskManager
        /// </summary>
        public TaskManagers TaskManager { get; set; }

        [XmlIgnore]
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
