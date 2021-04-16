namespace Utilities.Application.Models.Global360
{
    using Claims.Models;
    using Newtonsoft.Json;

    public class Global360AddressResponse : Global360Address
    {
        /// <summary>
        /// Gets or Set the Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }
    }

    public class Global360Address
    {

        /// <summary>
        /// Gets or Sets the Country.
        /// </summary>
         [JsonProperty("country")]
        public string Country { get; set; }

        /// <summary>
        /// Gets or Sets the Postcode.
        /// </summary>
        [JsonProperty("postcode")]
        public string Postcode { get; set; }

        /// <summary>
        /// Gets or Sets the Region.
        /// </summary>
        [JsonProperty("region")]
        public string Region { get; set; }

        /// <summary>
        /// Gets or Sets the Name.
        /// </summary>
        [JsonProperty("id")]
        public string Id { get; set; }

        /// <summary>
        /// Gets or Sets the AddressLine1.
        /// </summary>
        [JsonProperty("addressLine1")]
        public string AddressLine1 { get; set; }

        /// <summary>
        /// Gets or Sets the AddressLine2.
        /// </summary>
        [JsonProperty("addressLine2")]
        public string AddressLine2 { get; set; }

        /// <summary>
        /// Gets or Sets the City.
        /// </summary>
        [JsonProperty("city")]
        public string City { get; set; }

        /// <summary>
        /// Gets or Sets the Label.
        /// </summary>
        [JsonProperty("label")]
        public string Label { get; set; }

        /// <summary>
        /// don't serialize the AddressLine1 property is null or empty string.
        /// </summary>
        /// <returns>if AddressLine1 is null or empty string. </returns>
        public bool ShouldSerializeAddressLine1()
        {
            return !string.IsNullOrEmpty(this.AddressLine1);
        }

        /// <summary>
        /// don't serialize the AddressLine2 property is null or empty string.
        /// </summary>
        /// <returns>if AddressLine2 is null or empty string. </returns>
        public bool ShouldSerializeAddressLine2()
        {
            return !string.IsNullOrEmpty(this.AddressLine2);
        }


        /// <summary>
        /// don't serialize the City property is null or empty string.
        /// </summary>
        /// <returns>if City is null or empty string. </returns>
        public bool ShouldSerializeCity()
        {
            return !string.IsNullOrEmpty(this.City);
        }

        /// <summary>
        /// don't serialize the Country property is null or empty string.
        /// </summary>
        /// <returns>if Country is null or empty string. </returns>
        public bool ShouldSerializeCountry()
        {
            return !string.IsNullOrEmpty(this.Country);
        }

        /// <summary>
        /// don't serialize the Postcode property is null or empty string.
        /// </summary>
        /// <returns>if Postcode is null or empty string. </returns>
        public bool ShouldSerializePostcode()
        {
            return !string.IsNullOrEmpty(this.Postcode);
        }

        /// <summary>
        /// don't serialize the Email property is null or empty string.
        /// </summary>
        /// <returns>if Email is null or empty string. </returns>
        public bool ShouldSerializeId()
        {
            return !string.IsNullOrEmpty(this.Id);
        }

        /// <summary>
        /// don't serialize the Region property is null or empty string.
        /// </summary>
        /// <returns>if Region is null or empty string. </returns>
        public bool ShouldSerializeRegion()
        {
            return !string.IsNullOrEmpty(this.Region);
        }
    }
}
