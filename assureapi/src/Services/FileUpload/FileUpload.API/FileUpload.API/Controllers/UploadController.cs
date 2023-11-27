// <copyright file="UploadController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace FileUpload.API.Controllers
{
    using System;
    using System.IO;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.TempFileStorage;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// UploadController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly IConfiguration configKeys;
        private readonly ConnectionStrings connectionStringKeys;
        private readonly ITempFileStorage tempFileStorage;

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
        public UploadController(ITempFileStorage tempfileStorageProvider, IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            this.tempFileStorage = tempfileStorageProvider;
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
        /// Gets dSNName.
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
                    tempfileConfig = new()
                    {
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
        /// GetFile Complete.
        /// </summary>
        /// <param name="fileName">File Name.</param>
        /// <returns></returns>
        [Route("{fileName}", Name = "GetFile")]
        [HttpGet]
        public HttpResponseMessage GetFile(string fileName)
        {
            HttpResponseMessage response;
            FileDetail fileData = this.tempFileStorage.GetFile(fileName, TempFileConfig);
            if (fileData.FileContent.Length > 0)
            {
                string sFileContent = Convert.ToBase64String(fileData.FileContent.ToArray());
                byte[] filebytes = Convert.FromBase64String(sFileContent);
                response = new(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(filebytes)
                };
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("none")
                {
                    FileName = fileName
                };
            }
            else
            {
                return new HttpResponseMessage(HttpStatusCode.NotFound) { Content = new StringContent("File does not exists") };
            }
            return response;
        }

        /// <summary>
        /// Gets the upload identifier.
        /// </summary>
        /// <param name="filename">The filename.</param>
        /// <returns></returns>
        [Route("uploadid/{filename}", Name = "GetUploadId")]
        [HttpGet]
        public IActionResult GetUploadId(string fileName)
        {
            return Ok(this.tempFileStorage.GetUploadId(fileName));
        }

        /// <summary>
        /// Remove file.
        /// </summary>
        /// <param name="FileName">FileName.</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{uploadId}/files/{fileName}", Name = "RemoveFile")]
        public IActionResult RemoveFile(string uploadId, string fileName)
        {
            return Ok(this.tempFileStorage.RemoveFile(fileName, uploadId, TempFileConfig));
        }

        /// <summary>
        /// upload.
        /// </summary>
        /// <param name="file">file to upload.</param>
        /// <returns></returns>
        [Route("upload", Name = "upload")]
        [HttpPost]
        public IActionResult Upload([FromForm] IFormFile file)
        {
            return Ok(this.tempFileStorage.Add(file, TempFileConfig));
        }

        /// <summary>
        /// upload.
        /// </summary>
        /// <param name="file">file to upload.</param>
        /// <returns></returns>
        [Route("uploadchunk", Name = "uploadchunk")]
        [HttpPost]
        public IActionResult UploadChunk([FromForm] ChunkToUpload file)
        {
            return Ok(this.tempFileStorage.AddChunk(file, TempFileConfig));
        }

        /// <summary>
        /// upload Complete.
        /// </summary>
        /// <param name="file">file details.</param>
        /// <returns></returns>
        [Route("uploadcomplete", Name = "uploadcomplete")]
        [HttpPost]
        public IActionResult UploadComplete([FromBody] UploadComplete filedetails)
        {
            return Ok(this.tempFileStorage.MergeChunks(filedetails, TempFileConfig));
        }

        /// <summary>
        /// upload Complete.
        /// </summary>
        /// <param name="file">file details.</param>
        /// <returns></returns>
        [Route("merge", Name = "merge")]
        [HttpPost]
        public IActionResult MergeChunks([FromBody] MergeComplete filedetails)
        {
            return Ok(this.tempFileStorage.MergeChunks(filedetails.UploadId, filedetails.FileName, TempFileConfig));
        }

        // <summary>
        /// Test route for platform.
        /// </summary>
        /// <returns>Test route for platform testing.</returns>
        [HttpGet]
        [Route("fileUpload")]
        [AllowAnonymous]
        public IActionResult FileUploadTest()
        {
            string success = "Connected With File Upload Services master";
            return new OkObjectResult(success);
        }
    }

    public class MergeComplete
    { 
        public string UploadId { get; set; }
        public string FileName { get; set; }
    }
}