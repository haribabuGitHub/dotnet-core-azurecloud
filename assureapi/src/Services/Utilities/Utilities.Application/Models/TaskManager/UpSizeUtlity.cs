// <copyright file="UpSizeUtlity.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    public class UpSizeUtlity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpSizeUtlity"/> class.
        /// </summary>
        public UpSizeUtlity()
        {
            this.ListDrivers = new List<ListDataBindModel>();
            this.DriversOption = string.Empty;
            this.TNSService = string.Empty;
            this.Server = string.Empty;
            this.Database = string.Empty;
            this.UserName = string.Empty;
            this.Password = string.Empty;
        }

        /// <summary>
        /// Gets or sets the list drivers.
        /// </summary>
        /// <value>
        /// The list drivers.
        /// </value>
        public List<ListDataBindModel> ListDrivers { get; set; }

        /// <summary>
        /// Gets or sets the drivers option.
        /// </summary>
        /// <value>
        /// The drivers option.
        /// </value>
        public string DriversOption { get; set; }

        /// <summary>
        /// Gets or sets the TNS service.
        /// </summary>
        /// <value>
        /// The TNS service.
        /// </value>
        public string TNSService { get; set; }

        /// <summary>
        /// Gets or sets the server.
        /// </summary>
        /// <value>
        /// The server.
        /// </value>
        public string Server { get; set; }

        /// <summary>
        /// Gets or sets the database.
        /// </summary>
        /// <value>
        /// The database.
        /// </value>
        public string Database { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        /// <value>
        /// The password.
        /// </value>
        public string Password { get; set; }
    }
}
