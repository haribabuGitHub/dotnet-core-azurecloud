namespace Utilities.Application.Models
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

	[XmlRoot(ElementName = "PurgeHistoryGrid")]
	public class PurgeTables
	{
		[XmlElement(ElementName = "Table")]
		public List<PurgeTable> Tables { get; set; }
	}
}
