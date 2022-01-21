// <copyright company="DXC" file="TaskManagerSettings.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// TaskManagerSettings class.
    /// </summary>
    [XmlRoot(ElementName = "ResultMessage")]
    public class TaskManagerSettings : ViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TaskManagerSettings"/> class.
        /// </summary>
        public TaskManagerSettings()
        {
            this.MsgStatus = new TMMsgStatus();
            this.Document = new TMDocument();
        }

        /// <summary>
        /// Gets or sets the MSG status.
        /// </summary>
        /// <value>
        /// The MSG status.
        /// </value>
        [XmlElement(ElementName = "MsgStatus")]
        public TMMsgStatus MsgStatus { get; set; }

        /// <summary>
        /// Gets or sets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>
        [XmlElement(ElementName = "Document")]
        public TMDocument Document { get; set; }
    }

    [XmlRoot(ElementName = "TaskType")]
    public class TaskTypeTM
    {
        /// <summary>
        /// Gets or sets the option.
        /// </summary>
        /// <value>
        /// The option.
        /// </value>
        [XmlElement(ElementName = "option")]
        public List<TaskManagerOption> Option { get; set; }
    }

    [XmlRoot(ElementName = "ScheduleType")]
    public class TMScheduleType
    {
        /// <summary>
        /// Gets or sets the option.
        /// </summary>
        /// <value>
        /// The option.
        /// </value>
        [XmlElement(ElementName = "option")]
        public List<TaskManagerOption> Option { get; set; }
    }

    /// <summary>
    /// TMDocument class.
    /// </summary>
    [XmlRoot(ElementName = "Document")]
    public class TMDocument
    {
        /// <summary>
        /// Gets or sets the details.
        /// </summary>
        /// <value>
        /// The details.
        /// </value>
        [XmlElement(ElementName = "Details")]
        public TaskManagerDetails Details { get; set; }
    }
}
