namespace Utilities.Infrastructure.PowerView
{
    using Claims.Security;
    using Microsoft.AspNetCore.Hosting;
    using System.Collections.Generic;
    using Utilities.Application.Models.PowerView;

    public interface IPowerView
    {
        /// <summary>
        /// Gets the views list.
        /// </summary>
        /// <param name="userlogin">The user login.</param>
        /// <returns>Views list.</returns>
        public Views GetViewsList(UserLogin userLogin);

        /// <summary>
        /// Gets the language.
        /// </summary>
        /// <param name="securityConnString">The security Connection String.</param>
        /// <returns>Language dropdown list.</returns>
        /// <exception cref="RMAppException">Error while getting available languages.</exception>
        public List<Language> GetLanguage(string securityConnString);

        /// <summary>
        /// Get the data collection templates.
        /// </summary>
        /// <param name="userlogin">The user login.</param>
        /// <returns>Data Collection Templates.</returns>
        public List<Template> GetTemplates(UserLogin userLogin);

        public PowerViewFormEdit GetViewName(UserLogin userLogin, string viewConnString, int viewId);

        public PVDefinition GetPVDefinition(int viewId, UserLogin userLogin, string viewConnString, int clientId, string authToken, IWebHostEnvironment hosting);

    }
}