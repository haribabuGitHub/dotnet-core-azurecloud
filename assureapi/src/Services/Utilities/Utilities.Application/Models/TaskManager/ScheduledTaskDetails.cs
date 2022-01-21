// <copyright company="DXC" file="ScheduledTaskDetails.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// ScheduledTaskDetails class.
    /// </summary>
    [XmlRoot(ElementName = "ResultMessage")]
    public class ScheduledTaskDetails
    {
        /// <summary>
        /// Gets or sets the message status.
        /// </summary>
        /// <value>
        /// The message status.
        /// </value>
        [XmlElement(ElementName = "MsgStatus")]
        public TaskMsgStatus MessageStatus { get; set; }

        /// <summary>
        /// Gets or sets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>
        [XmlElement(ElementName = "Document")]
        public Document Document { get; set; }
    }

    [XmlRoot(ElementName = "MsgStatus")]
    public class TaskMsgStatus
    {
        /// <summary>
        /// Gets or sets the message status identifier.
        /// </summary>
        /// <value>
        /// The message status identifier.
        /// </value>
        [XmlElement(ElementName = "MsgStatusCd")]
        public string MessageStatusId { get; set; }
    }

    [XmlRoot(ElementName = "option")]
    public class TaskOption
    {
        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [XmlAttribute(AttributeName = "value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "ScheduleType")]
    public class ScheduleType
    {
        /// <summary>
        /// Gets or sets the option.
        /// </summary>
        /// <value>
        /// The option.
        /// </value>
        [XmlElement(ElementName = "option")]
        public List<TaskOption> Option { get; set; }
    }

    [XmlRoot(ElementName = "Details")]
    public class Details
    {
        /// <summary>
        /// Gets or sets the schedule identifier.
        /// </summary>
        /// <value>
        /// The schedule identifier.
        /// </value>
        [XmlElement(ElementName = "ScheduleId")]
        public string ScheduleId { get; set; }

        /// <summary>
        /// Gets or sets the type of the task.
        /// </summary>
        /// <value>
        /// The type of the task.
        /// </value>
        [XmlElement(ElementName = "TaskType")]
        public string TaskType { get; set; }

        /// <summary>
        /// Gets or sets the name of the task.
        /// </summary>
        /// <value>
        /// The name of the task.
        /// </value>
        [XmlElement(ElementName = "TaskName")]
        public string TaskName { get; set; }

        /// <summary>
        /// Gets or sets the task name label.
        /// </summary>
        /// <value>
        /// The task name label.
        /// </value>
        [XmlElement(ElementName = "TaskNameLabel")]
        public string TaskNameLabel { get; set; }

        /// <summary>
        /// Gets or sets the sub task name label.
        /// </summary>
        /// <value>
        /// The sub task name label.
        /// </value>
        [XmlElement(ElementName = "SubTaskNameLabel")]
        public string SubTaskNameLabel { get; set; }

        /// <summary>
        /// Gets or sets the sub task value.
        /// </summary>
        /// <value>
        /// The sub task value.
        /// </value>
        [XmlElement(ElementName = "SubTaskValue")]
        public string SubTaskValue { get; set; }

        /// <summary>
        /// Gets or sets the schedule type identifier.
        /// </summary>
        /// <value>
        /// The schedule type identifier.
        /// </value>
        [XmlElement(ElementName = "ScheduleTypeId")]
        public string ScheduleTypeId { get; set; }

        /// <summary>
        /// Gets or sets the date.
        /// </summary>
        /// <value>
        /// The date.
        /// </value>
        [XmlElement(ElementName = "Date")]
        public string Date { get; set; }

        /// <summary>
        /// Gets or sets the time.
        /// </summary>
        /// <value>
        /// The time.
        /// </value>
        [XmlElement(ElementName = "Time")]
        public string Time { get; set; }

        /// <summary>
        /// Gets or sets the optionset identifier.
        /// </summary>
        /// <value>
        /// The optionset identifier.
        /// </value>
        [XmlElement(ElementName = "OptionsetId")]
        public string OptionsetId { get; set; }

        /// <summary>
        /// Gets or sets the task type text.
        /// </summary>
        /// <value>
        /// The task type text.
        /// </value>
        [XmlElement(ElementName = "TaskTypeText")]
        public List<string> TaskTypeText { get; set; }

        /// <summary>
        /// Gets or sets the is data integrator task.
        /// </summary>
        /// <value>
        /// The is data integrator task.
        /// </value>
        [XmlElement(ElementName = "IsDataIntegratorTask")]
        public List<string> IsDataIntegratorTask { get; set; }

        /// <summary>
        /// Gets or sets the name of the system module.
        /// </summary>
        /// <value>
        /// The name of the system module.
        /// </value>
        [XmlElement(ElementName = "SystemModuleName")]
        public List<string> SystemModuleName { get; set; }

        /// <summary>
        /// Gets or sets the schedule type text.
        /// </summary>
        /// <value>
        /// The schedule type text.
        /// </value>
        [XmlElement(ElementName = "ScheduleTypeText")]
        public string ScheduleTypeText { get; set; }

        /// <summary>
        /// Gets or sets the type of the schedule.
        /// </summary>
        /// <value>
        /// The type of the schedule.
        /// </value>
        [XmlElement(ElementName = "ScheduleType")]
        public ScheduleType ScheduleType { get; set; }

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
    }

    [XmlRoot(ElementName = "Document")]
    public class Document
    {
        /// <summary>
        /// Gets or sets the details.
        /// </summary>
        /// <value>
        /// The details.
        /// </value>
        [XmlElement(ElementName = "Details")]
        public Details Details { get; set; }
    }
}
