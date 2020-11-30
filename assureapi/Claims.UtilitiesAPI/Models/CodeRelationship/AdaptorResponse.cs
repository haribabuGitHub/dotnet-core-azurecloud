namespace Claims.UtilitiesAPI.Models.CodeRelationship
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "MsgStatus")]
    public class MsgStatus
    {
        /// <summary>
        /// Gets or sets .
        /// </summary>
        [XmlElement(ElementName = "MsgStatusCd")]
        public string MsgStatusCd { get; set; }
    }

    [XmlRoot(ElementName = "option")]
    public class Option
    {/// <summary>
     /// Gets or sets .
     /// </summary>
        [XmlAttribute(AttributeName = "value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets .
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "control")]
    public class Control
    {
        /// <summary>
        /// Gets or sets .
        /// </summary>
        [XmlElement(ElementName = "option")]
        public List<Option> Option { get; set; }

        /// <summary>
        /// Gets or sets .
        /// </summary>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets .
        /// </summary>
        [XmlAttribute(AttributeName = "type")]
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets .
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "CodeRelationships")]
    public class CodeRelationshipsXMl
    {
        /// <summary>
        /// Gets or sets .
        /// </summary>
        [XmlElement(ElementName = "control")]
        public List<Control> Control { get; set; }
    }

    [XmlRoot(ElementName = "Document")]
    public class Document
    {
        /// <summary>
        /// Gets or sets .
        /// </summary>
        [XmlElement(ElementName = "CodeRelationships")]
        public CodeRelationshipsXMl CodeRelationships { get; set; }
    }

    [XmlRoot(ElementName = "ResultMessage")]
    public class AdaptorResponse
    {
        /// <summary>
        /// Gets or sets .
        /// </summary>
        [XmlElement(ElementName = "MsgStatus")]
        public MsgStatus MsgStatus { get; set; }

        /// <summary>
        /// Gets or sets .
        /// </summary>
        [XmlElement(ElementName = "Document")]
        public Document Document { get; set; }
    }
}