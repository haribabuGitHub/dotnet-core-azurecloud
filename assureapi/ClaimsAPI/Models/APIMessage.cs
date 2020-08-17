using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ClaimsAPI.Models
{
    public class APIMessage : ProdAPIMessage
    {
        public MessageType Type { get; set; }

        [JsonIgnore]
        public ErrorSubType ErrorCode { get; set; }

        /// <summary>
        /// Gets or sets stackTrace.
        /// </summary>
        public string StackTrace { get; set; }

        /// <summary>
        /// Gets or sets exceptionInfo.
        /// </summary>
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

    /// <summary>
    /// Production API Message Class.
    /// </summary>
    public class ProdAPIMessage
    {
        /// <summary>
        /// Gets or sets message.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets statusCode.
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        /// Gets or sets statusText.
        /// </summary>
        public string StatusText { get; set; }
    }
}
