// <copyright file="MBR.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;
    using Newtonsoft.Json;    
    using System.Collections.Generic;
    using System.Runtime.InteropServices;
    using System.Xml.Serialization;

    public class Mbr : ViewModel
    {
        public Mbr()
        {
            this.TaskManager = new TaskManagers();
            this.OptionSetName = string.Empty;
            this.ExportDateOnUIForEntity = default;
            this.ExportFromDate = string.Empty;
            this.EnclosureFlagForFeePayments = false;
            this.EntityCategory = string.Empty;
            this.FileName = string.Empty;
            this.FirstMatchingRecord = false;
            this.ImportMedicalData = false;
            this.ImportPayeeInfo = false;
            this.ImportPrintedChecks = false;
            this.ImportProvidersInvoiceNumber = false;
            this.ImportReason = false;
            this.IncludeSuffix = false;
            this.Name = true;
            this.NewEntities = false;
            this.PerformVerification = false;
            this.QueuedPayments = false;
            this.SuffixCode = false;
            this.TaxID = false;
            this.UseFeePayments = false;
            this.ZipCode = false;
			this.IsEntityCategory = false;
            this.UploadId = string.Empty;
            this.ReadFileFromConfiguredPath = false;
            this.PlatformType= RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ? "linux" : "windows";
        }

        /// <summary>
        /// Gets or sets the admin login.
        /// </summary>
        /// <value>
        /// The admin login.
        /// </value>
        [ImportOptionsetPropertyAttribute] //sbose34 changes for RMA-100727
        public string OptionSetName { get; set; }
        /// <summary>
        /// Gets or sets the admin password.
        /// </summary>
        /// <value>
        /// The admin password.
        /// </value>
        /// 

        #region MBR Extract Fields
        [OptionsetPropertyAttribute]
        public Codes ExportTypeA { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets the admin password.
        /// </summary>
        /// <value>
        /// The admin password.
        /// </value>        
        [OptionsetPropertyAttribute]
        public string ExportDateOnUIForEntity { get; set; }

        /// <summary>
        /// Gets or sets the admin password.
        /// </summary>
        /// <value>
        /// The admin password.
        /// </value>
        [OptionsetPropertyAttribute]
        public string ExportFromDate { get; set; }

        /// <summary>
        /// Gets or sets the EntityCategory.
        /// </summary>
        /// <value>
        /// TheEntityCategory.
        /// </value>
        [OptionsetPropertyAttribute]
        public string EntityCategory { get; set; }

        /// <summary>
        /// Gets or sets the EntityCPeopleTypeategory.
        /// </summary>
        /// <value>
        /// PeopleType.
        /// </value>        
        [OptionsetPropertyAttribute]
        public string PeopleType { get; set; }

        /// <summary>
        /// Gets or sets the EntityType.
        /// </summary>
        /// <value>
        /// EntityType.
        /// </value>
        [OptionsetPropertyAttribute]
        public string EntityType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Suffix].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Suffix]; otherwise, <c>false</c>.
        /// </value>
        [OptionsetPropertyAttribute]        
        public bool IncludeSuffix { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Suffix].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Suffix]; otherwise, <c>false</c>.
        /// </value>
        /// 
        [OptionsetPropertyAttribute]
        public bool UpdAllSuffixes { get; set; }

        /// <summary>
        /// Gets or sets Entity_Category.
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> Entity_Category { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets PeopleTableIds.
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> PeopleTableIds { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets EntityTableIds.
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> EntityTableIds { get; set; } = new List<Codes>();

        /// <summary>
        ///  Gets or sets Bank ServiceCodeA.
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> ServiceCodeA { get; set; } = new List<Codes>();

        /// <summary>
        ///  Gets or sets Bank DeptEid.
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> DeptEid { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets ClaimExportLastRunDate
        /// </summary>
        [OptionsetPropertyAttribute]
        public string ClaimExportLastRunDate { get; set; }

        /// <summary>
        /// Gets or sets ExportDateOnUIForClaim
        /// </summary>
        [OptionsetPropertyAttribute]
        public string ExportDateOnUIForClaim { get; set; }

        /// <summary>
        /// Gets or sets LOBCodeA
        /// </summary>y
        [OptionsetPropertyAttribute]
        public List<Codes> LOBCodeA { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets RemoveSSN
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool RemoveSSN { get; set; }

        /// <summary>
        /// Gets or sets ClaimStatusA
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> ClaimStatusA { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets ClaimAjusterA
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> ClaimAjusterA { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets OrganizationHirearchyA
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> OrganizationHirearchyA { get; set; } = new List<Codes>();

        /// <summary>
        /// IsEntityCategory
        /// </summary>
        public bool IsEntityCategory { get; set; }

        #endregion

        #region MBR Import Fields
        /// <summary>
        /// Gets or sets File Name.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute] //sbose34 changes for RMA-100727
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute] //sbose34 changes for RMA-100727
        public bool ByPassScriptEditor { get; set; } = true;

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("AllowCreationOfNewEntities")] //sbose34 changes for RMA-100727
        public bool NewEntities { get; set; }

        /// <summary>
        /// Gets or sets MigrationImport.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]//sbose34 changes for RMA 100727
        public bool MigrationImport { get; set; } = false;

        /// <summary>
        /// Gets or set DiaryNotificationtoAdjuster.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]//sbose34 changes for RMA 100727
        public bool DiaryNotificationToAdj { get; set; } = false;

        

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("PerformDataVerification")] //sbose34 changes for RMA-100727
        public bool PerformVerification { get; set; } = false;

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute] //sbose34 changes for RMA-100727
        public bool ByPassActivityLogs { get; set; } = true;

        /// <summary>
        /// Gets or set AllowParallelProcessing.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]//sbose34 changes for RMA 100727
        public bool AllowParallelProcessing { get; set; }

 		/// <summary>
        /// Gets or set ExcludedProcessorCount.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]
        public int ExcludedProcessorCount { get; set; }
		
        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("EntityMatchByName")] //sbose34 changes for RMA-100727
        public bool Name { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("EntityMatchByTaxId")] //sbose34 changes for RMA-100727
        public bool TaxID { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("UseFirstEntity")] //sbose34 changes for RMA-100727
        public bool FirstMatchingRecord { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("UseSuffixCode")] //sbose34 changes for RMA-100727
        public bool SuffixCode { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("UseZipForPayee")] //sbose34 changes for RMA-100727
        public bool ZipCode { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty] //sbose34 changes for RMA-100727
        public bool ImportReason { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty] //sbose34 changes for RMA-100727
        public bool ImportMedicalData { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty] //sbose34 changes for RMA-100727
        public bool ImportPrintedChecks { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("ImportProviderInvNumber")] //sbose34 changes for RMA-100727
        public bool ImportProvidersInvoiceNumber { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty] //sbose34 changes for RMA-100727
        public bool QueuedPayments { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("UseImportPayeeInfoForPayment")] //sbose34 changes for RMA-100727
        public bool ImportPayeeInfo { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty] //sbose34 changes for RMA-100727
        public bool UseFeePayments { get; set; }

        /// <summary>
        /// Gets or sets Medical Identifier.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty] //sbose34 changes for RMA-100727
        public string MedIdentifier { get; set; }

        /// <summary>
        /// Gets or sets the MedTransactionType.
        /// </summary>
        /// <value>
        /// MedTransactionType.
        /// </value>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty] //sbose34 changes for RMA-100727
        public string MedTransactionType { get; set; }

        /// <summary>
        /// Gets or sets the OthTransactionType.
        /// </summary>
        /// <value>
        /// Other Transaction Type.
        /// </value>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty] //sbose34 changes for RMA-100727
        public string OthTransactionType { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty] //sbose34 changes for RMA-100727
        public bool MedPrintedStatus { get; set; }

        /// <summary>
        /// Gets or sets Identifier.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty] //sbose34 changes for RMA-100727
        public string OthIdentifier { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty] //sbose34 changes for RMA-100727
        public bool OthPrintedStatus { get; set; }

        /// <summary>
        /// Gets or sets Import Task Type List.
        /// </summary>
        public List<SubTaskType> ImportTaskTypeList { get; set; } = new List<SubTaskType>();

        /// <summary>
        /// Gets or sets Import Task Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute] //sbose34 changes for RMA-100727
        public string ImportTaskType { get; set; }

        /// <summary>
        /// Gets or sets File Format List.
        /// </summary>
        public List<SubTaskType> FileFormatList { get; set; } = new List<SubTaskType>();

        /// <summary>
        /// Gets or sets File FormatA.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string FileFormatA { get; set; }

        /// <summary>
        /// Gets or sets File Format.
        /// </summary>
        [ImportOptionsetPropertyAttribute] //sbose34 changes for RMA 100727
        public Codes FileFormat { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets Import Type List.
        /// </summary>
        public List<SubTaskType> ImportTypeList { get; set; } = new List<SubTaskType>();

        /// <summary>
        /// Gets or sets Import Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute] //sbose34 changes for RMA-100727
        public string ImportType { get; set; }

        /// <summary>
        /// Gets or sets Mode Type Code.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute] //sbose34 changes for RMA-100727
        public Codes ModeType { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets Distribution Type Code.
        [OptionsetPropertyAttribute]/// </summary>
        [ImportOptionsetProperty] //sbose34 changes for RMA-100727
        public Codes DistributionTypeCode { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets Jurisdictional Medical Code.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("JurisdictionalMedicalReserve")] //sbose34 changes for RMA-100727
        public List<Codes> JurisdictionalMedical { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Jurisdictional Other Reserve.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("JurisdictionalOtherReserve")] //sbose34 changes for RMA-100727
        public List<Codes> JurisdictionalOther { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Medical Transaction Type Code.
        /// </summary>
        public List<SubTaskType> MedTransactionTypeList { get; set; } = new List<SubTaskType>();

        /// <summary>
        /// Gets or sets Medical Payment Date.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty] // sbose34 changes for RMA-100727
        public Codes MedPaymentDate { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets Other Transaction Type.
        /// </summary>
        public List<SubTaskType> OthTransactionTypeList { get; set; } = new List<SubTaskType>();

        /// <summary>
        /// Gets or sets Other Payment Date.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty] // sbose34 changes for RMA-100727
        public Codes OthPaymentDate { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("SetEnclosureFlagforFeePayments")] // sbose34 changes for RMA-100727
        public bool EnclosureFlagForFeePayments { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty]
        public bool ExcludeInvoiceNumber { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty]
        public bool IncludeVoidsInSearch { get; set; } 

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty]
        public bool UseServiceDateNotTransDate { get; set; }


        /// <summary>
        /// Gets or sets UploadId.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty]
        public string UploadId { get; set; }

        /// <summary>
        /// Gets or sets Platform Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty]
        public string PlatformType { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool ReadFileFromConfiguredPath { get; set; }

        #endregion

        /// <summary>
        /// Gets or sets TaskManager
        /// </summary>
        
        public TaskManagers TaskManager { get; set; }

        [XmlIgnore]
        [JsonProperty(PropertyName = "_links")]
        public Dictionary<string, LinkObject> HalLinks { get; set; } = new Dictionary<string, LinkObject>();

        /// <summary>
        /// Gets or sets the view.
        /// </summary>
        /// <value>
        /// The option set view.
        /// </value>
        public dynamic View { get; set; }

    }
}