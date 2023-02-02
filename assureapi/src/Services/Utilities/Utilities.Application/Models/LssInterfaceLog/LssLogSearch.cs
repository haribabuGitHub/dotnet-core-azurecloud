
namespace Utilities.Application.Models.LssInterfaceLog
{
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;
    public class LssLogSearch
    {
        [FromQuery(Name = "requestValue")]
        [Mapping(rmARef = "/SearchParam/RequestId")]
        public string RequestValue { get; set; } = string.Empty;

        [FromQuery(Name = "logFromDate")]
        [Mapping(rmARef = "/SearchParam/FromDate")]
        public string LogFromDate { get; set; }

        [FromQuery(Name = "logToDate")]
        [Mapping(rmARef = "/SearchParam/ToDate")]
        public string LogToDate { get; set; }

        [FromQuery(Name = "packetTypeId")]
        [Mapping(rmARef = "SearchParam/PacketType")]
        public string PacketTypeId { get; set; }

        [FromQuery(Name = "requestTypeId")]
        [Mapping(rmARef = "SearchParam/RequestType")]
        public string RequestTypeId { get; set; }

        [FromQuery(Name = "statusId")]
        [Mapping(rmARef = "SearchParam/Status")]
        public string StatusId { get; set; }

        [FromQuery(Name = "dxcRequestId")]
        [Mapping(rmARef = "SearchParam/DXRequestId")]
        public string DxcRequestId { get; set; }

        [FromQuery(Name = "requestIds")]
        [Mapping(rmARef = "SearchParam/RqUIds")]
        public string RequestIds { get; set; }

        [FromQuery(Name = "shortCode")]
        [Mapping(rmARef = "SearchParam/ShortCode")]
        public string ShortCode { get; set; }

        [JsonProperty("packetType")]
        public PacketType PacketType { get; set; }

        [JsonProperty("requestType")]
        public RequestType RequestType { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }

        /// <summary>
        /// Gets or sets link options.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
    }
}
