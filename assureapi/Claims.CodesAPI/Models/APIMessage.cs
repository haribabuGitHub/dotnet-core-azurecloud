// <copyright file="APIMessage.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI.Models
{
    using System.Text.Json.Serialization;

    /// <summary>
    /// Message Type Enum.
    /// </summary>
    public enum MessageType
    {
        IGNORERROR = -1,
        INFO,
        WARNING,
        ERROR,
        SUCCESS,
        RECORDNOTFOUND
    }

    /// <summary>
    /// Error Sub Type.
    /// </summary>
    public enum ErrorSubType
    {
        None,
        PermissionError
    }

    /// <summary>
    /// APIMessage.
    /// </summary>
    public class APIMessage : ProdAPIMessage
    {
        /// <summary>
        /// Gets or sets Type.
        /// </summary>
        public MessageType Type { get; set; }

        /// <summary>
        /// Gets or sets ErrorCode.
        /// </summary>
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
