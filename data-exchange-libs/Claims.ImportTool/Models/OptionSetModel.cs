using System.Collections.Generic;

namespace ImportTools.Models
{
    public class ImportToolsOptionset
    {
        public string TMData { get; set; }
        public ImportToolsMainTab MainTab { get; set; }
        public ImportToolsGlobalTab GlobalTab { get; set; }
        public ImportToolsPaymentTab PaymentTab { get; set; }
        
    }

    public class ImportToolsMainTab
    {
        public bool MigrationImport { get; set; }
        
        public string OptionsetName { get; set; }
        public bool AllowParallelProcessing { get; set; }
        public Codes ImportTaskType { get; set; }
        public Codes FileFormat { get; set; }
        public string Mode { get; set; }
        public Codes ImportType { get; set; }

        public string RREID { get; set; }
    }

    public class ImportToolsGlobalTab
    {
        public string FileName { get; set; }
        public bool BypassScriptEditor { get; set; }
        public bool AllowCreationOfNewEntities { get; set; }
        public bool EntityMatchByName { get; set; }
        public bool EntityMatchByTaxId { get; set; }
        public bool UseFirstEntity { get; set; }
        public bool UseSuffixCode { get; set; }
        public bool UseZipForPayee { get; set; }
        public bool BypassActivityLogs { get; set; }
        public bool PerformDataVerification { get; set; }
    }
    public class Codes
    {
        public int Id { get; set; }
        public string ShortCode { get; set; }
        public string Desc { get; set; }
        public string CodeTable { get; set; }
        public string RelatedShortCode { get; set; }
    }
    public class ImportToolsPaymentTab
    {
        public bool NewReserve { get; set; }
        public Codes BankAccount { get; set; }
        public bool BypassSupervisoryApproval { get; set; }
        public bool AllowDuplicatePayments { get; set; }
        public string MatchClaimantBy { get; set; }
        public bool ImportReason { get; set; }
        public bool ImportMedicalData { get; set; }
        public bool ImportPrintedChecks { get; set; }
        public bool ImportProviderInvNumber { get; set; }
        public bool QueuedPayments { get; set; }
        public Codes DistributionTypeCode { get; set; }
        public bool UseImportPayeeInfoForPayment { get; set; }
        public bool UseFeePayments { get; set; }
        public List<Codes> JurisdictionalMedicalReserve { get; set; }
        public List<Codes> JurisdictionalOtherReserve { get; set; }
        public bool SetEnclosureFlagforFeePayments { get; set; }
        public string MedTransactionType { get; set; }
        public string MedPaymentDate { get; set; }
        public string MedIdentifier { get; set; }
        public bool MedPrintedStatus { get; set; }
        public string OthTransactionType { get; set; }
        public string OthPaymentDate { get; set; }
        public string OthIdentifier { get; set; }
        public bool OthPrintedStatus { get; set; }
    }
}
