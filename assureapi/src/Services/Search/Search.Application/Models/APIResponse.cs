namespace Search.Application.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// API Response.
    /// </summary>
    /// <typeparam name="T"> Type. </typeparam>
    public class ApiResponse<T>
    {

        [JsonProperty("_embedded")]
        /// <summary>
        /// Gets or sets Embedded.
        /// </summary>
        public T Embedded { get; set; }

        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationItems Links { get; set; }
    }
}
