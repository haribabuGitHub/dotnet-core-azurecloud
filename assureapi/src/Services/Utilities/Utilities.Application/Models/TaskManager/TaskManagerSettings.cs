// <copyright company="DXC" file="TaskManagerSettings.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    /// <summary>
    /// TaskManagerSettings class.
    /// </summary>
    [XmlRoot(ElementName = "ResultMessage")]
    public class TaskManagerSettings : ViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TaskManagerSettings"/> class.
        /// </summary>
        public TaskManagerSettings()
        {
            this.MsgStatus = new TMMsgStatus();
            this.Document = new TMDocument();
        }

        /// <summary>
        /// Gets or sets the MSG status.
        /// </summary>
        /// <value>
        /// The MSG status.
        /// </value>
        [XmlElement(ElementName = "MsgStatus")]
        public TMMsgStatus MsgStatus { get; set; }

        /// <summary>
        /// Gets or sets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>
        [XmlElement(ElementName = "Document")]
        public TMDocument Document { get; set; }
    }
}
