// <copyright file="IUtilitySearch.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API
{
    using Claims.Security;
    using Microsoft.AspNetCore.Hosting;
    using Utilities.Application.Models;

    /// <summary>
    /// IUtility Search.
    /// </summary>
    public interface IUtilitySearch
    {
        /// <summary>
        /// Gets the section list.
        /// </summary>
        /// <param name="hosting">The hosting.</param>
        /// <param name="viewDataSource">The viewDataSource.</param>
        /// <param name="key">The key.</param>
        /// <param name="pageId">The page identifier.</param>
        /// <param name="userLogin">The userLogin identifier.</param>
        /// <returns>Section.</returns>
        public SectionList GetSectionList(IWebHostEnvironment hosting, string viewDataSource, string key, int pageId, UserLogin userLogin);
    }
}