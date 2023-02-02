// <copyright file="LoggedInUserListController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// LoggedInUserListController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class LoggedInUserListController : NonFdmBaseController
    {
        /// <summary>
        /// The page size.
        /// </summary>
        private const int RecordPerPage = 10;

        private readonly ILoggedInUserListAdaptor loggedInUserListAdaptor;

        /// <summary>Initializes a new instance of the <see cref="LoggedInUserListController"/> class.</summary>
        /// <param name="loggedInUserListAdaptor">The workers comp Trans Mapping.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The Common Service.</param>
        /// <exception cref="ArgumentNullException">Logged In User List.</exception>
        public LoggedInUserListController(
             ILoggedInUserListAdaptor loggedInUserListAdaptor,
             ISharedServices sharedServices,
             ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.loggedInUserListAdaptor = loggedInUserListAdaptor ?? throw new ArgumentNullException(nameof(loggedInUserListAdaptor));
        }

        /// <summary>
        /// Gets the Logged In Users List.
        /// </summary>
        /// <returns> Logged In Users List.</returns>
        [Route("permission")]
        [HttpGet]
        public IActionResult GetPermissionDetails()
        {
            Options options = this.CreateAccessLinks("LoggedInUserList");
            return this.Ok(options);
        }

        /// <summary>
        /// Gets the Logged In Users List.
        /// </summary>
        /// <returns> Logged In Users List.</returns>
        [Route("", Name = "loggedinuserlist_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetLoggedInUsersList()
        {
            LoggedInUser searchUser = new LoggedInUser();
            RequestParmaHelper.ProcessQueryData(this.Request, RecordPerPage, out string format, out int pageSize, out int start);
            LoggedInUserResponseList loggedInUserResponseList = LoggedInUserListHelper.GetLoggedInUsersList(this.UserLogin, this.loggedInUserListAdaptor, searchUser, this.AuthenticationToken, pageSize, start);
            loggedInUserResponseList.Options = this.CreateAccessLinks("LoggedInUserList");
            int recordsPerPage = Conversion.ConvertStrToInteger(loggedInUserResponseList.PageSize).Equals(default) ? pageSize : Conversion.ConvertStrToInteger(loggedInUserResponseList.PageSize);
            start--;
            loggedInUserResponseList.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), start, recordsPerPage, this.HttpContextAccessor, Conversion.ConvertStrToLong(loggedInUserResponseList.TotalRecords), this.UserLogin.Configuration, format);
            return this.Ok(loggedInUserResponseList);
        }

        /// <summary>
        /// Gets the Logged In User for search parameter.
        /// </summary>
        /// <param name="searchedParameters">Search Logged In User.</param>
        /// <returns>Searched Logged in User.</returns>
        [Route("Search", Name = "loggedinuserlist_view1")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult SearchLoggedInUsersList([FromBody] LoggedInUser searchedParameters)
        {
            RequestParmaHelper.ProcessQueryData(this.Request, RecordPerPage, out string format, out int pageSize, out int start);
            LoggedInUserResponseList loggedInUserResponseList = LoggedInUserListHelper.GetLoggedInUsersList(this.UserLogin, this.loggedInUserListAdaptor, searchedParameters, this.AuthenticationToken, pageSize, start);
            loggedInUserResponseList.Options = this.CreateAccessLinks("LoggedInUserList");
            return this.Ok(loggedInUserResponseList);
        }

        /// <summary>
        /// Delete User Session.
        /// </summary>
        /// <param name="sessionID">The sessionID.</param>
        /// <returns>true if deleted.</returns>
        [Route("{sessionID}", Name = "loggedinuserlist_update")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteSession([FromRoute] string sessionID)
        {
            bool success = LoggedInUserListHelper.DeleteSession(this.UserLogin, this.loggedInUserListAdaptor, sessionID);
            return this.Ok(success);
        }

        /// <summary>
        /// Get External Log out details.
        /// </summary>
        /// <returns>true if deleted.</returns>
        [Route("externalLogOut", Name = "loggedinuserlist_view2")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult ExternalLogoutList()
        {
            LoggedInUserResponseList loggedInUserResponseList = LoggedInUserListHelper.ExternalLogoutDetails(this.UserLogin, this.loggedInUserListAdaptor);
            return this.Ok(loggedInUserResponseList);
        }
    }
}
