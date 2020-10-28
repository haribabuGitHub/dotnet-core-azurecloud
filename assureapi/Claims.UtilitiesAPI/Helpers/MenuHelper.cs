
namespace Claims.UtilitiesAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Linq;
    using System.Text;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Claims.UtilitiesAPI.Models;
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
        /// Lock Object.
        /// </summary>
        private static readonly object LockObject = new object();

        /// <summary>
        /// xDoc.
        /// </summary>
        private XDocument xDoc = null;

        /// <summary>
        /// General Claim Func Id.
        /// </summary>
        private const int GCFuncId = 430000;

        /// <summary>
        /// Health Claim Function Id.
        /// </summary>
        private const int HCFuncId = 440000;

        /// <summary>
        /// Life Claim Function Id.
        /// </summary>
        private const int LCFuncId = 450000;

        /// <summary>
        /// Non Occ Claim Function Id.
        /// </summary>
        private const int DIFuncId = 460000;

        /// <summary>
        /// Property Claim Function Id.
        /// </summary>
        private const int PCFuncId = 470000;

        /// <summary>
        /// Vichle Accident Function Id.
        /// </summary>
        private const int VAFuncId = 480000;

        /// <summary>
        /// Worker's Comp Function Id.
        /// </summary>
        private const int WCFuncId = 490000;

        /// <summary>
        /// Payment Parameter Func Id.
        /// </summary>
        private const int PaymentFuncId = 420000;

        /// <summary>
        /// General System Parameter Func Id.
        /// </summary>
        private const int GSPFuncId = 410000;

        /// <summary>
        /// Funds Function Id.
        /// </summary>
        private const int FUNDSFuncId = 420000;

        /// <summary>
        /// Hosting Env.
        /// </summary>
        private IWebHostEnvironment hostingEnv;

        internal MenuList GetMenu(IWebHostEnvironment hosting, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            MenuList menuList = new MenuList();
            Menu menu = new Menu();
            List<MenuItem> menuItemList = new List<MenuItem>();
            try
            {
                SysSettings objSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStringKeys);
                this.hostingEnv = hosting;
                List<XNode> element = this.UtilitiesMenuDoc.Descendants("item").Where(e => e.Attribute("zone") != null &&
                string.Equals(e.Attribute("zone").Value, "utilities", StringComparison.InvariantCultureIgnoreCase)).DescendantNodes().Distinct().ToList();

                if (element != null)
                {
                    foreach (XNode x in element)
                    {
                        MenuItem item = new MenuItem();
                        XElement xItem = (XElement)x;
                        item.Title = xItem.Attribute("title").Value;
                        item.Visible = xItem.Attribute("visible").Value;
                        item.SystemName = xItem.Attribute("sysName").Value;
                        item.SystemModuleName = xItem.Attribute("sysModuleName").Value;
                        item.Href = xItem.Attribute("href").Value;
                        if (this.IsAllowed(item.SystemModuleName, objSettings, userLogin))
                        {
                            menuItemList.Add(item);
                        }
                    }

                    menu.MenuList = menuItemList;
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
        /// <param name="systemModuleName"></param>
        /// <param name="objSettings"></param>
        /// <returns></returns>
        private bool IsAllowed(string systemModuleName, SysSettings objSettings, UserLogin userLogin)
        {
            bool isAllowed = default(bool);
            UtilitiesHelper objHelper = new UtilitiesHelper();
            switch (systemModuleName)
            {
                case "claimgc":
                    isAllowed = objSettings.UseGCLOB
                        && objHelper.GetSecuritySettings(GCFuncId, 1, userLogin.ClientId, userLogin);
                    break;
                case "claimhc":
                    isAllowed = objSettings.UseHCLOB && objHelper.GetSecuritySettings(HCFuncId, 1, userLogin.ClientId, userLogin);
                    break;
                case "claimlc":
                    isAllowed = objSettings.UseLCLOB && objHelper.GetSecuritySettings(LCFuncId, 1, userLogin.ClientId, userLogin);
                    break;
                case "claimdi":
                    isAllowed = objSettings.UseDILOB && objHelper.GetSecuritySettings(DIFuncId, 1, userLogin.ClientId, userLogin);
                    break;
                case "claimpc":
                    isAllowed = objSettings.UsePCLOB && objHelper.GetSecuritySettings(PCFuncId, 1, userLogin.ClientId, userLogin);
                    break;
                case "claimva":
                    isAllowed = objSettings.UseVALOB && objHelper.GetSecuritySettings(VAFuncId, 1, userLogin.ClientId, userLogin);
                    break;
                case "claimwc":
                    isAllowed = objSettings.UseWCLOB && objHelper.GetSecuritySettings(PCFuncId, 1, userLogin.ClientId, userLogin);
                    break;
                case "paymentparametersetup":
                    isAllowed = objHelper.GetSecuritySettings(PaymentFuncId, 1, userLogin.ClientId, userLogin);
                    break;
                case "generalsystemparametersetup":
                    isAllowed = objHelper.GetSecuritySettings(GSPFuncId, 1, userLogin.ClientId, userLogin);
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
                        this.xDoc = XDocument.Load(System.IO.Path.Combine(this.hostingEnv.ContentRootPath, "App_Data\\UXMDIMenu.xml"));
                    }

                    return this.xDoc;
                }
            }
        }
    }
}
