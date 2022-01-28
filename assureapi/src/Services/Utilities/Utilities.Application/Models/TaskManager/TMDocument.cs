// <copyright company="DXC" file="TaskManagerSettings.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    /// <summary>
    /// TMDocument class.
    /// </summary>
    [XmlRoot(ElementName = "Document")]
    public class TMDocument
    {
        /// <summary>
        /// Gets or sets the details.
        /// </summary>
        /// <value>
        /// The details.
        /// </value>
        [XmlElement(ElementName = "Details")]
        public TaskManagerDetails Details { get; set; }
    }
}
