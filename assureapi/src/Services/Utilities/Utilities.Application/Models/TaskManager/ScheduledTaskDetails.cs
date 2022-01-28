// <copyright company="DXC" file="ScheduledTaskDetails.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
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
