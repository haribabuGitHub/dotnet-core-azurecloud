// <copyright file="ResourceHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Helpers
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Dynamic;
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
        /// Local ResourceType enum.
        /// </summary>
        public enum LocalResourceType
        {
            /// <summary>
            /// The labels.
            /// </summary>
            Lables = 0,

            /// <summary>
            /// The alertmessage.
            /// </summary>
            AlertMessages = 1,

            /// <summary>
            /// The toolbar.
            /// </summary>
            Tooltips = 2,

            /// <summary>
            /// The buttons.
            /// </summary>
            Buttons = 4,

            /// <summary>
            /// The dropdown.
            /// </summary>
            Dropdown = 13,
        }

        /// <summary>
        /// Global ResourceType enum.
        /// </summary>
        public enum GlobalResourceType
        {
            /// <summary>
            /// The inlinemessage.
            /// </summary>
            InlineMessages = 0,

            /// <summary>
            /// The alertmessage.
            /// </summary>
            AlertMessages = 1,

            /// <summary>
            /// The errormessage.
            /// </summary>
            ErrorMessages = 3,

            /// <summary>
            /// The toolbartooltip.
            /// </summary>
            ToolbarTooltip = 4,
        }

        /// <summary>
        /// ResourceType ENUM.
        /// </summary>
        public enum ResType
        {
            /// <summary>
            /// The inlinemessage.
            /// </summary>
            LOCAL = 0,

            /// <summary>
            /// The alertmessage.
            /// </summary>
            GLOBAL = 1,
        }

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
        internal HalResources FormatResourceResonse(dynamic pageResources, int start, int pageSize, HttpRequest request, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            var resource = ((IEnumerable)pageResources).Cast<object>().ToList();
            HalResources halResources = new HalResources();
            if (resource.Count > 0)
            {
                var resourcePerPage = new ExpandoObject() as IDictionary<string, object>;
                halResources.Total = resource.Count;
                var resourceData = ((IEnumerable)pageResources).Cast<object>().Skip(start * pageSize).Take(pageSize).ToList();

                resourceData.ForEach(keyValue =>
                {
                    resourcePerPage.Add(
                         ((KeyValuePair<string, object>)keyValue).Key, new Resource()
                         {
                             Description = ((Resource)((KeyValuePair<string, object>)keyValue).Value).Description,
                             Type = ((Resource)((KeyValuePair<string, object>)keyValue).Value).Type,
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
                halResources.Embedded.PageResources = new Dictionary<string, string>();
                halResources.CurrentPageNumber = 1;
                halResources.Start = start;
                halResources.Count = 0;
                halResources.Links = this.NoNavigationPage(configuration, httpContextAccessor);
            }

            return halResources;
        }

        /// <summary>
        /// Gets the type of the resource.
        /// </summary>
        /// <param name="resourceType">Type of the resource.</param>
        /// <param name="type">The type.</param>
        /// <returns>the string value.</returns>
        internal string GetResourceType(string resourceType, string type)
        {
            string resourceTypeText = string.Empty;

            switch (resourceType.ToUpper())
            {
                case "LOCAL":
                    {
                        switch (type)
                        {
                            case "0":
                                {
                                    return LocalResourceType.Lables.ToString();
                                }

                            case "1":
                                {
                                    return LocalResourceType.AlertMessages.ToString();
                                }

                            case "2":
                                {
                                    return LocalResourceType.Tooltips.ToString();
                                }

                            case "4":
                                {
                                    return LocalResourceType.Buttons.ToString();
                                }

                            case "13":
                                {
                                    return LocalResourceType.Dropdown.ToString();
                                }

                            default:
                                {
                                    return type;
                                }
                        }
                    }

                    break;
                case "GLOBAL":
                    {
                        switch (type)
                        {
                            case "0":
                                {
                                    return GlobalResourceType.InlineMessages.ToString();
                                }
                            case "1":
                                {
                                    return GlobalResourceType.AlertMessages.ToString();
                                }
                            case "3":
                                {
                                    return GlobalResourceType.ErrorMessages.ToString();
                                }
                            case "4":
                                {
                                    return GlobalResourceType.ToolbarTooltip.ToString();
                                }
                            default:
                                {
                                    return type;
                                }
                        }
                    }
            }

            return resourceTypeText;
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
