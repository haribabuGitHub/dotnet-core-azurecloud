namespace Utilities.Application.Models.Global360
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    public class GlobalNetTemplateList
    {
        public List<GlobalNetTemplate> Templates { get; set; }
    }

    public class GlobalNetSteps
    {
        public string Title { get; set; }

        public string Type { get; set; }

        public string SubType { get; set; }

        public string FieldName { get; set; }
    }

    public class GlobalNetTemplate
    {
        public string Name { get; set; }

        [JsonProperty("id")]
        public string ExternalId { get; set; }

        [JsonProperty("creationSchema")]
        public GlobalNetSchema Schema { get; set; }

        public List< GlobalNetSteps> Steps { get; set; }
    } 

}
