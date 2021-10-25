using System.Collections.Generic;

namespace Utilities.Application.Models.Global360
{
    public class TemplateList
    {
        public List<TemplateResponse> Templates { get; set; }
    }

    public class TemplateResponse
    {
        public string Name { get; set; }

        public string ExternalId { get; set; }
        public List<GlobalNetItemDetails> Contacts { get; set; }

        public List<string> Location { get; set; }
        public List<GlobalNetSteps> Steps { get; set; }
    }
}
