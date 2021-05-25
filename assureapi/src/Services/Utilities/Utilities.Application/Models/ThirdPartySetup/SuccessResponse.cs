namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Xml.Serialization;

    /// <summary>
    /// SuccessResponse.
    /// </summary>
    [XmlRoot(ElementName = "ResultMessage")]
    public class SuccessResponse
    {
        /// <summary>
        /// Gets or sets MsgStatus.
        /// </summary>
        [XmlElement(ElementName = "MsgStatus")]
        public MsgStatus MsgStatus { get; set; }

        /// <summary>
        /// Gets or sets Document.
        /// </summary>
        [XmlElement(ElementName = "Document")]
        public string Document { get; set; }
    }
}
