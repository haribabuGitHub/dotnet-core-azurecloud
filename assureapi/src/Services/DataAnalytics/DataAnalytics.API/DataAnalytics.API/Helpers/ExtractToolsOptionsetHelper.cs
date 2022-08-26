// <copyright file="ExtractToolsOptionsetHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
using Claims.Models;
using Claims.Security;
using DataAnalytics.Application.Models;
using DataAnalytics.Infrastructure.Application;
using DataAnalytics.Infrastructure.Interface;
using System.Collections.Generic;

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
        public ApiResponse<Results> SaveOptionsetSettings(ExtractToolOptions extractToolsOptionset, UserLogin userLogin, ConnectionStrings connectionStrings)
        {
            ExtractToolsOptionsetResults objExtractToolsOptionsetResults = new ExtractToolsOptionsetResults(userLogin, connectionStrings, userLogin.ClientId);
            return objExtractToolsOptionsetResults.SaveOptionset(extractToolsOptionset);
        }
  
        /// <summary>
        /// Get Option Set.
        /// </summary>
        /// <param name="iOptionsetId">iOptionsetId.</param>
        /// <param name="sTaskType">sTaskType.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <returns></returns>
        public Dictionary<string, ExtractToolOptionSetCollection> GetOptionsetSettings(int iOptionsetId, UserLogin userLogin, ConnectionStrings connectionStrings)
        {
            ExtractToolsOptionsetResults objExtractToolsOptionsetResults = new ExtractToolsOptionsetResults(userLogin, connectionStrings, userLogin.ClientId);
            return objExtractToolsOptionsetResults.GetOptionSet(iOptionsetId);
        }
    }
}
