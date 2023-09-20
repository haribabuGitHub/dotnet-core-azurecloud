// <copyright file="AutoMailMergeController.cs" company="DXC">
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
    using Utilities.Application.Models.AutoMailMerge;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// AutoMailMergeController controller.
    /// </summary>
    /// <seealso cref="Utilities.API.Controllers.NonFdmBaseController" />
    [Route("automailmerge")]
    [ApiController]
    public class AutoMailMergeController : NonFdmBaseController
    {
        /// <summary>
        /// The IAutoMailMergeAdaptor adaptor.
        /// </summary>
        private readonly IAutoMailMergeAdaptor autoMailMergeAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoMailMergeController"/> class.
        /// </summary>
        /// <param name="autoMailMergeAdaptor">The adaptor.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The commonService.</param>
        public AutoMailMergeController(IAutoMailMergeAdaptor autoMailMergeAdaptor, ISharedServices sharedServices, ICommonService commonService)
               : base(sharedServices, commonService)
        {
            this.autoMailMergeAdaptor = autoMailMergeAdaptor ?? throw new ArgumentNullException(nameof(autoMailMergeAdaptor));
        }

        /// <summary>
        /// Get details for auto mail merge steps.
        /// </summary>
        /// <param name="autoMailMergeId">The id.</param>
        /// <returns>List of AutoMail merge steps.</returns>
        [Route("{autoMailMergeId}", Name = "automailmerge_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetAutoMailMergeWizardSteps([FromRoute] string autoMailMergeId)
        {
            AutoMailMergeSetup autoMailMergeWizard = AutoMailMergeHelper.GetMailMergeSteps(this.Request, this.UserLogin, this.autoMailMergeAdaptor, autoMailMergeId, this.AuthenticationToken, this.HostEnvironment);
            return this.Ok(autoMailMergeWizard);
        }

        /// <summary>Gets the auto mail merge list.</summary>
        /// <returns>Mail merge list.</returns>
        [Route("", Name = "automailmergelist_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetAutoMailMergeList()
        {
            int recordPerPage = RequestParmaHelper.GetPageSize(this.UserLogin, this.Configuration, this.ConnectionStrings);
            RequestParmaHelper.ProcessQueryData(this.Request, recordPerPage, out string format, out int pageSize, out int start);
            string viewType = CommonFunctions.GetQueryString(this.Request, "view") != string.Empty ? CommonFunctions.GetQueryString(this.Request, "view") : string.Empty;
            AutoMailMergeListResponse autoMailMergeList = AutoMailMergeHelper.GetAutoMailMergeList(this.UserLogin, this.autoMailMergeAdaptor, pageSize, start, viewType);
            autoMailMergeList.Options = this.CreateAccessLinks("automailmerge");
            if (autoMailMergeList.Listrow != null)
            {
                start--;
                autoMailMergeList.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), start, autoMailMergeList.Listrow.PageSize, this.HttpContextAccessor, autoMailMergeList.Listrow.TotalRecords, this.Configuration, format);
            }

            return this.Ok(autoMailMergeList);
        }

        /// <summary>Deletes the autom mail merge.</summary>
        /// <param name="autoMailMergeId">The auto mail merge identifier.</param>
        /// <returns>return status.</returns>
        [Route("{autoMailMergeId}", Name = "automailmerge_view")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult DeleteAutoMailMerge([FromRoute] string autoMailMergeId)
        {
            bool returnStatus = AutoMailMergeHelper.DeleteMailMerge(this.UserLogin, this.autoMailMergeAdaptor, autoMailMergeId);
            return this.Ok(returnStatus);
        }

        /// <summary>Saves the auto mail merge.</summary>
        /// <param name="autoMailMergeWizard">The auto mail merge wizard.</param>
        /// <returns>return status.</returns>
        [Route("", Name = "automailmerge_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveAutoMailMerge([FromBody] AutoMailMergeSetup autoMailMergeWizard)
        {
            bool returnStatus = AutoMailMergeHelper.SaveAutoMailMerge(this.UserLogin, this.autoMailMergeAdaptor, autoMailMergeWizard);
            return this.Ok(returnStatus);
        }

        /// <summary>Gets the entity role list.</summary>
        /// <param name="autoMailMergeId">
        /// The auto mail merge identifier.
        /// </param>
        /// <returns>Entity role list.</returns>
        [Route("entityrolelist/{autoMailMergeId}", Name = "entityrolelist_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetEntityRoleList([FromRoute] string autoMailMergeId)
        {
            AutoMailMergeSetup autoMailMergeWizard = AutoMailMergeHelper.GetEntityRoleList(this.Request, this.UserLogin, this.autoMailMergeAdaptor, autoMailMergeId);
            return this.Ok(autoMailMergeWizard);
        }

        /// <summary>Gets the people involved list.</summary>
        /// <param name="autoMailMergeId">The identifier.</param>
        /// <returns>People involved list.</returns>
        [Route("peopleinvolvedlist/{autoMailMergeId}", Name = "peopleinvolvedlist_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetPeopleInvolvedList([FromRoute] string autoMailMergeId)
        {
            AutoMailMergeSetup autoMailMergeWizard = AutoMailMergeHelper.GetPeopleInvolvedList(this.Request, this.UserLogin, this.autoMailMergeAdaptor, autoMailMergeId);
            return this.Ok(autoMailMergeWizard);
        }

        /// <summary>Gets the automatic mail merge filer data.</summary>
        /// <returns>Filter Data Step 2.</returns>
        [Route("filterdata", Name = "automailmergefilter_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetAutoMailMergeFilerData()
        {
            WpaAutoMailMergeFilterSetup filerData = AutoMailMergeHelper.GetMailMergeFilterData(this.Request, this.UserLogin, this.autoMailMergeAdaptor);
            return this.Ok(filerData);
        }

        /// <summary>Gets the peopleinvolved.</summary>
        /// <returns>People involved.</returns>
        [Route("peopleinvolved", Name = "peopleinvolved_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetPeopleinvolved()
        {
            PersonInvolvedList peopleInvolved = AutoMailMergeHelper.GetPeopleInvolved(this.UserLogin, this.autoMailMergeAdaptor);
            string format = "all";
            peopleInvolved.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, peopleInvolved.Embedded.Codes.Count, this.HttpContextAccessor, peopleInvolved.Embedded.Codes.Count, this.Configuration, format);
            return this.Ok(peopleInvolved);
        }

        /// <summary>Gets the automatic mail merge additional filer data.</summary>
        /// <returns>Filter Data Step5.</returns>
        [Route("additionalfilterdata", Name = "automailmergeadditionalfilter_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetAutoMailMergeAdditionalFilerData()
        {
            WpaAutoMailMergeAdditionalFilterSetup filerData = AutoMailMergeHelper.GetMailMergeAdditionalFilterData(this.Request, this.UserLogin, this.autoMailMergeAdaptor);
            return this.Ok(filerData);
        }
    }
}
