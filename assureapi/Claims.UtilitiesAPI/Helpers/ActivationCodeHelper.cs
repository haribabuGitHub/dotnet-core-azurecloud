// <copyright file="ActivationCodeHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Claims.UtilitiesAPI.Controllers;
    using Claims.UtilitiesAPI.Models;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// General System Parameter ActivationCode Helper Class.
    /// </summary>
    internal class ActivationCodeHelper
    {
        /// <summary>
        /// Extract ActivationCode Details before Save.
        /// </summary>
        /// <param name="objGeneralSystemParameter">GeneralSystemParameter Instance.</param>
        /// <param name="userLogin">Userlogin instance.</param>
        /// <param name="configKeys">Appsetting keys.</param>
        /// <param name="connectionStringKeys">connectionString Keys.</param>
        /// <param name="logger">Logger Instance to log Errors.</param>
        /// <returns>ActivationCode Detail List.</returns>
        internal List<ActivationCodeParams> PreSaveValidation(GeneralSystemParameter objGeneralSystemParameter, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ILogger<GeneralSystemParameterController> logger)
        {
            SysSettings objSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStringKeys);
            objGeneralSystemParameter.PSOEventIdList = new List<int>();
            foreach (Codes code in objGeneralSystemParameter.PSOEventTypes)
            {
                objGeneralSystemParameter.PSOEventIdList.Add(code.Id);
            }

            objGeneralSystemParameter.TMUserIdList = new List<string>();
            foreach (UserGroup userGroup in objGeneralSystemParameter.TMEmailUsersList)
            {
                objGeneralSystemParameter.TMUserIdList.Add(userGroup.Type + "_" + userGroup.Id);
            }

            objGeneralSystemParameter.StratawareUserID = 0;
            if (!object.ReferenceEquals(objGeneralSystemParameter.StratawareUserName, null))
            {
                objGeneralSystemParameter.StratawareUserID = objGeneralSystemParameter.StratawareUserName.Id;
            }

            List<ActivationCodeParams> lstLicenseModule = new List<ActivationCodeParams>();
            ActivationCodeParams objActivationCodeParams;
            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_GC_LOB")) != objGeneralSystemParameter.UseGCLOB && this.CheckActivationCode("UseGCLOB", objGeneralSystemParameter.UseGCLobActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "UseGCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseGCLobActivationCode;
                objActivationCodeParams.LobShortCode = "GC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_DI_LOB")) != objGeneralSystemParameter.UseDILOB && this.CheckActivationCode("USEDILOB", objGeneralSystemParameter.UseDILobActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEDILOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseDILobActivationCode;
                objActivationCodeParams.LobShortCode = "DI";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_PC_LOB")) != objGeneralSystemParameter.UsePCLOB && this.CheckActivationCode("USEPCLOB", objGeneralSystemParameter.UsePCLobActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEPCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UsePCLobActivationCode;
                objActivationCodeParams.LobShortCode = "PC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_VA_LOB")) != objGeneralSystemParameter.UseVALOB && this.CheckActivationCode("USEVALOB", objGeneralSystemParameter.UseVALobActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEVALOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseVALobActivationCode;
                objActivationCodeParams.LobShortCode = "VA";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_WC_LOB")) != objGeneralSystemParameter.UseWCLOB && this.CheckActivationCode("USEWCLOB", objGeneralSystemParameter.UseWCLobActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEWCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseWCLobActivationCode;
                objActivationCodeParams.LobShortCode = "WC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_HC_LOB")) != objGeneralSystemParameter.UseHCLOB && this.CheckActivationCode("USEHCLOB", objGeneralSystemParameter.UseHCLobActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEHCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseHCLobActivationCode;
                objActivationCodeParams.LobShortCode = "HC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_LC_LOB")) != objGeneralSystemParameter.UseLCLOB && this.CheckActivationCode("USELCLOB", objGeneralSystemParameter.UseLCLobActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USELCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseLCLobActivationCode;
                objActivationCodeParams.LobShortCode = "LC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("CASE_MGT_FLAG")) != objGeneralSystemParameter.UseCaseMgmt && this.CheckActivationCode("USECASEMGMT", objGeneralSystemParameter.UseCaseMgmtActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USECASEMGMT";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseCaseMgmtActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (this.GetDBSetting("SCRPT_EDI_FLAG", userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId) != objGeneralSystemParameter.UseScriptEditor && this.CheckActivationCode("USESCRIPTEDITOR", objGeneralSystemParameter.UseScriptEditorActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USESCRIPTEDITOR";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseScriptEditorActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_CLAIM_DEL_TOOL")) != objGeneralSystemParameter.UseClaimDelTool && this.CheckActivationCode("USECLAIMDELTOOL", objGeneralSystemParameter.UseClaimDelToolActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USECLAIMDELTOOL";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseClaimDelToolActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_BRS")) != objGeneralSystemParameter.UseBRS && this.CheckActivationCode("USEBRS", objGeneralSystemParameter.UseBRSActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEBRS";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseBRSActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objSettings.UseBillingFlag != Conversion.ConvertBoolToInt(objGeneralSystemParameter.BillingFlag, userLogin.ClientId) && this.CheckActivationCode("BILLINGFLAG", objGeneralSystemParameter.BillingFlagActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "BILLINGFLAG";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.BillingFlagActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToInteger(objSettings.RetrieveSystemSettings("USE_INCIDENT_DATA")) != objGeneralSystemParameter.UseIncidentCollection && this.CheckActivationCode("USEINCIDENTCOLLECTION", objGeneralSystemParameter.UseIncidentCollectionActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEINCIDENTCOLLECTION";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseIncidentCollectionActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (this.GetEncryptedSetting("USE_DC_TEMPLATES", userLogin.objRiskmasterDatabase.ConnectionString) != objGeneralSystemParameter.UseDataCollectionTemplates && this.CheckActivationCode("USEDATACOLLECTIONTEMPLATES", objGeneralSystemParameter.UseDataCollectionTemplatesActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEDATACOLLECTIONTEMPLATES";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseDataCollectionTemplatesActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_PAPERVISION")) != objGeneralSystemParameter.UsePaperVisionInterface && this.CheckActivationCode("USEPAPERVISIONINTERFACE", objGeneralSystemParameter.UsePaperVisionInterfaceActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEPAPERVISIONINTERFACE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UsePaperVisionInterfaceActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("SHOW_MEDIA_VIEW")) != objGeneralSystemParameter.UseMediaViewInterface && this.CheckActivationCode("USEMEDIAVIEWINTERFACE", objGeneralSystemParameter.UseMediaViewInterfaceActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEMEDIAVIEWINTERFACE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseMediaViewInterfaceActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("PSO_REP_FLAG")) != objGeneralSystemParameter.UsePSOReportingSys && this.CheckActivationCode("USEPSOREPORTINGSYS", objGeneralSystemParameter.UsePSOReportingSysActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEPSOREPORTINGSYS";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UsePSOReportingSysActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (this.GetDBSetting("USE_SSO", userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId) != objGeneralSystemParameter.UseSSO && this.CheckActivationCode("USESSO", objGeneralSystemParameter.UseSSOActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USESSO";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseSSOActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_RULE_ENGINE")) != objGeneralSystemParameter.UseRuleEngine && this.CheckActivationCode("USERULEENGINE", objGeneralSystemParameter.UseRuleEngineActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USERULEENGINE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseRuleEngineActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToInteger(objSettings.RetrieveSystemSettings("USE_TOKEN")) != objGeneralSystemParameter.UseToken && this.CheckActivationCode("USETOKEN", objGeneralSystemParameter.UseTokenActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USETOKEN";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseTokenActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToInteger(objSettings.RetrieveSystemSettings("USE_TEMP_ACCESS_LINK")) != objGeneralSystemParameter.UseTempAccess && this.CheckActivationCode("USETEMPACCESS", objGeneralSystemParameter.UseTempAccessActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USETEMPACCESS";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseTempAccessActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_MED_MNGMT")) != objGeneralSystemParameter.UseMedicalManagement && this.CheckActivationCode("USEMEDICALMANAGEMENT", objGeneralSystemParameter.UseMedicalManagementActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEMEDICALMANAGEMENT";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseMedicalManagementActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("IS_ELASTIC_ENABLED")) != objGeneralSystemParameter.UseDocumentSearch && this.CheckActivationCode("USEDOCUMENTSEARCH", objGeneralSystemParameter.UseDocumentSearchActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEDOCUMENTSEARCH";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseDocumentSearchActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("ODG_RTW_ENABLE")) != objGeneralSystemParameter.ODGRTWEnable && this.CheckActivationCode("ODGRTWENABLE", objGeneralSystemParameter.ODGRTWEnableActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "ODGRTWENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ODGRTWEnableActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("ODG_RISKSCORE_Enable")) != objGeneralSystemParameter.ODGRiskScoreEnable && this.CheckActivationCode("ODGRISKSCOREENABLE", objGeneralSystemParameter.ODGRiskScoreEnableActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "ODGRISKSCOREENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ODGRiskScoreEnableActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_XYBION_MBR")) != objGeneralSystemParameter.XybionMBREnable && this.CheckActivationCode("XYBIONMBRENABLE", objGeneralSystemParameter.XybionMBREnableActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "XYBIONMBRENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.XybionMBREnableActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("ODG_RC_ENABLE")) != objGeneralSystemParameter.ODGRCENABLE && this.CheckActivationCode("ODGRCENABLE", objGeneralSystemParameter.ODGRCENABLEActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "ODGRCENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ODGRCENABLEActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (this.GetEvalExpirationSetting(objSettings.RetrieveSystemSettings("EVAL_EXPIRATION_TIME")) != objGeneralSystemParameter.ExtendEvaluationMode && this.CheckActivationCode("EXTENDEVALUATIONMODE", objGeneralSystemParameter.ExtendEvaluationModeActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "EXTENDEVALUATIONMODE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ExtendEvaluationModeActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_ENTITY_CLEANUP")) != objGeneralSystemParameter.UseEntityCleanUp && this.CheckActivationCode("USEENTITYCLEANUP", objGeneralSystemParameter.UseEntityCleanUpActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEENTITYCLEANUP";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseEntityCleanUpActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToInteger(objSettings.RetrieveSystemSettings("FAS_SYSTEM")) != objGeneralSystemParameter.FASSystem && this.CheckActivationCode("FASSYSTEM", objGeneralSystemParameter.FASSystemActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "FASSYSTEM";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.FASSystemActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objSettings.UseTAndE != objGeneralSystemParameter.UseTnE && this.CheckActivationCode("USETNE", objGeneralSystemParameter.UseTnEActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USETNE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseTnEActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_XYBION_DOC_KEY")) != objGeneralSystemParameter.UseXybionDocumentSystem && this.CheckActivationCode("USEXYBIONDOCUMENTSYSTEM", objGeneralSystemParameter.UseXybionDocumentSystemActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEXYBIONDOCUMENTSYSTEM";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseXybionDocumentSystemActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (this.GetEncryptedSetting("USE_PROGNOTE_OUTLK", userLogin.objRiskmasterDatabase.ConnectionString) != objGeneralSystemParameter.UseProgressNotesUsingOutlook && this.CheckActivationCode("USEPROGRESSNOTESUSINGOUTLOOK", objGeneralSystemParameter.UseProgressNotesUsingOutlookActivationCode, userLogin, logger))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEPROGRESSNOTESUSINGOUTLOOK";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseProgressNotesUsingOutlookActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            return lstLicenseModule;
        }

        /// <summary>
        /// Gets Method for thr the Activation Code Setting..
        /// </summary>
        /// <param name="objActivationCodeParams">ActivationCodeParams Instance.</param>
        /// <returns>Method for thr the Activation Code.</returns>
        internal string GetValidationMethod(ActivationCodeParams objActivationCodeParams)
        {
            string methodName = string.Empty;
            switch (objActivationCodeParams.ModuleName.ToUpper())
            {
                case "USEGCLOB":
                    methodName = "SystemParameterAdaptor.UseLOB";
                    objActivationCodeParams.LobShortCode = "GC";
                    break;
                case "USEDILOB":
                    methodName = "SystemParameterAdaptor.UseLOB";
                    objActivationCodeParams.LobShortCode = "DI";
                    break;
                case "USEPCLOB":
                    methodName = "SystemParameterAdaptor.UseLOB";
                    objActivationCodeParams.LobShortCode = "PC";
                    break;
                case "USEVALOB":
                    methodName = "SystemParameterAdaptor.UseLOB";
                    objActivationCodeParams.LobShortCode = "VA";
                    break;
                case "USEWCLOB":
                    methodName = "SystemParameterAdaptor.UseLOB";
                    objActivationCodeParams.LobShortCode = "WC";
                    break;
                case "USEHCLOB":
                    methodName = "SystemParameterAdaptor.UseLOB";
                    objActivationCodeParams.LobShortCode = "HC";
                    break;
                case "USELCLOB":
                    methodName = "SystemParameterAdaptor.UseLOB";
                    objActivationCodeParams.LobShortCode = "LC";
                    break;
                case "USECASEMGMT":
                    methodName = "SystemParameterAdaptor.UseCaseMgt";
                    break;
                case "USESCRIPTEDITOR":
                    methodName = "SystemParameterAdaptor.UseScriptEditor";
                    break;
                case "USECLAIMDELTOOL":
                    methodName = "SystemParameterAdaptor.UseClaimDelTool";
                    break;
                case "USECARRIERCLAIMS":
                    methodName = "SystemParameterAdaptor.UseCarrierClaims";
                    break;
                case "USEBRS":
                    methodName = "SystemParameterAdaptor.UseBRS";
                    break;
                case "USEENHPOL":
                    methodName = "SystemParameterAdaptor.UseEnhPol";
                    break;
                case "BILLINGFLAG":
                    methodName = "SystemParameterAdaptor.UsePolicyBilling";
                    break;
                case "USEINCIDENTCOLLECTION":
                    methodName = "SystemParameterAdaptor.UseIncidentCollection";
                    break;
                case "USEDATACOLLECTIONTEMPLATES":
                    methodName = "SystemParameterAdaptor.UseDataCollectionTemplates";
                    break;
                case "USEPAPERVISIONINTERFACE":
                    methodName = "SystemParameterAdaptor.UsePaperVisionInterface";
                    break;
                case "USEMEDIAVIEWINTERFACE":
                    methodName = "SystemParameterAdaptor.UseMediaViewInterface";
                    break;
                case "USEPSOREPORTINGSYS":
                    methodName = "SystemParameterAdaptor.UsePSOReportingSys";
                    break;
                case "USESSO":
                    methodName = "SystemParameterAdaptor.UseSSO";
                    break;
                case "USERULEENGINE":
                    methodName = "SystemParameterAdaptor.UseRuleEngine";
                    break;
                case "USETOKEN":
                    methodName = "SystemParameterAdaptor.UseToken";
                    break;
                case "USETEMPACCESS":
                    methodName = "SystemParameterAdaptor.UseTempAccess";
                    break;
                case "USEMEDICALMANAGEMENT":
                    methodName = "SystemParameterAdaptor.UseMedicalManagement";
                    break;
                case "USEDOCUMENTSEARCH":
                    methodName = "SystemParameterAdaptor.UseDocumentSearch";
                    break;
                case "ODGRISKSCOREENABLE":
                    methodName = "SystemParameterAdaptor.UseODGMT";
                    break;
                case "ODGRTWENABLE":
                    methodName = "SystemParameterAdaptor.UseODGRTW";
                    break;
                case "XYBIONMBRENABLE":
                    methodName = "SystemParameterAdaptor.UseXybionMBR";
                    break;
                case "ODGRCENABLE":
                    methodName = "SystemParameterAdaptor.UseODGRC";
                    break;
                case "EXTENDEVALUATIONMODE":
                    methodName = "SystemParameterAdaptor.UseExtendEvaluationMode";
                    break;
                case "USEXYBIONDOCUMENTSYSTEM":
                    methodName = "SystemParameterAdaptor.UseXybionDocumentInterface";
                    break;
                case "USEENTITYCLEANUP":
                    methodName = "SystemParameterAdaptor.UseEntityCleanUp";
                    break;
                case "USEPROGRESSNOTESUSINGOUTLOOK":
                    methodName = "SystemParameterAdaptor.UseProgressNoteUsingOutlook";
                    break;
                case "FASSYSTEM":
                    methodName = "SystemParameterAdaptor.UseIBMFASSystem";
                    break;
                case "USETNE":
                    methodName = "SysParmTnEAdaptor.SavePermission";
                    break;
                default:
                    break;
            }

            return methodName;
        }

        private bool CheckActivationCode(string key, string activationCode, UserLogin userLogin, ILogger<GeneralSystemParameterController> logger)
        {
            if (string.IsNullOrEmpty(activationCode))
            {
                string errorMessage = Globalization.GetString("SystemParameter.IncorrectActivationCode", userLogin.ClientId, userLogin.objUser.NlsCode.ToString());
                logger.LogError(key + " - " + errorMessage);
                throw new Exception(key + " - " + errorMessage);
            }
            else
            {
                return true;
            }
        }

        private bool GetDBSetting(string key, string conStr, int clientId)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            dictParams.Add("KEY", key);
            return Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(conStr, "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME= ~KEY~", dictParams), clientId);
        }

        private bool GetEncryptedSetting(string key, string conStr)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            dictParams.Add("KEY", key);
            string encryptString = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(conStr, "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME= ~KEY~", dictParams));
            string decryptedString = RMCryptography.DecryptString(encryptString);
            return Conversion.ConvertStrToBool(decryptedString.Split(':')[0]);
        }

        private int GetEvalExpirationSetting(string value)
        {
            int evalDays = 60;
            if (!string.IsNullOrEmpty(value))
            {
                evalDays = Conversion.ConvertStrToInteger(value);
            }

            return evalDays;
        }
    }
}
