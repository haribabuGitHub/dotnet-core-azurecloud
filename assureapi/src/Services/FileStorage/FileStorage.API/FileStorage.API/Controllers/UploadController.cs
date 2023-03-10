// <copyright file="UploadController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.FileStorage;
using Claims.Models;
using Microsoft.AspNetCore.Mvc;

namespace FileStorage.API.Controllers
{
    /// <summary>
    /// UploadController.
    /// </summary>
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly IFileStorage tempFileStorage;
        /// <summary>
        /// Initializes a new instance of the <see cref="UploadController"/> class.
        /// </summary>
        /// <param name="fileStorageProvider">fileStorageProvider.</param>
        public UploadController(IFileStorage fileStorageProvider)
        {
            this.tempFileStorage = fileStorageProvider;
        }
        
        /// <summary>
        /// upload.
        /// </summary>
        /// <param name="file">file to upload.</param>
        /// <returns></returns>
        [Route("upload", Name = "filetoupload")]
        [HttpPost]
        public IActionResult Upload([FromBody] FileToUpload file)
        {
            return Ok(this.tempFileStorage.AddChunk(file));
        }

        /// <summary>
        /// upload Complete.
        /// </summary>
        /// <param name="file">file details.</param>
        /// <returns></returns>
        [Route("uploadComplete", Name = "uploadComplete")]
        [HttpPost]
        public IActionResult UploadComplete([FromBody] FileToUploadComplete filedetails)
        {
            return Ok(this.tempFileStorage.MergeChunks(filedetails));
        }
    }
}
