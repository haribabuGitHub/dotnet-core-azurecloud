using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Model;
using Claims.Security;
using Claims.UtilitiesAPI.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;

namespace Claims.UtilitiesAPI.Helpers
{
    internal class UtilitiesHelper
    {
        internal void LoadGeneralSystemParameter(GeneralSystemParameter generalSystemParameter, LocalCache objCache, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            SetOrghInfo(generalSystemParameter.AutoFillDpteid, objCache);
            SetOrghInfo(generalSystemParameter.OrgBillLevelEntityId, objCache);
            SetOrghInfo(generalSystemParameter.DepartmentCode, objCache);
            SetOrghInfo(generalSystemParameter.DepartmentCode360, objCache);
            SetCodeListInfo(generalSystemParameter.PSOEventTypes, generalSystemParameter, objCache);
            GetGeneralSystemParameterListItems(generalSystemParameter, userLogin, configKeys, connectionStringKeys);
        }

        internal void SetOrghInfo(Codes codes, LocalCache objCache)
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
            else
            {
                codes.Desc = objCache.GetEntityLastName(codes.Id);
                codes.ShortCode = objCache.GetEntityAbbreviation(codes.Id);
            }
        }

        internal void SetCodeInfo(Codes codes, LocalCache objCache)
        {
            if (codes.Id == 0 && codes.Desc != string.Empty)
            {
                codes.Id = Convert.ToInt32(codes.Desc);
                codes.Desc = objCache.GetCodeDesc(codes.Id);
                codes.ShortCode = objCache.GetShortCode(codes.Id);
            }
        }

        internal void SetCodeListInfo(List<Dictionary<string, string>> sourceCode, GeneralSystemParameter generalSystemParameter, LocalCache objCache)
        {
            Codes objCode = null;
            if(object.ReferenceEquals(generalSystemParameter.PSOEventTypeCodes, null))
                generalSystemParameter.PSOEventTypeCodes = new List<Codes>();

            foreach (var code in sourceCode)
            {
                if (code.ContainsKey("value"))
                {
                    objCode = new Codes
                    {
                        Desc = code["value"],
                        Id = 0
                    };
                    SetCodeInfo(objCode, objCache);
                    generalSystemParameter.PSOEventTypeCodes.Add(objCode);
                }
            }
        }

        internal void GetGeneralSystemParameterListItems(GeneralSystemParameter objGeneralSystemParameter, UserLogin objUser, IConfiguration configKeys, ConnectionStrings ConnectionStringKeys)
        {
            LoadTandEBankAcc(objGeneralSystemParameter, objUser);
			GetLanguageFormats(objGeneralSystemParameter, objUser);
            LoadDropDownLists(objGeneralSystemParameter, objUser, configKeys, ConnectionStringKeys);
		}       

