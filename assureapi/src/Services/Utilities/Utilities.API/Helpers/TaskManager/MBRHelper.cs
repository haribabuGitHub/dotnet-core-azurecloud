// <copyright file="MBRHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// Mbr Helper Class.
    /// </summary>
    public class MbrHelper : IMbr
    {
        /// <summary>
        /// Saves MBR Job.
        /// </summary>
        /// <param name="scheduleId">ScheduleId.</param>
        /// <param name="mbr">MBR model.</param>
        /// <param name="userLogin">user login.</param>
        /// <param name="configKeys">config keys.</param>
        /// <returns>return true or false.</returns>
        public bool SaveMBR(int scheduleId, Mbr mbr, UserLogin userLogin, IConfiguration configKeys)
        {
            if (scheduleId != mbr.TaskManager.ScheduleId)
            {
                throw new RMAppException(Globalization.GetString("TaskUpdate.InvalidScheduleId.Error", userLogin.ClientId));
            }

            mbr.TaskManager.SystemModuleName = TMConstants.MBRConst;
            ImportExtractHelper importExtract = new ImportExtractHelper(userLogin);
            mbr.TaskManager.SubTaskId = importExtract.GetSubTaskId(mbr.TaskManager.TaskType, mbr.TaskManager.SubTaskType, out string subTaskName);
            mbr.TaskManager.SubTaskLabel = subTaskName;
            mbr.TaskManager.SubTaskName = subTaskName;
            ImportExtractOptions objTMModel = new ImportExtractOptions
            {
                TaskManagerXml = new MessageTemplateHelper().MessageTemplateForTaskManager(mbr.TaskManager, userLogin),
                OptionSetJson = importExtract.PrepareOptionSetConfigJson(mbr),
                OptionSetName = mbr.OptionSetName,
                OptionSetId = mbr.TaskManager.OptionSetId,
                TaskTypeId = mbr.TaskManager.TaskType,
                SubTaskTypeId = mbr.TaskManager.SubTaskId,
                SubTaskNameId = mbr.TaskManager.SubTaskType,
                ModuleName = TMConstants.MBRConst,
                ConfigUserId = 0,
                ConfigName = TMConstants.MBRConst,
            };

            if (mbr.TaskManager.SubTaskType.ToUpper() == TMConstants.SubTaskExtract)
            {
                objTMModel.SubModule = mbr.ExportTypeA.Desc.ToUpper();
                objTMModel.ExtractToolOptionSetCollection = this.MBRExtractOptionSet(mbr, userLogin);
            }
            else if (mbr.TaskManager.SubTaskType.ToUpper() == TMConstants.SubTaskImport)
            {
                objTMModel.ImportToolsOptionset = this.MBRImportOptionSet(mbr);
            }

            importExtract.ProcessRequest(objTMModel, mbr.TaskManager.CronExpression, mbr.TaskManager.CronType, configKeys);
            return false;
        }

        /// <summary>
        /// Get MBR Data.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subtasktype.</param>
        /// <param name="configName">configName.</param>
        /// <returns>oject of MBR class.</returns>
        public Mbr GetMBRData(int optionsetId, UserLogin userLogin, string subTaskType, string configName)
        {
            Mbr mbr = new Mbr();
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            ImportExtractOptions optionSet = helper.GetOptionsetConfigJson(optionsetId, TMConstants.MBRConst, subTaskType, userLogin.objRiskmasterDatabase.DataSourceId, configName);
            if (optionSet != null && !string.IsNullOrEmpty(optionSet.ConfigJson))
            {
                try
                {
                    mbr = JsonConvert.DeserializeObject<Mbr>(optionSet.ConfigJson);
                    mbr.OptionSetName = optionSet.OptionSetName;
                    mbr.TaskManager.SubTaskType = optionSet.SubTaskNameId;
                    mbr.ClaimExportLastRunDate = string.IsNullOrEmpty(mbr.ClaimExportLastRunDate) ? mbr.ClaimExportLastRunDate : Conversion.GetUIDate(mbr.ClaimExportLastRunDate, userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
                    mbr.ExportDateOnUIForEntity = string.IsNullOrEmpty(mbr.ExportDateOnUIForEntity) ? mbr.ExportDateOnUIForEntity : Conversion.GetUIDate(mbr.ExportDateOnUIForEntity, userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
                }
                catch (Exception)
                {
                    if (optionsetId >= 0)
                    {
                        throw;
                    }

                    // else do nothing as we are just trying to populate the object from saved config. if it fails deserializatio, means the saved config is not valid as of now
                }
            }

            if (optionsetId != 0)
            {
                this.SetLastRunDateOnEdit(optionSet, userLogin, configName, helper, mbr);
            }

            mbr.TaskManager.OptionSetId = optionsetId;
            if (string.IsNullOrEmpty(subTaskType))
            {
                subTaskType = mbr.TaskManager.SubTaskType;
            }

            if (subTaskType.ToUpper() == TMConstants.SubTaskImport)
            {
                this.BindImportData(mbr, userLogin, mbr.TaskManager.OptionSetId);
            }
            else
            {
                this.BindExtractData(mbr, userLogin, mbr.TaskManager.OptionSetId);
            }

            return mbr;
        }

        /// <summary>
        /// BindExportTypeListData.
        /// </summary>
        /// <returns>lstBindList.</returns>
        public List<TaskType> BindExportTypeListData()
        {
            List<TaskType> lstBindList = new List<TaskType>();
            TaskType objBindList = new TaskType() { Label = "Claim", Value = 0 };
            lstBindList.Add(objBindList);
            objBindList = new TaskType() { Label = "Entity", Value = 1 };
            lstBindList.Add(objBindList);

            return lstBindList;
        }

        /// <summary>
        /// AppendMedicalReserveByList.
        /// </summary>
        /// <param name="connectionString">connectionString.</param>
        /// <param name="val">val.</param>
        /// <returns>return list of transaction type.</returns>
        public List<SubTaskType> AppendMedicalReserveByList(string connectionString, string val)
        {
            List<SubTaskType> lstItem = new List<SubTaskType>();

            string sql = "SELECT CODES.CODE_ID,CODES.SHORT_CODE, CODES_TEXT.CODE_DESC "
                        + " FROM CODES, CODES_TEXT , CODES CODES1, GLOSSARY "
                        + " WHERE CODES_TEXT.CODE_ID = CODES.CODE_ID AND CODES.RELATED_CODE_ID = CODES1.CODE_ID "
                        + "AND UPPER(SYSTEM_TABLE_NAME) = 'RESERVE_TYPE' AND CODES.DELETED_FLAG <> -1 AND CODES1.TABLE_ID = GLOSSARY.TABLE_ID ";
            if (val == "M")
            {
                sql += "AND UPPER(CODES1.SHORT_CODE) = 'M'";
            }
            else
            {
                sql += "AND UPPER(CODES1.SHORT_CODE) != 'M'";
            }

            sql += "  ORDER BY CODES.SHORT_CODE";
            using (DbReader objReader = DbFactory.ExecuteReader(connectionString, sql.ToString()))
            {
                while (objReader.Read())
                {
                    SubTaskType objItem = new SubTaskType
                    {
                        Value = objReader.GetString("SHORT_CODE"),
                        Label = objReader.GetString("CODE_DESC"),
                    };
                    lstItem.Add(objItem);
                }
            }

            return lstItem;
        }

        /// <summary>
        /// Get Bind Import Data.
        /// </summary>
        /// <param name="objRequest">objRequest.</param>
        /// <param name="userlogin">userlogin.</param>
        /// <param name="optionsetId">optionsetId.</param>
        public void BindImportData(Mbr objRequest, UserLogin userlogin, int optionsetId)
        {
            List<string> tasktypeSCodes = new List<string>();
            List<string> fileFormatSCodes = new List<string>();
            List<string> importTypeSCodes = new List<string>();
            tasktypeSCodes.Add("MBR");
            fileFormatSCodes.Add("MDB");
            fileFormatSCodes.Add("MDBCORVEL");
            fileFormatSCodes.Add("PIPECORVEL");
            fileFormatSCodes.Add("PIPEMULTIPLESPLITS");
            importTypeSCodes.Add("FUNDS");

            ImportExtractHelper objHelper = new ImportExtractHelper(userlogin);
            LocalCache objCache = new LocalCache(userlogin.objRiskmasterDatabase.ConnectionString, userlogin.ClientId, userlogin.Configuration, userlogin.ConnectionStrings);
            objRequest.MedTransactionTypeList = this.AppendMedicalReserveByList(userlogin.objRiskmasterDatabase.ConnectionString, "M");
            objRequest.OthTransactionTypeList = this.AppendMedicalReserveByList(userlogin.objRiskmasterDatabase.ConnectionString, "O");
            objRequest.ImportTaskTypeList = objHelper.GetCodeListData("IMPORT_TASK_TYPE", userlogin.objRiskmasterDatabase.ConnectionString, tasktypeSCodes);
            objRequest.FileFormatList = objHelper.GetCodeListData("IMPORT_TOOL_FILE_FORMAT", userlogin.objRiskmasterDatabase.ConnectionString, fileFormatSCodes);
            objRequest.ImportTypeList = objHelper.GetCodeListData("IMPORT_TYPE", userlogin.objRiskmasterDatabase.ConnectionString, importTypeSCodes);
            objRequest.ImportTaskType = "MBR";
            objRequest.ImportType = "FUNDS";

            if (optionsetId == 0)
            {
                objRequest.ByPassActivityLogs = true;
                objRequest.ByPassScriptEditor = true;
                objRequest.Name = true;
                if (objRequest.ModeType.Id == 0)
                {
                    string shortCode = string.Empty;
                    string codeDesc = string.Empty;
                    objRequest.ModeType.Id = objCache.GetShortCodeId("BOTH", "MODE_TYPE");
                    objCache.GetCodeInfo(objRequest.ModeType.Id, ref shortCode, ref codeDesc);
                    objRequest.ModeType.ShortCode = shortCode;
                    objRequest.ModeType.Desc = codeDesc;
                }

                if (objRequest.DistributionTypeCode.Id == 0)
                {
                    string shortCode = string.Empty;
                    string codeDesc = string.Empty;
                    objRequest.DistributionTypeCode.Id = objCache.GetShortCodeId("RML", "DISTRIBUTION_TYPE");
                    objCache.GetCodeInfo(objRequest.DistributionTypeCode.Id, ref shortCode, ref codeDesc);
                    objRequest.DistributionTypeCode.ShortCode = shortCode;
                    objRequest.DistributionTypeCode.Desc = codeDesc;
                }
            }
        }

        /// <summary>
        /// Get Bind Extract Data.
        /// </summary>
        /// <param name="objRequest">objRequest.</param>
        /// <param name="userlogin">userlogin.</param>
        /// <param name="optionsetId">optionsetId.</param>
        public void BindExtractData(Mbr objRequest, UserLogin userlogin, int optionsetId)
        {
            LocalCache objCache = new LocalCache(userlogin.objRiskmasterDatabase.ConnectionString, userlogin.ClientId, userlogin.Configuration, userlogin.ConnectionStrings);
            SysSettings sysSettingsGlobal = new SysSettings(userlogin.objRiskmasterDatabase.ConnectionString, userlogin.ClientId, userlogin.Configuration, userlogin.ConnectionStrings);
            if (optionsetId == 0)
            {
                objRequest.ByPassActivityLogs = true;
                objRequest.ByPassScriptEditor = true;
                if (objRequest.ExportTypeA.Id == 0)
                {
                    string shortCode = string.Empty;
                    string codeDesc = string.Empty;
                    objRequest.ExportTypeA.Id = objCache.GetShortCodeId("CLAIM", "MBR_EXTRACT_TYPE");
                    objCache.GetCodeInfo(objRequest.ExportTypeA.Id, ref shortCode, ref codeDesc);
                    objRequest.ExportTypeA.ShortCode = shortCode;
                    objRequest.ExportTypeA.Desc = codeDesc;
                }
            }

            objRequest.IsEntityCategory = sysSettingsGlobal.UseEntityRole;
        }

        private ImportToolsOptionset MBRImportOptionSet(Mbr mbr)
        {
            ImportToolsOptionset optionSet = new ImportToolsOptionset
            {
                MainTab = new ImportToolsMainTab(),
                GlobalTab = new ImportToolsGlobalTab(),
                PaymentTab = new ImportToolsPaymentTab(),
            };
            optionSet.MainTab.ImportTaskType = new Codes { ShortCode = mbr.ImportTaskType, CodeTable = "IMPORT_TASK_TYPE" };
            optionSet.MainTab.FileFormat = new Codes { ShortCode = mbr.FileFormat, CodeTable = "IMPORT_TOOL_FILE_FORMAT" };
            optionSet.MainTab.ImportType = new Codes { ShortCode = mbr.ImportType, CodeTable = "IMPORT_TYPE" };
            optionSet.MainTab.OptionsetName = mbr.OptionSetName;
            optionSet.MainTab.MigrationImport = false;
            optionSet.MainTab.Mode = mbr.ModeType.ShortCode.ToUpper();
            optionSet.GlobalTab.AllowCreationOfNewEntities = mbr.NewEntities;
            optionSet.GlobalTab.BypassActivityLogs = mbr.ByPassActivityLogs;
            optionSet.GlobalTab.BypassScriptEditor = mbr.ByPassScriptEditor;
            optionSet.GlobalTab.UseSuffixCode = mbr.SuffixCode;
            optionSet.GlobalTab.PerformDataVerification = mbr.PerformVerification;
            optionSet.GlobalTab.UseZipForPayee = mbr.ZipCode;
            optionSet.GlobalTab.FileName = mbr.FileName;
            optionSet.GlobalTab.EntityMatchByName = mbr.Name;
            optionSet.GlobalTab.EntityMatchByTaxId = mbr.TaxID;
            optionSet.GlobalTab.UseFirstEntity = mbr.FirstMatchingRecord;
            optionSet.PaymentTab.ImportMedicalData = mbr.ImportMedicalData;
            optionSet.PaymentTab.ImportPrintedChecks = mbr.ImportPrintedChecks;
            optionSet.PaymentTab.ImportProviderInvNumber = mbr.ImportProvidersInvoiceNumber;
            optionSet.PaymentTab.ImportReason = mbr.ImportReason;
            optionSet.PaymentTab.JurisdictionalMedicalReserve = mbr.JurisdictionalMedical;
            optionSet.PaymentTab.JurisdictionalOtherReserve = mbr.JurisdictionalOther;
            optionSet.PaymentTab.MedIdentifier = mbr.MedIdentifier;
            optionSet.PaymentTab.OthIdentifier = mbr.OthIdentifier;
            optionSet.PaymentTab.MedPrintedStatus = mbr.MedPrintedStatus;
            optionSet.PaymentTab.OthPrintedStatus = mbr.OthPrintedStatus;
            optionSet.PaymentTab.MedTransactionType = mbr.MedTransactionType;
            optionSet.PaymentTab.OthTransactionType = mbr.OthTransactionType;
            optionSet.PaymentTab.UseFeePayments = mbr.UseFeePayments;
            optionSet.PaymentTab.QueuedPayments = mbr.QueuedPayments;
            optionSet.PaymentTab.SetEnclosureFlagforFeePayments = mbr.EnclosureFlagForFeePayments;
            optionSet.PaymentTab.UseImportPayeeInfoForPayment = mbr.ImportPayeeInfo;
            optionSet.PaymentTab.DistributionTypeCode = mbr.DistributionTypeCode;
            optionSet.PaymentTab.MedPaymentDate = mbr.MedPaymentDate.ShortCode;
            optionSet.PaymentTab.OthPaymentDate = mbr.OthPaymentDate.ShortCode;
            return optionSet;
        }

        private ExtractToolOptionSetCollection MBRExtractOptionSet(Mbr mbr, UserLogin objUser)
        {
            ExtractToolOptionSetCollection extractToolOptionSetCollection = new ExtractToolOptionSetCollection();
            SysSettings sysSettingsGlobal = new SysSettings(objUser.objRiskmasterDatabase.ConnectionString, objUser.ClientId, objUser.Configuration, objUser.ConnectionStrings);
            if (mbr.ExportTypeA.ShortCode.ToString().ToUpper() == "CLAIM")
            {
                this.SetOptionSetForClaim(mbr, extractToolOptionSetCollection, objUser);
            }
            else
            {
                this.SetOptionSetForEntity(mbr, extractToolOptionSetCollection, objUser, sysSettingsGlobal);
            }

            return extractToolOptionSetCollection;
        }

        private void SetOptionSetForClaim(Mbr mbr, ExtractToolOptionSetCollection extractToolOptionSetCollection, UserLogin objUser)
        {
            ExtractToolsOptionset objExtractToolsOption = new ExtractToolsOptionset();
            FilterCriteria filterCriteria = new FilterCriteria();
            ImportExtractHelper objHelper = new ImportExtractHelper(objUser);
            Dictionary<string, object> dictParams;
            if (mbr.RemoveSSN)
            {
                // CLAIM|CLAIMANT_ENTITY|TAX_ID
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("CLAIM|CLAIMANT_ENTITY|TAX_ID", !mbr.RemoveSSN, "Claim Search->Claimant->Claimant SSN/Tax ID"));

                // CLAIM|ORG_ENTITY|TAX_ID
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("CLAIM|ORG_ENTITY|TAX_ID", !mbr.RemoveSSN, "Claim Search->Organization Heirarchy->Org Hier. - SSN/Tax ID"));
            }

            string fromDate = objHelper.GetLastRunDate(mbr.ClaimExportLastRunDate, mbr.ExportDateOnUIForClaim, objUser);

            // CLAIM | CLAIM | DTTM_RCD_LAST_UPD
            dictParams = objHelper.SetOptionsetFieldParam("CLAIM|CLAIM|DTTM_RCD_LAST_UPD", ">=", "Claim Search->Claim->Claim Info->Claim Last Updated Date", TMConstants.DateFieldType, fromDate, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));

            // CLAIM | CLAIM | LINE_OF_BUS_CODE
            dictParams = objHelper.SetOptionsetFieldParam("CLAIM|CLAIM|LINE_OF_BUS_CODE", "=", "Claim Search->Claim->Claim Info->Line of Business", TMConstants.CodeFieldType, string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "LINE_OF_BUSINESS", mbr.LOBCodeA));

            // CLAIM|CLAIM|SERVICE_CODE
            dictParams = objHelper.SetOptionsetFieldParam("CLAIM|CLAIM|SERVICE_CODE", "=", "Claim Search->Claim->Claim Info->Service Code", TMConstants.CodeFieldType, string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "SERVICE_CODE", mbr.ServiceCodeA));

            // CLAIM|CLAIM|CLAIM_STATUS_CODE
            dictParams = objHelper.SetOptionsetFieldParam("CLAIM|CLAIM|CLAIM_STATUS_CODE", "=", "Claim Search->Claim->Claim Info->Claim Status", TMConstants.CodeFieldType, string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "CLAIM_STATUS", mbr.ClaimStatusA));

            // CLAIM|ADJUSTER_ENTITY|ENTITY_ID
            dictParams = objHelper.SetOptionsetFieldParam("CLAIM|ADJUSTER_ENTITY|ENTITY_ID", "=", "Claim Search->Adjuster->Claim Adjuster lookup", TMConstants.CodeFieldType, string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "ADJUSTERS", mbr.ClaimAjusterA));

            // CLAIM|EVENT|DEPT_EID
            dictParams = objHelper.SetOptionsetFieldParam("CLAIM|EVENT|DEPT_EID", "=", "Claim Search->EVENT->Event Info->Department", TMConstants.CodeFieldType, string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "DEPARTMENT", mbr.OrganizationHirearchyA));
            objExtractToolsOption.filterCriteria.Add(filterCriteria);
            extractToolOptionSetCollection.OptionSetArray.Add(objExtractToolsOption);
        }

        private void SetOptionSetForEntity(Mbr mbr, ExtractToolOptionSetCollection extractToolOptionSetCollection, UserLogin objUser, SysSettings objSysSettings)
        {
            ExtractToolsOptionset objExtractToolsOption = new ExtractToolsOptionset();
            FilterCriteria filterCriteria = new FilterCriteria();
            ImportExtractHelper objHelper = new ImportExtractHelper(objUser);
            Dictionary<string, object> dictParams;
            List<Codes> lstCodeId;

            lstCodeId = mbr.PeopleTableIds.Concat(mbr.EntityTableIds).ToList();

            // ENTITY|ENTITY_SUPP|ATTY_SUF_TEXT
            filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("ENTITY|ENTITY_SUPP|ATTY_SUF_TEXT", mbr.IncludeSuffix, "People/Entity Search->Entity (All People/Org./Entities) Supplemental->Entity Supplemental->Entity Suffix"));

            string fromDate = objHelper.GetLastRunDate(mbr.ExportDateOnUIForEntity, mbr.ExportFromDate, objUser);

            // ENTITY|ENTITY|DTTM_RCD_LAST_UPD
            dictParams = objHelper.SetOptionsetFieldParam("ENTITY|ENTITY|DTTM_RCD_LAST_UPD", ">=", "People/Entity Search->ENTITY->Entity/People Info->Entity Last Updated Date", TMConstants.DateFieldType, fromDate, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));

            // ENTITY|ENTITY|ENTITY_TABLE_ID\
            if (lstCodeId.Count > 0)
            {
                dictParams = objHelper.SetOptionsetFieldParam("ENTITY|ENTITY|ENTITY_TABLE_ID", "=", "People/Entity Search->ENTITY->Entity/People Info->Type", TMConstants.CodeFieldType, string.Empty, string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "4|5|7", lstCodeId));
            }

            if (objSysSettings.UseEntityRole)
            {
                List<Codes> lstCode = this.GetEntityCategoryCodeIdFromRelatedCode(objUser, mbr.Entity_Category);
                dictParams = objHelper.SetOptionsetFieldParam("ENTITY|ENTITY_X_CATEGORY|CODE_ID", "=", "Entity Search->ENTTITY CATEGORY->Entity->Entity/People Info->Category", TMConstants.CodeFieldType, string.Empty, string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "ER_USER_CATEGORY", lstCode));
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("ENTITY|ENTITY|ENTITY_TABLE_ID", false, "People/Entity Search->ENTITY->Entity/People Info->Type", false), false);
            }
            else
            {
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("ENTITY|ENTITY_X_CATEGORY|CODE_ID", false, "Entity Search->ENTTITY CATEGORY->Entity->Entity/People Info->Category", false, false));
            }

            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("UseSourceFileforSuffixUpdates", Convert.ToBoolean(mbr.IncludeSuffix)));
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("UpdateEntitySuffixforAllEntities", Convert.ToBoolean(mbr.UpdAllSuffixes)));
            objExtractToolsOption.filterCriteria.Add(filterCriteria);
            extractToolOptionSetCollection.OptionSetArray.Add(objExtractToolsOption);
        }

        private List<Codes> GetEntityCategoryCodeIdFromRelatedCode(UserLogin objUser, List<Codes> codeId)
        {
            List<string> categoryIds = new List<string>();
            List<Codes> lst = new List<Codes>();
            LocalCache objCache = new LocalCache(objUser.objRiskmasterDatabase.ConnectionString, objUser.ClientId, objUser.Configuration, objUser.ConnectionStrings);

            if (codeId.Count > 0)
            {
                foreach (var item in codeId)
                {
                    categoryIds.Add(objCache.GetChildCodeIds(objCache.GetTableId("ER_USER_CATEGORY"), item.Id));
                }
            }

            if (categoryIds.Count > 0)
            {
                foreach (var item in categoryIds)
                {
                    if (item != null && item != string.Empty)
                    {
                        Codes codes = new Codes
                        {
                            Id = Conversion.ConvertStrToInteger(item),
                        };
                        lst.Add(codes);
                    }
                }
            }

            return lst;
        }

        private void SetLastRunDateOnEdit(ImportExtractOptions optionSet, UserLogin userLogin, string configName, ImportExtractHelper helper, Mbr mbr)
        {
            optionSet = helper.GetOptionsetConfigJson(0, TMConstants.MBRConst, optionSet.SubTaskNameId, userLogin.objRiskmasterDatabase.DataSourceId, configName);
            if (optionSet != null && !string.IsNullOrEmpty(optionSet.ConfigJson))
            {
                Mbr mbrNew = JsonConvert.DeserializeObject<Mbr>(optionSet.ConfigJson);
                mbr.ClaimExportLastRunDate = string.IsNullOrEmpty(mbrNew.ClaimExportLastRunDate) ? mbrNew.ClaimExportLastRunDate : Conversion.GetUIDate(mbrNew.ClaimExportLastRunDate, userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
                mbr.ExportDateOnUIForEntity = string.IsNullOrEmpty(mbrNew.ExportDateOnUIForEntity) ? mbrNew.ExportDateOnUIForEntity : Conversion.GetUIDate(mbrNew.ExportDateOnUIForEntity, userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            }
        }
    }
}