// <copyright file="ActivityLogController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net.Http;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.ActivityLogs;

    /// <summary>
    ///   ActivityLogController.
    /// </summary>
    [Route("activitylogs")]
    [ApiController]
    public class ActivityLogController : NonFdmBaseController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActivityLogController"/> class.
        /// </summary>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The commonService.</param>
        /// <param name="configuration">configuration.</param>
        public ActivityLogController(ISharedServices sharedServices, ICommonService commonService)
               : base(sharedServices, commonService)
        {
        }

        /// <summary>
        /// Activity parameters.
        /// </summary>
        /// <returns>Activity list.</returns>
        [Route("parameters", Name = "activitylogs_searchparams")]
        [HttpOptions]
        public IActionResult GetActivityLogParametersOptions()
        {
            List<Link> links = new List<Link>();
            Link link = new Link();
            link.Method = HttpMethod.Get.Method;
            link.Rel = "parameters";
            link.Schema = NJsonSchema.JsonSchema.FromType<ActivityLogSearch>();
            link.Href = CommonFunctions.FormatHref(this.Url.Link("activitylogs_searchparams", null), this.Configuration, this.HttpContextAccessor.HttpContext.Request.IsHttps);

            link.Title = "Search";
            links.Add(link);
            return this.Ok(new { links, title = "Activity Log Search Parameters" });
        }

        /// <summary>
        /// Activity parameters.
        /// </summary>
        /// <returns>Activity list.</returns>
        [Route("search", Name = "activitylogs_search")]
        [HttpOptions]
        public IActionResult ActivityLogsSearchOptions()
        {
            List<Link> links = new List<Link>();
            Link link = new Link();
            link.Method = HttpMethod.Get.Method;
            link.Rel = "search";
            link.Schema = NJsonSchema.JsonSchema.FromType<ActivityLogSearch>();
            link.Href = CommonFunctions.FormatHref(this.Url.Link("activitylogs_search", null), this.Configuration, this.HttpContextAccessor.HttpContext.Request.IsHttps);

            link.Title = "Search";
            links.Add(link);
            return this.Ok(new { links, title = "Activity Logs Search" });
        }

        /// <summary>
        /// Get activities.
        /// </summary>
        /// <param name="activityLogSearch">Search parameters.</param>
        /// <returns>Activity list.</returns>
        [Route("parameters", Name = "activitylogs_searchparams")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "RecordId", smsFunctionName: "hippaactivitylog")]
        public IActionResult GetActivityLogParameters()
        {
            ActivityLogSearch activityLogSearch = new ActivityLogSearch();
            XmlDocument doc = new XmlDocument();
            XElement xmlTemplate = ActivityLogHelper.GetSearchMessageTemplate();
            activityLogSearch.FirstTime = "1";
            this.CallCWS("ActivityLogAdaptor.Search", xmlTemplate, out string sCWSReponse, true, false, activityLogSearch);
            TextReader reader = new StringReader(sCWSReponse);
            doc.Load(reader);
            SearchResults searchResult = doc.SelectSingleNode("//SearchResults")?.OuterXml?.DeserializeXML<SearchResults>();
            activityLogSearch.Operations = searchResult?.Operation;
            activityLogSearch.UserLogins = searchResult?.Userlogin;
            activityLogSearch.Accesstypes = searchResult?.Accesstype;
            if (this.Errors?.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return this.Ok(activityLogSearch);
        }

        /// <summary>
        /// Get activities.
        /// </summary>
        /// <param name="activityLogSearch">Search parameters.</param>
        /// <returns>Activity list.</returns>
        [Route("search", Name = "activitylogs_search")]
        [HttpGet]
        public IActionResult ActivityLogsSearch([FromQuery]ActivityLogSearch activityLogSearch)
        {
            XmlDocument doc = new XmlDocument();
            Dictionary<string, string> requestParams = CommonFunctions.GetQueryStrings(this.Request);
            XElement xmlTemplate = ActivityLogHelper.GetSearchMessageTemplate();

            int pageSize = 100;

            if (!string.IsNullOrEmpty(CommonFunctions.GetQueryString(this.Request, "_num")))
            {
                pageSize = Conversion.ConvertObjToInt(CommonFunctions.GetQueryString(this.Request, "_num"), this.ClientId);
            }

            int start = 0;
            if (CommonFunctions.GetQueryString(this.Request, "_start") == string.Empty)
            {
                activityLogSearch.PageNumber = "1";
            }
            else
            {
                start = Conversion.ConvertObjToInt(CommonFunctions.GetQueryString(this.Request, "_start"), this.ClientId);
                activityLogSearch.PageNumber = ((start / pageSize) + 1).ToString();
            }

            this.CallCWS("ActivityLogAdaptor.Search", xmlTemplate, out string sCWSReponse, true, false, activityLogSearch);
            TextReader reader = new StringReader(sCWSReponse);
            doc.Load(reader);
            SearchResults searchResult = doc.SelectSingleNode("//SearchResults")?.OuterXml?.DeserializeXML<SearchResults>();

            ActivityRows activityRows = new ActivityRows()
            {
                Row = searchResult?.Row?.OrderBy(x => x.Name).ToList(),
            };

            ActivityLogResponse activityLog = new ActivityLogResponse()
            {
                Embedded = activityRows,
                Links = CommonFunctions.GetNavigationLinks(requestParams, searchResult != null ? searchResult.Search.PageNumber - 1 : 0, searchResult != null ? searchResult.Search.PageSize : 0, this.HttpContextAccessor, searchResult != null ? searchResult.Search.TotalRows : 0, this.Configuration),
                Operations = searchResult?.Operation,
                UserLogin = searchResult?.Userlogin,
                Accesstype = searchResult?.Accesstype,
            };

            if (this.Errors?.Count > 0)
            {
            throw new RMAppException(this.Errors[0].ErrorDescription);
        }

            return this.Ok(activityLog);
    }
}
}
