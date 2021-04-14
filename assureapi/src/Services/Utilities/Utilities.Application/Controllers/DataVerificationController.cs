namespace Claims.UtilitiesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.UtilitiesAPI.Handlers.AccessHandler;
    using Claims.UtilitiesAPI.Interfaces;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// ImportTool Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class DataVerificationController : ControllerBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataVerificationController"/> class.
        /// </summary>
        /// <param name="connectionStringProvider">Connectionstring provider.</param>
        /// <param name="logger">logger.</param>
        /// <param name="configKeys">IConfiguration config.</param>
        /// <param name="httpContextAccessor">IHttpContextAccessor.</param>
        /// <param name="helper">IDataVerificationHelper.</param>
        public DataVerificationController(
            IConnectionStringProvider connectionStringProvider,
            ILogger<DataVerificationController> logger,
            IConfiguration configKeys,
            IHttpContextAccessor httpContextAccessor,
            IDataVerificationHelper helper)
        {
            this.connectionStrings = connectionStringProvider.GetConnectionStrings();
            this.logger = logger;
            this.configKeys = configKeys;
            this.httpContextAccessor = httpContextAccessor;
            this.isHttps = this.httpContextAccessor.HttpContext.Request.IsHttps;
            this.dataVerificationHelper = helper;
        }

        /// <summary>
        /// IDataVerificationHelper.
        /// </summary>
        private readonly IDataVerificationHelper dataVerificationHelper;

        /// <summary>
        /// The user login.
        /// </summary>
        private UserLogin userLogin;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private ConnectionStrings connectionStrings;

        /// <summary>
        /// Logger.
        /// </summary>
        private ILogger<DataVerificationController> logger;

        /// <summary>
        /// Client id.
        /// </summary>
        private int? clientId;

        /// <summary>
        /// AppSetting Keys.
        /// </summary>
        private IConfiguration configKeys;

        /// <summary>
        /// The username.
        /// </summary>
        private string userName;

        /// <summary>
        /// The dsn name.
        /// </summary>
        private string dsnName;



        /// <summary>
        /// isHttps.
        /// </summary>
        private bool isHttps;

        /// <summary>
        /// IHttpContextAccessor.
        /// </summary>
        private IHttpContextAccessor httpContextAccessor;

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
                    this.userLogin = this.Request.HttpContext.Items["UserLogin"] as UserLogin ?? new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStrings);
                }

                return this.userLogin;
            }
        }

        /// <summary>
        /// Gets clientid.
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
        /// Gets username.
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
        /// Gets dsnname.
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
        /// Get records with errors.
        /// </summary>
        /// <param name="importtype">Import Type.</param>
        /// <returns>List of records.</returns>
        [HttpGet]
        [Route("{importtype}", Name = "Get_ImportToolErroredRecordsList")]
        [ModuleAuthorize(permissionType: "view")]
        public async Task<IActionResult> GetErrorRecordsList(string importtype)
        {
            var records = this.dataVerificationHelper.GetErroredRecordList(this.UserLogin, this.configKeys, this.connectionStrings, importtype);
            return await Task.Run(() => this.Ok(records));
        }

        /// <summary>
        /// Get records with errors.
        /// </summary>
        /// <param name="importtype">Import Type.</param>
        /// <param name="jobid">Job Id.</param>
        /// <returns>List of records.</returns>
        [HttpGet]
        [Route("{importtype}/{jobid}", Name = "Get_ImportToolErroredRecords")]
        [ModuleAuthorize(permissionType: "view")]
        public async Task<IActionResult> GetErroredRecord(string importtype, int jobid)
        {
            var records = this.dataVerificationHelper.GetErroredRecords(this.UserLogin, this.configKeys, this.connectionStrings, importtype, jobid);
            return await Task.Run(() => this.Ok(records));
        }

        /// <summary>
        /// Update record in mongodb.
        /// </summary>
        /// <param name="records">Records to be updated.</param>
        /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
        [HttpPost]
        [Route("", Name = "Update_ImportToolErroredRecords")]
        [ModuleAuthorize(permissionType: "update")]
        public async Task<IActionResult> UpdateRecords([FromBody] List<ImportTool> records)
        {
            return await Task.Run(() => this.Ok(this.dataVerificationHelper.UpdateRecords(this.UserLogin, this.configKeys, this.connectionStrings, records)));
        }

        /// <summary>
        /// Delete records in mongodb.
        /// </summary>
        /// <param name="importtype">Import Type.</param>
        /// <param name="id">record id.</param>
        /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
        [HttpDelete]
        [Route("{importtype}/{id}", Name = "Delete_ImportToolErroredRecords")]
        [ModuleAuthorize(permissionType: "delete")]
        public async Task<IActionResult> DeleteRecord(string importtype, string id)
        {
            return await Task.Run(() => this.Ok(this.dataVerificationHelper.DeleteRecord(this.UserLogin, this.configKeys, this.connectionStrings, importtype, id)));
        }
    }
}
