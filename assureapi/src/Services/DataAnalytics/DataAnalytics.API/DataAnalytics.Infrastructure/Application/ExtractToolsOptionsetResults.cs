// <copyright file="ExtractToolsOptionsetResults.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Common;
using Claims.Db;
using Claims.Models;
using Claims.Security;
using DataAnalytics.Application.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DataAnalytics.Infrastructure.Application
{
    /// <summary>
    /// Class for extract tools optionset settings.
    /// </summary>
    public class ExtractToolsOptionsetResults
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
        /// Initializes a new instance of the <see cref="ExtractToolsOptionsetResults"/> class.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="connectionStrings">The connection strings.</param>
        public ExtractToolsOptionsetResults(UserLogin userLogin, ConnectionStrings connectionStrings,int p_iClientId)
        {   
            this.connectionStrings = connectionStrings;
            this.objUserLogin = userLogin;
            m_iClientId = p_iClientId;

        }
             
        /// <summary>
        /// SaveOptionset settings
        /// </summary>
        /// <param name="the object extractToolOptionset"></param>
        /// <returns>Response message</returns>
        public ApiResponse<Results> SaveOptionset(ExtractToolsOptionset extractToolOptionset)
        {
            DbWriter dbWriter = DbFactory.GetDbWriter(this.connectionStrings.TaskManagerDataSource);
            string sOptionsetName = extractToolOptionset.OptionsetName;
            int iOptionsetId = extractToolOptionset.OptionSetID;
            string sJsonString = JsonConvert.SerializeObject(extractToolOptionset);
            var jObject = JsonConvert.DeserializeObject<JObject>(sJsonString);
            jObject.Property("OptionSetID").Remove();
            jObject.Property("OptionsetName").Remove();
            sJsonString = jObject.ToString();
            Optionset os = new Optionset(this.objUserLogin, this.connectionStrings, this.m_iClientId);


            os.SaveOptionSetJson(sOptionsetName, iOptionsetId, sJsonString, "");//come back for taask type


            Results objResults = new Results();
            objResults.Message =Globalization.GetString("dataanalytics.saveoptions", m_iClientId);
            ApiResponse<Results> objTaskResponse = new ApiResponse<Results>()
            {
                Embedded = objResults
            };
            return objTaskResponse;
        }
        /// <summary>
        /// Get OptionSet for Extract Tool
        /// </summary>
        /// <param name="iOptionsetId">iOptionsetId.</param>
        /// <param name="sTaskType">sTaskType.</param>
        /// <returns></returns>
        public ExtractToolsOptionset GetOptionSet(int iOptionsetId, string sTaskType)
        {
            Optionset os = new Optionset(this.objUserLogin, this.connectionStrings, this.m_iClientId);
            string sJsonString = os.GetOptionsetJson(iOptionsetId, sTaskType);
            ExtractToolsOptionset optionSet = JsonConvert.DeserializeObject<ExtractToolsOptionset>(sJsonString);
            return optionSet;
        }

    }
}
