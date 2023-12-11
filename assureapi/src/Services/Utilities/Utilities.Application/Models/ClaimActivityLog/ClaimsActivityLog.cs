// <copyright file="ClaimsActivityLog.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.ClaimActivityLog
{
    /// <summary>
    ///   ClaimsActivityLog.
    /// </summary>
    public class ClaimsActivityLog : ViewModel
    {
        /// <summary>Gets or sets the log identifier.</summary>
        /// <value>The log identifier.</value>
        public int LogId { get; set; }

        /// <summary>Gets or sets the table identifier.</summary>
        /// <value>The table identifier.</value>
        public int TableId { get; set; }

        /// <summary>Gets or sets the name of the table.</summary>
        /// <value>The name of the table.</value>
        public string TableName { get; set; }

        /// <summary>Gets or sets the operation code.</summary>
        /// <value>The operation code.</value>
        public int OperationCode { get; set; }

        /// <summary>Gets or sets the operation.</summary>
        /// <value>The operation.</value>
        public string Operation { get; set; }

        /// <summary>Gets or sets the activity type code.</summary>
        /// <value>The activity type code.</value>
        public int ActivityTypeCode { get; set; }

        /// <summary>Gets or sets the type of the activity.</summary>
        /// <value>The type of the activity.</value>
        public string ActivityType { get; set; }

        /// <summary>Gets or sets the log text.</summary>
        /// <value>The log text.</value>
        public string LogText { get; set; }

        /// <summary>Gets or sets the log text HTML comments.</summary>
        /// <value>The log text HTML comments.</value>
        public string LogTextHtmlComments { get; set; }

        /// <summary>Gets or sets the Ready For Extract.</summary>
        /// <value>The ReadyForExtract.</value>
        public bool ReadyForExtract { get; set; }

        /// <summary>Gets or sets the Ready For Extract.</summary>
        /// <value>The ReadyForExtract.</value>
        public string ReadyForExtractValue { get; set; }
    }
}