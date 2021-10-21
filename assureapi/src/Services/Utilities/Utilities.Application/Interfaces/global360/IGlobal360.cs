// <copyright file="IGlobal360.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Utilities.Application.Interfaces
{
    using System.Collections.Generic;
    using Claims.Models;
    using Claims.Security;
    using Utilities.Application.Models.Global360;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// IGlobal360.
    /// </summary>
    public interface IGlobal360
    {
        public TemplateList GetGlobalNetTemplateList(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, int templateid);

        /// <summary>
        /// GetErrorMettings.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <returns>Error Meetings.</returns>
        public List<MeetingId> GetErrorMettings(UserLogin userLogin);

        /// <summary>
        /// CreateRecordFrmGlobal360.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connection strings object.</param>
        /// <param name="meetinghref">Template object to be saved.</param>
        public ClaimsRecord CreateRecordFrmGlobal360(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string meetinghref, HttpRequest request);

        /// <summary>
        /// GetMeetingFrom360.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connection strings object.</param>
        /// <param name="refernceid">Assure claims ref id.</param>
        /// <param name="parenttable">Assure Claim parent table.</param>
        /// <returns>Meeting response from 360.</returns>
        public dynamic GetMeetingFrom360(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string refernceid, string parenttable);

        /// <summary>
        /// Create Meeting.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connection strings object.</param>
        /// <param name="externalid">Assure Claims claim number.</param>
        /// <param name="meetinghref">Meeting Link.</param>
        /// <param name="tablename">Assure Claims table name.</param>
        /// <returns>Meeting response from 360.</returns>
        public MeetingResponse CreateMeeting(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string externalid, string meetinghref, string tablename);

        ///// <summary>
        ///// Get 360 template list.
        ///// </summary>
        ///// <param name="userLogin">user login object.</param>
        ///// <param name="configuration">configuration object.</param>
        ///// <param name="connectionStrings">connection strings object.</param>
        ///// <param name="meetinghref">Meeting Link.</param>
        ///// <param name="tablename">Assure Claims table.</param>
        ///// <returns>List of templates.</returns>
        //public Digital360Templates Get360Template(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, Digital360Brand digital360Brand, string tablename);

        /// <summary>
        /// Get assure claim field list.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="tablename">event or claim.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connectionStrings object.</param>
        /// <returns>list of global 360 mapped fields.</returns>
        public List<AssureClaimFields> GetrmAFieldList(UserLogin userLogin, string tablename, IConfiguration configuration, ConnectionStrings connectionStrings);

        /// <summary>
        /// TemplatelistForRecord.
        /// </summary>
        /// <param name="userLogin">user login object</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connections string object.</param>
        /// <param name="parenttable">parenttable.</param>
        /// <param name="refernceid">refernceid.</param>
        /// <returns>Template schema.</returns>
        public Digital360Templates TemplatelistForRecord(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string parenttable, string refernceid);

        /// <summary>
        /// delete template information for specific template id.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="templateid">Assure claims template id.</param>
        public void DeleteTemplate(UserLogin userLogin, int templateid);

        /// <summary>
        /// SaveTemplateConfiguration.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="template">Template object to be saved.</param>
        public void SaveTemplateConfiguration(UserLogin userLogin, Template template);

        /// <summary>
        /// Get360Brands.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connection strings object.</param>
        /// <returns>List of Brands in Global 360.</returns>
        public BrandResponse Get360Brands(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings);

        ///// <summary>
        ///// RequestForEvidence.
        ///// </summary>
        ///// <param name="userLogin">user login object</param>
        ///// <param name="templateStepsRequest">Request for Evidence object.</param>
        ///// <param name="configuration">configuration object.</param>
        ///// <param name="connectionStrings">connections string object.</param>
        ///// <returns>Template schema.</returns>
        //public dynamic RequestForEvidence(UserLogin userLogin, RequestForEvidence templateStepsRequest, IConfiguration configuration, ConnectionStrings connectionStrings);

        /// <summary>
        /// Get List of Templates configured in Assure Claims.
        /// </summary>
        /// <param name="userLogin">user login object</param>
        /// <param name="Url">Urlhelper object.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="https">is https configured.</param>
        /// <returns>List of Templates.</returns>
        public Response<List<Template>> GetTemplateList(UserLogin userLogin, IUrlHelper Url, IConfiguration configuration, bool https);

        /// <summary>
        /// Get template information for specific template id.
        /// </summary>
        /// <param name="userLogin">user login object</param>
        /// <param name="templateid">Assure claims template id.</param>
        /// <returns>Template object.</returns>
        public Template GetTemplate(UserLogin userLogin, int templateid, IConfiguration configuration, ConnectionStrings connectionStrings);

        /// <summary>
        /// RequestForEvidence.
        /// </summary>
        /// <param name="userLogin">user login object</param>
        /// <param name="templateStepsRequest">Request for Evidence object.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connections string object.</param>
        /// <param name="parenttable">parenttable.</param>
        /// <param name="refernceid">refernceid.</param>
        /// <returns>Template schema.</returns>
        public dynamic RequestForEvidence(UserLogin userLogin, RequestForEvidence templateStepsRequest, IConfiguration configuration, ConnectionStrings connectionStrings, string parenttable, string refernceid);

        /// <summary>
        /// GetContinuationID.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>ContinuationID.</returns>
        public string GetContinuationID(UserLogin userLogin);

        /// <summary>
        /// UpdateContinuationID.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="parmValue">parmValue.</param>
        public bool UpdateContinuationID(UserLogin userLogin, string parmValue);

        /// <summary>
        /// GetErrorMettings.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="meetingid">meetingid.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <returns>Error Meetings.</returns>
        public OpenMeeting OpenMeeting(UserLogin userLogin, string meetingid, IConfiguration configuration, ConnectionStrings connectionStrings);
    }
}
