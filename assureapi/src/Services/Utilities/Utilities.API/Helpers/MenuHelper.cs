// <copyright file="MenuHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models;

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
        /// WOrk Loss Restrictions Id.
        /// </summary>
        private const int WORKLOSSID = 79540;

        /// <summary>
        /// Supplemental Func Id.
        /// </summary>
        private const int SUPPLEMENTALFUNCID = 630000;

        /// <summary>
        /// Jurisdiction Func Id.
        /// </summary>
        private const int JURISDICTIONFUNCID = 660000;

        /// <summary>
        /// Check Stub Text Setup.
        /// </summary>
        private const int CHECKSTUBTEXTFUNCID = 7900000;

        /// <summary>
        /// Froi Preparer Info.
        /// </summary>
        private const int FROIPPREPARERFUNCID = 900000;

        /// <summary>
        /// Juris Preparer Info.
        /// </summary>
        private const int JURISPPREPARERFUNCID = 910000;

        /// <summary>
        /// Client Information Setup.
        /// </summary>
        private const int CLIENTINFORMATIONSETUPFUNCID = 59160;

        /// <summary>
        /// Jurisdiction Func Id.
        /// </summary>
        private const int GLOBAL360FUNCID = 670000;

        /// <summary>
        /// Admintables Func Id.
        /// </summary>
        private const int ADMINTRACKFUNCID = 640000;

        /// <summary>
        /// Exchange Rate Func Id.
        /// </summary>
        private const int EXCHNAGERATEFUNCID = 724500;

        /// <summary>
        /// AutoDiary Func Id.
        /// </summary>
        private const int AUTODIARYFUNCID = 724600;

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
        /// IAIABC Funds Id.
        /// </summary>
        private const int IAIABCFUNDSID = 78500;

        /// <summary>
        /// Leave Plan Func Id.
        /// </summary>
        private const int LPFUNCID = 59460;

        /// <summary>
        /// Report Access Rights Func Id.
        /// </summary>
        private const int RARFUNCID = 59470;

        /// <summary>
        /// NCCI Func Id.
        /// </summary>
        private const int NCCIFUNCID = 59480;

        /// <summary>
        /// Third Party Setup Func Id.
        /// </summary>
        private const int TPSFUNCID = 59200;

        /// <summary>
        /// Script Editor.
        /// </summary>
        private const int SCRIPTEDITOR = 690000;

        /// <summary>
        /// Localization Setup.
        /// </summary>
        private const int LOCALIZATION = 700000;

        /// <summary>
        /// Auto Assign Adjuster Customization.
        /// </summary>
        private const int ADJUSTERCUSTOMIZATION = 778000;

        /// <summary>
        /// Query Designer.
        /// </summary>
        private const int QUERYDESIGNER = 710000;

        /// <summary>
        /// Occurence Parameter.
        /// </summary>
        private const int OPSFUNCID = 7600000;

        /// <summary>
        /// FLMaxRate Setup.
        /// </summary>
        private const int FLMAXRATEFUNCID = 7500000;

        /// <summary>
        /// Auto FROI Acord Setup Func Id.
        /// </summary>
        private const int AFASFUNCID = 49200;

        /// <summary>
        /// Claims Activity Log Setup Func Id.
        /// </summary>
        private const int CLAIMSACTIVITYLOGFUNCID = 7200000;

        /// <summary>
        /// Claimtypechangeoption  Setup.
        /// </summary>
        private const int CLAIMTYPE = 7400000;

        /// <summary>
        /// Diary Utilities  Setup.
        /// </summary>
        private const int DIARYUTILITIES = 770000;

        /// <summary>
        /// Osha Available Report.
        /// </summary>
        private const int OSHAAVAILABLEREPORTFUNCID = 9300000;

        /// <summary>
        /// Trans Reserve Mapping.
        /// </summary>
        private const int TRANSRESERVEMAPPINGFUNCID = 7300000;

        /// <summary>
        /// Holiday Setup.
        /// </summary>
        private const int HOLIDAYSETUPFUNCID = 724700;

        /// <summary>
        /// Claim type Vs Acord Form Mapping.
        /// </summary>
        private const int CLAIMTYPEVSACFORMFUNCID = 8200000;

        /// <summary>
        /// OSHA Report Queue.
        /// </summary>
        private const int OSHAREPORTFUNCID = 9200000;

        /// <summary>
        /// Task manager.
        /// </summary>
        private const int TASKMANGERFUNCID = 59170;

        /// <summary>
        /// Custom Tasks.
        /// </summary>
        private const int CUSTOMTASKSFUNCID = 59180;

        /// <summary>
        /// Hippa Activity Log.
        /// </summary>
        private const int HIPPAACTIVITYLOGFUNCID = 4039;

        /// <summary>
        /// Workers Comp Transaction Mappings.
        /// </summary>
        private const int WORKERSCOMPTRANSACTIONMAPPINGSFUNCID = 920000;

        /// <summary>
        /// Policy System Setup.
        /// </summary>
        private const int POLICYINTERFACESETTINGFUNCID = 9400000;

        /// <summary>
        /// View Taskmanager Jobs.
        /// </summary>
        private const int VIEWTASKMANAGERJOBSFUNCID = 1100000;

        /// <summary>
        /// View Schedules Tasks.
        /// </summary>
        private const int VIEWSCHEDULEDSTASKSFUNCID = 1100100;

        /// <summary>
        /// View Global Grid.
        /// </summary>
        private const int VIEWGLOBALGRIDFUNCID = 1100150;

        /// <summary>
        /// View Grid State.
        /// </summary>
        private const int VIEWGRIDSTATEFUNCID = 1100200;

        /// <summary>
        /// View Grid CONFIGURATION.
        /// </summary>
        private const int VIEWGRIDCONFIGURATIONFUNCID = 1100300;

        /// <summary>
        /// View Grid CONFIGURATION.
        /// </summary>
        private const int MOVETRANSACTIONSETUPFUNCID = 1100400;

        /// <summary>
        /// View Adjuster Transfer.
        /// </summary>
        private const int ADJUSTERTRANSFERFUNCID = 1100500;

        /// <summary>
        /// View Supervisor Transfer.
        /// </summary>
        private const int SUPERVISORTRANSFERFUNCID = 1100600;

        /// <summary>
        /// Temporary Access Link.
        /// </summary>
        private const int TEMPORARYACCESSLINKFUNCID = 1100700;

        /// <summary>
        /// Executive Summary.
        /// </summary>
        private const int EXECUTIVESUMMARYFUNCID = 350001;

        /// <summary>
        /// Chart Configuration.
        /// </summary>
        private const int CHARTCONFIGURATIONFUNCID = 1100900;

        /// <summary>
        /// Data Collection Access.
        /// </summary>
        private const int DATACOLLECTIONACCESSFUNCID = 1200000;

        /// <summary>
        /// Report.
        /// </summary>
        private const int INCIDENTREPORTFUNCID = 1200010;

        /// <summary>
        /// Medical Management Setup.
        /// </summary>
        private const int MEDICALMANAGEMENTSETUPFUNCID = 1200100;

        /// <summary>
        /// Error Tracer.
        /// </summary>
        private const int ERRORTRACERFUNCID = 1200200;

        /// <summary>
        /// Token.
        /// </summary>
        private const int TOKENFUNCID = 1200300;

        /// <summary>
        /// Canvas Images.
        /// </summary>
        private const int CANVASIMAGESFUNCID = 1200400;

        /// <summary>
        /// Config Settings.
        /// </summary>
        private const int CONFIGSETTINGSFUNCID = 1200500;

        /// <summary>
        /// Address Configuration.
        /// </summary>
        private const int ADDRESSCONFIGURATIONFUNCID = 1200600;

        /// <summary>
        /// Color Configuration.
        /// </summary>
        private const int COLORCONFIGFUNCID = 1200700;

        /// <summary>
        /// Power View Editior.
        /// </summary>
        private const int POWERVIEWFUNCID = 1200800;

        /// <summary>
        /// Gmail Sync Setup.
        /// </summary>
        private const int GMAILSYNCSETUP = 1200900;

        /// <summary>
        /// Upload Signature.
        /// </summary>
        private const int SIGNATUREFUNCID = 1201000;

        /// <summary>
        /// Billing SYSTEM.
        /// </summary>
        private const int BILLINGSYSTEMSETUPFUNCID = 1201100;

        /// <summary>
        /// Policy Management Setup.
        /// </summary>
        private const int POLICYMANAGEMENTSETUPFUNCID = 1201200;

        /// <summary>
        /// ENTITY CLEANUP.
        /// </summary>
        private const int ENTITYCLEANUPFUNCID = 1201300;

        /// <summary>
        /// RULE ENGINE SCRIPT EDITOR.
        /// </summary>
        private const int RULEENGINESCRIPTEDITORFUNCID = 1201400;

        /// <summary>
        /// RULE ENGINE MAPPING.
        /// </summary>
        private const int RULEENGINEMMAPPINGFUNCID = 1201500;

        /// <summary>
        /// RULE ENGINE CONFIG.
        /// </summary>
        private const int RULEENGINECONFIGFUNCID = 1201600;

        /// <summary>
        /// LOG FILES.
        /// </summary>
        private const int LOGFILEFUNCID = 1201700;

        /// <summary>
        /// PROCEED CALCULATION OPTION.
        /// </summary>
        private const int PROCEEDCALCULATIONOPTIONFUNCID = 1201800;

        /// <summary>
        /// FRAUD SCORE SETUP.
        /// </summary>
        private const int FRAUDSCORESETUPFUNCID = 1201900;

        /// <summary>
        /// UPLOAD CONFIG SETTING.
        /// </summary>
        private const int UPLOADCONFIGSETTINGFUNCID = 1202000;

        /// <summary>
        /// Transaction Type Change.
        /// Auto Assign Adjuster.
        /// </summary>
        private const int AUTOASSIGNADJUSTERFNCID = 1202100;

        /// <summary>
        /// BRS Setting.
        /// </summary>
        private const int BRSSETTINGFNCID = 1202200;

        /// <summary>
        /// BRS Fee Schedule.
        /// </summary>
        private const int BRSFEESCHEDULEFNCID = 1202300;

        /// <summary>
        /// BRS Import Fee Schedule.
        /// </summary>
        private const int BRSIMPORTFEESCHEDULEFNCID = 1202400;

        /// <summary>
        /// Control Request.
        /// </summary>
        private const int CONTROLREQUESTFUNCID = 1202500;

        /// <summary>
        /// History tracking.
        /// </summary>
        private const int HISTORYTRACKINGFUNCID = 94000050;

        /// <summary>
        /// Lssinterface Log Func Id.
        /// </summary>
        private const int LSSINTERFACELOGFUNCID = 79650;

        /// <summary>
        /// View Logged In Users.
        /// </summary>
        private const int LOGGEDINUSERS = 720000;

        /// <summary>
        /// Fiscal Year Setup.
        /// </summary>
        private const int FISCALYEARSETUPFUNCID = 1202600;

        /// <summary>
        /// Vss Interface Log.
        /// </summary>
        private const int VSSINTERFACELOGFUNCID = 1202700;

        /// <summary>
        /// Document Mapping Func Id.
        /// </summary>
        private const int DOCUMENTMAPPINGFUNCID = 1202800;

        /// <summary>
        /// User Data Mapping Func Id.
        /// </summary>
        private const int USERDATAMAPPINGFUNCID = 1202900;

        /// <summary>
        /// File Mark Mapping Func Id.
        /// </summary>
        private const int FILEMARKMAPPINGFUNCID = 1203000;

        /// <summary>
        /// Policy Search Data Mapping Func Id.
        /// </summary>
        private const int POLICYSEARCHDATAMAPPINGFUNCID = 1203100;

        /// <summary>
        /// FUP File Layout Func Id.
        /// </summary>
        private const int FUPFILELAYOUTFUNCID = 1203200;

        /// <summary>
        /// Tax and Offset Mapping Func Id.
        /// </summary>
        private const int TAXOFFSETMAPPINGFUNCID = 1203300;

        /// <summary>
        /// Rebuild Soundex Values func Id.
        /// </summary>
        private const int REBUILDSOUNDEXVALUESFUNCID = 1203400;

        /// <summary>
        /// Customize RMX Portal Func Id.
        /// </summary>
        private const int CUSTOMIZERMXPORTALFUNCID = 1203500;

        /// <summary>
        /// Reserve Worksheet Func Id.
        /// </summary>
        private const int RESERVEWORKSHEETFUNCID = 1203600;

        /// <summary>
        /// Web Link Setup Func Id.
        /// </summary>
        private const int WEBLINKSETUPFUNCID = 1203700;

        /// <summary>
        /// Froi Option.
        /// </summary>
        private const int FROIOPTIONFUNCID = 1203800;

        /// <summary>
        /// Transaction Type Change.
        /// </summary>
        private const int TRANSACTIONTYPECHANGEFUNCID = 1204000;

        /// <summary>
        /// Auto Mail Merge Setup.
        /// </summary>
        private const int AUTOMAILMERGESETUPFUNCID = 1204100;

        /// <summary>
        /// Admin Schedule List.
        /// </summary>
        private const int ADMINSCHEDULELISTFUNCID = 1204200;

        /// <summary>
        /// User Document FUP Func Id.
        /// </summary>
        private const int USERDOCUMENTFUPFUNCID = 1204300;

        /// <summary>
        /// Transaction Type Change.
        /// </summary>
        private const int TRANSTYPECHANGEFUNCID = 777000;

        /// <summary>
        /// Event.
        /// </summary>
        private const int EVENTFUNCID = 11000;

        /// <summary>
        /// Event search.
        /// </summary>
        private const int EVENTSEARCHFUNCID = 8000002;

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
        /// Gets Utility Menu.
        /// </summary>
        private XDocument UtilitiesMenuDoc
        {
            get
            {
                lock (LockObject)
                {
                    if (this.xDoc is null)
                    {
                        this.xDoc = XDocument.Load(Path.Combine(this.hostingEnv.ContentRootPath, Path.Combine("App_Data", "UXMDIMenu.xml")));
                    }

                    return this.xDoc;
                }
            }
        }

        /// <summary>
        /// Gets Menu List.
        /// </summary>
        /// <param name="hosting">hosting.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <param name="zoneName">The selected zone.</param>
        /// <returns>Menu List.</returns>
        internal MenuList GetMenu(IWebHostEnvironment hosting, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string zoneName)
        {
            MenuList menuList = new MenuList();
            Menu menu = new Menu();
            List<MenuItem> menuItems = new List<MenuItem>();
            SysSettings objSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStringKeys);
            this.hostingEnv = hosting;
            List<XNode> element = this.UtilitiesMenuDoc.Descendants("item").Where(e => e.Attribute("zone") != null &&
            string.Equals(e.Attribute("zone").Value, zoneName, StringComparison.InvariantCultureIgnoreCase)).DescendantNodes().Distinct().ToList();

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
                    item.CssClass = xItem.Attribute("cssClass") != null ? xItem.Attribute("cssClass").Value : string.Empty;
                    item.IsHideSM = Conversion.ConvertStrToBool(xItem.Attribute("isHideSmall")?.Value);
                    this.SetMenuItemProperties(item, xItem);
                    if (string.IsNullOrEmpty(item.Href))
                    {
                        item.SubMenu = new List<MenuItem>();
                        lastMenuItem = item;
                        menuItems.Add(item);
                    }
                    else if (item.SystemName.ToLower().Equals("utilities", StringComparison.InvariantCultureIgnoreCase) && this.IsAllowed(item.SystemModuleName, objSettings, userLogin))
                    {
                        lastMenuItem.SubMenu.Add(item);
                    }
                    else if (item.SystemName.ToLower().Equals("riskmasterux", StringComparison.InvariantCultureIgnoreCase) && this.IsAllowedRiskmasterUX(item.SystemModuleName, userLogin, objSettings))
                    {
                        lastMenuItem.SubMenu.Add(item);
                    }
                    else if (item.SystemName.ToLower().Equals("claims", StringComparison.InvariantCultureIgnoreCase) && this.IsAllowed(item.SystemModuleName, objSettings, userLogin))
                    {
                        lastMenuItem.SubMenu.Add(item);
                    }
                }

                menu.MenuList = menuItems.Where(x => x.SubMenu.Count > 0).ToList();
            }

            menuList.Embedded = menu;

            return menuList;
        }

        /// <summary>
        /// Set Menu Item Properties.
        /// </summary>
        /// <param name="item">Menu Item.</param>
        /// <param name="xItem">XElement.</param>
        private void SetMenuItemProperties(MenuItem item, XElement xItem)
        {
            item.Params = xItem.Attribute("params") != null && !string.IsNullOrEmpty(xItem.Attribute("params").Value) ? xItem.Attribute("params").Value : string.Empty;
        }

        /// <summary>
        /// Is Allowed Permission.
        /// </summary>
        /// <param name="systemModuleName">systemModuleName.</param>
        /// <param name="objSettings">objSettings.</param>
        /// <param name="userLogin">UserLogin.</param>
        /// <returns>Is Allowed.</returns>
        private bool IsAllowed(string systemModuleName, SysSettings objSettings, UserLogin userLogin)
        {
            UtilitiesHelper objHelper = new UtilitiesHelper();
            bool isAllowed = systemModuleName switch
            {
                "claimgc" => objSettings.UseGCLOB && objHelper.GetSecuritySettings(GCFUNCID, 1, userLogin.ClientId, userLogin),
                "claimhc" => objSettings.UseHCLOB && objHelper.GetSecuritySettings(HCFUNCID, 1, userLogin.ClientId, userLogin),
                "claimlc" => objSettings.UseLCLOB && objHelper.GetSecuritySettings(LCFUNCID, 1, userLogin.ClientId, userLogin),
                "claimdi" => objSettings.UseDILOB && objHelper.GetSecuritySettings(DIFUNCID, 1, userLogin.ClientId, userLogin),
                "claimpc" => objSettings.UsePCLOB && objHelper.GetSecuritySettings(PCFUNCID, 1, userLogin.ClientId, userLogin),
                "claimva" => objSettings.UseVALOB && objHelper.GetSecuritySettings(VAFUNCID, 1, userLogin.ClientId, userLogin),
                "claimwc" => objSettings.UseWCLOB && objHelper.GetSecuritySettings(WCFUNCID, 1, userLogin.ClientId, userLogin),
                "paymentparametersetup" => objHelper.GetSecuritySettings(PAYMENTFUNCID, 1, userLogin.ClientId, userLogin),
                "AdministrativeTracking" => objHelper.GetSecuritySettings(ADMINTRACKFUNCID, 1, userLogin.ClientId, userLogin),
                "SysAdministrativeTracking" => objHelper.GetSecuritySettings(SYSTEMADMINTRACKFUNCID, 1, userLogin.ClientId, userLogin),
                "SupplementalData" => objHelper.GetSecuritySettings(SUPPLEMENTALFUNCID, 1, userLogin.ClientId, userLogin),
                "JurisdictionalData" => objHelper.GetSecuritySettings(JURISDICTIONFUNCID, 1, userLogin.ClientId, userLogin),
                "worklossrestrictions" => objHelper.GetSecuritySettings(WORKLOSSID, 1, userLogin.ClientId, userLogin),
                "querydesigner" => objHelper.GetSecuritySettings(QUERYDESIGNER, 1, userLogin.ClientId, userLogin),
                "generalsystemparametersetup" => objHelper.GetSecuritySettings(GSPFUNCID, 1, userLogin.ClientId, userLogin),
                "digital360setup" => objSettings.UseDigital360 && objHelper.GetSecuritySettings(GLOBAL360FUNCID, 1, userLogin.ClientId, userLogin),
                "coderelationships" => objHelper.GetSecuritySettings(CRFUNCID, 1, userLogin.ClientId, userLogin),
                "maintenancemode" => objHelper.GetSecuritySettings(MMFUNCID, 1, userLogin.ClientId, userLogin),
                "leaveplan" => objHelper.GetSecuritySettings(LPFUNCID, 1, userLogin.ClientId, userLogin),
                "holidaysetup" => objHelper.GetSecuritySettings(HOLIDAYSETUPFUNCID, 1, userLogin.ClientId, userLogin),
                "reportaccessrights" => objHelper.GetSecuritySettings(RARFUNCID, 1, userLogin.ClientId, userLogin),
                "nccistatemappings" => objHelper.GetSecuritySettings(NCCIFUNCID, 1, userLogin.ClientId, userLogin),
                "thirdpartysetup" => objHelper.GetSecuritySettings(TPSFUNCID, 1, userLogin.ClientId, userLogin),
                "scripteditor" => objSettings.UseScriptEditor && objHelper.GetSecuritySettings(SCRIPTEDITOR, 1, userLogin.ClientId, userLogin),
                "localization" => objHelper.GetSecuritySettings(LOCALIZATION, 1, userLogin.ClientId, userLogin),
                "autoassignadjustercustomization" => objHelper.GetSecuritySettings(ADJUSTERCUSTOMIZATION, 1, userLogin.ClientId, userLogin),
                "jurispreparerinfo" => objHelper.GetSecuritySettings(JURISPPREPARERFUNCID, 1, userLogin.ClientId, userLogin),
                "flmaxrate" => objHelper.GetSecuritySettings(FLMAXRATEFUNCID, 1, userLogin.ClientId, userLogin),
                "autodiary" => objHelper.GetSecuritySettings(AUTODIARYFUNCID, 1, userLogin.ClientId, userLogin),
                "exchangeratesetup" => objSettings.UseMultiCurrency == -1 && objHelper.GetSecuritySettings(EXCHNAGERATEFUNCID, 1, userLogin.ClientId, userLogin),
                "occurenceparameter" => objHelper.GetSecuritySettings(OPSFUNCID, 1, userLogin.ClientId, userLogin),
                "froipreparerinfo" => objHelper.GetSecuritySettings(FROIPPREPARERFUNCID, 1, userLogin.ClientId, userLogin),
                "claimtypechangeoption" => objHelper.GetSecuritySettings(CLAIMTYPE, 1, userLogin.ClientId, userLogin),
                "autofroiaccordsetup" => objHelper.GetSecuritySettings(AFASFUNCID, 1, userLogin.ClientId, userLogin),
                "claimsactivitylog" => objHelper.GetSecuritySettings(CLAIMSACTIVITYLOGFUNCID, 1, userLogin.ClientId, userLogin),
                "clientinformationsetup" => objHelper.GetSecuritySettings(CLIENTINFORMATIONSETUPFUNCID, 1, userLogin.ClientId, userLogin),
                "diaryutilities" => objHelper.GetSecuritySettings(DIARYUTILITIES, 1, userLogin.ClientId, userLogin),
                "transreservemapping" => objHelper.GetSecuritySettings(TRANSRESERVEMAPPINGFUNCID, 1, userLogin.ClientId, userLogin),
                "checkstubtext" => objHelper.GetSecuritySettings(CHECKSTUBTEXTFUNCID, 1, userLogin.ClientId, userLogin),
                "claimtypevsacordform" => objHelper.GetSecuritySettings(CLAIMTYPEVSACFORMFUNCID, 1, userLogin.ClientId, userLogin),
                "oshareportqueue" => objHelper.GetSecuritySettings(OSHAREPORTFUNCID, 1, userLogin.ClientId, userLogin),
                "iaiabcfunds" => objHelper.GetSecuritySettings(IAIABCFUNDSID, 1, userLogin.ClientId, userLogin),
                "oshaavailablereport" => objHelper.GetSecuritySettings(OSHAAVAILABLEREPORTFUNCID, 1, userLogin.ClientId, userLogin),
                "taskmanager" => objHelper.GetSecuritySettings(TASKMANGERFUNCID, 1, userLogin.ClientId, userLogin),
                "customtasks" => objHelper.GetSecuritySettings(CUSTOMTASKSFUNCID, 1, userLogin.ClientId, userLogin),
                "hippaactivitylog" => objHelper.GetSecuritySettings(HIPPAACTIVITYLOGFUNCID, 1, userLogin.ClientId, userLogin),
                "lssinterfacelog" => objHelper.GetSecuritySettings(LSSINTERFACELOGFUNCID, 1, userLogin.ClientId, userLogin),
                "wctransactionmappings" => objHelper.GetSecuritySettings(WORKERSCOMPTRANSACTIONMAPPINGSFUNCID, 1, userLogin.ClientId, userLogin),
                "policyconfiguration" => objSettings.UsePolicyInterface && objHelper.GetSecuritySettings(POLICYINTERFACESETTINGFUNCID, 1, userLogin.ClientId, userLogin),
                "historytracking" => UtilitiesHelper.GetHistoryTrackingEnabledConfigSetting(userLogin) && objHelper.GetSecuritySettings(HISTORYTRACKINGFUNCID, 1, userLogin.ClientId, userLogin),
                "loggedinuserlist" => objHelper.GetSecuritySettings(LOGGEDINUSERS, 1, userLogin.ClientId, userLogin),
                "FROIOptions" => objHelper.GetSecuritySettings(FROIOPTIONFUNCID, 1, userLogin.ClientId, userLogin),
                "automailmerge" => objHelper.GetSecuritySettings(AUTOMAILMERGESETUPFUNCID, 1, userLogin.ClientId, userLogin),
                "taxoffset" => objHelper.GetSecuritySettings(TAXOFFSETMAPPINGFUNCID, 1, userLogin.ClientId, userLogin),
                "autoassignadjuster" => objHelper.GetSecuritySettings(AUTOASSIGNADJUSTERFNCID, 1, userLogin.ClientId, userLogin),
                "transactiontypechange" => objHelper.GetSecuritySettings(TRANSTYPECHANGEFUNCID, 1, userLogin.ClientId, userLogin),
                "events" => objHelper.GetSecuritySettings(EVENTFUNCID, 0, userLogin.ClientId, userLogin),
                _ => true,
            };
            return isAllowed;
        }

        /// <summary>
        /// Is Allowed Permission Riskmaster UX.
        /// </summary>
        /// <param name="systemModuleName">systemModuleName.</param>
        /// <param name="userLogin">UserLogin.</param>
        /// <param name="objSettings"> System Settings.</param>
        /// <returns>Is Allowed.</returns>
        private bool IsAllowedRiskmasterUX(string systemModuleName, UserLogin userLogin, SysSettings objSettings)
        {
            UtilitiesHelper objHelper = new UtilitiesHelper();
            bool isAllowed = systemModuleName switch
            {
                "mpconfigsetting" =>objHelper.GetSecuritySettings(MOVETRANSACTIONSETUPFUNCID, 0, userLogin.ClientId, userLogin),
                "temporaryaccesslinks" => objHelper.CheckTemporaryAccessLinksList(objSettings, userLogin, TEMPORARYACCESSLINKFUNCID),
                "BillingOptions" => objHelper.CheckBillingOptions(userLogin, BILLINGSYSTEMSETUPFUNCID),
                "PolicyOptions" => objHelper.CheckPolicyManagement(userLogin, POLICYMANAGEMENTSETUPFUNCID),
                "ExecSummConfig" => objHelper.GetSecuritySettings(EXECUTIVESUMMARYFUNCID, 0, userLogin.ClientId, userLogin),
                "chartconfiglist" => objHelper.GetSecuritySettings(CHARTCONFIGURATIONFUNCID, 0, userLogin.ClientId, userLogin),
                "gridconfig" => objHelper.CheckGridSettingPermission(userLogin, VIEWGLOBALGRIDFUNCID, VIEWGRIDCONFIGURATIONFUNCID),
                "gridstates" => objHelper.CheckGridSettingPermission(userLogin, VIEWGLOBALGRIDFUNCID, VIEWGRIDSTATEFUNCID),
                "adjusterTransfer" => objHelper.GetSecuritySettings(ADJUSTERTRANSFERFUNCID, 0, userLogin.ClientId, userLogin),
                "supervisorTransfer" => objHelper.GetSecuritySettings(SUPERVISORTRANSFERFUNCID, 0, userLogin.ClientId, userLogin),
                "TMView" => objHelper.GetSecuritySettings(VIEWTASKMANAGERJOBSFUNCID, 0, userLogin.ClientId, userLogin),
                "TMScheduledView" => objHelper.GetSecuritySettings(VIEWSCHEDULEDSTASKSFUNCID, 0, userLogin.ClientId, userLogin),
                "EntityCleanUp" => objHelper.CheckEntityCleanUpTool(objSettings, ENTITYCLEANUPFUNCID, userLogin),
                "RuleEngineScriptEditor" => objHelper.CheckRuleEnginePermission(objSettings, userLogin, RULEENGINESCRIPTEDITORFUNCID),
                "logfiles" => objHelper.CheckLogFile(userLogin, LOGFILEFUNCID),
                "ruleenginemapping" => objHelper.CheckRuleEnginePermission(objSettings, userLogin, RULEENGINEMMAPPINGFUNCID),
                "RuleEngineConfig" => objHelper.CheckRuleEnginePermission(objSettings, userLogin, RULEENGINECONFIGFUNCID),
                "incidentReport" => objHelper.CheckIncidentReportPermission(userLogin, objSettings, INCIDENTREPORTFUNCID),
                "proceedcalcoptions" => objHelper.CheckProceedCalculationOptionPermission(objSettings, userLogin, PROCEEDCALCULATIONOPTIONFUNCID),
                "FraudScoreSetup" => objHelper.CheckFraudScoreSetupPermission(objSettings, userLogin, FRAUDSCORESETUPFUNCID),
                "UploadConfigSetting" => objHelper.CheckUploadConfigSettingPermission(userLogin, UPLOADCONFIGSETTINGFUNCID),
                "incidentConfig" => objHelper.CheckIncidentConfigPermission(objSettings, userLogin, DATACOLLECTIONACCESSFUNCID),
                "MedicalMgmtSetup" => objHelper.CheckMedicalManagmentSetupPermission(userLogin, objSettings, MEDICALMANAGEMENTSETUPFUNCID),
                "errortracer" => objHelper.CheckErrorTracerPermission(userLogin, ERRORTRACERFUNCID),
                "Tokens" => objHelper.GetSecuritySettings(TOKENFUNCID, 0, userLogin.ClientId, userLogin),
                "CanvasImages" => objHelper.GetSecuritySettings(CANVASIMAGESFUNCID, 0, userLogin.ClientId, userLogin),
                "configsettings" => objHelper.GetSecuritySettings(CONFIGSETTINGSFUNCID, 0, userLogin.ClientId, userLogin),
                "AddressConfiguration" => objHelper.GetSecuritySettings(ADDRESSCONFIGURATIONFUNCID, 0, userLogin.ClientId, userLogin),
                "ColorConfig" => objHelper.GetSecuritySettings(COLORCONFIGFUNCID, 0, userLogin.ClientId, userLogin),
                "PVList" => objHelper.GetSecuritySettings(POWERVIEWFUNCID, 0, userLogin.ClientId, userLogin),
                "GmailSyncSetup" => objHelper.GetSecuritySettings(GMAILSYNCSETUP, 0, userLogin.ClientId, userLogin),
                "signatureupload" => objHelper.GetSecuritySettings(SIGNATUREFUNCID, 0, userLogin.ClientId, userLogin),
                "BRSSettings" => objHelper.BRSPermission(userLogin, objSettings, BRSSETTINGFNCID),
                "BRSFeeTable" => objHelper.BRSPermission(userLogin, objSettings, BRSFEESCHEDULEFNCID),
                "BRSImportSchedule1" => objHelper.BRSPermission(userLogin, objSettings,  BRSIMPORTFEESCHEDULEFNCID),
                "ControlRequest" => objHelper.GetSecuritySettings(CONTROLREQUESTFUNCID, 0, userLogin.ClientId, userLogin),
                "FiscalYearSetup" => objHelper.GetSecuritySettings(FISCALYEARSETUPFUNCID, 0, userLogin.ClientId, userLogin),
                "VSSInterfaceLog" => objHelper.VssInterfaceLogPermission(userLogin, objSettings, VSSINTERFACELOGFUNCID),
                "DocumentMapping" => objHelper.DocumentAndUserDataMappingPermission(userLogin, objSettings, DOCUMENTMAPPINGFUNCID),
                "UserDataMapping" => objHelper.DocumentAndUserDataMappingPermission(userLogin, objSettings, USERDATAMAPPINGFUNCID),
                "UserDataMappingFUP" => objHelper.DocumentAndUserDataMappingPermission(userLogin, objSettings, USERDOCUMENTFUPFUNCID),
                "FileMarkMappings" => objHelper.FileMarkMappingMappingPermission(userLogin, objSettings, FILEMARKMAPPINGFUNCID),
                "PolicySearchDataMapping" => objHelper.PolicySearchDataMappingPermission(userLogin, objSettings, POLICYSEARCHDATAMAPPINGFUNCID),
                "FUPFileLayout" => objHelper.FileMarkMappingMappingPermission(userLogin, objSettings, FUPFILELAYOUTFUNCID),
                "FixSoundexValues" => objHelper.GetSecuritySettings(REBUILDSOUNDEXVALUESFUNCID, 0, userLogin.ClientId, userLogin),
                "CustomizeRMXPortal" => objHelper.GetSecuritySettings(CUSTOMIZERMXPORTALFUNCID, 0, userLogin.ClientId, userLogin),
                "RSWCustomization" => objHelper.GetSecuritySettings(RESERVEWORKSHEETFUNCID, 0, userLogin.ClientId, userLogin),
                "WebLinksSetup" => objHelper.GetSecuritySettings(WEBLINKSETUPFUNCID, 0, userLogin.ClientId, userLogin),
                "adminschedulelist" => objHelper.GetSecuritySettings(ADMINSCHEDULELISTFUNCID, 0, userLogin.ClientId, userLogin),
                "LossCodeMapping" => objSettings.UsePolicyInterface && objHelper.GetSecuritySettings(POLICYINTERFACESETTINGFUNCID, 1, userLogin.ClientId, userLogin),
                "eventsearch" => objHelper.GetSecuritySettings(EVENTSEARCHFUNCID, 0, userLogin.ClientId, userLogin),
                _ => true,
            };
            return isAllowed;
        }
    }
}
