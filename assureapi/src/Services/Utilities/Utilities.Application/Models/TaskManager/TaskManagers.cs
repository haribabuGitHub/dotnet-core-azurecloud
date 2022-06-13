// <copyright file="TaskManagers.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;

    /// <summary>
    /// TaskManager model class.
    /// </summary>
    public class TaskManagers
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TaskManagers"/> class.
        /// </summary>
        public TaskManagers()
        {
            this.ScheduleId = 0;
            this.LanguageCode = "1033";
            this.TaskType = 0;
            this.TaskName = string.Empty;
            this.TaskLabel = string.Empty;
            this.SubTaskType = string.Empty;
            this.SubTaskLabel = string.Empty;
            this.SubTaskName = string.Empty;
            this.CronExpression = string.Empty;
            this.SystemModuleName = string.Empty;
            this.SendEmailNotification = default;
            this.SendJobFilesInEmail = default;
            this.SendEmailOptions = default;
            this.SendNotificationTo = string.Empty;
            this.IsDataIntegratorTask = false;
            this.TaskTypeText = string.Empty;
            this.CronType = string.Empty;
            this.SubTaskId = 0;
			this.StartDate = string.Empty;
            this.EndDate = string.Empty;
            this.IsEntityCategory = false;
			this.DiaryNotification = default;
            this.SendAutoDiary = default;
            this.SendAutoDiaryTo = string.Empty;
            this.DiaryNotificationOptions = default;
        }

        /// <summary>
        /// Gets or sets the Option Set Id.
        /// </summary>
        /// <value>
        /// The Option Set Id.
        /// </value>
        public int OptionSetId { get; set; }

        /// <summary>
        /// Gets or sets the is data integrator task.
        /// </summary>
        /// <value>
        /// The is data integrator task.
        /// </value>
        public bool IsDataIntegratorTask { get; set; }

        /// <summary>
        /// Gets or sets the language code.
        /// </summary>
        /// <value>
        /// The language code.
        /// </value>
        public string LanguageCode { get; set; }

        /// <summary>
        /// Gets or sets the schedule identifier.
        /// </summary>
        /// <value>
        /// The schedule identifier.
        /// </value>
        public int ScheduleId { get; set; }

        /// <summary>
        /// Gets or sets the type of the task.
        /// </summary>
        /// <value>
        /// The type of the task.
        /// </value>
        public int TaskType { get; set; }

        /// <summary>
        /// Gets or sets the name of the task.
        /// </summary>
        /// <value>
        /// The name of the task.
        /// </value>
        public string TaskName { get; set; }

        /// <summary>
        /// Gets or sets the task name label.
        /// </summary>
        /// <value>
        /// The task name label.
        /// </value>
        public string TaskLabel { get; set; }

        /// <summary>
        /// Gets or sets the sub task name label.
        /// </summary>
        /// <value>
        /// The sub task name label.
        /// </value>
        public string SubTaskLabel { get; set; }

        /// <summary>
        /// Gets or sets the task type text.
        /// </summary>
        /// <value>
        /// The Task type text label.
        /// </value>
        public string TaskTypeText { get; set; }

        /// <summary>
        /// Gets or sets the sub task value.
        /// </summary>
        /// <value>
        /// The sub task value.
        /// </value>
        public string SubTaskType { get; set; }

        /// <summary>
        /// Gets or sets the Cron Expression.
        /// </summary>
        /// <value>
        /// The Cron Expression.
        /// </value>
        public string CronExpression { get; set; }

        /// <summary>
        /// Gets or sets the Sub Task Name.
        /// </summary>
        /// <value>
        /// The Sub Task Name.
        /// </value>
        public string SubTaskName { get; set; }

        /// <summary>
        /// Gets or sets the name of the system module.
        /// </summary>
        /// <value>
        /// The name of the system module.
        /// </value>
        public string SystemModuleName { get; set; }

        /// <summary>
        /// Gets or sets the send email notification.
        /// </summary>
        /// <value>
        /// The send email notification.
        /// </value>
        public bool SendEmailNotification { get; set; }

        /// <summary>
        /// Gets or sets the SendEmailOptions.
        /// </summary>
        /// <value>
        /// The SendEmailOptions.
        /// </value>
        public int SendEmailOptions { get; set; }

        /// <summary>
        /// Gets or sets the Send NotificationTo.
        /// </summary>
        /// <value>
        /// The Send NotificationTo.
        /// </value>
        public string SendNotificationTo { get; set; }

        /// <summary>
        /// Gets or sets the send job files in email.
        /// </summary>
        /// <value>
        /// The send job files in email.
        /// </value>
        public bool SendJobFilesInEmail { get; set; }

        /// <summary>
        /// Gets or sets the task type list.
        /// </summary>
        /// <value>
        /// The task type list.
        /// </value>
        public List<TaskTypeOption> TaskTypeList { get; set; }

        /// <summary>
        /// Gets or sets the sub task list.
        /// </summary>
        /// <value>
        /// The sub task list.
        /// </value>
        public List<SubTaskType> SubTaskList { get; set; }

        /// <summary>
        /// Gets or sets the send Email OptionsList.
        /// </summary>
        /// <value>
        /// The send Email OptionsList.
        /// </value>
        public List<TaskType> SendEmailOptionsList { get; set; }

        public List<TaskType> DiaryNotificationOptionsList { get; set; }

        /// <summary>
        /// Gets or sets the time zone offset.
        /// </summary>
        /// <value>
        /// The time zone offset.
        /// </value>
        public string TimeZoneOffset { get; set; }

        /// <summary>
        /// Gets or sets the system time zone.
        /// </summary>
        /// <value>
        /// The system time zone.
        /// </value>
        public string SystemTimeZone { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is multi cov on.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is multi cov on; otherwise, <c>false</c>.
        /// </value>
        public bool IsMultiCovOn { get; set; }

        /// <summary>
        /// Gets or sets the filtered task type list.
        /// </summary>
        /// <value>
        /// The filtered task type list.
        /// </value>
        public List<TaskTypeOption> TaskTypeFilteredList { get; set; }

        /// <summary>
        /// Gets or sets the CronType.
        /// </summary>
        /// <value>
        /// The option set view.
        /// </value>
        public string CronType { get; set; }

        /// <summary>
        /// Gets or Sets SubTaskId.
        /// </summary>
        public int SubTaskId { get; set; }
		
		public string StartDate { get; set; }
		
		public string EndDate { get; set; }
        public bool DiaryNotification { get; set; }

        /// <summary>
        /// IsEntityCategory
        /// </summary>
        public bool IsEntityCategory { get; set; }
		
		public bool SendAutoDiary { get; set; }

        public string SendAutoDiaryTo { get; set; }

        public int DiaryNotificationOptions { get; set; }
    }
}
