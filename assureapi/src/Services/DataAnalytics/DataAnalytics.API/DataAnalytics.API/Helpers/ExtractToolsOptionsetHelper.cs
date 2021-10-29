// <copyright file="ExtractToolsOptionsetHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
using Claims.Models;
using Claims.Security;
using DataAnalytics.Application.Models;
using DataAnalytics.Infrastructure.Interface;
using DataAnalytics.Infrastructure.Application;

namespace DataAnalytics.API.Helpers
{
    /// <summary>
    /// ExtractToolsOptionsetHelper class
    /// </summary>
    public class ExtractToolsOptionsetHelper : IExtractToolsOptionsetHelper
    {
        /// <summary>
        /// SaveOptionsetSettings.
        /// </summary>
        /// <param name="extractToolsOptionset">extractToolsOptionset.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <returns>Optioset Results.</returns>
        public ApiResponse<Results> SaveOptionsetSettings(ExtractToolsOptionset extractToolsOptionset, UserLogin userLogin, ConnectionStrings connectionStrings)
        {
            ExtractToolsOptionsetResults objExtractToolsOptionsetResults = new ExtractToolsOptionsetResults(userLogin, connectionStrings, userLogin.ClientId);
            return objExtractToolsOptionsetResults.SaveOptionset(extractToolsOptionset);
        }
    }
}
