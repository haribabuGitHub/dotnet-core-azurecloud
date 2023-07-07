// <copyright file="ResourceHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using Claims.Common;
    using Claims.Models;
    using Claims.ResourceAPI.Models;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// ResourceHelper class.
    /// </summary>
    public class ResourceHelper
    {
        /// <summary>
        /// Formats the resonse.
        /// </summary>
        /// <param name="pageResources">The page resources.</param>
        /// <param name="start">The start.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="request">The request.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        /// <returns>the object of HalResources model class.</returns>
        internal HalResources FormatResourceResonse(Dictionary<string, object> pageResources, int start, int pageSize, HttpRequest request, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            HalResources halResources = new HalResources();
            if (pageResources.Count > 0)
            {
                Dictionary<string, object> resourcePerPage = new Dictionary<string, object>();
                int pageResourceCount = pageResources.Count;
                var resourceData = pageResources.Skip(start * pageSize).Take(pageSize).ToList();

                resourceData.ForEach(keyValue =>
                {
                    resourcePerPage.Add(
                         keyValue.Key, new Resource()
                         {
                             Description = ((Resource)keyValue.Value).Description,
                             Type = ((Resource)keyValue.Value).Type,
                         });
                });

                halResources.Embedded.PageResources = resourcePerPage;
                halResources.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(request), start, pageSize, httpContextAccessor, pageResourceCount, configuration);
            }
            else
            {
                halResources.Embedded.PageResources = new Dictionary<string, object>();
                halResources.Links = NoNavigationPage(configuration, httpContextAccessor);
            }

            return halResources;
        }

        /// <summary>
        /// No navigation page.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        /// <returns>object of NavigationLinks model class.</returns>
        internal static NavigationLinks NoNavigationPage(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            NavigationLinks navigationLinks = new NavigationLinks();
            var request = httpContextAccessor.HttpContext;
            bool isHttps = request.Request.IsHttps;
            var scheme = CommonFunctions.GetServerRequestScheme(configuration, isHttps);
            string baseRequestUrl = string.Concat(scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), request.Request.Path.ToUriComponent());
            navigationLinks.Self = new Self() { Href = baseRequestUrl };
            return navigationLinks;
        }
    }
}
