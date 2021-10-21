// <copyright file="MeetingResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Global360
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Utilities.Application.Models;

    /// <summary>
    /// MeetingResponse.
    /// </summary>
    public class MeetingResponse
    {
        /// <summary>
        /// Gets or sets assure claims refernce id.
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Gets or sets brand value.
        /// </summary>
        public string Brand { get; set; }

        /// <summary>
        /// Gets or sets links.
        /// </summary>
        [JsonProperty("_links")]
        public MeetingResponseLinks Links { get; set; }

        /// <summary>
        /// Gets or sets Data.
        /// </summary>
        [JsonProperty("_embedded")]
        public MeetingData Data { get; set; }
    }

    /// <summary>
    /// MeetingResponseLinks.
    /// </summary>
    public class MeetingResponseLinks
    {
        /// <summary>
        /// Gets or Sets self link.
        /// </summary>
        public Self Self { get; set; }

        /// <summary>
        /// Gets or Sets RequestForEvidence Link.
        /// </summary>
        public RequestForEvidence RequestForEvidence { get; set; }
    }

    /// <summary>
    /// MeetingData.
    /// </summary>
    public class MeetingData
    {
        /// <summary>
        /// Gets or Sets the Contacts.
        /// </summary>
        [JsonProperty("contact")]
        public List<Global360ContactResponse> Contacts { get; set; }

        /// <summary>
        /// Gets or Sets the Addresses.
        /// </summary>
        [JsonProperty("address")]
        public List<Global360AddressResponse> Addresses { get; set; }

        /// <summary>
        /// Gets or Sets the Data.
        /// </summary>
        [JsonProperty("data")]
        public List<Global360DataResponse> Data { get; set; }

        /// <summary>
        /// Gets or Sets the requestForEvidence.
        /// </summary>
        [JsonProperty("requestForEvidence")]
        public List<Global360RequestForEvidenceResponse> RequestForEvidence { get; set; }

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
