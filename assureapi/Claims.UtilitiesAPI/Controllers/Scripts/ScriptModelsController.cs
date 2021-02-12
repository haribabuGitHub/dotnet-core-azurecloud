namespace Claims.UtilitiesAPI.Controllers.Scripts
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.UtilitiesAPI.ExtensionMethods.Scripts;
    using Claims.UtilitiesAPI.Models.Scripts;
    using Claims.UtilitiesAPI.Scripts.Interfaces;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;
    using Newtonsoft.Json;

    /// <summary>
    /// Script Model Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class ScriptModelsController : ControllerBase
    {
        /// <summary>
        /// Script Model.
        /// </summary>
        private readonly IScriptModel scriptModel;

        /// <summary>
        /// Config Keys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connectionstring keys.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        /// <summary>
        /// Hosting Env.
        /// </summary>
        private readonly IWebHostEnvironment hostingEnv;

        /// <summary>
        /// The client identifier.
        /// </summary>
        private int? clientId;

        /// <summary>
        /// The user login.
        /// </summary>
        private UserLogin userLogin = null;

        /// <summary>
        /// The user name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// The DSN name.
        /// </summary>
        private string dsnName = string.Empty;
        private string authToken;

        /// <summary>
        /// Gets AuthenticationToken.
        /// </summary>
        protected string AuthenticationToken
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
        /// Gets DSNName.
        /// </summary>
        private string DSNName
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
        /// Gets UserName.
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
        /// Gets the user login.
        /// </summary>
        /// <value>
        /// The user login.
        /// </value>
        private UserLogin UserLogin
        {
            get
            {
                if (object.ReferenceEquals(this.userLogin, null))
                {
                    this.userLogin = this.Request.HttpContext.Items["UserLogin"] as UserLogin ??
                        new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStringKeys);
                }

                return this.userLogin;
            }
        }

        /// <summary>
        /// Gets the client identifier.
        /// </summary>
        /// <value>
        /// The client identifier.
        /// </value>
        private int ClientId
        {
            get
            {
                if (!this.clientId.HasValue)
                {
                    this.clientId = this.configKeys.GetValue<bool>("CloudDeployed") ?
                        (this.Request.Headers.TryGetValue("clientId", out StringValues value) ?
                        Convert.ToInt32(RMCryptography.DecryptString(value)) : default(int)) : default(int);
                }

                return this.clientId.Value;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScriptModelsController"/> class.
        /// ScriptModelController.
        /// </summary>
        /// <param name="scriptModel">scriptModel.</param>
        /// <param name="config">config.</param>
        /// <param name="connectionStringProvider">connectionStringProvider.</param>
        /// <param name="hostingEnv">hostingEnv.</param>
        public ScriptModelsController(IScriptModel scriptModel, IConfiguration config,
            IConnectionStringProvider connectionStringProvider, IWebHostEnvironment hostingEnv)
        {
            this.scriptModel = scriptModel;
            this.configKeys = config;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.hostingEnv = hostingEnv;
        }

        /// <summary>
        /// Get Scripts Model.
        /// </summary>
        /// <returns>Script Model.</returns>
        [Route("", Name = "scriptmodels_view")]
        [HttpGet]
        public async Task<ActionResult<ScriptEditorModelList>> GetScriptModels()
        {
            ScriptEditorModelList list = await this.scriptModel.GetModelKeys(this.UserLogin, this.AuthenticationToken);
            return new OkObjectResult(list);
        }

        /// <summary>
        /// Help Model.
        /// </summary>
        /// <param name="type">type.</param>
        /// <returns>Return Help Model.</returns>
        [Route("{type}/helps", Name = "scriptmodel_help")]
        [HttpGet]
        public IActionResult GetScriptModelHelp(int type)
        {
            ScriptEditorModelHelpDetailList list = this.scriptModel.GetModelHelp(this.UserLogin, this.AuthenticationToken, type);
            return new OkObjectResult(list);
        }

        /// <summary>
        /// Script Model Help List.
        /// </summary>
        /// <returns>Model Help List.</returns>
        [Route("helps", Name = "scriptmodel_helplist")]
        [HttpGet]
        public IActionResult GetScriptModelHelpList()
        {
            ScriptEditorModelHelpList list = this.scriptModel.GetModelHelpList(this.UserLogin, this.AuthenticationToken);
            return new OkObjectResult(list);
        }

        /// <summary>
        /// Get Script Discover.
        /// </summary>
        /// <param name="tableName">tableName.</param>
        /// <returns>Script Discover Model.</returns>
        [Route("discover/{tableName}", Name = "GetScriptDiscover")]
        [HttpGet]
        public IActionResult GetScriptDiscover(string tableName)
        {
            ScriptModelDiscover property = new ScriptModelDiscover();

            property = JsonConvert.DeserializeObject<ScriptModelDiscover>(property.GetProperties(Path.Combine(this.hostingEnv.ContentRootPath, Path.Combine("App_Data", "Riskmaster.DataModel.dll")), tableName));
            ScriptModelDiscoverList scriptModelDiscoverList = new ScriptModelDiscoverList();
            scriptModelDiscoverList.Embedded = new Properties
            {
                Property = property.Properties.Property,
            };
            return new OkObjectResult(scriptModelDiscoverList);
        }

        /// <summary>
        /// Get Script Discover Search.
        /// </summary>
        /// <param name="tableName">tableName.</param>
        /// <returns>Discover Search.</returns>
        [Route("discover/{tableName}/search", Name = "GetTableNameProperty")]
        [HttpGet]
        public async Task<ActionResult<List<PropertyAutoComplete>>> GetScriptDiscoverSearch(string tableName)
        {
            ScriptModelDiscover property = new ScriptModelDiscover();
            ScriptModelDiscoverList scriptModelDiscoverList = new ScriptModelDiscoverList();
            List<PropertyAutoComplete> propertyDict = new List<PropertyAutoComplete>();

            ScriptEditorModel model = await this.scriptModel.GetModelKey(tableName, this.UserLogin, this.AuthenticationToken);

            if (model != null && !string.IsNullOrEmpty(model.Value))
            {
                property = JsonConvert.DeserializeObject<ScriptModelDiscover>(property.GetProperties(Path.Combine(this.hostingEnv.ContentRootPath, Path.Combine("App_Data", "Riskmaster.DataModel.dll")), model.Value));
                scriptModelDiscoverList.Embedded = new Properties
                {
                    Property = property.Properties.Property,
                };

                propertyDict = scriptModelDiscoverList.Embedded.Property.Select((x) =>
                  new PropertyAutoComplete { DisplayText = string.Format("{0} {1}", x.Name, x.Type), Text = x.Name }).ToList();
            }


            return this.Ok(propertyDict);
        }
    }

}