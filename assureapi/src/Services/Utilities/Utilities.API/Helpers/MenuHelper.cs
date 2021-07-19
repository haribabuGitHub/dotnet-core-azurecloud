
namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Utilities.Application.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// LOBCode.
    /// </summary>
    internal enum LOBCode : int
    {
        /// <summary>
        /// General Claim.
        /// </summary>
        GC = 241,

        /// <summary>
        /// Health Claim.
        /// </summary>
        HC = 847,

        /// <summary>
        /// Life Claim
        /// </summary>
        LC = 846,

        /// <summary>
        /// Non-Occ claim.
        /// </summary>
        DI = 844,

        /// <summary>
        /// Property Claim.
        /// </summary>
        PC = 845,

        /// <summary>
        /// Vechile Accident Claim.
        /// </summary>
        VA = 242,

        /// <summary>
        /// Worker's Compenstation Cliam
        /// </summary>
        WC = 243,
    }

    /// <summary>
    /// Menu Helper.
    /// </summary>
    internal class MenuHelper
    {
        /// <summary>
        /// General Claim Func Id.
        /// </summary>
        private const int GCFUNCID = 430000;

        /// <summary>
        /// Health Claim Function Id.
        /// </summary>
        private const int HCFUNCID = 440000;

        /// <summary>
        /// Life Claim Function Id.
        /// </summary>
        private const int LCFUNCID = 610000;

        /// <summary>
        /// Non Occ Claim Function Id.
        /// </summary>
        private const int DIFUNCID = 460000;

        /// <summary>
        /// Property Claim Function Id.
        /// </summary>
        private const int PCFUNCID = 470000;

        /// <summary>
        /// Vichle Accident Function Id.
        /// </summary>
        private const int VAFUNCID = 480000;

        /// <summary>
        /// Worker's Comp Function Id.
        /// </summary>
        private const int WCFUNCID = 490000;

        /// <summary>
        /// Payment Parameter Func Id.
        /// </summary>
        private const int PAYMENTFUNCID = 420000;

        /// <summary>
        /// Supplemental Func Id.
        /// </summary>
        private const int SUPPLEMENTALFUNCID = 630000;
        /// <summary>
        /// Jurisdiction Func Id.
        /// </summary>
        private const int JURISDICTIONFUNCID = 660000;

        /// <summary>
        /// Jurisdiction Func Id.
        /// </summary>
        private const int GLOBAL360FUNCID = 670000;

        /// <summary>
        /// Admintables Func Id.
        /// </summary>
        private const int ADMINTRACKFUNCID = 640000;
        /// <summary>
        /// System Admintables Func Id.
        /// </summary>
        private const int SYSTEMADMINTRACKFUNCID = 650000;
        /// <summary>
        /// General System Parameter Func Id.
        /// </summary>
        private const int GSPFUNCID = 410000;

        /// <summary>
        /// code Relationship Func Id.
        /// </summary>
        private const int CRFUNCID = 59150;

        /// <summary>
        /// Maintenance Mode Func Id.
        /// </summary>
        private const int MMFUNCID = 59450;

        /// <summary>
        /// Third Party Setup Func Id.
        /// </summary>
        private const int TPSFUNCID = 59200;

        /// <summary>
        /// Script Editor.
        /// </summary>
        private const int SCRIPTEDITOR = 690000;

        /// <summary>
        /// Localization Setup
        /// </summary>
        private const int LOCALIZATION = 700000;

        /// <summary>
        /// Query Designer.
        /// </summary>
        private const int QUERYDESIGNER = 710000;

        /// <summary>
        /// Lock Object.
        /// </summary>
        private static readonly object LockObject = new object();

        /// <summary>
        /// Hosting Env.
        /// </summary>
        private IWebHostEnvironment hostingEnv;

        /// <summary>
        /// xDoc.
        /// </summary>
        private XDocument xDoc = null;

        /// <summary>
        /// Gets Menu List.
        /// </summary>
        /// <param name="hosting">hosting.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <returns>Menu List.</returns>
        internal MenuList GetMenu(IWebHostEnvironment hosting, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            MenuList menuList = new MenuList();
            Menu menu = new Menu();
            List<MenuItem> menuItems = new List<MenuItem>();
            try
            {
                SysSettings objSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStringKeys);
                this.hostingEnv = hosting;
                List<XNode> element = this.UtilitiesMenuDoc.Descendants("item").Where(e => e.Attribute("zone") != null &&
                string.Equals(e.Attribute("zone").Value, "utilities", StringComparison.InvariantCultureIgnoreCase)).DescendantNodes().Distinct().ToList();

                if (element != null)
                {
                    MenuItem lastMenuItem = new MenuItem();
                    foreach (XNode x in element)
                    {
                        MenuItem item = new MenuItem();
                        XElement xItem = (XElement)x;
                        item.Title = xItem.Attribute("title").Value;
                        item.Visible = xItem.Attribute("visible").Value;
                        item.IconName = xItem.Attribute("iconName")?.Value;
                        item.SystemName = xItem.Attribute("sysName").Value;
                        item.SystemModuleName = xItem.Attribute("sysModuleName")?.Value;
                        item.Href = xItem.Attribute("href").Value;
                        item.IsHideSM = Conversion.ConvertStrToBool(xItem.Attribute("isHideSmall")?.Value);
                        if (string.IsNullOrEmpty(item.Href))
                        {
                            item.SubMenu = new List<MenuItem>();
                            lastMenuItem = item;
                            menuItems.Add(item);
                        }
                        else if (this.IsAllowed(item.SystemModuleName, objSettings, userLogin))
                        {
                            lastMenuItem.SubMenu.Add(item);
                        }
                    }

                    menu.MenuList = menuItems.Where(x => x.SubMenu.Count > 0).ToList();
                }

                menuList.Embedded = menu;
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return menuList;
        }

        /// <summary>
        /// Is Allowed Permission.
        /// </summary>
        /// <param name="systemModuleName">systemModuleName.</param>
        /// <param name="objSettings">objSettings.</param>
        /// <returns>Is Allowed.</returns>
        private bool IsAllowed(string systemModuleName, SysSettings objSettings, UserLogin userLogin)
        {
            bool isAllowed = default(bool);
            UtilitiesHelper objHelper = new UtilitiesHelper();
            switch (systemModuleName)
            {
                case "claimgc":
                    isAllowed = objSettings.UseGCLOB
                        && objHelper.GetSecuritySettings(GCFUNCID, 1, userLogin.ClientId, userLogin);
                    break;
                case "claimhc":
                    isAllowed = objSettings.UseHCLOB && objHelper.GetSecuritySettings(HCFUNCID, 1, userLogin.ClientId, userLogin);
                    break;
                case "claimlc":
                    isAllowed = objSettings.UseLCLOB && objHelper.GetSecuritySettings(LCFUNCID, 1, userLogin.ClientId, userLogin);
                    break;
                case "claimdi":
                    isAllowed = objSettings.UseDILOB && objHelper.GetSecuritySettings(DIFUNCID, 1, userLogin.ClientId, userLogin);
                    break;
                case "claimpc":
                    isAllowed = objSettings.UsePCLOB && objHelper.GetSecuritySettings(PCFUNCID, 1, userLogin.ClientId, userLogin);
                    break;
                case "claimva":
                    isAllowed = objSettings.UseVALOB && objHelper.GetSecuritySettings(VAFUNCID, 1, userLogin.ClientId, userLogin);
                    break;
                case "claimwc":
                    isAllowed = objSettings.UseWCLOB && objHelper.GetSecuritySettings(WCFUNCID, 1, userLogin.ClientId, userLogin);
                    break;
                case "paymentparametersetup":
                    isAllowed = objHelper.GetSecuritySettings(PAYMENTFUNCID, 1, userLogin.ClientId, userLogin);
                    break;
                case "AdministrativeTracking":
                    isAllowed = objHelper.GetSecuritySettings(ADMINTRACKFUNCID, 1, userLogin.ClientId, userLogin);
                    break;
                case "SysAdministrativeTracking":
                    isAllowed = objHelper.GetSecuritySettings(SYSTEMADMINTRACKFUNCID, 1, userLogin.ClientId, userLogin);
                    break;
                case "SupplementalData":
                    isAllowed = objHelper.GetSecuritySettings(SUPPLEMENTALFUNCID, 1, userLogin.ClientId, userLogin);
                    break;
                case "JurisdictionalData":
                    isAllowed = objHelper.GetSecuritySettings(JURISDICTIONFUNCID, 1, userLogin.ClientId, userLogin);
                    break;
                case "querydesigner":
                    isAllowed = objHelper.GetSecuritySettings(QUERYDESIGNER, 1, userLogin.ClientId, userLogin);
                    break;
                case "generalsystemparametersetup":
                    isAllowed = objHelper.GetSecuritySettings(GSPFUNCID, 1, userLogin.ClientId, userLogin);
                    break;
                case "digital360setup":
                    isAllowed =objSettings.UseDigital360 && objHelper.GetSecuritySettings(GLOBAL360FUNCID, 1, userLogin.ClientId, userLogin);
                    break;
                case "coderelationships":
                    isAllowed = objHelper.GetSecuritySettings(CRFUNCID, 1, userLogin.ClientId, userLogin);
                    break;
                case "maintenancemode":
                    isAllowed = objHelper.GetSecuritySettings(MMFUNCID, 1, userLogin.ClientId, userLogin);
                    break;
                case "thirdpartysetup":
                    isAllowed = objHelper.GetSecuritySettings(TPSFUNCID, 1, userLogin.ClientId, userLogin);
                    break;
                case "scripteditor":
                    isAllowed = objSettings.UseScriptEditor && objHelper.GetSecuritySettings(SCRIPTEDITOR, 1, userLogin.ClientId, userLogin);
                    break;
                case "localization":
                    isAllowed = objHelper.GetSecuritySettings(LOCALIZATION, 1, userLogin.ClientId, userLogin);
                    break;
                default:
                    isAllowed = true;
                    break;
            }

            return isAllowed;
        }

        /// <summary>
        /// Gets Utility Menu.
        /// </summary>
        private XDocument UtilitiesMenuDoc
        {
            get
            {
                lock (LockObject)
                {
                    if (object.ReferenceEquals(this.xDoc, null))
                    {
                        this.xDoc = XDocument.Load(Path.Combine(this.hostingEnv.ContentRootPath, Path.Combine("App_Data", "UXMDIMenu.xml")));
                    }

                    return this.xDoc;
                }
            }
        }
    }
}
