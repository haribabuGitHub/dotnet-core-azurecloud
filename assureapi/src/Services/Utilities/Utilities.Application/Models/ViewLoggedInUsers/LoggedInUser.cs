// <copyright file="LoggedInUsers.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    public class LoggedInUser
    {
        /// <summary>
        /// The UserName.
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// The Email.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// The Database.
        /// </summary>
        public string Database { get; set; }

        /// <summary>
        /// The LastAccess.
        /// </summary>
        public string LastAccess { get; set; }

        /// <summary>
        /// The PhoneNumber.
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// The SessionID.
        /// </summary>
        public string SessionID { get; set; }

        /// <summary>
        /// The CurrentUserText.
        /// </summary>
        public string CurrentUserText { get; set; }
    }
}
