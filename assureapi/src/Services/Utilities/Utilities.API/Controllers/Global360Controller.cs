// <copyright file="Global360Controller.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Utilities.API.Controllers
{
    using System;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.Global360;

    /// <summary>
    /// The Global360Controller.
    /// </summary>
    [Authorize]
    [Route("[controller]")]
    [ApiController]
    public class Global360Controller : ControllerBase
    {
        /// <summary>
        /// The httpContextAccessor.
        /// </summary>
        private readonly IHttpContextAccessor httpContextAccessor;

        /// <summary>
        /// The global360.
        /// </summary>
        private readonly IGlobal360 global360;

        /// <summary>
        /// configKeys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// connectionStringKeys.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        /// <summary>
        /// User Name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        ///  Auth Token.
        /// </summary>
        private string authToken;

        /// <summary>
        /// Data source Name.
        /// </summary>
        private string dsnName = string.Empty;

        /// <summary>
        /// clientId.
        /// </summary>
        private int? clientId;

        private UserLogin userLogin = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="Global360Controller"/> class.
        /// </summary>
        /// <param name="global360">global360.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringProvider">connectionStringProvider.</param>
        /// <param name="generator">generator.</param>
        /// <param name="httpContextAccessor">httpContextAccessor.</param>
        public Global360Controller(IGlobal360 global360, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IHttpContextAccessor httpContextAccessor)
        {
            this.global360 = global360;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Gets the userlogin.
        /// </summary>
        /// <value>
        /// The user login.
        /// </value>
        public UserLogin UserLogin
        {
            get
            {
                if (object.ReferenceEquals(this.userLogin, null))
                {
                    this.userLogin = new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);
                }

                return this.userLogin;
            }
        }

        /// <summary>
        /// Gets userName.
        /// </summary>
        protected virtual string UserName
        {
            get
            {
                if (string.IsNullOrEmpty(this.userName))
                {
                    this.Request.Headers.TryGetValue("userName", out StringValues value);
                    this.userName = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.userName;
            }
        }

        /// <summary>
        /// Gets dSNName.
        /// </summary>
        protected virtual string DSNName
        {
            get
            {
                if (string.IsNullOrEmpty(this.dsnName))
                {
                    this.Request.Headers.TryGetValue("dsnName", out StringValues value);
                    this.dsnName = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.dsnName;
            }
        }

        /// <summary>
        /// Gets clientId.
        /// </summary>
        protected virtual int ClientId
        {
            get
            {
                if (!this.clientId.HasValue)
                {
                    if (this.configKeys.GetValue<bool>("CloudDeployed"))
                    {
                        this.clientId = this.Request.Headers.TryGetValue("clientId", out StringValues value) ?
                        Convert.ToInt32(RMCryptography.DecryptString(value)) : 0;
                    }
                    else
                    {
                        this.clientId = default(int);
                    }
                }

                return this.clientId.Value;
            }
        }

        /// <summary>
        /// Gets AuthenticationToken.
        /// </summary>
        private string AuthenticationToken
        {
            get
            {
                if (string.IsNullOrEmpty(this.authToken))
                {
                    this.Request.Headers.TryGetValue("Authorization", out StringValues value);
                    this.authToken = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.authToken;
            }
        }

        /// <summary>
        /// Create Meeting.
        /// </summary>
        /// <param name="meeting">Input object.</param>
        /// <returns>Meeting object.</returns>
        [Route("{recordtype}/{recordnumber}/meetings", Name = "360meeting_create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "Createmeeting", smsFunctionName: "global360", tableName: "")]
        public IActionResult CreateMeeting([FromBody] Meeting meeting)
        {
            return new OkObjectResult(this.global360.CreateMeeting(this.UserLogin, this.configKeys, this.connectionStringKeys, meeting.ExternalId, meeting.Href, meeting.Parentname));
        }

        /// <summary>
        /// Create Claim from Global360.
        /// </summary>
        /// <param name="global360Record">Input object.</param>
        /// <returns>Meeting object.</returns>
        [Route("Meetings", Name = "360meeting_claimcreate")]
        [HttpPost]
        public IActionResult CreateRecordFrmGlobal360(Global360Record global360Record)
        {
            return new OkObjectResult(this.global360.CreateRecordFrmGlobal360(this.UserLogin, this.configKeys, this.connectionStringKeys, global360Record.MeetingId, this.Request));
        }

        /// <summary>
        /// Create Claim from Global360.
        /// </summary>
        /// <param name="meetingref">Input object.</param>
        /// <returns>Meeting object.</returns>
        [Route("ErrorMeetings", Name = "360meeting_errormeetings")]
        [HttpGet]
        public IActionResult GetErrorMettings()
        {
            return new OkObjectResult(this.global360.GetErrorMettings(this.UserLogin));
        }

        /// <summary>
        /// Open meeting URL.
        /// </summary>
        /// <param name="meetingid">meetingid.</param>
        /// <returns>Meeting object.</returns>
        [Route("MeetingUrl/{meetingid}", Name = "360meeting_url")]
        [HttpGet]
        public IActionResult GetMeetingUrl(string meetingid)
        {
            return new OkObjectResult(this.global360.OpenMeeting(this.UserLogin, meetingid, this.configKeys, this.connectionStringKeys));
        }

        /// <summary>
        /// GetMeetingFrom360.
        /// </summary>
        /// <param name="parentname">parentname can be claim or event.</param>
        /// <param name="refernceid">claim number or event number.</param>
        /// <returns>Meeting response from 360.</returns>
        [Route("meetings/{parentname}/{refernceid}", Name = "360meeting_view")]
        [HttpGet]
        public IActionResult GetMeetingFrom360(string parentname, string refernceid)
        {
            return new OkObjectResult(this.global360.GetMeetingFrom360(this.UserLogin, this.configKeys, this.connectionStringKeys, refernceid, parentname));
        }

        /// <summary>
        /// Get360Brand.
        /// </summary>
        /// <returns>Brand List.</returns>
        [Route("360brands", Name = "360brand_view")]
        [HttpGet]
        public IActionResult Get360Brand()
        {
            return new OkObjectResult(this.global360.Get360Brands(this.UserLogin, this.configKeys, this.connectionStringKeys));
        }

        /// <summary>
        /// SubmitRequestForEvidence.
        /// </summary>
        /// <param name="templateStepsRequest">templateStepsRequest.</param>
        /// <returns>Request for evidence Template description.</returns>
        [ModuleAuthorize(permissionType: "requestforevidence", smsFunctionName: "global360", tableName: "")]
        [Route("{recordtype}/{recordnumber}/RequestForEvidence", Name = "360RequestForEvidencegc_submit")]
        [HttpPost]
        public IActionResult SubmitRequestForEvidenceforRecord(RequestForEvidence templateStepsRequest)
        {
            string recordtype = this.Request.RouteValues["recordtype"].ToString();
            string recordnumber = this.Request.RouteValues["recordnumber"].ToString();
            return new OkObjectResult(this.global360.RequestForEvidence(this.UserLogin, templateStepsRequest, this.configKeys, this.connectionStringKeys, recordtype, recordnumber));
        }

        /// <summary>
        /// SubmitRequestForEvidenceforGC.
        /// </summary>
        /// <param name="templateStepsRequest">templateStepsRequest.</param>
        /// <returns>Request for evidence Template description.</returns>
        [ModuleAuthorize(permissionType: "requestforevidence", smsFunctionName: "global360", tableName: "")]
        [Route("{recordtype}/{recordnumber}/Templates", Name = "TemplateListforRecordgc_submit")]
        [HttpGet]
        public IActionResult TemplateListforRecord()
        {
            string recordtype = this.Request.RouteValues["recordtype"].ToString();
            string recordnumber = this.Request.RouteValues["recordnumber"].ToString();
            return new OkObjectResult(this.global360.TemplatelistForRecord(this.UserLogin, this.configKeys, this.connectionStringKeys, recordtype, recordnumber));
        }

        /// <summary>
        /// Get List of Templates configured in Assure Claims.
        /// </summary>
        /// <returns>List of Templates.</returns>
        [Route("templates", Name = "templatelist_get")]
        [HttpGet]
        public IActionResult GetTemplateList()
        {
            return new OkObjectResult(this.global360.GetTemplateList(this.UserLogin, this.Url, this.configKeys, this.httpContextAccessor.HttpContext.Request.IsHttps));
        }

        /// <summary>
        /// Get template information for specific template id.
        /// </summary>
        /// <param name="templateid">Assure claims template id.</param>
        /// <returns>Template object.</returns>
        [Route("templates/{templateid}", Name = "template_get")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "global360")]
        public IActionResult GetTemplate()
        {
            int templateid = Convert.ToInt32(this.Request.RouteValues["templateid"]);
            return new OkObjectResult(this.global360.GetTemplate(this.UserLogin, templateid, this.configKeys, this.connectionStringKeys));
        }

        /// <summary>
        /// save template information.
        /// </summary>
        /// <param name="template">Assure claims template object.</param>
        /// <returns>Template object.</returns>
        [Route("templates", Name = "template_create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "global360")]
        public IActionResult SaveTemplate(Template template)
        {
            this.global360.SaveTemplateConfiguration(this.UserLogin, template);
            return new OkObjectResult(true);
        }

        /// <summary>
        /// save template information.
        /// </summary>
        /// <param name="template">Assure claims template object.</param>
        /// <returns>Template object.</returns>
        [Route("templates/{templateid}", Name = "template_update")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "global360")]
        public IActionResult UpdateTemplate(Template template)
        {
            int templateid = Convert.ToInt32(this.Request.RouteValues["templateid"]);
            template.TemplateId = templateid;
            this.global360.SaveTemplateConfiguration(this.UserLogin, template);
            return new OkObjectResult(true);
        }

        /// <summary>
        /// GetAssureClaimFieldList.
        /// </summary>
        /// <param name="parentname">parent name.</param>
        /// <returns>Assure Claims Field List.</returns>
        [Route("fields/{parentname}", Name = "fields_get")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "global360")]
        public IActionResult GetAssureClaimFieldList()
        {
            string parentname = (string)this.Request.RouteValues["parentname"];
            return new OkObjectResult(this.global360.GetrmAFieldList(this.UserLogin, parentname, this.configKeys, this.connectionStringKeys));
        }

        /// <summary>
        /// GetAssureClaimFieldList.
        /// </summary>
        /// <param name="parentname">parent name.</param>
        /// <returns>Assure Claims Field List.</returns>
        [Route("ContinuationID", Name = "ContinuationID_get")]
        [HttpGet]

        public IActionResult GetContinuationID()
        {
            return new OkObjectResult(this.global360.GetContinuationID(this.UserLogin));
        }

        /// <summary>
        /// UpdateContinuationID.
        /// </summary>
        /// <param name="continuationid">continuationid.</param>
        /// <returns>Continuation ID Updated.</returns>
        [Route("continuationid/{continuationid}", Name = "continuationid_update")]
        [HttpPut]
        public IActionResult UpdateContinuationID(string continuationid)
        {
            return new OkObjectResult(this.global360.UpdateContinuationID(this.UserLogin, continuationid));
        }

        /// <summary>
        /// UpdateContinuationID.
        /// </summary>
        /// <param name="templateid">templateid.</param>
        /// <returns>Get Templates.</returns>
        [Route("360Templates/{templateid}", Name = "SpecificTemplate")]
        [HttpGet]
        public IActionResult GlobalNetTemplates(int templateid)
        {
            return new OkObjectResult(this.global360.GetGlobalNetTemplateList(this.UserLogin, this.configKeys, this.connectionStringKeys, templateid));
        }

        /// <summary>
        /// UpdateContinuationID.
        /// </summary>
        /// <returns>Template List.</returns>
        [Route("360Templates", Name = "TemplateList")]
        [HttpGet]
        public IActionResult GlobalNetTemplates()
        {
            return new OkObjectResult(this.global360.GetGlobalNetTemplateList(this.UserLogin, this.configKeys, this.connectionStringKeys, 0));
        }

        /// <summary>
        /// Get template information for specific template id.
        /// </summary>
        /// <param name="templateid">Assure claims template id.</param>
        /// <returns>Template object.</returns>
        [Route("templates/{templateid}", Name = "template_Delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "global360")]
        public IActionResult DeleteTemplate(int templateid)
        {
            this.global360.DeleteTemplate(this.UserLogin, templateid);
            return new OkObjectResult(true);
        }
    }
}
