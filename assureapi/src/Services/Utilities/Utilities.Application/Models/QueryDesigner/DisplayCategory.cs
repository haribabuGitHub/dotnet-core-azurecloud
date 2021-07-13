// <copyright file="DisplayCategory.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Newtonsoft.Json;

	/// <summary>
	/// The DisplayCategory Class.
	/// </summary>
	[XmlRoot(ElementName="DisplayCategory")]
	[JsonObject(IsReference = true)]
	public class DisplayCategory { 

    /// <summary>
	/// Gets or sets table name.
	/// </summary>
	[XmlAttribute(AttributeName="table")] 
	public string Table { get; set; } 

     /// <summary>
	 /// Gets or sets Value.
	 /// </summary>
	[XmlAttribute(AttributeName="defaultname")] 
	public string Value { get; set; } 
    
     /// <summary>
	 /// Gets or sets Label.
	 /// </summary>
	[XmlAttribute(AttributeName="name")] 
	public string Label { get; set; } 

	/// <summary>
	///  Gets or sets Display Field List.
	/// </summary>
    [XmlElement(ElementName="DisplayField")] 
	public List<DisplayField> DisplayField { get; set; } 
}
}
