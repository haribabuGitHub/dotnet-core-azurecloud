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
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.ExceptionTypes;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Primitives;
    using Utilities.API;
    using Utilities.API.Controllers;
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
        /// Initializes a new instance of the <see cref="LocalizationController"/> class.
        /// </summary>
        /// <param name="localization">Localization.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public LocalizationController(ILocalization localization, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.localizationSetup = localization;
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
            LocalizationResource localizationResource = this.localizationSetup.LoadLocalizationSettings(this.UserLogin, this.Configuration, this.ConnectionStrings, this.AuthenticationToken);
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
            List<IDictionary<string, object>> lstGlobalMessage = this.localizationSetup.LoadGlobalResources(langid, resourcetypeid, selectedNode, this.Configuration, this.ConnectionStrings);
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
            List<IDictionary<string, object>> lstMLPages = this.localizationSetup.LoadMLPages(this.ConnectionStrings.ViewDataSource);
            return new OkObjectResult(lstMLPages);
        }

        /// <summary>
        /// Gets the Multi Lingual Task Options.
        /// </summary>
        /// <returns>Multi Lingual Task Options.</returns>
        [Route("tasks")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetTasks()
        {
            List<IDictionary<string, object>> tasks = this.localizationSetup.GetTasks(this.ConnectionStrings.TaskManagerDataSource);
            return this.Ok(tasks);
        }

        /// <summary>
        /// Gets the Multi Lingual sub Task Options.
        /// </summary>
        /// <param name="taskId">Task id.</param>
        /// <returns>Multi Lingual Task Options.</returns>
        [Route("task/{taskId}/subtasks")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetSubTasks(int taskId)
        {
            List<IDictionary<string, object>> tasks = this.localizationSetup.GetSubTasks(this.ConnectionStrings.TaskManagerDataSource, taskId);
            return this.Ok(tasks);
        }

        /// <summary>
        /// Gets the Multi Lingual Task Options.
        /// </summary>
        /// <param name="languageCode">Language Code.</param>
        /// <param name="taskId">taskId.</param>
        /// <param name="resourceType">resourceType.</param>
        /// <returns>Multi Lingual Task Options.</returns>
        [Route("languageCodes/{languagecode:int}/tasks/{taskId:int}/resourcetypes/{resourceType:int}/resources")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetTaskResources(int languageCode, int taskId, int resourceType)
        {
            int subTaskId = Conversion.CastToType<int>(CommonFunctions.GetQueryString(this.Request, "subtaskid"), out _);
            List<ResourceItem> tasks = this.localizationSetup.GetTaskResources(taskId, subTaskId, resourceType, languageCode, this.ConnectionStrings, this.Configuration);
            return this.Ok(tasks);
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
            List<IDictionary<string, object>> lstLocalResource = this.localizationSetup.LoadLocalResources(langid, resourcetypeid, pageId, this.UserLogin, this.Configuration, this.ConnectionStrings, this.AuthenticationToken);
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
            List<IDictionary<string, object>> lstUXMenuResource = this.localizationSetup.LoadUXMDIResources(langid, this.Configuration, this.ConnectionStrings);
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
            return new OkObjectResult(this.localizationSetup.LoadMenuResources(langid, menuresourceid, this.Configuration, this.ConnectionStrings));
        }

        /// <summary>
        /// Gets the Task Xml.
        /// </summary>
        /// <param name="langid">Language Id.</param>
        /// <param name="taskid">Task Id.</param>
        /// <returns>Task Xml.</returns>
        [Route("{langid:int}/task/{taskid:int}")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetTaskXml([FromRoute] int langid, [FromRoute] int taskid)
        {
            int subTaskId = Conversion.CastToType<int>(CommonFunctions.GetQueryString(this.Request, "subtaskid"), out _);
            return this.Ok(this.localizationSetup.LoadTaskXml(langid, taskid, subTaskId, this.Configuration, this.ConnectionStrings));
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
            List<IDictionary<string, object>> lstSearchCategory = this.localizationSetup.LoadSearchCategories(langid, 7, this.UserLogin, this.Configuration, this.ConnectionStrings, this.AuthenticationToken);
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
        public IActionResult GetSearchCategoryResource([FromRoute] int langid, [FromRoute] int resourcetypeid, [FromRoute] int categoryid)
        {
            string groupName = this.Request.Query.TryGetValue("groupname", out StringValues selectedCategory) ? Convert.ToString(selectedCategory) : string.Empty;
            List<IDictionary<string, object>> lstSearchGroup = this.localizationSetup.LoadSearchCategoryResource(langid, resourcetypeid, categoryid, groupName, this.UserLogin, this.Configuration, this.ConnectionStrings, this.AuthenticationToken);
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
            List<IDictionary<string, object>> lstAdmTrackingTable = this.localizationSetup.LoadSearchCategories(langid, 8, this.UserLogin, this.Configuration, this.ConnectionStrings, this.AuthenticationToken);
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
            List<IDictionary<string, object>> lstAdmTableResource = this.localizationSetup.LoadAdmTableResource(langid, resourcetypeid, admtrackingtableid, this.UserLogin, this.Configuration, this.ConnectionStrings, this.AuthenticationToken);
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
            return new OkObjectResult(this.localizationSetup.SaveLocalResource(resourceitemid, resourcetypeid, resourceInstance, this.UserLogin, this.Configuration, this.ConnectionStrings, this.AuthenticationToken));
        }

        /// <summary>
        /// Save Task Xml.
        /// </summary>
        /// <param name="langid">Language Id.</param>
        /// <param name="taskid">Resource Type Id.</param>
        /// <param name="resourceInstance">ResourceInstance.</param>
        /// <returns>Task Xml.</returns>
        [Route("{langid:int}/task/{taskid:int}")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveTaskXml([FromRoute] int langid, [FromRoute] int taskid, [FromBody] ResourceOption resourceInstance)
        {
            int subTaskId = Conversion.CastToType<int>(CommonFunctions.GetQueryString(this.Request, "subtaskid"), out _);
            return this.Ok(this.localizationSetup.SaveSchedulerTasks(langid, taskid, subTaskId, resourceInstance, this.UserLogin, this.AuthenticationToken));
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
            objLocalizationResource = this.localizationSetup.SaveGlobalConfigSettings(objLocalizationResource, this.UserLogin, this.Configuration, this.ConnectionStrings);
            new UtilitiesHelper().ClearSysSettings(this.UserLogin.ClientId, this.Configuration, this.AuthenticationToken, "riskmasterapi/syssettings/clear");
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
            List<RegionalFormat> objglobalization = this.localizationSetup.LoadRegionalFormats(this.UserLogin, this.Configuration, this.AuthenticationToken);
            objMapping.embedded = new GlobalizationConfig() { RegionalFormatList = objglobalization };
            objMapping.links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, objMapping.embedded.RegionalFormatList.Count, this.HttpContextAccessor, objMapping.embedded.RegionalFormatList.Count, this.Configuration, format);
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
            return new OkObjectResult(this.localizationSetup.GetGlobalFormatsList(this.UserLogin, this.Configuration, this.AuthenticationToken));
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
            this.localizationSetup.PreSaveValidation(objRegionalFormat, this.UserLogin);
            this.CallCWS("MultiLanguageAdaptor.Save", xmlTemplate, out _, true, true, objRegionalFormat);
            objRegionalFormat.MaskLengthColumn = objRegionalFormat.MaskLength.ToString();
            objRegionalFormat.AutoCalcDescAdjColumn = objRegionalFormat.AutoCalcDescAdj ? "True" : "False";
            objRegionalFormat.UseGSTColumn = objRegionalFormat.UseGST ? "True" : "False";

            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            new UtilitiesHelper().ClearSysSettings(this.UserLogin.ClientId, this.Configuration, this.AuthenticationToken, "riskmasterapi/menuconfiguration/configurations/CountryID");
            return this.Ok(objRegionalFormat);
        }
    }
}
