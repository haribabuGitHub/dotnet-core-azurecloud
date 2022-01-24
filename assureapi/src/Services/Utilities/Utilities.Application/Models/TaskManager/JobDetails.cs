// <copyright file="JobDetails.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    public class JobDetails
    {
        public JobDetails()
        {
            this.TaskManager = new TaskManagers();
        }

        public TaskManagers TaskManager { get; set; }
        public string ExcludeClaimStatusCodeId { get; set; }
        public string ExcludeClaimTypesCodeId { get; set; }
        public string ExcludeClaimPolicyLOBsCodeId { get; set; }
        public string IncludeDistributiontypesCodeId { get; set; }
        public string ScheduleTypeId { get; set; }
        public string OptionSetId { get; set; }
        public string AddProgressNote { get; set; }
        public string Parameters { get; set; }
        public string Arguments { get; set; }
        public string IsFroiBatch { get; set; }
        public string IsAcordBatch { get; set; }
        public string UserArguments { get; set; }
        public string ZeroBasedFinHist { get; set; }
        public string ClaimBasedFinHist { get; set; }
        public string EventBasedFinHist { get; set; }
        public string ReCreateFinHist { get; set; }
        public string BillingOption { get; set; }
        public string OverDueDays { get; set; }
        public string CreateSysDiary { get; set; }
        public string SendEmailNotify { get; set; }
        public string BothDiaryAndEmail { get; set; }
        public string PolicySystemId { get; set; }
        public string DtActivity { get; set; }
        public string BusinessFunctionalityCodeId { get; set; }
        public string Base64Content { get; set; }
        public string FileName { get; set; }
        public string ClmBalanceDate { get; set; }
        public string ClaimTypeCodeId { get; set; }
        public string AdminLogin { get; set; }
        public string AdminPassword { get; set; }
        public string XybionMBRDupPayments { get; set; }
        public string FileSource { get; set; }
        public string FilePath { get; set; }
        public string FtpServerName { get; set; }
        public string FtpPort { get; set; }
        public string FtpUserName { get; set; }
        public string FtpPassword { get; set; }
        public string FtpFilePath { get; set; }
        public string FtpFileName { get; set; }
        public string ElasticSearchFromDate { get; set; }
        public string FasServer { get; set; }
        public string FasUserId { get; set; }
        public string FasPassword { get; set; }
        public string FasFolder { get; set; }
        public string FasSharedLocation { get; set; }
        public string FasFileLocation { get; set; }
        public string RmaLocation { get; set; }
        public string TxtRelatedComponents { get; set; }
        public string TxtRelatedCTypeComponents { get; set; }
        public string FasFromDate { get; set; }
        public string FasToDate { get; set; }
        public string UFromDate { get; set; }

        public string UToDate { get; set; }
        public string ResbalOption { get; set; }
        public string ResbalClaimNumber { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string CorrectReserveHistory { get; set; }
        public string ProcessManualcheckFlag { get; set; }
        public string IncludeEFTPymnts { get; set; }
        public string IgnoreCheckNoforNonZeroPymnts { get; set; }
        public string WorkWeekProcessWithNoReturnDate { get; set; }
        public string RestrictionProcessWithNoReturnDate { get; set; }
        public string JurisdictionProcess { get; set; }
        public string JurisdictionProcessWithNoReturnDate { get; set; }
        public string LimitByEventDt { get; set; }
        public string EventDateFilter { get; set; }
        public string RdblLimitByToDt { get; set; }
        public string ToDateFilter { get; set; }
        public string IncludeCombinedPyasFlag { get; set; }
        public string UseAdjusterLimitFlag { get; set; }
        public string IncludeAccounts { get; set; }
        public string DownsizeFileLocation { get; set; }
        public string SingleFileName { get; set; }
        public string DriversOption { get; set; }
        public string Server { get; set; }
        public string Database { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string DurationorRecords { get; set; }

        public string NumberofRecords { get; set; }
        public string Duration { get; set; }
        public string UserId { get; set; }
        public string RecordId { get; set; }
        public string Serverlist { get; set; }
        public string SourceFileLocation { get; set; }
        public string DestFileLocation { get; set; }
        public string DbServer { get; set; }
    }
}
