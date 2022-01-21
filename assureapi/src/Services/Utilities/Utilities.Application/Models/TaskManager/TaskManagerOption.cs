// <copyright company="DXC" file="TaskManagerOption.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    /// <summary>
    /// TaskManagerOption class.
    /// </summary>
    [XmlRoot(ElementName = "option")]
    public class TaskManagerOption
    {
        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [XmlAttribute(AttributeName = "value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        [XmlText]
        public string Label { get; set; }
    }

    /// <summary>
    /// TaskTypeOption class.
    /// </summary>
    [XmlRoot(ElementName = "option")]
    public class TaskTypeOption
    {
        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [XmlAttribute(AttributeName = "value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        [XmlText]
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets the system module name.
        /// </summary>
        /// <value>
        /// The system module name.
        /// </value>
        [XmlAttribute(AttributeName = "systemmodulename")]
        public string SystemModuleName { get; set; }
    }

    public class TaskListOptions
    {
        /// <summary>
        /// Gets or sets the system module name.
        /// </summary>
        /// <value>
        /// The system module name.
        /// </value>
        public string SystemModuleName { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public int Value { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public string Label { get; set; }
    }
    public class TaskType
    {
        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public int Value { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public string Label { get; set; }
    }
}
