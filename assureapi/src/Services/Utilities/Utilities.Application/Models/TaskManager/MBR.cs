// <copyright file="MBR.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>


namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;
    using System.Collections.Generic;
    using System.Data;

    /// <summary>
    /// MBR Model Class for Incoming Request.
    /// </summary>
    public class MBR
    {
        /// <summary>
        /// Mode of Execution.
        /// </summary>
        private string execMode = "Import";

        /// <summary>
        /// Type of File.
        /// </summary>
        private string filtype = string.Empty;

        /// <summary>
        /// Pipe File Name.
        /// </summary>
        private string pipefname = string.Empty;

        /// <summary>
        /// Source File Name.
        /// </summary>
        private string sfile = string.Empty;

        /// <summary>
        /// Jurisdiction states.
        /// </summary>
        private string juris1 = string.Empty;

        /// <summary>
        /// Jurisdiction 2.
        /// </summary>
        private string juris2 = string.Empty;

        /// <summary>
        /// Read transaction.
        /// </summary>
        private string corveltrsntp = string.Empty;

        /// <summary>
        /// Read transaction.
        /// </summary>
        private string corveltrsntp2 = string.Empty;

        /// <summary>
        /// Post Date Type.
        /// </summary>
        private string postdttype = string.Empty;

        /// <summary>
        /// Post Date Type 2.
        /// </summary>
        private string postdttype2 = string.Empty;

        /// <summary>
        /// Clear Grid.
        /// </summary>
        private string cleargrd = string.Empty;

        /// <summary>
        /// Bill document.
        /// </summary>
        private string bldocnumcheck = string.Empty;

        /// <summary>
        /// Append Log.
        /// </summary>
        private string apndlog = string.Empty;

        /// <summary>
        /// Print process log.
        /// </summary>
        private string prntproclog = string.Empty;

        /// <summary>
        /// Export Type.
        /// </summary>
        private string exptype = "Claim";

        /// <summary>
        /// Export Date.
        /// </summary>
        private string expdteonui = string.Empty;

        /// <summary>
        /// Export Date for entity.
        /// </summary>
        private string expdteonuient = string.Empty;

        /// <summary>
        /// Line of business.
        /// </summary>
        private string lobcd = string.Empty;

        /// <summary>
        /// Service Code.
        /// </summary>
        private string srvccde = string.Empty;

        /// <summary>
        /// Claim status.
        /// </summary>
        private string clmstus = string.Empty;

        /// <summary>
        /// Entity Category.
        /// </summary>
        private string entctgry = string.Empty;

        /// <summary>
        /// Entity table.
        /// </summary>
        private string enttbleids = string.Empty;

        /// <summary>
        /// People table.
        /// </summary>
        private string ppltbleids = string.Empty;

        /// <summary>
        /// Organization Hierarchy.
        /// </summary>
        private string orghiertoxprt = string.Empty;

        /// <summary>
        /// Claim adjuster.
        /// </summary>
        private string claimajstr = string.Empty;

        /// <summary>
        /// Fee Data.
        /// </summary>
        private string corvellfeeidt = string.Empty;

        /// <summary>
        /// Fee Data.
        /// </summary>
        private string corvellfeeidt2 = string.Empty;

        /// <summary>
        /// Distribution Type Code.
        /// </summary>
        private LOBModel distTypeCode = new LOBModel();

        /// <summary>
        /// Gets or sets the mode.
        /// </summary>
        public string Execution_Mode
        {
            get
            {
                return this.execMode;
            }

            set
            {
                this.execMode = value;
            }
        }

        /// <summary>
        /// Gets or sets the type of file.
        /// </summary>
        public string FileType
        {
            get
            {
                return this.filtype;
            }

            set
            {
                this.filtype = value;
            }
        }

        /// <summary>
        /// Gets or sets the filename.
        /// </summary>
        public string PipeFileName
        {
            get
            {
                return this.pipefname;
            }

            set
            {
                this.pipefname = value;
            }
        }

        /// <summary>
        /// Gets or sets the source file.
        /// </summary>
        public string SourceFile
        {
            get
            {
                return this.sfile;
            }

            set
            {
                this.sfile = value;
            }
        }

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
        public string JurisdictionStates1
        {
            get
            {
                return this.juris1;
            }

            set
            {
                this.juris1 = value;
            }
        }

        /// <summary>
        /// Gets or sets the fee.
        /// </summary>
        public string CorvelFeeTransType
        {
            get
            {
                return this.corveltrsntp;
            }

            set
            {
                this.corveltrsntp = value;
            }
        }

        /// <summary>
        /// Gets or sets the post date.
        /// </summary>
        public string PostDateType1
        {
            get
            {
                return this.postdttype;
            }

            set
            {
                this.postdttype = value;
            }
        }

        /// <summary>
        /// Gets or sets the fee.
        /// </summary>
        public string CorvelFeeIdentifier
        {
            get
            {
                return this.corvellfeeidt;
            }

            set
            {
                this.corvellfeeidt = value;
            }
        }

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
        public string JurisdictionStates2
        {
            get
            {
                return this.juris2;
            }

            set
            {
                this.juris2 = value;
            }
        }

        /// <summary>
        /// Gets or sets the fee.
        /// </summary>
        public string CorvelFeeTransType2
        {
            get
            {
                return this.corveltrsntp2;
            }

            set
            {
                this.corveltrsntp2 = value;
            }
        }

        /// <summary>
        /// Gets or sets the post data.
        /// </summary>
        public string PostDateType2
        {
            get
            {
                return this.postdttype2;
            }

            set
            {
                this.postdttype2 = value;
            }
        }

        /// <summary>
        /// Gets or sets the fee.
        /// </summary>
        public string CorvelFeeIdentifier2
        {
            get
            {
                return this.corvellfeeidt2;
            }

            set
            {
                this.corvellfeeidt2 = value;
            }
        }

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
        public string ClearGrid
        {
            get
            {
                return this.cleargrd;
            }

            set
            {
                this.cleargrd = value;
            }
        }

        /// <summary>
        /// Gets or sets the bill doc number.
        /// </summary>
        public string BillDocumentNumberCheck
        {
            get
            {
                return this.bldocnumcheck;
            }

            set
            {
                this.bldocnumcheck = value;
            }
        }

        /// <summary>
        /// Gets or sets the log.
        /// </summary>
        public string AppendLog
        {
            get
            {
                return this.apndlog;
            }

            set
            {
                this.apndlog = value;
            }
        }

        /// <summary>
        /// Gets or sets the Process Log.
        /// </summary>
        public string PrintProcessLog
        {
            get
            {
                return this.prntproclog;
            }

            set
            {
                this.prntproclog = value;
            }
        }

        /// <summary>
        /// Gets or sets the export type.
        /// </summary>
        public string ExportType
        {
            get
            {
                return this.exptype;
            }

            set
            {
                this.exptype = value;
            }
        }

        /// <summary>
        /// Gets or sets the export date.
        /// </summary>
        public string ExportDateOnUI
        {
            get
            {
                return this.expdteonui;
            }

            set
            {
                this.expdteonui = value;
            }
        }

        /// <summary>
        /// Gets or sets the export entity date.
        /// </summary>
        public string ExportDateOnUIForEntity
        {
            get
            {
                return this.expdteonuient;
            }

            set
            {
                this.expdteonuient = value;
            }
        }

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
        public string LOBCodes
        {
            get
            {
                return this.lobcd;
            }

            set
            {
                this.lobcd = value;
            }
        }

        /// <summary>
        /// Gets or sets the service code.
        /// </summary>
        public string ServiceCode
        {
            get
            {
                return this.srvccde;
            }

            set
            {
                this.srvccde = value;
            }
        }

        /// <summary>
        /// Gets or sets the claim status.
        /// </summary>
        public string ClaimStatus
        {
            get
            {
                return this.clmstus;
            }

            set
            {
                this.clmstus = value;
            }
        }

        /// <summary>
        /// Gets or sets the category.
        /// </summary>
        public string Entity_Category
        {
            get
            {
                return this.entctgry;
            }

            set
            {
                this.entctgry = value;
            }
        }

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
        public string EntityTableIds
        {
            get
            {
                return this.enttbleids;
            }

            set
            {
                this.enttbleids = value;
            }
        }

        /// <summary>
        /// Gets or sets the people.
        /// </summary>
        public string PeopleTableIds
        {
            get
            {
                return this.ppltbleids;
            }

            set
            {
                this.ppltbleids = value;
            }
        }

        /// <summary>
        /// Gets or sets the hierarchy.
        /// </summary>
        public string OrgHier_To_Export
        {
            get
            {
                return this.orghiertoxprt;
            }

            set
            {
                this.orghiertoxprt = value;
            }
        }

        /// <summary>
        /// Gets or sets the claim adjuster.
        /// </summary>
        public string ClaimAjusterEx
        {
            get
            {
                return this.claimajstr;
            }

            set
            {
                this.claimajstr = value;
            }
        }

        /// <summary>
        /// Gets or sets the Distribution type Code ID.
        /// </summary>
        public int DistributionTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the Distribution Type Code Object.
        /// </summary>
        [XmlIgnore]
        public LOBModel DistTypeCode
        {
            get
            {
                return this.distTypeCode;
            }
            set
            {
                this.distTypeCode = value;
            }
        }
    }
}