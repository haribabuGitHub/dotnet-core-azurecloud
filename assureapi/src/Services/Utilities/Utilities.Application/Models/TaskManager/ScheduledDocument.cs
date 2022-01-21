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
    /// ScheduledDocument class.
    /// </summary>
    [XmlRoot(ElementName = "Document")]
    public class ScheduledDocument
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ScheduledDocument"/> class.
        /// </summary>
        public ScheduledDocument()
        {
            this.TaskInfoList = new TaskInfoList();
        }

        /// <summary>
        /// Gets or sets the task information list.
        /// </summary>
        /// <value>
        /// The task information list.
        /// </value>
        [XmlElement(ElementName = "TaskInfoList")]
        public TaskInfoList TaskInfoList { get; set; }
    }
}
