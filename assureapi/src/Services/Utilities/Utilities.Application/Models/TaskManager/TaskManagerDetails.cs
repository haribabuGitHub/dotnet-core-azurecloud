// <copyright company="DXC" file="TaskManagerSettings.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "Details")]
    public class TaskManagerDetails
    {
        /// <summary>
        /// Gets or sets the type of the task.
        /// </summary>
        /// <value>
        /// The type of the task.
        /// </value>
        [XmlElement(ElementName = "TaskType")]
        public List<TaskTypeOption> TaskType { get; set; }

        /// <summary>
        /// Gets or sets the type of the schedule.
        /// </summary>
        /// <value>
        /// The type of the schedule.
        /// </value>
        [XmlElement(ElementName = "ScheduleType")]
        public List<TaskManagerOption> ScheduleType { get; set; }

        /// <summary>
        /// Gets or sets the Sub Task Name.
        /// </summary>
        /// <value>
        /// The Sub Task Name.
        /// </value>
        [XmlElement(ElementName = "SubTaskName")]
        public List<TaskManagerOption> SubTaskName { get; set; }

        /// <summary>
        /// Gets or sets the disable detailed status.
        /// </summary>
        /// <value>
        /// The disable detailed status.
        /// </value>
        [XmlElement(ElementName = "DisableDetailedStatus")]
        public string DisableDetailedStatus { get; set; }

        /// <summary>
        /// Gets or sets the name of the system module.
        /// </summary>
        /// <value>
        /// The name of the system module.
        /// </value>
        [XmlElement(ElementName = "SystemModuleName")]
        public string SystemModuleName { get; set; }

        /// <summary>
        /// Gets or sets the is multi cov on.
        /// </summary>
        /// <value>
        /// The is multi cov on.
        /// </value>
        [XmlElement(ElementName = "IsMultiCovOn")]
        public string IsMultiCovOn { get; set; }

        /// <summary>
        /// Gets or sets the is multi cov on.
        /// </summary>
        /// <value>
        /// The is multi cov on.
        /// </value>
        [XmlElement(ElementName = "txtaEmailToAddr")]
        public string SendNotificationTo { get; set; }

        /// <summary>
        /// Gets or sets the is multi cov on.
        /// </summary>
        /// <value>
        /// The is multi cov on.
        /// </value>
        [XmlElement(ElementName = "chkAdd_EmailNotification")]
        public int SendEmailNotification { get; set; }

        /// <summary>
        /// Gets or sets the is multi cov on.
        /// </summary>
        /// <value>
        /// The is multi cov on.
        /// </value>
        [XmlElement(ElementName = "rbStatus_TMEmailNotification")]
        public int SendEmailOptions { get; set; }

        /// <summary>
        /// Gets or sets the is multi cov on.
        /// </summary>
        /// <value>
        /// The is multi cov on.
        /// </value>
        [XmlElement(ElementName = "chkRemove_JobFiles")]
        public int SendJobFilesInEmail { get; set; }

        //IsMultiCovOn
        /// <summary>
        /// Gets or sets the system time zone.
        /// </summary>
        /// <value>
        /// The system time zone.
        /// </value>
        [XmlElement(ElementName = "SystemTimeZone")]
        public string SystemTimeZone { get; set; }

        /// <summary>
        /// Gets or sets the time zone offset.
        /// </summary>
        /// <value>
        /// The time zone offset.
        /// </value>
        [XmlElement(ElementName = "TimeZoneOffset")]
        public string TimeZoneOffset { get; set; }

        /// <summary>
        /// Gets or sets the Diary Notification enabled.
        /// </summary>
        /// <value>
        /// The time zone offset.
        /// </value>
        [XmlElement(ElementName = "chkAdd_DiaryNotification")]
        public int DiaryNotification { get; set; }

        /// <summary>
        /// Gets or sets the Auto Diary Email.
        /// </summary>
        /// <value>
        /// The time zone offset.
        /// </value>
        [XmlElement(ElementName = "chkAdd_SendDiaryNotification")]
        public int SendAutoDiary { get; set; }

        /// <summary>
        /// Gets or sets the Auto Diary Email.
        /// </summary>
        /// <value>
        /// The time zone offset.
        /// </value>
        [XmlElement(ElementName = "rbStatus_TMDiaryNotification")]
        public int SendAutoDiaryOptions { get; set; }

        /// <summary>
        /// Gets or sets the is multi cov on.
        /// </summary>
        /// <value>
        /// The is multi cov on.
        /// </value>
        [XmlElement(ElementName = "txtDiaryEmailToAddr")]
        public string SendDiaryNotificationTo { get; set; }

        /// <summary>
        /// Gets or sets the Oracle Case Insensitive.
        /// </summary>
        /// <value>
        /// The is multi cov on.
        /// </value>
        [XmlElement(ElementName = "oracleCaseIn")]
        public string OracleCaseIn { get; set; }
    }
}
