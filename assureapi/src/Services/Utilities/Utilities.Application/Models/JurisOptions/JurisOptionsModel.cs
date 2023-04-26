// <copyright file="JurisOptionsModel.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.JurisOptions
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;   
    using Utilities.Application.Models.FroiOptions;

    public class JurisOptionsModel : ViewModel
    {
        public JurisOptionsModel()
        {
            JurisOptionsGridList = new List<FroiOptionsGridList>();
            Embedded = new FroiOptionList();
        }

        public List<FroiOptionsGridList> JurisOptionsGridList { get; set; }

        public int OrgHierEntity { get; set; }

        [Mapping(rmARef = "/Document/Juris/GetValueForKey")]
        public string GetValueForKey { get; set; }

        [Mapping(rmARef = "/Document/Juris/SelOrgHier")]
        public Codes SelOrgHier { get; set; }

        [Mapping(rmARef = "/Document/Juris/JurisState")]
        public Codes JurisState { get; set; }

        [Mapping(rmARef = "/Document/Juris/RecordCount")]
        public int RecordCount { get; set; }

        [Mapping(rmARef = "/Document/Juris/Form")]
        public string Form { get; set; }

        /// <summary>
        /// The IAIABCFunds list.
        /// </summary>
        [JsonProperty("_embedded")]
        public FroiOptionList Embedded { get; set; }

        public List<IDictionary<string, object>> OrgLevelList { get; set; }

        public List<IDictionary<string, object>> ReportDescriptionOptionsList { get; set; }
              
        public List<IDictionary<string, object>> ClaimNumberOptionsList { get; set; }
               
        public List<IDictionary<string, object>> ClaimsAdministratorOptionsList { get; set; }
               
        public List<IDictionary<string, object>> CarrierOptionsList { get; set; }

        public List<IDictionary<string, object>> SourcePreparerOptionsList { get; set; }

        public List<IDictionary<string, object>> FinancialReportingOptionsList { get; set; }
               
        public List<IDictionary<string, object>> AttachToClaimOptionsList { get; set; }
               
        public List<IDictionary<string, object>> SelectTPAOptionsList { get; set; }
    }

}
