// <copyright file="MBR.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>


namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    /// <summary>
    /// MBR Model Class for Incoming Request.
    /// </summary>
    public class Mbr
    {
        /// <summary>
        /// Gets or sets the mode.
        /// </summary>
        public string Execution_Mode { get; set; } = "Import";

        /// <summary>
        /// Gets or sets the type of file.
        /// </summary>
        public string FileType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the filename.
        /// </summary>
        public string PipeFileName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the source file.
        /// </summary>
        public string SourceFile { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether [ProcessClosedClaims].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ProcessClosedClaims]; otherwise, <c>false</c>.
        /// </value>
        public int ProcessClosedClaims { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Flag]; otherwise, <c>false</c>.
        /// </value>
        public int EnclFlag { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [FilterFrozenClaims].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [FilterFrozenClaims]; otherwise, <c>false</c>.
        /// </value>
        public int FilterFrozenClaims { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [CheckImportReason].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [CheckImportReason]; otherwise, <c>false</c>.
        /// </value>
        public int CheckImportReason { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [CheckImportMedData].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [CheckImportMedData]; otherwise, <c>false</c>.
        /// </value>
        public int CheckImportMedData { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Check].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Check]; otherwise, <c>false</c>.
        /// </value>
        public int CheckInsuffRes { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseSuffixCode].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseSuffixCode]; otherwise, <c>false</c>.
        /// </value>
        public int UseSuffixCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [ImportPrintedChecks].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ImportPrintedChecks]; otherwise, <c>false</c>.
        /// </value>
        public int ImportPrintedChecks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [CheckImportProviderInvoiceNumber].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [CheckImportProviderInvoiceNumber]; otherwise, <c>false</c>.
        /// </value>
        public int CheckImportProviderInvoiceNumber { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [QueuedPayments].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [QueuedPayments]; otherwise, <c>false</c>.
        /// </value>
        public int QueuedPayments { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Payee].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Payee]; otherwise, <c>false</c>.
        /// </value>
        public int GetfirstPayee { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [SSN].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [SSN]; otherwise, <c>false</c>.
        /// </value>
        public int SearchbySSN { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UsePayeeZipLookup].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UsePayeeZipLookup]; otherwise, <c>false</c>.
        /// </value>
        public int UsePayeeZipLookup { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DoNotAddPayee].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DoNotAddPayee]; otherwise, <c>false</c>.
        /// </value>
        public int DoNotAddPayee { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseImportPayeeInfo].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseImportPayeeInfo]; otherwise, <c>false</c>.
        /// </value>
        public int UseImportPayeeInfo { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [ExcludeInvoice].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ExcludeInvoice]; otherwise, <c>false</c>.
        /// </value>
        public int ExcludeInvoice { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Voids].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Voids]; otherwise, <c>false</c>.
        /// </value>
        public int DuplicatesInclVoids { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Duplicates].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Duplicates]; otherwise, <c>false</c>.
        /// </value>
        public int DuplicatesUseSvcDts { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseFeePayment].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseFeePayment]; otherwise, <c>false</c>.
        /// </value>
        public int UseFeePayment { get; set; }

        /// <summary>
        /// Gets or sets the jurisdiction.
        /// </summary>
        public string JurisdictionStates1 { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the fee.
        /// </summary>
        public string CorvelFeeTransType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the post date.
        /// </summary>
        public string PostDateType1 { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the fee.
        /// </summary>
        public string CorvelFeeIdentifier { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether [MBRPaymentsPrinted].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [MBRPaymentsPrinted]; otherwise, <c>false</c>.
        /// </value>
        public int MBRPaymentsPrinted { get; set; }

        /// <summary>
        /// Gets or sets the jurisdiction.
        /// </summary>
        public string JurisdictionStates2 { get; set; }

        /// <summary>
        /// Gets or sets the fee.
        /// </summary>
        public string CorvelFeeTransType2 { get; set; }

        /// <summary>
        /// Gets or sets the post data.
        /// </summary>
        public string PostDateType2 { get; set; }

        /// <summary>
        /// Gets or sets the fee.
        /// </summary>
        public string CorvelFeeIdentifier2 { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [MBRPaymentsPrinted2].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [MBRPaymentsPrinted2]; otherwise, <c>false</c>.
        /// </value>
        public int MBRPayments2Printed { get; set; }

        /// <summary>
        /// Gets or sets the grid.
        /// </summary>
        public string ClearGrid { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the bill doc number.
        /// </summary>
        public string BillDocumentNumberCheck { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the log.
        /// </summary>
        public string AppendLog { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Process Log.
        /// </summary>
        public string PrintProcessLog { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the export type.
        /// </summary>
        public string ExportType { get; set; } = "Claim";

        /// <summary>
        /// Gets or sets the export date.
        /// </summary>
        public string ExportDateOnUI { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the export entity date.
        /// </summary>
        public string ExportDateOnUIForEntity { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [RemoveSSN].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [RemoveSSN]; otherwise, <c>false</c>.
        /// </value>
        public int RemoveSSN { get; set; }

        /// <summary>
        /// Gets or sets the lob.
        /// </summary>
        public string LOBCodes { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the service code.
        /// </summary>
        public string ServiceCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the claim status.
        /// </summary>
        public string ClaimStatus { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the category.
        /// </summary>
        public string Entity_Category { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether [Suffix].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Suffix]; otherwise, <c>false</c>.
        /// </value>
        public int IncludeSuffix { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Suffix].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Suffix]; otherwise, <c>false</c>.
        /// </value>
        public int UpdateSuffix { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Suffix].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Suffix]; otherwise, <c>false</c>.
        /// </value>
        public int UpdAllSuffixes { get; set; }

        /// <summary>
        /// Gets or sets the entity.
        /// </summary>
        public string EntityTableIds { get; set; }

        /// <summary>
        /// Gets or sets the people.
        /// </summary>
        public string PeopleTableIds { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the hierarchy.
        /// </summary>
        public string OrgHier_To_Export { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the claim adjuster.
        /// </summary>
        public string ClaimAjusterEx { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Distribution type Code ID.
        /// </summary>
        public int DistributionTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the Distribution Type Code Object.
        /// </summary>
        [XmlIgnore]
        public LobModel DistTypeCode { get; set; } = new LobModel();
    }
}