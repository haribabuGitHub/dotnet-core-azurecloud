// <copyright company="DXC" file="JobStatus.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    /// <summary>
    /// Status model class.
    /// </summary>
    [XmlRoot(ElementName = "Status")]
    public class Status
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Status"/> class.
        /// </summary>
        public Status()
        {
            this.JobId = string.Empty;
            this.StatusDetails = string.Empty;
        }

        /// <summary>
        /// Gets or sets the job identifier.
        /// </summary>
        /// <value>
        /// The job identifier.
        /// </value>
        [XmlElement(ElementName = "JobId")]
        public string JobId { get; set; }

        /// <summary>
        /// Gets or sets the status details.
        /// </summary>
        /// <value>
        /// The status details.
        /// </value>
        [XmlElement(ElementName = "StatusDetails")]
        public string StatusDetails { get; set; }
    }
}
