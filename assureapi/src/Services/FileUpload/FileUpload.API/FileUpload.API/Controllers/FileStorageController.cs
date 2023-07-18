using Claims.FileStorage;
using Claims.Models;
using Claims.Security.Encryption;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using System.IO;
using System;
using Microsoft.Extensions.Configuration;
using Claims.Security;
using System.Net.Http;
using System.Net;
using System.Net.Http.Headers;

namespace FileUpload.API.FileUpload.API.Controllers
{
    /// <summary>
    /// FileStorageController.
    /// </summary>
    [ApiController]
    public class FileStorageController : ControllerBase
    {
        private  IFileStorage fileStorage;
        private readonly ConnectionStrings connectionStringKeys;
        private readonly IConfiguration configKeys;
        /// <summary>
        /// User Name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// Auth Token.
        /// </summary>
        private string authToken;

        /// <summary>
        /// Data source Name.
        /// </summary>
        private string dsnName = string.Empty;
        private int? clientId;
        private UserLogin userLogin = null;
        private TempFileUploadConfig tempfileConfig = null;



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
        /// Gets dSNName.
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
        /// Gets the userlogin.
        /// </summary>
        /// <value>
        /// The user login.
        /// </value>
        private UserLogin UserLogin
        {
            get
            {
                if (this.userLogin is null)
                {
                    this.userLogin = new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);
                    this.fileStorage = FileStorageFactory.CreateInstance(userLogin);

                }

                return this.userLogin;
            }
        }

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
                    tempfileConfig = new TempFileUploadConfig();
                    tempfileConfig.ClientId = UserLogin.ClientId;
                    tempfileConfig.ConnectionString = UserLogin.objRiskmasterDatabase.ConnectionString;
                    tempfileConfig.UserLocalPath = Path.Combine(this.configKeys.GetValue<string>("BasePath"), "temp", "uploads");
                }

                return this.tempfileConfig;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadController"/> class.
        /// </summary>
        /// <param name="fileStorageProvider">fileStorageProvider.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringProvider">connectionStringProvider.</param>
        public FileStorageController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
           
        }

        /// <summary>
        /// Save Parmanent FileStorgae.
        /// </summary>
        /// <param name="file">file details.</param>
        /// <returns></returns>
        [Route("SaveFile", Name = "SavePermanentFile")]
        [HttpPost]
        public IActionResult SavePermanentFile(string FileName)
        {
            string globalPath= UserLogin.objRiskmasterDatabase.GlobalDocPath;
            return Ok(this.fileStorage.AddFile(FileName, TempFileConfig, globalPath));
        }

        /// <summary>
        /// GetFile Complete.
        /// </summary>
        /// <param name="FileName">File Name.</param>
        /// <returns></returns>
        [Route("FileDeatil", Name = "FileDeatil")]
        [HttpGet]
        public HttpResponseMessage FileDeatil(string FileName)
        {
            string globalPath = UserLogin.objRiskmasterDatabase.GlobalDocPath;
            HttpResponseMessage response;
            FileDetail fileData = this.fileStorage.GetFile(FileName, globalPath, TempFileConfig.ClientId);
            if (fileData.FileContent.Length > 0)
            {
                string sFileContent = Convert.ToBase64String(fileData.FileContent.ToArray());
                byte[] filebytes = Convert.FromBase64String(sFileContent);
                response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new ByteArrayContent(filebytes);
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
                response.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("none");
                response.Content.Headers.ContentDisposition.FileName = FileName;
            }
            else
            {
                return new HttpResponseMessage(HttpStatusCode.NotFound) { Content = new StringContent("File does not exists") };
            }
            return response;

        }

        /// <summary>
        /// DeleteFile .
        /// </summary>
        /// <param name="FileName">FileName.</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("DeleteFile", Name = "DeleteFile")]
        public IActionResult DeleteFile(string FileName)
        {
            string globalPath = UserLogin.objRiskmasterDatabase.GlobalDocPath;
            return Ok(this.fileStorage.RemoveFile(FileName, globalPath));
        }
    }
}
