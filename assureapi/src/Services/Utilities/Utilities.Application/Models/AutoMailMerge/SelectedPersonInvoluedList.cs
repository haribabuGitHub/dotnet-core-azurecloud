// <copyright file="SelectedPersonInvoluedList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// SelectedPersonInvoluedList Class.
    /// </summary>
    [XmlRoot(ElementName = "SelectedPersonInvoluedList")]
    public class SelectedPersonInvoluedList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SelectedPersonInvoluedList"/> class.
        /// </summary>
        public SelectedPersonInvoluedList()
        {
            PersonList = new List<Person>();
            Codes = new List<Codes>();
        }

        /// <summary>
        /// Gets or sets the person list.
        /// </summary>
        /// <value>
        /// The person list.
        /// </value>
        [XmlElement(ElementName = "PersonList")]
        public List<Person> PersonList { get; set; }

        /// <summary>
        /// Gets or sets the codes.
        /// </summary>
        /// <value>
        /// The codes.
        /// </value>
        public List<Codes> Codes { get; set; }

    }
}
