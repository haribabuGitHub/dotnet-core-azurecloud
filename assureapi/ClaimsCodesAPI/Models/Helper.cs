using Claims.Common;
using Claims.Model;
using ClaimsCodesAPI.Helpers;
using LookUpAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ClaimsCodesAPI.Models
{
    internal class Helper
    {
        private int clientId = default(int);
        private readonly ConnectionStrings connectionStrings;
        private readonly IConfiguration configuration;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="configuration"></param>
        /// <param name="connectionStrings"></param>
        public Helper(int clientId, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            this.clientId = clientId;
            this.connectionStrings = connectionStrings;
            this.configuration = configuration;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="objLookupCodeList"></param>
        /// <param name="objdynamic"></param>
        /// <param name="allCodes"></param>
        /// <param name="clientId"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <param name="requestParams"></param>
        /// <param name="generator"></param>
        /// <param name="httpcontextaccessor"></param>
        /// <param name="routeName"></param>
        internal static void CreateResponse(LookupCodeList objLookupCodeList, CodeListType objdynamic,  string allCodes, int clientId, int start,
            int pageSize, Dictionary<string, string> requestParams, LinkGenerator generator, IHttpContextAccessor httpcontextaccessor, string routeName)
        {
            objLookupCodeList.Total = Convert.ToInt32(objdynamic.RecordCount);
            objLookupCodeList._links = new List<PageNavigationLinks>();
            objLookupCodeList.Count = objdynamic.Codes.Count;
            objLookupCodeList.start = start;
            if (objdynamic.Codes.Count > 0)
            {
                var linkBuilder = new PageLinkBuilder(generator, routeName, requestParams, start, pageSize, httpcontextaccessor, objLookupCodeList.Total);

                PageNavigationLinks navigationLinks = new PageNavigationLinks();
                navigationLinks.first = new First() { href = linkBuilder.FirstPage };
                navigationLinks.last = new Last() { href = linkBuilder.LastPage };
                navigationLinks.next = new Next() { href = linkBuilder.NextPage };
                navigationLinks.prev = new Prev() { href = linkBuilder.PreviousPage };
                navigationLinks.self = new Self() { href = linkBuilder.Self };
                objLookupCodeList._links.Add(navigationLinks);
            }
            else
            {
                PageNavigationLinks navigationLinks = new PageNavigationLinks();
                navigationLinks.first = new First() { href = string.Empty };
                navigationLinks.last = new Last() { href = string.Empty };
                navigationLinks.next = new Next() { href = string.Empty };
                navigationLinks.prev = new Prev() { href = string.Empty };
                navigationLinks.self = new Self() { href = string.Empty };
                objLookupCodeList._links.Add(navigationLinks);
            }

            objLookupCodeList._embedded = new CodesList();
            CodesList allCode = new CodesList();
            allCode.Codes = objdynamic.Codes;
            objLookupCodeList._embedded = allCode;
            if (Conversion.ConvertObjToBool(allCodes, clientId))
            {
                objLookupCodeList.CurrentPageNumber = 1;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="objLookupCodeList"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        internal static void NoRecord(LookupCodeList objLookupCodeList, int start, int pageSize)
        {
            objLookupCodeList.Total = 0;
            objLookupCodeList.start = start;
            objLookupCodeList._embedded = new CodesList();
            CodesList allCode = new CodesList();
            objLookupCodeList._embedded = allCode;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="sHeaderName"></param>
        /// <param name="headerValue"></param>
        /// <returns></returns>
        internal static bool GetHeaderValue(HttpRequest request, string sHeaderName, out string headerValue)
        {
            var keyfound = request.Headers.TryGetValue(sHeaderName, out StringValues headerValues);
            if (keyfound) headerValue = headerValues.FirstOrDefault(); else headerValue = string.Empty;
            return keyfound;
        }

    }
}
