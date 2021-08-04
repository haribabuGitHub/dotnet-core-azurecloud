// <copyright file="LocalizationController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
// <copyright file="LocalizationController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace UtilitiesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Primitives;
    using Utilities.API;
    using Utilities.API.Controllers;
    using Utilities.API.Handlers.AccessHandler;
    using Utilities.API.Helpers;
    using Utilities.Application;
    using Utilities.Application.Models.LocalizationSetup;

    /// <summary>
    /// Localization Setup Controller class.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class LocalizationController : NonFdmBaseController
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
        /// Initializes a new instance of the <see cref="LocalizationController"/> class.
        /// </summary>
        /// <param name="localization">Localization.</param>
        /// <param name="configuration">AppSetting keys.</param>
        /// <param name="connectionStringProvider">Connection string list.</param>
        /// <param name="hostingEnv">Hosting Env.</param>
        /// <param name="actionDescriptorProvider">Action Descriptor Provider.</param>
        /// <param name="httpContextAccessor">Http Context Accessor.</param>
        /// <param name="fileProvider">File Provider.</param>
        /// <param name="commonService">The common service.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Constructor has 9 parameters, which is greater than the 7 authorized.", Justification = "Don't count base constructor parameter in the threshold.")]
        public LocalizationController(ILocalization localization, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment hostingEnv, IActionDescriptorCollectionProvider actionDescriptorProvider, IHttpContextAccessor httpContextAccessor, ILogger<LocalizationController> localizationLogger, IFileProvider fileProvider, ICommonService commonService)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, fileProvider, commonService)
        {
            this.localizationSetup = localization;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Get Localization Setup Configurations.
        /// </summary>
        /// <returns>Localization Setup Configurations.</returns>
        [Route("", Name = "localization_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetLocalizationSettings()
        {
            LocalizationResource localizationResource = new LocalizationResource();
            localizationResource = this.localizationSetup.LoadLocalizationSettings(this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);
            localizationResource.Options = this.CreateAccessLinks(string.Empty);
            return new OkObjectResult(localizationResource);
        }

        /// <summary>
        /// Gets the language specific Global Resources.
        /// </summary>
        /// <param name="langid">Language Id.</param>
        /// <param name="resourcetypeid">Resource Type Id.</param>
        /// <returns>language specific Global Resources.</returns>
        [Route("{langid:int}/globalresource/{resourcetypeid:int}")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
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
        [ModuleAuthorize(permissionType: "view")]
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
        [ModuleAuthorize(permissionType: "view")]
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
        [ModuleAuthorize(permissionType: "view")]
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
        [ModuleAuthorize(permissionType: "view")]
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
        [ModuleAuthorize(permissionType: "view")]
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
        [ModuleAuthorize(permissionType: "view")]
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
        [ModuleAuthorize(permissionType: "view")]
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
        [ModuleAuthorize(permissionType: "view")]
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
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveResource([FromRoute] int langid, [FromRoute] int resourceitemid, [FromRoute] int resourcetypeid, [FromBody] ResourceOption resourceInstance)
        {
            resourceInstance.LanguageId = langid;
            return new OkObjectResult(this.localizationSetup.SaveLocalResource(resourceitemid, resourcetypeid, resourceInstance, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken));
        }

        /// <summary>
        /// Save Globalization Settings.
        /// </summary>
        /// <param name="objLocalizationResource">GlobalizationResource instance.</param>
        /// <returns>Globalization Settings.</returns>
        [Route("globalconfigurations", Name = "localization_update")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveGlobalizationSettings([FromBody] LocalizationResource objLocalizationResource)
        {
            objLocalizationResource = this.localizationSetup.SaveGlobalConfigSettings(objLocalizationResource, this.UserLogin, this.configKeys, this.connectionStringKeys);
            new UtilitiesHelper().ClearSysSettings(this.UserLogin.ClientId, this.configKeys, this.AuthenticationToken, "riskmasterapi/syssettings/clear");
            return new OkObjectResult(objLocalizationResource);
        }

        /// <summary>
        /// Get Regional Configuration Settings.
        /// </summary>
        /// <returns>Regional Configuration Settings.</returns>
        [Route("regionalconfigurationsgrid")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetRegionalConfigurations()
        {
            string format = "all";
            GlobalizationMapping objMapping = new GlobalizationMapping();
            List<RegionalFormat> objglobalization = this.localizationSetup.LoadRegionalFormats(this.UserLogin, this.configKeys, this.AuthenticationToken);
            objMapping.embedded = new GlobalizationConfig() { RegionalFormatList = objglobalization };
            objMapping.links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, objMapping.embedded.RegionalFormatList.Count, this.httpContextAccessor, objMapping.embedded.RegionalFormatList.Count, this.configKeys, format);
            return new OkObjectResult(objMapping);
        }

        /// <summary>
        /// Get Regional Configuration Settings.
        /// </summary>
        /// <returns>Regional Configuration Settings.</returns>
        [Route("regionalconfigurations")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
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
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveRegionalConfigurations([FromBody] RegionalFormat objRegionalFormat)
        {
            XElement xmlTemplate = null;
            string sreturnValue;
            this.localizationSetup.PreSaveValidation(objRegionalFormat, this.UserLogin);
            this.CallCWS("MultiLanguageAdaptor.Save", xmlTemplate, out sreturnValue, true, true, objRegionalFormat);
            objRegionalFormat.MaskLengthColumn = objRegionalFormat.MaskLength.ToString();
            if (objRegionalFormat.AutoCalcDescAdj)
            {
                objRegionalFormat.AutoCalcDescAdjColumn = "True";
            }
            else
            {
                objRegionalFormat.AutoCalcDescAdjColumn = "False";
            }

            if (objRegionalFormat.UseGST)
            {
                objRegionalFormat.UseGSTColumn = "True";
            }
            else
            {
                objRegionalFormat.UseGSTColumn = "False";
            }

            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            new UtilitiesHelper().ClearSysSettings(this.UserLogin.ClientId, this.configKeys, this.AuthenticationToken, "riskmasterapi/menuconfiguration/configurations/CountryID");
            return new OkObjectResult(objRegionalFormat);
        }
    }
}
