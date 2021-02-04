// <copyright file="IGlobal360.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.UtilitiesAPI.Global360
{
    using System.Collections.Generic;
    using Claims.Settings;
    using Claims.UtilitiesAPI.Models.Global360;

    /// <summary>
    /// IGlobal360.
    /// </summary>
    public interface IGlobal360
    {
        /// <summary>
        /// GetMeetingFrom360.
        /// </summary>
        /// <param name="sysSettings">Assure claims settings object.</param>
        /// <param name="refernceid">Assure claims ref id.</param>
        /// <param name="parenttable">Assure Claim parent table id.</param>
        /// <returns>Meeting response from 360.</returns>
        public string GetMeetingFrom360(SysSettings sysSettings, string refernceid, int parenttable);

        /// <summary>
        /// Create Meeting.
        /// </summary>
        /// <param name="sysSettings">Assure Claims Settings object.</param>
        /// <param name="externalid">Assure Claims claim number.</param>
        /// <param name="meetinghref">Meeting Link.</param>
        /// <param name="tableid">Assure Claims table id.</param>
        /// <returns>Meeting response from 360.</returns>
        public MeetingResponse CreateMeeting(SysSettings sysSettings, string externalid, string meetinghref, int tableid);

        /// <summary>
        /// Get 360 template list.
        /// </summary>
        /// <param name="sysSettings">Assure Claims Settings object.</param>
        /// <param name="dummymeeting">Dummy meeting id.</param>
        /// <param name="meetinghref">Meeting Link.</param>
        /// <param name="tableid">Assure Claims table id.</param>
        /// <returns>List of templates.</returns>
        public string Get360Template(SysSettings sysSettings, string dummymeeting, string meetinghref, int tableid);

        /// <summary>
        /// Get assure claim field list.
        /// </summary>
        /// <param name="tablename">event or claim.</param>
        /// <returns>list of global 360 mapped fields.</returns>
        public List<AssureClaimFields> GetrmAFieldList(string tablename);

        /// <summary>
        /// SaveTemplateMapping.
        /// </summary>
        /// <param name="mappinglist">mappinglist.</param>
        /// <param name="templateid">templateid.</param>
        public void SaveTemplateMapping(List<TemplateMapping> mappinglist, int templateid);

        /// <summary>
        /// Get template configuratin from global 360.
        /// </summary>
        /// <param name="templateid">Assure claims template id.</param>
        /// <param name="sysSettings">Assure claims SysSettings.</param>
        /// <returns>Template object.</returns>
        public string GetTemplateconfigurationFrom360(int templateid, SysSettings sysSettings);

        /// <summary>
        /// delete template information for specific template id.
        /// </summary>
        /// <param name="templateid">Assure claims template id.</param>
        public void DeleteTemplate(int templateid);

        /// <summary>
        /// SaveTemplateConfiguration.
        /// </summary>
        /// <param name="template">Template object to be saved.</param>
        public void SaveTemplateConfiguration(Template template);

        /// <summary>
        /// Get360Brands.
        /// </summary>
        /// <param name="sysSettings">Assure Claims Settings.</param>
        /// <returns>Brand list.</returns>
        public BrandResponse Get360Brands(SysSettings sysSettings);

        /// <summary>
        /// Submit Request for Evidence.
        /// </summary>
        /// <param name="templateStepsRequest">Request object to get steps.</param>
        /// <param name="sysSettings">Assure Claims Settings object.</param>
        /// <returns>List of templates.</returns>
        public string RequestForEvidence(RequestForEvidence templateStepsRequest, SysSettings sysSettings);

        /// <summary>
        /// Get List of Templates configured in Assure Claims.
        /// </summary>
        /// <returns>List of Templates.</returns>
        public List<Template> GetTemplateList();

        /// <summary>
        /// Get template information for specific template id.
        /// </summary>
        /// <param name="templateid">Assure claims template id.</param>
        /// <returns>Template object.</returns>
        public Template GetTemplate(int templateid);

        /// <summary>
        /// Call 360 API.
        /// </summary>
        /// <param name="apiurl">360 api url.</param>
        /// <param name="authtoken">token.</param>
        /// <param name="sJsonString">json request.</param>
        /// <param name="httpVerb">http verb.</param>
        /// <returns>response from Global Net 360.</returns>
        public string Call360API(string apiurl, string authtoken, string sJsonString, string httpVerb);
    }
}
