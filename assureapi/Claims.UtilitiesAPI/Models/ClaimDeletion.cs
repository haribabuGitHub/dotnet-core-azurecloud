using Claims.Models;
using System.Collections.Generic;

namespace Claims.UtilitiesAPI.Models
{
    public class ClaimDeletion
    {
        /// <summary>
        /// Gets or sets all the Available Users and Groups.
        /// </summary>
        /// <value>
        /// The Available Users and Groups.
        /// </value>
        public List<IDictionary<string, object>> AvailableUserGroups { get; set; }

        /// <summary>
        /// Gets or sets the List of Users Selected.
        /// </summary>
        /// <value>
        /// The Selected Users.
        /// </value>
        public List<UserGroup> SelectedUserList { get; set; }
    }
}
