// <copyright file="FileResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>


namespace Claims.Models
{
    /// <summary>
    /// The file response.
    /// </summary>
    public class FileResponse 
    {
        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        /// <value>
        /// The name of the file.
        /// </value>
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets the upload identifier.
        /// </summary>
        /// <value>
        /// The upload identifier.
        /// </value>
        public string UploadId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="FileResponse"/> is success.
        /// </summary>
        /// <value>
        ///   <c>true</c> if success; otherwise, <c>false</c>.
        /// </value>
        public bool Success { get; set; }
    }
}