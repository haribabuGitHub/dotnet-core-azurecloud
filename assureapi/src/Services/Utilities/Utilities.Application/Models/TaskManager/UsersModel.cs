// <copyright company="CSC" file="UsersModel.cs">
// Copyright © 2017, CSC
// [Copyright]
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;

    /// <summary>
    /// Model for holding the LOB List Values.
    /// </summary>
    public class UsersModel
    {
        /// <summary>
        /// Gets or sets the mail id for the user.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the group id for user.
        /// </summary>
        public int GroupID { get; set; }

        /// <summary>
        /// Gets or sets the name for the user.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Type for the user.
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets the User ID for the User.
        /// </summary>
        public string UserID { get; set; }

    }
}