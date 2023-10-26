namespace Utilities.Application.Models.FeeSchedule
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// Control.
    /// </summary>
    [XmlRoot(ElementName = "control")]
    public class Control
    {
        /// <summary>
        /// Gets or sets Option.
        /// </summary>
        [XmlElement(ElementName = "option")]
        public List<Option> Options { get; set; }
    }
}