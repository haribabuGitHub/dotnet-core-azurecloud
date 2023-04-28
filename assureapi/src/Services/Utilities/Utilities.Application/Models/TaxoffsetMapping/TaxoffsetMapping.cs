// <copyright file="TaxoffsetMapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Newtonsoft.Json;

namespace Utilities.Application.Models.TaxoffsetMapping
{
    public class TaxoffsetMapping
    {
        public TaxoffsetMapping()
        {
            this.Embedded = new TaxoffsetList();
        }
        /// <summary>
        /// The TaxOffset list.
        /// </summary>
        [JsonProperty("_embedded")]
        public TaxoffsetList Embedded { get; set; }

    }
}