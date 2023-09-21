using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Utilities.Application.Models.QueryDesigner
{
    public class QueryDesignerListCategory
    {
        [XmlElement(ElementName = "Search")]
        public List<SearchListItem> Search { get; set; }

        [XmlAttribute(AttributeName = "CatTitle")]
        public string CatTitle { get; set; }

        [XmlAttribute(AttributeName = "CatName")]
        public string CatName { get; set; }

        [XmlAttribute(AttributeName = "CatId")]
        public string CatId { get; set; }
        public int RowStart { get; set; }

        public int RowEnd { get; set; }

        public int TotalRecords { get; set; }

        public int PageSize { get; set; }

        public int PageNumber { get; set; }

        public int TotalPages { get; set; }

    }
}
