// <copyright company="DXC" file="JobStatus.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "MsgStatus")]
    public class JobStatusMsgStatus
    {
        /// <summary>
        /// Gets or sets the MSG status cd.
        /// </summary>
        /// <value>
        /// The MSG status cd.
        /// </value>
        [XmlElement(ElementName = "MsgStatusCd")]
        public string MsgStatusCd { get; set; }
    }
}
