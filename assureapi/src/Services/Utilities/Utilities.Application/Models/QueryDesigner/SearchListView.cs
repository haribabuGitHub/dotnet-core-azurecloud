
using System.Xml.Serialization;

namespace Utilities.Application.Models.QueryDesigner
{
    [XmlRoot(ElementName = "SearchView")]
    public class SearchListView
      {
        [XmlElement(ElementName = "SearchCategory")]
        public QueryDesignerListCategory SearchCategory { get; set; }  
    }
}
