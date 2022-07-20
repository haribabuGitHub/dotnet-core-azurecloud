using System.Xml.Serialization;

namespace Utilities.Application.Models
{
	[XmlRoot(ElementName = "optionDB")]
	public class OptionDbModel
	{
		[XmlAttribute(AttributeName = "name")]
		public string Name { get; set; }

		[XmlAttribute(AttributeName = "value")]
		public string Value { get; set; }

		[XmlAttribute(AttributeName = "type")]
		public string Type { get; set; }

		[XmlAttribute(AttributeName = "view")]
		public string View { get; set; }

		[XmlAttribute(AttributeName = "onclick")]
		public string Onclick { get; set; }

		[XmlAttribute(AttributeName = "serverid")]
		public string Serverid { get; set; }

		[XmlAttribute(AttributeName = "optbuttonid")]
		public string Optbuttonid { get; set; }

		[XmlAttribute(AttributeName = "company")]
		public string Company { get; set; }

		[XmlAttribute(AttributeName = "version")]
		public string Version { get; set; }

		[XmlText]
		public string Text { get; set; }
	}
}
