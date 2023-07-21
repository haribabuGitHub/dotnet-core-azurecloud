// <copyright file="PageLinkBuilder.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.Common
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// PageLinkBuilder class.
    /// </summary>
    public class PageLinkBuilder
    {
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
        /// Initializes a new instance of the <see cref="PageLinkBuilder"/> class.
        /// </summary>
        public PageLinkBuilder() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="PageLinkBuilder"/> class.
        /// </summary>
        /// <param name="requestParams">The request parameters.</param>
        /// <param name="pageNo">The page no.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="httpContext">The HTTP context.</param>
        /// <param name="totalRecordCount">The total record count.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="format">The format.</param>
        public PageLinkBuilder(Dictionary<string, string> requestParams, int pageNo, int pageSize, IHttpContextAccessor httpContext, long totalRecordCount, IConfiguration configuration, string format = "")
        {
            // Determine total number of pages
            var pageCount = totalRecordCount > 0
                ? (int)Math.Ceiling(totalRecordCount / (double)pageSize)
                : 0;

            var request = httpContext.HttpContext;
            if (!requestParams.ContainsKey("_start"))
            {
                requestParams.Add("_start", "0");
            }
            bool isHttps = request.Request.IsHttps;
            var scheme = CommonFunctions.GetServerRequestScheme(configuration, isHttps);
            string baseRequestUrl = string.Concat(scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), request.Request.Path.ToUriComponent());

            this.Self = requestParams.Count == 0 ? baseRequestUrl : string.Concat(baseRequestUrl, this.PagingFromQueryString(requestParams, pageNo, pageSize, totalRecordCount, format));

            if (!format.Equals("all", StringComparison.InvariantCultureIgnoreCase))
            {
                if (totalRecordCount > 0)
                {
                    this.FirstPage = string.Concat(baseRequestUrl, PagingFromQueryStringHoFirst(requestParams, 0, pageSize));
                }
                if (totalRecordCount > 0 && (pageNo + 1 != pageCount))
                {
                    this.LastPage = string.Concat(baseRequestUrl, this.PagingFromQueryString(requestParams, pageCount - 1, pageSize, totalRecordCount));
                }
                if (pageNo >= 1)
                {
                    this.PreviousPage = string.Concat(baseRequestUrl, this.PagingFromQueryString(requestParams, pageNo - 1, pageSize, totalRecordCount));
                }

                if (pageNo < pageCount - 1)
                {
                    this.NextPage = string.Concat(baseRequestUrl, this.PagingFromQueryString(requestParams, pageNo + 1, pageSize, totalRecordCount));
                }
            }
        }


        public PageLinkBuilder(Dictionary<string, string> requestParams, IHttpContextAccessor httpContext, IConfiguration configuration)
        {
            var request = httpContext.HttpContext;
            bool isHttps = request.Request.IsHttps;
            var scheme = CommonFunctions.GetServerRequestScheme(configuration, isHttps);
            string baseRequestUrl = string.Concat(scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), request.Request.Path.ToUriComponent());
            this.Self = requestParams.Count == 0 ? baseRequestUrl : string.Concat(baseRequestUrl, PageFromQueryString(requestParams));
            this.FirstPage = requestParams.Count == 0 ? baseRequestUrl : string.Concat(baseRequestUrl, PageFromQueryString(requestParams));
            this.LastPage = requestParams.Count == 0 ? baseRequestUrl : string.Concat(baseRequestUrl, PageFromQueryString(requestParams));

        }

        /// <summary>
        /// Pagings from query string.
        /// </summary>
        /// <param name="requestParams">The request parameters.</param>
        /// <param name="pageNo">The page no.</param>
        /// <returns>the string value.</returns>
        public string PagingFromQueryString(Dictionary<string, string> requestParams, int pageNo, int pageSize, long count = 0, string format = "")
        {
            AddCount(requestParams, count);
            AddNum(requestParams, pageSize, format);

            StringBuilder sb = new StringBuilder();
            foreach (var obj in requestParams)
            {
                if (obj.Key != "_start")
                {
                    sb.Append(obj.Key + "=" + obj.Value + "&");
                }
                else
                {
                    if (!format.Equals("all", StringComparison.InvariantCultureIgnoreCase) && (pageNo * pageSize != 0))
                    {
                        sb.Append(obj.Key + "=" + (pageNo * pageSize == 0 ? 0 : (pageNo * pageSize + 1)) + "&");
                    }
                }
            }

            return "?" + sb.ToString().TrimEnd('&');
        }

        private static void AddNum(Dictionary<string, string> requestParams, int pageSize, string format)
        {
            bool numExist = requestParams.ContainsKey("_num");
            if (!format.Equals("all", StringComparison.InvariantCultureIgnoreCase))
            {
                if (numExist)
                {
                    requestParams["_num"] = pageSize.ToString();
                }
                else
                {
                    requestParams.Add("_num", pageSize.ToString());
                }
            }
        }

        private static void AddCount(Dictionary<string, string> requestParams, long count)
        {
            bool countExist = requestParams.ContainsKey("_count");
            if (countExist)
            {
                requestParams["_count"] = count.ToString();
            }
            else
            {
                requestParams.Add("_count", count.ToString());
            }
        }

        public static string PagingFromQueryStringNoCount(Dictionary<string, string> requestParams, int pageNo, int pageSize)
        {
            bool numExist = requestParams.ContainsKey("_num");
            if (numExist)
            {
                requestParams["_num"] = pageSize.ToString();
            }
            else
            {
                requestParams.Add("_num", pageSize.ToString());
            }
            StringBuilder sb = new StringBuilder();
            foreach (var obj in requestParams)
            {
                if (obj.Key != "_start")
                {
                    sb.Append(obj.Key + "=" + obj.Value + "&");
                }
                else
                {
                    if (pageNo * pageSize != 0)
                    {
                        sb.Append(obj.Key + "=" + ((pageNo * pageSize) == 0 ? 0 : ((pageNo * pageSize) + 1)) + "&");
                    }
                }

            }

            return "?" + sb.ToString().TrimEnd('&');
        }
        public static string PageFromQueryString(Dictionary<string, string> requestParams)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var obj in requestParams)
            {
                if (obj.Key != "_start")
                {
                    sb.Append(obj.Key + "=" + obj.Value + "&");
                }

            }

            return "?" + sb.ToString().TrimEnd('&');
        }

        /// <summary>
        /// Pagings from query string.
        /// </summary>
        /// <param name="requestParams">The request parameters.</param>
        /// <param name="pageNo">The page no.</param>
        /// <returns>the string value.</returns>
        public static string PagingFromQueryStringHoFirst(Dictionary<string, string> requestParams, int pageNo, int pageSize)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var obj in requestParams)
            {
                if (obj.Key != "_start")
                {
                    if (obj.Key != "_start")
                    {
                        sb.Append(obj.Key + "=" + obj.Value + "&");
                    }
                    else
                    {
                        if (pageNo * pageSize != 0)
                        {
                            sb.Append(obj.Key + "=" + ((pageNo * pageSize) + 1) + "&");
                        }
                    }
                }
            }

            return "?" + sb.ToString().TrimEnd('&');
        }

    }
}
