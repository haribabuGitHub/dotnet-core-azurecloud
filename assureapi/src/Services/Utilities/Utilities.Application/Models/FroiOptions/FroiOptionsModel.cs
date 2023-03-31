// <copyright file="FroiOptions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.FroiOptions
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    /// <summary>
    /// FroiOptions Model Class for Incoming Request.
    /// </summary>
    public class FroiOptionsModel: ViewModel
    {
        public FroiOptionsModel()
        {
            FroiOptionsGridList = new List<FroiOptionsGridList>();
            Embedded = new FroiOptionList();
        }
        public int OrgHierEntity { get; set; }

        [Mapping(rmARef = "/Document/FROI/GetValueForKey")]
        public string GetValueForKey { get; set; }

        [Mapping(rmARef = "/Document/FROI/SelOrgHier")]
        public Codes SelOrgHier { get; set; }

        [Mapping(rmARef = "/Document/FROI/JurisState")]
        public Codes JurisState { get; set; }

        [Mapping(rmARef = "/Document/FROI/RecordCount")]
        public int RecordCount { get; set; }

        [Mapping(rmARef = "/Document/FROI/Form")]
        public string Form { get; set; }       

        public List<FroiOptionsGridList> FroiOptionsGridList { get; set; }

        /// <summary>
        /// The IAIABCFunds list.
        /// </summary>
        [JsonProperty("_embedded")]
        public FroiOptionList Embedded { get; set; }

        public List<IDictionary<string, object>> OrgLevelList { get; set; }

        public List<IDictionary<string, object>> ReportDescriptionOptionsList { get; set; }

        public List<IDictionary<string, object>> ClaimsAdministratorOptionsList { get; set; }

        public List<IDictionary<string, object>> CarrierOptionsList { get; set; }

        public List<IDictionary<string, object>> ContactInformationOptionsList { get; set; }

        public List<IDictionary<string, object>> TitlePositionOptionsList { get; set; }

        public List<IDictionary<string, object>> SourcePreparerOptionsList { get; set; }

        public List<IDictionary<string, object>> AttachToClaimOptionsList { get; set; }

        public List<IDictionary<string, object>> PrintClaimNumberOptionsList { get; set; }

        public List<IDictionary<string, object>> ClaimNumberOptionsList { get; set; }

        public List<IDictionary<string, object>> PrintNCCIOptionsList { get; set; }

        public List<IDictionary<string, object>> SelectTPAOptionsList { get; set; }

        public List<IDictionary<string, object>> WorkLossOptionsList { get; set; }

        public List<IDictionary<string, object>> JurisdictionNebraskaOptionsList { get; set; }

        public List<IDictionary<string, object>> JurisdictionTennessesseOptionsList { get; set; }

        public List<IDictionary<string, object>> JurisdictionVirginiaOptionsList { get; set; }
    }
}
