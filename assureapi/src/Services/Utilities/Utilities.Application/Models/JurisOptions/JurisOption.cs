// <copyright file="JurisOption.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.JurisOptions
{
    using Claims.Models;
    using Utilities.Application.Models.Common;

    public class JurisOption: ViewModel
    {
        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/Key")]
        public string Key { get; set; }

        public int OrgHierEntity { get; set; }

        public string Entity { get; set; }

        public string OrgLevel { get; set; }

        public string Jurisdiction { get; set; }

        public bool AllOrg { get; set; }

        public bool AllJuris { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/SelOrgHier")]
        public Codes SelOrgHier { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/JurisState")]
        public Codes JurisState { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/Description")]
        public int Description { get; set; }

        public string DescriptionText { get; set; }        

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/ClaimAdministrator")]
        public int ClaimAdministrator { get; set; }

        public string ClaimAdministratorText { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/ClAdmOrgLvl")]
        public string ClAdmOrgLvl { get; set; }
      
        public SearchControlItem ClAdmTPAEID { get; set; }

        public SearchControlItem ClAdmDefEID { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/Carrier")]
        public int Carrier { get; set; }

        public string CarrierText { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/CarrierOrgLevel")]
        public string CarrierOrgLevel { get; set; }
        
        public SearchControlItem CarrierDefEID { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/CheckStatusOpt")]
        public int CheckStatusOpt { get; set; }

        public string CheckStatusOptText { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/ContactInfo")]
        public int ContactInfo { get; set; }

        public string ContactInfoText { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/UseTitle")]
        public int UseTitle { get; set; }

        public string UseTitleText { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/PreparerInfo")]
        public int PreparerInfo { get; set; }

        public string PreparerInfoText { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/AttachToClaim")]
        public int AttachToClaim { get; set; }

        public string AttachToClaimText { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/PrintClaimNum")]
        public int PrintClaimNum { get; set; }

        public string PrintClaimNumText { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/CarrClmNumOpt")]
        public int CarrClmNumOpt { get; set; }

        public string CarrClmNumOptText { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/PrintNCCI")]
        public int PrintNCCI { get; set; }

        public string PrintNCCIText { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/EmployerLevel")]
        public int EmployerLevel { get; set; }

        public string EmployerLevelText { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/TpaUseOpt")]
        public int TpaUseOpt { get; set; }

        public string TpaUseOptText { get; set; }
       
        public SearchControlItem FROITPAEID { get; set; }
        
        public SearchControlItem TPAEID { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/WorkLoss")]
        public int WorkLoss { get; set; }

        public string WorkLossText { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/NEParentOption")]
        public int NEParentOption { get; set; }

        public string NEParentOptionText { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/NEOrgHier")]
        public string NEOrgHier { get; set; }

        public SearchControlItem NEDefID { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/TNParentOption")]
        public int TNParentOption { get; set; }

        public string TNParentOptionText { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/TNOrgHier")]
        public string TNOrgHier { get; set; }

        public SearchControlItem TNDefID { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/VAParentOption")]
        public int VAParentOption { get; set; }

        public string VAParentOptionText { get; set; }

        [Mapping(rmARef = "/Document/Juris/JURISOptionsRowList/listrow/VAOrgHier")]
        public string VAOrgHier { get; set; }

        public SearchControlItem VADefID { get; set; }

    }
}