        internal void LoadTandEBankAcc(GeneralSystemParameter objGeneralSystemParameter, UserLogin objUserLogin)
        {
            string sSQL = string.Empty;
            DbReader objRdr = null;
            List<IDictionary<string, object>> lstBankAccount = new List<IDictionary<string, object>>();
            dynamic objBankAccount = null;
            try
            {
                if (objGeneralSystemParameter.SubBankAcc)
                    sSQL = "SELECT SUB_ACC_NAME,SUB_ROW_ID FROM BANK_ACC_SUB WHERE OWNER_EID=0 OR OWNER_EID IS NULL ORDER BY SUB_ACC_NAME ASC";
                else
                    sSQL = "SELECT ACCOUNT_NAME,ACCOUNT_ID FROM ACCOUNT WHERE OWNER_EID=0 OR OWNER_EID IS NULL ORDER BY ACCOUNT_NAME ASC";

                using (objRdr = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {
                    while (objRdr.Read())
                    {
                        objBankAccount = new ExpandoObject() as IDictionary<string, object>;
                        objBankAccount.name = objRdr.GetString(0);
                        objBankAccount.value = objRdr.GetInt32(1).ToString();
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

        private void GetLanguageFormats(GeneralSystemParameter objGeneralSystemParameter, UserLogin objUserLogin)
		{
            DbReader objRead = null;           
            string sCountryRowId = string.Empty;
            int iDefaultCountry = 0;
            List<RegionalFormat> lstRegionalFormat = new List<RegionalFormat>();
            RegionalFormat objRegionalFormat = null;
            string tempString = string.Empty;
            try
            {
                iDefaultCountry = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, " SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = 'DEFAULT_COUNTRY'"), objUserLogin.ClientId);

                string sSQL = "select CODE_ID,SHORT_CODE,CODE_DESC from CODES_TEXT where CODE_ID in (select CODE_ID from CODES where TABLE_ID=(select TABLE_ID from GLOSSARY where SYSTEM_TABLE_NAME='COUNTRY') and deleted_flag='0')";
                using (objRead = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {
                    while (objRead.Read())
                    {
                        objRegionalFormat = new RegionalFormat();
                        objRegionalFormat.RowId = objRead.GetInt("CODE_ID");
                        sCountryRowId = objRegionalFormat.RowId.ToString();
                        objRegionalFormat.CountryName = Conversion.ConvertObjToStr(objRead.GetValue("SHORT_CODE")) + " " + Conversion.ConvertObjToStr(objRead.GetValue("CODE_DESC"));

                        tempString = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, "SELECT ZIPCODE_FORMATDESC FROM ZIPCODE_FORMAT WHERE COUNTRY_ID=" + sCountryRowId));
                        if (tempString == "0")
                            tempString = string.Empty;
                        objRegionalFormat.ZipCodeFormat = tempString;

                        tempString = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, "SELECT PHONE_FORMATDESC FROM PHONE_FORMAT WHERE COUNTRY_ID=" + sCountryRowId));
                        if (tempString == "0")
                            tempString = string.Empty;
                        objRegionalFormat.PhoneFormat = tempString;

                        string sSql = string.Format("SELECT SSN_FORMATDESC, MASK_LENGTH, MASK_DIRECTION FROM SSN_FORMAT WHERE COUNTRY_ID='{0}'", sCountryRowId);
                        string sSSNDesc = string.Empty;
                        string sMaskDirection = "";
                        int iMaskLength = 0;
                        using (DbReader dbr = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSql))
                        {
                            while (dbr.Read())
                            {
                                if (sSSNDesc == string.Empty)
                                    sSSNDesc = dbr.GetString("SSN_FORMATDESC");
                                else
                                    sSSNDesc = sSSNDesc + " , " + dbr.GetString("SSN_FORMATDESC");
                                iMaskLength = dbr.GetInt16("MASK_LENGTH");
                                sMaskDirection = dbr.GetString("MASK_DIRECTION");
                            }
                        }
                        objRegionalFormat.SSNFormat = (sSSNDesc == "0") ? string.Empty : sSSNDesc;

                        if (string.IsNullOrEmpty(sMaskDirection))
                            objRegionalFormat.MaskDirection = "Left";
                        else
                            objRegionalFormat.MaskDirection = sMaskDirection == "L" ? "Left" : "Right";

                        if (iMaskLength == 0)
                            iMaskLength = 5;
                        objRegionalFormat.MaskLength = iMaskLength;

                        bool bUseGST = false;
                        bool bAutoCalcDescAdj = false;
                        int iGSTLenght = 0;
                        double dblGSTRate = 0;
                        using (DbReader objGSTRdr = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM GST_SETTING WHERE COUNTRY_ID=" + sCountryRowId))
                        {
                            if (objGSTRdr.Read())
                            {
                                bAutoCalcDescAdj = Conversion.ConvertObjToBool(objGSTRdr.GetValue("AUTO_DESC_ADJ"), objUserLogin.ClientId);
                                bUseGST = Conversion.ConvertObjToBool(objGSTRdr.GetValue("USE_GST"), objUserLogin.ClientId);
                                dblGSTRate = Conversion.ConvertObjToDouble(objGSTRdr.GetValue("GST_RATE"), objUserLogin.ClientId);
                                iGSTLenght = Conversion.ConvertObjToInt(objGSTRdr.GetValue("GSTN_LENGTH"), objUserLogin.ClientId);
                            }
                        }
                        objRegionalFormat.UseGST = bUseGST;
                        objRegionalFormat.AutoCalcDescAdj = bAutoCalcDescAdj;
                        objRegionalFormat.GSTNLength = iGSTLenght;
                        objRegionalFormat.GSTRate = dblGSTRate.ToString() + "%";

                        if (iDefaultCountry == Conversion.ConvertStrToInteger(sCountryRowId))
                            objRegionalFormat.DefaultCountry = true;
                        else
                            objRegionalFormat.DefaultCountry = false;

                        lstRegionalFormat.Add(objRegionalFormat);
                    }
                }
                objGeneralSystemParameter.LanguageFormatList = lstRegionalFormat;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.GetLanguageFormats.Err", objUserLogin.ClientId), p_objEx);
            }
        }

