using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Claims.Models;
    using Newtonsoft.Json;
    using Utilities.Application.Models.Common;

    /// <summary>
    /// MappedCodesDetails.
    /// </summary>
    [XmlRoot(ElementName = "Message")]
    public class MappedCodesDetails
    {
        /// <summary>
        /// Gets or sets Document.
        /// </summary>
        [XmlElement(ElementName = "Document")]
        public Document Document { get; set; }

        /// <summary>
        /// Gets or sets RMCodes.
        /// </summary>
        [XmlElement(ElementName = "RMCodes")]
        public RMCodes RMCodes { get; set; }

        /// <summary>
        /// Gets or sets TPASysCodes.
        /// </summary>
        [XmlElement(ElementName = "TPASysCodes")]
        public TPASysCodes TPASysCodes { get; set; }

        /// <summary>
        /// Gets or sets MappedCodes.
        /// </summary>
        [XmlElement(ElementName = "MappedCodes")]
        public List<MappedCodes> MappedCodes { get; set; }

        /// <summary>
        /// Gets or sets RMCodeType.
        /// </summary>
        public List<ComboItems> RMCodeType { get; set; }

        /// <summary>
        /// Gets or sets ProcessNames.
        /// </summary>
        public List<ComboItems> ProcessNames { get; set; }

        /// <summary>
        /// Gets or sets TPAImportNames.
        /// </summary>
        public List<ComboItems> TPAImportNames { get; set; }

        /// <summary>
        /// Gets or sets CodeType.
        /// </summary>
        public List<ComboItems> CodeType { get; set; }

        /// <summary>
        /// Gets or sets AvailableProcess.
        /// </summary>
        public List<ProcessItems> AvailableProcess { get; set; }

        /// <summary>
        /// Gets or sets RMSelectedCodeId.
        /// </summary>
        public string RMSelectedCodeId { get; set; }

        /// <summary>
        /// Gets or sets TPASysSelectedCodeId.
        /// </summary>
        public string TPASysSelectedCodeId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or set Is Tpa Process.
        /// </summary>
        public bool IsTpaProcess { get; set; }

        /// <summary>
        /// Gets or sets MappedCode.
        /// </summary>
        [JsonProperty("_embedded")]
        public MappedCodesList MappedCode { get; set; }

        /// <summary>
        /// Gets or sets the links.
        /// </summary>
        /// <value>
        /// The links.
        /// </value>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }
    }
}
