// <copyright company="DXC" file="Jobs.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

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
