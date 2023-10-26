namespace FileUpload.API.FileUpload.API.Controllers
{
    using System.IO;
    using System;
    using System.Net.Http;
    using System.Net;
    using System.Net.Http.Headers;
    using Claims.FileStorage;
    using Claims.Models;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Primitives;
    using Microsoft.Extensions.Configuration;
    using Claims.Security;

    /// <summary>
    /// FileStorageController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        private readonly IConfiguration configKeys;
        private readonly ConnectionStrings connectionStringKeys;
        /// <summary>
        /// Auth Token.
        /// </summary>
        private string authToken;

        private int? clientId;
        /// <summary>
        /// Data source Name.
        /// </summary>
        private string dsnName = string.Empty;

        private TempFileUploadConfig tempfileConfig = null;
        private UserLogin userLogin = null;
        /// <summary>
        /// User Name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadController"/> class.
        /// </summary>
        /// <param name="fileStorageProvider">fileStorageProvider.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringProvider">connectionStringProvider.</param>
        public FilesController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();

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
        /// Gets clientId.
        /// </summary>
        private int ClientId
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
        /// Gets data source name.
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

        private IFileStorage FileStorage => FileStorageFactory.CreateInstance(this.UserLogin);

        /// <summary>
        /// Gets the TempFileConfig.
        /// </summary>
        /// <value>
        /// The TempFileConfig.
        /// </value>
        private TempFileUploadConfig TempFileConfig
        {
            get
            {
                if (this.tempfileConfig is null)
                {
                    tempfileConfig = new TempFileUploadConfig
                    {
                        TempLocationType = this.configKeys.GetValue<string>("TempFileStorageMode") ?? "FileSystem",
                        ClientId = UserLogin.ClientId,
                        ConnectionString = UserLogin.objRiskmasterDatabase.ConnectionString,
                        UserLocalPath = Path.Combine(this.configKeys.GetValue<string>("BasePath"), "temp", "uploads")
                    };
                }

                return this.tempfileConfig;
            }
        }

        /// <summary>
        /// Gets the userlogin.
        /// </summary>
        /// <value>
        /// The user login.
        /// </value>
        private UserLogin UserLogin
        {
            get
            {
                this.userLogin ??= new UserLogin(this.UserName, this.DsnName, this.ClientId, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);
                return this.userLogin;
            }
        }

        /// <summary>
        /// Gets userName.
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
        /// DeleteFile .
        /// </summary>
        /// <param name="fileName">FileName.</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{fileName}", Name = "DeleteFile")]
        public IActionResult DeleteFile(string fileName)
        {
            string globalPath = UserLogin.objRiskmasterDatabase.GlobalDocPath;
            return Ok(this.FileStorage.RemoveFile(fileName, globalPath));
        }

        /// <summary>
        /// GetFile Complete.
        /// </summary>
        /// <param name="fileName">File Name.</param>
        /// <returns></returns>
        [Route("{fileName}", Name = "FileDeatil")]
        [HttpGet]
        public HttpResponseMessage FileDeatil(string fileName)
        {
            string globalPath = UserLogin.objRiskmasterDatabase.GlobalDocPath;
            FileDetail fileData = this.FileStorage.GetFile(fileName, globalPath, TempFileConfig.ClientId);
            if (fileData.FileContent.Length > 0)
            {
                string sFileContent = Convert.ToBase64String(fileData.FileContent.ToArray());
                byte[] filebytes = Convert.FromBase64String(sFileContent);
                HttpResponseMessage response = new(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(filebytes)
                };
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
                response.Content.Headers.ContentDisposition = new("none")
                {
                    FileName = fileName
                };
                return response;
            }
            else
            {
                return new HttpResponseMessage(HttpStatusCode.NotFound) { Content = new StringContent("File does not exists") };
            }
        }

        /// <summary>
        /// Save Parmanent FileStorgae.
        /// </summary>
        /// <param name="file">file details.</param>
        /// <returns></returns>
        [Route("SaveFile", Name = "SavePermanentFile")]
        [HttpPost]
        public IActionResult SavePermanentFile(Data data)
        {
            string globalPath = UserLogin.objRiskmasterDatabase.GlobalDocPath;
            return Ok(this.FileStorage.AddFile(data.FileName, data.UploadId, TempFileConfig, globalPath));
        }
    }

    public class Data
    { 
        public string FileName { get; set; }

        public string UploadId { get; set; }
    }
}