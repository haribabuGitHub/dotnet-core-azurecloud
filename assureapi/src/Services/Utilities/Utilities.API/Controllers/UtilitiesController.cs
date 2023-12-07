// <copyright file="UtilitiesController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Helpers;
    using Claims.ExceptionTypes;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;

    /// <summary>
    /// UtilitiesController Controller.
    /// </summary>
    [Route("")]
    [ApiController]
    public class UtilitiesController : NonFdmBaseController
    {
        /// <summary>
        /// The search.
        /// </summary>
        private readonly IUtilitySearch search;

        /// <summary>
        /// The mDIMenu.
        /// </summary>
        private XDocument mDIMenu = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="UtilitiesController"/> class.
        /// </summary>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The commonService.</param>
        /// <param name="search">The search.</param>
        public UtilitiesController(ISharedServices sharedServices, ICommonService commonService, IUtilitySearch search)
            : base(sharedServices, commonService)
        {
            this.search = search;
        }

        /// <summary>
        /// Get Utilities Zone Menu.
        /// </summary>
        /// <param name="zoneName">Zone.</param>
        /// <returns>Return Utilities Zone.</returns>
        [Authorize]
        [Route("menu/{zoneName?}")]
        [HttpGet]
        public async Task<IActionResult> GetMenuAsync([FromRoute] string zoneName = "utilities")
        {
            MenuHelper objHelper = new MenuHelper();
            MenuList menuList = null;
            try
            {
                menuList = objHelper.GetMenu(this.HostEnvironment, this.UserLogin, this.Configuration, this.ConnectionStrings, zoneName);
                menuList.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, menuList.Embedded.MenuList.Count, this.HttpContextAccessor, menuList.Embedded.MenuList.Count, this.Configuration);
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }

            return await Task.Run(() => this.Ok(menuList));
        }

        /// <summary>
        /// Test route for platform.
        /// </summary>
        /// <returns>Test route for platform testing.</returns>
        [HttpGet]
        [Route("utilitiestest")]
        [AllowAnonymous]
        public IActionResult UtilityTest()
        {
            string success = "Connected With Utilities Services master";
            return new OkObjectResult(success);
        }

        /// <summary>
        /// Sections the search.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>search route.</returns>
        [HttpGet]
        [Route("resources/{key}/search", Name = "sectionsearch_view")]
        public IActionResult SectionSearch(string key)
        {
            key = WebUtility.UrlDecode(key);
            SectionList list = this.search.GetSectionList(key, this.UserLogin);
            return this.Ok(list);
        }

        /// <summary>
        /// Gets the Zones List.
        /// </summary>
        /// <param name="viewId"> View Id.</param>
        /// <returns>Zones List.</returns>
        [HttpGet]
        [Route("zones/{viewId?}")]
        public IActionResult Zones([FromRoute] int viewId = 0)
        {
            MdiMenu mdiMenu;
            List<ZoneItem> zoneList;
            ZoneItem zoneitem;
            try
            {
                zoneList = new List<ZoneItem>();
                mdiMenu = new MdiMenu();
                this.mDIMenu = mdiMenu.MDISecureMenu("all", viewId, this.UserLogin, this.ClientId, this.HostEnvironment);
                string zoneName = mdiMenu.GetUserPreferenceZone(this.UserLogin);
                zoneitem = new ZoneItem();
                zoneitem.Title = "Dashboard";
                zoneitem.Ref = "dashboard";
                zoneitem.IconName = "dashboard";
                zoneitem.MenuUrl = "/riskmasterux/#/dashboard";
                zoneitem.Active = zoneitem.Title.ToLower() == zoneName.ToLower();
                zoneList.Add(zoneitem);

                if (!this.CheckZone("document", "false"))
                {
                    zoneitem = new ZoneItem();
                    zoneitem.Title = "Claims";
                    zoneitem.Ref = "claims";
                    zoneitem.IconName = "description";
                    zoneitem.MenuUrl = "/riskmasterux/document/#/document";
                    zoneitem.Active = zoneitem.Title.ToLower() == zoneName.ToLower();
                    zoneList.Add(zoneitem);
                }

                if (!this.CheckZone("maintenance", "false"))
                {
                    zoneitem = new ZoneItem();
                    zoneitem.Title = "Maintenance";
                    zoneitem.Ref = "maintenance";
                    zoneitem.IconName = "build";
                    zoneitem.MenuUrl = "/riskmasterux/document/#/maintenance";
                    zoneitem.Active = zoneitem.Title.ToLower() == zoneName.ToLower();
                    zoneList.Add(zoneitem);
                }

                if (!this.CheckZone("security", "false"))
                {
                    zoneitem = new ZoneItem();
                    zoneitem.Title = "Security";
                    zoneitem.Ref = "security";
                    zoneitem.IconName = "security";
                    zoneitem.MenuUrl = "/riskmasterux/document/#/security";
                    zoneitem.Active = zoneitem.Title.ToLower() == zoneName.ToLower();
                    zoneList.Add(zoneitem);
                }

                if (this.UserLogin.IsAllowedEx(400000))
                {
                    zoneitem = new ZoneItem();
                    zoneitem.Title = "Configuration Manager";
                    zoneitem.Ref = "configuration";
                    zoneitem.IconName = "perm_data_setting";
                    zoneitem.MenuUrl = "menu";
                    zoneitem.Active = zoneitem.Title.ToLower() == zoneName.ToLower();
                    zoneList.Add(zoneitem);
                }

                if (this.UserLogin.IsAllowedEx(1) && Conversion.ConvertObjToBool(RMConfigurationManager.GetAppSetting(this.Configuration, "ShowAssureClaimsZone", this.ClientId, this.UserLogin.objUser.NlsCode, this.UserLogin.AuthToken), this.ClientId))
                {
                    zoneitem = new ZoneItem();
                    zoneitem.Title = "Assure Claims UX";
                    zoneitem.Ref = "claimsmenu";
                    zoneitem.IconName = "description";
                    zoneitem.MenuUrl = "menu/claims";
                    zoneitem.Active = zoneitem.Title.ToLower() == zoneName.ToLower();
                    zoneList.Add(zoneitem);
                }

                return this.Ok(zoneList);
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }

        /// <summary>
        /// Check OS Platform.
        /// </summary>
        /// <returns>OS Platform Name.</returns>
        [HttpGet]
        [Route("platform")]
        public IActionResult CheckOSPlatform()
        {
            bool isLinux = Conversion.ConvertStrToBool(RMConfigurationManager.GetAppSetting(this.UserLogin.Configuration, "UseFeeScheduleLinux", this.UserLogin.ClientId, this.UserLogin.objUser.NlsCode, this.UserLogin.AuthToken));
            return isLinux ? this.Ok("linux") : (IActionResult)this.Ok("windows");
        }

        /// <summary>
        /// Method will be used to check particular zone is present in MDIMenu xml or not.
        /// </summary>
        /// <param name="zoneName">The zone name.</param>
        /// <param name="attributeValue">The Attribute Value.</param>
        /// <returns>true or false.</returns>
        private bool CheckZone(string zoneName, string attributeValue)
        {
            try
            {
                XElement parent, child;

                IEnumerable<XElement> query = from c in this.mDIMenu.Descendants()
                                              where c.Attribute("zone") != null && c.Attribute("zone").Value.ToLower() == zoneName
                                              select c;
                parent = query.FirstOrDefault();
                if (parent != null)
                {
                    query = from d in parent.Descendants()
                            where d.Attribute("zone") != null && d.Attribute("visible").Value.ToLower() != attributeValue
                            select d;
                    child = query.FirstOrDefault();
                    return child != null;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }
    }
}