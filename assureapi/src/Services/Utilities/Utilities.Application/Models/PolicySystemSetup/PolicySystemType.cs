
using System.Xml.Serialization;

namespace Utilities.Application.Models
{
	[XmlRoot(ElementName = "PolicySystemType")]
	public class PolicySystemType
	{        
		/// <summary>
		/// Gets or sets FunctionToCall.
		/// </summary>
		[XmlAttribute(AttributeName = "codeid")]
		public int CodeId { get; set; }

		/// <summary>
		/// Gets or sets Text.
		/// </summary>
		[XmlText]
		public string Text { get; set; }
	}
	
}
