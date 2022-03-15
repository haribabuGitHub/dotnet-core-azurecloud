// <copyright company="DXC" file="Jobs.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "option")]
    public class JobOption
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="JobOption"/> class.
        /// </summary>
        public JobOption()
        {
            this.TaskName = string.Empty;
            this.Description = string.Empty;
            this.TaskState = string.Empty;
            this.StartDateTime = string.Empty;
            this.EndDateTime = string.Empty;
            this.JobId = string.Empty;
            this.DataIntegratorJob = string.Empty;
            this.JobStateId = string.Empty;
        }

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
        /// Gets or sets the job identifier.
        /// </summary>
        /// <value>
        /// The job identifier.
        /// </value>
        [XmlElement(ElementName = "jobid")]
        public string JobId { get; set; }

        /// <summary>
        /// Gets or sets the data integrator job.
        /// </summary>
        /// <value>
        /// The data integrator job.
        /// </value>
        [XmlElement(ElementName = "dataintegratorjob")]
        public string DataIntegratorJob { get; set; }

        /// <summary>
        /// Gets or sets the job state identifier.
        /// </summary>
        /// <value>
        /// The job state identifier.
        /// </value>
        [XmlElement(ElementName = "jobstateid")]
        public string JobStateId { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        [XmlElement(ElementName = "status")]
        public JobStatusOption Status { get; set; }

        /// <summary>
        /// Gets or sets the Entity.
        /// </summary>
        /// <value>
        /// The Entity.
        /// </value>
        [XmlElement(ElementName = "entity")]
        public EntityStatus Entity { get; set; }

        public List<Link> Links { get; set; }
    }

    [XmlRoot(ElementName = "status")]
    public class JobStatusOption
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="JobStatusOption"/> class.
        /// </summary>
        public JobStatusOption()
        {
            this.Type = string.Empty;
            this.State = string.Empty;
        }

        /// <summary>
        /// Gets or sets the name of the task.
        /// </summary>
        /// <value>
        /// The name of the task.
        /// </value>
        [XmlAttribute(AttributeName = "type")]
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [XmlAttribute(AttributeName = "state")]
        public string State { get; set; }
    }

    [XmlRoot(ElementName = "entity")]
    public class EntityStatus
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EntityStatus"/> class.
        /// </summary>
        public EntityStatus()
        {
            this.State = string.Empty;
        }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [XmlAttribute(AttributeName = "state")]
        public string State { get; set; }
    }
}
