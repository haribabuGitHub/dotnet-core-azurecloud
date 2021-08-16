// <copyright file="QueryDesignerController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Microsoft.Extensions.Logging;
    using Utilities.API.Handlers.AccessHandler;
    using Utilities.API.Helpers.QueryDesigner;
    using Utilities.Application.Models.QueryDesigner;
    using Utilities.Infrastructure.Interfaces;
    using Document = Utilities.Application.Models.QueryDesigner.Document;

    /// <summary>
    /// QueryDesigner Controller.
    /// </summary>
    [Route("searchviews")]
    [ApiController]
    public class QueryDesignerController : NonFdmBaseController
    {
        /// <summary>
        /// logger.
        /// </summary>
        private readonly ILogger<QueryDesignerController> logger;
        private readonly IQueryDesignerAdaptor queryDesignerAdaptor;

        private readonly ISearchWizardAdaptor searchWizardAdaptor;

        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        private readonly string pageId = "255";

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDesignerController"/> class.
        /// </summary>
        /// <param name="queryDesignerAdaptor">The queryDesignerAdaptor.</param>
        /// <param name="searchWizardAdaptor">The searchWizardAdaptor.</param>
        /// <param name="httpContextAccessor">The httpContextAccessor.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connectionStringProvider.</param>
        /// <param name="hostingEnv">The hostingEnv.</param>
        /// <param name="actionDescriptorProvider">The actionDescriptorProvider.</param>
        /// <param name="logger">Logger.</param>
        /// <param name="fileProvider">The fileProvider.</param>
        /// <param name="commonService">The commonService.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Constructor has 10 parameters, which is greater than the 7 authorized.", Justification = "Don't count base constructor parameter in the threshold.")]
        public QueryDesignerController(IQueryDesignerAdaptor queryDesignerAdaptor, ISearchWizardAdaptor searchWizardAdaptor, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment hostingEnv, IActionDescriptorCollectionProvider actionDescriptorProvider, ILogger<QueryDesignerController> logger, IFileProvider fileProvider, ICommonService commonService)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, fileProvider, commonService)
        {
            this.queryDesignerAdaptor = queryDesignerAdaptor ?? throw new ArgumentNullException(nameof(queryDesignerAdaptor));
            this.searchWizardAdaptor = searchWizardAdaptor ?? throw new ArgumentNullException(nameof(searchWizardAdaptor));

            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.logger = logger;
        }

        private string LanguageCode
        {
            get
            {
                return this.UserLogin.objUser.NlsCode.ToString();
            }
        }

        /// <summary>
        /// GetQueryDesignerList.
        /// </summary>
        /// <returns>List of Searches.</returns>
        [Route("", Name = "querydesigner_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetQueryDesignerList()
        {
            QuerySearchListResponse querySearchListResponse = QueryDesignerHelper.GetQuerySearchList(this.UserLogin, this.configKeys, this.connectionStringKeys, this.queryDesignerAdaptor, this.pageId);
            if (this.UserLogin.objRiskmasterDatabase.ConnectionString != string.Empty)
            {
                querySearchListResponse.Options = this.CreateAccessLinks(string.Empty);
            }

            return this.Ok(querySearchListResponse);
        }

        /// <summary>
        /// DeleteSearchView.
        /// </summary>
        /// <param name="searchViewId">searchViewId.</param>
        /// <returns>true if deleted.</returns>
        [Route("{searchViewId}", Name = "QueryDesigner_update1")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteSearchView([FromRoute]string searchViewId)
        {
            bool success;
            success = QueryDesignerHelper.DeleteSearch(this.UserLogin, this.configKeys, this.connectionStringKeys, this.queryDesignerAdaptor, searchViewId);
            return this.Ok(success);
        }

        /// <summary>
        /// GetQueryDesignerStep1.
        /// </summary>
        /// <param name="searchViewId">searchViewId.</param>
        /// <returns>Get QueryDesigner Step1 Details.</returns>
        [Route("{searchViewId}/step1", Name = "QueryDesigner_view2")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetQueryDesignerStep1([FromRoute]string searchViewId)
        {
            if (string.IsNullOrEmpty(searchViewId))
            {
                return this.Ok(null);
            }

            Document searchWizard = SearchWizardHelper.GetQuerySearchStep1(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.searchWizardAdaptor, this.LanguageCode, searchViewId);
            return this.Ok(searchWizard);
        }

        /// <summary>
        /// GetQueryDesignerStep2.
        /// </summary>
        /// <param name="searchViewId">searchViewId.</param>
        /// <param name="searchStepInput">searchStepInput.</param>
        /// <returns>Get QueryDesigner Step2 Details.</returns>
        [Route("{searchViewId}/step2", Name = "QueryDesigner_view3")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetQueryDesignerStep2([FromRoute]string searchViewId, SearchStepInput searchStepInput)
        {
            searchStepInput.View = searchViewId;
            Document searchWizard = SearchWizardHelper.GetQuerySearchStep2(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.searchWizardAdaptor, this.LanguageCode, searchStepInput);
            SearchWizardHelper.LoadDropDownLists(searchWizard, this.UserLogin, this.configKeys, this.AuthenticationToken, this.logger);
            return this.Ok(searchWizard);
        }

        /// <summary>
        /// GetQueryDesignerStep4.
        /// </summary>
        /// <param name="searchViewId">searchViewId.</param>
        /// <returns>Get QueryDesigner Step4 Details.</returns>
        [Route("{searchViewId}/step4", Name = "QueryDesigner_view4")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetQueryDesignerStep4([FromRoute]string searchViewId)
        {
            Document querySearchListResponse = SearchWizardHelper.GetQuerySearchStep4(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.searchWizardAdaptor,  this.LanguageCode, searchViewId);
            return this.Ok(querySearchListResponse);
        }

        /// <summary>
        /// GetAdminTrackingStep.
        /// </summary>
        /// <param name="searchViewId">searchViewId.</param>
        /// <returns>Get QueryDesigner AdminTracking Details.</returns>
        [Route("{searchViewId}/adminTrackingStep", Name = "QueryDesigner_view5")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetAdminTrackingStep([FromRoute]string searchViewId, SearchStepInput searchStepInput)
        {
            searchStepInput.View = searchViewId;
            Document querySearchListResponse = SearchWizardHelper.GetAdminTrackingStep(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.searchWizardAdaptor, this.LanguageCode,  searchStepInput);
            return this.Ok(querySearchListResponse);
        }

        /// <summary>
        /// SaveSearch.
        /// </summary>
        /// <param name="searchStepInput">searchStepInput.</param>
        /// <returns>Save the Search.</returns>
        [Route("", Name = "querydesigner_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveSearch([FromBody]SearchStepInput searchStepInput)
        {
            if (string.IsNullOrEmpty(searchStepInput.SearchName))
            {
                return this.Ok(false);
            }

            Document searchWizard = SearchWizardHelper.SearchSave(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.searchWizardAdaptor, this.LanguageCode, searchStepInput);
            return this.Ok(searchWizard);
        }

        /// <summary>
        /// GetQueryDesignerStepDetails.
        /// </summary>
        /// <param name="searchViewId">searchViewId.</param>
        /// <returns>Get QueryDesigner Step Details.</returns>
        [Route("{searchViewId}/stepDetails", Name = "QueryDesigner_view9")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetQueryDesignerStepDetails([FromRoute]string searchViewId)
        {
            if (string.IsNullOrEmpty(searchViewId))
            {
                return this.Ok(null);
            }

            SearchStepInput searchWizard = SearchWizardHelper.GetSearchStepDetails(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.searchWizardAdaptor, this.LanguageCode, searchViewId);
            return this.Ok(searchWizard);
        }
    }
}