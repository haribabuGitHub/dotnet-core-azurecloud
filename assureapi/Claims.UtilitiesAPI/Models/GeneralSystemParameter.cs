using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Claims.UtilitiesAPI.Models;

namespace Claims.UtilitiesAPI.Models
{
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
        public string SelectedClaimLink { get; set; }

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
        public string EvCaptionLevel { get; set; }

        /// <summary>
        /// Gets or sets the ev include year flag.
        /// </summary>
        /// <value>
        /// The ev include year flag.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EvIncludeYearFlag']")]
        public bool EvIncludeYearFlag { get; set; }

        /// <summary>
        /// Gets or sets the automatic select policy.
        /// </summary>
        /// <value>
        /// The automatic select policy.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AutoSelectPolicy']")]
        public bool AutoSelectPolicy { get; set; }

        /// <summary>
        /// Gets or sets the automatic number veh.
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
        /// Gets or sets the default time.
        /// </summary>
        /// <value>
        /// The default time.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DefaultTime']")]
        public bool DefaultTime { get; set; }

        /// <summary>
        /// Gets or sets the billing flag.
        /// </summary>
        /// <value>
        /// The billing flag.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='BillingFlag']")]
        public bool BillingFlag { get; set; }

        /// <summary>
        /// Activation code to enable Policy Billing setting
        /// </summary>
        public string BillingFlagActivationCode { get; set; }

        /// <summary>
        /// Gets or sets the enable VSS.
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
        /// Gets or sets the Use Incident Collection.
        /// </summary>
        /// <value>
        /// The Use Incident Collection.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseIncidentCollection']")]
        public string UseIncidentCollection { get; set; }

        /// <summary>
        /// Activation code to enable Incident Collection setting
        /// </summary>
        public string UseIncidentCollectionActivationCode { get; set; }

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
        /// Gets or sets the use broker bes.
        /// </summary>
        /// <value>
        /// The use broker bes.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='UseBrokerBES']")]
        public bool UseBrokerBES { get; set; }

        /// <summary>
        /// Gets or sets the type of the use PRGRM.
        /// </summary>
        /// <value>
        /// The type of the use PRGRM.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UsePrgrmType']")]
        public bool UsePrgrmType { get; set; }

