// <copyright file="PageLinkBuilder.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.OrganisationHierarchyAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// PageLinkBuilder class.
    /// </summary>
    public class PageLinkBuilder
    {
        public PageLinkBuilder()
        {

        }

        /// <summary>
        /// Gets or sets the self.
        /// </summary>
        /// <value>
        /// The self.
        /// </value>
        public string Self { get; set; }

        /// <summary>
        /// Gets or sets the first page.
        /// </summary>
        /// <value>
        /// The first page.
        /// </value>
        public string FirstPage { get; set; }

        /// <summary>
        /// Gets or sets the last page.
        /// </summary>
        /// <value>
        /// The last page.
        /// </value>
        public string LastPage { get; set; }

        /// <summary>
        /// Gets or sets the next page.
        /// </summary>
        /// <value>
        /// The next page.
        /// </value>
        public string NextPage { get; set; }

        /// <summary>
        /// Gets or sets the previous page.
        /// </summary>
        /// <value>
        /// The previous page.
        /// </value>
        public string PreviousPage { get; set; }

        /// <summary>
        /// Gets or sets the href.
        /// </summary>
        /// <value>
        /// The href.
        /// </value>
        public string Href { get; set; }


        /// <summary>
        /// Initializes a new instance of the <see cref="PageLinkBuilder"/> class.
        /// </summary>
        /// <param name="requestParams">the requestParams.</param>
        /// <param name="pageNo">the pageNo.</param>
        /// <param name="pageSize">the pageSize.</param>
        /// <param name="httpContext">the httpContext.</param>
        /// <param name="totalRecordCount">the totalRecordCount.</param>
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

            var scheme = request.Request.IsHttps ? "https" : "http";

            string baseRequestUrl = string.Concat(scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), request.Request.Path.ToUriComponent());

            this.Self = requestParams.Count == 0 ? baseRequestUrl : string.Concat(baseRequestUrl, this.PagingFromQueryString(requestParams, pageNo));

            this.FirstPage = requestParams.Count == 0 ? baseRequestUrl : string.Concat(baseRequestUrl, this.PagingFromQueryString(requestParams, 0));

            this.LastPage = requestParams.Count == 0 ? baseRequestUrl : string.Concat(baseRequestUrl, this.PagingFromQueryString(requestParams, pageCount - 1));

            if (pageNo >= 1)
            {
                this.PreviousPage = requestParams.Count == 0 ? baseRequestUrl : string.Concat(baseRequestUrl, this.PagingFromQueryString(requestParams, pageNo - 1));
            }

            if (pageNo < pageCount - 1)
            {
                this.NextPage = requestParams.Count == 0 ? baseRequestUrl : string.Concat(baseRequestUrl, this.PagingFromQueryString(requestParams, pageNo + 1));
            }
        }

        internal string PagingFromQueryString(Dictionary<string, string> requestParams, int pageNo)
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
