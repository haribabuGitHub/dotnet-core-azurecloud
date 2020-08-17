using Newtonsoft.Json;

namespace Claims.CommonAPI.Models
{
    public class APIMessage : ProdAPIMessage
    {
        public MessageType Type { get; set; }

        [JsonIgnore]
        public ErrorSubType ErrorCode { get; set; }

        public string StackTrace { get; set; }

        public dynamic ExceptionInfo { get; set; }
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

    public class ProdAPIMessage
    {
        public string Message { get; set; }

        public int StatusCode { get; set; }

        public string StatusText { get; set; }
    }
}
