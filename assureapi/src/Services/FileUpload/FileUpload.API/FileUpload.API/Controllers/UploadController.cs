// <copyright file="UploadController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.TempFileStorage;
using Claims.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;

namespace FileUpload.API.Controllers
{
    /// <summary>
    /// UploadController.
    /// </summary>
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly ITempFileStorage tempFileStorage;
        /// <summary>
        /// Initializes a new instance of the <see cref="UploadController"/> class.
        /// </summary>
        /// <param name="fileStorageProvider">fileStorageProvider.</param>
        public UploadController(ITempFileStorage tempfileStorageProvider)
        {
            this.tempFileStorage = tempfileStorageProvider;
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
            return Ok(this.tempFileStorage.AddChunk(file));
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
            return Ok(this.tempFileStorage.Add(file));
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
            return Ok(this.tempFileStorage.MergeChunks(filedetails));
        }

        [Route("uploadid/{filename}", Name = "uploadid")]
        [HttpGet]
        public IActionResult GetUploadId(string filename)
        {
            return Ok(Guid.NewGuid() );
        }
    }
}
