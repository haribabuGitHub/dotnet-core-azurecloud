// <copyright company="DXC" file="JobStatus.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    /// <summary>
    /// DocumentStatus class.
    /// </summary>
    [XmlRoot(ElementName = "Document")]
    public class DocumentStatus
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentStatus"/> class.
        /// </summary>
        public DocumentStatus()
        {
            this.Status = new Status();
        }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        [XmlElement(ElementName = "Status")]
        public Status Status { get; set; }
    }
}
