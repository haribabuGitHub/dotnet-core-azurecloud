// <copyright company="DXC" file="Jobs.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "TaskDocument")]
    public class TaskDocument
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TaskDocument"/> class.
        /// </summary>
        public TaskDocument()
        {
            this.TaskInfoList = new JobInfoList();
            this.ArchivedTaskInfoList = new ArchivedTaskInfoList();
        }

        /// <summary>
        /// Gets or sets the task information list.
        /// </summary>
        /// <value>
        /// The task information list.
        /// </value>
        [XmlElement(ElementName = "TaskInfoList")]
        public JobInfoList TaskInfoList { get; set; }

        /// <summary>
        /// Gets or sets the archived task information list.
        /// </summary>
        /// <value>
        /// The archived task information list.
        /// </value>
        [XmlElement(ElementName = "ArchivedTaskInfoList")]
        public ArchivedTaskInfoList ArchivedTaskInfoList { get; set; }
    }
}
