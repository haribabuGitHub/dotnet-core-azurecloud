using Claims.Common;
using Claims.Model;
using ClaimsCodesAPI.Helpers;
using LookUpAPI.Models;
using Microsoft.AspNetCore.Http;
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
        internal static void CreateResponse(LookupCodeList objLookupCodeList, CodeListType objdynamic, string allCodes, int clientId, int start,
            int pageSize, Dictionary<string, string> requestParams, IHttpContextAccessor httpcontextaccessor)
        {
            objLookupCodeList.Total = Convert.ToInt32(objdynamic.RecordCount);
            objLookupCodeList.Links = new List<PageNavigationLinks>();
            objLookupCodeList.Count = objdynamic.Codes.Count;
            objLookupCodeList.Start = start;
            if (objdynamic.Codes.Count > 0)
            {
                objLookupCodeList.Links.Add(GetNavigationLinks(requestParams, start, pageSize, httpcontextaccessor, objLookupCodeList.Total));
            }
            else
            {
                objLookupCodeList.Links.Add(NoNavigationPage());
            }

            objLookupCodeList.Embedded = new CodesList();
            CodesList allCode = new CodesList();
            allCode.Codes = objdynamic.Codes;
            objLookupCodeList.Embedded = allCode;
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
            objLookupCodeList.Start = start;
            objLookupCodeList.Embedded = new CodesList();
            CodesList allCode = new CodesList();
            objLookupCodeList.Embedded = allCode;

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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="requestParams"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <param name="httpcontextaccessor"></param>
        /// <param name="total"></param>
        /// <returns></returns>
        internal static PageNavigationLinks GetNavigationLinks(Dictionary<string, string> requestParams,
            int start, int pageSize, IHttpContextAccessor httpcontextaccessor, int total)
        {
            var linkBuilder = new PageLinkBuilder(requestParams, start, pageSize, httpcontextaccessor, total);

            PageNavigationLinks navigationLinks = new PageNavigationLinks();
            navigationLinks.First = new First() { Href = linkBuilder.FirstPage };
            navigationLinks.Last = new Last() { Href = linkBuilder.LastPage };
            navigationLinks.Next = new Next() { Href = linkBuilder.NextPage };
            navigationLinks.Prev = new Prev() { Href = linkBuilder.PreviousPage };
            navigationLinks.Self = new Self() { Href = linkBuilder.Self };
            return navigationLinks;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal static PageNavigationLinks NoNavigationPage()
        {
            PageNavigationLinks navigationLinks = new PageNavigationLinks();
            navigationLinks.First = new First() { Href = string.Empty };
            navigationLinks.Last = new Last() { Href = string.Empty };
            navigationLinks.Next = new Next() { Href = string.Empty };
            navigationLinks.Prev = new Prev() { Href = string.Empty };
            navigationLinks.Self = new Self() { Href = string.Empty };
            return navigationLinks;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groups"></param>
        /// <returns></returns>
        internal static GroupsList FormatGroupResponse(List<Group> groups)
        {
            GroupsList groupsList = new GroupsList();
            groupsList.Groups = groups;
            return groupsList;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="users"></param>
        /// <returns></returns>
        internal static ListUsers FormatUsersResponse(List<UserList> users)
        {
            ListUsers listUsers = new ListUsers();
            listUsers.Users = users;
            return listUsers;
        }

    }
}
