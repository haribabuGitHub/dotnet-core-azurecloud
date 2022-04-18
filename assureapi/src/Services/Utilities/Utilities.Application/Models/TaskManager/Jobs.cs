// <copyright company="DXC" file="Jobs.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// Jobs class.
    /// </summary>
    [XmlRoot(ElementName = "ResultMessage")]
    public class Jobs : ViewModel
    {
        public Jobs()
        {
            this.MessageStatus = new JobMessageStatus();
            this.Document = new JobDocument();
        }

        /// <summary>
        /// Gets or sets the message status.
        /// </summary>
        /// <value>
        /// The message status.
        /// </value>
        [XmlElement(ElementName = "MsgStatus")]
        public JobMessageStatus MessageStatus { get; set; }

        /// <summary>
        /// Gets or sets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>
        [XmlElement(ElementName = "Document")]
        public JobDocument Document { get; set; }
    }

    [XmlRoot(ElementName = "arg")]
    public class Arg
    {
        [XmlAttribute(AttributeName = "key")]
        public string Key { get; set; }

        [XmlAttribute(AttributeName = "value")]
        public string Value { get; set; }

        [XmlAttribute(AttributeName = "type")]
        public string Type { get; set; }

        public string Text { get; set; }
    }
    [XmlRoot(ElementName = "Task")]
    public class Task
    {
        [XmlElement(ElementName = "Args")]
        public Args Args { get; set; }

        [XmlElement(ElementName = "EmailNotificationArgs")]
        public EmailNotificationArgs EmailNotificationArgs { get; set; }

        [XmlAttribute(AttributeName = "Name")]
        public string Name { get; set; }

        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "CustomParameter")]
    public class CustomParameter
    {

        [XmlElement(ElementName = "Task")]
        public Task Task { get; set; }
    }
    [XmlRoot(ElementName = "Args")]
    public class Args
    {
        [XmlElement(ElementName = "arg")]
        public List<Arg> Arg { get; set; }
    }

    [XmlRoot(ElementName = "Document")]
    public class CommonJobDocument
    {

        [XmlElement(ElementName = "Details")]
        public CommonJobDetailsModel Details { get; set; }
    }
    [XmlRoot(ElementName = "ResultMessage")]
    public class CommonJobDocumentResultMessage
    {
        [XmlElement(ElementName = "MsgStatus")]
        public MsgStatus MsgStatus { get; set; }

        [XmlElement(ElementName = "Document")]
        public CommonJobDocument Document { get; set; }
    }
    [XmlRoot(ElementName = "MsgStatus")]
    public class MsgStatus
    {

        [XmlElement(ElementName = "MsgStatusCd")]
        public string MsgStatusCd { get; set; }
    }    

    [XmlRoot(ElementName = "ScheduleType")]
    public class CommonScheduleType
    {
        [XmlAttribute(AttributeName = "label")]
        public string Label { get; set; }

        [XmlAttribute(AttributeName = "value")]
        public int Value { get; set; }
    }

    [XmlRoot(ElementName = "Details")]
    public class CommonJobDetailsModel
    {
        [XmlElement(ElementName = "CustomParameter")]
        public CustomParameter CustomParameter { get; set; }

        [XmlElement(ElementName = "ZeroBasedFinHist")]
        public string ZeroBasedFinHist { get; set; }

        [XmlElement(ElementName = "ReCreateFinHist")]
        public string ReCreateFinHist { get; set; }

        [XmlElement(ElementName = "ClaimBasedFinHist")]
        public string ClaimBasedFinHist { get; set; }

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
        public int SubTaskType { get; set; }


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
    }
    [XmlRoot(ElementName = "EmailNotificationArgs")]
    public class EmailNotificationArgs
    {
        [XmlElement(ElementName = "arg")]
        public List<Arg> Arg { get; set; }
    }
    /// <summary>
    /// ListheadJob class.
    /// </summary>
    [XmlRoot(ElementName = "listhead")]
    public class ListheadJob
    {
        /// <summary>
        /// Gets or sets the name of the task.
        /// </summary>
        /// <value>
        /// The name of the task.
        /// </value>
        [XmlElement(ElementName = "taskname")]
        public string TaskName { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the state of the task.
        /// </summary>
        /// <value>
        /// The state of the task.
        /// </value>
        [XmlElement(ElementName = "taskstate")]
        public string TaskState { get; set; }

        /// <summary>
        /// Gets or sets the start date time.
        /// </summary>
        /// <value>
        /// The start date time.
        /// </value>
        [XmlElement(ElementName = "startdttm")]
        public string StartDateTime { get; set; }

        /// <summary>
        /// Gets or sets the end date time.
        /// </summary>
        /// <value>
        /// The end date time.
        /// </value>
        [XmlElement(ElementName = "enddttm")]
        public string EndDateTime { get; set; }

        /// <summary>
        /// Gets or sets the job state identifier.
        /// </summary>
        /// <value>
        /// The job state identifier.
        /// </value>
        [XmlElement(ElementName = "jobstateid")]
        public string JobStateId { get; set; }

        /// <summary>
        /// Gets or sets the data integrator job.
        /// </summary>
        /// <value>
        /// The data integrator job.
        /// </value>
        [XmlElement(ElementName = "dataintegratorjob")]
        public string DataIntegratorJob { get; set; }
    }
}
