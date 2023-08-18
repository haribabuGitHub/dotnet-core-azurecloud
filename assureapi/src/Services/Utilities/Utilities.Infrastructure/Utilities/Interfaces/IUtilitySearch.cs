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
        /// <param name="key">The key.</param>
        /// <param name="userLogin">The userLogin identifier.</param>
        /// <returns>Section.</returns>
        public SectionList GetSectionList(string key, UserLogin userLogin);
    }
}