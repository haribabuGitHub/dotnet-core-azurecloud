namespace Claims.UtilitiesAPI.Models
{
    using Newtonsoft.Json;
    using System.Collections.Generic;

    /// <summary>
    /// create a meeting in global 360.
    /// </summary>
    public class Meeting
    {
        /// <summary>
        /// Gets or sets assure claims refernce id.
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Gets or sets assure claims parent.
        /// </summary>
        public string parentname { get; set; }

        /// <summary>
        /// Gets or sets Global 360 Meeting Link.
        /// </summary>
        public string Href { get; set; }
    }

    /// <summary>
    /// create a meeting in global 360.
    /// </summary>
    public class Digital360Meeting
    {
        /// <summary>
        /// Gets or sets assure claims refernce id.
        /// </summary>
        [JsonProperty("externalId")]
        public string ExternalId { get; set; }
    }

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
        public MeetingResponseLinks _links { get; set; }
    }

    /// <summary>
    /// RequestForEvidence.
    /// </summary>
    public class Links
    {
        /// <summary>
        /// Gets or sets the href.
        /// </summary>
        /// <value>
        /// The href.
        /// </value>
        public string Href { get; set; }
    }

    /// <summary>
    /// Digital360ErrorMessage
    /// </summary>
    public class Digital360ErrorMessage
    {
        /// <summary>
        /// Gets or Sets Error.
        /// </summary>
        [JsonProperty("error")]
        public string Error { get; set; }

        /// <summary>
        /// Gets or Sets Error message.
        /// </summary>
        [JsonProperty("message")]
        public string Message { get; set; }
    }

    /// <summary>
    /// TemplateStepsRequest.
    /// </summary>
    public class RequestForEvidence
    {
        /// <summary>
        /// Gets or sets href link. 
        /// </summary>
        public string Href { get; set; }

        /// <summary>
        /// Gets or sets httpverb.
        /// </summary>
        public string Method { get; set; }

        /// <summary>
        /// Gets or sets inputobject.
        /// </summary>
        public string Inputobject { get; set; }
    }

    public class FilterCollection<T>
    {
        /// <summary>
        /// Gets or sets the Embedded.
        /// </summary>
        /// <value>
        /// The Embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public T Embedded { get; set; }
    }

    /// <summary>
    /// MeetingResponseLinks.
    /// </summary>
    public class MeetingResponseLinks
    {
        /// <summary>
        /// Gets or Sets self link.
        /// </summary>
        public Self self { get; set; }

        /// <summary>
        /// Gets or Sets RequestForEvidence Link.
        /// </summary>
        public RequestForEvidence RequestForEvidence { get; set; }
    }

    /// <summary>
    /// BrandResponse.
    /// </summary>
    public class BrandResponse
    {
        /// <summary>
        /// Gets or Sets Title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or Sets RequestForEvidence Link.
        /// </summary>
        public List<Digital360Brand> links { get; set; }
    }

    /// <summary>
    /// Digital360Brand.
    /// </summary>
    public class Digital360Brand
    {
        /// <summary>
        /// Gets or Sets Title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or Sets RequestForEvidence Link.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or Sets  Link.
        /// </summary>
        public string Href { get; set; }
    }

    /// <summary>
    /// Template Class.
    /// </summary>
    public class Template
    {
        /// <summary>
        /// Gets or sets Template title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets Template link.
        /// </summary>
        public string Href { get; set; }


        /// <summary>
        /// Gets or sets assure claims unique identifier.
        /// </summary>
        public int RowId { get; set; }

        /// <summary>
        /// Gets or sets Global 360 unique identifier.
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Gets or sets FNOL identifier.
        /// </summary>
        public bool IsFnolTemplate { get; set; }
    }
}
