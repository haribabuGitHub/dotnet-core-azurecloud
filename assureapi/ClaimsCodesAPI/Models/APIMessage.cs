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
    public class APIMessage
    {
        /// <summary>
        /// Gets or sets Message.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets Type.
        /// </summary>
        public MessageType Type { get; set; }

        /// <summary>
        /// Gets or sets ErrorCode.
        /// </summary>
        [JsonIgnore]
        public ErrorSubType ErrorCode { get; set; }
    }
}
