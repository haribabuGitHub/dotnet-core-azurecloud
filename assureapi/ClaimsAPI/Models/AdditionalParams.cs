using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ClaimsAPI.Models
{
    public class AdditionalParams
    {
        /// <summary>
        /// Gets or sets a value indicating whether this instance is error.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is error; otherwise, <c>false</c>.
        /// </value>
        public bool IsError { get; set; }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is password policy enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is password policy enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsPasswordPolicyEnabled { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is domain authentication enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is domain authentication enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsDomainAuthenticationEnabled { get; set; }

        /// <summary>
        /// Gets or sets the new user identifier.
        /// </summary>
        /// <value>
        /// The new user identifier.
        /// </value>
        public int NewUserId { get; set; }

        /// <summary>
        /// Gets or sets the new group identifier.
        /// </summary>
        /// <value>
        /// The new group identifier.
        /// </value>
        public int NewGroupId { get; set; }

        /// <summary>
        /// Gets or sets the new database identifier.
        /// </summary>
        /// <value>
        /// The new database identifier.
        /// </value>
        public int NewDBId { get; set; }

        /// <summary>
        /// Gets or sets the index of the node.
        /// </summary>
        /// <value>
        /// The index of the node.
        /// </value>
        public string NodeIndex { get; set; }

        /// <summary>
        /// Gets or sets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is user exists.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is user exists; otherwise, <c>false</c>.
        /// </value>
        public bool IsUserExists { get; set; }

        /// <summary>
        /// Gets or sets the warning.
        /// </summary>
        /// <value>
        /// The warning.
        /// </value>
        public string Warning { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is module security enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is module security enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsModuleSecurityEnabled { get; set; }
    }
}
