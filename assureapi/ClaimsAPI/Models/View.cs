namespace ClaimsAPI.Models
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    public class View
    {
        public int ViewId { get; set; }
        public string Name { get; set; }

        public bool IsSelected { get; set; }

        [JsonProperty("_links")]
        public Dictionary<string, LinkObject> Links { get; set; }

        public bool ShouldSerializeViewId()
        {
            return !this.ViewId.Equals(default);
        }

        public bool ShouldSerializeName()
        {
            return !this.ViewId.Equals(default);
        }

        public bool ShouldSerializeIsSelected()
        {
            return !this.ViewId.Equals(default);
        }
    }
}