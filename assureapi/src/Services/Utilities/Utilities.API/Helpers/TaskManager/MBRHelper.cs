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
    using Claims.ExtractTool.Models;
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
            mbr.ClaimExportLastRunDate = string.IsNullOrEmpty(mbr.ClaimExportLastRunDate) ? mbr.ClaimExportLastRunDate : Conversion.GetDate(Conversion.GetDateInServerFormat(mbr.ClaimExportLastRunDate, userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings));
            mbr.ExportDateOnUIForEntity = string.IsNullOrEmpty(mbr.ExportDateOnUIForEntity) ? mbr.ExportDateOnUIForEntity : Conversion.GetDate(Conversion.GetDateInServerFormat(mbr.ExportDateOnUIForEntity, userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings));
            string UploadId = string.Empty;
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
                UploadId = mbr.UploadId,
                ReadFileFromConfiguredPath = mbr.ReadFileFromConfiguredPath,
                ImportFileName = mbr.FileName,
            };

            if (mbr.TaskManager.SubTaskType.ToUpper() == TMConstants.SubTaskExtract)
            {
                objTMModel.SubModule = mbr.ExportTypeA.Desc.ToUpper();
                objTMModel.ExtractToolOptionSetCollection = this.MBRExtractOptionSet(mbr, userLogin);
            }
            else if (mbr.TaskManager.SubTaskType.ToUpper() == TMConstants.SubTaskImport)
            {
                objTMModel.ImportToolsOptionset = this.MBRImportOptionSet(mbr, userLogin); // sbose34 changes for RMA-100727- start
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
                    string claimLastRunDate = this.GetLastRunDateFromDatabase(optionSet.TaskTypeId, optionSet.SubTaskTypeId, optionSet.OptionSetId, "CLAIM", userLogin);
                    string entityLastRunDate = this.GetLastRunDateFromDatabase(optionSet.TaskTypeId, optionSet.SubTaskTypeId, optionSet.OptionSetId, "ENTITY", userLogin);
                    mbr.ExportDateOnUIForEntity = string.IsNullOrEmpty(entityLastRunDate) ? entityLastRunDate : Conversion.GetUIDate(entityLastRunDate, userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
                    mbr.ClaimExportLastRunDate = string.IsNullOrEmpty(claimLastRunDate) ? claimLastRunDate : Conversion.GetUIDate(claimLastRunDate, userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
                    SetValueReadFileFromConfiguredPath(mbr);
                }
                catch (Exception)
                {
                    if (optionsetId > 0)
                    {
                        throw;
                    }
                    else
                    {
                        mbr = new Mbr();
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

            this.BindData(subTaskType, userLogin, mbr);

            return mbr;
        }

        /// <summary>
        /// BindImportExportData.
        /// </summary>
        /// <param name="subTaskType">subtasktype.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="mbr">MBR object.</param>
        public void BindData(string subTaskType, UserLogin userLogin, Mbr mbr)
        {
            if (subTaskType.ToUpper() == TMConstants.SubTaskImport)
            {
                this.BindImportData(mbr, userLogin, mbr.TaskManager.OptionSetId);
            }
            else
            {
                this.BindExtractData(mbr, userLogin, mbr.TaskManager.OptionSetId);
            }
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
                objRequest.UploadId = string.Empty;
                objRequest.ReadFileFromConfiguredPath = false;
                objRequest.FileName = string.Empty;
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

        private static void SetValueReadFileFromConfiguredPath(Mbr mbr)
        {
            if (string.IsNullOrEmpty(mbr.UploadId) && !string.IsNullOrEmpty(mbr.FileName))
            {
                mbr.ReadFileFromConfiguredPath = true;
            }
        }

        // sbose34 changes for RMA-100727- start
        private string MBRImportOptionSet(Mbr mbr, UserLogin userLogin)
        {
            mbr.FileFormat.ShortCode = mbr.FileFormatA;
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            string optionSet = helper.PrepareImportOptionSetConfigJson(mbr);
            return optionSet;
        }

        // sbose34 changes for RMA-100727- end
        private ExtractOptionSetCollection MBRExtractOptionSet(Mbr mbr, UserLogin objUser)
        {
            ExtractOptionSetCollection extractToolOptionSetCollection = new ExtractOptionSetCollection();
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

        private void SetOptionSetForClaim(Mbr mbr, ExtractOptionSetCollection extractToolOptionSetCollection, UserLogin objUser)
        {
            ExtractOptionset objExtractToolsOption = new ExtractOptionset();
            objExtractToolsOption.optionSetExtractRecordsDetails = new List<OptionSetExtractRecordsDetails>();
            OptionSetExtractRecordsDetails extractRecord = new OptionSetExtractRecordsDetails();
            extractRecord.ExtractIdentifier = "Default";

            FilterCriteria filterCriteria = new FilterCriteria();
            ImportExtractHelper objHelper = new ImportExtractHelper(objUser);
            Dictionary<string, object> dictParams;
            if (mbr.RemoveSSN)
            {
                filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("removessn", mbr.RemoveSSN));
            }

            string fromDate = mbr.ExportDateOnUIForClaim;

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

            extractRecord.FilterCriteria.Add(filterCriteria);
            objExtractToolsOption.optionSetExtractRecordsDetails.Add(extractRecord);
            extractToolOptionSetCollection.OptionSetArray.Add(objExtractToolsOption);
        }

        private void SetOptionSetForEntity(Mbr mbr, ExtractOptionSetCollection extractToolOptionSetCollection, UserLogin objUser, SysSettings objSysSettings)
        {
            ExtractOptionset objExtractToolsOption = new ExtractOptionset();
            objExtractToolsOption.optionSetExtractRecordsDetails = new List<OptionSetExtractRecordsDetails>();
            OptionSetExtractRecordsDetails extractRecord = new OptionSetExtractRecordsDetails();
            extractRecord.ExtractIdentifier = "Default";

            FilterCriteria filterCriteria = new FilterCriteria();
            ImportExtractHelper objHelper = new ImportExtractHelper(objUser);
            Dictionary<string, object> dictParams;
            List<Codes> lstCodeId;

            lstCodeId = mbr.PeopleTableIds.Concat(mbr.EntityTableIds).ToList();

            // ENTITY|ENTITY_SUPP|ATTY_SUF_TEXT
            filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("ENTITY|ENTITY_SUPP|ATTY_SUF_TEXT", mbr.IncludeSuffix, "People/Entity Search->Entity (All People/Org./Entities) Supplemental->Entity Supplemental->Entity Suffix"));


            // ENTITY|ENTITY|DTTM_RCD_LAST_UPD
            dictParams = objHelper.SetOptionsetFieldParam("ENTITY|ENTITY|DTTM_RCD_LAST_UPD", ">=", "People/Entity Search->ENTITY->Entity/People Info->Entity Last Updated Date", TMConstants.DateFieldType, mbr.ExportDateOnUIForEntity, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));

            // ENTITY|ENTITY|ENTITY_TABLE_ID\
            if (lstCodeId.Count > 0)
            {
                dictParams = objHelper.SetOptionsetFieldParam("ENTITY|ENTITY|ENTITY_TABLE_ID", "=", "People/Entity Search->ENTITY->Entity/People Info->Type", TMConstants.CodeFieldType, string.Empty, string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "4|5|7", lstCodeId));
            }

            if (objSysSettings.UseEntityRole)
            {
                List<Codes> lstCode = objHelper.GetEntityCategoryCodeIdFromRelatedCode(objUser, mbr.Entity_Category);
                dictParams = objHelper.SetOptionsetFieldParam("ENTITY|ENTITY_X_CATEGORY|CODE_ID", "=", "Entity Search->ENTTITY CATEGORY->Entity->Entity/People Info->Category", TMConstants.CodeFieldType, string.Empty, string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "ER_USER_CATEGORY", lstCode));
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("ENTITY|ENTITY|ENTITY_TABLE_ID", false, "People/Entity Search->ENTITY->Entity/People Info->Type", true, false));
            }
            else
            {
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("ENTITY|ENTITY_X_CATEGORY|CODE_ID", false, "Entity Search->ENTTITY CATEGORY->Entity->Entity/People Info->Category", true, false));
            }

            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("UseSourceFileforSuffixUpdates", Convert.ToBoolean(mbr.IncludeSuffix)));
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("UpdateEntitySuffixforAllEntities", Convert.ToBoolean(mbr.UpdAllSuffixes)));

            extractRecord.FilterCriteria.Add(filterCriteria);
            objExtractToolsOption.optionSetExtractRecordsDetails.Add(extractRecord);
            extractToolOptionSetCollection.OptionSetArray.Add(objExtractToolsOption);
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
        /// <summary>
        /// Gets Last Run Date for selected task from database
        /// </summary>
        /// <param name="taskTypeId">Task Type Id.</param>
        /// <param name="subTaskId">Sub Task Id.</param>
        /// <param name="objUser">User login object.</param>
        /// <returns>Returns date in db format (yymmdd)</returns>

        private string GetLastRunDateFromDatabase(int taskTypeId, int subTaskId, int optionSetId, string claimOrEntityExtract, UserLogin objUser)
        {
            string sql = string.Empty;
            if (optionSetId > 0)
            {
                sql = string.Format("SELECT DTTM_LAST_RUN FROM TM_OPTIONSET WHERE OPTIONSET_ID={0}", optionSetId);
            }
            else
            {
                string moduleName = string.Empty;
                if (claimOrEntityExtract.ToUpper() == "CLAIM")
                {
                    moduleName = "MBR-CLAIM";
                }
                else
                {
                    moduleName = "MBR-ENTITY";
                }

                if (!DbFactory.IsOracleDatabase(objUser.objRiskmasterDatabase.ConnectionString))
                {
                    sql = string.Format("SELECT TOP 1 DTTM_LAST_RUN FROM TM_OPTIONSET WHERE TASK_TYPE={0} AND SUB_TASK_ID={1} AND DSNID={2} AND JSON_STRING LIKE '%{3}%' AND DTTM_LAST_RUN IS NOT NULL ORDER BY OPTIONSET_ID DESC", taskTypeId, subTaskId, objUser.objRiskmasterDatabase.DataSourceId, moduleName);
                }
                else
                {
                    sql = string.Format("SELECT DTTM_LAST_RUN FROM TM_OPTIONSET WHERE ROWNUM = 1 AND TASK_TYPE={0} AND SUB_TASK_ID={1} AND DSNID={2} AND JSON_STRING LIKE '%{3}%' AND DTTM_LAST_RUN IS NOT NULL ORDER BY OPTIONSET_ID DESC", taskTypeId, subTaskId, objUser.objRiskmasterDatabase.DataSourceId, moduleName);
                }
            }

            string lastRunDate = Convert.ToString(DbFactory.ExecuteScalar(objUser.ConnectionStrings.TaskManagerDataSource, sql));
            return lastRunDate;
        }
    }
}