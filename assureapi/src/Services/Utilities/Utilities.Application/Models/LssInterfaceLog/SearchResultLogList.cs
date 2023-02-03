
namespace Utilities.Application.Models.LssInterfaceLog
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    [XmlRoot(ElementName = "SearchResults")]
    public class SearchResultLogList
    {
        [XmlElement(ElementName = "row")]
        public List<LogListRow> LogsList { get; set; }
    }
}
