
namespace Claims.ResourceAPI.Resources
{
    using System.Collections.Generic;
    using Claims.Models;
    using Claims.ResourceAPI.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// IResources class.
    /// </summary>
    public interface IResources
    {
        /// <summary>
        /// Gets the resources for page.
        /// </summary>
        /// <param name="pageId">The page identifier.</param>
        /// <param name="pageName">Name of the page.</param>
        /// <param name="userLanguageCode">The user language code.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>the dictionary value.</returns>
        public Dictionary<string, string> GetResourcesForPage(int pageId, string pageName, string userLanguageCode, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys);

        /// <summary>
        /// Gets the state of the grid.
        /// </summary>
        /// <param name="gridId">The grid identifier.</param>
        /// <param name="userLogin">the user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>the string value.</returns>
        public string GetGridState(string gridId, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys);

        /// <summary>
        /// Gets the global resources.
        /// </summary>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="userLogin">the user login.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>the object of GlobalResources class.</returns>
        public GlobalResources GetGlobalResources(IConfiguration configKeys, UserLogin userLogin, ConnectionStrings connectionStringKeys);
    }
}
