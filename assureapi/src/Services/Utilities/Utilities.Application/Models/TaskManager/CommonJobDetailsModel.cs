// <copyright company="DXC" file="Jobs.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "Details")]
    public class CommonJobDetailsModel
    {
        [XmlElement(ElementName = "ResbalOption")]
        public string ResbalOption { get; set; }

        [XmlElement(ElementName = "ResbalClaimNumber")]
        public string ResbalClaimNumber { get; set; }

        [XmlElement(ElementName = "CorrectReserveHistory")]
        public string CorrectReserveHistory { get; set; }

        [XmlElement(ElementName = "FromDate")]
        public string FromDate { get; set; }

        [XmlElement(ElementName = "ToDate")]
        public string ToDate { get; set; }

        [XmlElement(ElementName = "CustomParameter")]
        public CustomParameter CustomParameter { get; set; }

        [XmlElement(ElementName = "ZeroBasedFinHist")]
        public string ZeroBasedFinHist { get; set; }

        [XmlElement(ElementName = "RecreateFinHist")]
        public string ReCreateFinHist { get; set; }

        [XmlElement(ElementName = "ZeroBasedFinHistOptionValue")]
        public string ZeroBasedFinHistOptionValue { get; set; }

        [XmlElement(ElementName = "EventBasedFinHist")]
        public string EventBasedFinHist { get; set; }

        [XmlElement(ElementName = "AdminPassword")]
        public string AdminPassword { get; set; }

        [XmlElement(ElementName = "AdminLogin")]
        public string AdminLogin { get; set; }

        [XmlElement(ElementName = "chkFirstTimeExecuteAfterUpgrade")]
        public bool FirstTimeExecuteAfterUpgrade { get; set; }

        [XmlElement(ElementName = "CronExpression")]
        public string CronExpression { get; set; }

        [XmlElement(ElementName = "ScheduleId")]
        public int ScheduleId { get; set; }

        [XmlElement(ElementName = "TaskType")]
        public int TaskType { get; set; }

        [XmlElement(ElementName = "TaskName")]
        public string TaskName { get; set; }

        [XmlElement(ElementName = "TaskNameLabel")]
        public string TaskLabel { get; set; }

        [XmlElement(ElementName = "SubTaskNameLabel")]
        public string SubTaskLabel { get; set; }

        [XmlElement(ElementName = "SubTaskValue")]
        public string SubTaskType { get; set; }


        [XmlElement(ElementName = "OptionsetId")]
        public int OptionSetId { get; set; }

        [XmlElement(ElementName = "chkAdd_EmailNotification")]
        public bool SendEmailNotification { get; set; }

        [XmlElement(ElementName = "rbStatus_TMEmailNotification")]
        public int SendEmailOptions { get; set; }

        [XmlElement(ElementName = "LoginUserNameToEmail")]
        public string SendNotificationTo { get; set; } = string.Empty;

        [XmlElement(ElementName = "chkRemove_JobFiles")]
        public bool SendJobFilesInEmail { get; set; }

        [XmlElement(ElementName = "TaskTypeText")]
        public string TaskTypeText { get; set; }

        [XmlElement(ElementName = "IsDataIntegratorTask")]
        public bool IsDataIntegratorTask { get; set; }

        [XmlElement(ElementName = "SystemModuleName")]
        public string SystemModuleName { get; set; }

        [XmlElement(ElementName = "SystemTimeZone")]
        public string SystemTimeZone { get; set; }

        [XmlElement(ElementName = "TimeZoneOffset")]
        public int TimeZoneOffset { get; set; }

        [XmlElement(ElementName = "StartDate")]
        public string StartDate { get; set; }

        [XmlElement(ElementName = "EndDate")]
        public string EndDate { get; set; }

        [XmlElement(ElementName = "ClmBalanceDate")]
        public string ClmBalanceDate { get; set; }

        [XmlElement(ElementName = "ClaimBalancingClaimType")]
        public string ClaimBalancingClaimType { get; set; }

        [XmlElement(ElementName = "PolicySystemsClaimsBalancing")]
        public string PolicySystemsClaimsBalancing { get; set; }

        [XmlElement(ElementName = "PolicySystemsClaimsBalancingList")]
        public string PolicySystemsClaimsBalancingList { get; set; }

        [XmlElement(ElementName = "RowsPerSheet")]
        public int RowsPerSheet { get; set; }

        [XmlElement(ElementName = "ShowClosedClaimsInGrey")]
        public string ShowClosedClaimsInGrey { get; set; }

        [XmlElement(ElementName = "OnlyOOBSheetNoPull")]
        public string OnlyOOBSheetNoPull { get; set; }

        [XmlElement(ElementName = "ExcludeMasterCo")]
        public string ExcludeMasterCo { get; set; }

        [XmlElement(ElementName = "AdditionalEmailId")]
        public string AdditionalEmailId { get; set; }

        [XmlElement(ElementName = "BatchSize")]
        public int BatchSize { get; set; }


        /// <summary>
        /// Gets or sets the Diary Notification enabled.
        /// </summary>
        /// <value>
        /// The time zone offset.
        /// </value>
        [XmlElement(ElementName = "chkAdd_DiaryNotification")]
        public bool DiaryNotification { get; set; }

        /// <summary>
        /// Gets or sets the Auto Diary Email.
        /// </summary>
        /// <value>
        /// The time zone offset.
        /// </value>
        [XmlElement(ElementName = "chkAdd_SendDiaryNotification")]
        public bool SendAutoDiary { get; set; }

        /// <summary>
        /// Gets or sets the Auto Diary Email.
        /// </summary>
        /// <value>
        /// The time zone offset.
        /// </value>
        [XmlElement(ElementName = "rbStatus_TMDiaryNotification")]
        public int DiaryNotificationOptions { get; set; }

        /// <summary>
        /// Gets or sets the is multi cov on.
        /// </summary>
        /// <value>
        /// The is multi cov on.
        /// </value>
        [XmlElement(ElementName = "txtDiaryEmailToAddr")]
        public string SendAutoDiaryTo { get; set; }
    }
}
