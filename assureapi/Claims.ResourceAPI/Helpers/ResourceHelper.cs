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
                halResources.Total = pageResources.Count;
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
                halResources.CurrentPageNumber = start + 1;
                halResources.Start = start;
                halResources.Count = resourcePerPage.Count;
                halResources.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(request), start, pageSize, httpContextAccessor, halResources.Total, configuration);
            }
            else
            {
                halResources.Total = 0;
                halResources.Embedded.PageResources = new Dictionary<string, object>();
                halResources.CurrentPageNumber = 1;
                halResources.Start = start;
                halResources.Count = 0;
                halResources.Links = this.NoNavigationPage(configuration, httpContextAccessor);
            }

            return halResources;
        }

        /// <summary>
        /// No navigation page.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        /// <returns>object of NavigationLinks model class.</returns>
        internal NavigationLinks NoNavigationPage(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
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
