// <copyright file="DisplayField.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Search.Application.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// This is a Class.
    /// </summary>
    public class DisplayField
    {
        /// <summary>
        /// Gets or sets a value indicating whether code values for the field should be displayed as comma separated list instead if separate row for each code.
        /// </summary>
        /// <value>
        /// Comma separate code values. For example, ICD 10 codes will be displayed as ICD1,ICD2,ICD3 and so on.
        /// </value>
        public bool IsCommaListRequired { get; set; }

        /// <summary>
        /// Gets or sets a value  gets or sets the SeqNum.
        /// </summary>
        /// <value>
        /// The SeqNum.
        /// </value>
        [JsonIgnore]
        public int SeqNum { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the supplemental.
        /// </summary>
        /// <value>
        /// The supplemental.
        /// </value>
        [JsonIgnore]
        public bool IsSupp { get; set; }

        /// <summary>
        /// Gets or sets the FieldLink.
        /// </summary>
        /// <value>
        /// The table.
        /// </value>
        [JsonProperty(Required = Newtonsoft.Json.Required.Always)]
        public string FieldLink { get; set; }

        /// <summary>
        /// Gets or sets the table.
        /// </summary>
        /// <value>
        /// The table.
        /// </value>
        [JsonIgnore]
        public string Table { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [JsonIgnore]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The FieldDescription.
        /// </value>
        public string FieldDescription { get; set; }
    }
}
