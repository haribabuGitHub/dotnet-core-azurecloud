// <copyright file="UtilitiesHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Model;
    using Claims.Models;
    using Claims.Security;
    using Claims.UtilitiesAPI.Models;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;

    /// <summary>
    /// Constant Id.
    /// </summary>
    internal enum ConstantId
    {
        /// <summary>
        /// Zero - 0.
        /// </summary>
        Zero,

        /// <summary>
        /// One -1.
        /// </summary>
        One,

        /// <summary>
        /// Two -2.
        /// </summary>
        Two,

        /// <summary>
        /// Three -3.
        /// </summary>
        Three,

        /// <summary>
        /// Four -4.
        /// </summary>
        Four,

        /// <summary>
        /// Five -5.
        /// </summary>
        Five,

        /// <summary>
        /// Six -6.
        /// </summary>
        Six,

        /// <summary>
        /// Seven -7.
        /// </summary>
        Seven,

        /// <summary>
        /// Eight -8.
        /// </summary>
        Eight,

        /// <summary>
        /// Nine -9.
        /// </summary>
        Nine,

        /// <summary>
        /// Ten -10.
        /// </summary>
        Ten,

        /// <summary>
        /// Eleven -11.
        /// </summary>
        Eleven,

        /// <summary>
        /// Twelve -12.
        /// </summary>
        Twelve,

        /// <summary>
        /// Thirteen -13.
        /// </summary>
        Thirteen,

        /// <summary>
        /// Fourteen -14.
        /// </summary>
        Fourteen,

        /// <summary>
        /// Fifteen -15.
        /// </summary>
        Fifteen,

        /// <summary>
        /// Twenty -20.
        /// </summary>
        Twenty = 20,

        /// <summary>
        /// Thirty -30.
        /// </summary>
        Thirty = 30,
    }

    /// <summary>
    /// Helper Class for Utilities.
    /// </summary>
    internal class UtilitiesHelper
    {
        /// <summary>
        /// Loads General System Parameter ListItems.
        /// </summary>
        /// <param name="generalSystemParameter"> GeneralSystemParameter Instance.</param>
        /// <param name="objCache">LocalCache instance.</param>
        /// <param name="userLogin">Userlogin instance.</param>
        /// <param name="configKeys">Appsetting Keys.</param>
        /// <param name="connectionStringKeys">connectionString Keys.</param>
        /// <param name="authToken">Authentication Token.</param>
        internal void LoadGeneralSystemParameter(GeneralSystemParameter generalSystemParameter, LocalCache objCache, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken)
        {
            generalSystemParameter.TxtDaysnHours = (generalSystemParameter.EnhNoteTime > 0) ? generalSystemParameter.EnhNoteTime + " hours" : generalSystemParameter.EnhNoteTime + " hour";

            this.SetOrghInfo(generalSystemParameter.AutoFillDpteid, objCache);
            this.SetOrghInfo(generalSystemParameter.DepartmentCode, objCache);
            this.SetOrghInfo(generalSystemParameter.DepartmentCode360, objCache);

            this.SetCodeInfo(generalSystemParameter.CanvasDocumentType, objCache);
            this.SetCodeInfo(generalSystemParameter.EventTypeCode360, objCache);
            this.SetCodeInfo(generalSystemParameter.EventStatusCode360, objCache);
            this.SetCodeInfo(generalSystemParameter.PolicyLobCodeGC360, objCache);
            this.SetCodeInfo(generalSystemParameter.ClaimTypeCodeGC360, objCache);
            this.SetCodeInfo(generalSystemParameter.PolicyLobCodeVA360, objCache);
            this.SetCodeInfo(generalSystemParameter.ClaimTypeCodeVA360, objCache);
            this.SetCodeInfo(generalSystemParameter.ClaimStatusCode360, objCache);
            this.SetCodeInfo(generalSystemParameter.EventTypeCode, objCache);
            this.SetCodeInfo(generalSystemParameter.PolicyLobCode, objCache);
            this.SetCodeInfo(generalSystemParameter.EventStatusCode, objCache);
            this.SetCodeInfo(generalSystemParameter.ClaimTypeCode, objCache);
            this.SetCodeInfo(generalSystemParameter.ClaimStatusCode, objCache);
            this.SetCodeInfo(generalSystemParameter.NoteTypeForMail, objCache);

            generalSystemParameter.TMEmailUsersList = this.SetUserGroupList(generalSystemParameter.TMUserIdList, objCache, userLogin.DatabaseId, connectionStringKeys.RMXSecurity);
            generalSystemParameter.PSOEventTypes = this.SetCodeListInfo(generalSystemParameter.PSOEventIdList, objCache);

            this.SetUserInfo(generalSystemParameter, generalSystemParameter.StratawareUserID, userLogin.DatabaseId, connectionStringKeys.RMXSecurity, objCache);
            this.LoadTandEBankAcc(generalSystemParameter, userLogin);
            this.LoadDropDownLists(generalSystemParameter, userLogin, configKeys, connectionStringKeys, authToken);
        }

        /// <summary>
        /// Sets CodeList Details.
        /// </summary>
        /// <param name="sourceCode">Code Id List.</param>
        /// <param name="objCache">LocalCache Instance.</param>
        /// <returns>CodeList.</returns>
        internal List<Codes> SetCodeListInfo(string sourceCode, LocalCache objCache)
        {
            Codes code;
            string[] sourceCodeArray = sourceCode.Split(' ');
            List<Codes> lstCodes = new List<Codes>();
            foreach (string codeId in sourceCodeArray)
            {
                if (!string.IsNullOrEmpty(codeId.Trim()))
                {
                    code = new Codes();
                    code.Id = Conversion.ConvertStrToInteger(codeId);
                    code.Desc = objCache.GetCodeDesc(code.Id);
                    code.ShortCode = objCache.GetShortCode(code.Id);
                    lstCodes.Add(code);
                }
            }

            return lstCodes;
        }

        /// <summary>
        /// Loads OrgHierarchy List.
        /// </summary>
        /// <param name="conString">connection String.</param>
        /// <returns>OrgHierarchy List.</returns>
        internal List<IDictionary<string, object>> LoadOrgHierarchy(string conString)
        {
            List<IDictionary<string, object>> lstOrgHierarchy = new List<IDictionary<string, object>>();
            IDictionary<string, object> objItem;
            using (DbReader objRdr = DbFactory.GetDbReader(conString, "select GLOSSARY_TEXT.table_id,table_name from glossary,GLOSSARY_TEXT where glossary_type_code=5 and GLOSSARY_TEXT.table_id=glossary.table_id"))
            {
                while (objRdr.Read())
                {
                    objItem = new Dictionary<string, object>
                    {
                        { "value", objRdr.GetInt16("table_id") },
                        { "label", objRdr.GetString("table_name") },
                    };
                    lstOrgHierarchy.Add(objItem);
                }
            }

            return lstOrgHierarchy;
        }

        /// <summary>
        /// Loadc TandEBankAcc List.
        /// </summary>
        /// <param name="objGeneralSystemParameter">GeneralSystemParameter Instance.</param>
        /// <param name="objUserLogin">UserLogin Instance.</param>
        internal void LoadTandEBankAcc(GeneralSystemParameter objGeneralSystemParameter, UserLogin objUserLogin)
        {
            int iFlag = 0;
            string sSQL = string.Empty;
            DbReader objRdr = null;
            List<IDictionary<string, object>> lstBankAccount = new List<IDictionary<string, object>>();
            dynamic objBankAccount = null;
            try
            {
                using (objRdr = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, "SELECT USE_SUB_ACCOUNT FROM SYS_PARMS"))
                {
                    if (objRdr.Read())
                    {
                        iFlag = objRdr.GetInt16("USE_SUB_ACCOUNT");
                    }
                }

                if (iFlag == 0)
                {
                    sSQL = "SELECT ACCOUNT_NAME,ACCOUNT_ID FROM ACCOUNT WHERE OWNER_EID=0 OR OWNER_EID IS NULL ORDER BY ACCOUNT_NAME ASC";
                }
                else
                {
                    sSQL = "SELECT SUB_ACC_NAME,SUB_ROW_ID FROM BANK_ACC_SUB WHERE OWNER_EID=0 OR OWNER_EID IS NULL ORDER BY SUB_ACC_NAME ASC";
                }

                using (objRdr = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {
                    while (objRdr.Read())
                    {
                        objBankAccount = new ExpandoObject() as IDictionary<string, object>;
                        objBankAccount.name = objRdr.GetString("ACCOUNT_NAME");
                        objBankAccount.value = objRdr.GetInt32("ACCOUNT_ID");
                        lstBankAccount.Add(objBankAccount);
                    }
                }

                objGeneralSystemParameter.BankAccountList = lstBankAccount;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.LoadTandEBankAcc.Err", objUserLogin.ClientId), p_objEx);
            }
        }

        /// <summary>
        /// Extract ActivationCode Details before Save.
        /// </summary>
        /// <param name="objGeneralSystemParameter">GeneralSystemParameter Instance.</param>
        /// <returns>ActivationCode Detail List.</returns>
        internal List<ActivationCodeParams> PreSaveValidation(GeneralSystemParameter objGeneralSystemParameter)
        {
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
            if (objGeneralSystemParameter.UseGCLOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UseGCLobActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "UseGCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseGCLobActivationCode;
                objActivationCodeParams.LobShortCode = "GC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseDILOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UseDILobActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEDILOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseDILobActivationCode;
                objActivationCodeParams.LobShortCode = "DI";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UsePCLOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UsePCLobActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEPCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UsePCLobActivationCode;
                objActivationCodeParams.LobShortCode = "PC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseVALOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UseVALobActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEVALOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseVALobActivationCode;
                objActivationCodeParams.LobShortCode = "VA";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseWCLOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UseWCLobActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEWCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseWCLobActivationCode;
                objActivationCodeParams.LobShortCode = "WC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseHCLOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UseHCLobActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEHCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseHCLobActivationCode;
                objActivationCodeParams.LobShortCode = "HC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseLCLOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UseLCLobActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USELCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseLCLobActivationCode;
                objActivationCodeParams.LobShortCode = "LC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseCaseMgmt && !string.IsNullOrEmpty(objGeneralSystemParameter.UseCaseMgmtActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USECASEMGMT";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseCaseMgmtActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseScriptEditor && !string.IsNullOrEmpty(objGeneralSystemParameter.UseScriptEditorActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USESCRIPTEDITOR";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseScriptEditorActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseClaimDelTool && !string.IsNullOrEmpty(objGeneralSystemParameter.UseClaimDelToolActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USECLAIMDELTOOL";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseClaimDelToolActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseBRS && !string.IsNullOrEmpty(objGeneralSystemParameter.UseBRSActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEBRS";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseBRSActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.BillingFlag && !string.IsNullOrEmpty(objGeneralSystemParameter.BillingFlagActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "BILLINGFLAG";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.BillingFlagActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseIncidentCollection != 0 && !string.IsNullOrEmpty(objGeneralSystemParameter.UseIncidentCollectionActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEINCIDENTCOLLECTION";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseIncidentCollectionActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseDataCollectionTemplates && !string.IsNullOrEmpty(objGeneralSystemParameter.UseDataCollectionTemplatesActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEDATACOLLECTIONTEMPLATES";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseDataCollectionTemplatesActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UsePaperVisionInterface && !string.IsNullOrEmpty(objGeneralSystemParameter.UsePaperVisionInterfaceActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEPAPERVISIONINTERFACE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UsePaperVisionInterfaceActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseMediaViewInterface && !string.IsNullOrEmpty(objGeneralSystemParameter.UseMediaViewInterfaceActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEMEDIAVIEWINTERFACE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseMediaViewInterfaceActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UsePSOReportingSys && !string.IsNullOrEmpty(objGeneralSystemParameter.UsePSOReportingSysActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEPSOREPORTINGSYS";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UsePSOReportingSysActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseSSO && !string.IsNullOrEmpty(objGeneralSystemParameter.UseSSOActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USESSO";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseSSOActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseRuleEngine && !string.IsNullOrEmpty(objGeneralSystemParameter.UseRuleEngineActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USERULEENGINE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseRuleEngineActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseToken != 0 && !string.IsNullOrEmpty(objGeneralSystemParameter.UseTokenActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USETOKEN";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseTokenActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseTempAccess != 0 && !string.IsNullOrEmpty(objGeneralSystemParameter.UseTempAccessActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USETEMPACCESS";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseTempAccessActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseMedicalManagement && !string.IsNullOrEmpty(objGeneralSystemParameter.UseMedicalManagementActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEMEDICALMANAGEMENT";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseMedicalManagementActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseDocumentSearch && !string.IsNullOrEmpty(objGeneralSystemParameter.UseDocumentSearchActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEDOCUMENTSEARCH";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseDocumentSearchActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.ODGRTWEnable && !string.IsNullOrEmpty(objGeneralSystemParameter.ODGRTWEnableActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "ODGRTWENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ODGRTWEnableActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.ODGRiskScoreEnable && !string.IsNullOrEmpty(objGeneralSystemParameter.ODGRiskScoreEnableActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "ODGRISKSCOREENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ODGRiskScoreEnableActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.XybionMBREnable && !string.IsNullOrEmpty(objGeneralSystemParameter.XybionMBREnableActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "XYBIONMBRENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.XybionMBREnableActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.ODGRCENABLE && !string.IsNullOrEmpty(objGeneralSystemParameter.ODGRCENABLEActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "ODGRCENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ODGRCENABLEActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.ExtendEvaluationMode != 0 && !string.IsNullOrEmpty(objGeneralSystemParameter.ExtendEvaluationModeActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "EXTENDEVALUATIONMODE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ExtendEvaluationModeActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseEntityCleanUp && !string.IsNullOrEmpty(objGeneralSystemParameter.UseEntityCleanUpActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEENTITYCLEANUP";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseEntityCleanUpActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.FASSystem != 0 && !string.IsNullOrEmpty(objGeneralSystemParameter.FASSystemActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "FASSYSTEM";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.FASSystemActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseTnE && !string.IsNullOrEmpty(objGeneralSystemParameter.UseTnEActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USETNE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseTnEActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseXybionDocumentSystem && !string.IsNullOrEmpty(objGeneralSystemParameter.UseXybionDocumentSystemActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEXYBIONDOCUMENTSYSTEM";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseXybionDocumentSystemActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseProgressNotesUsingOutlook && !string.IsNullOrEmpty(objGeneralSystemParameter.UseProgressNotesUsingOutlookActivationCode))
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

        /// <summary>
        /// Sets proper codes to the property.
        /// </summary>
        /// <param name="codes">codes instance.</param>
        /// <param name="objCache">LocalCache instance.</param>
        internal void SetCodeInfo(Codes codes, LocalCache objCache)
        {
            if (codes.Id > 0)
            {
                codes.Desc = objCache.GetCodeDesc(codes.Id);
                codes.ShortCode = objCache.GetShortCode(codes.Id);
            }
            else if (codes.Id == 0 && codes.Desc != string.Empty)
            {
                codes.Id = Convert.ToInt32(codes.Desc);
                codes.Desc = objCache.GetCodeDesc(codes.Id);
                codes.ShortCode = objCache.GetShortCode(codes.Id);
            }
        }

        /// <summary>
        /// Sets UserGroup Details.
        /// </summary>
        /// <param name="sourceCodeList">UserGroup Id List.</param>
        /// <param name="objCache">LocalCache Instance.</param>
        /// <param name="dsnId">DSN Id.</param>
        /// <param name="secConStr">Security Connection String.</param>
        /// <returns>UserGroup List.</returns>
        private List<UserGroup> SetUserGroupList(List<string> sourceCodeList, LocalCache objCache, int dsnId, string secConStr)
        {
            UserGroup userGroup;
            List<UserGroup> lstUserGroup = new List<UserGroup>();
            foreach (string sId in sourceCodeList)
            {
                if (!string.IsNullOrEmpty(sId))
                {
                    userGroup = new UserGroup();
                    userGroup.Id = Conversion.ConvertStrToInteger(sId.Split("_")[1]);
                    if (sId.ToUpper().StartsWith("G"))
                    {
                        userGroup.Type = "Group";
                        userGroup.Name = objCache.GetGroupName(userGroup.Id, dsnId);
                    }
                    else
                    {
                        userGroup.Type = "User";
                        userGroup.Name = objCache.GetSystemLoginName(userGroup.Id, dsnId, secConStr);
                    }

                    lstUserGroup.Add(userGroup);
                }
            }

            return lstUserGroup;
        }

        /// <summary>
        /// Sets CodeList Details.
        /// </summary>
        /// <param name="sourceCode">Code Id List.</param>
        /// <param name="objCache">LocalCache Instance.</param>
        /// <returns>CodeList.</returns>
        private List<Codes> SetCodeListInfo(List<int> sourceCode, LocalCache objCache)
        {
            Codes code;
            List<Codes> lstCodes = new List<Codes>();
            foreach (int codeId in sourceCode)
            {
                code = new Codes();
                code.Id = codeId;
                code.Desc = objCache.GetCodeDesc(code.Id);
                code.ShortCode = objCache.GetShortCode(code.Id);
                lstCodes.Add(code);
            }

            return lstCodes;
        }

        private void LoadDropDownLists(GeneralSystemParameter objGeneralSystemParameter, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            Dictionary<string, string> resoureItem = new Dictionary<string, string>();
            Dictionary<string, string> filteredResoureItem = new Dictionary<string, string>();
            dynamic objItem = null;

            try
            {
                using (var httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri(configKeys.GetValue<string>("ResourceAPIBaseUrl"));
                    httpClient.DefaultRequestHeaders.Accept.Clear();
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", authToken.Replace("bearer", string.Empty));
                    if (configKeys.GetValue<bool>("CloudDeployed"))
                    {
                        httpClient.DefaultRequestHeaders.Add("clientId", objUserLogin.ClientId.ToString());
                    }

                    var response = httpClient.GetAsync("resource/pages/574");
                    {
                        if (response.Result.IsSuccessStatusCode)
                        {
                            resoureItem = JsonConvert.DeserializeObject<Dictionary<string, string>>(response.Result.Content.ReadAsStringAsync().Result);
                        }
                        else
                        {
                            APIMessage objApiMessage = new APIMessage();
                            objApiMessage.Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("ResourceAPI.Get", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result;
                            objApiMessage.Type = MessageType.ERROR;
                            objGeneralSystemParameter.Errors.Add(objApiMessage);
                            return;
                        }
                    }
                }

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("incidentCollection")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "incidentCollection:option1":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "incidentCollection:option2":
                            objItem.value = -1;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "incidentCollection:option3":
                            objItem.value = -2;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.IncidentCollectionList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("orgLevel")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "orgLevel:option1":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option2":
                            objItem.value = 1005;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option3":
                            objItem.value = 1006;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option4":
                            objItem.value = 1007;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option5":
                            objItem.value = 1008;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option6":
                            objItem.value = 1009;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option7":
                            objItem.value = 1010;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option8":
                            objItem.value = 1011;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option9":
                            objItem.value = 1012;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.OrgLevelList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("claimLob")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "claimLob:option1":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "claimLob:option2":
                            objItem.value = 241;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "claimLob:option3":
                            objItem.value = 242;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.ClaimLobList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("ehnNotesSortList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "ehnNotesSortList:option1":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "ehnNotesSortList:option2":
                            objItem.value = 1;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "ehnNotesSortList:option3":
                            objItem.value = 2;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "ehnNotesSortList:option4":
                            objItem.value = 3;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.EhnNotesSortOrderList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("finHistoryEvalList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "finHistoryEvalList:option1":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "finHistoryEvalList:option2":
                            objItem.value = 1;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.FinHistoryEvalList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("autoPopulateClaimList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "autoPopulateClaimList:option0":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "autoPopulateClaimList:option1":
                            objItem.value = 3;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "autoPopulateClaimList:option2":
                            objItem.value = 2;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.AutoPopulateClaimDateRptList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("searchExternalPolicyList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "searchExternalPolicyList:option1":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "searchExternalPolicyList:option2":
                            objItem.value = 1;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.SearchExternalPolicyList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("taskManagerEmailList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "taskManagerEmailList:option0":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "taskManagerEmailList:option1":
                            objItem.value = 1;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "taskManagerEmailList:option2":
                            objItem.value = 2;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.TaskManagerEmailList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("jurisInPolicyTrackingList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "jurisInPolicyTrackingList:option0":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "jurisInPolicyTrackingList:option1":
                            objItem.value = 1;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "jurisInPolicyTrackingList:option2":
                            objItem.value = 2;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.JurisInPolicyTrackingList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("autoAssignAdjusterList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "autoAssignAdjusterList:option0":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "autoAssignAdjusterList:option1":
                            objItem.value = 1;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "autoAssignAdjusterList:option2":
                            objItem.value = 2;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.AutoAssignAdjusterList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("fasSystemList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "fasSystemList:option0":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "fasSystemList:option1":
                            objItem.value = 1;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                    }
                }

                objGeneralSystemParameter.FASSystemList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("fasLocationList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "fasLocationList:option0":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "fasLocationList:option1":
                            objItem.value = 1;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "fasLocationList:option2":
                            objItem.value = 2;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.FASFileLocationList = lstItem;
            }
            catch (Exception ex)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = ex.Message;
                objApiMessage.Type = MessageType.ERROR;
                objGeneralSystemParameter.Errors.Add(objApiMessage);
            }
        }

        private void SetUserInfo(GeneralSystemParameter objGeneralSystemParameter, int stratawareUserId, int dsnId, string secConStr, LocalCache objCache)
        {
            Users userCode = new Users();
            if (stratawareUserId > 0)
            {
                userCode.Id = Convert.ToInt32(stratawareUserId);
                userCode.Name = objCache.GetSystemUserFullName(stratawareUserId, secConStr);
                userCode.LoginName = objCache.GetSystemLoginName(stratawareUserId, dsnId, secConStr);
            }

            objGeneralSystemParameter.StratawareUserName = userCode;
        }

        private void SetOrghInfo(Codes codes, LocalCache objCache)
        {
            if (codes.Id == 0 && codes.Desc != string.Empty)
            {
                if (codes.Desc == "-1")
                {
                    codes.Desc = "0";
                }

                codes.Id = Convert.ToInt32(codes.Desc);
                codes.Desc = objCache.GetEntityLastName(codes.Id);
                codes.ShortCode = objCache.GetEntityAbbreviation(codes.Id);
            }
            else if (codes.Id > 0)
            {
                codes.Desc = objCache.GetEntityLastName(codes.Id);
                codes.ShortCode = objCache.GetEntityAbbreviation(codes.Id);
            }
        }
    }
}