        /// <summary>
        /// Gets or sets the policy drop down.
        /// </summary>
        /// <value>
        /// The policy drop down.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='PolicyDropDown']")]
        public bool PolicyDropDown { get; set; }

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
        /// Gets or sets a value indicating whether [use automatic adj].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use automatic adj]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UseAutoAdj']")]
        public bool UseAutoAdj { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use entity approval].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use entity approval]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseEntityApproval']")]
        public bool UseEntityApproval { get; set; }

        /// <summary>
        /// Gets or sets the rb automatic assign adj.
        /// </summary>
        /// <value>
        /// The rb automatic assign adj.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/RBAutoAssignAdj")]
        public string RBAutoAssignAdj { get; set; }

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
        public string State { get; set; }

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
        public string OrgTimeZoneLevel { get; set; }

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

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseBRS']")]
        public bool UseBRS { get; set; }

        /// <summary>
        /// Activation code to enable BRS setting
        /// </summary>
        public string UseBRSActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseGCLOB']")]
        public bool UseGCLOB { get; set; }

        /// <summary>
        /// Activation code to enable GC setting
        /// </summary>
        public string UseGCLobActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseDILOB']")]
        public bool UseDILOB { get; set; }

        /// <summary>
        /// Activation code to enable DI setting
        /// </summary>
        public string UseDILobActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UsePCLOB']")]
        public bool UsePCLOB { get; set; }

        /// <summary>
        /// Activation code to enable PC setting
        /// </summary>
        public string UsePCLobActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseVALOB']")]
        public bool UseVALOB { get; set; }

        /// <summary>
        /// Activation code to enable VA setting
        /// </summary>
        public string UseVALobActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseWCLOB']")]
        public bool UseWCLOB { get; set; }

        /// <summary>
        /// Activation code to enable WC setting
        /// </summary>
        public string UseWCLobActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AddAdjAsPI']")]
        public bool AddAdjAsPI { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseHCLOB']")]
        public bool UseHCLOB { get; set; }

        /// <summary>
        /// Activation code to enable HC setting
        /// </summary>
        public string UseHCLobActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseLCLOB']")]
        public bool UseLCLOB { get; set; }

        /// <summary>
        /// Activation code to enable LC setting
        /// </summary>
        public string UseLCLobActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='MulBodyInjIllMapping']")]
        public bool MulBodyInjIllMapping { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseTempAccess']")]
        public string UseTempAccess { get; set; }

        /// <summary>
        /// Activation code to enable Temporary Access setting
        /// </summary>
        public string UseTempAccessActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TypeaheadLengthEnitity']")]
        public string TypeaheadLengthEnitity { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TypeaheadLengthOthers']")]
        public string TypeaheadLengthOthers { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='MaxDiscTier']")]
        public string MaxDiscTier { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='MaxDiscounts']")]
        public string MaxDiscounts { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UsePSOReportingSys']")]
        public bool UsePSOReportingSys { get; set; }

        /// <summary>
        /// Activation code to enable PSO Reporting setting
        /// </summary>
        public string UsePSOReportingSysActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='PSOEventTypes']/PSOEventType", RowNodeName = "EventType")]
        public List<Dictionary<string, string>> PSOEventTypes { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseClaimantName']")]
        public bool UseClaimantName { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EnableClaimActivityLog']")]
        public bool EnableClaimActivityLog { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AddClaimantPI']")]
        public bool AddClaimantPI { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='StatusActive']")]
        public bool StatusActive { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='StrataWare']")]
        public bool StrataWare { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EnableSingleuser']")]
        public bool EnableSingleuser { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='StratawareUserName']")]
        public string StratawareUserName { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='StratawareUserID']")]
        public string StratawareUserID { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseEntityRole']")]
        public bool UseEntityRole { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='StratawareConsumerUrl']")]
        public string StratawareConsumerUrl { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='StratwareServiceUrl']")]
        public string StratwareServiceUrl { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EnhancedNotesThreshold']")]
        public string EnhancedNotesThreshold { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='SearchCodeDescription']")]
        public bool SearchCodeDescription { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseInsuredClaimDept']")]
        public bool UseInsuredClaimDept { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UseAutoClaimReported']")]
        public bool UseAutoClaimReported { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/RBAutoAssignClaimReported")]
        public string RBAutoAssignClaimReported { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FNOLReserve']")]
        public bool FNOLReserve { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UnitStat']")]
        public bool UnitStat { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AutoPopulateDpt']")]
        public bool AutoPopulateDpt { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AutoFillDpteid']")]
        public Codes AutoFillDpteid { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseSSO']")]
        public bool UseSSO { get; set; }

        /// <summary>
        /// Activation code to enable SSO setting
        /// </summary>
        public string UseSSOActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseRuleEngine']")]
        public bool UseRuleEngine { get; set; }

        /// <summary>
        /// Activation code to enable Rule Engine setting
        /// </summary>
        public string UseRuleEngineActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseCLUEReportingFields']")]
        public bool UseCLUEReportingFields { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseToken']")]
        public bool UseToken { get; set; }

        /// <summary>
        /// Activation code to enable Token setting
        /// </summary>
        public string UseTokenActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CanvasDocumentType']")]
        public Codes CanvasDocumentType { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseDocumentSearch']")]
        public bool UseDocumentSearch { get; set; }

        /// <summary>
        /// Activation code to enable Document Search setting
        /// </summary>
        public string UseDocumentSearchActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseMedicalManagement']")]
        public bool UseMedicalManagement { get; set; }

        /// <summary>
        /// Activation code to enable Medical Management setting
        /// </summary>
        public string UseMedicalManagementActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/FinHis")]
        public string FinHis { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='SmtpSvr']")]
        public string SmtpSvr { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='DoOfacCheck']")]
        public bool DoOfacCheck { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='P2Url']")]
        public string P2Url { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='P2Login']")]
        public string P2Login { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='P2Pass']")]
        public string P2Pass { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UseQualityMgt']")]
        public bool UseQualityMgt { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FileSizeLimitForOutlook']")]
        public string FileSizeLimitForOutlook { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EnableFAS']")]
        public bool EnableFAS { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FileLocationSelection']")]
        public string FileLocationSelection { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='SharedLocation']")]
        public string SharedLocation { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FASServer']")]
        public string FASServer { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FASUserId']")]
        public string FASUserId { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FASPassword']")]
        public string FASPassword { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FASFolder']")]
        public string FASFolder { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UseTnE']")]
        public bool UseTnE { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='RateOrgLvl']")]
        public string RateOrgLvl { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='BankAccount']")]
        public string BankAccount { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UseAllTransTypes']")]
        public bool UseAllTransTypes { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='PrivacySettingsText']")]
        public string PrivacySettingsText { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='CodeList']")]
        public string CodeList { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='ResultLkpUp']")]
        public string ResultLkpUp { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='ResultEnhNot']")]
        public string ResultEnhNot { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ResultQuickLkpUp']")]
        public string ResultQuickLkpUp { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ResultPayeeCheckReview']")]
        public string ResultPayeeCheckReview { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DocList']")]
        public string DocList { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='PaymentHistory']")]
        public string PaymentHistory { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DiaryList']")]
        public string DiaryList { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='RecentEvents']")]
        public string RecentEvents { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AdjusterTransfer']")]
        public string AdjusterTransfer { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='RecentNotesConversation']")]
        public string RecentNotesConversation { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='RecentAttachmentsConversation']")]
        public string RecentAttachmentsConversation { get; set; }

        /// <summary>
        /// Gets or sets the type of the base currency.
        /// </summary>
        /// <value>
        /// The type of the base currency.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='BaseCurrencyType']")]
        public Codes BaseCurrencyType { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='CPUrl']")]
        public string CPUrl { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='CPUserID']")]
        public string CPUserID { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='CPPass']")]
        public string CPPass { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseTPA']")]
        public bool UseTPA { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseNMVTISReqFields']")]
        public bool UseNMVTISReqFields { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseDCIReportingFields']")]
        public string UseDCIReportingFields { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='RmxVPEnable']")]
        public bool RmxVPEnable { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='VPAPIURL']")]
        public string VPAPIURL { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='VPAuthToken']")]
        public string VPAuthToken { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseCDTIntegration']")]
        public bool UseCDTIntegration { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CDTIntegrationURL']")]
        public string CDTIntegrationURL { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionMBREnable']")]
        public bool XybionMBREnable { get; set; }

        /// <summary>
        /// Activation code to enable Xybion MBR setting
        /// </summary>
        public string XybionMBREnableActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionMBRBankAccXyb']")]
        public string XybionMBRBankAccXyb { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionMBRReserveTypeCodeXyb']")]
        public Codes XybionMBRReserveTypeCodeXyb { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionMBRTransTypeCodeXyb']")]
        public Codes XybionMBRTransTypeCodeXyb { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionMBRReserveSubTypeCodeXyb']")]
        public Codes XybionMBRReserveSubTypeCodeXyb { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionMBRURL']")]
        public string XybionMBRURL { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionMBRUserName']")]
        public string XybionMBRUserName { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionMBRPassword']")]
        public string XybionMBRPassword { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionMBRDownloadStatus']")]
        public string XybionMBRDownloadStatus { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='XybionMBRUploadStatus']")]
        public string XybionMBRUploadStatus { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGRTWEnable']")]
        public bool ODGRTWEnable { get; set; }

        /// <summary>
        /// Activation code to enable ODG RTW setting
        /// </summary>
        public string ODGRTWEnableActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGRTWAPIURL']")]
        public string ODGRTWAPIURL { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGRTWAuthToken']")]
        public string ODGRTWAuthToken { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGRCENABLE']")]
        public bool ODGRCENABLE { get; set; }

        /// <summary>
        /// Activation code to enable ODG RC setting
        /// </summary>
        public string ODGRCENABLEActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGRCAPIURL']")]
        public string ODGRCAPIURL { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGRCAUTHTOKEN']")]
        public string ODGRCAUTHTOKEN { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGMTGuidelinesEnable']")]
        public bool ODGMTGuidelinesEnable { get; set; }

        /// <summary>
        /// Activation code to enable ODGMT Guidelines setting
        /// </summary>
        public string ODGMTGuidelinesEnableActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGRMTURL']")]
        public string ODGRMTURL { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGMTUserName']")]
        public string ODGMTUserName { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ODGMTPwd']")]
        public string ODGMTPwd { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='UseClaimDelTool']")]
        public bool UseClaimDelTool { get; set; }

        /// <summary>
        /// Activation code to enable Claim Deletion Tool setting
        /// </summary>
        public string UseClaimDelToolActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseDigital360']")]
        public string UseDigital360 { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='Digital360Url']")]
        public string Digital360Url { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='Digital360UserId']")]
        public string Digital360UserId { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='Digital360Password']")]
        public bool Digital360Password { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='Digital360OrganizationId']")]
        public string Digital360OrganizationId { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='Digital360TemplateId']")]
        public string Digital360TemplateId { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EventTypeCode360']")]
        public Codes EventTypeCode360 { get; set; } //to test

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EventStatusCode360']")]
        public Codes EventStatusCode360 { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='DepartmentCode360']")]
        public Codes DepartmentCode360 { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='PolicyLobCodeGC360']")]
        public Codes PolicyLobCodeGC360 { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ClaimTypeCodeGC360']")]
        public Codes ClaimTypeCodeGC360 { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='PolicyLobCodeVA360']")]
        public Codes PolicyLobCodeVA360 { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ClaimTypeCodeVA360']")]
        public Codes ClaimTypeCodeVA360 { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ClaimStatusCode360']")]
        public Codes ClaimStatusCode360 { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseScope']")]
        public bool UseScope { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CreateClaim']")]
        public bool CreateClaim { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ScopeUrl']")]
        public string ScopeUrl { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ClaimLob']")]
        public string ClaimLob { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EventTypeCode']")]
        public Codes EventTypeCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='PolicyLobCode']")]
        public Codes PolicyLobCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EventStatusCode']")]
        public Codes EventStatusCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='DepartmentCode']")]
        public Codes DepartmentCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ClaimTypeCode']")]
        public Codes ClaimTypeCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ClaimStatusCode']")]
        public Codes ClaimStatusCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EnableCustomHierarchy']")]
        public bool EnableCustomHierarchy { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='ClaimLinkLevel']/@value")]
        public string ClaimLinkLevel { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AccOwnrFnds']")]
        public bool AccOwnrFnds { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='PrvntBckDtng']")]
        public bool PrvntBckDtng { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='SubBankAcc']")]
        public bool SubBankAcc { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='PrvntModfyngRes']")]
        public bool PrvntModfyngRes { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AssignSubAcc']")]
        public bool AssignSubAcc { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='PrvntBelowPaidRes']")]
        public bool PrvntBelowPaidRes { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AccDepositBal']")]
        public bool AccDepositBal { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FltrOthrPpl']")]
        public bool FltrOthrPpl { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UseMasterBankAcc']")]
        public bool UseMasterBankAcc { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='ShowResOrphns']")]
        public bool ShowResOrphns { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AutoCrtWrkLossRest']")]
        public bool AutoCrtWrkLossRest { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UseResFilter']")]
        public bool UseResFilter { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ShowLSSInvoice']")]
        public bool ShowLSSInvoice { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='BillReviewFee']")]
        public bool BillReviewFee { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='OrgBillRevFee']/@value")]
        public string OrgBillRevFee { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AllowVoidClearedPmts']")]
        public bool AllowVoidClearedPmts { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='OrgBillLevelEntityId']")]
        public Codes OrgBillLevelEntityId { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AddPersonInvolvedAsPayeeType']")]
        public bool AddPersonInvolvedAsPayeeType { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='LSSChecksOnHold']")]
        public bool LSSChecksOnHold { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AddOrgHierarchyAsPayeeType']")]
        public bool AddOrgHierarchyAsPayeeType { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='IsPayeeAddressSelect']")]
        public bool IsPayeeAddressSelect { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AllowSummaryForBookedReserve']")]
        public bool AllowSummaryForBookedReserve { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AutoReadyToPrint']")]
        public bool AutoReadyToPrint { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CheckUserLimit']")]
        public bool CheckUserLimit { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='PayeeOrder']")]
        public bool PayeeOrder { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/OrderBankAcct")]
        public string OrderBankAcct { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='MasterBankAcc']")]
        public string MasterBankAcc { get; set; }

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

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AllowEditWCEmp']")]
        public bool AllowEditWCEmp { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='IgnoreSSNChecking']")]
        public bool IgnoreSSNChecking { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='Shift1Name']")]
        public string Shift1Name { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Shift1Start']")]
        public string Shift1Start { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Shift1End']")]
        public string Shift1End { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Shift2Name']")]
        public string Shift2Name { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Shift2Start']")]
        public string Shift2Start { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Shift2End']")]
        public string Shift2End { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Shift3Name']")]
        public string Shift3Name { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Shift3Start']")]
        public string Shift3Start { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Shift3End']")]
        public string Shift3End { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='WorkSun']")]
        public bool WorkSun { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='WorkMon']")]
        public bool WorkMon { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='WorkTue']")]
        public bool WorkTue { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='WorkWed']")]
        public bool WorkWed { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='WorkThu']")]
        public bool WorkThu { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='WorkFri']")]
        public bool WorkFri { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='WorkSat']")]
        public bool WorkSat { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AttchDiaryVis']")]
        public bool AttchDiaryVis { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DeleteAllClaimDiaries']")]
        public bool DeleteAllClaimDiaries { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AllowDiaryPeek']")]
        public bool AllowDiaryPeek { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DiaryOrgLvl']")]
        public string DiaryOrgLvl { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AutoLaunchDiary']")]
        public bool AutoLaunchDiary { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AllowTaskDescriptionFilter']")]
        public bool AllowTaskDescriptionFilter { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DefAssignedTo']")]
        public bool DefAssignedTo { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FreezeDiaryCompletionDate']")]
        public bool FreezeDiaryCompletionDate { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AdjAssignmentAutoDiary']")]
        public bool AdjAssignmentAutoDiary { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='CurrentDateForDiaries']")]
        public bool CurrentDateForDiaries { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ClaimantLength']")]
        public string ClaimantLength { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DenDiaries']")]
        public string DenDiaries { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AdjAssignAutoDiaryClm']")]
        public bool AdjAssignAutoDiaryClm { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='NotifyAssignerOfCompletion']")]
        public bool NotifyAssignerOfCompletion { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='RestrictRequiredDiary']")]
        public bool RestrictRequiredDiary { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DateStampText']")]
        public bool DateStampText { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FreezeFreeText']")]
        public bool FreezeFreeText { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AllowEditDateStamp']")]
        public bool AllowEditDateStamp { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FreezEventDesc']")]
        public bool FreezEventDesc { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DateEventDesc']")]
        public bool DateEventDesc { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FreezLocDesc']")]
        public bool FreezLocDesc { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UseLegacyComments']")]
        public bool UseLegacyComments { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FreezeSuppFreeText']")]
        public bool FreezeSuppFreeText { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='FreezePayOrderFreeText']")]
        public bool FreezePayOrderFreeText { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='DateStampHTMLText']")]
        public bool DateStampHTMLText { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='MemoHeight']")]
        public string MemoHeight { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AllowEditDateAdjuster']")]
        public bool AllowEditDateAdjuster { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='hdAction']")]
        public string hdAction { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FreezeExistingNotes']")]
        public bool FreezeExistingNotes { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EnhanceNotesPrintOrder1']")]
        public string EnhanceNotesPrintOrder1 { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EnhanceNotesPrintOrder2']")]
        public string EnhanceNotesPrintOrder2 { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EnhanceNotesPrintOrder3']")]
        public string EnhanceNotesPrintOrder3 { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EnhNoteTime']")]
        public string EnhNoteTime { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EnhNoteEditRight']")]
        public bool EnhNoteEditRight { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EnhNotePolicyInClaim']")]
        public bool EnhNotePolicyInClaim { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AllowNotesAtClaimant']")]
        public bool AllowNotesAtClaimant { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AllowEditingOfEnhNotesPdfReport']")]
        public bool AllowEditingOfEnhNotesPdfReport { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EnhNotesPDFReportEditingPassword']")]
        public string EnhNotesPDFReportEditingPassword { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TaskManagerDiary']")]
        public bool TaskManagerDiary { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='hdUpdateTasks']")]
        public string hdUpdateTasks { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TaskManagerEmail']")]
        public bool TaskManagerEmail { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TaskMgrJobFiles']")]
        public bool TaskMgrJobFiles { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/TMEmailNotification")]
        public string TMEmailNotification { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='lstEmailUsers']")]
        public string lstEmailUsers { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TMUserIdStr']")]
        public string TMUserIdStr { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='TMUserStr']")]
        public string TMUserStr { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='hdnTMUserStr']")]
        public string hdnTMUserStr { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='hdnTMGroupStr']")]
        public string hdnTMGroupStr { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='hdnTMLstGroups']")]
        public string hdnTMLstGroups { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='hdnTMLstUsers']")]
        public string hdnTMLstUsers { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='hdnlstDisplayUserList']")]
        public string hdnlstDisplayUserList { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UsePolicyInterface']")]
        public bool UsePolicyInterface { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseStagingPolicySystem']")]
        public bool UseStagingPolicySystem { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AllowPolicySearch']")]
        public bool AllowPolicySearch { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='NoReqFieldsForPolicySearch']")]
        public bool NoReqFieldsForPolicySearch { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='PolicySearchCount']")]
        public string PolicySearchCount { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/PolicyCvgType")]
        public string PolicyCvgType { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseCodeMapping']")]
        public bool UseCodeMapping { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UploadCheckTotal']")]
        public bool UploadCheckTotal { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='ShowMediaViewButton']")]
        public bool ShowMediaViewButton { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='OpenPointPolicy']")]
        public bool OpenPointPolicy { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='AllowAutoLogin']")]
        public bool AllowAutoLogin { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='EnableTPAAccess']")]
        public bool EnableTPAAccess { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='UseMultiCurrency']")]
        public bool UseMultiCurrency { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='RMXLSSEnable']")]
        public bool RMXLSSEnable { get; set; }

        public List<Codes> PSOEventTypeCodes { get; set; }

        public List<RegionalFormat> LanguageFormatList { get; set; }

        public List<IDictionary<string, object>> BankAccountList { get; set; }

        public List<IDictionary<string, object>> IncidentCollectionList { get; set; }

        public List<IDictionary<string, object>> OrgLevelList { get; set; }

        public List<IDictionary<string, object>> ClaimLobList { get; set; }

        public List<IDictionary<string, object>> EhnNotesSortOrderList { get; set; }

        public List<IDictionary<string, object>> FinHistoryEvalList { get; set; }

        public List<IDictionary<string, object>> AutoPopulateClaimList { get; set; }

        public List<IDictionary<string, object>> SearchExternalPolicyList { get; set; }

        public List<IDictionary<string, object>> OrderBankAccountList { get; set; }

        public List<IDictionary<string, object>> TaskManagerEmailList { get; set; }

        public List<IDictionary<string, object>> JurisInPolicyTrackingList { get; set; }

        public List<IDictionary<string, object>> AutoAssignAdjusterList { get; set; }
    }
}
