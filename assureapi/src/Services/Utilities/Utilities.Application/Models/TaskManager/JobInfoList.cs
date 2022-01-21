// <copyright company="DXC" file="Jobs.cs">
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
    /// TaskInfoList class.
    /// </summary>
    [XmlRoot(ElementName = "TaskInfoList")]
    public class JobInfoList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="JobInfoList"/> class.
        /// </summary>
        public JobInfoList()
        {
            this.ListHead = new ListheadJob();
            this.Option = new List<JobOption>();
        }

        /// <summary>
        /// Gets or sets the list head.
        /// </summary>
        /// <value>
        /// The list head.
        /// </value>
        [XmlElement(ElementName = "listhead")]
        public ListheadJob ListHead { get; set; }

        /// <summary>
        /// Gets or sets the option.
        /// </summary>
        /// <value>
        /// The option.
        /// </value>
        [XmlElement(ElementName = "option")]
        public List<JobOption> Option { get; set; }
    }
}
