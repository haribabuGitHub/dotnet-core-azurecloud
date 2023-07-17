// <copyright file="IDataAnalyticsHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;
using Claims.Security;
using Newtonsoft.Json.Linq;


namespace DataAnalytics.Infrastructure.Interface
{
    /// <summary>
    /// IDataAnalyticsHelper.
    /// </summary>
    public interface IDataAnalyticsHelper
    {

        /// <summary>
        /// Get Option Set.
        /// </summary>
        /// <param name="iOptionsetId">iOptionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <returns></returns>
        public JObject GetOptionsetSettings(int iOptionsetId, UserLogin userLogin, ConnectionStrings connectionStrings);
    }
}
