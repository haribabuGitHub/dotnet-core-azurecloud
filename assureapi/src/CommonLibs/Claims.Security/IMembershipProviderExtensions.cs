namespace Claims.Security.Authentication
{
    interface IMembershipProviderExtensions
    {
        /// <summary>
        /// Gets and sets connection string name
        /// which may be configured in the Web.config or
        /// similar configuration file
        /// </summary>
        string ConnectionStringName { get; set; }

        /// <summary>
        /// Gets and sets connection string user name
        /// information such as might be required for
        /// Active Directory or LDAP authentication
        /// </summary>
        string ConnectionUsername { get; set; }
        /// <summary>
        /// Gets and sets connection string password
        /// information such as might be required for
        /// Active Directory or LDAP authentication
        /// </summary>
        string ConnectionPassword { get; set; }
    }
}
