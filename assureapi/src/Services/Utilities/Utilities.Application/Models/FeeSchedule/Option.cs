using System.Xml.Serialization;

namespace Utilities.Application.Models.FeeSchedule
{
	[XmlRoot(ElementName = "option")]
	public class Option
	{
		[XmlAttribute(AttributeName = "value")]
		public string Value { get; set; }

		[XmlText]
		public string Text { get; set; }
	}
}
