// <copyright file="ActivationCodeHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Utilities.API.Controllers;
    using Utilities.Application.Models;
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
        /// <returns>ActivationCode Detail List.</returns>
        internal List<ActivationCodeParams> PreSaveValidation(GeneralSystemParameter objGeneralSystemParameter, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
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

            objGeneralSystemParameter.TMDiaryUserIdList = new List<string>();
            foreach (UserGroup userGroup in objGeneralSystemParameter.TMDiaryUsersList)
            {
                objGeneralSystemParameter.TMDiaryUserIdList.Add(userGroup.Type + "_" + userGroup.Id);
            }

            objGeneralSystemParameter.StratawareUserID = 0;
            if (!object.ReferenceEquals(objGeneralSystemParameter.StratawareUserName, null))
            {
                objGeneralSystemParameter.StratawareUserID = objGeneralSystemParameter.StratawareUserName.Id;
            }

            objGeneralSystemParameter.DocAttachNotficationDefaultUser = 0;
            if (!object.ReferenceEquals(objGeneralSystemParameter.DocAttachNotficationDefaultUserName, null))
            {
                objGeneralSystemParameter.DocAttachNotficationDefaultUser = objGeneralSystemParameter.DocAttachNotficationDefaultUserName.Id;
            }

            List<ActivationCodeParams> lstLicenseModule = new List<ActivationCodeParams>();
            ActivationCodeParams objActivationCodeParams;

            this.LobLicenceModules(objGeneralSystemParameter, objSettings, userLogin, ref lstLicenseModule);
            this.ThirdPartyModules(objGeneralSystemParameter, objSettings, userLogin, ref lstLicenseModule);
            this.LicencedModules(objGeneralSystemParameter, objSettings, userLogin, ref lstLicenseModule);
            this.ODGModules(objGeneralSystemParameter, objSettings, userLogin, ref lstLicenseModule);
            this.FundsModules(objGeneralSystemParameter, objSettings, userLogin, ref lstLicenseModule);
            this.ScriptAndToolsModules(objGeneralSystemParameter, objSettings, userLogin, ref lstLicenseModule);
            this.OtherModules(objGeneralSystemParameter, objSettings, userLogin, ref lstLicenseModule);
            this.PreSaveValidationForRS(objGeneralSystemParameter, objSettings, userLogin, ref lstLicenseModule);

            if (objGeneralSystemParameter.UseProgressNotesUsingOutlook && this.GetEncryptedSetting("USE_PROGNOTE_OUTLK", userLogin.objRiskmasterDatabase.ConnectionString) != objGeneralSystemParameter.UseProgressNotesUsingOutlook && this.CheckActivationCode("USEPROGRESSNOTESUSINGOUTLOOK", objGeneralSystemParameter.UseProgressNotesUsingOutlookActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEPROGRESSNOTESUSINGOUTLOOK";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseProgressNotesUsingOutlookActivationCode;
                objGeneralSystemParameter.UseProgressNotesUsingOutlookActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseCopart && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_COPART")) != objGeneralSystemParameter.UseCopart && this.CheckActivationCode("USECOPART", objGeneralSystemParameter.UseCopartActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USECOPART";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseCopartActivationCode;
                objGeneralSystemParameter.UseCopartActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }
			
            if (objGeneralSystemParameter.UseVerisk && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_VERISK")) != objGeneralSystemParameter.UseVerisk && this.CheckActivationCode("USEVERISK", objGeneralSystemParameter.UseVeriskActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEVERISK";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseVeriskActivationCode;
                objGeneralSystemParameter.UseVeriskActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseWorkflow && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_WORKFLOW")) != objGeneralSystemParameter.UseWorkflow && this.CheckActivationCode("USEWORKFLOW", objGeneralSystemParameter.UseWorkflowActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEWORKFLOW";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseWorkflowActivationCode;
                objGeneralSystemParameter.UseWorkflowActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseFrancoSignor && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_FRANCO_SIGNOR")) != objGeneralSystemParameter.UseFrancoSignor && this.CheckActivationCode("USEFRANCOSIGNOR", objGeneralSystemParameter.UseFrancoSignorActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEFRANCOSIGNOR";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseFrancoSignorActivationCode;
                objGeneralSystemParameter.UseFrancoSignorActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            // ivans starts
            if (objGeneralSystemParameter.UseIvans && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_IVANS")) != objGeneralSystemParameter.UseIvans && this.CheckActivationCode("USEIVANS", objGeneralSystemParameter.UseIvansActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEIVANS";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseIvansActivationCode;
                objGeneralSystemParameter.UseIvansActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            // ivans ends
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
                case "USECLIENTPROGRAM":
                    methodName = "SystemParameterAdaptor.UseClientProgram";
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
                case "USECOPART":
                    methodName = "SystemParameterAdaptor.UseCopart";
                    break;
                case "USEVERISK":
                    methodName = "SystemParameterAdaptor.UseVerisk";
                    break;
                case "USEWORKFLOW":
                    methodName = "SystemParameterAdaptor.UseWorkflow";
                    break;
                case "USEFRANCOSIGNOR":
                    methodName = "SystemParameterAdaptor.UseFrancoSignor";
                    break;
                case "USERISKSTREAM":
                    methodName = "SystemParameterAdaptor.UseRiskStream";
                    break;
					
					// ivasns starts
                case "USEIVANS":
                    methodName = "SystemParameterAdaptor.UseIvans";
                    break;

                // ivans ends
                default:
                    break;
            }

            return methodName;
        }

        private bool CheckActivationCode(string key, string activationCode, UserLogin userLogin)
        {
            if (string.IsNullOrEmpty(activationCode))
            {
                throw new Exception(string.Format(Globalization.GetString("SystemParameter.IncorrectActivationCode", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()), key));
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
                evalDays = Conversion.ConvertStrToInteger(RMCryptography.DecryptString(value));
            }

            return evalDays;
        }

        private void LobLicenceModules(GeneralSystemParameter objGeneralSystemParameter, SysSettings objSettings, UserLogin userLogin, ref List<ActivationCodeParams> lstLicenseModule)
        {
            ActivationCodeParams objActivationCodeParams;
            if (objGeneralSystemParameter.UseGCLOB && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_GC_LOB")) != objGeneralSystemParameter.UseGCLOB && this.CheckActivationCode("UseGCLOB", objGeneralSystemParameter.UseGCLobActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "UseGCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseGCLobActivationCode;
                objGeneralSystemParameter.UseGCLobActivationCode = string.Empty;
                objActivationCodeParams.LobShortCode = "GC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseDILOB && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_DI_LOB")) != objGeneralSystemParameter.UseDILOB && this.CheckActivationCode("USEDILOB", objGeneralSystemParameter.UseDILobActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEDILOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseDILobActivationCode;
                objGeneralSystemParameter.UseDILobActivationCode = string.Empty;
                objActivationCodeParams.LobShortCode = "DI";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UsePCLOB && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_PC_LOB")) != objGeneralSystemParameter.UsePCLOB && this.CheckActivationCode("USEPCLOB", objGeneralSystemParameter.UsePCLobActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEPCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UsePCLobActivationCode;
                objGeneralSystemParameter.UsePCLobActivationCode = string.Empty;
                objActivationCodeParams.LobShortCode = "PC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseVALOB && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_VA_LOB")) != objGeneralSystemParameter.UseVALOB && this.CheckActivationCode("USEVALOB", objGeneralSystemParameter.UseVALobActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEVALOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseVALobActivationCode;
                objGeneralSystemParameter.UseVALobActivationCode = string.Empty;
                objActivationCodeParams.LobShortCode = "VA";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseWCLOB && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_WC_LOB")) != objGeneralSystemParameter.UseWCLOB && this.CheckActivationCode("USEWCLOB", objGeneralSystemParameter.UseWCLobActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEWCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseWCLobActivationCode;
                objGeneralSystemParameter.UseWCLobActivationCode = string.Empty;
                objActivationCodeParams.LobShortCode = "WC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseHCLOB && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_HC_LOB")) != objGeneralSystemParameter.UseHCLOB && this.CheckActivationCode("USEHCLOB", objGeneralSystemParameter.UseHCLobActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEHCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseHCLobActivationCode;
                objGeneralSystemParameter.UseHCLobActivationCode = string.Empty;
                objActivationCodeParams.LobShortCode = "HC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseLCLOB && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_LC_LOB")) != objGeneralSystemParameter.UseLCLOB && this.CheckActivationCode("USELCLOB", objGeneralSystemParameter.UseLCLobActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USELCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseLCLobActivationCode;
                objGeneralSystemParameter.UseLCLobActivationCode = string.Empty;
                objActivationCodeParams.LobShortCode = "LC";
                lstLicenseModule.Add(objActivationCodeParams);
            }
        }

        private void ThirdPartyModules(GeneralSystemParameter objGeneralSystemParameter, SysSettings objSettings, UserLogin userLogin, ref List<ActivationCodeParams> lstLicenseModule)
        {
            ActivationCodeParams objActivationCodeParams;
            if (objGeneralSystemParameter.UsePaperVisionInterface && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_PAPERVISION")) != objGeneralSystemParameter.UsePaperVisionInterface && this.CheckActivationCode("USEPAPERVISIONINTERFACE", objGeneralSystemParameter.UsePaperVisionInterfaceActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEPAPERVISIONINTERFACE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UsePaperVisionInterfaceActivationCode;
                objGeneralSystemParameter.UsePaperVisionInterfaceActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseMediaViewInterface && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("SHOW_MEDIA_VIEW")) != objGeneralSystemParameter.UseMediaViewInterface && this.CheckActivationCode("USEMEDIAVIEWINTERFACE", objGeneralSystemParameter.UseMediaViewInterfaceActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEMEDIAVIEWINTERFACE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseMediaViewInterfaceActivationCode;
                objGeneralSystemParameter.UseMediaViewInterfaceActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseMedicalManagement && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_MED_MNGMT")) != objGeneralSystemParameter.UseMedicalManagement && this.CheckActivationCode("USEMEDICALMANAGEMENT", objGeneralSystemParameter.UseMedicalManagementActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEMEDICALMANAGEMENT";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseMedicalManagementActivationCode;
                objGeneralSystemParameter.UseMedicalManagementActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.XybionMBREnable && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_XYBION_MBR")) != objGeneralSystemParameter.XybionMBREnable && this.CheckActivationCode("XYBIONMBRENABLE", objGeneralSystemParameter.XybionMBREnableActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "XYBIONMBRENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.XybionMBREnableActivationCode;
                objGeneralSystemParameter.XybionMBREnableActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseXybionDocumentSystem && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_XYBION_DOC_KEY")) != objGeneralSystemParameter.UseXybionDocumentSystem && this.CheckActivationCode("USEXYBIONDOCUMENTSYSTEM", objGeneralSystemParameter.UseXybionDocumentSystemActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEXYBIONDOCUMENTSYSTEM";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseXybionDocumentSystemActivationCode;
                objGeneralSystemParameter.UseXybionDocumentSystemActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }
            if (objGeneralSystemParameter.UseDocumentSearch && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("IS_ELASTIC_ENABLED")) != objGeneralSystemParameter.UseDocumentSearch && this.CheckActivationCode("USEDOCUMENTSEARCH", objGeneralSystemParameter.UseDocumentSearchActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEDOCUMENTSEARCH";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseDocumentSearchActivationCode;
                objGeneralSystemParameter.UseDocumentSearchActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.FASSystem != 0 && Conversion.ConvertStrToInteger(objSettings.RetrieveSystemSettings("FAS_SYSTEM")) != objGeneralSystemParameter.FASSystem && this.CheckActivationCode("FASSYSTEM", objGeneralSystemParameter.FASSystemActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "FASSYSTEM";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.FASSystemActivationCode;
                objGeneralSystemParameter.FASSystemActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

        }

        private void LicencedModules(GeneralSystemParameter objGeneralSystemParameter, SysSettings objSettings, UserLogin userLogin, ref List<ActivationCodeParams> lstLicenseModule)
        {
            ActivationCodeParams objActivationCodeParams;
            if (objGeneralSystemParameter.UseIncidentCollection == -2 && Conversion.ConvertStrToInteger(objSettings.RetrieveSystemSettings("USE_INCIDENT_DATA")) != objGeneralSystemParameter.UseIncidentCollection && this.CheckActivationCode("USEINCIDENTCOLLECTION", objGeneralSystemParameter.UseIncidentCollectionActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEINCIDENTCOLLECTION";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseIncidentCollectionActivationCode;
                objGeneralSystemParameter.UseIncidentCollectionActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseToken == -2 && Conversion.ConvertStrToInteger(objSettings.RetrieveSystemSettings("USE_TOKEN")) != objGeneralSystemParameter.UseToken && this.CheckActivationCode("USETOKEN", objGeneralSystemParameter.UseTokenActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USETOKEN";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseTokenActivationCode;
                objGeneralSystemParameter.UseTokenActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseTempAccess == -2 && Conversion.ConvertStrToInteger(objSettings.RetrieveSystemSettings("USE_TEMP_ACCESS_LINK")) != objGeneralSystemParameter.UseTempAccess && this.CheckActivationCode("USETEMPACCESS", objGeneralSystemParameter.UseTempAccessActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USETEMPACCESS";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseTempAccessActivationCode;
                objGeneralSystemParameter.UseTempAccessActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

        }

        private void ODGModules(GeneralSystemParameter objGeneralSystemParameter, SysSettings objSettings, UserLogin userLogin, ref List<ActivationCodeParams> lstLicenseModule)
        {
            ActivationCodeParams objActivationCodeParams;
            if (objGeneralSystemParameter.ODGRTWEnable && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("ODG_RTW_ENABLE")) != objGeneralSystemParameter.ODGRTWEnable && this.CheckActivationCode("ODGRTWENABLE", objGeneralSystemParameter.ODGRTWEnableActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "ODGRTWENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ODGRTWEnableActivationCode;
                objGeneralSystemParameter.ODGRTWEnableActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.ODGRiskScoreEnable && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("ODG_RISKSCORE_Enable")) != objGeneralSystemParameter.ODGRiskScoreEnable && this.CheckActivationCode("ODGRISKSCOREENABLE", objGeneralSystemParameter.ODGRiskScoreEnableActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "ODGRISKSCOREENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ODGRiskScoreEnableActivationCode;
                objGeneralSystemParameter.ODGRiskScoreEnableActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.ODGRCENABLE && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("ODG_RC_ENABLE")) != objGeneralSystemParameter.ODGRCENABLE && this.CheckActivationCode("ODGRCENABLE", objGeneralSystemParameter.ODGRCENABLEActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "ODGRCENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ODGRCENABLEActivationCode;
                objGeneralSystemParameter.ODGRCENABLEActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

        }

        private void FundsModules(GeneralSystemParameter objGeneralSystemParameter, SysSettings objSettings, UserLogin userLogin, ref List<ActivationCodeParams> lstLicenseModule)
        {
            ActivationCodeParams objActivationCodeParams;
            if (objGeneralSystemParameter.UseBRS && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_BRS")) != objGeneralSystemParameter.UseBRS && this.CheckActivationCode("USEBRS", objGeneralSystemParameter.UseBRSActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEBRS";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseBRSActivationCode;
                objGeneralSystemParameter.UseBRSActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseTnE && objSettings.UseTAndE != objGeneralSystemParameter.UseTnE && this.CheckActivationCode("USETNE", objGeneralSystemParameter.UseTnEActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USETNE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseTnEActivationCode;
                objGeneralSystemParameter.UseTnEActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }
        }

        private void ScriptAndToolsModules(GeneralSystemParameter objGeneralSystemParameter, SysSettings objSettings, UserLogin userLogin, ref List<ActivationCodeParams> lstLicenseModule)
        {
            ActivationCodeParams objActivationCodeParams;
            if (objGeneralSystemParameter.UseScriptEditor && this.GetDBSetting("SCRPT_EDI_FLAG", userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId) != objGeneralSystemParameter.UseScriptEditor && this.CheckActivationCode("USESCRIPTEDITOR", objGeneralSystemParameter.UseScriptEditorActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USESCRIPTEDITOR";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseScriptEditorActivationCode;
                objGeneralSystemParameter.UseScriptEditorActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseClaimDelTool && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_CLAIM_DEL_TOOL")) != objGeneralSystemParameter.UseClaimDelTool && this.CheckActivationCode("USECLAIMDELTOOL", objGeneralSystemParameter.UseClaimDelToolActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USECLAIMDELTOOL";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseClaimDelToolActivationCode;
                objGeneralSystemParameter.UseClaimDelToolActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseRuleEngine && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_RULE_ENGINE")) != objGeneralSystemParameter.UseRuleEngine && this.CheckActivationCode("USERULEENGINE", objGeneralSystemParameter.UseRuleEngineActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USERULEENGINE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseRuleEngineActivationCode;
                objGeneralSystemParameter.UseRuleEngineActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseEntityCleanUp && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_ENTITY_CLEANUP")) != objGeneralSystemParameter.UseEntityCleanUp && this.CheckActivationCode("USEENTITYCLEANUP", objGeneralSystemParameter.UseEntityCleanUpActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEENTITYCLEANUP";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseEntityCleanUpActivationCode;
                objGeneralSystemParameter.UseEntityCleanUpActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }
        }

        private void OtherModules(GeneralSystemParameter objGeneralSystemParameter, SysSettings objSettings, UserLogin userLogin, ref List<ActivationCodeParams> lstLicenseModule)
        {
            ActivationCodeParams objActivationCodeParams;
            if (objGeneralSystemParameter.UseCaseMgmt && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("CASE_MGT_FLAG")) != objGeneralSystemParameter.UseCaseMgmt && this.CheckActivationCode("USECASEMGMT", objGeneralSystemParameter.UseCaseMgmtActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USECASEMGMT";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseCaseMgmtActivationCode;
                objGeneralSystemParameter.UseCaseMgmtActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseClientProgram && this.GetDBSetting("USE_CLIENT_PROGRAM", userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId) != objGeneralSystemParameter.UseClientProgram && this.CheckActivationCode("USECLIENTPROGRAM", objGeneralSystemParameter.UseClientProgramActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USECLIENTPROGRAM";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseClientProgramActivationCode;
                objGeneralSystemParameter.UseClientProgramActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseDataCollectionTemplates && this.GetEncryptedSetting("USE_DC_TEMPLATES", userLogin.objRiskmasterDatabase.ConnectionString) != objGeneralSystemParameter.UseDataCollectionTemplates && this.CheckActivationCode("USEDATACOLLECTIONTEMPLATES", objGeneralSystemParameter.UseDataCollectionTemplatesActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEDATACOLLECTIONTEMPLATES";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseDataCollectionTemplatesActivationCode;
                objGeneralSystemParameter.UseDataCollectionTemplatesActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UsePSOReportingSys && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("PSO_REP_FLAG")) != objGeneralSystemParameter.UsePSOReportingSys && this.CheckActivationCode("USEPSOREPORTINGSYS", objGeneralSystemParameter.UsePSOReportingSysActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEPSOREPORTINGSYS";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UsePSOReportingSysActivationCode;
                objGeneralSystemParameter.UsePSOReportingSysActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseSSO && this.GetDBSetting("USE_SSO", userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId) != objGeneralSystemParameter.UseSSO && this.CheckActivationCode("USESSO", objGeneralSystemParameter.UseSSOActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USESSO";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseSSOActivationCode;
                objGeneralSystemParameter.UseSSOActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (this.GetEvalExpirationSetting(objSettings.RetrieveSystemSettings("EVAL_EXPIRATION_TIME")) != objGeneralSystemParameter.ExtendEvaluationMode && this.CheckActivationCode("EXTENDEVALUATIONMODE", objGeneralSystemParameter.ExtendEvaluationModeActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "EXTENDEVALUATIONMODE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ExtendEvaluationModeActivationCode;
                objGeneralSystemParameter.ExtendEvaluationModeActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }
        }

        private void PreSaveValidationForRS(GeneralSystemParameter objGeneralSystemParameter, SysSettings objSettings, UserLogin userLogin, ref List<ActivationCodeParams> lstLicenseModule)
        {
            ActivationCodeParams objActivationCodeParams;
            objGeneralSystemParameter.RSClaimTypeIdList = new List<int>();
            foreach (Codes code in objGeneralSystemParameter.RSClaimType)
            {
                objGeneralSystemParameter.RSClaimTypeIdList.Add(code.Id);
            }

            objGeneralSystemParameter.RSDiaryUserIdList = new List<string>();
            foreach (UserGroup userGroup in objGeneralSystemParameter.RSDiaryUsersList)
            {
                objGeneralSystemParameter.RSDiaryUserIdList.Add(userGroup.Type + "_" + userGroup.Id);
            }

            if (objGeneralSystemParameter.UseRiskStream && Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_RISKSTREAM")) != objGeneralSystemParameter.UseRiskStream && this.CheckActivationCode("USERISKSTREAM", objGeneralSystemParameter.UseRiskStreamActivationCode, userLogin))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USERISKSTREAM";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseRiskStreamActivationCode;
                objGeneralSystemParameter.UseRiskStreamActivationCode = string.Empty;
                lstLicenseModule.Add(objActivationCodeParams);
            }
        }
    }
}
