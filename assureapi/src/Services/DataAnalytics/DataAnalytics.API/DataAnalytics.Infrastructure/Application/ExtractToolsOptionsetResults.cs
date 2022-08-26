// <copyright file="ExtractToolsOptionsetResults.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Collections.Generic;
using Claims.Common;
using Claims.Models;
using Claims.Security;
using DataAnalytics.Application.Models;
using Newtonsoft.Json;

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
        public ApiResponse<Results> SaveOptionset(ExtractToolOptions extractToolOption)
        {
            string sOptionsetName = extractToolOption.OptionsetName;
            int iOptionsetId = extractToolOption.OptionSetID;
            Dictionary<string, dynamic> dictParam = new Dictionary<string, dynamic>();
            dictParam.Add(extractToolOption.ModuleName.ToUpper(), extractToolOption.optionSet);
            string sJsonString = JsonConvert.SerializeObject(dictParam);
            OptionsetResults os = new OptionsetResults(this.objUserLogin, this.connectionStrings, this.m_iClientId);
           int OptionSetID= os.SaveOptionSetJson(sOptionsetName, iOptionsetId, sJsonString, extractToolOption.TaskTypeId, extractToolOption.DIOptionSetId);//come back for taask type
            Results objResults = new Results();
            objResults.Message = Globalization.GetString("dataanalytics.saveoptions", m_iClientId);
            objResults.OptionSetId = OptionSetID;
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
        /// <returns></returns>
        public Dictionary<string, ExtractToolOptionSetCollection> GetOptionSet(int iOptionsetId)
        {
            OptionsetResults os = new OptionsetResults(this.objUserLogin, this.connectionStrings, this.m_iClientId);
            string sJsonString = os.GetOptionsetJson(iOptionsetId);
            Dictionary<string, ExtractToolOptionSetCollection> dOptionSet = JsonConvert.DeserializeObject<Dictionary<string, ExtractToolOptionSetCollection>>(sJsonString);
            return dOptionSet;
        }
    }
}
