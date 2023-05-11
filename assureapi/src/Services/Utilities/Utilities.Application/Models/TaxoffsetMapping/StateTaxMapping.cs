// <copyright file="TaxoffsetMapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Newtonsoft.Json;

namespace Utilities.Application.Models.TaxoffsetMapping
{
    public class StateTaxMapping
    {
        public StateTaxMapping()
        {
            this.Embedded = new StateTaxLists();
        }
        /// <summary>
        /// The TaxOffset list.
        /// </summary>
        [JsonProperty("_embedded")]
        public StateTaxLists Embedded { get; set; }

    }
}