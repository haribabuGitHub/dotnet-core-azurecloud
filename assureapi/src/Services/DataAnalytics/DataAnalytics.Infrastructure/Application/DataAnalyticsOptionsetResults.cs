// <copyright file="DataAnalyticsResults.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;
using Claims.Security;
using Newtonsoft.Json.Linq;

namespace DataAnalytics.Infrastructure.Application
{
    /// <summary>
    /// Class for extract tools optionset settings.
    /// </summary>
    public class DataAnalyticsResults
    {
        /// <summary>
        /// connectionStrings 
        /// </summary>
        private readonly ConnectionStrings connectionStrings;
        /// <summary>
        /// Client ID for multi-tenant environment, cloud
        /// </summary>
        private readonly int m_iClientId = 0;
        /// <summary>
        /// The object user login.
        /// </summary>
        private readonly UserLogin objUserLogin = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataAnalyticsResults"/> class.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="connectionStrings">The connection strings.</param>
        public DataAnalyticsResults(UserLogin userLogin, ConnectionStrings connectionStrings, int p_iClientId)
        {
            this.connectionStrings = connectionStrings;
            this.objUserLogin = userLogin;
            m_iClientId = p_iClientId;

        }



        /// <summary>
        /// Get OptionSet for DataAnalytics
        /// </summary>
        /// <param name="iOptionsetId">iOptionsetId.</param>
        /// <returns></returns>

        public JObject GetOptionSet(int iOptionsetId)
        {
            OptionsetResults os = new OptionsetResults(this.objUserLogin, this.connectionStrings, this.m_iClientId);
            string sJsonString = os.GetOptionsetJson(iOptionsetId);
            JObject jOptionSet = JObject.Parse(sJsonString);
            return jOptionSet;
        }
    }
}
