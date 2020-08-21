namespace ClaimsAPI.Models
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Text.Json;
    using System.Text.Json.Serialization;

    public class Authentication
    {
        /// <summary>
        /// Gets or sets the authentication id.
        /// </summary>
        /// <value>
        /// The authentication id.
        /// </value>
        [JsonIgnore]
        public int AuthenticationId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is authenticated.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is authenticated; otherwise, <c>false</c>.
        /// </value>
        public bool IsAuthenticated { get; set; }

        /// <summary>
        /// Gets or sets the audience.
        /// </summary>
        /// <value>
        /// The audience.
        /// </value>
        public string Audience { get; set; }

        /// <summary>
        /// Gets or sets the claim number.
        /// </summary>
        /// <value>
        /// The claim number.
        /// </value>
        public string ClaimNum { get; set; }

        /// <summary>
        /// Gets or sets the DSN identifier.
        /// </summary>
        /// <value>
        /// The DSN identifier.
        /// </value>
        public int DsnId { get; set; }

        /// <summary>
        /// Gets or sets the name of the DSN.
        /// </summary>
        /// <value>
        /// The name of the DSN.
        /// </value>
        public string DsnName { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier.
        /// </summary>
        /// <value>
        /// The unique identifier.
        /// </value>
        public string Guid { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is from ux.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is from ux; otherwise, <c>false</c>.
        /// </value>
        public bool IsFromUX { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is samlsso enabled.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is samlsso enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsSAMLSSOEnabled { get; set; }

        /// <summary>
        /// Gets or sets the language code.
        /// </summary>
        /// <value>
        /// The language code.
        /// </value>
        public int LangCode { get; set; }

        /// <summary>
        /// Gets or sets the new password.
        /// </summary>
        /// <value>
        /// The new password.
        /// </value>
        public string NewPassword { get; set; }

        /// <summary>
        /// Gets or sets the full user name.
        /// </summary>
        /// <value>
        /// The full user name.
        /// </value>
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        /// <value>
        /// The password.
        /// </value>
        public string Password { get; set; }

        /// <summary>
        /// Gets or sets the type of the pi.
        /// </summary>
        /// <value>
        /// The type of the pi.
        /// </value>
        public string PIType { get; set; }

        /// <summary>
        /// Gets or sets the selected idp.
        /// </summary>
        /// <value>
        /// The selected idp.
        /// </value>
        public string SelectedIdp { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is password reset or not.
        /// </summary>
        /// <value>
        ///   <c>true</c> if password is reset otherwise <c>false</c>.
        /// </value>
        public bool IsPasswordReset { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is maintance mode is on  or not.
        /// </summary>
        /// <value>
        ///   <c>true</c> if maintance mode is on otherwise <c>false</c>.
        /// </value>
        public bool IsMaintMode { get; set; }


        /// <summary>
        /// Gets or sets the client identifier.
        /// </summary>
        /// <value>
        /// The client identifier.
        /// </value>
        [JsonIgnore]
        public int ClientId { get; set; }

        /// <summary>
        /// The view id.
        /// </summary>
        [JsonIgnore]
        public int ViewId { get; set; }

        [JsonIgnore]
        public bool SkipCaptch { get; set; }

        /// <summary>
        /// Gets or sets the captcha text.
        /// </summary>
        /// <value>
        /// The captcha text.
        /// </value>
        public string CaptchaText { get; set; }

        /// <summary>
        /// Gets or sets the captcha information.
        /// </summary>
        /// <value>
        /// The captcha information.
        /// </value>
        public Captcha CaptchaInformation { get; set; }

        /// <summary>
        /// Gets or sets the data sources.
        /// </summary>
        /// <value>
        /// The data sources.
        /// </value>
        public List<KeyValuePair<string, int>> DataSources { get; set; }

        /// <summary>
        /// Gets or sets the Authentication Error message.
        /// </summary>
        /// <value>
        /// Authentication Error message in Error Code, Error Msg, Error Msg Type.
        /// </value>
        public APIMessage AuthenticationError { get; set; }

        /// <summary>
        /// Gets or sets the SSO Config.
        /// </summary>
        /// <value>
        /// SSOConfig values.
        /// </value>
        public SSOConfig SSOConfig { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance can remove existing session.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance can remove existing session; otherwise, <c>false</c>.
        /// </value>
        public bool CanRemoveExistingSession { get; set; }

        /// <summary>
        /// Gets or sets the token.
        /// </summary>
        /// <value>
        /// The token.
        /// </value>
        [JsonIgnore]
        public string Token { get; set; }

        /// <summary>
        /// Actions associated with currect instance.
        /// </summary>
        //public HalOptions _options { get; set; }

        /// <summary>
        /// 
        /// </summary>
         [JsonProperty("_links")]
        public Dictionary<string, LinkObject> Links { get; set; }

        /// <summary>
        /// Shoulds the serialize can remove existing session.
        /// </summary>
        /// <returns></returns>
        //public bool ShouldSerializeCanRemoveExistingSession()
        //{
        //    return !ReferenceEquals(this.AuthenticationError, null) && this.AuthenticationError.Type.Equals(MessageType.IGNORERROR);
        //}
    }
}
