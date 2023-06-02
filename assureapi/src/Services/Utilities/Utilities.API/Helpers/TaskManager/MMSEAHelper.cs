// <copyright file="MMSEAHelper.cs" company="PlaceholderCompany">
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
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// MmseaHelper.
    /// </summary>
    public class MmseaHelper : IMmsea
    {
        /// <summary>
        /// Saves MMSEA Job.
        /// </summary>
        /// <param name="scheduleId">ScheduleId.</param>
        /// <param name="mmsea">MMSEA model.</param>
        /// <param name="userLogin">user login.</param>
        /// <param name="configKeys">config keys.</param>
        /// <returns>return true or false.</returns>
        public bool SaveMMSEA(int scheduleId, Mmsea mmsea, UserLogin userLogin, IConfiguration configKeys)
        {
            if (scheduleId != mmsea.TaskManager.ScheduleId)
            {
                throw new RMAppException(Globalization.GetString("TaskUpdate.InvalidScheduleId.Error", userLogin.ClientId));
            }

            mmsea.TaskManager.SystemModuleName = TMConstants.MMSEAConst;
            ImportExtractHelper importExtract = new ImportExtractHelper(userLogin);
            mmsea.TaskManager.SubTaskId = importExtract.GetSubTaskId(mmsea.TaskManager.TaskType, mmsea.TaskManager.SubTaskType, out string subTaskName);
            mmsea.TaskManager.SubTaskLabel = subTaskName;
            mmsea.TaskManager.SubTaskName = subTaskName;
            ImportExtractOptions objTMModel = new ImportExtractOptions
            {
                TaskManagerXml = new MessageTemplateHelper().MessageTemplateForTaskManager(mmsea.TaskManager, userLogin),
                OptionSetJson = importExtract.PrepareOptionSetConfigJson(mmsea),
                OptionSetName = mmsea.OptionSetName,
                OptionSetId = mmsea.TaskManager.OptionSetId,
                TaskTypeId = mmsea.TaskManager.TaskType,
                SubTaskTypeId = mmsea.TaskManager.SubTaskId,
                SubTaskNameId = mmsea.TaskManager.SubTaskType,
                ModuleName = TMConstants.MMSEAConst,
                ConfigUserId = 0,
                ConfigName = TMConstants.MMSEAConst,
            };

            if (mmsea.TaskManager.SubTaskType.ToUpper() == TMConstants.SubTaskImport)
            {
                objTMModel.ImportToolsOptionset = this.MMSEAImportOptionSet(mmsea, userLogin); // sbose34 changes for RMA 100727
            }
            else if (mmsea.TaskManager.SubTaskType.ToUpper() == TMConstants.SubTaskExtract)
            {
                objTMModel.SubModule = mmsea.FileFormat.ShortCode.ToUpper();
                objTMModel.ExtractToolOptionSetCollection = this.MMSEAExtractOptionSet(mmsea, userLogin);
            }

            importExtract.ProcessRequest(objTMModel, mmsea.TaskManager.CronExpression, mmsea.TaskManager.CronType, configKeys);
            return false;
        }

        /// <summary>
        /// Get MMSEA Data.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subtasktype.</param>
        /// <param name="configName">configName.</param>
        /// <returns>oject of MMSEA class.</returns>
        public Mmsea GetMMSEAData(int optionsetId, UserLogin userLogin, string subTaskType, string configName)
        {
            Mmsea mmsea = new Mmsea();
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            ImportExtractOptions optionSet = helper.GetOptionsetConfigJson(optionsetId, TMConstants.MMSEAConst, subTaskType, userLogin.objRiskmasterDatabase.DataSourceId, configName);
            if (optionSet != null && !string.IsNullOrEmpty(optionSet.ConfigJson))
            {
                try
                {
                    mmsea = JsonConvert.DeserializeObject<Mmsea>(optionSet.ConfigJson);
                    mmsea.OptionSetName = optionSet.OptionSetName;
                    mmsea.TaskManager.SubTaskType = optionSet.SubTaskNameId;
                }
                catch (Exception)
                {
                    if (optionsetId > 0)
                    {
                        throw;
                    }
                    else
                    {
                        mmsea = new Mmsea();
                    }

                    // else do nothing as we are just trying to populate the object from saved config. if it fails deserializatio, means the saved config is not valid as of now
                }
            }

            if (string.IsNullOrEmpty(subTaskType))
            {
                subTaskType = mmsea.TaskManager.SubTaskType;
            }

            if (subTaskType.ToUpper() == TMConstants.SubTaskImport)
            {
                this.BindImportData(mmsea, userLogin);
            }
            else
            {
                this.BindExtractData(mmsea, userLogin);
            }

            return mmsea;
        }

        /// <summary>
        /// SetOptionSet.
        /// </summary>
        /// <param name="mmsea">optionsetId.</param>
        /// <param name="objUser">userLogin.</param>
        private static void SetMMSEACommonOptionSet(Mmsea mmsea, UserLogin objUser, FilterCriteria filterCriteria, List<Codes> lobCodes, Dictionary<string, int> dictInputParams, string sMMSEAOFESTE_TEXT, List<int> intDuplicateRREEntityIdList)
        {
            LocalCache objCache = new LocalCache(objUser.objRiskmasterDatabase.ConnectionString, objUser.ClientId, objUser.Configuration, objUser.ConnectionStrings);
            ExtractToolsOptionset optionSet = new ExtractToolsOptionset();
            ImportExtractHelper objHelper = new ImportExtractHelper(objUser);
            optionSet.DiarySettings = new DiarySettings();
            Dictionary<string, object> dictParams;
            int id = objCache.GetCodeId("Y", "YES_NO");
            List<Codes> code_id = new List<Codes>
            {
                new Codes() { Id = id },
            };
            List<SearchInputValues> svalues = new List<SearchInputValues>
            {
                new SearchInputValues() { Value = "0" },
            };

            int entityId = dictInputParams["entityid"];
            int entityTableId = dictInputParams["entitytableid"];

            dictParams = objHelper.SetOptionsetFieldParam("CLAIM|CLAIM|LINE_OF_BUS_CODE", "=", "Claim Search->Claim->Claim Info->Line of Business", TMConstants.CodeFieldType, string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "LINE_OF_BUSINESS", lobCodes));

            dictParams = objHelper.SetOptionsetFieldParam("CLAIM|CLAIM|CLAIM_TYPE_CODE", "=", "Claim Search->Claim->Claim Info->Claim Type", TMConstants.CodeFieldType, string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "CLAIM_TYPE", mmsea.ClaimType));

            dictParams = objHelper.SetOptionsetFieldParam("CLAIM|CLAIMANT|PRIMARY_CLMNT_FLAG", "=", "Claim Search->Claimant->Claimant->Primary Claimant?", TMConstants.BooleanFieldType, mmsea.ExportOnlyPrimaryClaimant.ToString(), string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));

            if (mmsea.FileFormat.ShortCode.ToUpper() == "CLAIM")
            {
                dictParams = objHelper.SetOptionsetFieldParam("CLAIM|CLAIMANT_MMSEA|MMSEA_BENEFIY_CODE", "=", "Claim Search->Claimant MMSEA->Claimant MMSEA->Is Claimant a Medicare Beneficiary", TMConstants.CodeFieldType, string.Empty, string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, code_id));

                dictParams = objHelper.SetOptionsetFieldParam("CLAIM|CLAIMANT_MMSEA|MMSEA_EDITED_FLAG", "<>", "Claim Search->Claimant MMSEA->Claimant MMSEA->MMSEA Edited Flag", TMConstants.NumericFieldType, string.Empty, string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null, svalues));

                dictParams = objHelper.SetOptionsetFieldParam("CLAIM|CLAIMANT_MMSEA|MMSEA_NON_MED_CODE", "<>", "Claim Search->Claimant MMSEA->Claimant MMSEA->Are All Payments For This Claimant Non-Medical", TMConstants.CodeFieldType, string.Empty, string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, code_id));
            }

            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("RREID", mmsea.RREId));
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("Entity_ID", entityId));
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("ENTITY_TABLE_ID", entityTableId));
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("TestExport", mmsea.TestExport));
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("MMSEAOFESTE_TEXT", sMMSEAOFESTE_TEXT));

            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("DoNotIncludeTPOCUnderThreshold", mmsea.DoNotIncludeTPOCUnderThreshold));
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("LOBs", string.Join(",", lobCodes.Select(x => x.Id).ToList())));
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("DuplicateRREEntityIds", intDuplicateRREEntityIdList));

            if ((entityTableId < 1005 || entityTableId > 1012) && entityId > 0)
            {
                filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("INSURED_TYPE", "POLICY"));
            }
            else if (entityId == -2)
            {
                filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("INSURED_TYPE", "POOL_RISK"));
            }
            else
            {
                filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("INSURED_TYPE", "SELF_INSURED"));
            }
        }

        /// <summary>
        /// Get Entity Table Id.
        /// </summary>
        /// <param name="entityId">entity id.</param>
        /// <param name="connectionString">conn string.</param>
        /// <returns>entity table id.</returns>
        private static int GetEntityTableId(int entityId, string connectionString)
        {
            int entityTableId = 0;
            if (entityId > 0)
            {
                using DbReader objReader = DbFactory.ExecuteReader(connectionString, "SELECT ENTITY_TABLE_ID FROM ENTITY WHERE ENTITY_ID =" + entityId);
                if (objReader.Read())
                {
                    entityTableId = objReader.GetInt("ENTITY_TABLE_ID");
                }
            }

            return entityTableId;
        }

        private void BindImportData(Mmsea objRequest, UserLogin userLogin)
        {
            List<string> tasktypeSCodes = new List<string>();
            List<string> importTypeSCodes = new List<string>();
            tasktypeSCodes.Add("MMSEA");
            importTypeSCodes.Add("CLAIMANTMMSEA");
            importTypeSCodes.Add("TINMMSEA");

            ImportExtractHelper objHelper = new ImportExtractHelper(userLogin);
            LocalCache objCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            objRequest.ImportTaskTypeList = objHelper.GetCodeListData("IMPORT_TASK_TYPE", userLogin.objRiskmasterDatabase.ConnectionString, tasktypeSCodes);
            objRequest.ImportTypeList = objHelper.GetCodeListData("IMPORT_TYPE", userLogin.objRiskmasterDatabase.ConnectionString, importTypeSCodes);

            if (objRequest.ImportTaskTypeList.Count == 1)
            {
                objRequest.ImportTaskType = objRequest.ImportTaskTypeList[0].Label;
            }

            if (objRequest.ImportTypeList.Count == 1)
            {
                objRequest.ImportTypeA = objRequest.ImportTypeList[0].Label;
            }

            if (objRequest.ModeTypeA.Id == 0)
            {
                string shortCode = string.Empty;
                string codeDesc = string.Empty;
                objRequest.ModeTypeA.Id = objCache.GetShortCodeId("BOTH", "MODE_TYPE");
                objCache.GetCodeInfo(objRequest.ModeTypeA.Id, ref shortCode, ref codeDesc);
                objRequest.ModeTypeA.ShortCode = shortCode;
                objRequest.ModeTypeA.Desc = codeDesc;
            }

            objRequest.RREIdList = this.AppendRREIdList(userLogin.objRiskmasterDatabase.ConnectionString);
            bool isRREPresent = objRequest.RREIdList.Exists(x => x.Value == objRequest.RREId);
            if (objRequest.RREIdList.Count == 0 || (!isRREPresent))
            {
                objRequest.RREId = string.Empty;
            }
        }

        private void BindExtractData(Mmsea objRequest, UserLogin userLogin)
        {
            objRequest.RREIdList = this.AppendRREIdList(userLogin.objRiskmasterDatabase.ConnectionString);
            bool isRREPresent = objRequest.RREIdList.Exists(x => x.Value == objRequest.RREId);
            if (objRequest.RREIdList.Count == 0 || (!isRREPresent))
            {
                objRequest.RREId = string.Empty;
            }
        }

        private List<SubTaskType> AppendRREIdList(string connectionString)
        {
            List<SubTaskType> lstItem = new List<SubTaskType>();

            string sql = "SELECT DISTINCT ENTITY_X_MMSEA.MMSEA_REPRTER_TEXT FROM ENTITY_X_MMSEA "
                    + " LEFT OUTER JOIN ENTITY ON ENTITY_X_MMSEA.ENTITY_ID=ENTITY.ENTITY_ID";

            using (DbReader objReader = DbFactory.ExecuteReader(connectionString, sql.ToString()))
            {
                while (objReader.Read())
                {
                    SubTaskType objItem = new SubTaskType
                    {
                        Value = objReader.GetString("MMSEA_REPRTER_TEXT"),
                        Label = objReader.GetString("MMSEA_REPRTER_TEXT"),
                    };
                    lstItem.Add(objItem);
                }
            }

            return lstItem;
        }

        // sbose34 changes for RMA 100727- start
        private string MMSEAImportOptionSet(Mmsea mmsea, UserLogin userLogin)
        {
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            string optionSet = helper.PrepareImportOptionSetConfigJson(mmsea);
            return optionSet;
        }

        // sbose34 changes for RMA 100727- end
        private ExtractToolOptionSetCollection MMSEAExtractOptionSet(Mmsea mmsea, UserLogin objUser)
        {
            ExtractToolOptionSetCollection extractToolOptionSetCollection = new ExtractToolOptionSetCollection();
            this.SetOptionsetForMMSEAExtract(mmsea, objUser.objRiskmasterDatabase.ConnectionString, extractToolOptionSetCollection, objUser);
            return extractToolOptionSetCollection;
        }

        private void SetOptionsetForMMSEAExtract(Mmsea mmsea, string connectionString, ExtractToolOptionSetCollection extractToolOptionSetCollection, UserLogin objUser)
        {
            ExtractToolsOptionset optionSet = new ExtractToolsOptionset();
            ImportExtractHelper objHelper = new ImportExtractHelper(objUser);
            FilterCriteria filterCriteria = new FilterCriteria();
            optionSet.DiarySettings = new DiarySettings();
            Dictionary<string, object> dictParams;
            int entityId = 0;
            int firstLOB = 0;
            int secondLOB;
            string sMMSEAOFESTE_TEXT = string.Empty;
            int entityTableId;
            List<Codes> lobCodes = new List<Codes>();
            List<SearchInputValues> duplicateRREEntityIds = new List<SearchInputValues>();
            List<int> intDuplicateRREEntityIdList = new List<int>();
            string sql = "SELECT ENTITY_X_MMSEA.ENTITY_ID,ENTITY_X_MMSEA.LINE_OF_BUS_CODE, ENTITY_X_MMSEA.SECOND_LOB_CODE, MMSEA_OFE_STE_TEXT FROM ENTITY_X_MMSEA WHERE LINE_OF_BUS_CODE != 0 AND ENTITY_X_MMSEA.MMSEA_REPRTER_TEXT = " + "'" + mmsea.RREId + "'";

            Dictionary<string, int> dicParams = new Dictionary<string, int>();
            using (DbReader objReader = DbFactory.ExecuteReader(connectionString, sql.ToString()))
            {
                while (objReader.Read())
                {
                    entityId = objReader.GetInt("ENTITY_ID");
                    firstLOB = objReader.GetInt("LINE_OF_BUS_CODE");
                    lobCodes.Add(new Codes() { Id = firstLOB });
                    secondLOB = objReader.GetInt("SECOND_LOB_CODE");
                    if (secondLOB != 0)
                    {
                        lobCodes.Add(new Codes() { Id = secondLOB });
                    }

                    sMMSEAOFESTE_TEXT = objReader.GetString("MMSEA_OFE_STE_TEXT");
                    duplicateRREEntityIds.Add(new SearchInputValues() { Value = entityId.ToString() });
                    intDuplicateRREEntityIdList.Add(entityId);
                }
            }

            entityTableId = GetEntityTableId(entityId, connectionString);

            if (firstLOB == -3 || firstLOB == 1)
            {
                lobCodes.Add(new Codes() { Id = 243 });
                lobCodes.Add(new Codes() { Id = 241 });
                lobCodes.Add(new Codes() { Id = 242 });
                lobCodes.Add(new Codes() { Id = 847 });
            }

            dicParams.Add("entityid", entityId);
            dicParams.Add("entitytableid", entityTableId);
            SetMMSEACommonOptionSet(mmsea, objUser, filterCriteria, lobCodes, dicParams, sMMSEAOFESTE_TEXT, intDuplicateRREEntityIdList);
            optionSet.DiarySettings.SendDiaryCurrentAdj = mmsea.DiaryNotificationToAdj;
            if ((entityTableId < 1005 || entityTableId > 1012) && entityId > 0)
            {
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("CLAIM|POLICY_ENH|INSURER_EID", false, "Claim Search->Enhanced Policy->Policy Insurer->Insurer EID", true, false));
                dictParams = objHelper.SetOptionsetFieldParam("CLAIM|POLICY|INSURER_EID", "=", "Claim Search->POLICY->Policy Insurer->Insurer EID", TMConstants.NumericFieldType, entityId.ToString(), string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null, duplicateRREEntityIds));
            }
            else
            {
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("CLAIM|POLICY_ENH|INSURER_EID", false, "Claim Search->Enhanced Policy->Policy Insurer->Insurer EID", true, false));
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("CLAIM|POLICY|INSURER_EID", false, "Claim Search->POLICY->Policy Insurer->Insurer EID", true, false));
            }

            optionSet.filterCriteria.Add(filterCriteria);
            if ((entityTableId < 1005 || entityTableId > 1012) && entityId > 0)
            {
                filterCriteria = new FilterCriteria();
                SetMMSEACommonOptionSet(mmsea, objUser, filterCriteria, lobCodes, dicParams, sMMSEAOFESTE_TEXT, intDuplicateRREEntityIdList);
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("CLAIM|POLICY|INSURER_EID", false, "Claim Search->POLICY->Policy Insurer->Insurer EID", true, false));
                dictParams = objHelper.SetOptionsetFieldParam("CLAIM|POLICY_ENH|INSURER_EID", "=", "Claim Search->Enhanced Policy->Policy Insurer->Insurer EID", TMConstants.NumericFieldType, entityId.ToString(), string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null, duplicateRREEntityIds));
                optionSet.filterCriteria.Add(filterCriteria);
            }

            extractToolOptionSetCollection.OptionSetArray.Add(optionSet);
        }
    }
}
