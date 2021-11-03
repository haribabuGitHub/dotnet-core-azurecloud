// <copyright file="IExtractToolsOptionsetHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;
using Claims.Security;
using DataAnalytics.Application.Models;

namespace DataAnalytics.Infrastructure.Interface
{
    /// <summary>
    /// IExtractToolsOptionsetHelper.
    /// </summary>
    public interface IExtractToolsOptionsetHelper
    {
        /// <summary>
        /// SaveOptionsetSettings
        /// </summary>
        /// <param name="extractToolsOptionset">extractToolsOptionset.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <returns>Response Message.</returns>
        public ApiResponse<Results> SaveOptionsetSettings(ExtractToolsOptionset extractToolsOptionset, UserLogin userLogin, ConnectionStrings connectionStrings);


        /// <summary>
        /// Get Option Set.
        /// </summary>
        /// <param name="iOptionsetId">iOptionsetId.</param>
        /// <param name="sTaskType">sTaskType.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <returns></returns>
        public ExtractToolsOptionset GetOptionsetSettings(int iOptionsetId, string sTaskType, UserLogin userLogin, ConnectionStrings connectionStrings);
    }
}
