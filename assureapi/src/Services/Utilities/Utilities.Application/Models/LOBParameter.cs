
using Claims.Models;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Utilities.Application.Models
{
    public class LOBParameter : ViewModel
    {
        /// <summary>
        /// Gets or sets the LineOfBusiness.
        /// </summary>
        /// <value>
        /// The LineOfBusiness.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/SelectedLineOfBusiness")]
        [JsonIgnore]
        public int LineOfBusiness { get; set; }

        /// <summary>
        /// Gets or sets CloseSet Reserve To Zero option.
        /// </summary>
        /// <value>
        /// The CloseSet Reserve To Zero option.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/optClosedReserves1")]
        [JsonIgnore]
        public int CloseSetReserveToZero { get; set; }

        /// <summary>
        /// Gets or sets CloseSet NegativeReserve To Zero option.
        /// </summary>
        /// <value>
        /// The CloseSet NegativeReserve To Zero option.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/optClosedReserves3")]
        [JsonIgnore]
        public int CloseSetNegativeReserveToZero { get; set; }

        /// <summary>
        /// Gets or sets the Do Nothing option.
        /// </summary>
        /// <value>
        /// The Do Nothing option.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/optClosedReserves4")]
        [JsonIgnore]
        public int DoNothingFlag { get; set; }

        /// <summary>
        /// Gets or sets the  closed Claim List Options
        /// </summary>
        /// <value>
        /// The closed Claim List Options.
        /// </value>
        public int ClosedClaimListOptions { get; set; }

        /// <summary>
        /// Gets or sets the Reserves By ClaimType flag.
        /// </summary>
        /// <value>
        /// <c>true</c> if [Reserves By ClaimType]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/ResClaimType")]
        public bool ReservesByClaimType { get; set; }

        /// <summary>
        /// Gets or sets the ClaimType List.
        /// </summary>
        /// <value>
        /// The ClaimType List.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/ClaimTypes", RowNodeName = "Types")]
        public List<Dictionary<string, object>> lstClaimType { get; set; }

        /// <summary>
        /// Gets or sets the ClaimType.
        /// </summary>
        /// <value>
        /// The ClaimType.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/SelectedClaimTypes")]
        public int ClaimType { get; set; }

        /// <summary>
        /// Gets or sets the ReserveTypeCode List.
        /// </summary>
        /// <value>
        /// The ReserveTypeCode List.
        /// </value>
        //[Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/ReserveTypes/Reserves", RowNodeName = "Reserve")]
        public List<Codes> ReserveTypeCodeList { get; set; }

        /// <summary>
        /// Gets or sets the ReserveTypeCode Id.
        /// </summary>
        /// <value>
        /// The ReserveTypeCode Id.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/ReserveTypeIds")]
        [JsonIgnore]
        public string ReserveTypeCodeIds { get; set; }

        /// <summary>
        /// Gets or sets the MedicalReserveTypeCode List.
        /// </summary>
        /// <value>
        /// The MedicalReserveTypeCode List.
        /// </value>
        //[Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/MedicalReserveTypes/MedicalReserves", RowNodeName = "Reserve")]
        public List<Codes> MedicalReserveTypeCodeList { get; set; }

        /// <summary>
        /// Gets or sets the MedicalReserveTypeCode Id.
        /// </summary>
        /// <value>
        /// The MedicalReserveTypeCode Id.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/MedicalReserveTypeIds")]
        [JsonIgnore]
        public string MedicalReserveTypeCodeIds { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AutoAdjustReserves].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AutoAdjustReserves]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/AdjustReservesCheck")]
        public bool AutoAdjustReserves { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AutoAdjustReserves].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AutoAdjustReserves]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/AutoAdjustPerReserve")]
        public bool AutoAdjustPerReserve { get; set; }

        /// <summary>
        /// Gets or sets the AutoAdjustReserve Option.
        /// </summary>
        /// <value>
        /// The AutoAdjustReserve Option.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/RsvAdjType")]
        public int AutoAdjustReserveOptions { get; set; }

        /// <summary>
        /// Gets or sets the AutoAdjustReserveOptionsList.
        /// </summary>
        /// <value>
        /// The AutoAdjustReserveOptionsList.
        /// </value>
        public List<IDictionary<string, object>> AutoAdjustReserveOptionsList { get; set; }

        /// <summary>
        /// Gets or sets the CloseReserveOptionsList.
        /// </summary>
        /// <value>
        /// The CloseReserveOptionsList.
        /// </value>
        public List<IDictionary<string, object>> CloseReserveOptionsList { get; set; }

        /// <summary>
        /// Gets or sets the AutoAdjustReserve Percent.
        /// </summary>
        /// <value>
        /// The AutoAdjustReserve Percent.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/AdjRsvPercent")]
        public string AutoAdjustReservePercent { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [CheckInsufficientReserve].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [CheckInsufficientReserve]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/chkInsuff")]
        public bool CheckInsufficientReserve { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [EnableDiaryForReserve].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [EnableDiaryForReserve]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/chkEnableDiary")]
        public bool EnableDiaryForReserve { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [EnableDiaryForAutoChecks].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [EnableDiaryForAutoChecks]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/chkEnableDiaryForAutoChecks")]
        public bool EnableDiaryForAutoChecks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [CheckInsufficientReserveAutoCheck].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [CheckInsufficientReserveAutoCheck]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/chkInsuffAutoPay")]
        public bool CheckInsufficientReserveAutoCheck { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [NoNegativeReserve].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [NoNegativeReserve]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/NoResAdjBelowZero")]
        public bool NoNegativeReserve { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PreventCollectionsForReserve].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PreventCollectionsForReserve]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/PreventCollectionForAllRsvTypes")]
        public bool PreventCollectionsForReserve { get; set; }
         /// <summary>
        /// Gets or sets a value indicating whether [AllowCollectionsForAssociateReserve].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AllowCollectionsForAssociateReserve]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/AllowCollectionsForAssociateRsvTypes")]
        public bool AllowCollectionsForAssociateReserve { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PreventCollectionsForPerReserve].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PreventCollectionsForPerReserve]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/PreventCollectionForPerRsvTypes")]
        public bool PreventCollectionsForPerReserve { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AllocateAutoChecks].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AllocateAutoChecks]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/AllocateAutoChecks")]
        public bool AllocateAutoChecks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DisplayReserveAllocation].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DisplayReserveAllocation]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/DisplayAllocation")]
        public bool DisplayReserveAllocation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseReserveWorksheet].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseReserveWorksheet]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/IncClmTypeFlag")]
        public bool IncludeClaimType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Include Year].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Include Year]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/IncYearFlag")]
        public bool IncludeYear { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [ClaimOrEventYear].
        /// </summary>
        /// <value>
        ///   ClaimOrEventYear Selected.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/optTrigger")]
        public int ClaimOrEventYear { get; set; }

        /// <summary>
        /// Gets or sets a value ClaimOrEventYear List.
        /// </summary>
        /// <value>
        ///   ClaimOrEventYear List.
        /// </value>
        public List<IDictionary<string, object>> ClaimOrEventYearList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Include LobCode].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Include LobCode]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/IncLobCodeFlag")]
        public bool IncludeLobCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Include Org Hierarchy].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Include Org Hierarchy]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/IncOrgFlag")]
        public bool IncludeOrg { get; set; }

        /// <summary>
        /// Gets or sets Org Hierarchy.
        /// </summary>
        /// <value>
        ///   Org Hierarchy List.
        /// </value>
        //[Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/LevelTypes", RowNodeName = "Types")]
		[Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/LevelTypes")]
		public int OrgLevel { get; set; }

        /// <summary>
        /// Gets or sets Selected Org Hierarchy.
        /// </summary>
        /// <value>
        ///   Selected Org Hierarchy.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/LevelTypesList", RowNodeName = "Types")]
		public List<Dictionary<string, object>> OrgLevelList { get; set; }
        //public int OrgLevel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [CheckDuplicateClaim].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [CheckDuplicateClaim]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/Duplicate")]
        public bool CheckDuplicateClaim { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DuplicateNoOfDays].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DuplicateNoOfDays]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/DupNoOfDays")]
        public int DuplicateNoOfDays { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DuplicateClaimCriteria].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DuplicateClaimCriteria]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/DupCriteriaValues")]
        public int DuplicateClaimCriteria { get; set; }

        /// <summary>
        /// Gets or sets DuplicateClaimCriteria List.
        /// </summary>
        /// <value>
        ///   DuplicateClaimCriteria List.
        /// </value>
        public List<IDictionary<string, object>> DuplicateClaimCriteriaList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseAdjusterText].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseAdjusterText]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/UseAdjusterText")]
        public bool UseAdjusterText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseEnhancedNotes].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseEnhancedNotes]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/UseEnhancedNotes")]
        public bool UseEnhancedNotes { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseClaimComments].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseClaimComments]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/UseClaimComments")]
        public bool UseClaimComments { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseMultipleClasses].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseMultipleClasses]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/UseMultipleClasses")]
        public bool UseMultipleClasses { get; set; }

        /// <summary>
        /// Gets or sets ClaimDuration List.
        /// </summary>
        /// <value>
        ///   ClaimDuration List.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/PeriodTypes")]
        public int ClaimDuration { get; set; }

        /// <summary>
        /// Gets or sets Selected ClaimDuration.
        /// </summary>
        /// <value>
        ///   Selected ClaimDuration.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/PeriodTypesList", RowNodeName = "Types")]
        //public int ClaimDuration { get; set; }
		 public List<Dictionary<string, object>> ClaimDurationList { get; set; }

        /// <summary>
        /// Gets or sets WeeksPerMonth.
        /// </summary>
        /// <value>
        ///   WeeksPerMonth.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/WeeksPerMonth")]
        public string WeeksPerMonth { get; set; }

        /// <summary>
        /// Gets or sets OrgForClaimCaptionLevel List.
        /// </summary>
        /// <value>
        ///   OrgForClaimCaptionLevel List.
        /// </value>
        //[Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/CaptionTypes", RowNodeName = "Types")]
		[Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/CaptionTypes")]
        public int OrgForClaimCaptionLevel { get; set; }

        /// <summary>
        /// Gets or sets Selected OrgForClaimCaptionLevel.
        /// </summary>
        /// <value>
        ///   Selected OrgForClaimCaptionLevel.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/CaptionTypesList", RowNodeName = "Types")]
        //public int OrgForClaimCaptionLevel { get; set; }
		public List<Dictionary<string, object>> OrgForClaimCaptionLevelList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseISOClaimSubmission].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseISOClaimSubmission]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/UseISOClaimSubmission")]
        public bool UseISOClaimSubmission { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DeceasedPartyValidation].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DeceasedPartyValidation]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/DeceasedPartyValidation")]
        public bool DeceasedPartyValidation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AnnuityCurrentValue].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AnnuityCurrentValue]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/AnnuityCurrentValue")]
        public bool AnnuityCurrentValue { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [IsPolicyFilter].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [IsPolicyFilter]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/IsPolicyFilter")]
        public bool IsPolicyFilter { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DirectToPrinter].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DirectToPrinter]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/DirectToPrinter")]
        public bool DirectToPrinter { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DirectToPrinter].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DirectToPrinter]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/UseReserveAnalytics")]
        public bool UseReserveAnalytics { get; set; }

        /// <summary>
        /// Gets or sets PrinterName.
        /// </summary>
        /// <value>
        ///   PrinterName.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/PrinterName")]
        public string PrinterName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DeceasedPartyValidation].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DeceasedPartyValidation]; otherwise, <c>false</c>.
        /// </value>
        public int PrinterId { get; set; }

        /// <summary>
        /// Gets or sets Printer List.
        /// </summary>
        /// <value>
        ///   Printer List.
        /// </value>
        public List<IDictionary<string, object>> PrinterList { get; set; }

        /// <summary>
        /// Gets or sets PaperBinForLetters.
        /// </summary>
        /// <value>
        ///   PaperBinForLetters.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/PaperBinForLetters")]
        public int PaperBinForLetters { get; set; }

        /// <summary>
        /// Gets or sets Printer PaperBin List.
        /// </summary>
        /// <value>
        ///   Printer PaperBin List.
        /// </value>
        public List<IDictionary<string, object>> PaperBinList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseAWD].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseAWD]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/UseAWD")]
        public bool UseAWD { get; set; }

        /// <summary>
        /// Gets or sets AutoCloseTransTypeCode List.
        /// </summary>
        /// <value>
        ///   AutoCloseTransTypeCode List.
        /// </value>
        //[Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/AutoCloseOptions/AutoCloseTransTypeCode", RowNodeName = "Types")]
        public List<Codes> AutoCloseTransTypeCodeList { get; set; }

        /// <summary>
        /// Gets or sets AutoCloseTransTypeCodeListIds.
        /// </summary>
        /// <value>
        ///   AutoCloseTransTypeCodeListIds.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/AutoCloseOptions/AutoCloseTransTypeCodeIds")]
        [JsonIgnore]
        public string AutoCloseTransTypeCodeListIds { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [IncludeScheduledChecks].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [IncludeScheduledChecks]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/AutoCloseOptions/IncludeScheduledChecks")]
        public bool IncludeScheduledChecks { get; set; }

        /// <summary>
        /// Gets or sets AutoAdjustTransTypeCode List.
        /// </summary>
        /// <value>
        ///   AutoAdjustTransTypeCode List.
        /// </value>
        //[Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/AutoAdjustOptions/AutoAdjustTransTypeCode", RowNodeName = "Types")]
        public List<Codes> AutoAdjustTransTypeCodeList { get; set; }

        /// <summary>
        /// Gets or sets AutoAdjustTransTypeCodeListIds.
        /// </summary>
        /// <value>
        ///   AutoAdjustTransTypeCodeListIds.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/AutoAdjustOptions/AutoAdjustTransTypeCodeListIds")]
        [JsonIgnore]
        public string AutoAdjustTransTypeCodeListIds { get; set; }

        /// <summary>
        /// RsvCollRsvTypeCode List.
        /// </summary>
        /// <value>
        ///   RsvCollRsvTypeCode List.
        /// </value>
        //[Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/CollOptions/RsvCollRsvTypeCode", RowNodeName = "Types")]
        public List<Codes> RsvCollRsvTypeCodeList { get; set; }

        /// <summary>
        /// Gets or sets RsvCollRsvTypeCodeListIds.
        /// </summary>
        /// <value>
        ///   RsvCollRsvTypeCodeListIds.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/CollOptions/RsvCollRsvTypeCodeListIds")]
        [JsonIgnore]
        public string RsvCollRsvTypeCodeListIds { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseEnhPol].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseEnhPol]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/UseEnhPol")]
        public bool UseEnhPol { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PolicyClaimDuplicate].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PolicyClaimDuplicate]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/PolClaimDuplicateFlag")]
        public bool PolicyClaimDuplicate { get; set; }

        /// <summary>
        /// Gets or sets PolClaimDupNoOfDays.
        /// </summary>
        /// <value>
        ///   PolClaimDupNoOfDays.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/PolClaimDupXDays")]
        public int PolClaimDupNoOfDays { get; set; }

        /// <summary>
        /// Gets or sets PolicyDuplicateCriteria.
        /// </summary>
        /// <value>
        ///   PolicyDuplicateCriteria.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/SelectedPolClaimDuplicateCriteria")]
        public int PolicyDuplicateCriteria { get; set; }

        /// <summary>
        /// Gets or sets PolicyDuplicateCriteria List.
        /// </summary>
        /// <value>
        ///   PolicyDuplicateCriteria List.
        /// </value>
        public List<IDictionary<string, object>> PolicyDuplicateCriteriaList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UsePolicyLimitTracking].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UsePolicyLimitTracking]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/UseLimitTracking")]
        public bool UsePolicyLimitTracking { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AddRecoveryReservetoTotalBalanceAmount].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AddRecoveryReservetoTotalBalanceAmount]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/AddRecoveryReservetoTotalBalanceAmount")]
        public bool AddRecoveryReservetoTotalBalanceAmount { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AddRecoveryReservetoTotalIncurredAmount].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AddRecoveryReservetoTotalIncurredAmount]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/AddRecoveryReservetoTotalIncurredAmount")]
        public bool AddRecoveryReservetoTotalIncurredAmount { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [CalculateCollectionInResBal].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [CalculateCollectionInResBal]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/CollResBal")]
        public bool CalculateCollectionInResBal { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [CalculateCollectionInIncurredBal].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [CalculateCollectionInIncurredBal]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/CollIncBal")]
        public bool CalculateCollectionInIncurredBal { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [CalculateCollectionReserveBalancePerRes].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [CalculateCollectionReserveBalancePerRes]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/PerRsvCollInRsvBal")]
        public bool CalculateCollectionReserveBalancePerRes { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [CalculateCollectionIncurredBalancePerRes].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [CalculateCollectionIncurredBalancePerRes]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/PerRsvCollInIncBal")]
        public bool CalculateCollectionIncurredBalancePerRes { get; set; }

        /// <summary>
        /// Gets or sets PerReserveTypesBalance.
        /// </summary>
        /// <value>
        ///   PerReserveTypesBalance.
        /// </value>
        //[Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/PerReserveTypesBalance/Reserves", RowNodeName = "Reserve")]
        public List<Codes> PerReserveTypesBalance { get; set; }

        /// <summary>
        /// Gets or sets PerReserveTypesBalanceIds.
        /// </summary>
        /// <value>
        ///   PerReserveTypesBalanceIds.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/PerReserveTypesBalanceIds")]
        [JsonIgnore]
        public string PerReserveTypesBalanceIds { get; set; }

        /// <summary>
        /// Gets or sets PerReserveTypesIncurred.
        /// </summary>
        /// <value>
        ///   PerReserveTypesIncurred.
        /// </value>
        //[Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/PerReserveTypesIncurred/Reserves", RowNodeName = "Reserve")]
        public List<Codes> PerReserveTypesIncurred { get; set; }

        /// <summary>
        /// Gets or sets PerReserveTypesIncurred.
        /// </summary>
        /// <value>
        ///   PerReserveTypesIncurred.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/PerReserveTypesIncurredIds")]
        [JsonIgnore]
        public string PerReserveTypesIncurredIds { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [CalculateDeductiblePayments].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [CalculateDeductiblePayments]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleOptions/AllowToApplyDedPayments")]
        public bool CalculateDeductiblePayments { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PreventPrintZeroCheck].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PreventPrintZeroCheck]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleOptions/PreventPrintZeroCheck")]
        public bool PreventPrintZeroCheck { get; set; }

        /// <summary>
        /// Gets or sets DedRecoveryIdentifierChar.
        /// </summary>
        /// <value>
        ///   DedRecoveryIdentifierChar.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleOptions/DedRecoveryIdentifierChar")]
        public string DedRecoveryIdentifierChar { get; set; }

        /// <summary>
        /// Gets or sets ManualDedRecoveryIdentifierChar.
        /// </summary>
        /// <value>
        ///   ManualDedRecoveryIdentifierChar.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleOptions/ManualDedRecoveryIdentifierChar")]
        public string ManualDedRecoveryIdentifierChar { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [ShowRecoveryReserveRowWhenDeductibleIsOn].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ShowRecoveryReserveRowWhenDeductibleIsOn]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleOptions/ShowRecoveryReserveRowWhenDeductibleIsOn")]
        public bool ShowRecoveryReserveRowWhenDeductibleIsOn { get; set; }

        /// <summary>
        /// Gets or sets DeductibleReservesTypeList.
        /// </summary>
        /// <value>
        ///   DeductibleReservesTypeList.
        /// </value>
        //[Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleReserveMappingOptions/DedReserveType/DeductibleReserves", RowNodeName = "option")]
        public List<IDictionary<string, object>> DeductibleReservesTypeList { get; set; }

        /// <summary>
        /// Gets or sets DeductibleReservesTypeIds.
        /// </summary>
        /// <value>
        ///   DeductibleReservesTypeIds.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleReserveMappingOptions/DeductibleReservesTypeIds")]
        [JsonIgnore]
        public string DeductibleReservesTypeIds { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DedRecReserveTypeMapping].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DedRecReserveTypeMapping]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleOptions/systemcontrol[@name ='DedRecReserveTypeMapping']")]
        public Codes DedRecReserveTypeMapping { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [ReserveSubTypeMapping].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ReserveSubTypeMapping]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleOptions/systemcontrol[@name ='ReserveSubTypeMapping']")]
        public Codes ReserveSubTypeMapping { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DedRecTransactionTypeMapping].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DedRecTransactionTypeMapping]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleOptions/systemcontrol[@name ='DedRecTransactionTypeMapping']")]
        public Codes DedRecTransactionTypeMapping { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PreventPrintZeroCheck].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PreventPrintZeroCheck]; otherwise, <c>false</c>.
        /// </value>
        public List<DeductibleReserveMapping> DeductibleReserveMappingList { get; set; }

        /// <summary>
        /// Gets or sets ToStoreMasterRecoveryCodeMapping.
        /// </summary>
        /// <value>
        ///   ToStoreMasterRecoveryCodeMapping.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleOptions/ToStoreMasterRecoveryCodeMapping")]
        public int ToStoreMasterRecoveryCodeMapping { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DisablePaymentDateValidation].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DisablePaymentDateValidation]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/PaymentOptions/DisablePaymentDateValidation")]
        public bool DisablePaymentDateValidation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DisablePaymentDateValidation].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DisablePaymentDateValidation]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/UsePolicyInterface")]
        public bool UsePolicyInterface { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseReserveWorkSheet].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseReserveWorkSheet]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/UseReserveWorksheet")]
        public bool UseReserveWorksheet { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AttachReserveWorksheet].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AttachReserveWorksheet]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/AttachReserveWorksheet")]
        public bool AttachReserveWorksheet { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [ReasonCommentsRequiredRSW].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ReasonCommentsRequiredRSW]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/ReasonCommentsRequiredRSW")]
        public bool ReasonCommentsRequiredRSW { get; set; }

        /// <summary>
        /// Gets or sets ReserveWorkSheetClaimType List.
        /// </summary>
        /// <value>
        /// ReserveWorksheetClaimType List.
        /// </value>
        public List<Codes> ReserveWorksheetClaimType { get; set; }

        /// <summary>
        /// Gets or sets ReserveWorksheetClaimTypeIds.
        /// </summary>
        /// <value>
        ///   ReserveWorksheetClaimTypeIds.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/ReserveWorksheetClaimTypeIds")]
        [JsonIgnore]
        public string ReserveWorksheetClaimTypeIds { get; set; }

        /// <summary>
        /// Gets or sets ReserveWorksheetClaimStatus List.
        /// </summary>
        /// <value>
        /// ReserveWorksheetClaimStatus List.
        /// </value>
        public List<Codes> ReserveWorksheetClaimStatus { get; set; }

        /// <summary>
        /// Gets or sets ReserveWorksheetClaimStatusIds.
        /// </summary>
        /// <value>
        ///   ReserveWorksheetClaimStatusIds.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LOB/ReserveWorksheetClaimStatusIds")]
        [JsonIgnore]
        public string ReserveWorksheetClaimStatusIds { get; set; }

        /// <summary>
        /// If ShowDirectPrinter.
        /// </summary>
        public bool ShowDirectPrinter { get; set; }
    }
}
