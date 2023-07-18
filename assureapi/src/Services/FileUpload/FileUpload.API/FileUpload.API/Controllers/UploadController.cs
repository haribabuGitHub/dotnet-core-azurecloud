// <copyright file="UploadController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.TempFileStorage;
using Claims.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;
using Microsoft.Extensions.Configuration;
using Claims.Security;
using Claims.Security.Encryption;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using Microsoft.Extensions.Primitives;

namespace FileUpload.API.Controllers
{
    /// <summary>
    /// UploadController.
    /// </summary>
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly ITempFileStorage tempFileStorage;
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
        public UploadController(ITempFileStorage tempfileStorageProvider, IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            this.tempFileStorage = tempfileStorageProvider;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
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

        [Route("uploadid/{filename}", Name = "uploadid")]
        [HttpGet]
        public IActionResult GetUploadId(string filename)
        {
            return Ok(this.tempFileStorage.GetUploadId(filename, TempFileConfig));
        }

        /// <summary>
        /// GetFile Complete.
        /// </summary>
        /// <param name="FileName">File Name.</param>
        /// <returns></returns>
        [Route("GetFile", Name = "GetFile")]
        [HttpGet]
        public HttpResponseMessage GetFile(string FileName)
        {
            HttpResponseMessage response;
            FileDetail fileData = this.tempFileStorage.GetFile(FileName, TempFileConfig);
            if (fileData.FileContent.Length>0)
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
        /// Remove file.
        /// </summary>
        /// <param name="FileName">FileName.</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("remove", Name = "RemoveFile")]
        public IActionResult RemoveFile(string FileName)
        {
            return Ok(this.tempFileStorage.RemoveFile(FileName, TempFileConfig));
        }
       
    }
}
