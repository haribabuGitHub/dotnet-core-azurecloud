namespace Utilities.Application.Models
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "Table")]
	public class PurgeTable
	{
		[XmlElement(ElementName = "TableId")]
		public string TableId { get; set; }
		[XmlElement(ElementName = "TableName")]
		public string TableName { get; set; }
		[XmlElement(ElementName = "FromDate")]
		public string FromDate { get; set; }
		[XmlElement(ElementName = "ToDate")]
		public string ToDate { get; set; }
		[XmlElement(ElementName = "RecordId")]
		public string RecordId { get; set; }

		[XmlElement(ElementName = "FromDateUi")]
		public string FromDateUi { get; set; }
		[XmlElement(ElementName = "ToDateUi")]
		public string ToDateUi { get; set; }
	}
}
