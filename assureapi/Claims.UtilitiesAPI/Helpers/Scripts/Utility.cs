namespace Claims.UtilitiesAPI.Helpers.Scripts
{
    using Claims.Common;
    using Claims.Models;
    using System.Collections.Generic;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;

    public static class Utility
    {
        internal static NavigationLinks NoNavigationPage(Dictionary<string, string> requestParams, IHttpContextAccessor httpcontextaccessor, IConfiguration configuration, int start, int pageSize = 0)
        {
            PageLinkBuilder paging = new PageLinkBuilder();
            var request = httpcontextaccessor.HttpContext;
            bool isHttps = request.Request.IsHttps;
            var scheme = CommonFunctions.GetServerRequestScheme(configuration, isHttps);
            string baseRequestUrl = string.Concat(scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), request.Request.Path.ToUriComponent());
            string self = requestParams.Count == 0 ? baseRequestUrl : string.Concat(baseRequestUrl, paging.PagingFromQueryString(requestParams, start, pageSize));
            NavigationLinks navigationLinks = new NavigationLinks();
            navigationLinks.First = new First() { Href = string.Empty };
            navigationLinks.Last = new Last() { Href = string.Empty };
            navigationLinks.Next = new Next() { Href = string.Empty };
            navigationLinks.Prev = new Prev() { Href = string.Empty };
            navigationLinks.Self = new Self() { Href = self };
            return navigationLinks;
        }

        internal static NavigationLinks GetNavigationLinks(Dictionary<string, string> requestParams, int start, int pageSize,
                                                           IHttpContextAccessor httpcontextaccessor, int total, IConfiguration configuration, List<HrefLink> hrefs = null)
        {
            var linkBuilder = new PageLinkBuilder(requestParams, start, pageSize, httpcontextaccessor, total, configuration);

            NavigationLinks navigationLinks = new NavigationLinks();
            navigationLinks.First = new First() { Href = linkBuilder.FirstPage };
            navigationLinks.Last = new Last() { Href = linkBuilder.LastPage };
            navigationLinks.Next = new Next() { Href = linkBuilder.NextPage };
            navigationLinks.Prev = new Prev() { Href = linkBuilder.PreviousPage };
            navigationLinks.Self = new Self() { Href = linkBuilder.Self };
            navigationLinks.Item = hrefs;
            return navigationLinks;
        }
    }
}
