// <copyright file="NavigationLinkHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Search.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Claims.Common;
    using Claims.Models;
    using Ganss.XSS;
    using global::Search.Application.Models;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// NavigationLinkHelper.
    /// </summary>
    public static class NavigationLinkHelper
    {
        /// <summary>
        /// Gets the navigation links.
        /// </summary>
        /// <param name="requestParams">The request parameters.</param>
        /// <param name="start">The start.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="httpcontextaccessor">The httpcontextaccessor.</param>
        /// <param name="total">The total.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="hrefs">The hrefs.</param>
        /// <returns>the object of PageNavigationLinks class.</returns>
        internal static NavigationItems GetNavigationLinks(Dictionary<string, string> requestParams, int start, int pageSize, IHttpContextAccessor httpcontextaccessor, int total, IConfiguration configuration, List<HrefLink> hrefs = null)
        {
            var linkBuilder = new PageLinkBuilder(requestParams, start, pageSize, httpcontextaccessor, total, configuration);

            NavigationItems navigationLinks = new NavigationItems
            {
                First = new First() { Href = linkBuilder.FirstPage },
                Last = new Last() { Href = linkBuilder.LastPage },
                Next = new Next() { Href = linkBuilder.NextPage },
                Prev = new Prev() { Href = linkBuilder.PreviousPage },
                Self = new Self() { Href = linkBuilder.Self },
                Item = hrefs,
            };
            return navigationLinks;
        }

        /// <summary>
        /// Get Query String.
        /// </summary>
        /// <param name="request">request.</param>
        /// <param name="key">key.</param>
        /// <returns>string.</returns>
        internal static string GetQueryString(HttpRequest request, string key)
        {
            HtmlSanitizer objHtmlSanitizer = new HtmlSanitizer();
            var queryStrings = request.Query;
            if (queryStrings == null)
            {
                return string.Empty;
            }

            var match = queryStrings.FirstOrDefault(kv => string.Compare(kv.Key, key, true) == 0);
            if (string.IsNullOrEmpty(match.Value))
            {
                return string.Empty;
            }

            return objHtmlSanitizer.Sanitize(match.Value);
        }

        /// <summary>
        /// Get Query Strings.
        /// </summary>
        /// <param name="request">request.</param>
        /// <param name="includeHtmlFragment">includeHtmlFragment.</param>
        /// <returns>Dictionary.</returns>
        internal static Dictionary<string, string> GetQueryStrings(HttpRequest request, bool includeHtmlFragment = false)
        {
            HtmlSanitizer objHtmlSanitizer = new HtmlSanitizer();
            return request.Query.Keys.ToDictionary(k => k, v => includeHtmlFragment ? request.Query[v].ToString() : objHtmlSanitizer.Sanitize(request.Query[v].ToString()), StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Get only self link with items.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="httpcontextaccessor">httpcontextaccessor.</param>
        /// <param name="hrefs">hrefs.</param>
        /// <param name="configuration">configuration.</param>
        /// <returns>NavigationItems.</returns>
        internal static NavigationItems GetSelfLink(Dictionary<string, string> requestParams, IHttpContextAccessor httpcontextaccessor, List<HrefLink> hrefs, IConfiguration configuration)
        {
            var linkBuilder = new PageLinkBuilder(requestParams, httpcontextaccessor, configuration);
            NavigationItems navigationLinks = new NavigationItems
            {
                Self = new Self() { Href = linkBuilder.Self },
                Item = hrefs,
            };
            return navigationLinks;
        }
    }
}
