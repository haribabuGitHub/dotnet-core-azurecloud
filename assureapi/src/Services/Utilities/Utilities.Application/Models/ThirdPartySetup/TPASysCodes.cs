namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// TPASysCodes.
    /// </summary>
    [XmlRoot(ElementName = "TPASysCodes")]
    public class TPASysCodes
    {
        /// <summary>
        /// Gets or sets Option.
        /// </summary>
        [XmlElement(ElementName = "option")]
        public List<Options> Option { get; set; }
    }
}
