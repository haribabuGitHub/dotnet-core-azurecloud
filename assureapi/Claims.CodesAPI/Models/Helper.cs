// <copyright file="Helper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Claims.Common;
    using Claims.Models;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// Helper.
    /// </summary>
    internal class Helper
    {
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;
        private int clientId = default(int);

        /// <summary>
        /// Initializes a new instance of the <see cref="Helper"/> class.
        /// Helper.
        /// </summary>
        /// <param name="clientId">clientId.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        public Helper(int clientId, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            this.clientId = clientId;
            this.connectionStrings = connectionStrings;
            this.configuration = configuration;
        }

        /// <summary>
        /// Creates the response.
        /// </summary>
        /// <param name="objLookupCodeList">The object lookup code list.</param>
        /// <param name="objdynamic">The objdynamic.</param>
        /// <param name="allCodes">All codes.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="start">The start.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="requestParams">The request parameters.</param>
        /// <param name="httpcontextaccessor">The httpcontextaccessor.</param>
        /// <param name="configuration">The configuration.</param>
        internal static void CreateResponse(LookupCodeList objLookupCodeList, CodeListType objdynamic, string allCodes, int clientId, int start, int pageSize, Dictionary<string, string> requestParams, IHttpContextAccessor httpcontextaccessor, IConfiguration configuration)
        {
            objLookupCodeList.Total = Convert.ToInt32(objdynamic.RecordCount);
            objLookupCodeList.Links = new NavigationLinks();
            objLookupCodeList.Count = objdynamic.Codes.Count;
            objLookupCodeList.Start = start;
            if (objdynamic.Codes.Count > 0)
            {
                objLookupCodeList.Links = GetNavigationLinks(requestParams, start, pageSize, httpcontextaccessor, objLookupCodeList.Total, configuration);
            }
            else
            {
                objLookupCodeList.Links = NoNavigationPage(requestParams, httpcontextaccessor, configuration, start, pageSize);
            }

            objLookupCodeList.Embedded = new CodesList();
            CodesList allCode = new CodesList();
            allCode.Codes = objdynamic.Codes;
            objLookupCodeList.Embedded = allCode;
            if (Conversion.ConvertObjToBool(allCodes, clientId))
            {
                objLookupCodeList.CurrentPageNumber = 1;
            }
            else
            {
                objLookupCodeList.CurrentPageNumber = start + 1;
            }
        }

        /// <summary>
        /// No Record.
        /// </summary>
        /// <param name="objLookupCodeList">objLookupCodeList.</param>
        /// <param name="start">start.</param>
        /// <param name="pageSize">pageSize.</param>
        internal static void NoRecord(LookupCodeList objLookupCodeList, int start, int pageSize)
        {
            objLookupCodeList.Total = 0;
            objLookupCodeList.Start = start;
            objLookupCodeList.Embedded = new CodesList();
            CodesList allCode = new CodesList();
            objLookupCodeList.Embedded = allCode;
        }

        /// <summary>
        /// Get Header Value.
        /// </summary>
        /// <param name="request">request.</param>
        /// <param name="sHeaderName">sHeaderName.</param>
        /// <param name="headerValue">headerValue.</param>
        /// <returns>bool.</returns>
        internal static bool GetHeaderValue(HttpRequest request, string sHeaderName, out string headerValue)
        {
            var keyfound = request.Headers.TryGetValue(sHeaderName, out StringValues headerValues);
            if (keyfound)
            {
                headerValue = headerValues.FirstOrDefault();
            }
            else
            {
                headerValue = string.Empty;
            }

            return keyfound;
        }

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
        internal static NavigationItems GetNavigationLinks(Dictionary<string, string> requestParams, int start, int pageSize,
                                                            IHttpContextAccessor httpcontextaccessor, int total, IConfiguration configuration, List<HrefLink> hrefs = null)
        {
            var linkBuilder = new PageLinkBuilder(requestParams, start, pageSize, httpcontextaccessor, total, configuration);

            NavigationItems navigationLinks = new NavigationItems();
            navigationLinks.First = new First() { Href = linkBuilder.FirstPage };
            navigationLinks.Last = new Last() { Href = linkBuilder.LastPage };
            navigationLinks.Next = new Next() { Href = linkBuilder.NextPage };
            navigationLinks.Prev = new Prev() { Href = linkBuilder.PreviousPage };
            navigationLinks.Self = new Self() { Href = linkBuilder.Self, num = pageSize };
            navigationLinks.Item = hrefs;
            return navigationLinks;
        }

        /// <summary>
        /// GetNavigationLinksLastFirst.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="httpcontextaccessor">httpcontextaccessor.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="hrefs">hrefs.</param>
        /// <returns>NavigationLinks.</returns>
        internal static NavigationLinks GetNavigationLinksLastFirst(Dictionary<string, string> requestParams, IHttpContextAccessor httpcontextaccessor, IConfiguration configuration, List<HrefLink> hrefs = null)
        {
            var linkBuilder = new PageLinkBuilder(requestParams,  httpcontextaccessor, configuration);

            NavigationLinks navigationLinks = new NavigationLinks();
            navigationLinks.First = new First() { Href = linkBuilder.FirstPage };
            navigationLinks.Last = new Last() { Href = linkBuilder.LastPage };
            navigationLinks.Next = new Next() { Href = linkBuilder.NextPage };
            navigationLinks.Prev = new Prev() { Href = linkBuilder.PreviousPage };
            navigationLinks.Self = new Self() { Href = linkBuilder.Self };
            navigationLinks.Item = hrefs;
            return navigationLinks;
        }

        /// <summary>
        /// NoNavigationPage.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="httpcontextaccessor">httpcontextaccessor.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="start">start.</param>
        /// <param name="specificHerf">specificHerf.</param>
        /// <param name="pageSize">pageSize.</param>
        /// <returns>PageNavigationLinks.</returns>
        internal static NavigationItems SpecificNavigationPage(Dictionary<string, string> requestParams, IHttpContextAccessor httpcontextaccessor, IConfiguration configuration, int start, string specificHerf, int pageSize = 0)
        {
            NavigationLinks links = new NavigationLinks();
            links = NoNavigationPage(requestParams,  httpcontextaccessor, configuration, start);
            NavigationItems navigationItems = new NavigationItems()
            {
                First = links.First,
                Last = links.Last,
                Next = links.Next,
                Prev = links.Prev,
                Self = links.Self,
                Item = links.Item,
                Users = new Users()
                {
                    Href = specificHerf,
                },
            };
            return navigationItems;
        }

        internal static NavigationItems NoNavigationPage(Dictionary<string, string> requestParams, IHttpContextAccessor httpcontextaccessor, IConfiguration configuration, int start, int pageSize = 0)
        {
            PageLinkBuilder paging = new PageLinkBuilder();
            var request = httpcontextaccessor.HttpContext;
            bool isHttps = request.Request.IsHttps;
            var scheme = CommonFunctions.GetServerRequestScheme(configuration, isHttps);
            string baseRequestUrl = string.Concat(scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), request.Request.Path.ToUriComponent());
            string self = requestParams.Count == 0 ? baseRequestUrl : string.Concat(baseRequestUrl, paging.PagingFromQueryString(requestParams, start, pageSize));
            NavigationItems navigationLinks = new NavigationItems();
            navigationLinks.First = new First() { Href = string.Empty };
            navigationLinks.Last = new Last() { Href = string.Empty };
            navigationLinks.Next = new Next() { Href = string.Empty };
            navigationLinks.Prev = new Prev() { Href = string.Empty };
            navigationLinks.Self = new Self() { Href = self, num = pageSize };
            return navigationLinks;
        }

        /// <summary>
        /// Format Group Response.
        /// </summary>
        /// <param name="groups">groups.</param>
        /// <returns>GroupsList.</returns>
        internal static GroupsList FormatGroupResponse(List<Group> groups)
        {
            GroupsList groupsList = new GroupsList();
            groupsList.Groups = groups;
            return groupsList;
        }

        /// <summary>
        /// FormatUsersResponse.
        /// </summary>
        /// <param name="users">users.</param>
        /// <param name="httpContext">httpContext.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="itmHref">itmHref.</param>
        /// <param name="isfavorite">isfavorite.</param>
        /// <returns>ListUsers.</returns>
        internal static ListUsers FormatUsersResponse(List<UserList> users, IHttpContextAccessor httpContext, IConfiguration configuration, ref List<HrefLink> itmHref, bool isfavorite = false)
        {
            var request = httpContext.HttpContext;
            bool isHttps = request.Request.IsHttps;
            var scheme = CommonFunctions.GetServerRequestScheme(configuration, isHttps);

            string baseRequestUrl = string.Concat(scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), request.Request.Path.ToUriComponent());
            foreach (var user in users)
            {
                user.Options = new Options() { Links = new List<Link>() };
                if (!isfavorite)
                {
                    user.Options.Links.Add(
                    new Link() { Href = baseRequestUrl + "/" + user.Id, Method = "PATCH", Rel = "Update", Title = "Mark User Favorite Flag" });
                    itmHref.Add(new HrefLink() { Href = baseRequestUrl + "/" + user.Id });
                }
                else
                {
                    user.Options.Links.Add(
                    new Link() { Href = baseRequestUrl, Method = "PATCH", Rel = "Update", Title = "Mark User Favorite Flag" });
                    itmHref.Add(new HrefLink() { Href = baseRequestUrl });
                }
            }

            ListUsers listUsers = new ListUsers();
            listUsers.Users = users;
            return listUsers;
        }
    }
}
