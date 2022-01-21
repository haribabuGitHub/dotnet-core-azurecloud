// <copyright company="DXC" file="Jobs.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// JobDocument class.
    /// </summary>
    [XmlRoot(ElementName = "Document")]
    public class JobDocument
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="JobDocument"/> class.
        /// </summary>
        public JobDocument()
        {
            this.TaskDocument = new TaskDocument();
        }

        /// <summary>
        /// Gets or sets the task document.
        /// </summary>
        /// <value>
        /// The task document.
        /// </value>
        [XmlElement(ElementName = "TaskDocument")]
        public TaskDocument TaskDocument { get; set; }
    }
}
