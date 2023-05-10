// <copyright file="GeneralSystemParameter.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// GeneralSystemParameter Model Class.
    /// </summary>
    public class GeneralSystemParameter : ViewModel
    {
        /// <summary>
        /// Gets or sets the edit level.
        /// </summary>
        /// <value>
        /// The edit level.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='EditLevel']")]
        public string EditLevel { get; set; }

        /// <summary>
        /// Gets or sets claim letter setup.
        /// </summary>
        /// <value>
        /// The claim letter setup.
        /// </value>
        public ClaimLetterSetup.ClaimLetterSetup ClaimLetterSetup { get; set; }

        /// <summary>
        /// Gets or sets the hierarchy level values.
        /// </summary>
        /// <value>
        /// The hierarchy level values.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/HierarchyLevelValues")]
        public string HierarchyLevelValues { get; set; }

        /// <summary>
        /// Gets or sets the selected claim link.
        /// </summary>
        /// <value>
        /// The selected claim link.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SelectedClaimLink")]
        public int SelectedClaimLink { get; set; }

        /// <summary>
        /// Gets or sets the row identifier.
        /// </summary>
        /// <value>
        /// The row identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='RowId']")]
        public string RowId { get; set; }

        /// <summary>
        /// Gets or sets the ev prefix.
        /// </summary>
        /// <value>
        /// The ev prefix.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EvPrefix']")]
        public string EvPrefix { get; set; }

        /// <summary>
        /// Gets or sets the ev caption level.
        /// </summary>
        /// <value>
        /// The ev caption level.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EvCaptionLevel']")]
        public int EvCaptionLevel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether include event year.
        /// </summary>
        /// <value>
        /// The ev include year flag.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EvIncludeYearFlag']")]
        public bool EvIncludeYearFlag { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether automatic select policy.
        /// </summary>
        /// <value>
        /// The automatic select policy.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AutoSelectPolicy']")]
        public bool AutoSelectPolicy { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether automatic number veh.
        /// </summary>
        /// <value>
        /// The automatic number veh.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AutoNumberVeh']")]
        public bool AutoNumberVeh { get; set; }

        /// <summary>
        /// Gets or sets the default dept.
        /// </summary>
        /// <value>
        /// The default dept.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DefaultDept']")]
        public bool DefaultDept { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether default time.
        /// </summary>
        /// <value>
        /// The default time.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DefaultTime']")]
        public bool DefaultTime { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether billing flag.
        /// </summary>
        /// <value>
        /// The billing flag.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='BillingFlag']")]
        public bool BillingFlag { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether enable VSS.
        /// </summary>
        /// <value>
        /// The enable VSS.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EnableVSS']")]
        public bool EnableVSS { get; set; }

        /// <summary>
        /// Gets or sets the use case MGMT.
        /// </summary>
        /// <value>
        /// The use case MGMT.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UseCaseMgmt']")]
        public bool UseCaseMgmt { get; set; }

        /// <summary>
        /// Activation code to enable Case Management setting
        /// </summary>
        public string UseCaseMgmtActivationCode { get; set; }

        /// <summary>
        /// Gets or sets the multiple insurer.
        /// </summary>
        /// <value>
        /// The multiple insurer.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='MultipleInsurer']")]
        public bool MultipleInsurer { get; set; }

        /// <summary>
        /// Gets or sets the multiple re insurer.
        /// </summary>
        /// <value>
        /// The multiple re insurer.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='MultipleReInsurer']")]
        public bool MultipleReInsurer { get; set; }

        /// <summary>
        /// Gets or sets the Use Data Collection.
        /// </summary>
        /// <value>
        /// The Use Data Collection.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseIncidentCollection']")]
        public int UseIncidentCollection { get; set; }

        /// <summary>
        /// Gets or sets Activation code to enable Data Collection setting.
        /// </summary>
        public string UseIncidentCollectionActivationCode { get; set; }

        /// <summary>
        /// Gets or sets the Balance Incident Evaluation Date.
        /// </summary>
        /// <value>
        /// The Incident Evaluation Date Remaining.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='incidentEval']")]
        public string IncidentEvalDate { get; set; }

        /// <summary>
        /// Gets or sets the Extended Evaluation duration.
        /// </summary>
        /// <value>
        /// The Extended duration.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ExtendEvalMode']")]
        public int ExtendEvaluationMode { get; set; }

        /// <summary>
        /// Gets or sets Activation code to enable Extend Evaluation Mode.
        /// </summary>
        public string ExtendEvaluationModeActivationCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Use Data Collection Templates.
        /// </summary>
        /// <value>
        /// The Use Data Collection Templates.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseDefaultTemplates']")]
        public bool UseDataCollectionTemplates { get; set; }

        /// <summary>
        /// Gets or sets Activation code to enable Data Collection Templates.
        /// </summary>
        public string UseDataCollectionTemplatesActivationCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Use PaperVision Interface.
        /// </summary>
        /// <value>
        /// The UsePaperVisionInterface.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UsePaperVisionInterface']")]
        public bool UsePaperVisionInterface { get; set; }

        /// <summary>
        /// Gets or sets Activation code to enable PaperVisionInterface.
        /// </summary>
        public string UsePaperVisionInterfaceActivationCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether UseMediaViewInterface.
        /// </summary>
        /// <value>
        /// The Use MediaViewInterface.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseMediaViewInterface']")]
        public bool UseMediaViewInterface { get; set; }

        /// <summary>
        /// Gets or sets Activation code to enable MediaViewInterface.
        /// </summary>
        public string UseMediaViewInterfaceActivationCode { get; set; }

        /// <summary>
        /// Gets or sets the Temporard AccessCount.
        /// </summary>
        /// <value>
        /// The Extended duration.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TempAccessCount']")]
        public string TempAccessCount { get; set; }

        /// <summary>
        /// Gets or sets the use img right.
        /// </summary>
        /// <value>
        /// The use img right.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form//SystemSettings/group/displaycolumn/systemcontrol[@name ='UseImgRight']")]
        public bool UseImgRight { get; set; }

        /// <summary>
        /// Gets or sets the use img right web service.
        /// </summary>
        /// <value>
        /// The use img right web service.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form//SystemSettings/group/displaycolumn/systemcontrol[@name='UseImgRightWebService']")]
        public bool UseImgRightWebService { get; set; }

        /// <summary>
        /// Gets or sets the use script editor.
        /// </summary>
        /// <value>
        /// The use script editor.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UseScriptEditor']")]
        public bool UseScriptEditor { get; set; }

        /// <summary>
        /// Activation code to enable Script Editor setting
        /// </summary>
        public string UseScriptEditorActivationCode { get; set; }

        /// <summary>
        /// Gets or sets the use client program.
        /// </summary>
        /// <value>
        /// The use client program.
        /// </value>      
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseClientProgram']")]   
        public bool UseClientProgram { get; set; }

        /// <summary>
        /// Activation code to enable client program setting
        /// </summary>
        public string UseClientProgramActivationCode { get; set; }

        /// <summary>
        /// Gets or sets the use broker bes.
        /// </summary>
        /// <value>
        /// The use broker bes.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='UseBrokerBES']")]
        public bool UseBrokerBES { get; set; }

        /// <summary>
        /// Gets or sets the claimant proc flag.
        /// </summary>
        /// <value>
        /// The claimant proc flag.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='ClaimantProcFlag']")]
        public bool ClaimantProcFlag { get; set; }

        /// <summary>
        /// Gets or sets the oracle case ins.
        /// </summary>
        /// <value>
        /// The oracle case ins.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='OracleCaseIns']")]
        public bool OracleCaseIns { get; set; }

        /// <summary>
        /// Gets or sets the br s2 fee table.
        /// </summary>
        /// <value>
        /// The br s2 fee table.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='BRS2FeeTbl']")]
        public bool BRS2FeeTbl { get; set; }

        /// <summary>
        /// Gets or sets the claim letter flag.
        /// </summary>
        /// <value>
        /// The claim letter flag.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='ClaimLetterFlag']")]
        public bool ClaimLetterFlag { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use fl wc maximum rate].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use fl wc maximum rate]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UseFlWCMaxRate']")]
        public bool UseFlWCMaxRate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [automatic froiacord flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [automatic froiacord flag]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='AutoFROIACORDFlag']")]
        public bool AutoFROIACORDFlag { get; set; }

        /// <summary>
        /// Gets or sets the rb automatic assign adj.
        /// </summary>
        /// <value>
        /// The rb automatic assign adj.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/RBAutoAssignAdj")]
        public int RBAutoAssignAdj { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [show jurisdiction].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [show jurisdiction]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='ShowJurisdiction']")]
        public bool ShowJurisdiction { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [automatic number pin].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [automatic number pin]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AutoNumPin']")]
        public bool AutoNumPin { get; set; }

        /// <summary>
        /// Gets or sets the state.
        /// </summary>
        /// <value>
        /// The state.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/State")]
        public int State { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [physician search flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [physician search flag]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='PhysicianSearchFlag']")]
        public bool PhysicianSearchFlag { get; set; }

        /// <summary>
        /// Gets or sets the org time zone level.
        /// </summary>
        /// <value>
        /// The org time zone level.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='OrgTimeZoneLevel']")]
        public int OrgTimeZoneLevel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use multiple addresses].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use multiple addresses]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseMultipleAddresses']")]
        public bool UseMultipleAddresses { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use outlook].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use outlook]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseOutlook']")]
        public bool UseOutlook { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [add modify address].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [add modify address]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AddModifyAddress']")]
        public bool AddModifyAddress { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use policy lob filter].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use policy lob filter]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UsePolicyLOBFilter']")]
        public bool UsePolicyLOBFilter { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use BRS].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use BRS]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseBRS']")]
        public bool UseBRS { get; set; }

        /// <summary>
        /// Activation code to enable BRS setting
        /// </summary>
        public string UseBRSActivationCode { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use GC].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use GC]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseGCLOB']")]
        public bool UseGCLOB { get; set; }

        /// <summary>
        /// Activation code to enable GC setting
        /// </summary>
        public string UseGCLobActivationCode { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use DI].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use DI]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseDILOB']")]
        public bool UseDILOB { get; set; }

        /// <summary>
        /// Activation code to enable DI setting
        /// </summary>
        public string UseDILobActivationCode { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use PC].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use PC]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UsePCLOB']")]
        public bool UsePCLOB { get; set; }

        /// <summary>
        /// Activation code to enable PC setting
        /// </summary>
        public string UsePCLobActivationCode { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use VA].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use VA]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseVALOB']")]
        public bool UseVALOB { get; set; }

        /// <summary>
        /// Activation code to enable VA setting
        /// </summary>
        public string UseVALobActivationCode { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use WC].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use WC]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseWCLOB']")]
        public bool UseWCLOB { get; set; }

        /// <summary>
        /// Activation code to enable WC setting
        /// </summary>
        public string UseWCLobActivationCode { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [Add AdjAsPI].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Add AdjAsPI]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AddAdjAsPI']")]
        public bool AddAdjAsPI { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use HC].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use HC]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseHCLOB']")]
        public bool UseHCLOB { get; set; }

        /// <summary>
        /// Activation code to enable HC setting
        /// </summary>
        public string UseHCLobActivationCode { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use LC].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use LC]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseLCLOB']")]
        public bool UseLCLOB { get; set; }

        /// <summary>
        /// Activation code to enable LC setting
        /// </summary>
        public string UseLCLobActivationCode { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use MulBodyInjIllMapping].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use MulBodyInjIllMapping]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='MulBodyInjIllMapping']")]
        public bool MulBodyInjIllMapping { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use Temp Access].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use Temp Access]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseTempAccess']")]
        public int UseTempAccess { get; set; }

        /// <summary>
        /// Activation code to enable Temporary Access setting
        /// </summary>
        public string UseTempAccessActivationCode { get; set; }

        /// <summary>
        /// Gets or sets the TempAccess Evaluation.
        /// </summary>
        /// <value>
        /// The TempAccess Evaluation.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='tempAccessEval']")]
        public string TempAccessEval { get; set; }

        /// <summary>
        /// Gets or sets the TypeaheadLengthEnitity.
        /// </summary>
        /// <value>
        /// The TypeaheadLengthEnitity.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TypeaheadLengthEnitity']")]
        public int TypeaheadLengthEnitity { get; set; }

		/// <summary>
        /// Gets or sets the TypeaheadLengthOthers.
        /// </summary>
        /// <value>
        /// The TypeaheadLengthOthers.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TypeaheadLengthOthers']")]
        public int TypeaheadLengthOthers { get; set; }

		/// <summary>
        /// Gets or sets the MaxDiscTier.
        /// </summary>
        /// <value>
        /// The MaxDiscTier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='MaxDiscTier']")]
        public int MaxDiscTier { get; set; }

		/// <summary>
        /// Gets or sets the MaxDiscounts.
        /// </summary>
        /// <value>
        /// The MaxDiscounts.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='MaxDiscounts']")]
        public int MaxDiscounts { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use PSOReportingSys].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use PSOReportingSys]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UsePSOReportingSys']")]
        public bool UsePSOReportingSys { get; set; }

        /// <summary>
        /// Activation code to enable PSO Reporting setting
        /// </summary>
        public string UsePSOReportingSysActivationCode { get; set; }

		/// <summary>
        /// Gets or sets the PSOEventTypes.
        /// </summary>
        /// <value>
        /// The PSOEventTypes.
        /// </value>
        public List<Codes> PSOEventTypes { get; set; }

        /// <summary>
        /// Gets or sets the PSO EventId.
        /// </summary>
        /// <value>
        /// The PSO EventId.
        /// </value>
        [JsonIgnore]
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='PSOEventIdList']/PsoEvent", RowNodeName = "EventId")]
        public List<int> PSOEventIdList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use ClaimantName ].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use ClaimantName ]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseClaimantName']")]
        public bool UseClaimantName { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [Enable ClaimActivityLog].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Enable ClaimActivityLog]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EnableClaimActivityLog']")]
        public bool EnableClaimActivityLog { get; set; }        

        /// <summary>
        /// Gets or sets a value indicating whether [Add ClaimantPI].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Add ClaimantPI]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AddClaimantPI']")]
        public bool AddClaimantPI { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use Filter Entity By Effective Date].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Filter Entity By Effective Date]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='StatusActive']")]
        public bool FilterEntityByDate { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use StrataWare].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use StrataWare]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='StrataWare']")]
        public bool StrataWare { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [Enable Singleuser].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Enable Singleuser]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EnableSingleuser']")]
        public bool EnableSingleuser { get; set; }

		/// <summary>
        /// Gets or sets the Strataware User Name.
        /// </summary>
        /// <value>
        /// The Strataware User Name.
        /// </value>
        public Users StratawareUserName { get; set; }

		/// <summary>
        /// Gets or sets the Strataware User ID.
        /// </summary>
        /// <value>
        /// The Strataware User ID.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='StratawareUserID']")]
        public int StratawareUserID { get; set; }

        /// <summary>
        /// Gets or sets the Default user name for new document attached.
        /// </summary>
        /// <value>
        /// The Default user name for new document attached.
        /// </value>
        public Users DocAttachNotficationDefaultUserName { get; set; }

        /// <summary>
        /// Gets or sets the Default user ID for new document attached.
        /// </summary>
        /// <value>
        /// The Default user ID for new document attached.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='DocAttachNotficationDefaultUser']")]
        public int DocAttachNotficationDefaultUser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Use EntityRole].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Use EntityRole]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseEntityRole']")]
        public bool UseEntityRole { get; set; }

		/// <summary>
        /// Gets or sets the Strataware Consumer Url.
        /// </summary>
        /// <value>
        /// The Strataware Consumer Url.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='StratawareConsumerUrl']")]
        public string StratawareConsumerUrl { get; set; }

		/// <summary>
        /// Gets or sets the StratwareServiceUrl.
        /// </summary>
        /// <value>
        /// The StratwareServiceUrl.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='StratwareServiceUrl']")]
        public string StratwareServiceUrl { get; set; }

		/// <summary>
        /// Gets or sets the EnhancedNotes Threshold.
        /// </summary>
        /// <value>
        /// The EnhancedNotes Threshold.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EnhancedNotesThreshold']")]
        public int EnhancedNotesThreshold { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use SearchCode Description].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use SearchCode Description]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='SearchCodeDescription']")]
        public bool SearchCodeDescription { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use InsuredClaimDept].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use InsuredClaimDept]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseInsuredClaimDept']")]
        public bool UseInsuredClaimDept { get; set; }

        /// <summary>
        /// Gets or sets RBAutoAssignClaimReported.
        /// </summary>
        /// <value>
        /// The AutoAssignClaimReported.
        /// </value>		
        [Mapping(rmARef = "/Instance/Document/form/group/RBAutoAssignClaimReported")]
        public int RBAutoAssignClaimReported { get; set; }

        /// <summary>
        /// Gets or sets Document Attach Notification Option.
        /// </summary>
        /// <value>
        /// The Document Attach Notification Option.
        /// </value>		
        [Mapping(rmARef = "/Instance/Document/form/group/DocumentAttachNotificationOption")]
        public int DocumentAttachNotificationOption { get; set; }

        /// <summary>
        /// Gets or sets Adjuster notification setting when new document is attached..
        /// </summary>
        /// <value>
        /// The Adjuster notification setting when new document is attached..
        /// </value>		
        [Mapping(rmARef = "/Instance/Document/form/group/NotifyAdjuterOption")]
        public int NotifyAdjuterOption { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use UnitStat].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use UnitStat]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UnitStat']")]
        public bool UnitStat { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [AutoPopulate Dpt].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AutoPopulate Dpt]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AutoPopulateDpt']")]
        public bool AutoPopulateDpt { get; set; }

		/// <summary>
        /// Gets or sets the AutoFill Dpteid.
        /// </summary>
        /// <value>
        /// The AutoFill Dpteid.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AutoFillDpteid']")]
        public Codes AutoFillDpteid { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use SSO].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use SSO]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseSSO']")]
        public bool UseSSO { get; set; }

        /// <summary>
        /// Activation code to enable SSO setting
        /// </summary>
        public string UseSSOActivationCode { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use RuleEngine].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use RuleEngine]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseRuleEngine']")]
        public bool UseRuleEngine { get; set; }

        /// <summary>
        /// Activation code to enable Rule Engine setting
        /// </summary>
        public string UseRuleEngineActivationCode { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use CLUEReportingFields].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use CLUEReportingFields]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseCLUEReportingFields']")]
        public bool UseCLUEReportingFields { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [TokenApiHitCount].
        /// </summary>
        /// <value>
        ///   The Token Hit Count.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TokenApiHitCount']")]
        public string TokenApiHitCount { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [TokenApiHit].
        /// </summary>
        /// <value>
        ///   The Token Hit Count.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TokenApiHit']")]
        public int TokenApiHit { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Mode Token ApiHit].
        /// </summary>
        /// <value>
        ///   The Mode Token ApiHit.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ModeTokenApiHit']")]
        public string ModeTokenApiHit { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use Token].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use Token]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseToken']")]
        public int UseToken { get; set; }

        /// <summary>
        /// Activation code to enable Token setting
        /// </summary>
        public string UseTokenActivationCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Add Email in Token].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Add Email in Token]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='IsEmailIdInToken']")]
        public bool IsEmailIdInToken { get; set; }

        /// <summary>
        /// Gets or sets the Canvas DocumentType.
        /// </summary>
        /// <value>
        /// The Canvas DocumentType.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CanvasDocumentType']")]
        public Codes CanvasDocumentType { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use DocumentSearch].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use DocumentSearch]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseDocumentSearch']")]
        public bool UseDocumentSearch { get; set; }

        /// <summary>
        /// Gets or sets ElasticSearchFileReIndexLimit.
        /// </summary>
        /// <value>
        /// The  ElasticSearchFileReIndexLimit.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ElasticSearchFileReIndexLimit']")]
        public int ElasticSearchFileReIndexLimit { get; set; }

        /// <summary>
        /// Gets or sets ElasticSearchURL.
        /// </summary>
        /// <value>
        ///  The  ElasticSearchURL..
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ElasticSearchURL']")]
        public string ElasticSearchURL { get; set; }

        /// <summary>
        /// Gets or sets ElasticSearchUser.
        /// </summary>
        /// <value>
        /// The  ElasticSearchUser.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ElasticSearchUser']")]
        public string ElasticSearchUser { get; set; }

        /// <summary>
        /// Gets or sets ElasticSearchPWD.
        /// </summary>
        /// <value>
        ///  The ElasticSearchPWD.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ElasticSearchPWD']")]
        public string ElasticSearchPWD { get; set; }

        /// <summary>
        /// Gets or sets ElasticIndexName.
        /// </summary>
        /// <value>
        ///  The ElasticIndexName.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ElasticIndexName']")]
        public string ElasticIndexName { get; set; }

        /// <summary>
        /// Gets or sets ElasticSearchLimit.
        /// </summary>
        /// <value>
        ///  The ElasticSearchLimit.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ElasticSearchLimit']")]
        public int ElasticSearchLimit { get; set; }

        /// <summary>
        /// Gets or sets ElasticSearchAPI.
        /// </summary>
        /// <value>
        ///  The ElasticSearchAPI.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ElasticSearchAPI']")]
        public string ElasticSearchAPI { get; set; }

        /// <summary>
        /// Gets or sets ElasticSearchFileSize.
        /// </summary>
        /// <value>
        /// The  ElasticSearchFileSize.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ElasticSearchFileSize']")]
        public int ElasticSearchFileSize { get; set; }

        /// <summary>
        /// Gets or sets ElasticSearchAllowOCR.
        /// </summary>
        /// <value>
        ///  The ElasticSearchAllowOCR.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ElasticSearchAllowOCR']")]
        public bool ElasticSearchAllowOCR { get; set; }

        /// <summary>
        /// Gets or sets ElasticSearchTikaOCRUrl.
        /// </summary>
        /// <value>
        /// The ElasticSearchTikaOCRUrl.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ElasticSearchTikaOCRUrl']")]
        public string  ElasticSearchTikaOCRUrl { get; set; }

        /// <summary>
        /// Gets or sets ElasticSearchTikaNonOCRUrl.
        /// </summary>
        /// <value>
        ///  The ElasticSearchTikaNonOCRUrl.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ElasticSearchTikaNonOCRUrl']")]
        public string ElasticSearchTikaNonOCRUrl { get; set; }

        /// <summary>
        /// Gets or sets ElasticSearchFileUpdateLimit.
        /// </summary>
        /// <value>
        /// The  ElasticSearchFileUpdateLimit.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ElasticSearchFileUpdateLimit']")]
        public int ElasticSearchFileUpdateLimit { get; set; }

        /// <summary>
        /// Activation code to enable Document Search setting
        /// </summary>
        public string UseDocumentSearchActivationCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Use ProgressNotes UsingOutlook].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Use Progress Notes UsingOutlook]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseProgressNotesUsingOutlook']")]
        public bool UseProgressNotesUsingOutlook { get; set; }

        /// <summary>
        /// Activation code to enable ProgressNotes Using Outlook setting
        /// </summary>
        public string UseProgressNotesUsingOutlookActivationCode { get; set; }
        /// <summary>	
        /// Gets or Sets a value indicating whether [use Draft Notes ]	
        /// </summary>	
        /// <value>	
        /// <c>true </c> if [Use Draft Notes]; otherwise,<c>false</c>.	
        /// </value>	
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseDraftNotes']")]
        public bool UseDraftNotes { get; set; }
        /// <summary>	
        /// Gets or Sets a value indicating When Enhanced Notes Threshold Met	
        /// </summary>	
        /// <value>	
        /// <c> 1 </c> Allow Attach Enhanced Notes to the Claim and Email as Attachment.	
        /// <c> 2 </c> Allow Email as Attachment only.
        /// </value>	
        [Mapping(rmARef = "/Instance/Document/form/group/RBAttachNotesToClaimAndEmail")]
        public int RBAttachNotesToClaimAndEmail { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use MedicalManagement].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use MedicalManagement]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseMedicalManagement']")]
        public bool UseMedicalManagement { get; set; }

        /// <summary>
        /// Activation code to enable Medical Management setting
        /// </summary>
        public string UseMedicalManagementActivationCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use EntityCleanUp].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use EntityCleanUp]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseEntityCleanUp']")]
        public bool UseEntityCleanUp { get; set; }

        /// <summary>
        /// Activation code to enable EntityCleanUp Tool
        /// </summary>
        public string UseEntityCleanUpActivationCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use Change Payee Name in FUNDS Table].
        /// </summary>
        /// <value>
        /// <c>true</c> if [use Change Payee Name in FUNDS Table]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ChangePayeeName']")]
        public bool ChangePayeeName { get; set; }

        /// <summary>
        /// Gets or sets the FinHis.
        /// </summary>
        /// <value>
        /// The FinHis.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/FinHis")]
        public int FinHis { get; set; }

		/// <summary>
        /// Gets or sets the SMPT Server.
        /// </summary>
        /// <value>
        /// The SMPT Server.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='SmtpSvr']")]
        public string SmtpSvr { get; set; }

        /// <summary>
        /// Gets or sets the Document Attach Email Body Format.
        /// </summary>
        /// <value>
        /// Document Attach Email Body Format.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='DocAttachEmailBodyFormat']")]
        public string DocAttachEmailBodyFormat { get; set; }

        /// <summary>
        /// Gets or sets the Document Attach Email Subject Format.
        /// </summary>
        /// <value>
        /// Document Attach Email Subject Format.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='DocAttachEmailSubjectFormat']")]
        public string DocAttachEmailSubjectFormat { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Do OfacCheck].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Do OfacCheck]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='DoOfacCheck']")]
        public bool DoOfacCheck { get; set; }

		/// <summary>
        /// Gets or sets the P2Url.
        /// </summary>
        /// <value>
        /// The P2Url.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='P2Url']")]
        public string P2Url { get; set; }

		/// <summary>
        /// Gets or sets the P2Login.
        /// </summary>
        /// <value>
        /// The P2Login.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='P2Login']")]
        public string P2Login { get; set; }

		/// <summary>
        /// Gets or sets the P2Pass.
        /// </summary>
        /// <value>
        /// The P2Pass.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='P2Pass']")]
        public string P2Pass { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use QualityMgt].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use QualityMgt]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UseQualityMgt']")]
        public bool UseQualityMgt { get; set; }

		/// <summary>
        /// Gets or sets the FileSize Limit For Outlook.
        /// </summary>
        /// <value>
        /// The FileSize Limit For Outlook.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FileSizeLimitForOutlook']")]
        public int FileSizeLimitForOutlook { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [Enable FAS].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Enable FAS]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EnableFAS']")]
        public bool EnableFAS { get; set; }

        /// <summary>
        /// Gets or sets the FAS System.
        /// </summary>
        /// <value>
        /// The FAS System.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/FASSystem")]
        public int FASSystem { get; set; }

        /// <summary>
        /// Gets or sets the FASSystem List.
        /// </summary>
        /// <value>
        /// The FASSystem List.
        /// </value>
        public List<IDictionary<string, object>> FASSystemList { get; set; }

        /// <summary>
        /// Activation code to enable EntityCleanUp Tool.
        /// </summary>
        public string FASSystemActivationCode { get; set; }

        /// <summary>
        /// Gets or sets the FileLocationSelection.
        /// </summary>
        /// <value>
        /// The FileLocationSelection.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FileLocationSelection']")]
        public int FileLocationSelection { get; set; }

        /// <summary>
        /// Gets or sets the FASSystem List.
        /// </summary>
        /// <value>
        /// The FASSystem List.
        /// </value>
        public List<IDictionary<string, object>> FASFileLocationList { get; set; }

        /// <summary>
        /// Gets or sets the SharedLocation.
        /// </summary>
        /// <value>
        /// The SharedLocation.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='SharedLocation']")]
        public string SharedLocation { get; set; }

		/// <summary>
        /// Gets or sets the FASServer.
        /// </summary>
        /// <value>
        /// The FASServer.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FASServer']")]
        public string FASServer { get; set; }

		/// <summary>
        /// Gets or sets the FASUserId.
        /// </summary>
        /// <value>
        /// The FASUserId.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FASUserId']")]
        public string FASUserId { get; set; }

		/// <summary>
        /// Gets or sets the FASPassword.
        /// </summary>
        /// <value>
        /// The FASPassword.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FASPassword']")]
        public string FASPassword { get; set; }

		/// <summary>
        /// Gets or sets the FASFolder.
        /// </summary>
        /// <value>
        /// The FASFolder.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FASFolder']")]
        public string FASFolder { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use Time andExpense].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use Time and Expense]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UseTnE']")]
        public bool UseTnE { get; set; }

        /// <summary>
        /// Activation code to enable Time and Expense.
        /// </summary>
        public string UseTnEActivationCode { get; set; }

        /// <summary>
        /// Gets or sets the RateOrgLvl.
        /// </summary>
        /// <value>
        /// The RateOrgLvl.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='RateOrgLvl']")]
        public int RateOrgLvl { get; set; }

		/// <summary>
        /// Gets or sets the BankAccount.
        /// </summary>
        /// <value>
        /// The BankAccount.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='BankAccount']")]
        public int BankAccount { get; set; }

        /// <summary>
        /// Gets or sets the BankAccountList.
        /// </summary>
        /// <value>
        /// The List of Banks.
        /// </value>
        public List<IDictionary<string, object>> BankAccountList { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether [use AllTransTypes].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use AllTransTypes]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UseAllTransTypes']")]
        public bool UseAllTransTypes { get; set; }

        /// <summary>
        /// Gets or sets the PrivacySettingsText.
        /// </summary>
        /// <value>
        /// The PrivacySettingsText.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='PrivacySettingsText']")]
        public string PrivacySettingsText { get; set; }

        /// <summary>
        /// Gets or sets the CodeList.
        /// </summary>
        /// <value>
        /// The CodeList.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='CodeList']")]
        public int CodeList { get; set; }

        /// <summary>
        /// Gets or sets the ResultLkpUp.
        /// </summary>
        /// <value>
        /// The ResultLkpUp.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='ResultLkpUp']")]
        public int ResultLkpUp { get; set; }

        /// <summary>
        /// Gets or sets the Result EnhNot Count.
        /// </summary>
        /// <value>
        /// The Result EnhNot Count.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='ResultEnhNot']")]
        public int ResultEnhNot { get; set; }

        /// <summary>
        /// Gets or sets the Result QuickLkpUp Count.
        /// </summary>
        /// <value>
        /// The Result QuickLkpUp Count.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ResultQuickLkpUp']")]
        public int ResultQuickLkpUp { get; set; }

        /// <summary>
        /// Gets or sets the ResultPayeeCheckReview.
        /// </summary>
        /// <value>
        /// The ResultPayeeCheckReview.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ResultPayeeCheckReview']")]
        public int ResultPayeeCheckReview { get; set; }

        /// <summary>
        /// Gets or sets the DocList.
        /// </summary>
        /// <value>
        /// The DocList.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DocList']")]
        public int DocList { get; set; }

        /// <summary>
        /// Gets or sets the PaymentHistory.
        /// </summary>
        /// <value>
        /// The PaymentHistory.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='PaymentHistory']")]
        public int PaymentHistory { get; set; }

        /// <summary>
        /// Gets or sets the DiaryList.
        /// </summary>
        /// <value>
        /// The DiaryList.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DiaryList']")]
        public int DiaryList { get; set; }

        /// <summary>
        /// Gets or sets the RecentEvents.
        /// </summary>
        /// <value>
        /// The RecentEvents.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='RecentEvents']")]
        public int RecentEvents { get; set; }

        /// <summary>
        /// Gets or sets the RecentClaims.
        /// </summary>
        /// <value>
        /// The RecentClaims.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='RecentClaims']")]
        public int RecentClaims { get; set; }

        /// <summary>
        /// Gets or sets the AdjusterTransfer.
        /// </summary>
        /// <value>
        /// The AdjusterTransfer.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AdjusterTransfer']")]
        public int AdjusterTransfer { get; set; }

        /// <summary>
        /// Gets or sets the RecentNotesConversation.
        /// </summary>
        /// <value>
        /// The RecentNotesConversation.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='RecentNotesConversation']")]
        public int RecentNotesConversation { get; set; }

        /// <summary>
        /// Gets or sets the orgtiRecentAttachmentsConversationmezonelevel.
        /// </summary>
        /// <value>
        /// The RecentAttachmentsConversation.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='RecentAttachmentsConversation']")]
        public int RecentAttachmentsConversation { get; set; }

        /// <summary>
        /// Gets or sets the CPUrl.
        /// </summary>
        /// <value>
        /// The CPUrl.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='CPUrl']")]
        public string CPUrl { get; set; }

        /// <summary>
        /// Gets or sets the orgtimeCPUserIDzonelevel.
        /// </summary>
        /// <value>
        /// The CPUserID.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='CPUserID']")]
        public string CPUserID { get; set; }

        /// <summary>
        /// Gets or sets the CPPass.
        /// </summary>
        /// <value>
        /// The CPPass.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='CPPass']")]
        public string CPPass { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use TPA].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use TPA]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseTPA']")]
        public bool UseTPA { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use NMVTISReqFields].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use NMVTISReqFields]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseNMVTISReqFields']")]
        public bool UseNMVTISReqFields { get; set; }

        /// <summary>
        /// Gets or sets the UseDCIReportingFields.
        /// </summary>
        /// <value>
        ///  <c>true</c> if [use UseDCIReportingFields]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseDCIReportingFields']")]
        public bool UseDCIReportingFields { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [RmxAmlEnable].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [RmxAmlEnable]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='RmxAmlEnable']")]
        public bool AmaliEnable { get; set; }

        /// <summary>
        /// Gets or sets the AmaliClaimURL.
        /// </summary>
        /// <value>
        /// The AmaliClaimURL.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AmaliAddURL']")]
        public string AmaliClaimUrl { get; set; }

        /// <summary>
        /// Gets or sets the AmaliTokenURL.
        /// </summary>
        /// <value>
        /// The AmaliTokenURL.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AmaliTokenURL']")]
        public string AmaliTokenUrl { get; set; }

        /// <summary>
        /// Gets or sets the Amali ReserveType Code.
        /// </summary>
        /// <value>
        /// The Amali ReserveType Code.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ReserveTypeCodeAml']")]
        public Codes AmaliReserveType { get; set; }

        /// <summary>
        /// Gets or sets the Amali UserName.
        /// </summary>
        /// <value>
        /// The Amali UserName.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AmaliUser']")]
        public string AmaliUserName { get; set; }

        /// <summary>
        /// Gets or sets the Amali TransactionType Code.
        /// </summary>
        /// <value>
        /// The Amali TransactionType Code.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TransTypeCodeAml']")]
        public Codes AmaliTransType { get; set; }

        /// <summary>
        /// Gets or sets the Amali Password.
        /// </summary>
        /// <value>
        /// The Amali Password.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AmaliPwd']")]
        public string AmaliPassword { get; set; }

        /// <summary>
        /// Gets or sets the Amali ReserveSubType Code.
        /// </summary>
        /// <value>
        /// The Amali ReserveSubType Code.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ReserveSubtypecodeAml']")]
        public Codes AmaliReserveSubType { get; set; }

        /// <summary>
        /// Gets or sets the Amali Bank Account.
        /// </summary>
        /// <value>
        /// The Amali Bank Account.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AmlBankAcc']")]
        public int AmaliBankAcc { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [RmxVPEnable].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [RmxVPEnable]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='RmxVPEnable']")]
        public bool RmxVPEnable { get; set; }

        /// <summary>
        /// Gets or sets the VPAPIURL.
        /// </summary>
        /// <value>
        /// The VPAPIURL.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='VPAPIURL']")]
        public string VPAPIURL { get; set; }

        /// <summary>
        /// Gets or sets the VPAuthToken.
        /// </summary>
        /// <value>
        /// The VPAuthToken.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='VPAuthToken']")]
        public string VPAuthToken { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use CDTIntegration].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use CDTIntegration]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseCDTIntegration']")]
        public bool UseCDTIntegration { get; set; }

        /// <summary>
        /// Gets or sets the CDTIntegrationURL.
        /// </summary>
        /// <value>
        /// The CDTIntegrationURL.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CDTIntegrationURL']")]
        public string CDTIntegrationURL { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [XybionMBREnable].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [XybionMBREnable]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionMBREnable']")]
        public bool XybionMBREnable { get; set; }

        /// <summary>
        /// Activation code to enable Xybion MBR setting
        /// </summary>
        public string XybionMBREnableActivationCode { get; set; }

        /// <summary>
        /// Gets or sets the XybionMBRBankAccXyb.
        /// </summary>
        /// <value>
        /// The XybionMBRBankAccXyb.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionMBRBankAccXyb']")]
        public int XybionMBRBankAccXyb { get; set; }

        /// <summary>
        /// Gets or sets the Xybion TPI Name.
        /// </summary>
        /// <value>
        /// The Xybion TPIName.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionTPIName']")]
        public string XybionTPIName { get; set; }

        /// <summary>
        /// Gets or sets the XybionMBRURL.
        /// </summary>
        /// <value>
        /// The XybionMBRURL.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionMBRURL']")]
        public string XybionMBRURL { get; set; }

        /// <summary>
        /// Gets or sets the XybionMBRUserName.
        /// </summary>
        /// <value>
        /// The XybionMBRUserName.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionMBRUserName']")]
        public string XybionMBRUserName { get; set; }

        /// <summary>
        /// Gets or sets the XybionMBRPassword.
        /// </summary>
        /// <value>
        /// The XybionMBRPassword.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionMBRPassword']")]
        public string XybionMBRPassword { get; set; }

        /// <summary>
        /// Gets or sets the XybionMBRDownloadStatus.
        /// </summary>
        /// <value>
        /// The XybionMBRDownloadStatus.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionMBRDownloadStatus']")]
        public string XybionMBRDownloadStatus { get; set; }

        /// <summary>
        /// Gets or sets the XybionMBRUploadStatus.
        /// </summary>
        /// <value>
        /// The XybionMBRUploadStatus.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionMBRUploadStatus']")]
        public string XybionMBRUploadStatus { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseXybionDocumentSystem].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [XybionDocumentSystem enabled]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseXybionDocumentInterface']")]
        public bool UseXybionDocumentSystem { get; set; }

        /// <summary>
        /// Activation code to enable Xybion MBR setting
        /// </summary>
        public string UseXybionDocumentSystemActivationCode { get; set; }

        /// <summary>
        /// Gets or sets the XybionDocumentBaseUrl.
        /// </summary>
        /// <value>
        /// The XybionDocumentBaseUrl.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionDocumentBaseUrl']")]
        public string XybionDocumentBaseUrl { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [XybioncommonUser].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [XybioncommonUser enabled]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybioncommonUser']")]
        public bool XybioncommonUser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [XybionSSORedirect].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [XybionSSORedirect enabled]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionSSORedirect']")]
        public bool XybionSSORedirect { get; set; }


        /// <summary>
        /// Gets or sets the XybionDocumentUserName.
        /// </summary>
        /// <value>
        /// The XybionDocumentUserName.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionDocumentUserName']")]
        public string XybionDocumentUserName { get; set; }

        /// <summary>
        /// Gets or sets the XybionDocumentPassword.
        /// </summary>
        /// <value>
        /// The XybionDocumentPassword.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionDocumentPassword']")]
        public string XybionDocumentPassword { get; set; }

        /// <summary>
        /// Gets or sets the XybionDocumentQuery.
        /// </summary>
        /// <value>
        /// The XybionDocumentQuery.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionDocumentQuery']")]
        public string XybionDocumentQuery { get; set; }

        /// <summary>
        /// Gets or sets the XybionDocumentRootFolder.
        /// </summary>
        /// <value>
        /// The XybionDocumentRootFolder.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionDocumentRootFolder']")]
        public string XybionDocumentRootFolder { get; set; }

        /// <summary>
        /// Gets or sets the XybionThirdPartIdentifier.
        /// </summary>
        /// <value>
        /// The XybionThirdPartIdentifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionThirdPartIdentifier']")]
        public string XybionThirdPartIdentifier { get; set; }

        /// <summary>
        /// Gets or sets the UsePremonition.
        /// </summary>
        /// <value>
        /// The UsePremonition.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UsePremonition']")]
        public bool UsePremonition { get; set; }

        /// <summary>
        /// Gets or sets the OpenPremonitionInNewWindow.
        /// </summary>
        /// <value>
        /// The OpenPremonitionInNewWindow.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='OpenPremonitionInNewWindow']")]
        public bool OpenPremonitionInNewWindow { get; set; }

        /// <summary>
        /// Gets or sets the UseCountyOfOriginforPremonition.
        /// </summary>
        /// <value>
        /// The UseCountyOfOriginforPremonition.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseCountyOfOriginforPrem']")]
        public bool UseCountyOfOriginforPrem { get; set; }

        /// <summary>
        /// Gets or sets the PremonitionAppURL.
        /// </summary>
        /// <value>
        /// The PremonitionAppURL.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='PremonitionAppURL']")]
        public string PremonitionAppURL { get; set; }

        /// <summary>
        /// Gets or sets the PremonitionTPInd.
        /// </summary>
        /// <value>
        /// The PremonitionTPInd.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='PremonitionTPInd']")]
        public string PremonitionTPInd { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether [ODGRTWEnable].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ODGRTWEnable]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGRTWEnable']")]
        public bool ODGRTWEnable { get; set; }

        /// <summary>
        /// Activation code to enable ODG RTW setting
        /// </summary>
        public string ODGRTWEnableActivationCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [ODGRiskScoreEnable].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ODGRiskScoreEnable]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGRiskScoreEnable']")]
        public bool ODGRiskScoreEnable { get; set; }

        /// <summary>
        /// Gets or sets the Activation code to enable ODG RiskScore Enable.
        /// </summary>
        public string ODGRiskScoreEnableActivationCode { get; set; }

        /// <summary>
        /// Gets or sets the ODGRTWAPIURL.
        /// </summary>
        /// <value>
        /// The ODGRTWAPIURL.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGRTWAPIURL']")]
        public string ODGRTWAPIURL { get; set; }

        /// <summary>
        /// Gets or sets the ODGRTWAuthToken.
        /// </summary>
        /// <value>
        /// The ODGRTWAuthToken.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGRTWAuthToken']")]
        public string ODGRTWAuthToken { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [ODGRCENABLE].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ODGRCENABLE]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGRCENABLE']")]
        public bool ODGRCENABLE { get; set; }

        /// <summary>
        /// Activation code to enable ODG RC setting
        /// </summary>
        public string ODGRCENABLEActivationCode { get; set; }

        /// <summary>
        /// Gets or sets the ODGRCAPIURL.
        /// </summary>
        /// <value>
        /// The ODGRCAPIURL.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGRCAPIURL']")]
        public string ODGRCAPIURL { get; set; }

        /// <summary>
        /// Gets or sets the ODGRCAUTHTOKEN.
        /// </summary>
        /// <value>
        /// The ODGRCAUTHTOKEN.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGRCAUTHTOKEN']")]
        public string ODGRCAUTHTOKEN { get; set; }

        /// <summary>
        /// Gets or sets the ODGInterfaceName.
        /// </summary>
        /// <value>
        /// The ODGInterfaceName.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGInterfaceName']")]
        public string ODGInterfaceName { get; set; }

        /// <summary>
        /// Gets or sets the ODGRMTURL.
        /// </summary>
        /// <value>
        /// The ODGRMTURL.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGRMTURL']")]
        public string ODGRMTURL { get; set; }

        /// <summary>
        /// Gets or sets the ODGMTUserName.
        /// </summary>
        /// <value>
        /// The ODGMTUserName.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGMTUserName']")]
        public string ODGMTUserName { get; set; }

        /// <summary>
        /// Gets or sets the ODGMTPwd.
        /// </summary>
        /// <value>
        /// The ODGMTPwd.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGMTPwd']")]
        public string ODGMTPwd { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use ClaimDelTool].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use ClaimDelTool]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='UseClaimDelTool']")]
        public bool UseClaimDelTool { get; set; }

        /// <summary>
        /// Gets or sets the UseClaimDelToolActivationCode.
        /// </summary>
        /// <value>
        /// The UseClaimDelToolActivationCode.
        /// </value>
        /// <summary>
        /// Activation code to enable Claim Deletion Tool setting
        /// </summary>
        public string UseClaimDelToolActivationCode { get; set; }

        /// <summary>
        /// Gets or sets the UseDigital360.
        /// </summary>
        /// <value>
        /// The UseDigital360.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseDigital360']")]
        public bool UseDigital360 { get; set; }

        /// <summary>
        /// Gets or sets the Open360GlobalNetInSepWindow.
        /// </summary>
        /// <value>
        /// The Open360GlobalNetInSepWindow.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='Open360GlobalNetInSepWindow']")]
        public bool Open360GlobalNetInSepWindow { get; set; }

        /// <summary>
        /// Gets or sets the Digital360Url.
        /// </summary>
        /// <value>
        /// The Digital360Url.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='Digital360Url']")]
        public string Digital360Url { get; set; }

        /// <summary>
        /// Gets or sets the Digital360Token.
        /// </summary>
        /// <value>
        /// The Digital360Token.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='Digital360Token']")]
        public string Digital360Token { get; set; }

        /// <summary>
        /// Gets or sets the EnableImportTool.
        /// </summary>
        /// <value>
        /// The EnableImportTool.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EnableImportTool']")]
        public bool EnableImportTool { get; set; }

        /// <summary>
        /// Gets or sets the EnableExtractTool.
        /// </summary>
        /// <value>
        /// The EnableExtractTool.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EnableExtractTool']")]
        public bool EnableExtractTool { get; set; }

        /// <summary>
        /// Gets or sets the ImportToolFileLocSelection.
        /// </summary>
        /// <value>
        /// The ImportToolFileLocSelection.
        /// </value>

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ImportToolFileLocSelection']")]
        public string ImportToolFileLocSelection { get; set; }

        /// <summary>
        /// Gets or sets the ImportToolFileLocationList.
        /// </summary>
        /// <value>
        /// The ImportToolFileLocationList.
        /// </value>
        public List<IDictionary<string, object>> ImportToolFileLocationList { get; set; }
		
		 /// <summary>
        /// Gets or sets the ImortToolDbTypeSelection.
        /// </summary>
        /// <value>
        /// The ImportToolDbTypeSelection.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ImportToolDbTypeSelection']")]
        public string ImportToolDbTypeSelection { get; set; }

        /// <summary>
        /// Gets or sets the ImportToolDbTypeList.
        /// </summary>
        /// <value>
        /// The ImportToolDbTypeList.
        /// </value>
        public List<IDictionary<string, object>> ImportToolDbTypeList { get; set; }

        /// <summary>
        /// Gets or sets the ImportToolSharedLocation.
        /// </summary>
        /// <value>
        /// The ImportToolSharedLocation.
        /// </value>

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ImportToolSharedLocation']")]
        public string ImportToolSharedLocation { get; set; }

        /// <summary>
        /// Gets or sets the ImportToolServer.
        /// </summary>
        /// <value>
        /// The ImportToolServer.
        /// </value>

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ImportToolServer']")]
        public string ImportToolServer { get; set; }

        /// <summary>
        /// Gets or sets the ImportToolUserId.
        /// </summary>
        /// <value>
        /// The ImportToolUserId.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ImportToolUserId']")]
        public string ImportToolUserId { get; set; }

        /// <summary>
        /// Gets or sets the ImportToolPassword.
        /// </summary>
        /// <value>
        /// The ImportToolPassword.
        /// </value>

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ImportToolPassword']")]
        public string ImportToolPassword { get; set; }

        /// <summary>
        /// Gets or sets the ImportToolFolder.
        /// </summary>
        /// <value>
        /// The ImportToolFolder.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ImportToolFolder']")]
        public string ImportToolFolder { get; set; }
        /// <summary>
        /// Gets or sets the ImportToolStagingConnectionStr.
        /// </summary>
        /// <value>
        /// The ImportToolStagingConnectionStr.
        /// </value>

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ImportToolStagingConnectionStr']")]
        public string ImportToolStagingConnectionStr { get; set; }

        /// <summary>
        /// Gets or sets the ImportToolStagingDatabase.
        /// </summary>
        /// <value>
        /// The ImportToolStagingDatabase.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ImportToolStagingDatabase']")]
        public string ImportToolStagingDatabase { get; set; }

        /// <summary>
        /// Gets or sets the ImportExtractToolFilepath.
        /// </summary>
        /// <value>
        /// The ImportExtractToolFilepath.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ImportExtractToolFilepath']")]
        public string ImportExtractToolFilepath { get; set; }

        /// <summary>
        /// Gets or sets the ImportExtractToolBucketName.
        /// </summary>
        /// <value>
        /// The ImportExtractToolBucketName.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ImportExtractToolBucketName']")]
        public string ImportExtractToolBucketName { get; set; }

        /// <summary>
        /// Gets or sets the ImportExtractToolAccesKey.
        /// </summary>
        /// <value>
        /// The ImportExtractToolAccesKey.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ImportExtractToolAccesKey']")]
        public string ImportExtractToolAccesKey { get; set; }

        /// <summary>
        /// Gets or sets the ImportExtractToolSecretKey.
        /// </summary>
        /// <value>
        /// The ImportExtractToolSecretKey.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ImportExtractToolSecretKey']")]
        public string ImportExtractToolSecretKey { get; set; }

        /// <summary>
        /// Gets or sets the ImportExtractToolRegion.
        /// </summary>
        /// <value>
        /// The ImportExtractToolRegion.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ImportExtractToolRegion']")]
        public string ImportExtractToolRegion { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use Scope].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use Scope]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseScope']")]
        public bool UseScope { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use CreateClaim].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use CreateClaim]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CreateClaim']")]
        public bool CreateClaim { get; set; }

        /// <summary>
        /// Gets or sets the ScopeUrl.
        /// </summary>
        /// <value>
        /// The ScopeUrl.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ScopeUrl']")]
        public string ScopeUrl { get; set; }

        /// <summary>
        /// Gets or sets the ClaimLob.
        /// </summary>
        /// <value>
        /// The ClaimLob.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ClaimLob']")]
        public int ClaimLob { get; set; }

        /// <summary>
        /// Gets or sets the orgtiEventTypeCodemezonelevel.
        /// </summary>
        /// <value>
        /// The EventTypeCode.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EventTypeCode']")]
        public Codes EventTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the PolicyLobCode.
        /// </summary>
        /// <value>
        /// The PolicyLobCode.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='PolicyLobCode']")]
        public Codes PolicyLobCode { get; set; }

        /// <summary>
        /// Gets or sets the EventStatusCode.
        /// </summary>
        /// <value>
        /// The EventStatusCode.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EventStatusCode']")]
        public Codes EventStatusCode { get; set; }

        /// <summary>
        /// Gets or sets the DepartmentCode.
        /// </summary>
        /// <value>
        /// The DepartmentCode.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='DepartmentCode']")]
        public Codes DepartmentCode { get; set; }

        /// <summary>
        /// Gets or sets the ClaimTypeCode.
        /// </summary>
        /// <value>
        /// The ClaimTypeCode.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ClaimTypeCode']")]
        public Codes ClaimTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the ClaimStatusCode.
        /// </summary>
        /// <value>
        /// The ClaimStatusCode.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ClaimStatusCode']")]
        public Codes ClaimStatusCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [EnableCustomHierarchy].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [EnableCustomHierarchy]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EnableCustomHierarchy']")]
        public bool EnableCustomHierarchy { get; set; }

        /// <summary>
        /// Gets or sets the ClaimLinkLevel.
        /// </summary>
        /// <value>
        /// The ClaimLinkLevel.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='ClaimLinkLevel']/@value")]
        public int ClaimLinkLevel { get; set; }

        /// <summary>
        /// Gets or sets the WC EmployeeNumber Prefix.
        /// </summary>
        /// <value>
        /// The WC EmployeeNumber Prefix.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='MasterBankAcc']")]
        public string WCEmployeeNumPrefix { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AutoNum BankEmp].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AutoNum BankEmp]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AutoNumBankEmp']")]
        public bool AutoNumBankEmp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [exclude holidays].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [exclude holidays]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='ExcludeHolidays']")]
        public bool ExcludeHolidays { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AllowEditWCEmp].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AllowEditWCEmp]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AllowEditWCEmp']")]
        public bool AllowEditWCEmp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [IgnoreSSNChecking].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [IgnoreSSNChecking]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='IgnoreSSNChecking']")]
        public bool IgnoreSSNChecking { get; set; }

        /// <summary>
        /// Gets or sets the Shift1Name.
        /// </summary>
        /// <value>
        /// The Shift1Name.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='Shift1Name']")]
        public string Shift1Name { get; set; }

        /// <summary>
        /// Gets or sets the Shift1Start.
        /// </summary>
        /// <value>
        /// The Shift1Start.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Shift1Start']")]
        public string Shift1Start { get; set; }

        /// <summary>
        /// Gets or sets the Shift1End.
        /// </summary>
        /// <value>
        /// The Shift1End.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Shift1End']")]
        public string Shift1End { get; set; }

        /// <summary>
        /// Gets or sets the Shift2Name.
        /// </summary>
        /// <value>
        /// The Shift2Name.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Shift2Name']")]
        public string Shift2Name { get; set; }

        /// <summary>
        /// Gets or sets the Shift2Start.
        /// </summary>
        /// <value>
        /// The Shift2Start.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Shift2Start']")]
        public string Shift2Start { get; set; }

        /// <summary>
        /// Gets or sets the Shift2End.
        /// </summary>
        /// <value>
        /// The Shift2End.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Shift2End']")]
        public string Shift2End { get; set; }

        /// <summary>
        /// Gets or sets the Shift3Name.
        /// </summary>
        /// <value>
        /// The Shift3Name.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Shift3Name']")]
        public string Shift3Name { get; set; }

        /// <summary>
        /// Gets or sets the Shift3Start.
        /// </summary>
        /// <value>
        /// The Shift3Start.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Shift3Start']")]
        public string Shift3Start { get; set; }

        /// <summary>
        /// Gets or sets the Shift3End.
        /// </summary>
        /// <value>
        /// The Shift3End.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Shift3End']")]
        public string Shift3End { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [WorkSun].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [WorkSun]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='WorkSun']")]
        public bool WorkSun { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [WorkMon].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [WorkMon]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='WorkMon']")]
        public bool WorkMon { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [WorkTue].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [WorkTue]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='WorkTue']")]
        public bool WorkTue { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [WorkWed].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [WorkWed]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='WorkWed']")]
        public bool WorkWed { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [WorkThu].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [WorkThu]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='WorkThu']")]
        public bool WorkThu { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [WorkFri].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [WorkFri]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='WorkFri']")]
        public bool WorkFri { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [WorkSat].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [WorkSat]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='WorkSat']")]
        public bool WorkSat { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AttchDiaryVis].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AttchDiaryVis]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AttchDiaryVis']")]
        public bool AttchDiaryVis { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DeleteAllClaimDiaries].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DeleteAllClaimDiaries]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DeleteAllClaimDiaries']")]
        public bool DeleteAllClaimDiaries { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AllowDiaryPeek].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AllowDiaryPeek]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AllowDiaryPeek']")]
        public bool AllowDiaryPeek { get; set; }

        /// <summary>
        /// Gets or sets the DiaryOrgLvl.
        /// </summary>
        /// <value>
        /// The DiaryOrgLvl.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DiaryOrgLvl']")]
        public int DiaryOrgLvl { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AutoLaunchDiary].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AutoLaunchDiary]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AutoLaunchDiary']")]
        public bool AutoLaunchDiary { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Allow TaskDescription Filter].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Allow TaskDescription Filter]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AllowTaskDescriptionFilter']")]
        public bool AllowTaskDescriptionFilter { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DefAssignedTo].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DefAssignedTo]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DefAssignedTo']")]
        public bool DefAssignedTo { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [FreezeDiaryCompletionDate].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [FreezeDiaryCompletionDate]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FreezeDiaryCompletionDate']")]
        public bool FreezeDiaryCompletionDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AdjAssignmentAutoDiary].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AdjAssignmentAutoDiary]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AdjAssignmentAutoDiary']")]
        public bool AdjAssignmentAutoDiary { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [CurrentDateForDiaries].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [CurrentDateForDiaries]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CurrentDateForDiaries']")]
        public bool CurrentDateForDiaries { get; set; }

        /// <summary>
        /// Gets or sets the ClaimantLength.
        /// </summary>
        /// <value>
        /// The ClaimantLength.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ClaimantLength']")]
        public string ClaimantLength { get; set; }

        /// <summary>
        /// Gets or sets the DenDiaries.
        /// </summary>
        /// <value>
        /// The DenDiaries.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DenDiaries']")]
        public bool DenDiaries { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AdjAssignAutoDiaryClm].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AdjAssignAutoDiaryClm]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AdjAssignAutoDiaryClm']")]
        public bool AdjAssignAutoDiaryClm { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [NotifyAssignerOfCompletion].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [NotifyAssignerOfCompletion]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='NotifyAssignerOfCompletion']")]
        public bool NotifyAssignerOfCompletion { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [RestrictRequiredDiary].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [RestrictRequiredDiary]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='RestrictRequiredDiary']")]
        public bool RestrictRequiredDiary { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DateStampText].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DateStampText]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DateStampText']")]
        public bool DateStampText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [FreezeFreeText].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [FreezeFreeText]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FreezeFreeText']")]
        public bool FreezeFreeText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AllowEditDateStamp].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AllowEditDateStamp]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AllowEditDateStamp']")]
        public bool AllowEditDateStamp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [FreezEventDesc].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [FreezEventDesc]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FreezEventDesc']")]
        public bool FreezEventDesc { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DateEventDesc].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DateEventDesc]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DateEventDesc']")]
        public bool DateEventDesc { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [FreezLocDesc].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [FreezLocDesc]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FreezLocDesc']")]
        public bool FreezLocDesc { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseLegacyComments].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseLegacyComments]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UseLegacyComments']")]
        public bool UseLegacyComments { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [FreezeSuppFreeText].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [FreezeSuppFreeText]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FreezeSuppFreeText']")]
        public bool FreezeSuppFreeText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [FreezePayOrderFreeText].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [FreezePayOrderFreeText]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FreezePayOrderFreeText']")]
        public bool FreezePayOrderFreeText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DateStampHTMLText].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DateStampHTMLText]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='DateStampHTMLText']")]
        public bool DateStampHTMLText { get; set; }

        /// <summary>
        /// Gets or sets the MemoHeight.
        /// </summary>
        /// <value>
        /// The MemoHeight.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='MemoHeight']")]
        public int MemoHeight { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AllowEditDateAdjuster].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AllowEditDateAdjuster]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AllowEditDateAdjuster']")]
        public bool AllowEditDateAdjuster { get; set; }
		
		/// <summary>
        /// Gets or sets a value indicating whether [UseAdjusterStatusTracking].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseAdjusterStatusTracking]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseAdjusterStatusTracking']")]
        public bool UseAdjusterStatusTracking { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [FreezeExistingNotes].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [FreezeExistingNotes]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FreezeExistingNotes']")]
        public bool FreezeExistingNotes { get; set; }

        /// <summary>
        /// Gets or sets the EnhanceNotesPrintOrder1.
        /// </summary>
        /// <value>
        /// The EnhanceNotesPrintOrder1.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EnhanceNotesPrintOrder1']")]
        public int EnhanceNotesPrintOrder1 { get; set; }

        /// <summary>
        /// Gets or sets the EnhanceNotesPrintOrder2.
        /// </summary>
        /// <value>
        /// The EnhanceNotesPrintOrder2.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EnhanceNotesPrintOrder2']")]
        public int EnhanceNotesPrintOrder2 { get; set; }

        /// <summary>
        /// Gets or sets the EnhanceNotesPrintOrder3.
        /// </summary>
        /// <value>
        /// The EnhanceNotesPrintOrder3.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EnhanceNotesPrintOrder3']")]
        public int EnhanceNotesPrintOrder3 { get; set; }

        /// <summary>
        /// Gets or sets the EnhNoteTime.
        /// </summary>
        /// <value>
        /// The EnhNoteTime.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EnhNoteTime']")]
        public float EnhNoteTime { get; set; }

        /// <summary>
        /// Gets or sets the Formatted EnhanceNote Time.
        /// </summary>
        /// <value>
        /// The Formatted EnhanceNote Time.
        /// </value>
        public string TxtDaysnHours { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is oracle database.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is oracle database; otherwise, <c>false</c>.
        /// </value>
        public bool IsOracleDataBase { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [EnhNoteEditRight].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [EnhNoteEditRight]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EnhNoteEditRight']")]
        public bool EnhNoteEditRight { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [EnhNotePolicyInClaim].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [EnhNotePolicyInClaim]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EnhNotePolicyInClaim']")]
        public bool EnhNotePolicyInClaim { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AllowNotesAtClaimant].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AllowNotesAtClaimant]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AllowNotesAtClaimant']")]
        public bool AllowNotesAtClaimant { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AllowEditingOfEnhNotesPdfReport].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AllowEditingOfEnhNotesPdfReport]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AllowEditingOfEnhNotesPdfReport']")]
        public bool AllowEditingOfEnhNotesPdfReport { get; set; }

        /// <summary>
        /// Gets or sets the EnhNotesPDFReportEditingPassword.
        /// </summary>
        /// <value>
        /// The EnhNotesPDFReportEditingPassword.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EnhNotesPDFReportEditingPassword']")]
        public string EnhNotesPDFReportEditingPassword { get; set; }

        /// <summary>
        /// Gets or sets the NoteType For Mail attachment.
        /// </summary>
        /// <value>
        /// The NoteType For Mail attachment.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='NoteType']")]
        public Codes NoteTypeForMail { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [TaskManagerDiary].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [TaskManagerDiary]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TaskManagerDiary']")]
        public bool TaskManagerDiary { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [TaskManagerDiaryNotification].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [TaskManagerDiaryNotification]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TaskManagerDiaryNotification']")]
        public int TaskManagerDiaryNotification { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [TaskMgrJobFiles].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [TaskMgrJobFiles]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TaskMgrJobFiles']")]
        public bool TaskMgrJobFiles { get; set; }

        /// <summary>
        /// TaskManager Email Flag
        /// </summary>
        /// /// <value>
        ///   <c>true</c> if [TaskManager Email Notification Enabled]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TaskManagerEmail']")]
        public bool TaskManagerEmailFlag { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TMDiaryNotification']")]
        public bool TaskManagerDiaryFlag { get; set; }
        /// <summary>
        /// Gets or sets the TMEmailNotification.
        /// </summary>
        /// <value>
        /// The TMEmailNotification.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/TMEmailNotification")]
        public int TMEmailNotification { get; set; }

        /// <summary>
        /// Gets or sets the lstEmailUsers.
        /// </summary>
        /// <value>
        /// The lstEmailUsers.
        /// </value>
        public List<UserGroup> TMEmailUsersList { get; set; }

        public List<UserGroup> TMDiaryUsersList { get; set; }

        /// <summary>
        /// Gets or sets the TMUserIdStr.
        /// </summary>
        /// <value>
        /// The TMUserIdStr.
        /// </value>
        [JsonIgnore]
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TMUserIdList']/UserGroup", RowNodeName = "TMUserGroup")]
        public List<string> TMUserIdList { get; set; }

        /// <summary>
        /// Gets or sets the TMUserIdStr.
        /// </summary>
        /// <value>
        /// The TMUserIdStr.
        /// </value>
        [JsonIgnore]
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TMDiaryUserIdList']/UserGroup", RowNodeName = "TMUserGroup")]
        public List<string> TMDiaryUserIdList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UsePolicyInterface].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UsePolicyInterface]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UsePolicyInterface']")]
        public bool UsePolicyInterface { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseStagingPolicySystem].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseStagingPolicySystem]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseStagingPolicySystem']")]
        public bool UseStagingPolicySystem { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AllowPolicySearch].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AllowPolicySearch]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AllowPolicySearch']")]
        public bool AllowPolicySearch { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [NoReqFieldsForPolicySearch].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [NoReqFieldsForPolicySearch]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='NoReqFieldsForPolicySearch']")]
        public bool NoReqFieldsForPolicySearch { get; set; }

        /// <summary>
        /// Gets or sets the PolicySearchCount.
        /// </summary>
        /// <value>
        /// The PolicySearchCount.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='PolicySearchCount']")]
        public int PolicySearchCount { get; set; }

        /// <summary>
        /// Gets or sets the Search External Policies.
        /// </summary>
        /// <value>
        /// The Search External Policies.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/PolicyCvgType")]
        public int SearchExternalPolicy { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseCodeMapping].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseCodeMapping]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseCodeMapping']")]
        public bool UseCodeMapping { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UploadCheckTotal].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UploadCheckTotal]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UploadCheckTotal']")]
        public bool UploadCheckTotal { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [ShowMediaViewButton].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ShowMediaViewButton]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ShowMediaViewButton']")]
        public bool ShowMediaViewButton { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [OpenPointPolicy].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [OpenPointPolicy]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='OpenPointPolicy']")]
        public bool OpenPointPolicy { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AllowAutoLogin].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AllowAutoLogin]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AllowAutoLogin']")]
        public bool AllowAutoLogin { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [EnableTPAAccess].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [EnableTPAAccess]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EnableTPAAccess']")]
        public bool EnableTPAAccess { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [RMXLSSEnable].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [RMXLSSEnable]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='RMXLSSEnable']")]
        public bool RMXLSSEnable { get; set; }

        /// <summary>
        /// Gets or sets the isMulticurrency.
        /// </summary>
        /// <value>
        /// The isMulticurrency.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='IsMulticurrency']")]
        public int IsMulticurrency { get; set; }

        /// <summary>
        /// Gets or sets the isEnhancedPolicy.
        /// </summary>
        /// <value>
        /// The isEnhancedPolicy.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='IsEnhancedPolicy']")]
        public int IsEnhancedPolicy { get; set; }

        /// <summary>
        /// Gets or sets the IsFinancialkeyPolicyType.
        /// </summary>
        /// <value>
        /// The IsFinancialkeyPolicyType.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='IsFinancialkeyPolicyType']")]
        public bool IsFinancialkeyPolicyType { get; set; }

        /// <summary>
        /// Gets or sets the PrioritizeAdj.
        /// </summary>
        /// <value>
        /// The PrioritizeAdj.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='PrioritizeAdj']")]
        public bool PrioritizeAdj { get; set; }

        /// <summary>
        /// Gets or sets the LanguageFormatList.
        /// </summary>
        /// <value>
        /// The LanguageFormatList.
        /// </value>
        public List<RegionalFormat> LanguageFormatList { get; set; }

        /// <summary>
        /// Gets or sets the IncidentCollectionList.
        /// </summary>
        /// <value>
        /// The IncidentCollectionList.
        /// </value>
        public List<IDictionary<string, object>> IncidentCollectionList { get; set; }

        /// <summary>
        /// Gets or sets the OrgLevelList.
        /// </summary>
        /// <value>
        /// The OrgLevelList.
        /// </value>
        public List<IDictionary<string, object>> OrgLevelList { get; set; }

        /// <summary>
        /// Gets or sets the ClaimLobList.
        /// </summary>
        /// <value>
        /// The ClaimLobList.
        /// </value>
        public List<IDictionary<string, object>> ClaimLobList { get; set; }

        /// <summary>
        /// Gets or sets the EhnNotesSortOrderList.
        /// </summary>
        /// <value>
        /// The EhnNotesSortOrderList.
        /// </value>
        public List<IDictionary<string, object>> EhnNotesSortOrderList { get; set; }

        /// <summary>
        /// Gets or sets the FinHistoryEvalList.
        /// </summary>
        /// <value>
        /// The FinHistoryEvalList.
        /// </value>
        public List<IDictionary<string, object>> FinHistoryEvalList { get; set; }

        /// <summary>
        /// Gets or sets the AutoPopulateClaimList.
        /// </summary>
        /// <value>
        /// The AutoPopulateClaimList.
        /// </value>
        public List<IDictionary<string, object>> AutoPopulateClaimDateRptList { get; set; }

        /// <summary>
        /// Gets or sets the EnhancedNotesThresholdList.
        /// </summary>
        /// <value>
        /// The EnhancedNotesThresholdList.
        /// </value>
        public List<IDictionary<string, object>> EnhancedNotesThresholdList { get; set; }

        /// <summary>
        /// Gets or sets the SearchExternalPolicyList.
        /// </summary>
        /// <value>
        /// The SearchExternalPolicyList.
        /// </value>
        public List<IDictionary<string, object>> SearchExternalPolicyList { get; set; }

        /// <summary>
        /// Gets or sets the TaskManagerEmailList.
        /// </summary>
        /// <value>
        /// The TaskManagerEmailList.
        /// </value>
        public List<IDictionary<string, object>> TaskManagerEmailList { get; set; }

        /// <summary>
        /// Gets or sets the JurisInPolicyTrackingList.
        /// </summary>
        /// <value>
        /// The JurisInPolicyTrackingList.
        /// </value>
        public List<IDictionary<string, object>> JurisInPolicyTrackingList { get; set; }

        /// <summary>
        /// Gets or sets the AutoAssignAdjusterList.
        /// </summary>
        /// <value>
        /// The AutoAssignAdjusterList.
        /// </value>
        public List<IDictionary<string, object>> AutoAssignAdjusterList { get; set; }

        /// <summary>
        /// Gets or sets the Document Attach Notification Option List.
        /// </summary>
        /// <value>
        /// The Document Attach Notification Option List.
        /// </value>
        public List<IDictionary<string, object>> DocAttachNotificationOptionList { get; set; }

        /// <summary>
        /// Gets or sets the Notify Adjuster Option List.
        /// </summary>
        /// <value>
        /// The Notify Adjuster Option List.
        /// </value>
        public List<IDictionary<string, object>> NotifyAdjusterOptionList { get; set; }
        
		 /// <summary>
        /// Gets or sets the Activation code to enable Copart .
        /// </summary>
	
		 public string UseCopartActivationCode { get; set; } 
		/// <summary>
        /// <c>true</c> if [UseCopart]; otherwise, <c>false</c>.
        /// </summary>
        /// <value>
        /// The UseCopart.
        /// </value>
       
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseCopart']")]
        public bool UseCopart { get; set; }

        /// <summary>
        /// Gets or sets the CopartThirdPartyInterface.
        /// </summary>
        /// <value>
        /// The CopartThirdPartyInterface.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CopartThirdPartyInterface']")]
        
		public string CopartThirdPartyInterface { get; set; }

         /// <summary>
        /// Gets or sets the CopartCompanyCode.
        /// </summary>
        /// <value>
        /// The CopartCompanyCode.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CopartCompanyCode']")]
        
		public string CopartCompanyCode { get; set; }
        
		  /// <summary>
        /// Gets or sets the CopartSellerCodeAppraised.
        /// </summary>
        /// <value>
        /// The CopartSellerCodeAppraised.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CopartSellerCodeAppraised']")]
        
		public string CopartSellerCodeAppraised { get; set; }
          /// <summary>
        /// Gets or sets the CopartVendorCode.
        /// </summary>
        /// <value>
        /// The CopartVendorCode.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CopartVendorCode']")]
        
		public string CopartVendorCode { get; set; }
          /// <summary>
        /// Gets or sets the CopartSellerCodeSold.
        /// </summary>
        /// <value>
        /// The CopartSellerCodeSold.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CopartSellerCodeSold']")]
       
	    public string CopartSellerCodeSold { get; set; }


       
        /// Gets or sets the CopartUrl.
        /// </summary>
        /// <value>
        /// The CopartUrl.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CopartUrl']")]
        
        public string CopartUrl { get; set; }

        /// Gets or sets the CopartApsAuthUrl.
        /// </summary>
        /// <value>
        /// The CopartApsAuthUrl.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CopartApsAuthUrl']")]

        public string CopartApsAuthUrl { get; set; }

        /// Gets or sets the CopartApsUrl.
        /// </summary>
        /// <value>
        /// The CopartApsUrl.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CopartApsUrl']")]

        public string CopartApsUrl { get; set; }

        /// Gets or sets the CopartApsUserName.
        /// </summary>
        /// <value>
        /// The CopartApsUserName.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CopartApsUserName']")]

        public string CopartApsUserName { get; set; }

        /// Gets or sets the CopartApsPwd.
        /// </summary>
        /// <value>
        /// The CopartApsPwd.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CopartApsPwd']")]

        public string CopartApsPwd { get; set; }

        /// <summary>
        /// Gets or sets the UseWorkflow.
        /// </summary>
        /// <value>
        /// The UseDigital360.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseWorkflow']")]
        public bool UseWorkflow { get; set; }

        /// <summary>
        /// Gets or sets the WorkflowUrl.
        /// </summary>
        /// <value>
        /// The Digital360Url.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='WorkflowUrl']")]
        public string WorkflowUrl { get; set; }

        /// <summary>
        /// Gets or sets the UseWorkflow Activation Code.
        /// </summary>
        public string UseWorkflowActivationCode { get; set; }
          /// <summary>
        /// Gets or sets the Activation code to enable Verisk .
        /// </summary>
	
		 public string UseVeriskActivationCode { get; set; } 

         /// <summary>
        /// Gets or sets the UseVerisk.
        /// </summary>
        /// <value>
        /// UseVerisk.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseVerisk']")]
        public bool UseVerisk { get; set; }
         /// <summary>
        /// Gets or sets the VeriskAuthToken.
        /// </summary>
        /// <value>
        /// VeriskAuthToken.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='VeriskAuthToken']")]
        public string VeriskAuthToken { get; set; }

         /// <summary>
        /// Gets or sets the HailService.
        /// </summary>
        /// <value>
        /// HailService.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='HailService']")]
        public string HailService { get; set; }

        /// <summary>
        /// Gets or sets the HailHistoryService.
        /// </summary>
        /// <value>
        /// HailHistoryService.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='HailHistoryService']")]
        public string HailHistoryService { get; set; }

         /// <summary>
        /// Gets or sets the WindService.
        /// </summary>
        /// <value>
        /// WindService.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='WindService']")]
        public string WindService { get; set; }

        /// <summary>
        /// Gets or sets the WindHistoryService.
        /// </summary>
        /// <value>
        /// WindHistoryService.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='WindHistoryService']")]
        public string WindHistoryService { get; set; }

         /// <summary>
        /// Gets or sets the LightningService.
        /// </summary>
        /// <value>
        /// LightningService.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='LightningService']")]
        public string LightningService { get; set; }

          /// <summary>
        /// Gets or sets the LightningHistoryService.
        /// </summary>
        /// <value>
        /// LightningHistoryService.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='LightningHistoryService']")]
        public string LightningHistoryService { get; set; }

          /// <summary>
        /// Gets or sets the VeriskMicroserviceUrl.
        /// </summary>
        /// <value>
        /// VeriskMicroserviceUrl.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='VeriskMicroserviceUrl']")]
        public string VeriskMicroserviceUrl { get; set; }

        /// <summary>
        /// Gets or sets the theme dark mode.
        /// </summary>
        /// <value>
        /// The UseThemeDarkMode.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseThemeDarkMode']")]
        public bool IsDarkMode { get; set; }

        /// <summary>
        /// Gets or sets the theme dark mode.
        /// </summary>
        /// <value>
        /// The UseThemeDarkMode.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TransparentModeId']")]
        public string BackgroundId { get; set; }

        /// <summary>
        /// Gets or sets the theme dark mode.
        /// </summary>
        /// <value>
        /// The UseThemeDarkMode.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseTransparentMode']")]
        public bool IsTransparent { get; set; }

        /// <summary>
        /// Gets or sets the ThemeColor.
        /// </summary>
        /// <value>
        /// The ThemeColor.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ThemeColor']")]
        public ThemeColor ThemeColor { get; set; }

        /// <summary>
        /// Gets or sets the UseCloudEmailSetting.
        /// </summary>
        /// <value>
        /// The UseCloudEmailSetting.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/USECLOUDEMAILSETTTING")]
        public bool UseCloudEmailSetting { get; set; }

        /// <summary>
        /// Gets or sets the Activation code to enable RiskStream .
        /// </summary>
        public string UseRiskStreamActivationCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use RiskStream].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use RiskStream]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseRiskStream']")]
        public bool UseRiskStream { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Automatically Push Claims To RiskStream].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Automatically Push Claims To RiskStream]]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ClaimsToRiskStream']")]
        public bool ClaimsToRiskStream { get; set; }

        /// <summary>
        /// Gets or sets the RiskStreamAPIURL.
        /// </summary>
        /// <value>
        /// The RiskStreamAPIURL.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='RiskStreamAPIURL']")]
        public string RiskStreamAPIURL { get; set; }

        /// <summary>
        /// Gets or sets the RiskStreamTPInd.
        /// </summary>
        /// <value>
        /// The RiskStreamTPInd.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='RiskStreamTPInd']")]
        public string RiskStreamTPInd { get; set; }

        /// <summary>
        /// Gets or sets the RSClaimType.
        /// </summary>
        /// <value>
        /// The ClaimType.
        /// </value>
        public List<Codes> RSClaimType { get; set; }

        /// <summary>
        /// Gets or sets the RSClaimType List.
        /// </summary>
        /// <value>
        /// The RSClaimType List.
        /// </value>
        [JsonIgnore]
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='RSClaimTypeIdList']/RSClaimType", RowNodeName = "RSClaimId")]
        public List<int> RSClaimTypeIdList { get; set; }

        public List<UserGroup> RSDiaryUsersList { get; set; }

        /// <summary>
        /// Gets or sets the RSUserIdStr.
        /// </summary>
        /// <value>
        /// The RSUserIdStr.
        /// </value>
        [JsonIgnore]
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='RSDiaryUserIdList']/UserGroup", RowNodeName = "RSUserGroup")]
        public List<string> RSDiaryUserIdList { get; set; }

        /// <summary>
        /// Gets or sets the Default Department.
        /// </summary>
        /// <value>
        /// The Default Department.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='RSDepartment']")]
        public Codes RSDepartment { get; set; }

        /// <summary>
        /// Gets or sets the Auto Create FNOL.
        /// </summary>
        /// <value>
        /// The Auto Create FNOL.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='RSAutoCreateFNOL']")]
        public bool RSAutoCreateFNOL { get; set; }

        /// <summary>
        /// Gets or sets the RSFnolStatusCode.
        /// </summary>
        /// <value>
        /// The RSFnolStatusCode.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='RSFnolStatusCode']")]
        public Codes RSFnolStatusCode { get; set; }

        /// <summary>
        /// Gets or sets the Activation code to enable Franco Signor .
        /// </summary>
        public string UseFrancoSignorActivationCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use FrancoSignor].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use UseFrancoSignor]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseFrancoSignor']")]
        public bool UseFrancoSignor { get; set; }

        /// <summary>
        /// Gets or sets the FrancoEndPointUrl.
        /// </summary>
        /// <value>
        ///  The FrancoEndPointUrl.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FrancoEndPointUrl']")]
        public string FrancoEndPointUrl { get; set; }

        /// <summary>
        /// Gets or sets the FrancoUser.
        /// </summary>
        /// <value>
        /// The FrancoUser.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FrancoUser']")]
        public string FrancoUser { get; set; }

        /// <summary>
        /// Gets or sets the FrancoPwd.
        /// </summary>
        /// <value>
        /// The MSPNavigatorPassword.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FrancoPwd']")]
        public string FrancoPwd { get; set; }


        /// <summary>
        /// Ivans starts
        /// Gets or sets the UseIvans.
        /// </summary>
        /// <value>
        /// UseIvans.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseIvans']")]
        public bool UseIvans { get; set; }

        /// <summary>
        /// UseIvansActivationCode
        /// </summary>
        public string UseIvansActivationCode { get; set; }

        /// <summary>
        /// Gets or sets the IvansAuthToken.
        /// </summary>
        /// <value>
        /// IvansAuthToken.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='IvansAuthToken']")]
        public string IvansAuthToken { get; set; }

        /// <summary>
        /// Gets or sets the IvansCarrierID.
        /// </summary>
        /// <value>
        /// IvansCarrierID.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='IvansCarrierID']")]
        public string IvansCarrierID { get; set; }

        /// <summary>
        /// Gets or sets the IvansPassword.
        /// </summary>
        /// <value>
        /// IvansPassword.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='IvansPassword']")]
        public string IvansPassword { get; set; }

        /// <summary>
        /// Gets or sets the IvansUrl.
        /// </summary>
        /// <value>
        /// IvansUrl.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='IvansUrl']")]
        public string IvansUrl { get; set; }

        /// <summary>
        /// Gets or sets the IvansMicroserviceUrl.
        /// </summary>
        /// <value>
        /// IvansMicroserviceUrl.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='IvansMicroserviceUrl']")]
        public string IvansMicroserviceUrl { get; set; }


        //ivans ends

        /// <summary>
        /// Gets or sets a value indicating whether [ExecSummaryinOfflineMode].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ExecSummaryinOfflineMode]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ExecSummaryinOfflineMode']")]
        public bool ExecSummaryinOfflineMode { get; set; }

        /// <summary>
        /// Gets or sets the Executive Summary Notes Threshold.
        /// </summary>
        /// <value>
        /// The MemoHeight.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ExecSummaryNotesThreshold']")]
        public int ExecSummaryNotesThreshold { get; set; }

        /// <summary>
        /// Gets or sets the Executive Summary Split Threshold.
        /// </summary>
        /// <value>
        /// The MemoHeight.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ExecSummarySplitThreshold']")]
        public int ExecSummarySplitThreshold { get; set; }


    }
}
