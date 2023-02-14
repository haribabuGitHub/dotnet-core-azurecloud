// <copyright file="DataAnalyticsHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
using Claims.Models;
using Claims.Security;
using DataAnalytics.Application.Models;
using DataAnalytics.Infrastructure.Application;
using DataAnalytics.Infrastructure.Interface;
using Newtonsoft.Json.Linq;


namespace DataAnalytics.API.Helpers
{
    /// <summary>
    /// DataAnalyticsHelper class
    /// </summary>
    public class DataAnalyticsHelper : IDataAnalyticsHelper
    {
        

        /// <summary>
        /// Get Option Set.
        /// </summary>
        /// <param name="iOptionsetId">iOptionsetId.</param>
        /// <param name="sTaskType">sTaskType.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <returns></returns>
        public JObject GetOptionsetSettings(int iOptionsetId, UserLogin userLogin, ConnectionStrings connectionStrings)
        {
            DataAnalyticsResults objDataAnalyticsResults = new DataAnalyticsResults(userLogin, connectionStrings, userLogin.ClientId);
            return objDataAnalyticsResults.GetOptionSet(iOptionsetId);
        }
    }
}
