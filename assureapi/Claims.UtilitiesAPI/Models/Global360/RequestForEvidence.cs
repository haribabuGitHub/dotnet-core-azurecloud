// <copyright file="RequestForEvidence.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Models.Global360
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// RequestForEvidence.
    /// </summary>
    public class RequestForEvidence
    {
        /// <summary>
        /// Gets or sets href.
        /// </summary>
        public string Href { get; set; }

        /// <summary>
        /// Gets or sets httpverb.
        /// </summary>
        public string Method { get; set; }

        /// <summary>
        /// Gets or sets inputobject.
        /// </summary>
        public RequestForEvidence360 Inputobject { get; set; }
    }

    public class RequestForEvidence360
    {
        /// <summary>
        /// Gets or Sets the Contacts.
        /// </summary>
        [JsonProperty("contacts")]
        public List<Global360Contact> Contacts { get; set; }

        /// <summary>
        /// Gets or Sets the Addresses.
        /// </summary>
        [JsonProperty("addresses")]
        public List<Global360Address> Addresses { get; set; }

        /// <summary>
        /// Gets or Sets the Data.
        /// </summary>
        [JsonProperty("data")]
        public List<Global360Data> Data { get; set; }

        /// <summary>
        /// don't serialize the Data property is null .
        /// </summary>
        /// <returns>if Data is null. </returns>
        public bool ShouldSerializeData()
        {
            return (this.Data != null && this.Data.Count > 0);
        }

        /// <summary>
        /// don't serialize the Addresses property is null .
        /// </summary>
        /// <returns>if Addresses is null. </returns>
        public bool ShouldSerializeAddresses()
        {
            return (this.Addresses != null && this.Addresses.Count > 0);
        }

        /// <summary>
        /// don't serialize the Contacts property is null.
        /// </summary>
        /// <returns>if Contacts is null . </returns>
        public bool ShouldSerializeContacts()
        {
            return (this.Contacts != null && this.Contacts.Count > 0);
        }
    }
}
