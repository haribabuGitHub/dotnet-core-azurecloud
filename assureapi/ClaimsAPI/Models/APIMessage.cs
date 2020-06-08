using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ClaimsAPI.Models
{
    public class APIMessage
    {
        public string Message { get; set; }
        public MessageType Type { get; set; }

        [JsonIgnore]
        public ErrorSubType ErrorCode { get; set; }
    }

    public enum MessageType
    {
        IGNORERROR = -1,
        INFO,
        WARNING,
        ERROR,
        SUCCESS,
        RECORDNOTFOUND
    };

    public enum ErrorSubType
    {
        None,
        PermissionError
    }
}
