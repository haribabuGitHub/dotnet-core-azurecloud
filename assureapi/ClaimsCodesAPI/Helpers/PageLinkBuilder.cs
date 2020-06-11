using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClaimsCodesAPI.Helpers
{
    public class PageLinkBuilder
    {
        public string Self { get; set; }
        public string FirstPage { get; set; }
        public string LastPage { get; set; }
        public string NextPage { get; set; }
        public string PreviousPage { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_linkGenerator"></param>
        /// <param name="routeName"></param>
        /// <param name="requestParams"></param>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <param name="totalRecordCount"></param>
        /// <param name="httpContext"></param>
        public PageLinkBuilder(LinkGenerator _linkGenerator, string routeName, Dictionary<string, string> requestParams, int pageNo, int pageSize,
                                      IHttpContextAccessor httpContext, long totalRecordCount)
        {
            pageNo--;
            // Determine total number of pages
            var pageCount = totalRecordCount > 0
                ? (int)Math.Ceiling(totalRecordCount / (double)pageSize)
                : 0;

            var request = httpContext.HttpContext;

            //string basepath = string.Concat(request.Request.Scheme, "://", request.Request.Host.ToUriComponent());
            //var n = _linkGenerator.GetPathByRouteValues(request, routeName, requestParams);
            //var bylinggen = string.Concat(basepath, n);

            Self = string.Concat(request.Request.Scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), request.Request.Path.ToUriComponent(),
                PagingFromQueryString(requestParams, pageNo));

            FirstPage = string.Concat(request.Request.Scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), request.Request.Path.ToUriComponent(),
                PagingFromQueryString(requestParams, 0));

            LastPage = string.Concat(request.Request.Scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), request.Request.Path.ToUriComponent(),
                PagingFromQueryString(requestParams, pageCount - 1));

            if (pageNo >= 1)
            {
                PreviousPage = string.Concat(request.Request.Scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), request.Request.Path.ToUriComponent(),
                  PagingFromQueryString(requestParams, pageNo - 1));
            }
            if (pageNo < pageCount - 1)
            {
                NextPage = string.Concat(request.Request.Scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), request.Request.Path.ToUriComponent(),
            PagingFromQueryString(requestParams, pageNo + 1));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="requestParams"></param>
        /// <param name="pageNo"></param>
        /// <returns></returns>
        private string PagingFromQueryString(Dictionary<string, string> requestParams, int pageNo)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var obj in requestParams)
            {
                if (obj.Key != "start")
                    sb.Append(obj.Key + "=" + obj.Value + "&");
                else
                    sb.Append(obj.Key + "=" + pageNo + "&");
            }
            return "?" + sb.ToString().TrimEnd('&');

        }

    }
}
