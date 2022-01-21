// <copyright company="DXC" file="ScheduledJob.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// ScheduledJob class.
    /// </summary>
    [XmlRoot(ElementName = "ResultMessage")]
    public class ScheduledJob : ViewModel
    {
        /// <summary>
        /// Gets or sets the message status.
        /// </summary>
        /// <value>
        /// The message status.
        /// </value>
        [XmlElement(ElementName = "MsgStatus")]
        public TMMsgStatus MessageStatus { get; set; }

        /// <summary>
        /// Gets or sets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>
        [XmlElement(ElementName = "Document")]
        public ScheduledDocument Document { get; set; }
    }

    [XmlRoot(ElementName = "MsgStatus")]
    public class TMMsgStatus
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

    [XmlRoot(ElementName = "listhead")]
    public class ListHead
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
        /// Gets or sets the type of the schedule.
        /// </summary>
        /// <value>
        /// The type of the schedule.
        /// </value>
        [XmlElement(ElementName = "scheduletype")]
        public string ScheduleType { get; set; }

        /// <summary>
        /// Gets or sets the next run date time.
        /// </summary>
        /// <value>
        /// The next run date time.
        /// </value>
        [XmlElement(ElementName = "nextrundttm")]
        public string NextRunDateTime { get; set; }
    }
}
