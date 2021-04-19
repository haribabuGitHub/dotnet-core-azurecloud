using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Security.Authentication
{
    interface IMembershipProviderExtensions
    {
        /// <summary>
        /// Gets and sets connection string name
        /// which may be configured in the Web.config or
        /// similar configuration file
        /// </summary>
        string connectionStringName { get; set; }

        /// <summary>
        /// Gets and sets connection string user name
        /// information such as might be required for
        /// Active Directory or LDAP authentication
        /// </summary>
        string connectionUsername { get; set; }
        /// <summary>
        /// Gets and sets connection string password
        /// information such as might be required for
        /// Active Directory or LDAP authentication
        /// </summary>
        string connectionPassword { get; set; }
    }
}
