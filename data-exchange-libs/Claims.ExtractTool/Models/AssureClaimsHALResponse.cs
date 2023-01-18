using Newtonsoft.Json;
namespace Claims.ExtractTool.Models
{
    public class AssureClaimsResponse<T>
    {
        [JsonProperty("_embedded")]
        public T Response { get; set; }

        [JsonProperty("_links")]
        public object Links { get; set; }
    }
}
