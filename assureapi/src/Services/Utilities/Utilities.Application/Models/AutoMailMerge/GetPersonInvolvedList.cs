// <copyright file="GetPersonInvolvedList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

	/// <summary>
	/// GetPersonInvolvedList Class.
	/// </summary>
	[XmlRoot(ElementName = "GetPersonInvolvedList")]
	public class GetPersonInvolvedList
	{
        /// <summary>
        /// Initializes a new instance of the <see cref="GetPersonInvolvedList"/> class.
        /// </summary>
        public GetPersonInvolvedList()
        {
			PersonList = new List<Person>();
        }

        /// <summary>
        /// Gets or sets the person list.
        /// </summary>
        /// <value>
        /// The person list.
        /// </value>
        [XmlElement(ElementName = "PersonList")]
		public List<Person> PersonList { get; set; }
	}
}
