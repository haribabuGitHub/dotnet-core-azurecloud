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
    using Claims.ExtractTool;
    using Claims.ExtractTool.Models;
    using FilterCriteria = Claims.ExtractTool.Models.FilterCriteria;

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
        private static void SetMMSEACommonOptionSet(Mmsea mmsea, UserLogin objUser, FilterCriteria filterCriteria, Dictionary<string, object> dictInputParams,Dictionary<int, List<int>> dictRREEntityIdsAndLobs)
        {
            int entityTableId = (int)dictInputParams["entitytableid"];
            int entityId = (int)dictInputParams["entityid"];
            OptionSetExtractRecordsDetails extractRecord = new OptionSetExtractRecordsDetails();
            List<Codes> lobCodes = (List<Codes>)dictInputParams["lobCodes"];
            string sMMSEAOFESTE_TEXT = dictInputParams["sMMSEAOFESTE_TEXT"].ToString();

            LocalCache objCache = new LocalCache(objUser.objRiskmasterDatabase.ConnectionString, objUser.ClientId, objUser.Configuration, objUser.ConnectionStrings);
            ExtractOptionset optionSet = new ExtractOptionset();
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
            List<string> strEntityIdAndLobCodes = new List<string>();
            foreach (KeyValuePair<int, List<int>> entityLobPair in dictRREEntityIdsAndLobs)
            {
                strEntityIdAndLobCodes.Add(entityLobPair.Key + "_" + string.Join(",", entityLobPair.Value));
            }

            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("RREEntityIdsAndLobs", strEntityIdAndLobCodes));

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
        /// SetOptionsetForTin.
        /// </summary>
        /// <param name="mmsea">mmsea.</param>
        /// <param name="objHelper">objHelper.</param>
        /// <param name="entityId">entityId.</param>
        /// <param name="dictInputParams">dictInputParams.</param>
        /// <param name="tinOptionSet">tinOptionSet.</param>
        private static void SetOptionsetForTin(Mmsea mmsea, ImportExtractHelper objHelper, int entityId, Dictionary<string, string> dictInputParams, ExtractOptionset tinOptionSet)
        {
            OptionSetExtractRecordsDetails extractRecord = new OptionSetExtractRecordsDetails();
            tinOptionSet.optionSetExtractRecordsDetails = new List<OptionSetExtractRecordsDetails>();
            FilterCriteria tinFilterCriteria = new FilterCriteria();
            Dictionary<string, object> dictParams;
            List<SearchInputValues> svalues = new List<SearchInputValues>
                {
                    new SearchInputValues() { Value = entityId.ToString() },
                };
            tinOptionSet.Identifier = "TIN";
            if (entityId == -2)
            {
                tinOptionSet.IgnoreSearchExecution = true;
            }

            dictParams = objHelper.SetOptionsetFieldParam("ENTITY|ENTITY|ENTITY_ID", "=", "People/Entity Search->ENTITY->Entity/People Info->Entity Id", TMConstants.NumericFieldType, string.Empty, string.Empty);
            tinFilterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null, svalues));

            tinFilterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("RREID", mmsea.RREId));
            tinFilterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("Entity_ID", entityId));
            tinFilterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("MMSEAOFESTE_TEXT", dictInputParams["sMMSEAOFESTE_TEXT"]));
            tinFilterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("RECOVERY_AGENT_NAME", dictInputParams["recoveryAgentName"]));
            tinFilterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("RECOVERY_AGENT_ADDR1", dictInputParams["recoveryAgentAddress1"]));
            tinFilterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("RECOVERY_AGENT_ADDR2", dictInputParams["recoveryAgentAddress2"]));
            tinFilterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("RECOVERY_AGENT_CITY", dictInputParams["recoveryAgentCity"]));
            tinFilterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("RECOVERY_AGENT_STATE_ID", dictInputParams["recoveryAgentState"]));
            tinFilterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("RECOVERY_AGENT_ZIP_CODE", dictInputParams["recoveryAgentZip"]));
            extractRecord.ExtractIdentifier = "Default";
            extractRecord.FilterCriteria.Add(tinFilterCriteria);
            tinOptionSet.optionSetExtractRecordsDetails.Add(extractRecord);
            //tinOptionSet.filterCriteria.Add(tinFilterCriteria);
        }

        /// <summary>
        /// Get Entity Table Id.
        /// </summary>
        /// <param name="entityId">entity id.</param>
        /// <param name="connectionString">conn string.</param>
        private static void GetEntityTableIdAndTinFlag(int entityId, string connectionString, ref bool otherTinEditFlag, ref int entityTableId)
        {
            if (entityId > 0)
            {
                using DbReader objReader = DbFactory.ExecuteReader(connectionString, "SELECT ENTITY_TABLE_ID, MMSEA_TIN_EDT_FLAG FROM ENTITY WHERE ENTITY_ID =" + entityId);
                if (objReader.Read())
                {
                    entityTableId = objReader.GetInt("ENTITY_TABLE_ID");
                    otherTinEditFlag = objReader.GetBoolean("MMSEA_TIN_EDT_FLAG");
                }
            }
        }

        /// <summary>
        /// SetMMSEATinEditFlag.
        /// </summary>
        /// <param name="connectionString">connectionString.</param>
        /// <param name="clientTinEditFlag">clientTinEditFlag.</param>
        private static void GetClientTinEditFlag(string connectionString, ref bool clientTinEditFlag)
        {
            using DbReader objReadersysParms = DbFactory.ExecuteReader(connectionString, "SELECT MMSEA_TIN_EDT_FLAG FROM SYS_PARMS");
            if (objReadersysParms.Read())
            {
                clientTinEditFlag = objReadersysParms.GetBoolean("MMSEA_TIN_EDT_FLAG");
            }
        }

        /// <summary>
        /// ValidateAndShowTinFile.
        /// </summary>
        /// <param name="clientTinEditFlag">clientTinEditFlag.</param>
        /// <param name="otherTinEditFlag">otherTinEditFlag.</param>
        /// <param name="mmseaTinEditFlag">mmseaTinEditFlag.</param>
        /// <param name="entityId">entityId.</param>
        /// <returns>will Tin generate or not.</returns>
        private static bool GenerateTinFile(bool clientTinEditFlag, bool otherTinEditFlag, bool mmseaTinEditFlag, int entityId)
        {
            bool tinEditFlag;
            bool isGenerateTinFile = false;
            if (entityId == -2)
            {
                tinEditFlag = !clientTinEditFlag && mmseaTinEditFlag == false ? false : true;
            }
            else
            {
                tinEditFlag = !otherTinEditFlag && mmseaTinEditFlag == false ? false : true;
            }

            if (tinEditFlag || otherTinEditFlag || clientTinEditFlag)
            {
                isGenerateTinFile = true;
            }

            return isGenerateTinFile;
        }

        private static void CheckAndAddAllLobs(int firstLOB, List<Codes> lobCodes)
        {
            if (firstLOB == -3 || firstLOB == 1)
            {
                lobCodes.Add(new Codes() { Id = 243 });
                lobCodes.Add(new Codes() { Id = 241 });
                lobCodes.Add(new Codes() { Id = 242 });
                lobCodes.Add(new Codes() { Id = 847 });
            }
        }

        private static void AddLobForRRE(int firstLOB, List<int> intLobsForRRE)
        {
            if (firstLOB == -3 || firstLOB == 1)
            {
                intLobsForRRE.Add(243);
                intLobsForRRE.Add(241);
                intLobsForRRE.Add(242);
                intLobsForRRE.Add(847);
            }
            else
            {
                intLobsForRRE.Add(firstLOB);
            }
        }

        private void SetPolicyInsurerEidFieldForSearch(FilterCriteria filterCriteria, int entityTableId, int entityId, ImportExtractHelper objHelper, List<SearchInputValues> lstRREEntityIds)
        {
            Dictionary<string, object> dictParams;
            if ((entityTableId < 1005 || entityTableId > 1012) && entityId > 0)
            {
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("CLAIM|POLICY_ENH|INSURER_EID", false, "Claim Search->Enhanced Policy->Policy Insurer->Insurer EID", true, false));
                dictParams = objHelper.SetOptionsetFieldParam("CLAIM|POLICY|INSURER_EID", "=", "Claim Search->POLICY->Policy Insurer->Insurer EID", TMConstants.NumericFieldType, entityId.ToString(), string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null, lstRREEntityIds));
            }
            else
            {
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("CLAIM|POLICY_ENH|INSURER_EID", false, "Claim Search->Enhanced Policy->Policy Insurer->Insurer EID", true, false));
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("CLAIM|POLICY|INSURER_EID", false, "Claim Search->POLICY->Policy Insurer->Insurer EID", true, false));
            }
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
        //private ExtractToolOptionSetCollection MMSEAExtractOptionSet(Mmsea mmsea, UserLogin objUser)
        private ExtractOptionSetCollection MMSEAExtractOptionSet(Mmsea mmsea, UserLogin objUser)
        {
            //ExtractToolOptionSetCollection extractToolOptionSetCollection = new ExtractToolOptionSetCollection();
            ExtractOptionSetCollection extractToolOptionSetCollection = new ExtractOptionSetCollection();
            this.SetOptionsetForMMSEAExtract(mmsea, objUser.objRiskmasterDatabase.ConnectionString, extractToolOptionSetCollection, objUser);
            return extractToolOptionSetCollection;
        }

        private void SetOptionsetForMMSEAExtract(Mmsea mmsea, string connectionString, ExtractOptionSetCollection extractToolOptionSetCollection, UserLogin objUser)
        {
            ExtractOptionset optionSet = new ExtractOptionset();
            optionSet.optionSetExtractRecordsDetails = new List<OptionSetExtractRecordsDetails>();
            OptionSetExtractRecordsDetails extractRecord = new OptionSetExtractRecordsDetails();
            ImportExtractHelper objHelper = new ImportExtractHelper(objUser);
            FilterCriteria filterCriteria = new FilterCriteria();
            optionSet.DiarySettings = new DiarySettings();
            int entityId = 0;
            int firstLOB = 0;
            int secondLOB;
            string sMMSEAOFESTE_TEXT = string.Empty;
            int entityTableId = 0;
            bool clientTinEditFlag = false;
            bool otherTinEditFlag = false;
            bool mmseaTinEditFlag = false;
            string recoveryAgentName = string.Empty;
            string recoveryAgentAddress1 = string.Empty;
            string recoveryAgentAddress2 = string.Empty;
            string recoveryAgentCity = string.Empty;
            int recoveryAgentState = 0;
            string recoveryAgentZip = string.Empty;
            List<Codes> lobCodes = new List<Codes>();
            List<SearchInputValues> lstRREEntityIds = new List<SearchInputValues>();
            Dictionary<int, List<int>> dictREEntityIdsAndLobs = new Dictionary<int, List<int>>();
            List<int> intLobsForRRE;

            string sql = "SELECT ENTITY_X_MMSEA.ENTITY_ID,ENTITY_X_MMSEA.LINE_OF_BUS_CODE, ENTITY_X_MMSEA.SECOND_LOB_CODE, MMSEA_OFE_STE_TEXT, MMSEA_TIN_EDT_FLAG, " +
               "RECOVERY_AGENT_NAME, RECOVERY_AGENT_ADDR1, RECOVERY_AGENT_ADDR2, RECOVERY_AGENT_CITY, RECOVERY_AGENT_STATE_ID, RECOVERY_AGENT_ZIP_CODE" +
               " FROM ENTITY_X_MMSEA WHERE LINE_OF_BUS_CODE != 0 AND ENTITY_X_MMSEA.MMSEA_REPRTER_TEXT = " + "'" + mmsea.RREId + "'";

            Dictionary<string, int> dicParams = new Dictionary<string, int>();
            Dictionary<string, string> dicTinParams = new Dictionary<string, string>();
            using (DbReader objReader = DbFactory.ExecuteReader(connectionString, sql.ToString()))
            {
                while (objReader.Read())
                {
                    entityId = objReader.GetInt("ENTITY_ID");
                    if (dictREEntityIdsAndLobs.ContainsKey(entityId))
                    {
                        intLobsForRRE = dictREEntityIdsAndLobs[entityId];
                    }
                    else
                    {
                        intLobsForRRE = new List<int>();
                        dictREEntityIdsAndLobs.Add(entityId, intLobsForRRE);
                    }

                    firstLOB = objReader.GetInt("LINE_OF_BUS_CODE");
                    lobCodes.Add(new Codes() { Id = firstLOB });
                    AddLobForRRE(firstLOB, intLobsForRRE);
                    secondLOB = objReader.GetInt("SECOND_LOB_CODE");
                    if (secondLOB != 0)
                    {
                        lobCodes.Add(new Codes() { Id = secondLOB });
                        intLobsForRRE.Add(secondLOB);
                    }

                    dictREEntityIdsAndLobs[entityId] = intLobsForRRE;
                    sMMSEAOFESTE_TEXT = objReader.GetString("MMSEA_OFE_STE_TEXT");
                    lstRREEntityIds.Add(new SearchInputValues() { Value = entityId.ToString() });
                    mmseaTinEditFlag = objReader.GetBoolean("MMSEA_TIN_EDT_FLAG");
                    recoveryAgentName = objReader.GetString("RECOVERY_AGENT_NAME");
                    recoveryAgentAddress1 = objReader.GetString("RECOVERY_AGENT_ADDR1");
                    recoveryAgentAddress2 = objReader.GetString("RECOVERY_AGENT_ADDR2");
                    recoveryAgentCity = objReader.GetString("RECOVERY_AGENT_CITY");
                    recoveryAgentState = objReader.GetInt("RECOVERY_AGENT_STATE_ID");
                    recoveryAgentZip = objReader.GetString("RECOVERY_AGENT_ZIP_CODE");
                }
            }

            GetEntityTableIdAndTinFlag(entityId, connectionString, ref otherTinEditFlag, ref entityTableId);
            GetClientTinEditFlag(connectionString, ref clientTinEditFlag);

            CheckAndAddAllLobs(firstLOB, lobCodes);

            dicTinParams.Add("sMMSEAOFESTE_TEXT", sMMSEAOFESTE_TEXT);
            dicTinParams.Add("recoveryAgentName", recoveryAgentName);
            dicTinParams.Add("recoveryAgentAddress1", recoveryAgentAddress1);
            dicTinParams.Add("recoveryAgentAddress2", recoveryAgentAddress2);
            dicTinParams.Add("recoveryAgentCity", recoveryAgentCity);
            dicTinParams.Add("recoveryAgentState", recoveryAgentState.ToString());
            dicTinParams.Add("recoveryAgentZip", recoveryAgentZip);


            //SetMMSEACommonOptionSet(mmsea, objUser, filterCriteria, lobCodes, dicParams, sMMSEAOFESTE_TEXT, dictREEntityIdsAndLobs);
            //optionSet.DiarySettings.SendDiaryCurrentAdj = mmsea.DiaryNotificationToAdj;
            //this.SetPolicyInsurerEidFieldForSearch(filterCriteria, entityTableId, entityId, objHelper, lstRREEntityIds);
            //extractRecord.ExtractIdentifier = "ClaimantDetail";
            //extractRecord.FilterCriteria.Add(filterCriteria);

            //if ((entityTableId < 1005 || entityTableId > 1012) && entityId > 0)
            //{
            //    filterCriteria = new FilterCriteria();
            //    SetMMSEACommonOptionSet(mmsea, objUser, filterCriteria, lobCodes, dicParams, sMMSEAOFESTE_TEXT, dictREEntityIdsAndLobs);
            //    filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("CLAIM|POLICY|INSURER_EID", false, "Claim Search->POLICY->Policy Insurer->Insurer EID", true, false));
            //    dictParams = objHelper.SetOptionsetFieldParam("CLAIM|POLICY_ENH|INSURER_EID", "=", "Claim Search->Enhanced Policy->Policy Insurer->Insurer EID", TMConstants.NumericFieldType, entityId.ToString(), string.Empty);
            //    filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null, lstRREEntityIds));
            //    extractRecord.FilterCriteria.Add(filterCriteria);
            //}
            Dictionary<string, object> dictInputParams = new Dictionary<string, object>
            {
                { "entityid", entityId },
                { "entitytableid", entityTableId },
                { "lobCodes", lobCodes },
                { "sMMSEAOFESTE_TEXT", sMMSEAOFESTE_TEXT },
                { "lstRREEntityIds", lstRREEntityIds },
            };

            if (mmsea.FileFormat.ShortCode.ToUpper() == "CLAIM")
            {
                optionSet.Identifier = "ClaimInput";
            }

            optionSet.DiarySettings.SendDiaryCurrentAdj = mmsea.DiaryNotificationToAdj;
            extractRecord.ExtractIdentifier = "ClaimantDetail";
            extractRecord = this.SetExtractRecordOptionSetValuesForClaimant(mmsea, objUser, filterCriteria, dictInputParams, dictREEntityIdsAndLobs, objHelper);
            optionSet.optionSetExtractRecordsDetails.Add(extractRecord);

            extractRecord = this.SetExtractRecordOptionSetValuesForClaimant(mmsea, objUser, filterCriteria, dictInputParams, dictREEntityIdsAndLobs, objHelper);
            extractRecord.ExtractIdentifier = "ClaimantAuxDetail";
            optionSet.optionSetExtractRecordsDetails.Add(extractRecord);
            extractToolOptionSetCollection.OptionSetArray.Add(optionSet);

            bool isGenerateTinFile = (mmsea.FileFormat.ShortCode.ToUpper() != "QUERY") && GenerateTinFile(clientTinEditFlag, otherTinEditFlag, mmseaTinEditFlag, entityId);

            if (isGenerateTinFile)
            {
                ExtractOptionset tinOptionSet = new ExtractOptionset();
                SetOptionsetForTin(mmsea, objHelper, entityId, dicTinParams, tinOptionSet);
                extractToolOptionSetCollection.OptionSetArray.Add(tinOptionSet);
            }
        }

        private OptionSetExtractRecordsDetails SetExtractRecordOptionSetValuesForClaimant(Mmsea mmsea, UserLogin objUser, FilterCriteria filterCriteria,Dictionary<string,object> dictInputParams, Dictionary<int, List<int>> dictREEntityIdsAndLobs, ImportExtractHelper objHelper)
        {
            int entityTableId = (int)dictInputParams["entitytableid"];
            int entityId = (int)dictInputParams["entityid"];
            Dictionary<string, object> dictParams;
            OptionSetExtractRecordsDetails extractRecord = new OptionSetExtractRecordsDetails();
            List<Codes> lobCodes = (List<Codes>)dictInputParams["lobCodes"];
            string sMMSEAOFESTE_TEXT = dictInputParams["sMMSEAOFESTE_TEXT"].ToString();
            List<SearchInputValues> lstRREEntityIds = (List<SearchInputValues>)dictInputParams["lstRREEntityIds"];

            SetMMSEACommonOptionSet(mmsea, objUser, filterCriteria, dictInputParams, dictREEntityIdsAndLobs);

            this.SetPolicyInsurerEidFieldForSearch(filterCriteria, entityTableId, entityId, objHelper, lstRREEntityIds);
            extractRecord.ExtractIdentifier = "ClaimantDetail";
            extractRecord.FilterCriteria.Add(filterCriteria);

            if ((entityTableId < 1005 || entityTableId > 1012) && entityId > 0)
            {
                filterCriteria = new FilterCriteria();
                SetMMSEACommonOptionSet(mmsea, objUser, filterCriteria, dictInputParams, dictREEntityIdsAndLobs);
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("CLAIM|POLICY|INSURER_EID", false, "Claim Search->POLICY->Policy Insurer->Insurer EID", true, false));
                dictParams = objHelper.SetOptionsetFieldParam("CLAIM|POLICY_ENH|INSURER_EID", "=", "Claim Search->Enhanced Policy->Policy Insurer->Insurer EID", TMConstants.NumericFieldType, entityId.ToString(), string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null, lstRREEntityIds));
                extractRecord.FilterCriteria.Add(filterCriteria);
            }
            return extractRecord;
        }
    }
}
