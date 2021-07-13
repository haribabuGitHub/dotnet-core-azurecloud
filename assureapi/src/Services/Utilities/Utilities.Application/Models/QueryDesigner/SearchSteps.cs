// <copyright file="Document.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
	using System.Xml.Serialization;
	
	/// <summary>
	/// The Document Class.
	/// </summary>
	[XmlRoot(ElementName="Document")]
	public class Document : ViewModel {

		/// <summary>
		/// Get or sets Search Wizard list.
		/// </summary>
		[XmlElement(ElementName="SearchWizard")]
		public SearchWizard SearchWizard { get; set; }
	}
}
