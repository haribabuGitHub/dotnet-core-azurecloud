// <copyright file="Global360Controller.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Claims.UtilitiesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using Claims.Common;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Claims.UtilitiesAPI.Global360;
    using Claims.UtilitiesAPI.Models.Global360;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// The Global360Controller.
    /// </summary>
    [Authorize]
    [Route("[controller]")]
    [ApiController]
    public class Global360Controller : ControllerBase
    {
        private readonly bool isHttps = false;
        private readonly LinkGenerator linkGenerator;

        /// <summary>
        /// The httpContextAccessor.
        /// </summary>
        private readonly IHttpContextAccessor httpContextAccessor;
        private IGlobal360 global360;

        /// <summary>
        /// User Name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// Data source Name.
        /// </summary>
        private string dsnName = string.Empty;
        private IConfiguration configKeys;

        private ConnectionStrings connectionStringKeys;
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
        public Global360Controller(IGlobal360 global360, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, LinkGenerator generator, IHttpContextAccessor httpContextAccessor)
        {
            this.global360 = global360;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.linkGenerator = generator;
            this.httpContextAccessor = httpContextAccessor;
            this.isHttps = this.httpContextAccessor.HttpContext.Request.IsHttps;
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
                    this.userLogin = this.Request.HttpContext.Items["UserLogin"] as UserLogin ?? new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStringKeys);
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
                    this.clientId = this.configKeys.GetValue<bool>("CloudDeployed") ? (this.Request.Headers.TryGetValue("clientId", out StringValues value) ? Convert.ToInt32(RMCryptography.DecryptString(value)) : default(int)) : default(int);
                }

                return this.clientId.Value;
            }
        }

        /// <summary>
        /// Create Meeting.
        /// </summary>
        /// <param name="meeting">Input object.</param>
        /// <returns>Meeting object.</returns>
        [Route("meetings", Name = "360meeting_create")]
        [HttpPost]
        public IActionResult CreateMeeting([FromBody] Meeting meeting)
        {
            Global360Helper global360helper = new Global360Helper(this.UserLogin);
            this.global360 = global360helper;
            SysSettings objSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            return new OkObjectResult(this.global360.CreateMeeting(objSettings, meeting.ExternalId, meeting.Href, new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys).GetTableId(meeting.Parentname)));
        }

        /// <summary>
        /// GetMeetingFrom360.
        /// </summary>
        /// <param name="parentname">parentname can be claim or event.</param>
        /// <param name="refernceid">claim number or event number.</param>
        /// <returns>Meeting response from 360.</returns>
        [Route("meetings/{parentname}/{refernceid}", Name = "360meeting_view")]
        [HttpPost]
        public IActionResult GetMeetingFrom360(string parentname, string refernceid)
        {
            Global360Helper global360helper = new Global360Helper(this.UserLogin);
            this.global360 = global360helper;
            LocalCache localCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            SysSettings objSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            return new OkObjectResult(this.global360.GetMeetingFrom360(objSettings, refernceid, localCache.GetTableId(parentname)));
        }

        /// <summary>
        /// GetMeetingFrom360.
        /// </summary>
        /// <param name="parentname">parentname can be claim or event.</param>
        /// <param name="refernceid">claim number or event number.</param>
        /// <returns>Meeting response from 360.</returns>
        [Route("meetings/configuration/{parentname}/{refernceid}", Name = "360templatesteps_view")]
        [HttpPost]
        public IActionResult GetTemplateStepsFromm360(string parentname, string refernceid)
        {
            Global360Helper global360helper = new Global360Helper(this.UserLogin);
            this.global360 = global360helper;
            LocalCache localCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            SysSettings objSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            return new OkObjectResult(this.global360.GetMeetingFrom360(objSettings, refernceid, localCache.GetTableId(parentname)));
        }

        /// <summary>
        /// Get360Templates.
        /// </summary>
        /// <param name="brand">brand.</param>
        /// <returns>template list.</returns>
        [Route("360templates", Name = "360template_view")]
        [HttpPost]
        public IActionResult Get360Templates(Digital360Brand brand)
        {
            string sdummymeetingid = this.configKeys["Digital360dummymeeting"] + Claims.Common.Conversion.ToDbDateTime(Claims.Common.Conversion.GetOverRideDate(this.ClientId, this.configKeys, this.connectionStringKeys));

            Global360Helper global360helper = new Global360Helper(this.UserLogin);
            this.global360 = global360helper;
            SysSettings objSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            return new OkObjectResult(this.global360.Get360Template(objSettings, sdummymeetingid, brand.Href, new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys).GetTableId("CLAIM")));
        }

        /// <summary>
        /// Get360Brand.
        /// </summary>
        /// <returns>Brand List.</returns>
        [Route("360brands", Name = "360brand_view")]
        [HttpGet]
        public IActionResult Get360Brand()
        {
            Global360Helper global360helper = new Global360Helper(this.UserLogin);
            this.global360 = global360helper;
            SysSettings objSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            return new OkObjectResult(this.global360.Get360Brands(objSettings));
        }

        /// <summary>
        /// RequestForEvidence.
        /// </summary>
        /// <param name="templateStepsRequest">templateStepsRequest.</param>
        /// <returns>Request for evidence Template description.</returns>
        [Route("RequestForEvidence", Name = "360RequestForEvidence_submit")]
        [HttpPost]
        public IActionResult SubmitRequestForEvidence(RequestForEvidence templateStepsRequest)
        {
            Global360Helper global360helper = new Global360Helper(this.UserLogin);
            this.global360 = global360helper;
            SysSettings objSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            return new OkObjectResult(this.global360.RequestForEvidence(templateStepsRequest, objSettings));
        }

        /// <summary>
        /// Get List of Templates configured in Assure Claims.
        /// </summary>
        /// <returns>List of Templates.</returns>
        [Route("templates", Name = "templatelist_get")]
        [HttpGet]
        public IActionResult GetTemplateList()
        {
            Global360Helper global360helper = new Global360Helper(this.UserLogin);
            this.global360 = global360helper;
            List<Template> list = this.global360.GetTemplateList();

            foreach (Template template in list)
            {
                List<Link> optionlinks = new List<Link>();
                template.Href = this.GetTemplateLink(template.TemplateId);
            }

            return new OkObjectResult(list);
        }

        /// <summary>
        /// Get template information for specific template id.
        /// </summary>
        /// <param name="templateid">Assure claims template id.</param>
        /// <returns>Template object.</returns>
        [Route("templates/{templateid}", Name = "template_get")]
        [HttpGet]
        public IActionResult GetTemplate(int templateid)
        {
            Global360Helper global360helper = new Global360Helper(this.UserLogin);
            this.global360 = global360helper;
            return new OkObjectResult(this.global360.GetTemplate(templateid));
        }

        /// <summary>
        /// save template information.
        /// </summary>
        /// <param name="template">Assure claims template object.</param>
        /// <returns>Template object.</returns>
        [Route("templates", Name = "template_create")]
        [HttpPost]
        public IActionResult SaveTemplate(Template template)
        {
            Global360Helper global360helper = new Global360Helper(this.UserLogin);
            this.global360 = global360helper;
            this.global360.SaveTemplateConfiguration(template);
            return new OkObjectResult(true);
        }

        /// <summary>
        /// templateconfigurations.
        /// </summary>
        /// <param name="templateid">template id.</param>
        /// <returns>Template configuration.</returns>
        [Route("templateconfigurations/{templateid}", Name = "templateconf_get")]
        [HttpGet]
        public IActionResult GetTemplateconfigurationFrom360(int templateid)
        {
            Global360Helper global360helper = new Global360Helper(this.UserLogin);
            this.global360 = global360helper;
            SysSettings objSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            return new OkObjectResult(this.global360.GetTemplateconfigurationFrom360(templateid, objSettings));
        }

        /// <summary>
        /// GetAssureClaimFieldList.
        /// </summary>
        /// <param name="parentname">parent name.</param>
        /// <returns>Assure Claims Field List.</returns>
        [Route("fields/{parentname}", Name = "fields_get")]
        [HttpGet]
        public IActionResult GetAssureClaimFieldList(string parentname)
        {
            Global360Helper global360helper = new Global360Helper(this.UserLogin);
            this.global360 = global360helper;
            return new OkObjectResult(this.global360.GetrmAFieldList(parentname));
        }

        /// <summary>
        /// save template information.
        /// </summary>
        /// <param name="template">Assure claims template object.</param>
        /// <returns>Template object.</returns>
        [Route("templates", Name = "template_update")]
        [HttpPut]
        public IActionResult UpdateTemplate(Template template)
        {
            Global360Helper global360helper = new Global360Helper(this.UserLogin);
            this.global360 = global360helper;
            this.global360.SaveTemplateMapping(template.Mapping, template.TemplateId);
            return new OkObjectResult(true);
        }

        /// <summary>
        /// Get template information for specific template id.
        /// </summary>
        /// <param name="templateid">Assure claims template id.</param>
        /// <returns>Template object.</returns>
        [Route("templates/{templateid}", Name = "template_Delete")]
        [HttpDelete]
        public IActionResult DeleteTemplate(int templateid)
        {
            Global360Helper global360helper = new Global360Helper(this.UserLogin);
            this.global360 = global360helper;
            this.global360.DeleteTemplate(templateid);
            return new OkObjectResult(true);
        }

        private string GetTemplateLink(int templateid)
        {
            return this.Url.Link("template_get", new { templateid = templateid });
        }
    }
}
