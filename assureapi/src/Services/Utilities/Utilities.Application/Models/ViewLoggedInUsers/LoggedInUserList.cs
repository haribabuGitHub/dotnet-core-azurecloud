// <copyright file="LoggedInUserList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using System.Collections.Generic;

    public class LoggedInUserList
    {
        /// <summary>
        /// The LoggedInUser List.
        /// </summary>
        public List<LoggedInUser> LoggedInUsersList { get; set; }

        /// <summary>
        /// The ExternalLogout List.
        /// </summary>
        public List<ExternalLogout> ExternalLogoutList { get; set; }
    }
}
