// <copyright file="apimessage.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.OrganisationHierarchyAPI.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Message Type.
    /// </summary>
    public enum MessageType
    {
        /// <summary>
        /// IGNORERROR
        /// </summary>
        IGNORERROR = -1,

        /// <summary>
        /// INFO
        /// </summary>
        INFO,

        /// <summary>
        /// WARNING
        /// </summary>
        WARNING,

        /// <summary>
        /// ERROR
        /// </summary>
        ERROR,

        /// <summary>
        /// SUCCESS
        /// </summary>
        SUCCESS,

        /// <summary>
        /// RECORDNOTFOUND
        /// </summary>
        RECORDNOTFOUND,
    }

    /// <summary>
    /// Error SubType.
    /// </summary>
    public enum ErrorSubType
    {
        /// <summary>
        /// None
        /// </summary>
        None,

        /// <summary>
        /// PermissionError
        /// </summary>
        PermissionError,
    }

    /// <summary>
    /// APIMessage.
    /// </summary>
    public class APIMessage : ProdAPIMessage
    {
        /// <summary>
        /// Gets or Sets Type.
        /// </summary>
        public MessageType Type { get; set; }

        /// <summary>
        /// Gets or Sets ErrorCode.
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
