// <copyright file="DocToRtf.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;

    /// <summary>
    /// DocToRtf.
    /// </summary>
    public class DocToRtf
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocToRtf"/> class.
        /// </summary>
        public DocToRtf()
        {
            this.Servers = new List<ListDataBindModel>();
            this.Serverlist = string.Empty;
            this.SourceFileLocation = string.Empty;
            this.DestFileLocation = string.Empty;
            this.DbServer = string.Empty;
        }

        /// <summary>
        /// Gets or sets the servers.
        /// </summary>
        /// <value>
        /// The servers.
        /// </value>
        public List<ListDataBindModel> Servers { get; set; }

        /// <summary>
        /// Gets or sets the serverlist.
        /// </summary>
        /// <value>
        /// The serverlist.
        /// </value>
        public string Serverlist { get; set; }

        /// <summary>
        /// Gets or sets the source file location.
        /// </summary>
        /// <value>
        /// The source file location.
        /// </value>
        public string SourceFileLocation { get; set; }

        /// <summary>
        /// Gets or sets the dest file location.
        /// </summary>
        /// <value>
        /// The dest file location.
        /// </value>
        public string DestFileLocation { get; set; }

        /// <summary>
        /// Gets or sets the database server.
        /// </summary>
        /// <value>
        /// The database server.
        /// </value>
        public string DbServer { get; set; }
    }
}