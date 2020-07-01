// <copyright file="PaymentParameter.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Models
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Payment Parameter Setup Model Class.
    /// </summary>
    public class PaymentParameter : ViewModel
    {
        /// <summary>
        /// Gets or sets a value indicating whether [RollUpChecks].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [RollUpChecks]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='RollUpChecks']")]
        public bool RollUpChecks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PrintEOBChecks].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PrintEOBChecks]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PrintEOBChecks']")]
        public bool PrintEOBChecks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AllowPostChecks].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AllowPostChecks]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='AllowPostChecks']")]
        public bool AllowPostChecks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PrintEOBStub].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PrintEOBStub]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PrintEOBStub']")]
        public bool PrintEOBStub { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PrintAdjusterOnStub].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PrintAdjusterOnStub]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PrintAdjusterOnStub']")]
        public bool PrintAdjusterOnStub { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DirectToPrinter].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DirectToPrinter]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='DirectToPrinter']")]
        public bool DirectToPrinter { get; set; }

        /// <summary>
        /// Gets or sets the PrinterName.
        /// </summary>
        /// <value>
        ///   The Printer Name.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/PrinterName")]
        public string PrinterName { get; set; }

        /// <summary>
        /// Gets or sets the PrinterId.
        /// </summary>
        /// <value>
        ///   The Printer Id.
        /// </value>
        public int PrinterId { get; set; }

        /// <summary>
        /// Gets or sets the PrinterList.
        /// </summary>
        /// <value>
        ///   The Printer List.
        /// </value>
        public List<IDictionary<string, object>> PrinterList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [LocalPrinter].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [LocalPrinter]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='LocalPrinter']")]
        public bool LocalPrinter { get; set; }

        /// <summary>
        /// Gets or sets the value of MaxAutoChecksBatch.
        /// </summary>
        /// <value>
        ///   The Maximum Number of AutoChecks Batch.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='MaxAutoChecksBatch']")]
        public int MaxAutoChecksBatch { get; set; }

        /// <summary>
        /// Gets or sets PaperBin For Checks.
        /// </summary>
        /// <value>
        ///   The PaperBin For Checks.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/PaperBinForChecks")]
        public int PaperBinForChecks { get; set; }

        /// <summary>
        /// Gets or sets the PrinterPaperBin List.
        /// </summary>
        /// <value>
        ///   The Printer PaperBin List.
        /// </value>
        public List<IDictionary<string, object>> PrinterPaperBinList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PrntCheckStubEOB].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PrntCheckStubEOB]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PrntCheckStubEOB']")]
        public bool PrntCheckStubEOB { get; set; }

        /// <summary>
        /// Gets or sets a PaperBinForEobs.
        /// </summary>
        /// <value>
        ///   The PaperBin For Eobs.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/PaperBinForEobs")]
        public int PaperBinForEobs { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PrntAddlCheckDetailsSeparate].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PrntAddlCheckDetailsSeparate]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PrntAddlCheckDetailsSeparate']")]
        public bool PrntAddlCheckDetailsSeparate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Showcheckmemoofrolledupchecks].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Showcheckmemoofrolledupchecks]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='Showcheckmemoofrolledupchecks']")]
        public bool Showcheckmemoofrolledupchecks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PrintClmtEOB].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PrintClmtEOB]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PrintClmtEOB']")]
        public bool PrintClmtEOB { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PrintPayeeEOB].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PrintPayeeEOB]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PrintPayeeEOB']")]
        public bool PrintPayeeEOB { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DupPayCheck].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DupPayCheck]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='DupPayCheck']")]
        public bool DupPayCheck { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [ProhibitDupSaveCheck].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ProhibitDupSaveCheck]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='ProhibitDupSaveCheck']")]
        public bool ProhibitDupSaveCheck { get; set; }

        /// <summary>
        /// Gets or sets Duplicate No Of Days.
        /// </summary>
        /// <value>
        ///   The Duplicate No Of Days.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/DupNoOfDays")]
        public int DuplicateNoOfDays { get; set; }

        /// <summary>
        /// Gets or sets Duplicate Criteria.
        /// </summary>
        /// <value>
        ///   The Duplicate Criteria.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='DupCriteria']")]
        public int DupCriteria { get; set; }

        /// <summary>
        /// Gets or sets the Duplicate Criteria List.
        /// </summary>
        /// <value>
        ///   The Printer Duplicate Criteria List.
        /// </value>
        public List<IDictionary<string, object>> DupCriteriaList { get; set; }

        /// <summary>
        /// Gets or sets PreCheck OrgLevel.
        /// </summary>
        /// <value>
        ///   The PreCheck OrgLevel.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PreCheckOrgLvl']")]
        public int PreCheckOrgLevel { get; set; }

        /// <summary>
        /// Gets or sets the OrgLevel List.
        /// </summary>
        /// <value>
        ///   The Printer OrgLevel List.
        /// </value>
        public List<IDictionary<string, object>> OrgLevelList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [LSSPaymentsOnHOLD].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [LSSPaymentsOnHOLD]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='LSSPaymentsOnHOLD']")]
        public bool LSSPaymentsOnHOLD { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [EnableVoidReasonComment].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [EnableVoidReasonComment]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='EnableVoidReasonComment']")]
        public bool EnableVoidReasonComment { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [CreateUpdateEntity].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [CreateUpdateEntity]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='CreateUpdateEntity']")]
        public bool CreateUpdateEntity { get; set; }

        /// <summary>
        /// Gets or sets MaxPayees.
        /// </summary>
        /// <value>
        ///   Maximun number of Payees.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='MaxPayees']")]
        public int MaxPayees { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PolicylevelAccountforLSSpayments].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PolicylevelAccountforLSSpayments]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PolicylevelAccountforLSSpayments']")]
        public bool PolicylevelAccountforLSSpayments { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [IncludePrefix].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [IncludePrefix]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='IncludePrefix']")]
        public bool IncludePrefix { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [IncludeSuffix].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [IncludeSuffix]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='IncludeSuffix']")]
        public bool IncludeSuffix { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PrintEOBDesc].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PrintEOBDesc]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PrintEOBDesc']")]
        public bool PrintEOBDesc { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseStopPayRollupChecks].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseStopPayRollupChecks]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='UseStopPayRollupChecks']")]
        public bool UseStopPayRollupChecks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [EOBDescNextLine].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [EOBDescNextLine]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='EOBDescNextLine']")]
        public bool EOBDescNextLine { get; set; }

        /// <summary>
        /// Gets or sets the Default DistributionType.
        /// </summary>
        /// <value>
        /// The Default DistributionType.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='DefaultDistributionType']")]
        public Codes DefaultDistributionType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AttachEOBClaim].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AttachEOBClaim]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='AttachEOBClaim']")]
        public bool AttachEOBClaim { get; set; }

        /// <summary>
        /// Gets or sets the DistributionType CodeList.
        /// </summary>
        /// <value>
        /// The DistributionType CodeList.
        /// </value>
        public List<Codes> DistributionTypeList { get; set; }

        /// <summary>
        /// Gets or sets DistributionType Id.
        /// </summary>
        /// <value>
        ///   DistributionTypeId.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='lstDistributionType']")]
        [JsonIgnore]
        public string DistributionTypeId { get; set; }

        /// <summary>
        /// Gets or sets the txtMapping.
        /// </summary>
        /// <value>
        /// The txtMapping.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='txtMapping']")]
        [JsonIgnore]
        public string PrintDistributionMapping { get; set; }

        /// <summary>
        /// Gets or sets the PrintDistribution List.
        /// </summary>
        /// <value>
        /// The PrintDistribution List.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='lstPrintDistribution']", RowNodeName = "option")]
        public List<Dictionary<string, string>> PrintDistributionList { get; set; }

        /// <summary>
        /// Gets or sets PrintCheck To File.
        /// </summary>
        /// <value>
        ///   The PrintCheck To File.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='ddlPrintOptions']")]
        public int PrintCheckToFile { get; set; }

        /// <summary>
        /// Gets or sets the PrintCheck To File List.
        /// </summary>
        /// <value>
        ///   The PrintCheck To File List.
        /// </value>
        public List<IDictionary<string, object>> PrintCheckToFileList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PayLimitExceed].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PayLimitExceed]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PayLimitExceed']")]
        public bool PayLimitExceed { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [SpecTranTypeCodes].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [SpecTranTypeCodes]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='SpecTranTypeCodes']")]
        public bool SpecTranTypeCodes { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PayDetailLimitExceed].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PayDetailLimitExceed]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PayDetailLimitExceed']")]
        public bool PayDetailLimitExceed { get; set; }

        /// <summary>
        /// Gets or sets the TransactionTypeCodes List.
        /// </summary>
        /// <value>
        /// The TransactionTypeCodes List.
        /// </value>
        public List<Codes> TransactionTypeCodesList { get; set; }

        /// <summary>
        /// Gets or sets TransactionType Code Ids.
        /// </summary>
        /// <value>
        ///   TransactionType Code Ids.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='TransCodesId']")]
        [JsonIgnore]
        public string TransactionTypeCodeIds { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PayNotExist].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PayNotExist]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PayNotExist']")]
        public bool PayNotExist { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PerClaim PayLimits Exceeded].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PerClaim PayLimits Exceeded]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PerClaimPayLimitsExceeded']")]
        public bool PerClaimPayLimitsExceeded { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PerClaim PerPolicy PayLimits Exceeded].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PerClaim PerPolicy PayLimits Exceeded]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PerClaimPerPolicyPayLimitsExceeded']")]
        public bool PerClaimPerPolicyPayLimitsExceeded { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PerClaim PerCoverage PayLimitsExceeded].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PerClaim PerCoverage PayLimitsExceeded]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PerClaimerCoveragePayLimitsExceeded']")]
        public bool PerClaimPerCoveragePayLimitsExceeded { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [QueuePayment].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [QueuePayment]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='QueuePayment']")]
        public bool QueuePayment { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [SupervisoryApproval].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [SupervisoryApproval]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='SupervisoryApproval']")]
        public bool SupervisoryApproval { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AccessGrpApprove].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AccessGrpApprove]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='AccessGrpApprove']")]
        public bool AccessGrpApprove { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseSupChain].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseSupChain]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='UseSupChain']")]
        public bool UseCurrentAdjSupervisorChain { get; set; }

        /// <summary>
        /// Gets or sets TimeFrame.
        /// </summary>
        /// <value>
        ///   TimeFrame.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='TimeInterval']")]
        public int TimeFrame { get; set; }

        /// <summary>
        /// Gets or sets TimeFrame List.
        /// </summary>
        /// <value>
        ///   TimeFrame List.
        /// </value>
        public List<IDictionary<string, object>> TimeFrameList { get; set; }

        /// <summary>
        /// Gets or sets Days for Approval.
        /// </summary>
        /// <value>
        ///   Days for Approval.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='DaysApproval']")]
        public int DaysForApproval { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [ZeroEscalationFunds].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ZeroEscalationFunds]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='ZeroEscalationFunds']")]
        public bool ZeroEscalationFunds { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [PmtNotifyImmSup].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [PmtNotifyImmSup]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PmtNotfyImmSup']")]
        public bool PmtNotifyImmSup { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DiaryToManager].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DiaryToManager]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='DiaryToManager']")]
        public bool DiaryToManager { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DisableEmailNotifyForPayment].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DisableEmailNotifyForPayment]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='DisableEmailNotifyForPayment']")]
        public bool DisableEmailNotifyForPayment { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [EnableCRDiary].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [EnableCRDiary]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='EnableCRDiary']")]
        public bool EnableCRDiary { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [EnableCREmail].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [EnableCREmail]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='EnableCREmail']")]
        public bool EnableCREmail { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseSupAppSearch].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseSupAppSearch]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='UseSupAppSearch']")]
        public bool UseSupAppSearch { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [LssCollectionOnHold].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [LssCollectionOnHold]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='LssCollectionOnHold']")]
        public bool LssCollectionOnHold { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DisableDiaryNotifyForUnapprovedEntity].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DisableDiaryNotifyForUnapprovedEntity]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='DisableDiaryNotifyForUnapprovedEntity']")]
        public bool DisableDiaryNotifyForUnapprovedEntity { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseHoldReserve].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseHoldReserve]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='UseHoldReserve']")]
        public bool UseHoldReserve { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseSupAppReserves].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseSupAppReserves]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='UseSupAppReserves']")]
        public bool UseSupAppReserves { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AccessGroupApproveReserve].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AccessGroupApproveReserve]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='AccessGrpApproveReserve']")]
        public bool AccessGroupApproveReserve { get; set; }

        /// <summary>
        /// Gets or sets the Time frame for supervisor approval.
        /// </summary>
        /// <value>
        ///   Time frame for supervisor approval.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='TimeIntervalAppRes']")]
        public int TimeFrameApproveRes { get; set; }

        /// <summary>
        /// Gets or sets Days To Approve Reserves.
        /// </summary>
        /// <value>
        ///   Days To Approve Reserves.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='DaysApprovalReserves']")]
        public int DaysToApproveReserves { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [ZeroEscalationReserves].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ZeroEscalationReserves]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='ZeroEscalationReserves']")]
        public bool ZeroEscalationReserves { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [NotifySupReserves].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [NotifySupReserves]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='NotifySupReserves']")]
        public bool NotifySupReserves { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseCurrAdjReserves].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseCurrAdjReserves]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='UseCurrAdjReserves']")]
        public bool UseCurrAdjReserves { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DisableEmailNotifyForSuperVsr].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DisableEmailNotifyForSuperVsr]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='DisableEmailNotifyForSuperVsr']")]
        public bool DisableEmailNotifyForSuperVsr { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DisableDiaryNotifyForSuperVsr].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DisableDiaryNotifyForSuperVsr]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='DisableDiaryNotifyForSuperVsr']")]
        public bool DisableDiaryNotifyForSuperVsr { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [UseHoldIncurredLimits].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [UseHoldIncurredLimits]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='UseHoldIncurredLimits']")]
        public bool UseHoldIncurredLimits { get; set; }

        /// <summary>
        /// Gets or sets the Payment Notification List.
        /// </summary>
        /// <value>
        ///   Payment Notification List.
        /// </value>
        public List<PaymentNotification> PaymentNotificationList { get; set; }

        /// <summary>
        /// Gets or sets a value Deleted PaymentNotificationId.
        /// </summary>
        /// <value>
        ///   Deleted PaymentNotificationId.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/DeletedIds")]
        public string DeletedPaymentNotificationId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AutomaticChecks].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AutomaticChecks]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='AutomaticChecks']")]
        public bool AutomaticChecks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [NOCPayments].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [NOCPayments]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='NOCPayments']")]
        public bool NOCPayments { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [CombPayments].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [CombPayments]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='CombPayments']")]
        public bool CombPayments { get; set; }

        /// <summary>
        /// Gets or sets The Schedule check value.
        /// </summary>
        /// <value>
        ///   The Schedule check value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/checkSchedule")]
        public int ScheduleCheck { get; set; }

        /// <summary>
        /// Gets or sets The Schedule check List.
        /// </summary>
        /// <value>
        ///   The Schedule check List.
        /// </value>
        public List<IDictionary<string, object>> SchedulecheckList { get; set; }

        /// <summary>
        /// Gets or sets the Schedule Day List.
        /// </summary>
        /// <value>
        ///   Schedule Day List.
        /// </value>
        public List<ScheduleDate> ScheduleDayList { get; set; }
    }
}
