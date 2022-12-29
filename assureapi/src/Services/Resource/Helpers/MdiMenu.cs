// <copyright file="MdiMenu.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Resource.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.XPath;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.Security;
    using Claims.Settings;

    /// <summary>
    /// MdiMenu class.
    /// </summary>
    public class MdiMenu
    {
        private const string DefaultZoneName = "Dashboard";
        private const int RmbRiskmaster = 1;
        private const int RmbUserDoc = 50;
        private const int RmbUserDocView = 51;
        private const int RmbWC = 3000;
        private const int RmbDI = 60000;
        private const int RmbVA = 6000;
        private const int RmbPC = 40000;
        private const int RmbGC = 150;
        private const int RmbEV = 11000;
        private const int RmbHC = 4700000;
        private const int RmoMergeSetup = 10;
        private const int RmoView = 1;
        private const int RmoCreate = 3;
        private const int RmbFunds = 9500;
        private const int RmbFundsTransact = 9650;
        private const int RmbFundsPrintCHK = 10100;
        private const int RmbFundsBnkAcct = 9800;
        private const int RmbFundsVoidChk = 10250;
        private const int RmbFundsUnclearChecks = 10251;
        private const int RmbFundsRecreateCheckFile = 10252;
        private const int RmbFundsResetPrintedCheck = 10253;
        private const int RmbFundsCombinedPayment = 10350;
        private const int RmbFundsCustomPaymentNotification = 10700;
        private const int RmbFundsPaymentNotification = 10800;
        private const int RmbFundsClearChk = 10200;
        private const int RmbFundsAutoChk = 10400;
        private const int RmbFundsAppPayCOV = 10500;
        private const int RmbFundsDeposit = 10650;
        private const int RmbFundsSupApprovePayments = 67000;
        private const int RmbDiary = 19000;
        private const int RmbDiaryHeaderConfig = 19038;
        private const int RmbDiaryCalender = 19039;
        private const int RmaUtilities = 100000;
        private const int RmbVehMaint = 13500;
        private const int RmbPeopMaint = 14000;
        private const int RmbEmpMaint = 14500;
        private const int RmbPhyMaint = 21200;
        private const int RmbStaffMaint = 21300;
        private const int RmbPatientTracking = 21000;
        private const int RmbPolicySystemDownload = 19200;
        private const int RmbReserveApprove = 67001;
        private const int RmCatastropheMaint = 80000;
        private const int RmbLeaveAdministration = 24000;
        private const int RmbPolicyBilling = 1200500180;
        private const int RmbCodes = 16000;
        private const int RmbEntities = 16500;
        private const int RmbOrg = 17000;
        private const int RmbStates = 18000;
        private const int RmbCountries = 38000;
        private const int RmbCovGroup = 1220400300;
        private const int RmbDisPlan = 22000;
        private const int RmbPolMgt = 9000;
        private const int RmbDcc = 359000;
        private const int RmbSm = 358000;
        private const int RmbExecSummaryConf = 350000;
        private const int RmbExecSummaryReports = 350001;
        private const int RmbSearch = 8000000;
        private const int RmbClaimSearch = 8000001;
        private const int RmbEventSearch = 8000002;
        private const int RmbEmployeeSearch = 8000003;
        private const int RmbEntitySearch = 8000004;
        private const int RmbVehicleSearch = 8000005;
        private const int RmbPolicySearch = 8000006;
        private const int RmbPaymentSearch = 8000007;
        private const int RmbPatientSearch = 8000008;
        private const int RmbPhysicianSearch = 8000009;
        private const int RmbLeavePlanSearch = 8000023;
        private const int RmbDriverSearch = 8000025;
        private const int RmbCustomHierarchySearch = 8000028;
        private const int RmbMedStaffSearch = 8000010;
        private const int RmbDisabilityPlanSearch = 8000011;
        private const int RmbAdminTrackingSearch = 8000020;
        private const int RmbEnhPolicySearch = 8000021;
        private const int RmbPropertySearch = 8000012;
        private const int RmbDiarySearch = 8000024;
        private const int RmbCatastropheSearch = 8000026;
        private const int RmbPolMgtGLEnh = 23000;
        private const int RmbPolMgtALEnh = 26000;
        private const int RmbPolMgtWCEnh = 25000;
        private const int RmbPolMgtPCEnh = 42000;
        private const int RmbFinancialSetup = 100001;
        private const int RmaDataVerification = 1600000210;
        private const int RmaMedicalMgmtSetup = 100018;
        private const int RmbAdminTrack = 5000000;
        private const int RmoJurisFormOptions = 4100000;
        private const int RmoFroiOptions = 4000000;
        private const int RmbPropertyMaint = 24500;
        private const int RmbAllowPayeeCheckReview = 10900;
        private const int RmbFundsBlkChkRel = 10810;
        private const int RmbBatches = 1200500197;
        private const int RmoSortmaster = 50000;
        private const int RmoMoveTransaction = 1255;
        private const int RmoMoveTransactionSetup = 100019;
        private const int RmoStandardReport = 300000;
        private const int RmbBI = 300100;
        private const int RmoOshaReport = 300200;
        private const int RmoFroiAcord = 300300;
        private const int RmoErrorTracer = 100013;
        private const int RmoExecSummary = 300400;
        private const int RmoSortmasterReport = 300500;
        private const int RmoDriverMain = 25200;
        private const int RmbWMEmailDet = 89;
        private const int RmbWMEmailDetView = 93;
        private const int RmaTaskManagerViewJobs = 100002;
        private const int RmaTaskManagerOthers = 100003;
        private const int RmoStopPayApproval = 9706;
        private const int RmoStopPayInitiation = 9705;
        private const int RmbAdjTransfer = 1500000201;
        private const int RmbSupTransfer = 1500000202;
        private const int RmbCustom = 1330400500;
        private const int RmoOrgHierarchy = 17000;
        private const int RmbEntity = 16500;
        private const int RmbStaff = 21300;
        private const int RmbPeople = 14000;
        private const int RmbProperty = 24500;
        private const int RmbVehicle = 13500;
        private const int RmbEmployee = 14500;
        private const int RmbDriver = 25200;
        private const int RmbPhysician = 21200;
        private const int UseTheme = 100010;
        private const int UseConfiguration = 100007;
        private const int UseConfigurationSetting = 100011;
        private const int UseSetting = 100006;
        private const int UseGlobalGrid = 100005;
        private const int RmbTempAccess = 33330;
        private const int RmbIncidentAccess = 100050;
        private const int RmbIncidentReport = 100062;
        private const int RmbIncidentDrafts = 160000;
        private const int RmbMEdMgmtReports = 1600000208;
        private const int RmbClientProgMaint = 172000;
        private const int RmbClientProg = 172000;
        private const int RmbClientProgSearch = 8000031;
        private const int RmbBankAccountSearch = 8000032;
        private const int RmbMyPendingTasks = 1700000100;
        private XDocument mDIMenu = null;
        private XDocument objAdminConfDoc = null;
        private XmlDocument xmlDoc;
        private bool blnAllowed = false;
        private bool bIsSMSPermittedUser = false;
        private bool bIsUPSPermittedUser = false;
        private int iEnabledCount = 0;
        private bool bPolicyInterface = false;
        private bool bIsMovePaymentEnabled;
        private bool isCloudDeployed;
        private bool bUseWorkflow = false;
        private bool bUseReserveWorksheet = false;
        private bool bIsGLEnhPolAllowed;
        private bool bIsALEnhPolAllowed;
        private bool bIsPCEnhPolAllowed;
        private bool bIsWCEnhPolAllowed;
        private bool bIsPCEnhPolEnabled;
        private bool bIsWCEnhPolEnabled;
        private bool bIsGLEnhPolEnabled;
        private bool bIsALEnhPolEnabled;
        private bool bIsEnhPolEnabled;
        private bool bIsBillingSysEnabled;
        private int iIsEnhPolOrPolTrack;
        private bool bIsChecked;
        private bool bIsClaimGCEnabled;
        private bool bIsClaimDIEnabled;
        private bool bIsClaimPCEnabled;
        private bool bIsClaimVAEnabled;
        private bool bIsClaimWCEnabled;
        private bool bIsClaimHCEnabled;
        private bool bIsClaimLCEnabled;
        private bool bIsBillingAllowed;
        private bool bIsBatchesAllowed;
        private bool odgEnabled;

        /// <summary>
        /// Removes not-permited items from base MDIMenu.
        /// </summary>
        /// <param name="zoneName">Name of the zone.</param>
        /// <param name="p_iViewId">View Id.</param>
        /// <param name="userLogin">User Login.</param>
        /// <param name="clientId">Client Id.</param>
        /// <returns>Xdocument Data.</returns>
        public XDocument MDISecureMenu(string zoneName, int p_iViewId, UserLogin userLogin, int clientId)
        {
            string sLangCode = userLogin.objUser.NlsCode.ToString();
            RMConfigurator rMConfigurator = new RMConfigurator(userLogin.Configuration);
            SmsPermissions smsPermissions = new SmsPermissions();
            LocalCache localCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin.Configuration, userLogin.ConnectionStrings);
            SysSettings oSettings = null;
            StringBuilder sSQL = null;
            ColLobSettings oColLobSettings = null;
            DbReader objReader = null;
            LocalCache objCache = null;
            this.GetSetCachingData(sLangCode, clientId, rMConfigurator, localCache);
            this.bIsMovePaymentEnabled = userLogin.IsAllowedEx(RmbFundsTransact, RmoMoveTransaction);
            this.isCloudDeployed = Conversion.ConvertStrToBool(RMConfigurationManager.GetAppSetting(userLogin.Configuration, "CloudDeployed").ToLower());
            try
            {
                this.bIsUPSPermittedUser = smsPermissions.IsSMSAndUPSPermittedUser(userLogin.UserId, out this.bIsSMSPermittedUser, userLogin.ClientId, userLogin.ConnectionStrings.RMXSecurity);
                oSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
                oColLobSettings = new ColLobSettings(userLogin.objRiskmasterDatabase.ConnectionString, clientId);
                objCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin.Configuration, userLogin.ConnectionStrings);
                this.SetValueFunction1(userLogin, oSettings);
                this.SetValueFunction2(userLogin, oSettings);
                this.SetValueFunction3(userLogin, oSettings, clientId, smsPermissions, this.bIsSMSPermittedUser);
                this.SetValueFunction4(userLogin);
                this.SetValueFunction5(userLogin, this.isCloudDeployed, clientId);
                this.bIsEnhPolEnabled = smsPermissions.IsEnhPolEnabled(userLogin.objRiskmasterDatabase.ConnectionString, clientId);
                this.bIsBillingSysEnabled = smsPermissions.IsBillingSysEnabled(userLogin.objRiskmasterDatabase.ConnectionString, clientId);
                this.iIsEnhPolOrPolTrack = smsPermissions.CtrEnhPolEnabled4LOBs;
                this.bIsPCEnhPolEnabled = smsPermissions.IsPCPolEnhEnabled;
                this.bIsWCEnhPolEnabled = smsPermissions.IsWCPolEnhEnabled;
                this.bIsGLEnhPolEnabled = smsPermissions.IsGLPolEnhEnabled;
                this.bIsALEnhPolEnabled = smsPermissions.IsALPolEnhEnabled;
                this.bIsChecked = true;
                this.bIsGLEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtGLEnh);
                this.bIsALEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtALEnh);
                this.bIsPCEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtPCEnh);
                this.bIsWCEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtWCEnh);
                this.bIsClaimGCEnabled = oSettings.UseGCLOB;
                this.bIsClaimDIEnabled = oSettings.UseDILOB;
                this.bIsClaimPCEnabled = oSettings.UsePCLOB;
                this.bIsClaimVAEnabled = oSettings.UseVALOB;
                this.bIsClaimWCEnabled = oSettings.UseWCLOB;
                this.bIsClaimHCEnabled = oSettings.UseHCLOB;
                this.bIsClaimLCEnabled = oSettings.UseLCLOB;
                this.bPolicyInterface = oSettings.UsePolicyInterface;
                this.bIsBillingAllowed = userLogin.IsAllowedEx(RmbPolicyBilling);
                this.bIsBatchesAllowed = userLogin.IsAllowedEx(RmbBatches);
                this.MDIRemoveBySysName("policyenh");
                this.SetValueFunction6(oColLobSettings, objCache, userLogin, clientId, oSettings);
                this.SetValueFunction7(oSettings, userLogin);
                this.SetValueFunction8(oSettings, userLogin);
                this.SetValueFunction9();
                this.SetValueFunction10();
                this.SetValueFunction11(userLogin, oSettings);
                this.SetValueFunction12(userLogin, zoneName, clientId, objCache);

                if (userLogin.objRiskmasterDatabase.Status == true)
                {
                    if (!userLogin.IsAllowed(RmbRiskmaster))
                    {
                        this.MDIRemoveBySysName("SearchRoot");
                        this.MDIRemoveBySysName("DiariesRoot");
                        this.MDIRemoveBySysName("MaintenanceRoot");
                        this.MDIRemoveBySysName("UserDocumentsRoot");
                        this.MDIRemoveBySysName("FundsRoot");
                    }

                    if (!userLogin.IsAllowed(RmbUserDoc) && userLogin.IsAllowed(RmbUserDocView))
                    {
                        this.MDIRemoveBySysName("DocumentList");
                        this.MDIRemoveBySysName("DocumentListCommon");
                    }

                    if (!userLogin.IsAllowed(RmbWMEmailDet) && userLogin.IsAllowed(RmbWMEmailDetView))
                    {
                        this.MDIRemoveBySysName("WordMergeEmailDetails");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbPolicySystemDownload);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("policysysdownload");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbReserveApprove);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("Reserves");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbEV);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("events");
                    }

                    string workflowSystem = "workflowSystem";
                    bUseWorkflow = Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE where PARM_NAME = 'USE_WORKFLOW' "), userLogin.ClientId);
                    blnAllowed = userLogin.IsAllowed(RmbMyPendingTasks + RmoView);
                    if (!bUseWorkflow || !blnAllowed)
                    {
                        this.MDIRemoveBySysName(workflowSystem);
                    }
                    else
                    {
                        XElement xElemAgent = this.mDIMenu.Descendants().SingleOrDefault(node => node.Attribute("sysName") != null && workflowSystem.ToLower().Equals((string)node.Attribute("sysName").Value.ToLower()));
                        xElemAgent.SetAttributeValue("href", Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE where PARM_NAME = 'WORKFLOW_URL' ")));
                    }

                    blnAllowed = userLogin.IsAllowed(RmbAdminTrack);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("admintrackinglist");
                        this.MDIRemoveBySysName("sysadmintrackinglist");
                    }

                    blnAllowed = userLogin.IsAllowed(RmoMergeSetup);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("MergeTemplates");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbSearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("SearchRoot");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbClaimSearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("sclaim"); // claim search
                    }

                    blnAllowed = userLogin.IsAllowed(RmbEventSearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("sevent"); // event search
                    }

                    blnAllowed = userLogin.IsAllowed(RmbEmployeeSearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("semployee");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbClientProgSearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("sclientprog");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbBankAccountSearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("sbankaccount");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbCustomHierarchySearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("scustomHierarchy");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbEntitySearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("sentity");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbVehicleSearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("svehicle");
                    }

                    if (bIsEnhPolEnabled)
                    {
                        blnAllowed = userLogin.IsAllowed(RmbEnhPolicySearch);
                        if (!blnAllowed)
                        {
                            this.MDIRemoveBySysName("spolicyenh");
                        }
                    }
                    else
                    {
                        blnAllowed = userLogin.IsAllowed(RmbPolicySearch);
                        if (!blnAllowed)
                        {
                            this.MDIRemoveBySysName("spolicy");
                        }
                    }

                    blnAllowed = userLogin.IsAllowed(RmbPaymentSearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("sfunds");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbPatientSearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("spatient");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbDriverSearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("sdriver");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbPhysicianSearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("sphysician");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbLeavePlanSearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("dleaveplan");
                        this.MDIRemoveBySysName("sleaveplan");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbMedStaffSearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("smedstaff");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbDisabilityPlanSearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("splan");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbAdminTrackingSearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("sat");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbPropertySearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("sproperty");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbDiarySearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("sdiary");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbCatastropheSearch);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("scatastrophe");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbFunds);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("FundsRoot");
                    }
                    else
                    {
                        blnAllowed = userLogin.IsAllowed(RmbFundsTransact);
                        if (!blnAllowed)
                        {
                            this.MDIRemoveBySysName("funds");
                        }

                        blnAllowed = userLogin.IsAllowed(RmbFundsBnkAcct);
                        if (!blnAllowed)
                        {
                            this.MDIRemoveBySysName("bankaccount");
                        }

                        blnAllowed = userLogin.IsAllowed(RmbFundsVoidChk);
                        if (!blnAllowed)
                        {
                            this.MDIRemoveBytitle("Void Checks");
                        }

                        blnAllowed = userLogin.IsAllowed(RmbFundsClearChk);
                        if (!blnAllowed)
                        {
                            this.MDIRemoveBytitle("Mark Checks as Cleared");
                        }

                        blnAllowed = userLogin.IsAllowed(RmbFundsAutoChk);
                        if (!blnAllowed)
                        {
                            this.MDIRemoveBySysName("autoclaimchecks");
                        }

                        blnAllowed = userLogin.IsAllowed(RmbFundsUnclearChecks);
                        if (!blnAllowed)
                        {
                            this.MDIRemoveBytitle("Un-Clear Checks");
                        }

                        blnAllowed = userLogin.IsAllowed(RmbFundsRecreateCheckFile);
                        if (!blnAllowed)
                        {
                            this.MDIRemoveBySysName("ReCreateCheck");
                        }

                        blnAllowed = userLogin.IsAllowed(RmbFundsResetPrintedCheck);
                        if (!blnAllowed)
                        {
                            this.MDIRemoveBySysName("ReSetChecks");
                        }

                        blnAllowed = userLogin.IsAllowed(RmbFundsCombinedPayment);
                        if (!blnAllowed)
                        {
                            this.MDIRemoveBySysName("CombinedPayment");
                        }

                        blnAllowed = userLogin.IsAllowed(RmbFundsPrintCHK);
                        if (!blnAllowed)
                        {
                            this.MDIRemoveBySysName("PrintChecks");
                        }

                        blnAllowed = userLogin.IsAllowed(RmbFundsAppPayCOV);
                        if (!blnAllowed)
                        {
                            this.MDIRemoveBySysName("AddPaymentsToCoverages");
                        }

                        blnAllowed = userLogin.IsAllowed(RmbFundsBlkChkRel);
                        if (!blnAllowed)
                        {
                            this.MDIRemoveBySysName("BulkCheckRelease");
                        }

                        blnAllowed = userLogin.IsAllowed(RmbFundsDeposit);
                        if (!blnAllowed)
                        {
                            this.MDIRemoveBySysName("deposit");
                        }

                        blnAllowed = userLogin.IsAllowed(RmbFundsSupApprovePayments);
                        if (!blnAllowed)
                        {
                            this.MDIRemoveBySysName("trans");
                        }

                        blnAllowed = userLogin.IsAllowed(RmbFundsCustomPaymentNotification);
                        if (!blnAllowed)
                        {
                            this.MDIRemoveBySysName("CustomPaymentNotification");
                        }

                        blnAllowed = userLogin.IsAllowed(RmbFundsPaymentNotification);
                        if (!blnAllowed)
                        {
                            this.MDIRemoveBySysName("StartupPaymentNotification");
                        }
                    }

                    blnAllowed = userLogin.IsAllowed(RmbDiary);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("DiariesRoot");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbDiaryHeaderConfig);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("DiaryConfig");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbDiaryCalender);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("DiaryCalendar");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbAdjTransfer);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("adjusterTransfer");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbSupTransfer);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("supervisorTransfer");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbOrg);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("orghierarchy");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbCustom);
                    if (!blnAllowed || oSettings.EnableCustomHierarchy == 0)
                    {
                        this.MDIRemoveBySysName("customhierarchy");
                    }

                    if (!userLogin.IsAllowed(RmaUtilities) && !userLogin.IsAllowedEx(RmbFinancialSetup) && !userLogin.IsAllowed(RmaTaskManagerOthers) && !userLogin.IsAllowed(RmaTaskManagerViewJobs))
                    {
                        this.MDIRemoveBySysName("UtilitiesRoot");
                    }
                    else if (userLogin.IsAllowed(RmaUtilities))
                    {
                        this.SetValueFunction22(userLogin);
                    }

                    if (!userLogin.IsAllowed(RmbDcc))
                    {
                        this.MDIRemoveBySysName("reports-listing");
                    }

                    if (!userLogin.IsAllowed(RmbSm))
                    {
                        this.MDIRemoveBySysName("smpagerptfields");
                        this.MDIRemoveBySysName("smpageopenreport");
                        this.MDIRemoveBySysName("smpagepostreport");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbVehMaint);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("vehicle");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbPropertyMaint);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("propertyunit");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbPeopMaint);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("people");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbEmpMaint);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("employee");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbClientProgMaint);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("clientprog");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbEntities);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("entitymaint");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbDisPlan);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("plan");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbOrg);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("OrgHierarchyMaintenance");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbStates);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("statemaintenanceentity");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbCountries);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("countymaintenanceentity");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbCovGroup);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("CoverageGroupsMaintenance");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbPolMgt);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("policy");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbStaffMaint);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("staff");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbPhyMaint);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("physician");
                    }

                    blnAllowed = userLogin.IsAllowed(RmbPatientTracking);
                    if (!blnAllowed)
                    {
                        this.MDIRemoveBySysName("patients");
                    }

                    this.blnAllowed = userLogin.IsAllowed(RmoDriverMain);
                    if (!this.blnAllowed)
                    {
                        this.MDIRemoveBySysName("driver");
                    }

                    this.blnAllowed = userLogin.IsAllowed(RmbLeaveAdministration);
                    if (!this.blnAllowed)
                    {
                        this.MDIRemoveBySysName("leaveplan");
                    }

                    if (!userLogin.IsAllowed(RmbPolicyBilling))
                    {
                        this.MDIRemoveBySysName("policybilling");
                    }

                    if (!userLogin.IsAllowed(RmbCodes))
                    {
                        this.MDIRemoveBySysName("TableMaint");
                    }

                    if (!userLogin.IsAllowed(RmCatastropheMaint))
                    {
                        this.MDIRemoveBySysName("catastrophe");
                    }

                    if (!this.CheckIfChildNodesExist("maintenanceroot", "false"))
                    {
                        this.MDIRemoveBySysName("MaintenanceRoot");
                    }

                    if (!userLogin.IsAllowed(RmbExecSummaryReports))
                    {
                        this.MDIRemoveBySysName("ExecSummConfig"); // Admin Executive Summary Configuration
                        this.MDIRemoveBySysName("ExecSummaries");
                    }

                    if (!userLogin.IsAllowed(RmbExecSummaryConf))
                    {
                        this.MDIRemoveBySysName("claimexecsearch");
                        this.MDIRemoveBySysName("eventexecsearch");
                    }

                    if (!userLogin.IsAllowed(RmoFroiOptions))
                    {
                        this.MDIRemoveBySysName("FROIOptions");
                    }

                    if (!userLogin.IsAllowed(RmoJurisFormOptions))
                    {
                        this.MDIRemoveBySysName("JurisOptions");
                    }

                    if (!smsPermissions.IsHistTrackEnabled(userLogin.Configuration))
                    {
                        this.MDIRemoveBySysName("HistorySetUp");
                        this.MDIRemoveBySysName("PurgeHistorySetUp");
                    }
                    else
                    {
                        if (!IsValidDbServer(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.objRiskmasterDatabase.DbType))
                        {
                            this.MDIRemoveBySysName("HistorySetUp");
                            this.MDIRemoveBySysName("PurgeHistorySetUp");
                        }
                    }
                }

                this.objAdminConfDoc = this.GetAdminConfig("customize_custom", clientId, userLogin);
                if (this.objAdminConfDoc == null)
                {
                    this.MDIRemoveBySysName("CustomizeCustom");
                }
                else
                {
                    this.MDISearchRemoveBySysName("//SecuritySetting/ChangeDatabase", "status");
                    this.MDISearchRemoveBySysName("//SecuritySetting/ChangePassword", "ChangePassword");
                    this.MDISearchRemoveBySysName("//SpecialSettings/Show_Maintenance", "maint");
                }

                if (p_iViewId != 0)
                {
                    this.ApplyPowerViewPermissions(p_iViewId, userLogin.objRiskmasterDatabase.DataSourceId, clientId, userLogin);
                }

                this.objAdminConfDoc = this.GetAdminConfig("customize_settings", clientId, userLogin);
                if (this.objAdminConfDoc == null)
                {
                    this.MDIRemoveBySysName("CustomizeSettings");
                }
                else
                {
                    this.MDISearchRemoveBySysName("//Buttons/Document", "DocumentRoot");
                    this.MDISearchRemoveBySysName("//Buttons/Search", "SearchRoot");
                    this.MDISearchRemoveBySysName("//Buttons/File", "UserDocumentsRoot");
                    this.MDISearchRemoveBySysName("//Buttons/Diary", "DiariesRoot");
                    this.MDISearchRemoveBySysName("//Buttons/Report", "ReportsRoot");
                }

                this.objAdminConfDoc = this.GetAdminConfig("customize_search", clientId, userLogin);
                if (this.objAdminConfDoc == null)
                {
                    this.MDIRemoveBySysName("CustomizeSearch");
                }
                else
                {
                    this.MDISearchRemoveBySysName("//Search/Catastrophe", "catastrophe"); // added for MITS 36415 by aaggarwal29 to handle catastrophe search through customization Menu
                    this.MDISearchRemoveBySysName("//Search/Claim", "sclaim");
                    this.MDISearchRemoveBySysName("//Search/Event", "sevent");
                    this.MDISearchRemoveBySysName("//Search/Employee", "semployees");
                    this.MDISearchRemoveBySysName("//Search/Entity", "sentity");
                    this.MDISearchRemoveBySysName("//Search/Vehicle", "svehicle");

                    if (this.bIsEnhPolEnabled)
                    {
                        this.MDISearchRemoveBySysName("//Search/Policy", "spolicyenh");
                    }
                    else
                    {
                        this.MDISearchRemoveBySysName("//Search/Policy", "spolicy");
                    }

                    this.MDISearchRemoveBySysName("//Search/Fund", "sfunds");
                    this.MDISearchRemoveBySysName("//Search/Patient", "spatients");
                    this.MDISearchRemoveBySysName("//Search/Driver", "sdriver");
                    this.MDISearchRemoveBySysName("//Search/Physician", "sphysicians");
                    this.MDISearchRemoveBySysName("//Search/AdminTrack", "sat");
                    this.MDISearchRemoveBySysName("//Search/MedStaff", "sstaffs");
                    this.MDISearchRemoveBySysName("//Search/DisPlan", "splan");
                    this.MDISearchRemoveBySysName("//Search/LeavePlan", "sleaveplan");
                    this.MDISearchRemoveBySysName("//Search/LeavePlan", "dleaveplan");
                    this.MDISearchRemoveBySysName("//Search/Property", "sproperty");
                    this.MDISearchRemoveBySysName("//Search/Diary", "sdiary");
                    this.MDISearchRemoveBySysName("//Search/OrgHierarchy", "sorghierarchyentity");
                }

                this.objAdminConfDoc = this.GetAdminConfig("customize_reports", clientId, userLogin);
                if (this.objAdminConfDoc == null)
                {
                    this.MDIRemoveBySysName("CustomizeReports");
                }
                else
                {
                    this.MDIUpdateTitle("//ReportMenu/BILabel/@title", "//ReportMenu/BILabel/@default", "BISRedirect");
                    this.MDIUpdateTitle("//ReportMenu/ReportLabel/@title", "//ReportMenu/ReportLabel/@default", "StdReportsQueue");
                    this.MDIUpdateTitle("//ReportMenu/SMLabel/@title", "//ReportMenu/SMLabel/@default", "StdReportsDesigners");
                    this.MDIUpdateTitle("//ReportMenu/ExecSummLabel/@title", "//ReportMenu/ExecSummLabel/@default", "ExecSummaries");
                    this.MDIUpdateTitle("//ReportMenu/OtherLabel/@title", "//ReportMenu/OtherLabel/@default", "OtherReports");
                    this.MDIUpdateTitle("//ReportMenu/OtherLabel/DCCLabel/@title", "//ReportMenu/OtherLabel/DCCLabel/@default", "reports-listing");
                    this.MDISearchForValueRemoveBySysName("//ReportMenu/BILabel", "BISRedirect");
                    this.MDISearchForValueRemoveBySysName("//ReportMenu/ReportLabel", "StdReportsQueue");
                    this.MDISearchRemoveBySysName("//ReportMenu/ReportLabel/AvlReports", "smreportsel");
                    this.MDISearchRemoveBySysName("//ReportMenu/ReportLabel/JobQueue", "smrepqueue");
                    this.MDISearchRemoveBySysName("//ReportMenu/ReportLabel/DeleteReport", "smreportdelete");
                    this.MDISearchRemoveBySysName("//ReportMenu/ReportLabel/ScheduleReport", "schedulereport");
                    this.MDISearchRemoveBySysName("//ReportMenu/ReportLabel/ViewSchedReport", "schedulelist");
                    this.MDISearchForValueRemoveBySysName("//ReportMenu/SMLabel", "StdReportsDesigners");
                    this.MDISearchRemoveBySysName("//ReportMenu/SMLabel/Designer", "rptfields");
                    this.MDISearchRemoveBySysName("//ReportMenu/SMLabel/DraftReport", "openreport");
                    this.MDISearchRemoveBySysName("//ReportMenu/SMLabel/PostDraftRpt", "postreport");
                    this.MDISearchRemoveBySysName("//ReportMenu/ReportLabel/NewReport", "smpostreport");
                    this.MDISearchForValueRemoveBySysName("//ReportMenu/ExecSummLabel", "ExecSummaries");
                    this.MDISearchRemoveBySysName("//ReportMenu/ExecSummLabel/Configuration", "ExecSummConfig");
                    this.MDISearchRemoveBySysName("//ReportMenu/ExecSummLabel/Claim", "sclaimexesumm");
                    this.MDISearchRemoveBySysName("//ReportMenu/ExecSummLabel/Event", "seventexesumm");
                    this.MDISearchRemoveBySysName("//ReportMenu/OtherLabel/DCCLabel", "reports-listing");
                    this.MDISearchForValueRemoveBySysName("//ReportMenu/OtherLabel", "OtherReports");
                    this.MDISearchRemoveBySysName("//ReportMenu/OtherLabel/OSHA300", "postosha300");
                    this.MDISearchRemoveBySysName("//ReportMenu/OtherLabel/OSHA301", "postosha301");
                    this.MDISearchRemoveBySysName("//ReportMenu/OtherLabel/OSHA300A", "postosha300A");
                    this.MDISearchRemoveBySysName("//ReportMenu/OtherLabel/OSHASharpsLog", "postoshasharps");
                    this.MDISearchRemoveBySysName("//ReportMenu/OtherLabel/DCCLabel", "reports-listing");
                }

                this.objAdminConfDoc = this.GetAdminConfig("customize_custom", clientId, userLogin);
                if (this.objAdminConfDoc == null)
                {
                    this.MDIRemoveBySysName("CustomizeCustom");
                }
                else
                {
                    this.MDISearchRemoveBySysName("//RMAdminSettings/SecuritySetting/ChangeDatabase", "ChangeDatabase");
                    this.MDISearchRemoveBySysName("//RMAdminSettings/SecuritySetting/ChangePassword", "ChangePassword");
                    this.MDISearchRemoveBySysName("//RMAdminSettings/SpecialSettings/Show_FundsTransactions", "funds");
                    this.MDISearchRemoveBySysName("//RMAdminSettings/SpecialSettings/Show_AutoCheck", "autoclaimchecks");
                    this.MDISearchRemoveBySysName("//RMAdminSettings/SpecialSettings/Show_Maintenance", "MaintenanceRoot");
                }

                if (!oSettings.UseImgRight)
                {
                    this.MDIRemoveBySysName("DocumentMapping");
                    this.MDIRemoveBySysName("UserDataMapping");
                }

                if (!oSettings.UseImgRightWebService)
                {
                    this.MDIRemoveBySysName("FUPFileLayout");
                    this.MDIRemoveBytitle("Userdata - FUP");
                    this.MDIRemoveBySysName("FileMarkMappings");
                }

                if (!bIsMovePaymentEnabled)
                {
                    this.MDIRemoveBySysName("movepaymentadmin");
                }

                if (!userLogin.IsAllowedEx(RmoMoveTransactionSetup))
                {
                    this.MDIRemoveBySysName("mpconfigsetting");
                }

                if (!this.CheckIfChildNodesExist("userdocumentsroot", "false", "maintenance"))
                {
                    this.mDIMenu.Descendants().Where(node => node.Attribute("sysName") != null && node.Attribute("sysName").Value.ToLower() == "userdocumentsroot" && node.Attribute("zone").Value.ToLower() == "maintenance").Remove();
                }

                IEnumerable<XElement> query = from c in this.mDIMenu.Descendants()
                                              where c.Attribute("sysName") != null && c.Attribute("sysName").Value.ToLower() == "security"
                                              select c;
                XElement el = query.FirstOrDefault();
                if (el != null && !el.HasElements)
                {
                    el.Remove();
                }

                query = from c in this.mDIMenu.Descendants()
                        where c.Attribute("sysName") != null && c.Attribute("sysName").Value.ToLower() == "weblinks"
                        select c;
                el = query.FirstOrDefault();
                Tuple<string, string, string, string, string, string> parametes;
                if (el != null)
                {
                    sSQL = new StringBuilder(" SELECT SYS_SETTINGS.ITEM,SYS_SETTINGS.ROW_ID  FROM WEB_LINKS_PERMISSION,SYS_SETTINGS ");
                    sSQL.AppendFormat("WHERE USER_ID in " + "({0} ,0)", userLogin.UserId);
                    sSQL.Append("AND  SYS_SETTINGS.ROW_ID = WEB_LINKS_PERMISSION.ROW_ID ");
                    sSQL.Append("ORDER BY UPPER(SYS_SETTINGS.ITEM)  ASC");
                    using (DbReader dbRdr = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString()))
                    {
                        while (dbRdr.Read())
                        {
                            string sValue = dbRdr.GetString("ITEM");
                            int irowid = dbRdr.GetInt32("ROW_ID");
                            parametes = Tuple.Create(sValue, "/riskmasterux/claims/#/riskmasterapi/Weblinknavigate/" + irowid, "True", "True", "weblink", string.Empty);
                            this.AddNodes(el, true, irowid, parametes);
                        }
                    }
                }

                if (!zoneName.Equals("all"))
                {
                    this.mDIMenu.Descendants("item").Where(node => !object.ReferenceEquals(node.Attribute("zone"), null) && !zoneName.ToUpper().Equals(node.Attribute("zone").Value, StringComparison.InvariantCultureIgnoreCase)).Remove();
                }

                this.AddNodeTitleinMdiMenu(this.mDIMenu.XPathSelectElements("MDIMenu/item"), clientId, userLogin.objUser.NlsCode.ToString());
                return this.mDIMenu;
            }
            catch
            {
                throw;
            }
            finally
            {
                oSettings = null;
                if (oColLobSettings != null)
                {
                    oColLobSettings = null;
                }

                if (objCache != null)
                {
                    objCache = null;
                }

                if (objReader != null)
                {
                    objReader.Close();
                }
            }
        }

        /// <summary>
        /// Method will used to check whether Billing Options can be shown or not.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <returns>Show Billing Options screen.</returns>
        public bool CheckBillingOptions(UserLogin userLogin)
        {
            SmsPermissions smsPermissions = new SmsPermissions();
            bool isBillingSysEnabled = smsPermissions.IsBillingSysEnabled(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId);
            int isEnhPolOrPolTrack = smsPermissions.CtrEnhPolEnabled4LOBs;
            bool isPCEnhPolEnabled = smsPermissions.IsPCPolEnhEnabled;
            bool isWCEnhPolEnabled = smsPermissions.IsWCPolEnhEnabled;
            bool isGLEnhPolEnabled = smsPermissions.IsGLPolEnhEnabled;
            bool isALEnhPolEnabled = smsPermissions.IsALPolEnhEnabled;
            bool isGLEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtGLEnh);
            bool isALEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtALEnh);
            bool isPCEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtPCEnh);
            bool isWCEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtWCEnh);
            if (!isALEnhPolAllowed && !isGLEnhPolAllowed && !isPCEnhPolAllowed && !isWCEnhPolAllowed)
            {
                return false;
            }
            else
            {
                if (isEnhPolOrPolTrack == 0)
                {
                    return false;
                }
                else if (!userLogin.IsAllowedEx(RmbPolicyBilling) || !isBillingSysEnabled)
                {
                    return false;
                }
            }

            if ((!isPCEnhPolAllowed || !isPCEnhPolEnabled) && (!isWCEnhPolAllowed || !isWCEnhPolEnabled) && (!isALEnhPolAllowed || !isALEnhPolEnabled) &&
               (!isGLEnhPolAllowed || !isGLEnhPolEnabled))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Method will used to check whether Entity Cleanup Tool.
        /// </summary>
        /// <param name="oSettings">Sys Settings.</param>
        /// <returns>Entity Cleanup Tool.</returns>
        public bool CheckEntityCleanUpTool(SysSettings oSettings)
        {
            return oSettings.UseEntityCleanupTool;
        }

        /// <summary>
        /// Method will used to check whether Rule Engine.
        /// </summary>
        /// <param name="oSettings">Sys Settings.</param>
        /// <returns>Rule Engine.</returns>
        public bool CheckRuleEnginePermission(SysSettings oSettings)
        {
            return oSettings.UseRuleEngine;
        }

        /// <summary>
        /// Method will Proceed Calculation option Permission.
        /// </summary>
        /// <param name="oSettings">Sys Settings.</param>
        /// <returns>Permission.</returns>
        public bool CheckProceedCalculationOptionPermission(SysSettings oSettings)
        {
            return oSettings.UseLCLOB;
        }

        /// <summary>
        /// Method will FraudScore Setup Permission.
        /// </summary>
        /// <param name="oSettings">Sys Settings.</param>
        /// <returns>Permission.</returns>
        public bool CheckFraudScoreSetupPermission(SysSettings oSettings)
        {
            return Conversion.ConvertStrToBool(oSettings.EnableFAS.ToString());
        }

        /// <summary>
        /// Method will used to check Incident Report Permission.
        /// </summary>
        /// <param name="userLogin">User Login.</param>
        /// <param name="oSettings">Sys Settings.</param>
        /// <param name="rmbIncidentReport">Rmb Incident Report.</param>
        /// <returns>Rule Engine.</returns>
        public bool CheckIncidentReportPermission(UserLogin userLogin, SysSettings oSettings, int rmbIncidentReport)
        {
            if (oSettings.UseIncidentCollection == 0 || !userLogin.IsAllowedEx(rmbIncidentReport))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Method will used to check Incident Config Permission.
        /// </summary>
        /// <param name="oSettings">Sys Settings.</param>
        /// <param name="userLogin">User Login.</param>
        /// <param name="rmbIncidentAccess">Rmb Incident Report.</param>
        /// <returns>Rule Engine.</returns>
        public bool CheckIncidentConfigPermission(SysSettings oSettings, UserLogin userLogin, int rmbIncidentAccess)
        {
            if (oSettings.UseIncidentCollection == 0 || !userLogin.IsAllowedEx(rmbIncidentAccess))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Method will used to return whether log file screen permission.
        /// </summary>
        /// <param name="userLogin">User Login.</param>
        /// <param name="authToken">Auth Token.</param>
        /// <returns>Log file screen.</returns>
        public bool CheckLogFile(UserLogin userLogin, string authToken)
        {
            if (!Conversion.ConvertStrToBool(RMConfigurationManager.GetAppSetting(userLogin.Configuration, "CloudDeployed", userLogin.ClientId, userLogin.objUser.NlsCode, authToken).ToLower()) || RMConfigurationManager.GetAppSetting(userLogin.Configuration, "loggerName", userLogin.ClientId, userLogin.objUser.NlsCode, authToken).ToLower() != "filelog")
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Method will used to return Upload Config Setting Permission.
        /// </summary>
        /// <param name="userLogin">User Login.</param>
        /// <param name="authToken">Auth Token.</param>
        /// <returns>Log file screen.</returns>
        public bool CheckUploadConfigSettingPermission(UserLogin userLogin, string authToken)
        {
            return Conversion.ConvertStrToBool(RMConfigurationManager.GetAppSetting(userLogin.Configuration, "CloudDeployed", userLogin.ClientId, userLogin.objUser.NlsCode, authToken).ToLower());
        }

        /// <summary>
        /// Method will used to check whether Policy Management can be shown or not.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <returns>Show Policy Management screen.</returns>
        public bool CheckPolicyManagement(UserLogin userLogin)
        {
            SmsPermissions smsPermissions = new SmsPermissions();
            int isEnhPolOrPolTrack = smsPermissions.CtrEnhPolEnabled4LOBs;
            bool isPCEnhPolEnabled = smsPermissions.IsPCPolEnhEnabled;
            bool isWCEnhPolEnabled = smsPermissions.IsWCPolEnhEnabled;
            bool isGLEnhPolEnabled = smsPermissions.IsGLPolEnhEnabled;
            bool isALEnhPolEnabled = smsPermissions.IsALPolEnhEnabled;
            bool isGLEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtGLEnh);
            bool isALEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtALEnh);
            bool isPCEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtPCEnh);
            bool isWCEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtWCEnh);
            if (!isALEnhPolAllowed && !isGLEnhPolAllowed && !isPCEnhPolAllowed && !isWCEnhPolAllowed)
            {
                return false;
            }
            else if (isEnhPolOrPolTrack == 0)
            {
                return false;
            }

            if ((!isPCEnhPolAllowed || !isPCEnhPolEnabled) && (!isWCEnhPolAllowed || !isWCEnhPolEnabled) && (!isALEnhPolAllowed || !isALEnhPolEnabled) &&
                (!isGLEnhPolAllowed || !isGLEnhPolEnabled))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Method will be used to get user Preference Zone.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <returns>saved zone name.</returns>
        public string GetUserPreferenceZone(UserLogin userLogin)
        {
            XmlDocument userPrefXML;
            string zoneName = DefaultZoneName;
            string xml;
            XmlElement xmlElem;
            XmlDocument prefXml;
            XmlElement xmlNewElem;
            DbConnection dbConn;
            DbCommand dbCommand;
            int tempUserId;
            try
            {
                prefXml = new XmlDocument();
                dbConn = DbFactory.GetDbConnection(userLogin.objRiskmasterDatabase.ConnectionString);
                dbConn.Open();
                dbCommand = dbConn.CreateCommand();
                xml = this.GetUserPrefXml(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.UserId, out tempUserId);
                if (string.Compare(xml, string.Empty, true) != 0)
                {
                    try
                    {
                        prefXml.LoadXml(xml);
                    }
                    catch
                    {
                        xml = string.Empty;
                    }
                }

                if (xml != string.Empty)
                {
                    xmlElem = (XmlElement)prefXml.SelectSingleNode("//UserPrefZone");
                    if (xmlElem != null)
                    {
                        zoneName = xmlElem.GetAttribute("value");
                        xmlElem.SetAttribute("value", zoneName);
                    }
                    else
                    {
                        xmlElem = (XmlElement)prefXml.SelectSingleNode("setting");
                        xmlNewElem = (XmlElement)prefXml.ImportNode(this.GetNewElement("UserPrefZone"), true);
                        xmlNewElem.SetAttribute("value", zoneName);
                        xmlElem.AppendChild(xmlNewElem);
                    }

                    xml = prefXml.InnerXml;
                    this.UpdateUserPrefXML(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.UserId, xml);
                }
                else if (string.IsNullOrEmpty(xml) && tempUserId > 0)
                {
                    userPrefXML = new XmlDocument();
                    this.CreateUserPreferXML(userPrefXML);
                    xml = userPrefXML.InnerXml.ToString();
                    this.UpdateUserPrefXML(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.UserId, xml);
                }
                else
                {
                    userPrefXML = new XmlDocument();
                    this.CreateUserPreferXML(userPrefXML);
                    xml = userPrefXML.InnerXml.ToString();
                    this.InsertUserPrefXML(userLogin.objRiskmasterDatabase.ConnectionString, xml, userLogin.UserId);
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            return zoneName;
        }

        /// <summary>
        /// Determines whether or not the specified SQL Server platform
        /// is  SQL Server 2008 or onwars Enterprise,Devloper or Evaluation.
        /// </summary>
        /// <param name="strConnString">string containing the database connection string.</param>
        /// <param name="dbType"> DB Type.</param>
        /// <returns>boolean indicating whether or not the database is a version
        /// SQL Server 2008 or onwards with Enterprise,Devloper or Evaluation.  </returns>
        private static bool IsValidDbServer(string strConnString, eDatabaseType dbType)
        {
            double dblDbVersion = 0.0;
            bool blnIsValidDbServer = false;
            bool blnParsed = false;
            bool bValidEdition = false;
            double sQL_DB_VERSION;
            string sSqlEdition;
            string strSQL;
            string sRegEx = @"((^(?<VERSION>\d*\.\d*)\.?\d*\.?\d*)|( +(?<VERSION>\d*\.\d*)\.?\d*\.?\d*))";
            if (dbType == eDatabaseType.DBMS_IS_ORACLE)
            {
                sQL_DB_VERSION = 10.2;

                strSQL = "SELECT BANNER AS DBVERSION FROM V$VERSION WHERE UPPER(BANNER) LIKE 'ORACLE%'";
            }
            else
            {
                sQL_DB_VERSION = 10.0;
                strSQL = "SELECT SERVERPROPERTY('productversion')AS DBVERSION, SERVERPROPERTY ('edition') AS EDITION";
            }

            using (DbReader dbRdr = DbFactory.GetDbReader(strConnString, strSQL))
            {
                if (dbRdr.Read())
                {
                    string sVersion = dbRdr.GetValue("DBVERSION").ToString();
                    Match match = Regex.Match(sVersion, sRegEx);
                    if (match.Success)
                    {
                        blnParsed = double.TryParse(match.Groups["VERSION"].Value, out dblDbVersion);
                    }

                    if (dbType == eDatabaseType.DBMS_IS_ORACLE)
                    {
                        bValidEdition = true;
                    }
                    else
                    {
                        sSqlEdition = dbRdr.GetString("EDITION").ToLower();
                        bValidEdition = sSqlEdition.Contains("enterprise") || sSqlEdition.Contains("developer") || sSqlEdition.Contains("evaluation");
                    }

                    if (blnParsed && (dblDbVersion >= sQL_DB_VERSION) && bValidEdition)
                    {
                        blnIsValidDbServer = true;
                    }
                }
            }

            return blnIsValidDbServer;
        }

        /// <summary>
        /// Method to return user pref xml.
        /// </summary>
        /// <param name="connectionstring">Connection String.</param>
        /// <param name="userID">User Id Parameter.</param>
        /// <param name="tempUserId">Temp User Id Parameter.</param>
        /// <returns>returns string xml user preference.</returns>
        private string GetUserPrefXml(string connectionstring, long userID, out int tempUserId)
        {
            string xml = string.Empty;
            int userId = 0;
            try
            {
                string sql = "SELECT USER_ID, PREF_XML FROM USER_PREF_XML WHERE USER_ID=" + userID;
                using (DbReader reader = DbFactory.ExecuteReader(connectionstring, sql))
                {
                    while (reader.Read())
                    {
                        userId = reader.GetInt32("USER_ID");
                        xml = reader.GetString("PREF_XML");
                    }
                }

                tempUserId = userId;
                return xml;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Creats a new XMLElement with the nodename passed as parameter.
        /// </summary>
        /// <param name="nodeName">Node Name.</param>
        /// <returns>XML element to be added in the DOM.</returns>
        private XmlElement GetNewElement(string nodeName)
        {
            this.xmlDoc = new XmlDocument();
            return this.xmlDoc.CreateElement(nodeName);
        }

        /// <summary>
        /// Method to update user pref xml.
        /// </summary>
        /// <param name="connstring">Connection string.</param>
        /// <param name="userID">User id.</param>
        /// <param name="xml">xml string.</param>
        private void UpdateUserPrefXML(string connstring, long userID, string xml)
        {
            try
            {
                using (DbConnection objConn = DbFactory.GetDbConnection(connstring))
                {
                    objConn.Open();
                    using (DbCommand objCommand = objConn.CreateCommand())
                    {
                        string sQL = "UPDATE USER_PREF_XML SET PREF_XML=~PXML~ WHERE USER_ID=" + userID;
                        objCommand.Parameters.Clear();
                        DbParameter objParam = objCommand.CreateParameter();
                        objParam.Direction = ParameterDirection.Input;
                        objParam.Value = xml;
                        objParam.ParameterName = "PXML";
                        objParam.SourceColumn = "PREF_XML";
                        objCommand.Parameters.Add(objParam);
                        objCommand.CommandText = sQL;
                        objCommand.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to insert user pref xml.
        /// </summary>
        /// <param name="connstring">Conn string.</param>
        /// <param name="xml">Xml.</param>
        /// <param name="userID">User ID.</param>
        private void InsertUserPrefXML(string connstring, string xml, long userID)
        {
            try
            {
                using (DbConnection objConn = DbFactory.GetDbConnection(connstring))
                {
                    objConn.Open();
                    using (DbCommand objCommand = objConn.CreateCommand())
                    {
                        string sQL = "INSERT INTO USER_PREF_XML(USER_ID,PREF_XML) VALUES(" + userID + ", ~PXML~)";
                        objCommand.Parameters.Clear();
                        DbParameter objParam = objCommand.CreateParameter();
                        objParam.Direction = ParameterDirection.Input;
                        objParam.Value = xml;
                        objParam.ParameterName = "PXML";
                        objParam.SourceColumn = "PREF_XML";
                        objCommand.Parameters.Add(objParam);
                        objCommand.CommandText = sQL;
                        objCommand.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Create default xml for User Preference.
        /// </summary>
        /// <param name="userPrefXML">user preference xml.</param>
        private void CreateUserPreferXML(XmlDocument userPrefXML)
        {
            XmlElement tempNode;
            XmlElement parentNode;
            try
            {
                // Create setting node if Not present.
                tempNode = (XmlElement)userPrefXML.SelectSingleNode("/setting");
                if (tempNode == null)
                {
                    tempNode = userPrefXML.CreateElement("setting");
                    userPrefXML.AppendChild(tempNode);
                }

                tempNode = (XmlElement)userPrefXML.SelectSingleNode("//UserPrefZone");
                if (tempNode == null)
                {
                    parentNode = (XmlElement)userPrefXML.SelectSingleNode("/setting");
                    tempNode = userPrefXML.CreateElement("UserPrefZone");
                    tempNode.SetAttribute("value", DefaultZoneName);
                    parentNode.AppendChild(tempNode);
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                tempNode = null;
                parentNode = null;
            }
        }

        /// <summary>
        /// Method to insert user pref xml.
        /// </summary>
        /// <param name="objElements">Object Elements.</param>
        /// <param name="clientId">Client Id.</param>
        /// <param name="langCode">Language Code.</param>
        private void AddNodeTitleinMdiMenu(IEnumerable<XElement> objElements, int clientId, string langCode)
        {
            foreach (XElement element in objElements)
            {
                string sKeyValue = string.Empty;
                if (element.HasAttributes && (element.Attribute("title") != null) && (element.Attribute("sysName") != null))
                {
                    try
                    {
                        sKeyValue = Globalization.GetString("uxmdimenu." + element.Attribute("sysName").Value, clientId, langCode);
                        if (!(string.IsNullOrEmpty(sKeyValue) || sKeyValue.Contains("BlankKey")))
                        {
                            element.Attribute("title").Value = sKeyValue;
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }

                if (element.HasElements)
                {
                    this.AddNodeTitleinMdiMenu(element.Elements(), clientId, langCode);
                }
            }
        }

        /// <summary>
        /// To add Item at runtime.
        /// </summary>
        /// <author>Amitosh.</author>
        /// <param name="p_objParentNode">Obj Parent Node.</param>
        /// <param name="p_bTaregtFrame">Target Frame.</param>
        /// <param name="p_iRecordID">Record Id.</param>
        /// <param name="parameters">Paramters.</param>
        private void AddNodes(XElement p_objParentNode, bool p_bTaregtFrame, int p_iRecordID, Tuple<string, string, string, string, string, string> parameters)
        {
            string sElement;
            string p_sTitle = parameters.Item1;
            string p_sLocalPath = parameters.Item2;
            string p_sVisible = parameters.Item3;
            string p_sActive = parameters.Item4;
            string p_sSysName = parameters.Item5;
            string p_sParam = parameters.Item6;

            if (p_bTaregtFrame)
            {
                sElement = "<item title=\"" + p_sTitle + "\" visible=\"" + p_sVisible + "\" active=\"" + p_sActive + "\" sysName=\"" + p_sSysName + "\"  recordId=\"" + p_iRecordID + "\" href=\"" + p_sLocalPath + "\" params=\"" + p_sParam + "\" targetFrame=\"_blank\" />";
            }
            else
            {
                sElement = "<item title=\"" + p_sTitle + "\" visible=\"" + p_sVisible + "\" active=\"" + p_sActive + "\" sysName=\"" + p_sSysName + "\" recordId=\"" + p_iRecordID + "\" href=\"" + p_sLocalPath + "\" params=\"" + p_sParam + "/>";
            }

            XElement sElem = XElement.Parse(@sElement);
            p_objParentNode.Add(sElem);
        }

        /// <summary>
        /// Added new method as part of MITS 28152
        /// This method searches by a particular node name. It further checks by attribute value
        /// and evaluates if any child node exists or not.
        /// </summary>
        /// <param name="p_sNodeSearchName">gives the sysname of the node to be searched.</param>
        /// <param name="p_sAttributeValue">gives the attribute value of the child node to be checked.</param>
        /// <param name="zone">zone Parameter.</param>
        /// <returns>true if child node exists else false.</returns>
        private bool CheckIfChildNodesExist(string p_sNodeSearchName, string p_sAttributeValue, string zone = null)
        {
            try
            {
                XElement xEObjParent, xEObjChild;
                IEnumerable<XElement> query = default(IEnumerable<XElement>);
                if (!string.IsNullOrEmpty(zone))
                {
                    query = from c in this.mDIMenu.Descendants()
                            where (c.Attribute("sysName") != null && c.Attribute("sysName").Value.ToLower() == p_sNodeSearchName) && (c.Attribute("zone") != null && c.Attribute("zone").Value.ToLower() == zone)
                            select c;
                    xEObjParent = query.FirstOrDefault();
                }
                else
                {
                    query = from c in this.mDIMenu.Descendants()
                            where c.Attribute("sysName") != null && c.Attribute("sysName").Value.ToLower() == p_sNodeSearchName
                            select c;
                    xEObjParent = query.FirstOrDefault();
                }

                if (xEObjParent != null)
                {
                    query = from d in xEObjParent.Descendants()
                            where d.Attribute("sysName") != null && d.Attribute("visible").Value.ToLower() != p_sAttributeValue
                            select d;
                    xEObjChild = query.FirstOrDefault();
                    if (xEObjChild != null)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return true;
                }
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// MDI Remove By SysName.
        /// </summary>
        /// <param name="sysName">sys Name.</param>
        private void MDIRemoveBySysName(string sysName)
        {
            try
            {
                this.mDIMenu.Descendants().Where(node => node.Attribute("sysName") != null && sysName.ToLower().Equals((string)node.Attribute("sysName").Value.ToLower())).Remove();
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// MDIs the remove bytitle.
        /// </summary>
        /// <param name="title">The title.</param>
        /// <exception cref="System.ApplicationException">Exception.</exception>
        private void MDIRemoveBytitle(string title)
        {
            try
            {
                IEnumerable<XElement> query = from c in this.mDIMenu.Descendants()
                                              where c.Attribute("title") != null && c.Attribute("title").Value.ToLower() == title.ToLower()
                                              select c;

                XElement el = query.FirstOrDefault();
                if (el != null)
                {
                    el.Remove();
                }
            }
            catch
            {
                throw;
            }
        }

        private void MDISearchRemoveBySysName(string p_sNodeSearchName, string sysName)
        {
            try
            {
                XElement objSearch = this.objAdminConfDoc.Root.XPathSelectElement(p_sNodeSearchName);
                if (objSearch != null && !string.IsNullOrEmpty(objSearch.Value) && !objSearch.Value.Equals("-1"))
                {
                    this.MDIRemoveBySysName(sysName);
                }
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Gets the admin configuration.
        /// </summary>
        /// <param name="p_sFileName">Name of the p s file.</param>
        /// <param name="clientId">clientId.</param>
        /// <param name="userLogin">User Login.</param>
        /// <returns>X Document.</returns>
        private XDocument GetAdminConfig(string p_sFileName, int clientId, UserLogin userLogin)
        {
            XDocument objXml = null;

            string strContent = RMSessionManager.GetCustomString(p_sFileName, clientId, userLogin.Configuration, userLogin.ConnectionStrings);
            if (!string.IsNullOrEmpty(strContent))
            {
                objXml = XDocument.Parse(strContent);
            }

            return objXml;
        }

        /// <summary>
        /// MDIs the name of the search for value remove by system.
        /// </summary>
        /// <param name="p_sNodeSearchName">Name of the p s node search.</param>
        /// <param name="sysName">Name of the system.</param>
        /// <exception cref="RMAppException">RMA Execption.</exception>
        private void MDISearchForValueRemoveBySysName(string p_sNodeSearchName, string sysName)
        {
            try
            {
                XElement objSearch = this.objAdminConfDoc.Root.XPathSelectElement(p_sNodeSearchName);
                if (objSearch != null && objSearch.Value != null && objSearch.Attributes("value") != null && objSearch.Attributes("value").ElementAt(0).Value != "-1")
                {
                    this.MDIRemoveBySysName(sysName);
                }
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// MDIs the update title.
        /// </summary>
        /// <param name="p_sNodeSearchName">Name of the p s node search.</param>
        /// <param name="p_sDefaultNode">The p s default node.</param>
        /// <param name="sysName">Name of the system.</param>
        /// <exception cref="RMAppException">RMA Exception.</exception>
        private void MDIUpdateTitle(string p_sNodeSearchName, string p_sDefaultNode, string sysName)
        {
            string sLabel = null;
            string objLabel = null;
            try
            {
                if (((IEnumerable<object>)this.objAdminConfDoc.Root.XPathEvaluate(p_sNodeSearchName)).Any())
                {
                    objLabel = ((IEnumerable<object>)this.objAdminConfDoc.Root.XPathEvaluate(p_sNodeSearchName))
                                        .OfType<XAttribute>()
                                        .Single()
                                        .Value;

                    sLabel = objLabel;
                    if (sLabel.Trim().Length == 0 && ((IEnumerable<object>)this.objAdminConfDoc.Root.XPathEvaluate(p_sDefaultNode)).Any())
                    {
                        objLabel = ((IEnumerable<object>)this.objAdminConfDoc.Root.XPathEvaluate(p_sDefaultNode))
                                            .OfType<XAttribute>()
                                            .Single()
                                            .Value;

                        if (!string.IsNullOrEmpty(objLabel))
                        {
                            sLabel = objLabel;
                        }
                    }

                    if (sLabel.Trim().Length != 0)
                    {
                        IEnumerable<XElement> query = from c in this.mDIMenu.Descendants()
                                                      where c.Attribute("sysName") != null && c.Attribute("sysName").Value.ToLower() == sysName.ToLower()
                                                      select c;
                        XElement el = query.FirstOrDefault();
                        if (el != null)
                        {
                            el.SetAttributeValue("title", sLabel);
                        }
                    }
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                sLabel = null;
            }
        }

        /// <summary>
        /// Applies the powerview permissions no the nav-tree.
        /// </summary>
        /// <param name="p_iViewId">view id.</param>
        /// <param name="p_iDsnId">Data Source Id.</param>
        /// <param name="clientId">The Client Identifier.</param>
        private void ApplyPowerViewPermissions(int p_iViewId, int p_iDsnId, int clientId, UserLogin userLogin)
        {
            string[] sMap = { "event", "claimgc", "claimwc", "claimva", "claimdi", "claimhc", "claimlc", "employee", "entity", "people", "plan", "policy", "physician", "staff", "vehicle", "patient", "bankaccount", "leaveplan", "policybilling", "funds", "propertyunit", "claimpc", "driver", "patient", "nonocc", "nonoccpayments" };

            try
            {
                string sViewDbConnection = RMConfigurationManager.GetAppSetting(userLogin.Configuration, "ViewDataSource");
                string sSQL = string.Format("SELECT NET_VIEW_FORMS.FORM_NAME FROM NET_VIEW_FORMS WHERE DATA_SOURCE_ID={0} AND VIEW_ID={1}", p_iDsnId, p_iViewId);
                using (DataSet objDs = DbFactory.GetDataSet(sViewDbConnection, sSQL, clientId))
                {
                    for (int i = 0; i < sMap.Length; i++)
                    {
                        objDs.Tables[0].DefaultView.RowFilter = "FORM_NAME='" + sMap[i].ToString() + ".xml'";
                        if (objDs.Tables[0].DefaultView.Count == 0)
                        {
                            this.MDIRemoveBySysName(sMap[i]);
                        }
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Gets the lob list.
        /// </summary>
        /// <param name="iTableId">iTable ID.</param>
        /// <param name="userLogin">The p object user login.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <returns>Data Table.</returns>
        private DataTable GetLOBList(int iTableId, UserLogin userLogin, int clientId)
        {
            string sSQL;
            System.Data.DataSet dbDataSet = null;
            System.Data.DataTable dbTable = null;
            try
            {
                sSQL = " SELECT SHORT_CODE FROM CODES WHERE TABLE_ID=" + iTableId + " ";

                using (dbDataSet = DbFactory.GetDataSet(userLogin.objRiskmasterDatabase.ConnectionString, sSQL, clientId))
                {
                    if (dbDataSet.Tables.Count > 0)
                    {
                        dbTable = dbDataSet.Tables[0];
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }

            return dbTable;
        }

        /// <summary>
        /// Gets the lob list.
        /// </summary>
        /// <param name="sLangCode">Language Code.</param>
        /// <param name="clientId">Client Id.</param>
        /// <param name="rMConfigurator">RM COnfigurator.</param>
        private void GetSetCachingData(string sLangCode, int clientId, RMConfigurator rMConfigurator, LocalCache localCache)
        {
            if (string.IsNullOrEmpty(sLangCode))
            {
                sLangCode = "1033";
            }

            string cacheKey = "MDIMenu_" + sLangCode + "_" + clientId;
            this.mDIMenu = localCache.GetMDIMenu(cacheKey, rMConfigurator.AppFilesPath);
        }

        private void SetValueFunction1(UserLogin userLogin, SysSettings oSettings)
        {
            if (!oSettings.UseClientProgram)
            {
                this.MDIRemoveBySysName("clientprog");
                this.MDIRemoveBySysName("sclientprog");
            }

            if (!userLogin.IsAllowedEx(RmaMedicalMgmtSetup) || !oSettings.UseMedicalManagement)
            {
                this.MDIRemoveBySysName("MedicalMgmtSetup");
            }

            if (!userLogin.IsAllowedEx(RmaDataVerification) || !oSettings.EnableImportTool)
            {
                this.MDIRemoveBySysName("DataVerification");
            }

            if (oSettings.UseAcrosoftInterface)
            {
                this.MDIRemoveBySysName("AutoMailMergeSetupPrinter");
            }

            if (!Conversion.ConvertStrToBool(oSettings.EnableFAS.ToString()))
            {
                this.MDIRemoveBySysName("FraudScoreSetup");
            }

            if (!oSettings.UseLCLOB)
            {
                this.MDIRemoveBySysName("proceedcalcoptions");
            }

            if (!oSettings.UseRuleEngine)
            {
                this.MDIRemoveBySysName("ruleenginemapping");
                this.MDIRemoveBySysName("RuleEngineConfig");
                this.MDIRemoveBySysName("RuleEngineScriptEditor");
            }

            if (!oSettings.UseMedicalManagement || !userLogin.IsAllowedEx(RmbMEdMgmtReports))
            {
                this.MDIRemoveBySysName("MedicalManagementReports");
                this.MDIRemoveBySysName("encounterlistingconfigapp");
            }

            if (!oSettings.UseToken && oSettings.UseTempAccess == 0)
            {
                this.MDIRemoveBySysName("tokenApp");
            }

            if (oSettings.UseTempAccess == 0 || !userLogin.IsAllowedEx(RmbTempAccess))
            {
                this.MDIRemoveBySysName("temporaryaccesslinks");
            }
        }

        private void SetValueFunction2(UserLogin userLogin, SysSettings oSettings)
        {
            if (oSettings.UseIncidentCollection == 0 || !userLogin.IsAllowedEx(RmbIncidentAccess))
            {
                this.MDIRemoveBySysName("incidentConfig");
            }

            if (oSettings.UseIncidentCollection == 0 || !userLogin.IsAllowedEx(RmbIncidentReport))
            {
                this.MDIRemoveBySysName("incidentReport");
            }

            bool isAllowed_USE_THEME = userLogin.IsAllowedEx(UseTheme);
            bool isAllowed_GridStatesAllowed = userLogin.IsAllowedEx(UseSetting);
            bool isAllowed_GridConfigurationAllowed = userLogin.IsAllowedEx(UseConfiguration);
            bool isAllowed_DashboardConfigurationAllowed = userLogin.IsAllowedEx(UseConfigurationSetting);
            if (!isAllowed_DashboardConfigurationAllowed)
            {
                this.MDIRemoveBySysName("chartconfiglist");
            }

            if (!userLogin.IsAllowedEx(UseGlobalGrid))
            {
                this.MDIRemoveBySysName("gridconfig");
                this.MDIRemoveBySysName("gridstates");
            }

            if (!isAllowed_GridConfigurationAllowed)
            {
                this.MDIRemoveBySysName("gridconfig");
            }

            if (!isAllowed_GridStatesAllowed)
            {
                this.MDIRemoveBySysName("gridstates");
            }

            if (!isAllowed_USE_THEME)
            {
                this.MDIRemoveBySysName("themesettings");
            }

            if (oSettings.UseEntityRole == true)
            {
                this.MDIRemoveBySysName("people");
                this.MDIRemoveBySysName("driver");
                this.MDIRemoveBySysName("employees");
                this.MDIRemoveBySysName("patients");
                this.MDIRemoveBySysName("physicians");
                this.MDIRemoveBySysName("staffs");
            }

            if (oSettings.UseMultiCurrency != -1)
            {
                this.MDIRemoveBySysName("MultiCurrencySetup");
            }

            if (oSettings.StrataWare != -1)
            {
                this.MDIRemoveBySysName("StrataWare");
            }

            if (oSettings.EnableVSS != -1)
            {
                this.MDIRemoveBySysName("VSSInterfaceLog");
            }

            if (oSettings.UseIncidentCollection == 0 || !userLogin.IsAllowedEx(RmbIncidentDrafts))
            {
                this.MDIRemoveBySysName("IncidentCollection");
            }
        }

        private void SetValueFunction3(UserLogin userLogin, SysSettings oSettings, int clientId, SmsPermissions smsPermissions, bool bIsSMSPermittedUser)
        {
            if (!oSettings.UseEntityCleanupTool)
            {
                this.MDIRemoveBySysName("EntityCleanUp");
            }

            if (!smsPermissions.IsPwdPolEnabled(userLogin.Configuration) || !bIsSMSPermittedUser)
            {
                this.MDIRemoveBySysName("PasswordPolicyParameters");
                this.MDIRemoveBySysName("PwdPolUnlockUserAccnt");
            }

            if (!smsPermissions.IsSMDesignerEnabled(userLogin.Configuration))
            {
                this.MDIRemoveBySysName("StdReportsDesigners");
            }

            if (!smsPermissions.IsSMReportEnabled(userLogin.Configuration))
            {
                this.MDIRemoveBySysName("StdReportsQueue");
                this.MDIRemoveBySysName("ReportCustom");
            }

            if (!bIsSMSPermittedUser)
            {
                this.MDIRemoveBySysName("PortalSettings");
            }

            if (smsPermissions.IsDomainAuthenticationEnabled())
            {
                this.MDIRemoveBySysName("ChangePassword");
            }

            if (!smsPermissions.IsScriptEditorEnabled(userLogin.objRiskmasterDatabase.ConnectionString, clientId))
            {
                this.MDIRemoveBySysName("ScriptEditor");
            }
        }

        private void SetValueFunction4(UserLogin userLogin)
        {
            if (!userLogin.IsAllowedEx(RmoSortmaster) && !userLogin.IsAllowedEx(RmoStandardReport))
            {
                this.MDIRemoveBySysName("ReportsRoot");
            }

            if (!userLogin.IsAllowedEx(RmoStandardReport))
            {
                this.MDIRemoveBySysName("BISRedirect");
                this.MDIRemoveBySysName("batchprinting");
                this.MDIRemoveBySysName("ExecSummaries");
                this.MDIRemoveBySysName("postosha300");
                this.MDIRemoveBySysName("postosha301");
                this.MDIRemoveBySysName("postosha300A");
                this.MDIRemoveBySysName("postoshasharps");
                this.MDIRemoveBySysName("OtherReports");
            }

            if (!userLogin.IsAllowedEx(RmbBI))
            {
                this.MDIRemoveBySysName("BISRedirect");
            }

            if (!userLogin.IsAllowedEx(RmoFroiAcord))
            {
                this.MDIRemoveBySysName("batchprinting");
            }

            if (!userLogin.IsAllowedEx(RmoExecSummary))
            {
                this.MDIRemoveBySysName("ExecSummaries");
            }

            if (!userLogin.IsAllowedEx(RmoOshaReport))
            {
                this.MDIRemoveBySysName("postosha300");
                this.MDIRemoveBySysName("postosha301");
                this.MDIRemoveBySysName("postosha300A");
                this.MDIRemoveBySysName("postoshasharps");
            }

            if (!userLogin.IsAllowedEx(RmbCodes))
            {
                this.MDIRemoveBySysName("tablemaintenance");
            }
        }

        private void SetValueFunction5(UserLogin userLogin, bool isCloudDeployed, int clientId)
        {
            if (!userLogin.IsAllowedEx(RmoSortmasterReport))
            {
                this.MDIRemoveBySysName("StdReportsQueue");
                this.MDIRemoveBySysName("StdReportsDesigners");
            }

            if (!userLogin.IsAllowedEx(RmoOshaReport))
            {
                this.MDIRemoveBySysName("OshaReportsQueue");
                this.MDIRemoveBySysName("OshaReports");
            }

            if (!(isCloudDeployed && clientId != 0))
            {
                this.MDIRemoveBySysName("UploadFiles");
            }

            if (isCloudDeployed == false)
            {
                this.MDIRemoveBySysName("logfiles");
                this.MDIRemoveBySysName("UploadConfigSetting");
            }
            else if (RMConfigurationManager.GetAppSetting(userLogin.Configuration, "loggerName").ToLower() != "filelog")
            {
                this.MDIRemoveBySysName("logfiles");
            }

            this.MDIRemoveBySysName("autoclaimchecks");
            if (!userLogin.IsAllowedEx(RmoStopPayApproval) && !userLogin.IsAllowedEx(RmoStopPayInitiation))
            {
                this.MDIRemoveBySysName("stoppaychecks");
            }

            if (!userLogin.IsAllowedEx(RmoErrorTracer) || (isCloudDeployed && RMConfigurationManager.GetAppSetting(userLogin.Configuration, "loggerName").ToLower() == "filelog"))
            {
                this.MDIRemoveBySysName("errortracer");
            }
        }

        private void SetValueFunction6(ColLobSettings oColLobSettings, LocalCache objCache, UserLogin userLogin, int clientId, SysSettings oSettings)
        {
            if (!oSettings.UsePolicyInterface)
            {
                this.MDIRemoveBySysName("LossCodeMapping");
            }

            this.odgEnabled = oSettings.ODGRiskScoreEnable || oSettings.ODGRCENABLE || oSettings.ODGRTWEnable;
            if (!oSettings.UseTPA && !oSettings.UseCLUEReportingFields && !oSettings.UseDCIReportingFields && !oSettings.UseXybionDocumentInterface && !oSettings.XybionMBREnable && !this.odgEnabled && !oSettings.UsePremonition)
            {
                this.MDIRemoveBySysName("TPASetup");
                this.MDIRemoveBySysName("TPACodeMapping");
            }

            int iTableId = objCache.GetTableId("LINE_OF_BUSINESS");
            DataTable dtLobList = this.GetLOBList(iTableId, userLogin, clientId);
            for (int i = 0; i < dtLobList.Rows.Count; i++)
            {
                switch (dtLobList.Rows[i]["SHORT_CODE"].ToString())
                {
                    case "GC":
                        if (this.bIsClaimGCEnabled)
                        {
                            this.bUseReserveWorksheet = oColLobSettings[objCache.GetCodeId("GC", "LINE_OF_BUSINESS")].UseReserveWorkSheet;
                        }

                        break;
                    case "DI":
                        if (this.bIsClaimDIEnabled)
                        {
                            this.bUseReserveWorksheet = oColLobSettings[objCache.GetCodeId("DI", "LINE_OF_BUSINESS")].UseReserveWorkSheet;
                        }

                        break;
                    case "PC":
                        if (this.bIsClaimPCEnabled)
                        {
                            this.bUseReserveWorksheet = oColLobSettings[objCache.GetCodeId("PC", "LINE_OF_BUSINESS")].UseReserveWorkSheet;
                        }

                        break;
                    case "VA":
                        if (this.bIsClaimVAEnabled)
                        {
                            this.bUseReserveWorksheet = oColLobSettings[objCache.GetCodeId("VA", "LINE_OF_BUSINESS")].UseReserveWorkSheet;
                        }

                        break;
                    case "WC":
                        if (this.bIsClaimWCEnabled)
                        {
                            this.bUseReserveWorksheet = oColLobSettings[objCache.GetCodeId("WC", "LINE_OF_BUSINESS")].UseReserveWorkSheet;
                        }

                        break;
                    case "HC":
                        if (this.bIsClaimHCEnabled)
                        {
                            this.bUseReserveWorksheet = oColLobSettings[objCache.GetCodeId("HC", "LINE_OF_BUSINESS")].UseReserveWorkSheet;
                        }

                        break;
                }

                if (this.bUseReserveWorksheet)
                {
                    break;
                }
            }
        }

        private void SetValueFunction7(SysSettings oSettings, UserLogin userLogin)
        {
            if (!this.bUseReserveWorksheet)
            {
                this.MDIRemoveBySysName("ReserveWorkSheetApprove");
                this.MDIRemoveBySysName("MyPendingReserveWorkSheet");
            }

            if (!oSettings.IsBRSInstalled())
            {
                this.MDIRemoveBySysName("BRSSettings");
                this.MDIRemoveBySysName("BRSFeeTable");
                this.MDIRemoveBySysName("BRSImportSchedule1");
            }

            if (!oSettings.UseTAndE)
            {
                this.MDIRemoveBySysName("rate-tables");
            }

            if (!this.bPolicyInterface)
            {
                this.MDIRemoveBySysName("PolicySystemSetup");
                this.MDIRemoveBySysName("policysysdownload");
                this.MDIRemoveBySysName("PolicyCodeMapping");
            }

            if (!Conversion.ConvertStrToBool(oSettings.FilterfinancialkeywithPolicyLOB.ToString()))
            {
                this.MDIRemoveBySysName("policysysdownload");
            }

            if (!userLogin.IsAllowed(RmoOrgHierarchy))
            {
                this.MDIRemoveBySysName("orghierarchyentity");
            }

            if (!userLogin.IsAllowed(RmbEntity))
            {
                this.MDIRemoveBySysName("entities");
            }

            if (!userLogin.IsAllowed(RmbStaff))
            {
                this.MDIRemoveBySysName("staffs");
            }

            if (!userLogin.IsAllowed(RmbPeople))
            {
                this.MDIRemoveBySysName("people");
            }

            if (!userLogin.IsAllowed(RmbProperty))
            {
                this.MDIRemoveBySysName("propertyunits");
            }

            if (!userLogin.IsAllowed(RmbVehicle))
            {
                this.MDIRemoveBySysName("vehicles");
            }

            if (!userLogin.IsAllowed(RmbEmployee))
            {
                this.MDIRemoveBySysName("employees");
            }

            if (!userLogin.IsAllowed(RmbClientProg))
            {
                this.MDIRemoveBySysName("clientprog");
            }

            if (!userLogin.IsAllowed(RmbDriver))
            {
                this.MDIRemoveBySysName("driver");
            }

            if (!userLogin.IsAllowed(RmbPhysician))
            {
                this.MDIRemoveBySysName("physicians");
            }
        }

        private void SetValueFunction8(SysSettings oSettings, UserLogin userLogin)
        {
            if (!userLogin.IsAllowed(RmbHC))
            {
                this.MDIRemoveBySysName("claimhc");
            }

            this.MDIRemoveBySysName("PolicyBatchFile");
            if (!userLogin.IsAllowed(RmCatastropheMaint))
            {
                this.MDIRemoveBySysName("catastrophe");
            }

            if (userLogin.objRiskmasterDatabase.OrgSecFlag)
            {
                if (!this.bPolicyInterface || !oSettings.EnableTPAAccess)
                {
                    this.MDIRemoveBySysName("PolicySearchDataMapping");
                }
            }
            else
            {
                this.MDIRemoveBySysName("PolicySearchDataMapping");
            }

            if (!oSettings.AddModifyAddress)
            {
                this.MDIRemoveBySysName("address");
                this.MDIRemoveBySysName("msaddress");
                this.MDIRemoveBySysName("saddress");
            }

            if (!this.bIsALEnhPolAllowed && !this.bIsGLEnhPolAllowed && !this.bIsPCEnhPolAllowed && !this.bIsWCEnhPolAllowed)
            {
                this.bIsChecked = false;
                this.MDIRemoveBySysName("spolicyenh");
                this.MDIRemoveBySysName("PolicyRoot");
                this.MDIRemoveBySysName("PolicyOptions");
                if (!this.bPolicyInterface)
                {
                    this.MDIRemoveBySysName("PolicySetup");
                }

                this.MDIRemoveBySysName("policybilling");
                this.MDIRemoveBySysName("Batches");
                this.MDIRemoveBySysName("BillingScheduler");
                this.MDIRemoveBySysName("BillingOptions");
            }
        }

        private void SetValueFunction9()
        {
            if (this.bIsChecked)
            {
                if (this.iIsEnhPolOrPolTrack == 0)
                {
                    this.MDIRemoveBySysName("spolicyenh");
                    this.MDIRemoveBySysName("PolicyRoot");
                    this.MDIRemoveBySysName("PolicyOptions");
                    if (!this.bPolicyInterface)
                    {
                        this.MDIRemoveBySysName("PolicySetup");
                    }

                    this.MDIRemoveBySysName("policybilling");
                    this.MDIRemoveBySysName("BillingOptions");
                    this.MDIRemoveBySysName("BillingScheduler");
                    this.MDIRemoveBySysName("Batches");
                }
                else if (this.iIsEnhPolOrPolTrack == 4)
                {
                    this.MDIRemoveBySysName("spolicy");
                    this.MDIRemoveBySysName("policy");
                    if (!this.bIsBillingSysEnabled || !this.bIsBillingAllowed)
                    {
                        this.MDIRemoveBySysName("policybilling");
                        this.MDIRemoveBySysName("Batches");
                        this.MDIRemoveBySysName("BillingScheduler");
                        this.MDIRemoveBySysName("BillingOptions"); // Billing System Setup
                    }
                }
                else if (!this.bIsBillingSysEnabled || !this.bIsBillingAllowed)
                {
                    this.MDIRemoveBySysName("policybilling");
                    this.MDIRemoveBySysName("Batches");
                    this.MDIRemoveBySysName("BillingScheduler");
                    this.MDIRemoveBySysName("BillingOptions"); // Billing System Setup
                }
            }
        }

        private void SetValueFunction10()
        {
            if (this.iIsEnhPolOrPolTrack > 0 && this.bIsBillingSysEnabled && this.bIsBillingAllowed && !this.bIsBatchesAllowed)
            {
                this.MDIRemoveBySysName("Batches");
            }

            if (!this.bIsPCEnhPolAllowed || !this.bIsPCEnhPolEnabled)
            {
                this.MDIRemoveBySysName("policyenhpc");
                this.iEnabledCount++;
            }

            if (!this.bIsWCEnhPolAllowed || !this.bIsWCEnhPolEnabled)
            {
                this.MDIRemoveBySysName("policyenhwc");
                this.iEnabledCount++;
            }

            if (!this.bIsALEnhPolAllowed || !this.bIsALEnhPolEnabled)
            {
                this.MDIRemoveBySysName("policyenhal");
                this.iEnabledCount++;
            }

            if (!this.bIsGLEnhPolAllowed || !this.bIsGLEnhPolEnabled)
            {
                this.MDIRemoveBySysName("policyenhgl");
                this.iEnabledCount++;
            }

            if (this.iEnabledCount == 4)
            {
                this.MDIRemoveBySysName("spolicyenh");
                this.MDIRemoveBySysName("PolicyRoot");
                this.MDIRemoveBySysName("PolicyOptions");
                if (!this.bPolicyInterface)
                {
                    this.MDIRemoveBySysName("PolicySetup");
                }

                this.MDIRemoveBySysName("policybilling");
                this.MDIRemoveBySysName("Batches");
                this.MDIRemoveBySysName("BillingScheduler");
                this.MDIRemoveBySysName("BillingOptions");
            }
        }

        private void SetValueFunction11(UserLogin userLogin, SysSettings oSettings)
        {
            if (!oSettings.AutoCrtWrkLossRest)
            {
                this.MDIRemoveBySysName("WorkLossRestrictions");
            }

            if (!this.bIsSMSPermittedUser)
            {
                this.MDIRemoveBySysName("ReportCustom");
                this.MDIRemoveBySysName("SecurityMgtSystem");
                this.MDIRemoveBySysName("BES");
            }

            if (!this.bIsSMSPermittedUser)
            {
                this.MDIRemoveBySysName("ReportCustom");
                this.MDIRemoveBySysName("SecurityMgtSystem");
                this.MDIRemoveBySysName("BES");
            }

            if (!this.bIsUPSPermittedUser)
            {
                this.MDIRemoveBySysName("UserPrivileges");
            }

            if (!userLogin.IsAllowedEx(RmbEV, RmoCreate))
            {
                this.MDIRemoveBySysName("events");
                this.MDIRemoveBySysName("claim");
                this.MDIRemoveBySysName("claimgc");
                this.MDIRemoveBySysName("claimdi");
                this.MDIRemoveBySysName("claimpc");
                this.MDIRemoveBySysName("claimva");
                this.MDIRemoveBySysName("claimwc");
                this.MDIRemoveBySysName("claimhc");
                this.MDIRemoveBySysName("claimlc");
            }

            if (!userLogin.IsAllowedEx(RmbWC) || !this.bIsClaimWCEnabled)
            {
                this.MDIRemoveBySysName("claimwc");
            }

            if (!userLogin.IsAllowedEx(RmbVA) || !this.bIsClaimVAEnabled)
            {
                this.MDIRemoveBySysName("claimva");
            }

            if (!userLogin.IsAllowedEx(RmbPC) || !this.bIsClaimPCEnabled)
            {
                this.MDIRemoveBySysName("claimpc");
            }

            if (!userLogin.IsAllowedEx(RmbDI) || !this.bIsClaimDIEnabled)
            {
                this.MDIRemoveBySysName("claimdi");
            }
        }

        private void SetValueFunction12(UserLogin userLogin, string zoneName, int clientId, LocalCache objCache)
        {
            if (!userLogin.IsAllowedEx(RmbGC) || !this.bIsClaimGCEnabled)
            {
                this.MDIRemoveBySysName("claimgc");
            }

            if (!userLogin.IsAllowedEx(RmbHC) || !this.bIsClaimHCEnabled)
            {
                this.MDIRemoveBySysName("claimhc");
            }

            if (!userLogin.IsAllowedEx(RmbHC) || !this.bIsClaimLCEnabled)
            {
                this.MDIRemoveBySysName("claimlc");
            }

            if (!this.bIsClaimDIEnabled && !this.bIsClaimPCEnabled && !this.bIsClaimVAEnabled && !this.bIsClaimWCEnabled && !this.bIsClaimGCEnabled && !this.bIsClaimHCEnabled && !this.bIsClaimLCEnabled)
            {
                this.MDIRemoveBySysName("LOBParameters");
            }

            if (!userLogin.IsAllowed(RmbAllowPayeeCheckReview))
            {
                this.MDIRemoveBySysName("PayeeCheckReview");
            }

            if (string.IsNullOrEmpty(zoneName) || zoneName.Equals("maintenance") || zoneName.Equals("all"))
            {
                int iAdminTableCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT COUNT(1) FROM GLOSSARY WHERE GLOSSARY_TYPE_CODE=" + objCache.GetCodeId("12", "GLOSSARY_TYPES")), clientId);

                if (iAdminTableCount == 0)
                {
                    this.MDIRemoveBySysName("sysadmintrackinglist");
                }
            }
        }

        private void SetValueFunction22(UserLogin userLogin)
        {
            if (userLogin.IsAllowedEx(RmbFinancialSetup))
            {
                if (!userLogin.IsAllowed(RmaTaskManagerOthers) && !userLogin.IsAllowed(RmaTaskManagerViewJobs))
                {
                    this.MDIRemoveBySysName("JurisdictionalOptions");
                    this.MDIRemoveBySysName("ActivityLog");
                    this.MDIRemoveBySysName("AdministrativeTracking");
                    this.MDIRemoveBySysName("AdjusterScreens");
                    this.MDIRemoveBySysName("TransactionAutoDiscSetup");
                    this.MDIRemoveBySysName("BRSSettings");
                    this.MDIRemoveBySysName("BRSFeeTable");
                    this.MDIRemoveBySysName("BRSImportSchedule1");
                    this.MDIRemoveBySysName("CheckStubMapping");
                    this.MDIRemoveBySysName("ClaimSetup");
                    this.MDIRemoveBySysName("ClientInformationSetup");
                    this.MDIRemoveBySysName("CodeRelationships");
                    this.MDIRemoveBySysName("ControlRequest");
                    this.MDIRemoveBySysName("DCIMapping");
                    this.MDIRemoveBySysName("MultiCurrencySetup");
                    this.MDIRemoveBySysName("FiscalYearSetup");
                    this.MDIRemoveBySysName("FundsDormancyGrid");
                    this.MDIRemoveBySysName("HolidaysSetup");
                    this.MDIRemoveBySysName("IAIABCFundsTransMapping");
                    this.MDIRemoveBySysName("ImageRight");
                    this.MDIRemoveBySysName("LossCodeMapping");
                    this.MDIRemoveBySysName("LSSInterfaceLog");
                    this.MDIRemoveBySysName("MedicalInfoSetup");
                    this.MDIRemoveBySysName("PolicySetup");
                    this.MDIRemoveBySysName("PolicySearchDataMapping");
                    this.MDIRemoveBySysName("UploadFiles");
                    this.MDIRemoveBySysName("TPACodeMapping");
                    this.MDIRemoveBySysName("TaxAndOffsetMapping");
                    this.MDIRemoveBySysName("rate-tables");
                    this.MDIRemoveBySysName("VSSInterfaceLog");
                    this.MDIRemoveBySysName("WorkLossRestriction");
                    this.MDIRemoveBySysName("SystemParameters");
                    this.MDIRemoveBySysName("Technicians");
                    this.MDIRemoveBySysName("ToolsAndDesigners");
                    this.MDIRemoveBySysName("UIAdmins");
                }
                else if (userLogin.IsAllowed(RmaTaskManagerOthers) && !userLogin.IsAllowed(RmaTaskManagerViewJobs))
                {
                    this.MDIRemoveBySysName("TMView");
                }
                else if (!userLogin.IsAllowed(RmaTaskManagerOthers) && userLogin.IsAllowed(RmaTaskManagerViewJobs))
                {
                    this.MDIRemoveBySysName("JurisdictionalOptions");
                    this.MDIRemoveBySysName("ActivityLog");
                    this.MDIRemoveBySysName("AdministrativeTracking");
                    this.MDIRemoveBySysName("AdjusterScreens");
                    this.MDIRemoveBySysName("TransactionAutoDiscSetup");
                    this.MDIRemoveBySysName("BRSSettings");
                    this.MDIRemoveBySysName("BRSFeeTable");
                    this.MDIRemoveBySysName("BRSImportSchedule1");
                    this.MDIRemoveBySysName("CheckStubMapping");
                    this.MDIRemoveBySysName("ClaimSetup");
                    this.MDIRemoveBySysName("ClientInformationSetup");
                    this.MDIRemoveBySysName("CodeRelationships");
                    this.MDIRemoveBySysName("ControlRequest");
                    this.MDIRemoveBySysName("DCIMapping");
                    this.MDIRemoveBySysName("MultiCurrencySetup");
                    this.MDIRemoveBySysName("FiscalYearSetup");
                    this.MDIRemoveBySysName("FundsDormancyGrid");
                    this.MDIRemoveBySysName("HolidaysSetup");
                    this.MDIRemoveBySysName("IAIABCFundsTransMapping");
                    this.MDIRemoveBySysName("ImageRight");
                    this.MDIRemoveBySysName("LossCodeMapping");
                    this.MDIRemoveBySysName("LSSInterfaceLog");
                    this.MDIRemoveBySysName("MedicalInfoSetup");
                    this.MDIRemoveBySysName("PolicySetup");
                    this.MDIRemoveBySysName("PolicySearchDataMapping");
                    this.MDIRemoveBySysName("UploadFiles");
                    this.MDIRemoveBySysName("TPACodeMapping");
                    this.MDIRemoveBySysName("TaxAndOffsetMapping");
                    this.MDIRemoveBySysName("rate-tables");
                    this.MDIRemoveBySysName("VSSInterfaceLog");
                    this.MDIRemoveBySysName("WorkLossRestriction");
                    this.MDIRemoveBySysName("SystemParameters");
                    this.MDIRemoveBySysName("Technicians");
                    this.MDIRemoveBySysName("AdjusterTransfer");
                    this.MDIRemoveBySysName("WPAAutoDiary");
                    this.MDIRemoveBySysName("AutoMailMergeSetup");
                    this.MDIRemoveBySysName("WPAUtil");
                    this.MDIRemoveBySysName("HistorySetUp");
                    this.MDIRemoveBySysName("PurgeHistorySetUp");
                    this.MDIRemoveBySysName("InitialPreFillFolderUtilityPage");
                    this.MDIRemoveBySysName("QueryDesigner");
                    this.MDIRemoveBySysName("scriptEditor");
                    this.MDIRemoveBySysName("TMScheduledView");
                    this.MDIRemoveBySysName("TransactionTypeChange");
                    this.MDIRemoveBySysName("UIAdmins");
                }
            }
            else
            {
                this.MDIRemoveBySysName("FinancialKeySetup");
                if (userLogin.IsAllowed(RmaTaskManagerOthers) && !userLogin.IsAllowed(RmaTaskManagerViewJobs))
                {
                    this.MDIRemoveBySysName("TMView");
                }
                else if (!userLogin.IsAllowed(RmaTaskManagerOthers) && userLogin.IsAllowed(RmaTaskManagerViewJobs))
                {
                    this.MDIRemoveBySysName("JurisdictionalOptions");
                    this.MDIRemoveBySysName("Managers");
                    this.MDIRemoveBySysName("SystemParameters");
                    this.MDIRemoveBySysName("Technicians");
                    this.MDIRemoveBySysName("AdjusterTransfer");
                    this.MDIRemoveBySysName("WPAAutoDiary");
                    this.MDIRemoveBySysName("AutoMailMergeSetup");
                    this.MDIRemoveBySysName("WPAUtil");
                    this.MDIRemoveBySysName("HistorySetUp");
                    this.MDIRemoveBySysName("PurgeHistorySetUp");
                    this.MDIRemoveBySysName("InitialPreFillFolderUtilityPage");
                    this.MDIRemoveBySysName("QueryDesigner");
                    this.MDIRemoveBySysName("scriptEditor");
                    this.MDIRemoveBySysName("TMScheduledView");
                    this.MDIRemoveBySysName("TransactionTypeChange");
                    this.MDIRemoveBySysName("UIAdmins");
                }
            }
        }
    }
}
