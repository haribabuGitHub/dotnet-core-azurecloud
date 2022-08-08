
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Utilities.Application.Models
{

	[XmlRoot(ElementName = "Versions")]
	public class Versions
	{
		[XmlAttribute(AttributeName = "Type")]
		public string Type { get; set; }

		[XmlElement(ElementName = "Version")]
		public List<string> Version { get; set; }
	}
}