        internal List<ActivationCodeParams> PreSaveValidation(GeneralSystemParameter objGeneralSystemParameter)
        {
            List<ActivationCodeParams> lstLicenseModule = new List<ActivationCodeParams>();
            ActivationCodeParams objActivationCodeParams = new ActivationCodeParams();
            if (objGeneralSystemParameter.UseGCLOB && string.IsNullOrEmpty(objGeneralSystemParameter.UseGCLobActivationCode)) {
                objActivationCodeParams.ModuleName = "UseGCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseGCLobActivationCode;
                objActivationCodeParams.LobShortCode = "GC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseDILOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UseDILobActivationCode))
            {
                objActivationCodeParams.ModuleName = "USEDILOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseDILobActivationCode;
                objActivationCodeParams.LobShortCode = "DI";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UsePCLOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UsePCLobActivationCode))
            {
                objActivationCodeParams.ModuleName = "USEPCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UsePCLobActivationCode;
                objActivationCodeParams.LobShortCode = "PC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseVALOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UseVALobActivationCode))
            {
                objActivationCodeParams.ModuleName = "USEVALOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseVALobActivationCode;
                objActivationCodeParams.LobShortCode = "VA";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseWCLOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UseWCLobActivationCode))
            {
                objActivationCodeParams.ModuleName = "USEWCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseWCLobActivationCode;
                objActivationCodeParams.LobShortCode = "WC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseHCLOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UseHCLobActivationCode))
            {
                objActivationCodeParams.ModuleName = "USEHCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseHCLobActivationCode;
                objActivationCodeParams.LobShortCode = "HC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseLCLOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UseLCLobActivationCode))
            {
                objActivationCodeParams.ModuleName = "USELCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseLCLobActivationCode;
                objActivationCodeParams.LobShortCode = "LC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseCaseMgmt && !string.IsNullOrEmpty(objGeneralSystemParameter.UseCaseMgmtActivationCode))
            {
                objActivationCodeParams.ModuleName = "USECASEMGMT";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseCaseMgmtActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseScriptEditor && !string.IsNullOrEmpty(objGeneralSystemParameter.UseScriptEditorActivationCode))
            {
                objActivationCodeParams.ModuleName = "USESCRIPTEDITOR";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseScriptEditorActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseClaimDelTool && !string.IsNullOrEmpty(objGeneralSystemParameter.UseClaimDelToolActivationCode))
            {
                objActivationCodeParams.ModuleName = "USECLAIMDELTOOL";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseClaimDelToolActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseBRS && !string.IsNullOrEmpty(objGeneralSystemParameter.UseBRSActivationCode))
            {
                objActivationCodeParams.ModuleName = "USEBRS";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseBRSActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.BillingFlag && !string.IsNullOrEmpty(objGeneralSystemParameter.BillingFlagActivationCode))
            {
                objActivationCodeParams.ModuleName = "BILLINGFLAG";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.BillingFlagActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseIncidentCollection != "0" && !string.IsNullOrEmpty(objGeneralSystemParameter.UseIncidentCollectionActivationCode))
            {
                objActivationCodeParams.ModuleName = "USEINCIDENTCOLLECTION";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseIncidentCollectionActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UsePSOReportingSys && !string.IsNullOrEmpty(objGeneralSystemParameter.UsePSOReportingSysActivationCode))
            {
                objActivationCodeParams.ModuleName = "USEPSOREPORTINGSYS";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UsePSOReportingSysActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseSSO && !string.IsNullOrEmpty(objGeneralSystemParameter.UseSSOActivationCode))
            {
                objActivationCodeParams.ModuleName = "USESSO";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseSSOActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseRuleEngine && !string.IsNullOrEmpty(objGeneralSystemParameter.UseRuleEngineActivationCode))
            {
                objActivationCodeParams.ModuleName = "USERULEENGINE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseRuleEngineActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseToken && !string.IsNullOrEmpty(objGeneralSystemParameter.UseTokenActivationCode))
            {
                objActivationCodeParams.ModuleName = "USETOKEN";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseTokenActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseTempAccess != "0" && !string.IsNullOrEmpty(objGeneralSystemParameter.UseTempAccessActivationCode))
            {
                objActivationCodeParams.ModuleName = "USETEMPACCESS";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseTempAccessActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseMedicalManagement && !string.IsNullOrEmpty(objGeneralSystemParameter.UseMedicalManagementActivationCode))
            {
                objActivationCodeParams.ModuleName = "USEMEDICALMANAGEMENT";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseMedicalManagementActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseDocumentSearch && !string.IsNullOrEmpty(objGeneralSystemParameter.UseDocumentSearchActivationCode))
            {
                objActivationCodeParams.ModuleName = "USEDOCUMENTSEARCH";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseDocumentSearchActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.ODGMTGuidelinesEnable && !string.IsNullOrEmpty(objGeneralSystemParameter.ODGMTGuidelinesEnableActivationCode))
            {
                objActivationCodeParams.ModuleName = "ODGMTGUIDELINESENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ODGMTGuidelinesEnableActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.ODGRTWEnable && !string.IsNullOrEmpty(objGeneralSystemParameter.ODGRTWEnableActivationCode))
            {
                objActivationCodeParams.ModuleName = "ODGRTWENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ODGRTWEnableActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.XybionMBREnable && !string.IsNullOrEmpty(objGeneralSystemParameter.XybionMBREnableActivationCode))
            {
                objActivationCodeParams.ModuleName = "XYBIONMBRENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.XybionMBREnableActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.ODGRCENABLE && !string.IsNullOrEmpty(objGeneralSystemParameter.ODGRCENABLEActivationCode))
            {
                objActivationCodeParams.ModuleName = "ODGRCENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ODGRCENABLEActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }
            return lstLicenseModule;
        }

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
                case "ODGMTGUIDELINESENABLE":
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
                default:
                    break;
            }

            return methodName;
        }

        private void LoadDropDownLists(GeneralSystemParameter objGeneralSystemParameter, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings ConnectionStringKeys)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            dynamic objItem = null;
            DbReader objReader = null;
            string name = string.Empty;
            string value = string.Empty;
            
            using (objReader = GetResourceValues(objUserLogin, configKeys, ConnectionStringKeys, "incidentCollection"))
            {
                while (objReader.Read())
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (objReader.GetString("RESOURCE_KEY"))
                    {
                        case "incidentCollection:option1":
                            objItem.value = 0;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "incidentCollection:option2":
                            objItem.value = -1;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "incidentCollection:option3":
                            objItem.value = -2;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }
            }
            objGeneralSystemParameter.IncidentCollectionList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            objItem = null;

            using (objReader = GetResourceValues(objUserLogin, configKeys, ConnectionStringKeys, "orgLevel"))
            {
                while (objReader.Read())
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (objReader.GetString("RESOURCE_KEY"))
                    {
                        case "orgLevel:option1":
                            objItem.value = 0;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option2":
                            objItem.value = 1005;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option3":
                            objItem.value = 1006;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option4":
                            objItem.value = 1007;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option5":
                            objItem.value = 1008;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option6":
                            objItem.value = 1009;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option7":
                            objItem.value = 1010;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option8":
                            objItem.value = 1011;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option9":
                            objItem.value = 1012;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }
            }
            objGeneralSystemParameter.OrgLevelList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            objItem = null;

            using (objReader = GetResourceValues(objUserLogin, configKeys, ConnectionStringKeys, "claimLob"))
            {
                while (objReader.Read())
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (objReader.GetString("RESOURCE_KEY"))
                    {
                        case "claimLob:option1":
                            objItem.value = 0;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "claimLob:option2":
                            objItem.value = 241;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "claimLob:option3":
                            objItem.value = 242;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }
            }
            objGeneralSystemParameter.ClaimLobList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            objItem = null;

            using (objReader = GetResourceValues(objUserLogin, configKeys, ConnectionStringKeys, "ehnNotesSortList"))
            {
                while (objReader.Read())
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (objReader.GetString("RESOURCE_KEY"))
                    {
                        case "ehnNotesSortList:option1":
                            objItem.value = 0;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "ehnNotesSortList:option2":
                            objItem.value = 1;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "ehnNotesSortList:option3":
                            objItem.value = 2;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "ehnNotesSortList:option4":
                            objItem.value = 3;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }
            }
            objGeneralSystemParameter.EhnNotesSortOrderList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            objItem = null;

            using (objReader = GetResourceValues(objUserLogin, configKeys, ConnectionStringKeys, "finHistoryEvalList"))
            {
                while (objReader.Read())
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (objReader.GetString("RESOURCE_KEY"))
                    {
                        case "finHistoryEvalList:option1":
                            objItem.value = 0;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "finHistoryEvalList:option2":
                            objItem.value = 1;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;                        
                        default:
                            break;
                    }
                }
            }
            objGeneralSystemParameter.FinHistoryEvalList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            objItem = null;            

            using (objReader = GetResourceValues(objUserLogin, configKeys, ConnectionStringKeys, "autoPopulateClaimList"))
            {
                while (objReader.Read())
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (objReader.GetString("RESOURCE_KEY"))
                    {
                        case "autoPopulateClaimList:option0":
                            objItem.value = 0;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "autoPopulateClaimList:option1":
                            objItem.value = 3;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "autoPopulateClaimList:option2":
                            objItem.value = 2;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }
            }
            objGeneralSystemParameter.AutoPopulateClaimList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            objItem = null;

            using (objReader = GetResourceValues(objUserLogin, configKeys, ConnectionStringKeys, "searchExternalPolicyList"))
            {
                while (objReader.Read())
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (objReader.GetString("RESOURCE_KEY"))
                    {
                        case "searchExternalPolicyList:option1":
                            objItem.value = 0;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "searchExternalPolicyList:option2":
                            objItem.value = 1;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }
            }
            objGeneralSystemParameter.SearchExternalPolicyList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            objItem = null;

            using (objReader = GetResourceValues(objUserLogin, configKeys, ConnectionStringKeys, "orderBankAccountList"))
            {
                while (objReader.Read())
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (objReader.GetString("RESOURCE_KEY"))
                    {
                        case "orderBankAccountList:option1":
                            objItem.value = 0;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "orderBankAccountList:option2":
                            objItem.value = 1;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "orderBankAccountList:option3":
                            objItem.value = 2;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "orderBankAccountList:option4":
                            objItem.value = 3;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }
            }
            objGeneralSystemParameter.OrderBankAccountList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            objItem = null;

            using (objReader = GetResourceValues(objUserLogin, configKeys, ConnectionStringKeys, "taskManagerEmailList"))
            {
                while (objReader.Read())
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (objReader.GetString("RESOURCE_KEY"))
                    {
                        case "taskManagerEmailList:option0":
                            objItem.value = 0;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "taskManagerEmailList:option1":
                            objItem.value = 1;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "taskManagerEmailList:option2":
                            objItem.value = 1;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }
            }
            objGeneralSystemParameter.TaskManagerEmailList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            objItem = null;

            using (objReader = GetResourceValues(objUserLogin, configKeys, ConnectionStringKeys, "jurisInPolicyTrackingList"))
            {
                while (objReader.Read())
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (objReader.GetString("RESOURCE_KEY"))
                    {
                        case "jurisInPolicyTrackingList:option0":
                            objItem.value = 0;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "jurisInPolicyTrackingList:option1":
                            objItem.value = 1;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "jurisInPolicyTrackingList:option2":
                            objItem.value = 2;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }
            }
            objGeneralSystemParameter.JurisInPolicyTrackingList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            objItem = null;

            using (objReader = GetResourceValues(objUserLogin, configKeys, ConnectionStringKeys, "autoAssignAdjusterList"))
            {
                while (objReader.Read())
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (objReader.GetString("RESOURCE_KEY"))
                    {
                        case "autoAssignAdjusterList:option0":
                            objItem.value = 0;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "autoAssignAdjusterList:option1":
                            objItem.value = 1;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        case "autoAssignAdjusterList:option2":
                            objItem.value = 2;
                            objItem.name = objReader.GetString("RESOURCE_VALUE");
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }
            }
            objGeneralSystemParameter.AutoAssignAdjusterList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            objItem = null;
        }

        private DbReader GetResourceValues(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings ConnectionStringKeys, string resourceKey) 
        {
            StringBuilder sbSql = new StringBuilder();
            Dictionary<string, object> dictParam = new Dictionary<string, object>();
            string sBaseLangCode = RMConfigurationManager.GetAppSetting(configKeys, "RMABaseLangCodeWithCulture").ToString().Split('|')[0];
            dictParam.Add("NativeLanguage", objUserLogin.objUser.NlsCode);
            dictParam.Add("PageId", 574);
            dictParam.Add("LanguageCode", sBaseLangCode);
            sbSql.Append("SELECT CASE WHEN LR2.LOCAL_RESOURCE_ID IS NOT NULL THEN LR2.LOCAL_RESOURCE_ID ELSE LR1.LOCAL_RESOURCE_ID END AS LOCAL_RESOURCE_ID,CASE WHEN LR2.RESOURCE_KEY IS NOT NULL THEN LR2.RESOURCE_KEY ELSE LR1.RESOURCE_KEY END AS RESOURCE_KEY, CASE WHEN LR2.RESOURCE_VALUE IS NOT NULL THEN LR2.RESOURCE_VALUE ELSE LR1.RESOURCE_VALUE END AS RESOURCE_VALUE");
            sbSql.AppendFormat(" FROM LOCAL_RESOURCE LR1 LEFT OUTER JOIN LOCAL_RESOURCE LR2 ON LR1.PAGE_ID = LR2.PAGE_ID AND LR1.RESOURCE_KEY = LR2.RESOURCE_KEY");
            sbSql.AppendFormat(" AND LR2.LANGUAGE_ID=~NativeLanguage~ WHERE LR1.PAGE_ID = ~PageId~ AND LR1.LANGUAGE_ID=~LanguageCode~ AND LR1.RESOURCE_KEY like '%{0}%'", resourceKey);
            return DbFactory.ExecuteReader(ConnectionStringKeys.ViewDataSource, sbSql.ToString(), dictParam);
        }        
    }
}
