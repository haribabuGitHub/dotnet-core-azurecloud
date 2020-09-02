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
        public List<ClaimDeletionUserGroups> SelectedUserList { get; set; }
    }

    public class ClaimDeletionUserGroups
    {
        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public int Value { get; set; }

        /// <summary>
        /// Gets or sets the label
        /// </summary>
        /// <value>
        /// The label
        /// </value>
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets the type.
        /// </summary>
        /// <value>
        /// The type
        /// </value>
        public string Type { get; set; }

    }
}
