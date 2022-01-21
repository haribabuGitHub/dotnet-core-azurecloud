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

    [XmlRoot(ElementName = "option")]
    public class Option
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Option"/> class.
        /// </summary>
        public Option()
        {
            this.Name = string.Empty;
            this.ScheduleType = string.Empty;
            this.SystemModuleName = string.Empty;
            this.NextRunDateTime = string.Empty;
            this.ScheduleTypeId = string.Empty;
            this.ScheduleId = string.Empty;
            this.CronDescription = string.Empty;
        }

        /// <summary>
        /// Gets or sets the name of the task.
        /// </summary>
        /// <value>
        /// The name of the task.
        /// </value>
        [XmlElement(ElementName = "taskname")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the type of the schedule.
        /// </summary>
        /// <value>
        /// The type of the schedule.
        /// </value>
        [XmlElement(ElementName = "scheduletype")]
        public string ScheduleType { get; set; }

        /// <summary>
        /// Gets or sets the name of the system module.
        /// </summary>
        /// <value>
        /// The name of the system module.
        /// </value>
        [XmlElement(ElementName = "systemmodulename")]
        public string SystemModuleName { get; set; }

        /// <summary>
        /// Gets or sets the next run date time.
        /// </summary>
        /// <value>
        /// The next run date time.
        /// </value>
        [XmlElement(ElementName = "nextrundttm")]
        public string NextRunDateTime { get; set; }

        /// <summary>
        /// Gets or sets the schedule type identifier.
        /// </summary>
        /// <value>
        /// The schedule type identifier.
        /// </value>
        [XmlElement(ElementName = "scheduletypeId")]
        public string ScheduleTypeId { get; set; }

        /// <summary>
        /// Gets or sets the schedule identifier.
        /// </summary>
        /// <value>
        /// The schedule identifier.
        /// </value>
        [XmlElement(ElementName = "scheduleid")]
        public string ScheduleId { get; set; }

        /// <summary>
        /// Gets or sets the cron description.
        /// </summary>
        /// <value>
        /// The cron description.
        /// </value>
        [XmlElement(ElementName = "crondescription")]
        public string CronDescription { get; set; }

        public List<Link> Links { get; set; }
    }
}
