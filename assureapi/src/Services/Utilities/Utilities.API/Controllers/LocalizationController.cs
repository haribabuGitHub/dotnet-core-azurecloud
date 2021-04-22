// <copyright file="LocalizationController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Models;
    using Claims.UtilitiesAPI.Interfaces;
    using Claims.UtilitiesAPI.Models.LocalizationSetup;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Primitives;
    using Utilities.API.Controllers;

    /// <summary>
    /// Localization Setup Controller class.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class LocalizationController : NonFDMBaseController
    {
        /// <summary>
        /// ILocalization Interface.
        /// </summary>
        private readonly ILocalization localizationSetup;

        /// <summary>
        /// AppSetting keys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection string list.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private readonly IHttpContextAccessor httpContextAccessor;

        /// <summary>
        /// logger.
        /// </summary>
        private readonly ILogger<LocalizationController> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="LocalizationController"/> class.
        /// </summary>
        /// <param name="localization">Localization.</param>
        /// <param name="configuration">AppSetting keys.</param>
        /// <param name="connectionStringProvider">Connection string list.</param>
        /// <param name="hostingEnv">Hosting Env.</param>
        /// <param name="actionDescriptorProvider">Action Descriptor Provider.</param>
        /// <param name="httpContextAccessor">Http Context Accessor.</param>
        /// <param name="localizationLogger">Localization Logger.</param>
        public LocalizationController(ILocalization localization ,IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment hostingEnv, IActionDescriptorCollectionProvider actionDescriptorProvider, IHttpContextAccessor httpContextAccessor, ILogger<LocalizationController> localizationLogger, IFileProvider fileProvider)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, fileProvider)
        {
            this.localizationSetup = localization;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
            this.logger = localizationLogger;
        }

        /// <summary>
        /// Get Localization Setup Configurations.
        /// </summary>
        /// <returns>Localization Setup Configurations.</returns>
        [Route("")]
        [HttpGet]
        public IActionResult GetLocalizationSettings()
        {
            return new OkObjectResult(this.localizationSetup.LoadLocalizationSettings(this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken));
        }

        /// <summary>
        /// Gets the language specific Global Resources.
        /// </summary>
        /// <param name="langid">Language Id.</param>
        /// <param name="resourcetypeid">Resource Type Id.</param>
        /// <returns>language specific Global Resources.</returns>
        [Route("{langid:int}/globalresource/{resourcetypeid:int}")]
        [HttpGet]
        public IActionResult GetGlobalResources([FromRoute] int langid, [FromRoute] int resourcetypeid)
        {
            string selectedNode = this.Request.Query.TryGetValue("menunode", out StringValues selectedCategory) ? Convert.ToString(selectedCategory) : string.Empty;
            List<IDictionary<string, object>> lstGlobalMessage = this.localizationSetup.LoadGlobalResources(langid, resourcetypeid, selectedNode, this.configKeys, this.connectionStringKeys);
            return new OkObjectResult(lstGlobalMessage);
        }

        /// <summary>
        /// Gets the Multi Lingual Page Options.
        /// </summary>
        /// <returns>Multi Lingual Page Options.</returns>
        [Route("{langid:int}/pages")]
        [HttpGet]
        public IActionResult GetMLPages()
        {
            List<IDictionary<string, object>> lstMLPages = this.localizationSetup.LoadMLPages(this.connectionStringKeys.ViewDataSource);
            return new OkObjectResult(lstMLPages);
        }

        /// <summary>
        /// Gets the language and Page specific LocalResources.
        /// </summary>
        /// <param name="langid">Language Id.</param>
        /// <param name="resourcetypeid">Resource Type Id.</param>
        /// <param name="pageId">Page Id.</param>
        /// <returns>language and Page specific LocalResources.</returns>
        [Route("{langid:int}/localresource/{resourcetypeid:int}/pagemessage/{pageid:int}")]
        [HttpGet]
        public IActionResult GetPageSpecificResources([FromRoute] int langid, [FromRoute] int resourcetypeid, [FromRoute] int pageId)
        {
            List<IDictionary<string, object>> lstLocalResource = this.localizationSetup.LoadLocalResources(langid, resourcetypeid, pageId, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);
            return new OkObjectResult(lstLocalResource);
        }

        /// <summary>
        /// Gets the language specific UX MDI Menu Node Resources.
        /// </summary>
        /// <param name="langid">Language Id.</param>
        /// <returns>language specific Menu Resources.</returns>
        [Route("{langid:int}/menuresource")]
        [HttpGet]
        public IActionResult GetUXMDIMenuResource([FromRoute] int langid)
        {
            List<IDictionary<string, object>> lstUXMenuResource = this.localizationSetup.LoadUXMDIResources(langid, this.configKeys, this.connectionStringKeys);
            return new OkObjectResult(lstUXMenuResource);
        }

        /// <summary>
        /// Gets the language specific Menu Resources.
        /// </summary>
        /// <param name="langid">Language Id.</param>
        /// <param name="menuresourceid">Resource Type Id.</param>
        /// <returns>language specific Menu Resources.</returns>
        [Route("{langid:int}/menuresource/{menuresourceid:int}")]
        [HttpGet]
        public IActionResult GetMenuResource([FromRoute] int langid, [FromRoute] int menuresourceid)
        {
            return new OkObjectResult(this.localizationSetup.LoadMenuResources(langid, menuresourceid, this.configKeys, this.connectionStringKeys));
        }

        /// <summary>
        /// Gets the language specific SearchCategory options.
        /// </summary>
        /// <param name="langid">Language Id.</param>
        /// <returns>language specific SearchCategory options.</returns>
        [Route("{langid:int}/searchcategory")]
        [HttpGet]
        public IActionResult GetSearchCategories([FromRoute] int langid)
        {
            List<IDictionary<string, object>> lstSearchCategory = this.localizationSetup.LoadSearchCategories(langid, 7, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);
            return new OkObjectResult(lstSearchCategory);
        }

        /// <summary>
        /// Gets Search Group or Field Resources.
        /// </summary>
        /// <param name="langid">Language Id.</param>
        /// <param name="resourcetypeid">Resource Type Id.</param>
        /// <param name="categoryid">Resource Category Id.</param>
        /// <returns>Search Group or Field Resources.</returns>
        [Route("{langid:int}/searchresource/{resourcetypeid:int}/categorymessage/{categoryid:int}")]
        [HttpGet]
        public IActionResult GetSearchCategoryResource([FromRoute] int langid, [FromRoute] int resourcetypeid,  [FromRoute] int categoryid)
        {
            string groupName = this.Request.Query.TryGetValue("groupname", out StringValues selectedCategory) ? Convert.ToString(selectedCategory) : string.Empty;
            List<IDictionary<string, object>> lstSearchGroup = this.localizationSetup.LoadSearchCategoryResource(langid, resourcetypeid, categoryid, groupName, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);
            return new OkObjectResult(lstSearchGroup);
        }

        /// <summary>
        /// Gets the language specific Admin Tracking Table Resources.
        /// </summary>
        /// <param name="langid">Language Id.</param>
        /// <returns>language specific Admin Tracking Table Resources.</returns>
        [Route("{langid:int}/admtable")]
        [HttpGet]
        public IActionResult GetAdminTrackingTables([FromRoute] int langid)
        {
            List<IDictionary<string, object>> lstAdmTrackingTable = this.localizationSetup.LoadSearchCategories(langid, 8, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);
            return new OkObjectResult(lstAdmTrackingTable);
        }

        /// <summary>
        /// Gets the Admin tracking table specific Resources.
        /// </summary>
        /// <param name="langid">Language Id.</param>
        /// <param name="resourcetypeid">Resource Type Id.</param>
        /// <param name="admtrackingtableid">Admin Tracking Table Id.</param>
        /// <returns>Admin tracking table specific Resources.</returns>
        [Route("{langid:int}/admtrackingresource/{resourcetypeid:int}/admtrackingtable/{admtrackingtableid:int}")]
        [HttpGet]
        public IActionResult GetAdminTrackingResource([FromRoute] int langid, [FromRoute] int resourcetypeid, [FromRoute] int admtrackingtableid)
        {
            List<IDictionary<string, object>> lstAdmTableResource = this.localizationSetup.LoadAdmTableResource(langid, resourcetypeid, admtrackingtableid, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);
            return new OkObjectResult(lstAdmTableResource);
        }

        /// <summary>
        /// Gets the language specific Global or Local or  Menu Resources.
        /// </summary>
        /// <param name="langid">Language Id.</param>
        /// <param name="resourceitemid">Resource Item Id.</param>
        /// <param name="resourcetypeid">Resource Type Id.</param>
        /// <param name="resourceInstance">ResourceItem instance.</param>
        /// <returns>language specific Global or Local or Menu Resources.</returns>
        [Route("{langid:int}/resourceitem/{resourceitemid:int}/resourcetype/{resourcetypeid:int}")]
        [HttpPut]
        public IActionResult SaveResource([FromRoute] int langid, [FromRoute] int resourceitemid, [FromRoute] int resourcetypeid, [FromBody] ResourceOption resourceInstance)
        {
            resourceInstance.LanguageId = langid;
            return new OkObjectResult(this.localizationSetup.SaveLocalResource(resourceitemid, resourcetypeid, resourceInstance, this.UserLogin, this.configKeys, this.connectionStringKeys));
        }

        /// <summary>
        /// Save Globalization Settings.
        /// </summary>
        /// <param name="objLocalizationResource">GlobalizationResource instance.</param>
        /// <returns>Globalization Settings.</returns>
        [Route("globalconfigurations")]
        [HttpPut]
        public IActionResult SaveGlobalizationSettings([FromBody] LocalizationResource objLocalizationResource)
        {
            return new OkObjectResult(this.localizationSetup.SaveGlobalConfigSettings(objLocalizationResource, this.UserLogin, this.configKeys, this.connectionStringKeys));
        }

        /// <summary>
        /// Get Regional Configuration Settings.
        /// </summary>
        /// <returns>Regional Configuration Settings.</returns>
        [Route("regionalconfigurationsgrid")]
        [HttpGet]
        public IActionResult GetRegionalConfigurations()
        {
            string format = "all";
            GlobalizationMapping objMapping = new GlobalizationMapping();
            List<RegionalFormat> objglobalization = new List<RegionalFormat>();
            objglobalization = this.localizationSetup.LoadRegionalFormats(this.UserLogin, this.configKeys, this.AuthenticationToken);
            objMapping._embedded = new GlobalizationConfig() { RegionalFormatList = objglobalization };
            objMapping._links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, objMapping._embedded.RegionalFormatList.Count, this.httpContextAccessor, objMapping._embedded.RegionalFormatList.Count, this.configKeys, format);
            return new OkObjectResult(objMapping);
        }

        /// <summary>
        /// Get Regional Configuration Settings.
        /// </summary>
        /// <returns>Regional Configuration Settings.</returns>
        [Route("regionalconfigurations")]
        [HttpGet]
        public IActionResult GetGlobalFormats()
        {
            return new OkObjectResult(this.localizationSetup.GetGlobalFormatsList(this.UserLogin, this.configKeys, this.AuthenticationToken));
        }

        /// <summary>
        /// Save Regional Configuration Settings.
        /// </summary>
        /// <param name="objRegionalFormat">RegionalFormat instance.</param>
        /// <returns>Regional Configuration Settings.</returns>
        [Route("regionalconfigurations")]
        [HttpPut]
        public IActionResult SaveRegionalConfigurations([FromBody] RegionalFormat objRegionalFormat)
        {
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            this.localizationSetup.PreSaveValidation(objRegionalFormat, this.UserLogin);
            this.CallCWS("MultiLanguageAdaptor.Save", xmlTemplate, out sreturnValue, true, true, objRegionalFormat);
            if (this.Errors.Count > 0)
            {
                throw new Exception(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(objRegionalFormat);
        }
    }
}
