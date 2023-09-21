using System.Xml.Serialization;

namespace Utilities.Application.Models.QueryDesigner
{
    [XmlRoot(ElementName = "Search")]
    public class SearchListItem
    {
        [XmlAttribute(AttributeName = "searchinterface")]
        public string Searchinterface { get; set; }

        [XmlAttribute(AttributeName = "IsDynamicSearch")]
        public string IsDynamicSearch { get; set; }

        [XmlAttribute(AttributeName = "SearchName")]
        public string SearchName { get; set; }

        [XmlAttribute(AttributeName = "SearchId")]
        public string SearchId { get; set; }
    }
}
