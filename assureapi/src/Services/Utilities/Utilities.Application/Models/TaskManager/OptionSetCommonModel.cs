// <copyright file="OptionSetCommonModel.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>


namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    public class OptionSetCommonModel
    {
        /// <summary>
        /// Gets or sets the is DateFormat.
        /// </summary>
        /// <value>
        /// The is DateFormat.
        /// </value>
        [XmlIgnore]
        public string DateFormat { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the is OptionSetName.
        /// </summary>
        /// <value>
        /// The is OptionSetName.
        /// </value>
        [XmlIgnore]
        [ImportOptionsetPropertyAttribute] // sbose34 changes for RMA 100727
        public string OptionSetName { get; set; } = string.Empty;
    }
}
