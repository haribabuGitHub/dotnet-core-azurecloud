using System.Collections.Generic;
using System.Xml.Serialization;

namespace Utilities.Application.Models.PolicySystemSetup
{

	[XmlRoot(ElementName = "control")]
	public class PolicySystemAddDsnList
	{
		[XmlElement(ElementName = "optionDB")]
		public List<OptionDbModel> OptionDB { get; set; }

		[XmlAttribute(AttributeName = "title")]
		public string Title { get; set; }

		[XmlAttribute(AttributeName = "name")]
		public string Name { get; set; }

		[XmlAttribute(AttributeName = "page")]
		public string Page { get; set; }

		[XmlAttribute(AttributeName = "value")]
		public string Value { get; set; }

		[XmlAttribute(AttributeName = "type")]
		public string Type { get; set; }

		[XmlAttribute(AttributeName = "checked")]
		public string Checked { get; set; }

		[XmlText]
		public string Text { get; set; }
	}
}