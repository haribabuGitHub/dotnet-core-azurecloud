namespace OrganisationHierarchyAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Microsoft.AspNetCore.Http;
    
    public class PageLinkBuilder
    {
        public string Self { get; set; }
        public string FirstPage { get; set; }
        public string LastPage { get; set; }
        public string NextPage { get; set; }
        public string PreviousPage { get; set; }
        public string Href { get; set; }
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
        public PageLinkBuilder(Dictionary<string, string> requestParams, int pageNo, int pageSize, IHttpContextAccessor httpContext, long totalRecordCount)
        {
            // Determine total number of pages
            var pageCount = totalRecordCount > 0
                ? (int)Math.Ceiling(totalRecordCount / (double)pageSize)
                : 0;

            var request = httpContext.HttpContext;
            if (pageCount > 1 && requestParams.ContainsKey("start") == false)
            {
                   requestParams.Add("start", "0");
            }

            string baseRequestUrl = string.Concat(request.Request.Scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), request.Request.Path.ToUriComponent());

            Self = requestParams.Count == 0 ? baseRequestUrl : string.Concat(baseRequestUrl, PagingFromQueryString(requestParams, pageNo));

            FirstPage = requestParams.Count == 0 ? baseRequestUrl : string.Concat(baseRequestUrl, PagingFromQueryString(requestParams, 0));

            LastPage = requestParams.Count == 0 ? baseRequestUrl : string.Concat(baseRequestUrl, PagingFromQueryString(requestParams, pageCount - 1));

            if (pageNo >= 1)
            {
                PreviousPage = requestParams.Count == 0 ? baseRequestUrl : string.Concat(baseRequestUrl, PagingFromQueryString(requestParams, pageNo - 1));
            }

            if (pageNo < pageCount - 1)
            {
                NextPage = requestParams.Count == 0 ? baseRequestUrl : string.Concat(baseRequestUrl, PagingFromQueryString(requestParams, pageNo + 1));
            }
        }

        private string PagingFromQueryString(Dictionary<string, string> requestParams, int pageNo)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var obj in requestParams)
            {
                if (obj.Key != "start")
                {
                    sb.Append(obj.Key + "=" + obj.Value + "&");
                }
                else
                {
                    sb.Append(obj.Key + "=" + pageNo + "&");
                }
            }

            return "?" + sb.ToString().TrimEnd('&');
        }
    }
}
