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
                OptionSetJson = this.GetMBRJson(mbr),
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
                objTMModel.ExtractToolOptionSet = this.MBRExtractOptionSet(mbr, userLogin);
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
            string json = helper.GetOptionsetConfigJson(optionsetId, TMConstants.MBRConst, subTaskType, out string optionSetName, configName);

            if (!string.IsNullOrEmpty(json))
            {
                mbr = JsonConvert.DeserializeObject<Mbr>(json);
                mbr.OptionSetName = optionSetName;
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
        /// Get mbr json option set model.
        /// </summary>
        /// <param name="mbr">mbr.</param>
        /// <returns>string.</returns>
        public string GetMBRJson(Mbr mbr)
        {
            return JsonConvert.SerializeObject(mbr);
        }

        private ExtractToolsOptionset MBRExtractOptionSet(Mbr mbr, UserLogin objUser)
        {
            ExtractToolsOptionset optionSet = new ExtractToolsOptionset();
            SysSettings sysSettingsGlobal = new SysSettings(objUser.objRiskmasterDatabase.ConnectionString, objUser.ClientId, objUser.Configuration, objUser.ConnectionStrings);
            if (mbr.ExportTypeA.ShortCode.ToString().ToUpper() == "CLAIM")
            {
                this.SetOptionSetForClaim(mbr, optionSet, objUser);
            }
            else
            {
                this.SetOptionSetForEntity(mbr, optionSet, objUser, sysSettingsGlobal);
            }

            return optionSet;
        }

        private void SetOptionSetForClaim(Mbr mbr, ExtractToolsOptionset objExtractToolsOption, UserLogin objUser)
        {
            FilterCriteria filterCriteria = new FilterCriteria();
            Dictionary<string, object> dictParams;
            if (mbr.RemoveSSN)
            {
                // CLAIM|CLAIMANT_ENTITY|TAX_ID
                filterCriteria.DisplayFields.Add(this.AddOptionsetDisplayField("CLAIM|CLAIMANT_ENTITY|TAX_ID", mbr.RemoveSSN, "Claim Search->Claimant->Claimant SSN/Tax ID"));

                // CLAIM|ORG_ENTITY|TAX_ID
                filterCriteria.DisplayFields.Add(this.AddOptionsetDisplayField("CLAIM|ORG_ENTITY|TAX_ID", mbr.RemoveSSN, "Claim Search->Organization Heirarchy->Org Hier. - SSN/Tax ID"));
            }

            string fromDate = this.GetLastRunDate(mbr.ClaimExportLastRunDate, mbr.ExportDateOnUIForClaim, objUser);

            // CLAIM | CLAIM | DTTM_RCD_LAST_UPD
            dictParams = this.SetOptionsetFieldParam("CLAIM|CLAIM|DTTM_RCD_LAST_UPD", ">=", "Claim Search->Claim->Claim Info->Claim Last Updated Date", "DATE", fromDate, string.Empty);
            filterCriteria.SearchFields.Add(this.AddOptionsetField(dictParams, string.Empty, null));

            // CLAIM | CLAIM | LINE_OF_BUS_CODE
            dictParams = this.SetOptionsetFieldParam("CLAIM|CLAIM|LINE_OF_BUS_CODE", "=", "Claim Search->Claim->Claim Info->Line of Business", "CODE_MULTILOOKUP", string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(this.AddOptionsetField(dictParams, "LINE_OF_BUSINESS", mbr.LOBCodeA));

            // CLAIM|CLAIM|SERVICE_CODE
            dictParams = this.SetOptionsetFieldParam("CLAIM|CLAIM|SERVICE_CODE", "=", "Claim Search->Claim->Claim Info->Service Code", "CODE_MULTILOOKUP", string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(this.AddOptionsetField(dictParams, "SERVICE_CODE", mbr.ServiceCodeA));

            // CLAIM|CLAIM|CLAIM_STATUS_CODE
            dictParams = this.SetOptionsetFieldParam("CLAIM|CLAIM|CLAIM_STATUS_CODE", "=", "Claim Search->Claim->Claim Info->Claim Status", "CODE_MULTILOOKUP", string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(this.AddOptionsetField(dictParams, "CLAIM_STATUS", mbr.ClaimStatusA));

            // CLAIM|ADJUSTER_ENTITY|ENTITY_ID
            dictParams = this.SetOptionsetFieldParam("CLAIM|ADJUSTER_ENTITY|ENTITY_ID", "=", "Claim Search->Adjuster->Claim Adjuster lookup", "CODE_MULTILOOKUP", string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(this.AddOptionsetField(dictParams, "ADJUSTERS", mbr.ClaimAjusterA));

            // CLAIM|EVENT|DEPT_EID
            dictParams = this.SetOptionsetFieldParam("CLAIM|EVENT|DEPT_EID", "=", "Claim Search->EVENT->Event Info->Department", "CODE_MULTILOOKUP", string.Empty, string.Empty);

            filterCriteria.SearchFields.Add(this.AddOptionsetField(dictParams, "DEPARTMENT", mbr.OrganizationHirearchyA));
            objExtractToolsOption.filterCriteria.Add(filterCriteria);
        }

        private void SetOptionSetForEntity(Mbr mbr, ExtractToolsOptionset objExtractToolsOption, UserLogin objUser, SysSettings objSysSettings)
        {
            FilterCriteria filterCriteria = new FilterCriteria();
            Dictionary<string, object> dictParams;
            List<Codes> lstCodeId;

            lstCodeId = mbr.PeopleTableIds.Concat(mbr.EntityTableIds).ToList();

            if (mbr.IncludeSuffix)
            {
                // ENTITY|ENTITY_SUPP|ATTY_SUF_TEXT
                filterCriteria.DisplayFields.Add(this.AddOptionsetDisplayField("ENTITY|ENTITY_SUPP|ATTY_SUF_TEXT", mbr.IncludeSuffix, "People/Entity Search->Entity (All People/Org./Entities) Supplemental->Entity Supplemental->Entity Suffix"));
            }

            string fromDate = this.GetLastRunDate(mbr.ExportDateOnUIForEntity, mbr.ExportFromDate, objUser);

            // ENTITY|ENTITY|DTTM_RCD_LAST_UPD
            dictParams = this.SetOptionsetFieldParam("ENTITY|ENTITY|DTTM_RCD_LAST_UPD", ">=", "People/Entity Search->ENTITY->Entity/People Info->Entity Last Updated Date", "DATE", fromDate, string.Empty);
            filterCriteria.SearchFields.Add(this.AddOptionsetField(dictParams, string.Empty, null));

            // ENTITY|ENTITY|ENTITY_TABLE_ID
            dictParams = this.SetOptionsetFieldParam("ENTITY|ENTITY|ENTITY_TABLE_ID", "=", "People/Entity Search->ENTITY->Entity/People Info->Type", "CODE_MULTILOOKUP", string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(this.AddOptionsetField(dictParams, "4|5|7", lstCodeId));
            if (objSysSettings.UseEntityRole)
            {
                List<Codes> lstCode = this.GetEntityCategoryCodeIdFromRelatedCode(objUser, mbr.Entity_Category);
                dictParams = this.SetOptionsetFieldParam("ENTITY|ENTITY_X_CATEGORY|CODE_ID", "=", "Entity Search->ENTTITY CATEGORY->Entity->Entity/People Info->Category", "CODE_MULTILOOKUP", string.Empty, string.Empty);
                filterCriteria.SearchFields.Add(this.AddOptionsetField(dictParams, "ER_USER_CATEGORY", lstCode));
            }

            filterCriteria.AdditionalSettings.Add(this.SetAdditionalSettings("UseSourceFileforSuffixUpdates", Convert.ToBoolean(mbr.IncludeSuffix)));
            filterCriteria.AdditionalSettings.Add(this.SetAdditionalSettings("UpdateEntitySuffixforAllEntities", Convert.ToBoolean(mbr.UpdAllSuffixes)));
            objExtractToolsOption.filterCriteria.Add(filterCriteria);
        }

        private Dictionary<string, object> SetOptionsetFieldParam(string fieldLink, string operation, string fieldDescription, string fieldType, string fieldValue1, string fieldValue2)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            dictParams.Add("fieldLink", fieldLink);
            dictParams.Add("operation", operation);
            dictParams.Add("fieldDescription", fieldDescription);
            dictParams.Add("fieldType", fieldType);
            dictParams.Add("fieldValue1", fieldValue1);
            dictParams.Add("fieldValue2", fieldValue2);
            return dictParams;
        }

        private OptionsetDisplayField AddOptionsetDisplayField(string fieldLink, bool fieldValue, string fieldDescription)
        {
            string[] arr = fieldLink.Split("|");
            fieldLink = CommonFunctions.GetEncryptedSearchFieldLink(arr[0], arr[1], arr[2]);
            bool bSuccess = false;
            OptionsetDisplayField objOptionsetDisplayField = new OptionsetDisplayField();
            objOptionsetDisplayField.FieldLink = fieldLink;
            objOptionsetDisplayField.Visible = Conversion.CastToType<bool>(fieldValue.ToString(), out bSuccess);
            objOptionsetDisplayField.FieldDescription = fieldDescription;
            return objOptionsetDisplayField;
        }

        private OptionsetField AddOptionsetField(Dictionary<string, object> dictParams, string codeTable, List<Codes> lstCodeId)
        {
            OptionsetField objOptionsetField = new OptionsetField();
            if (dictParams != null)
            {
                string[] arr = dictParams["fieldLink"].ToString().Split("|");
                string fieldLink = CommonFunctions.GetEncryptedSearchFieldLink(arr[0], arr[1], arr[2]);

                objOptionsetField.FieldLink = fieldLink;
                objOptionsetField.Operation = dictParams["operation"].ToString();
                objOptionsetField.FieldDescription = dictParams["fieldDescription"].ToString();

                switch (dictParams["fieldType"].ToString().ToUpper())
                {
                    case "DATE":
                        {
                            objOptionsetField.StartDate = dictParams["fieldValue1"].ToString();
                            objOptionsetField.EndDate = dictParams["fieldValue2"].ToString();
                            break;
                        }
                }

                objOptionsetField.CodeTable = codeTable;
                if (lstCodeId != null && lstCodeId.Count > 0)
                {
                    objOptionsetField.CodeValues = this.AddCodeValues(lstCodeId);
                }
            }

            return objOptionsetField;
        }

        private string GetLastRunDate(string lastRunDate, string exportDateOnUI, UserLogin objUser)
        {
            string fromDate;
            if (!string.IsNullOrEmpty(exportDateOnUI))
            {
                fromDate = exportDateOnUI;
            }
            else if (string.IsNullOrEmpty(lastRunDate))
            {
                fromDate = string.Empty;
            }
            else
            {
                DateTime dt = Convert.ToDateTime(Conversion.GetDateInServerFormat(lastRunDate, objUser.objUser.NlsCode.ToString(), objUser.ClientId, null, null));
                fromDate = Conversion.ToDbDate(dt);
            }

            return fromDate;
        }

        private AdditionalSettings SetAdditionalSettings(string key, object value)
        {
            AdditionalSettings objsetting = new AdditionalSettings();

            objsetting.Key = key;
            objsetting.Value = value;
            return objsetting;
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
                        Codes codes = new Codes();
                        codes.Id = Conversion.ConvertStrToInteger(item);
                        lst.Add(codes);
                    }
                }
            }

            return lst;
        }

        private List<CodeValue> AddCodeValues(List<Codes> codeId)
        {
            CodeValue objCodeValue;
            List<CodeValue> lstCode = new List<CodeValue>();
            if (codeId.Count > 0)
            {
                foreach (var item in codeId)
                {
                    objCodeValue = new CodeValue();
                    objCodeValue.CodeId = item.Id.ToString();
                    objCodeValue.ShortCode = item.ShortCode.ToString();
                    lstCode.Add(objCodeValue);
                }
            }

            return lstCode;
        }
    }
}
