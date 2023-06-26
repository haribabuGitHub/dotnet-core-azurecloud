// <copyright file="PaymentParameter.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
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
        /// Gets or sets the check Date.
        /// </summary>
        /// <value>
        ///   The Check date List.
        /// </value>
        public List<IDictionary<string, object>> EftCheckDateList { get; set; }
        /// <summary>
        /// Gets or sets the PrinterList.
        /// </summary>
        /// <value>
        ///   The Printer List.
        /// </value>
        public List<IDictionary<string, object>> PrinterList { get; set; }

        /// <summary>
        /// Gets or sets the DateCriteriaList.
        /// </summary>
        /// <value>
        ///   The Date Criteria List.
        /// </value>
        public List<IDictionary<string, object>> DateCriteriaList { get; set; }

        /// <summary>
        /// Gets or sets the NotifyPeriodList.
        /// </summary>
        /// <value>
        ///   The Notify Period List.
        /// </value>
        public List<IDictionary<string, object>> NotifyPeriodList { get; set; }

        /// <summary>
        /// Gets or sets the PrintDistribution List.
        /// </summary>
        /// <value>
        /// The PrintDistribution List.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='UserNotify']", RowNodeName = "label")]
        public List<Dictionary<string, object>> UserNotifyList { get; set; }

        /// <summary>
        /// Gets or sets the PrintDistribution List.
        /// </summary>
        /// <value>
        /// The PrintDistribution List.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='LOB']", RowNodeName = "label")]
        public List<Dictionary<string, object>> LobList { get; set; }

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
        /// Gets or sets Eft the Date .
        /// </summary>
        /// <value>
        ///   .
        /// </value>

        [Mapping(rmARef = "/Instance/Document/form/control[@name='ddlEftPrintDate']")]
        public int PrintCheckEFTDate { get; set; }
        /// <summary>
        /// Gets or sets the OrgLevel List.
        /// </summary>
        /// <value>
        ///   The Printer OrgLevel List.
        /// </value>
        public List<IDictionary<string, object>> OrgLevelList { get; set; }

        /// <summary>
        /// Gets or sets the OrgLevel List.
        /// </summary>
        /// <value>
        ///   The Printer OrgLevel List.
        /// </value>
        public List<IDictionary<string, object>> OrgBillReviewFeeList { get; set; }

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
        public List<IDictionary<string, object>> DistributionTypeList { get; set; }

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

        //rma-99950 starts
        /// <summary>
        /// Gets or sets a value indicating whether [Per financial key Pay Limits Exceeded].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Per financial key Pay ]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PerReserveMaximumPayLimitsExceeded']")]
        public bool PerReserveMaximumPayLimitsExceeded { get; set; }

        //rma-99950 ends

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
        [Mapping(rmARef = "/Instance/Document/form/NotifyUsers/PaymentNotification", RowNodeName = "User")]
        public List<Dictionary<string, object>> PaymentNotificationList { get; set; }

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
        [Mapping(rmARef = "/Instance/Document/form/NotifySchedule/ScheduleDate", RowNodeName = "Schedule1")]
        public List<Dictionary<string, object>> ScheduleDayList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [The Account Owner funds].
        /// </summary>
        /// <value>
        ///   The Account Owner funds value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='AccOwnrFnds']")]
        public bool AccOwnrFnds { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Prevent Back Dating].
        /// </summary>
        /// <value>
        ///   The Prevent Back Dating value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PrvntBckDtng']")]
        public bool PrvntBckDtng { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [The Sub Bank Account].
        /// </summary>
        /// <value>
        ///   The Sub Bank Account value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='SubBankAcc']")]
        public bool SubBankAcc { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Prevent Modify Reserve.
        /// </summary>
        /// <value>
        ///   The Prevent Modify Reserve value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PrvntModfyngRes']")]
        public bool PrvntModfyngRes { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Assign sub account.
        /// </summary>
        /// <value>
        ///   The Assign sub account value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='AssignSubAcc']")]
        public bool AssignSubAcc { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Prevent Below Paid Reserve.
        /// </summary>
        /// <value>
        ///   The Prevent Below Paid Reserve value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PrvntBelowPaidRes']")]
        public bool PrvntBelowPaidRes { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Account Deposit Balance.
        /// </summary>
        /// <value>
        ///   The Account Deposit Balance value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='AccDepositBal']")]
        public bool AccDepositBal { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Filter Other Peopl.
        /// </summary>
        /// <value>
        ///   The Filter Other Peopl value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='FltrOthrPpl']")]
        public bool FltrOthrPpl { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Use Master Bank Account.
        /// </summary>
        /// <value>
        ///   The Use Master Bank Account value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='UseMasterBankAcc']")]
        public bool UseMasterBankAcc { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Master Account Deposit Balance.
        /// </summary>
        /// <value>
        ///   The Account Deposit Balance value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='AccMasterDepositBal']")]
        public bool AccMasterDepositBal { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether Show Reserve Orphans.
        /// </summary>
        /// <value>
        ///   The Show Reserve Orphans value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='ShowResOrphns']")]
        public bool ShowResOrphns { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Auto Control Work Loss Restrict.
        /// </summary>
        /// <value>
        ///   The Auto Control Work Loss Restrict value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='AutoCrtWrkLossRest']")]
        public bool AutoCrtWrkLossRest { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Use Reserve Filter.
        /// </summary>
        /// <value>
        ///   The Use Reserve Filter value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='UseResFilter']")]
        public bool UseResFilter { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Show LSS Invoice.
        /// </summary>
        /// <value>
        ///   The Show LSS Invoice value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name='ShowLSSInvoice']")]
        public bool ShowLSSInvoice { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Bill Review Fee.
        /// </summary>
        /// <value>
        ///   The Bill Review Fee value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='BillReviewFee']")]
        public bool BillReviewFee { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Use Time and Expense.
        /// </summary>
        /// <value>
        ///   Time and Expense.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='UseTandE']")]
        public int UseTandE { get; set; }

        /// <summary>
        /// Gets or sets a value indicating Org Bill Review Fee.
        /// </summary>
        /// <value>
        ///   The Org Bill Review Fee value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='OrgBillRevFee']")]
        public int OrgBillRevFee { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Allow Void Cleared Payments.
        /// </summary>
        /// <value>
        ///   The Allow Void Cleared Payments value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name='AllowVoidClearedPmts']")]
        public bool AllowVoidClearedPmts { get; set; }

        /// <summary>
        /// Gets or sets a value indicating Org Bill Level EntityId.
        /// </summary>
        /// <value>
        ///   The Org Bill Level EntityId value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='OrgBillLevelEntityId']")]
        public Codes OrgBillLevelEntityId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Add PersonInvolved As Payee Type.
        /// </summary>
        /// <value>
        ///   The Add PersonInvolved As Payee Type value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name='AddPersonInvolvedAsPayeeType']")]
        public bool AddPersonInvolvedAsPayeeType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Lss Checks on Hold.
        /// </summary>
        /// <value>
        ///   The Lss Checks on Hold value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name='LSSChecksOnHold']")]
        public bool LssChecksonHold { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Add OrgHierarchy As Payee Type.
        /// </summary>
        /// <value>
        ///   The Add OrgHierarchy As Payee Type value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name='AddOrgHierarchyAsPayeeType']")]
        public bool AddOrgHierarchyAsPayeeType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Is Payee Address Select.
        /// </summary>
        /// <value>
        ///   The Is Payee Address Select value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name='IsPayeeAddressSelect']")]
        public bool IsPayeeAddressSelect { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Allow Summary For Booked Reserve.
        /// </summary>
        /// <value>
        ///   The Allow Summary For Booked Reserve value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name='AllowSummaryForBookedReserve']")]
        public bool AllowSummaryForBookedReserve { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Auto Ready To Print.
        /// </summary>
        /// <value>
        ///   The Auto Ready To Print value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name='AutoReadyToPrint']")]
        public bool AutoReadyToPrint { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Check User Limit.
        /// </summary>
        /// <value>
        ///   The Check User Limit value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name='CheckUserLimit']")]
        public bool CheckUserLimit { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Payee Order.
        /// </summary>
        /// <value>
        ///   The Payee Order value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name='PayeeOrder']")]
        public bool PayeeOrder { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Allow Multi Split Reserve.
        /// </summary>
        /// <value>
        ///   The Allow Multi Split Reserve value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name='AllowMultiSplitReserve']")]
        public bool AllowMultiSplitReserve { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Order Bank Account.
        /// </summary>
        /// <value>
        ///   The Order Bank Account value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/OrderBankAcct")]
        public int OrderBankAcct { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Order Bank Account.
        /// </summary>
        /// <value>
        ///   The Order Bank Account value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/DisableControls", RowNodeName ="Item")]
        public List<Dictionary<string, string>> DisabledControls { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Order Bank Account.
        /// </summary>
        /// <value>
        ///   The Order Bank Account value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name ='RowId']")]
        public int RowId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating Order Bank Account List.
        /// </summary>
        /// <value>
        ///   The Order Bank Account List value.
        /// </value>
        public List<IDictionary<string, object>> OrderBankAccountList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Filter financial key with PolicyLOB.
        /// </summary>
        /// <value>
        ///   The Filter financial key with PolicyLOB value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/FilterfinancialkeywithPolicyLOB")]
        public int FilterfinancialkeywithPolicyLOB { get; set; }

        /// <summary>
        /// Gets or sets a value Financial Key Head List.
        /// </summary>
        /// <value>
        ///   The Financial Key Head List value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/FinancialKeyList/listhead", RowNodeName = "header")]
        public List<Dictionary<string, object>> FinancialKeyHeadList { get; set; }

        /// <summary>
        /// Gets or sets a value Financial Key List.
        /// </summary>
        /// <value>
        ///   The Financial Key List value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/FinancialKeyList", RowNodeName = "option")]
        public List<Dictionary<string, object>> FinancialKeyList { get; set; }

        /// <summary>
        /// Gets or sets the FinancialKey Filter List.
        /// </summary>
        /// <value>
        ///   The FinancialKey Filter List.
        /// </value>
        public List<IDictionary<string, object>> FinancialKeyFilterList { get; set; }

        /// <summary>
        /// Gets or sets a value of Policy Lob List.
        /// </summary>
        /// <value>
        ///   The Policy Lob List value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/GetLOBs", RowNodeName = "LOBData")]
        public List<Dictionary<string, string>> FinancialLobList { get; set; }

        /// <summary>
        /// Gets or sets a value of Policy Lob List.
        /// </summary>
        /// <value>
        ///   The Policy Lob List value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/GetData/GetPolicyLOBs", RowNodeName = "PolicyLOBData")]
        public List<Dictionary<string, string>> PolicyLobList { get; set; }

        /// <summary>
        /// Gets or sets a value of Policy Lob List.
        /// </summary>
        /// <value>
        ///   The Policy Lob List value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/GetData/GetClaimTypes", RowNodeName = "ClaimTypeData")]
        public List<Dictionary<string, string>> ClaimTypesList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets a value of Use Policy LOB Filter.
        /// </summary>
        /// <value>
        ///   The Use Policy LOB Filter value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/GetData/UsePolicyLOBFilter")]
        public bool UsePolicyLOBFilter { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets a value of Default Key Defined.
        /// </summary>
        /// <value>
        ///   The Default Key Defined value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/GetData/DefaultKeyDefined")]
        public bool DefaultKeyDefined { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets a value of Use PSI.
        /// </summary>
        /// <value>
        ///   The Use PSI value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/GetData/UsePSI")]
        public bool UsePSI { get; set; }

        /// <summary>
        /// Gets or sets a value of Selected Lob.
        /// </summary>
        /// <value>
        ///   The Selected Lob value.
        /// </value>
        public int SelectedLob { get; set; }

        /// <summary>
        /// Gets or sets a value of Selected Policy Lob.
        /// </summary>
        /// <value>
        ///   The Selected Policy Lob value.
        /// </value>
        public int SelectedPolicyLob { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to UseClaimaint.
        /// </summary>
        /// <value>
        ///   The Use Claimaint value.
        /// </value>
        public bool UseClaimaint { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to UseReserveType.
        /// </summary>
        /// <value>
        ///   The Use Reserve Type value.
        /// </value>
        public bool UseReserveType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to UseSubReserveType.
        /// </summary>
        /// <value>
        ///   The Use SubReserve Type value.
        /// </value>
        public bool UseSubreserveType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to UsePolicyCoverage.
        /// </summary>
        /// <value>
        ///   The Use Policy Coverage value.
        /// </value>
        public bool UsePolicyCoverage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to UseLossType.
        /// </summary>
        /// <value>
        ///   The Use Loss Type value.
        /// </value>
        public bool UseLossType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to UseLossType.
        /// </summary>
        /// <value>
        ///   The Use Loss Type value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='ClearEftPymt']")]
        public bool ClearEftPymt { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to FNOLReserve.
        /// </summary>
        /// <value>
        ///   The FNOL Reserve value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name='FNOLReserve']")]
        public bool FnolReserve { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to UseEntityApproval.
        /// </summary>
        /// <value>
        ///   The Use Entity Approval value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name='UseEntityApproval']")]
        public bool UseEntityApproval { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to IncludeColToCovg.
        /// </summary>
        /// <value>
        ///   The Include Collection To Covgerage value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PolicyDropDown']")]
        public bool IncludeColToCovg { get; set; }

        /// <summary>
        /// If ShowDirectPrinter.
        /// </summary>
        public bool ShowDirectPrinter { get; set; }
    }
}
