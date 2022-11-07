using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ClaimsAPI.Models;
using Microsoft.Extensions.Configuration;
using Claims.Common;
using System.Text;
using Microsoft.Extensions.Primitives;
using Claims.Security.Encryption;
using System.Net.Http;
using System.Net;
using Claims.Models;
using Claims.Db;
using Microsoft.AspNetCore.Authorization;

namespace ClaimsAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class AuthenticationController : ControllerBase
    {
        private IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;
        private int? clientId;
        private string userName = string.Empty;
        private string dsnName = string.Empty;
        private AuthenticationHelper helper { get => new AuthenticationHelper(this.ClientId, this.configuration, this.connectionStrings); }
        private string SecurityConnectionString
        {
            get => this.connectionStrings.RMXSecurity;
        }

        private string ViewConnectionString
        {
            get => this.connectionStrings.ViewDataSource;
        }

        private string SessionConnectionString
        {
            get
            {
                return this.connectionStrings.SessionDataSource;
            }
        }

        private int ClientId
        {
            get
            {
                if (!this.clientId.HasValue)
                {
                    this.clientId = this.configuration.GetValue<bool>("CloudDeployed") ? (this.Request.Headers.TryGetValue("clientId", out StringValues value) ? Convert.ToInt32(RMCryptography.DecryptString(value)) : default(int)) : default(int);
                }

                return this.clientId.Value;
            }
        }
        /// <summary>
        /// Gets username.
        /// </summary>
        private string UserName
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
        /// Gets dsnname.
        /// </summary>
        private string DsnName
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
        public AuthenticationController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            this.configuration = configuration;
            this.connectionStrings = connectionStringProvider.GetConnectionStrings();
        }

        [HttpGet]
        [Route("", Name = "GetAuthentication")]
        [AllowAnonymous]
        public IActionResult Get()
        {
            Authentication authentication = new Authentication();
            helper.IsSSOEnabled(authentication);

            if (this.configuration.GetValue<bool>("UseCaptcha"))
            {
                authentication.CaptchaText = "true";
                authentication.CaptchaInformation = AuthenticationHelper.GetCaptchaInformation();
            }

            authentication.Links = new Dictionary<string, LinkObject>();

            return new OkObjectResult(authentication);
        }

        [Route("captcha", Name = "GetCaptcha")]
        [HttpGet]
        public IActionResult GetCaptcha()
        {
            Captcha captchaObj = default(Captcha);
            if (this.configuration.GetValue<bool>("UseCaptcha"))
            {
                captchaObj = AuthenticationHelper.GetCaptchaInformation();
            }

            return new OkObjectResult(captchaObj);
        }

        /// <summary>
        /// Gets the authentication.
        /// </summary>
        /// <returns>The authentication</returns>
        [Route("", Name = "Authenticate")]
        [HttpPost]
        public IActionResult Authenticate(Authentication authentication)
        {

            authentication.ClientId = this.ClientId;
            //if (!object.ReferenceEquals(authentication.CaptchaInformation, null))
            //{
            //    authentication.CaptchaInformation.CaptchaImg = null;
            //}

            //if (string.IsNullOrEmpty(authentication.Password))
            //{
            //    helper.GetPasswordAndGUID(authentication, this.Request);
            //}

            //helper.Authenticate(authentication, this.configuration.GetValue<bool>("UseCaptcha"));

            //if (authentication.IsAuthenticated)
            {
                helper.GetUserId(authentication);
                helper.GetUserFullName(authentication);
                //helper.CheckIsPasswordReset(authentication);
                authentication.Links = new Dictionary<string, LinkObject>();
                authentication.Links.Add("self", new LinkObject(Url.Link("GetAuthentication", null)));
                authentication.Links.Add("datasources", new LinkObject(Url.Link("GetDataSourceList", new { authenticationId = authentication.AuthenticationId, IsSSOEnable = authentication.IsSAMLSSOEnabled })));


                //List<Link> links = new List<Link>();
                //Link link = new Link();
                //link.Method = HttpMethod.Post.Method;
                //link.Href = Url.Link("CreateToken", new { authenticationId = authentication.AuthenticationId, IsSSOEnable = authentication.IsSAMLSSOEnabled }).Replace(this.Request.RequestUri.AbsoluteUri.Replace(this.Request.RequestUri.AbsolutePath, string.Empty), string.Empty);
                //link.Rel = "Create Token";
                //links.Add(link);

                //authentication._options = new HalOptions(links);
                helper.EncryptAuthentication(authentication);
                this.Response.Headers.Add("Authorization", "basic " + Convert.ToBase64String(ASCIIEncoding.ASCII.GetBytes(string.Format("{0}:{1}", authentication.UserName, authentication.Password))));
                this.Response.Headers.Add("Access-Control-Expose-Headers", "Authorization");
                authentication.Password = string.Empty;
                authentication.UserName = string.Empty;
                return new OkObjectResult(authentication);
            }
            //else
            //{
            //    string message = string.Empty;
            //    if ((!string.IsNullOrEmpty(authentication.AuthenticationError.Message)) && (Convert.ToInt64(authentication.AuthenticationError.Message.Split('|')[0]) == (int)Constants.ACCOUNT_STATUS.Locked))
            //    {
            //        message = authentication.AuthenticationError.Message.Split('|')[1];
            //    }
            //    else
            //    {
            //        message = "Incorrect Username and Password.";
            //    }

            //    return new UnauthorizedObjectResult(message);
            //}
        }

        /// <summary>
        /// Gets the authentication.
        /// </summary>
        /// <returns>The authentication</returns>
        [Route("{authenticationId}/DataSources", Name = "GetDataSourceList")]
        [HttpGet]
        public IActionResult GetDataSources(int authenticationId)
        {
            Authentication authentication = default;
            string userName = string.Empty;
            string password = string.Empty;
            authentication = new Authentication();
            authentication.IsSAMLSSOEnabled = this.Request.Query.TryGetValue("IsSSOEnable", out StringValues IsSSOEnable) ? Convert.ToBoolean(IsSSOEnable.ToString()) : false;
            //helper.GetPasswordAndGUID(authentication, this.Request);//deb
            authentication.ClientId = this.ClientId;
            authentication.AuthenticationId = authenticationId;
            authentication.UserName = this.UserName;
            DataSourcesList dataSources = new DataSourcesList();
            dataSources.DataSources = helper.GetDataSourceList(authentication);
            dataSources.DataSources.ForEach(
                dataSource =>
                {
                    dataSource.Links = new Dictionary<string, LinkObject>();
                    dataSource.Links.Add("views", new LinkObject(Url.Link("GetUserViewList",
                        new
                        {
                            authenticationId,
                            dataSourceId = dataSource.DataSourceId,
                            IsSSOEnable = authentication.IsSAMLSSOEnabled
                        })));
                });

            dataSources.Links = new Dictionary<string, LinkObject>();
            dataSources.Links.Add("self", new LinkObject(Url.Link("GetDataSourceList", new { authenticationId, IsSSOEnable = authentication.IsSAMLSSOEnabled })));
            return new OkObjectResult(dataSources);
        }

        /// <summary>
        /// Gets the view list.
        /// </summary>
        /// <returns>View list</returns>
        [Route("{authenticationId}/DataSources/{dataSourceId}/Views", Name = "GetUserViewList")]
        [HttpGet]
        public IActionResult GetViewList(int authenticationId, int dataSourceId)
        {
            string userName = string.Empty;
            string password = string.Empty;
            Authentication authentication = new Authentication();
            authentication.IsSAMLSSOEnabled = this.Request.Query.TryGetValue("IsSSOEnable", out StringValues IsSSOEnable) ? Convert.ToBoolean(IsSSOEnable.ToString()) : false;
            //helper.GetPasswordAndGUID(authentication, this.Request);//deb
            authentication.ClientId = this.ClientId;
            authentication.AuthenticationId = authenticationId;
            authentication.DsnId = dataSourceId;
            authentication.DsnName = this.DsnName;
            authentication.UserName = this.UserName;
            ViewList views = new ViewList
            {
                Views = helper.GetUserViews(authentication)
            };

            if (views.Views.Count.Equals(default))
            {
                views.Views.Add(new View());
            }

            views.Views.ForEach(
                view =>
                {
                    view.Links = new Dictionary<string, LinkObject>();
                    view.Links.Add("zones", new LinkObject(Url.Link("GetUserZones", new { authenticationId, dataSourceId, view.ViewId, IsSSOEnable = authentication.IsSAMLSSOEnabled })));
                }
                );

            views.Links = new Dictionary<string, LinkObject>();
            views.Links.Add("self", new LinkObject(Url.Link("GetUserViewList", new { authenticationId, dataSourceId, IsSSOEnable = authentication.IsSAMLSSOEnabled })));
            return new OkObjectResult(views);
        }
        [Route("{authenticationId}/DataSources/{dataSourceId}/Views/{viewId}/Zones", Name = "GetUserZones")]
        [HttpGet]
        public IActionResult GetZones(int authenticationId, int dataSourceId, int viewId)
        {
            string userName = string.Empty;
            string password = string.Empty;
            Authentication authentication = new Authentication();
            authentication.IsSAMLSSOEnabled = this.Request.Query.TryGetValue("IsSSOEnable", out StringValues IsSSOEnable) ? Convert.ToBoolean(IsSSOEnable.ToString()) : false;
            //helper.GetPasswordAndGUID(authentication,this.Request);//deb
            authentication.ClientId = this.ClientId;
            authentication.AuthenticationId = authenticationId;
            authentication.DsnId = dataSourceId;
            authentication.ViewId = viewId;
            authentication.DsnName = this.DsnName;
            authentication.UserName = this.UserName;
            authentication.IsAuthenticated = true;
            ZoneList zones = new ZoneList();
            zones.Zones = helper.GetZones(authentication);
            zones.Links = new Dictionary<string, LinkObject>();
            zones.Links.Add("self", new LinkObject(Url.Link("GetUserZones", new { authenticationId = authenticationId, dataSourceId = dataSourceId, viewId = viewId, IsSSOEnable = authentication.IsSAMLSSOEnabled })));
            return Ok(zones);

        }
        [Route("{authenticationId}/Token", Name = "CreateToken")]
        [HttpPost]
        public IActionResult CreateToken(int authenticationId, Authentication authentication)
        {
            string rsaKeyConnection = this.configuration.GetValue<bool>("CloudDeployed") ? this.configuration.GetValue<string>("rmATenantSecurity") : this.SecurityConnectionString;
            helper.GetPasswordAndGUID(authentication, this.Request);
            authentication.ClientId = 0;
            authentication.AuthenticationId = authenticationId;
            AuthenticationHelper.GetHeaderValue(this.Request, "ViewId", out string viewId);
            authentication.ViewId = Conversion.CastToType<int>(viewId, out bool isSuccess);
            return new OkObjectResult(helper.CreateUserToken(authentication));
        }

        [Route("{authenticationId}/Token", Name = "LoadToken")]
        [HttpGet]
        public IActionResult LoadToken()
        {
            string rsaKeyConnection = this.configuration.GetValue<bool>("CloudDeployed") ? this.configuration.GetValue<string>("rmATenantSecurity") : this.SecurityConnectionString;
            AuthenticationHelper.GetHeaderValue(this.Request, "Authorization", out string token);
            helper.LoadUserFromToken(token);
            return new OkObjectResult("User Loaded");
        }

        /// <summary>
        /// Test route for platform.
        /// </summary>
        /// <returns>test route For plaform.</returns>
        [HttpGet]
        [Route("identitytest")]
        [AllowAnonymous]
        public IActionResult IdentityTest()
        {
            string success = "Connected With Identity Services master";
            return new OkObjectResult(success);
        }
    }
}