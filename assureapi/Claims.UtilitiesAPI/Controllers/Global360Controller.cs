
namespace Claims.UtilitiesAPI.Controllers
{
    using System;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Claims.UtilitiesAPI.Global360;
    using Claims.UtilitiesAPI.Models;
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
        private readonly bool isHttps = false;
        private readonly LinkGenerator linkGenerator;

        /// <summary>
        /// The httpContextAccessor.
        /// </summary>
        private readonly IHttpContextAccessor httpContextAccessor;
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
        /// Create Meeting.
        /// </summary>
        /// <param name="meeting">Input object.</param>
        [Route("meeting", Name = "360meeting_create")]
        [HttpPost]
        public IActionResult CreateMeeting([FromBody] Meeting meeting)
        {
            Global360Helper global360helper = new Global360Helper(this.userLogin);
            this.global360 = global360helper;
            SysSettings objSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            return new OkObjectResult(this.global360.CreateMeeting(objSettings, meeting.ExternalId, meeting.Meetinglink));
        }

        /// <summary>
        /// Get Template lists.
        /// </summary>
        [Route("360templates", Name = "360template_view")]
        [HttpPost]
        public IActionResult Get360Templates(Digital360Brand brand)
        {
            string sdummymeetingid = this.configKeys["Digital360dummymeeting"] + Claims.Common.Conversion.ToDbDateTime(Claims.Common.Conversion.GetOverRideDate(this.ClientId, this.configKeys, this.connectionStringKeys));

            Global360Helper global360helper = new Global360Helper(this.userLogin);
            this.global360 = global360helper;
            SysSettings objSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            return new OkObjectResult(this.global360.Get360Template(objSettings, sdummymeetingid, brand.Href));
        }

        /// <summary>
        /// Get Brand list.
        /// </summary>
        [Route("360brands", Name = "360brand_view")]
        [HttpGet]
        public IActionResult Get360Brand()
        {
            Global360Helper global360helper = new Global360Helper(this.userLogin);
            this.global360 = global360helper;
            SysSettings objSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            return new OkObjectResult(this.global360.Get360Brands(objSettings));
        }

        /// <summary>
        /// Get 360 Template steps.
        /// </summary>
        [Route("360templatessteps", Name = "360templatesteps_view")]
        [HttpPost]
        public IActionResult Get360templatessteps(TemplateStepsRequest templateStepsRequest)
        {
            Global360Helper global360helper = new Global360Helper(this.userLogin);
            this.global360 = global360helper;
            SysSettings objSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            return new OkObjectResult(this.global360.Get360TemplateSteps(templateStepsRequest, objSettings));
        }

        /// <summary>
        /// Get List of Templates configured in Assure Claims.
        /// </summary>
        /// <returns>List of Templates.</returns>
        [Route("templatelist", Name = "templatelist_get")]
        [HttpGet]
        public IActionResult GetTemplateList()
        {
            Global360Helper global360helper = new Global360Helper(this.userLogin);
            this.global360 = global360helper;
            return new OkObjectResult(this.global360.GetTemplateList());
        }

        /// <summary>
        /// Get template information for specific template id.
        /// </summary>
        /// <param name="templateid">Assure claims template id.</param>
        /// <returns>Template object.</returns>
        [Route("template/{templateid}", Name = "template_get")]
        [HttpGet]
        public IActionResult GetTemplate(int templateid)
        {
            Global360Helper global360helper = new Global360Helper(this.userLogin);
            this.global360 = global360helper;
            return new OkObjectResult(this.global360.GetTemplate(templateid));
        }
    }
}
