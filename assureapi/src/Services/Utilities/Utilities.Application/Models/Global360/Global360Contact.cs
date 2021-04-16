namespace Utilities.Application.Models.Global360
{
    using Claims.Models;
    using Newtonsoft.Json;

    public class Global360ContactResponse : Global360Contact
    {
        /// <summary>
        /// Gets or Sets the Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }
    }

    public class Global360Contact
    {
        /// <summary>
        /// Gets or Sets the Label.
        /// </summary>
        [JsonProperty("label")]
        public string Label { get; set; }

        /// <summary>
        /// Gets or Sets the Name.
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or Sets the Name.
        /// </summary>
        [JsonProperty("id")]
        public string Id { get; set; }

        /// <summary>
        /// Gets or Sets the Email.
        /// </summary>
        [JsonProperty("email")]
        public string Email { get; set; }

        /// <summary>
        /// Gets or Sets the PhoneHome.
        /// </summary>
        [JsonProperty("phoneHome")]
        public string PhoneHome { get; set; }

        /// <summary>
        /// Gets or Sets the PhoneMobile.
        /// </summary>
        [JsonProperty("phoneMobile")]
        public string PhoneMobile { get; set; }

        /// <summary>
        /// Gets or Sets the PhoneWork.
        /// </summary>
        [JsonProperty("phoneWork")]
        public string PhoneWork { get; set; }

        /// <summary>
        /// don't serialize the Email property is null or empty string.
        /// </summary>
        /// <returns>if Email is null or empty string. </returns>
        public bool ShouldSerializeEmail()
        {
            return !string.IsNullOrEmpty(this.Email);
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
        /// don't serialize the Name property is null or empty string.
        /// </summary>
        /// <returns>if Name is null or empty string. </returns>
        public bool ShouldSerializeName()
        {
            return !string.IsNullOrEmpty(this.Name);
        }

        /// <summary>
        /// don't serialize the PhoneHome property is null or empty string.
        /// </summary>
        /// <returns>if PhoneHome is null or empty string. </returns>
        public bool ShouldSerializePhoneHome()
        {
            return !string.IsNullOrEmpty(this.PhoneHome);
        }

        /// <summary>
        /// don't serialize the PhoneWork property is null or empty string.
        /// </summary>
        /// <returns>if phonework is null or empty string. </returns>
        public bool ShouldSerializePhoneWork()
        {
            return !string.IsNullOrEmpty(this.PhoneWork);
        }

        /// <summary>
        /// don't serialize the PhoneMobile property is null or empty string.
        /// </summary>
        /// <returns>if PhoneMobile is null or empty string. </returns>
        public bool ShouldSerializePhoneMobile()
        {
            return !string.IsNullOrEmpty(this.PhoneMobile);
        }
    }
}
