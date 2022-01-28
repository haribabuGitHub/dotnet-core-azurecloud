// <copyright company="DXC" file="JobMessageStatus.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    /// <summary>
    /// JobMessageStatus class.
    /// </summary>
    [XmlRoot(ElementName = "MsgStatus")]
    public class JobMessageStatus
    {
        /// <summary>
        /// Gets or sets the message status identifier.
        /// </summary>
        /// <value>
        /// The message status identifier.
        /// </value>
        [XmlElement(ElementName = "MsgStatusCd")]
        public string MessageStatusId { get; set; }
    }
}
