// <copyright file="FilterParams.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Codes.API.Models
{
    /// <summary>
    /// FilterParams.
    /// </summary>
    public class FilterParams
    {
        /// <summary>
        /// Gets or sets ShortCode.
        /// </summary>
        public string ShortCode { get; set; }

        /// <summary>
        /// Gets or sets Desc.
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// Gets or sets ParentDesc.
        /// </summary>
        public string ParentDesc { get; set; }

        /// <summary>
        /// Gets or sets EscapeSequence.
        /// </summary>
        public string EscapeSequence { get; set; }
    }
}
