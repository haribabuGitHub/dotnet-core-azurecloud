// <copyright company="DXC" file="Jobs.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    /// <summary>
    /// Jobs class.
    /// </summary>
    [XmlRoot(ElementName = "ResultMessage")]
    public class Jobs : ViewModel
    {
        public Jobs()
        {
            this.MessageStatus = new JobMessageStatus();
            this.Document = new JobDocument();
        }

        /// <summary>
        /// Gets or sets the message status.
        /// </summary>
        /// <value>
        /// The message status.
        /// </value>
        [XmlElement(ElementName = "MsgStatus")]
        public JobMessageStatus MessageStatus { get; set; }

        /// <summary>
        /// Gets or sets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>
        [XmlElement(ElementName = "Document")]
        public JobDocument Document { get; set; }
    }
}
