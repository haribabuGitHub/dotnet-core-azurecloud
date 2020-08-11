// <copyright file="PageLinkBuilder.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Claims.Common;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// PageLinkBuilder.
    /// </summary>
    public class PageLinkBuilder
    {
        /// <summary>
        /// Gets or sets Self.
        /// </summary>
        public string Self { get; set; }

        /// <summary>
        /// Gets or sets FirstPage.
        /// </summary>
        public string FirstPage { get; set; }

        /// <summary>
        /// Gets or sets LastPage.
        /// </summary>
        public string LastPage { get; set; }

        /// <summary>
        /// Gets or sets NextPage.
        /// </summary>
        public string NextPage { get; set; }

        /// <summary>
        /// Gets or sets PreviousPage.
        /// </summary>
        public string PreviousPage { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="PageLinkBuilder"/> class.
        /// PageLinkBuilder.
        /// </summary>
        public PageLinkBuilder()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PageLinkBuilder"/> class.
        /// PageLinkBuilder.
        /// </summary>
        /// <param name="_linkGenerator">_linkGenerator.</param>
        /// <param name="routeName">routeName.</param>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="pageNo">pageNo.</param>
        /// <param name="pageSize">pageSize.</param>
        /// <param name="totalRecordCount">totalRecordCount.</param>
        /// <param name="httpContext">httpContext.</param>
        /// <param name="configuration">The configuration.</param>
        public PageLinkBuilder(Dictionary<string, string> requestParams, int pageNo, int pageSize, IHttpContextAccessor httpContext, long totalRecordCount, IConfiguration configuration)
        {
            pageNo--;

            // Determine total number of pages
            var pageCount = totalRecordCount > 0
                ? (int)Math.Ceiling(totalRecordCount / (double)pageSize)
                : 0;

            var request = httpContext.HttpContext;
            if (pageCount > 1 && requestParams.ContainsKey("start") == false)
            {
                   requestParams.Add("start", "0");
            }

            var scheme = CommonFunctions.GetServerRequestScheme(configuration);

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

        /// <summary>
        /// Paging From Query String.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="pageNo">pageNo.</param>
        /// <returns>string.</returns>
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
