
using System.Collections.Generic;

namespace Claims.UtilitiesAPI.Models
{
    public class LOBParameter : ViewModel
    {
        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/SelectedLineOfBusiness")]
        public int LineOfBusiness { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/LineOfBusiness", RowNodeName = "Types")]
        public List<Dictionary<string, object>> LineOfBusinessList { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/optClosedReserves1")]
        public int CloseSetReserveToZero { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/optClosedReserves3")]
        public int CloseSetNegativeReserveToZero { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/optClosedReserves4")]
        public int DoNothingFlag { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/ResClaimType")]
        public bool ReserveClaimType { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/ClaimTypes", RowNodeName = "Types")]
        public List<Dictionary<string, object>> lstClaimType { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/SelectedClaimTypes")]
        public int ClaimType { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/ReserveTypes/Reserves", RowNodeName = "Reserve")]
        public List<Dictionary<string, object>> ReserveTypeCodeList { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/MedicalReserveTypes/MedicalReserves", RowNodeName = "Reserve")]
        public List<Dictionary<string, object>> MedicalReserveTypeCodeList { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/AdjustReservesCheck")]
        public bool AutoAdjustReserves { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/AutoAdjustPerReserve")]
        public bool AutoAdjustPerReserve { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/RsvAdjType")]
        public int AutoAdjustReserveOptions { get; set; }

        public List<IDictionary<string, object>> AutoAdjustReserveOptionsList { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/AdjRsvPercent")]
        public string AdjustReservePercent { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/chkInsuff")]
        public bool CheckInsufficientReserve { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/chkEnableDiary")]
        public bool EnableDiaryForReserve { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/chkEnableDiaryForAutoChecks")]
        public bool EnableDiaryForAutoChecks { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/chkInsuffAutoPay")]
        public bool CheckInsufficientReserveAutoCheck { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/NoResAdjBelowZero")]
        public bool NoNegativeReserve { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/PreventCollectionForAllRsvTypes")]
        public bool PreventCollectionsForReserve { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/PreventCollectionForPerRsvTypes")]
        public bool PreventCollectionsForPerReserve { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/AllocateAutoChecks")]
        public bool AllocateAutoChecks { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/DisplayAllocation")]
        public bool DisplayReserveAllocation { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/UseReserveWorksheet")]
        public bool UseReserveWorksheet { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/AttachReserveWorksheet")]
        public bool AttachReserveWorksheet { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/ReasonCommentsRequiredRSW")]
        public bool ReasonCommentsRequiredRSW { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/RSWCLaimTypes", RowNodeName = "Types")]
        public List<Dictionary<string, object>> RSWCLaimTypeCodeList { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/RSWCLaimStatus", RowNodeName = "Types")]
        public List<Dictionary<string, object>> RSWCLaimStatusCodeList { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/IncClmTypeFlag")]
        public bool IncludeClaimType { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/IncYearFlag")]
        public bool IncludeYear { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/optTrigger")]
        public int ClaimOrEventYear { get; set; }

        public List<IDictionary<string, object>> ClaimOrEventYearList { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/IncLobCodeFlag")]
        public bool IncludeLobCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/IncOrgFlag")]
        public bool IncludeOrg { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/LevelTypes", RowNodeName = "Types")]
        public List<Dictionary<string, object>> OrgLevelList { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/SelectedLevelTypes")]
        public int OrgLevel { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/Duplicate")]
        public bool CheckDuplicateClaim { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/DupNoOfDays")]
        public int DuplicateNoOfDays { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/DupCriteriaValues")]
        public int DuplicateClaimCriteria { get; set; }

        public List<IDictionary<string, object>> DuplicateClaimCriteriaList { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/UseAdjusterText")]
        public bool UseAdjusterText { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/UseEnhancedNotes")]
        public bool UseEnhancedNotes { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/UseClaimComments")]
        public bool UseClaimComments { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/UseMultipleClasses")]
        public bool UseMultipleClasses { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/PeriodTypes", RowNodeName = "Types")]
        public List<Dictionary<string, object>> ClaimDurationList { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/SelectedPeriodTypes")]
        public int ClaimDuration { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/WeeksPerMonth")]
        public string WeeksPerMonth { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/CaptionTypes", RowNodeName = "Types")]
        public List<Dictionary<string, object>> OrgForClaimCaptionLevelList { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/SelectedCaptionTypes")]
        public int OrgForClaimCaptionLevel { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/UseISOClaimSubmission")]
        public bool UseISOClaimSubmission { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/IsPolicyFilter")]
        public bool IsPolicyFilter { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/DirectToPrinter")]
        public bool DirectToPrinter { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/PrinterName")]
        public string PrinterName { get; set; }

        public int PrinterId { get; set; }

        public List<IDictionary<string, object>> PrinterList { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/PaperBinForLetters")]
        public int PaperBinForLetters { get; set; }

        public List<IDictionary<string, object>> PaperBinList { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/UseAWD")]
        public bool UseAWD { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/AutoCloseOptions/AutoCloseTransTypeCode", RowNodeName = "Types")]
        public List<Dictionary<string, object>> AutoCloseTransTypeCodeList { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/AutoCloseOptions/IncludeScheduledChecks")]
        public bool IncludeScheduledChecks { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/AutoAdjustOptions/AutoAdjustTransTypeCode", RowNodeName = "Types")]
        public List<Dictionary<string, object>> AutoAdjustTransTypeCodeList { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/CollOptions/RsvCollRsvTypeCode", RowNodeName = "Types")]
        public List<Dictionary<string, string>> RsvCollRsvTypeCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/UseEnhPol")]
        public bool UseEnhPol { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/PolClaimDuplicateFlag")]
        public bool PolicyClaimDuplicate { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/PolClaimDupXDays")]
        public int PolClaimDupNoOfDays { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/SelectedPolClaimDuplicateCriteria")]
        public int PolicyDuplicateCriteria { get; set; }

        public List<IDictionary<string, object>> PolicyDuplicateCriteriaList { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ClaimOptions/UseLimitTracking")]
        public bool UsePolicyLimitTracking { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/AddRecoveryReservetoTotalBalanceAmount")]
        public bool AddRecoveryReservetoTotalBalanceAmount { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/AddRecoveryReservetoTotalIncurredAmount")]
        public bool AddRecoveryReservetoTotalIncurredAmount { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/CollResBal")]
        public bool CalculateCollectionInResBal { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/CollIncBal")]
        public bool CalculateCollectionInIncurredBal { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/PerRsvCollInRsvBal")]
        public bool PerRsvCollInRsvBal { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/PerRsvCollInIncBal")]
        public bool PerRsvCollInIncBal { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/PerReserveTypesBalance/Reserves", RowNodeName = "Reserve")]
        public List<Dictionary<string, object>> PerReserveTypesBalance { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/ReserveOptions/PerReserveTypesIncurred/Reserves", RowNodeName = "Reserve")]
        public List<Dictionary<string, object>> PerReserveTypesIncurred { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleOptions/AllowToApplyDedPayments")]
        public bool CalculateDeductiblePayments { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleOptions/PreventPrintZeroCheck")]
        public bool PreventPrintZeroCheck { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleOptions/DedRecoveryIdentifierChar")]
        public string DedRecoveryIdentifierChar { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleOptions/ManualDedRecoveryIdentifierChar")]
        public string ManualDedRecoveryIdentifierChar { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleOptions/ShowRecoveryReserveRowWhenDeductibleIsOn")]
        public bool ShowRecoveryReserveRowWhenDeductibleIsOn { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleReserveMappingOptions/DedReserveType/DeductibleReserves", RowNodeName = "option")]
        public List<Dictionary<string, string>> DeductibleReservesTypeList { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleOptions/systemcontrol[@name ='DedRecReserveTypeMapping']")]
        public Codes DedRecReserveTypeMapping { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleOptions/systemcontrol[@name ='ReserveSubTypeMapping']")]
        public Codes ReserveSubTypeMapping { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleOptions/systemcontrol[@name ='DedRecTransactionTypeMapping']")]
        public Codes DedRecTransactionTypeMapping { get; set; }

        public List<DeductibleReserveMapping> DeductibleReserveMappingList { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/DeductibleOptions/ToStoreMasterRecoveryCodeMapping")]
        public int ToStoreMasterRecoveryCodeMapping { get; set; }

        [Mapping(rmARef = "/Instance/Document/LOB/LOBParms/Options/PaymentOptions/DisablePaymentDateValidation")]
        public bool DisablePaymentDateValidation { get; set; }
    }
}
