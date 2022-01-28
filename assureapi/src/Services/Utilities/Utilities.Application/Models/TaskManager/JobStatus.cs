// <copyright company="DXC" file="JobStatus.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    /// <summary>
    /// JobStatus class.
    /// </summary>
    [XmlRoot(ElementName = "ResultMessage")]
    public class JobStatus
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="JobStatus"/> class.
        /// </summary>
        public JobStatus()
        {
            this.Document = new DocumentStatus();
        }

        /// <summary>
        /// Gets or sets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>
        [XmlElement(ElementName = "Document")]
        public DocumentStatus Document { get; set; }
    }
}
