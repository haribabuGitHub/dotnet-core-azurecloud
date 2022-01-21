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

    [XmlRoot(ElementName = "TaskInfoList")]
    public class TaskInfoList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TaskInfoList"/> class.
        /// </summary>
        public TaskInfoList()
        {
            this.ListHead = new ListHead();
            this.Option = new List<Option>();
        }

        /// <summary>
        /// Gets or sets the list head.
        /// </summary>
        /// <value>
        /// The list head.
        /// </value>
        [XmlElement(ElementName = "listhead")]
        public ListHead ListHead { get; set; }

        /// <summary>
        /// Gets or sets the option.
        /// </summary>
        /// <value>
        /// The option.
        /// </value>
        [XmlElement(ElementName = "option")]
        public List<Option> Option { get; set; }
    }
}
