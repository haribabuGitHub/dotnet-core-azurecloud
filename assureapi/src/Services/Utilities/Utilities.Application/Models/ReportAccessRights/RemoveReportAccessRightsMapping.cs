namespace Utilities.Application.Models.ReportAccessRights
{
    using Newtonsoft.Json;
    using System.Xml.Serialization;
    using Options = Options;

    /// <summary>
    ///   RemoveReportAccessRightsMapping.
    /// </summary>
    [XmlRoot(ElementName = "RemoveReportAccessRightsMapping")]
    public class RemoveReportAccessRightsMapping
    {
        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public RemoveReportAccessRightsListSupp RemoveReportAccessRightsListRow { get; set; }

        /// <summary>
        /// Gets or sets link options.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
    }
}