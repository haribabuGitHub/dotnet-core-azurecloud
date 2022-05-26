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
                ModuleName = mbr.TaskManager.SystemModuleName.ToUpper() + "-" + mbr.ExportTypeA.ShortCode.ToUpper(),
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
                filterCriteria.DisplayFields.Add(this.AddOptionsetDisplayField("d10d87e2add259a2317cf6207d6a9929f4ac56ace11408e0afefeed75ea7647c", mbr.RemoveSSN, "Claim Search->Claimant->Claimant SSN/Tax ID"));

                // CLAIM|ORG_ENTITY|TAX_ID
                filterCriteria.DisplayFields.Add(this.AddOptionsetDisplayField("0067c548553cbfcc76028068e716c65c4ad13cf5745ca0d2", mbr.RemoveSSN, "Claim Search->Organization Heirarchy->Org Hier. - SSN/Tax ID"));
            }

            string fromDate = this.GetLastRunDate(mbr.ClaimExportLastRunDate, mbr.ExportDateOnUIForClaim, objUser);

            // CLAIM | CLAIM | DTTM_RCD_LAST_UPD
            dictParams = this.SetOptionsetFieldParam("d10d87e2add259a2290fccb106d8c454a28e53b57f688f73e37a858ee6e9423c", ">=", "Claim Search->Claim->Claim Info->Claim Last Updated Date", "DATE", fromDate, string.Empty);
            filterCriteria.SearchFields.Add(this.AddOptionsetField(dictParams, string.Empty, null));

            // CLAIM | CLAIM | LINE_OF_BUS_CODE
            dictParams = this.SetOptionsetFieldParam("d10d87e2add259a2736fb91225aaad719f51e14c8108d06e6f48db19d014a7f6", "=", "Claim Search->Claim->Claim Info->Line of Business", "CODE_MULTILOOKUP", string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(this.AddOptionsetField(dictParams, "LINE_OF_BUSINESS", mbr.LOBCodeA));

            // CLAIM|CLAIM|SERVICE_CODE
            dictParams = this.SetOptionsetFieldParam("d10d87e2add259a2fc13f11e652aaccc93f2d48aa14e0da1", "=", "Claim Search->Claim->Claim Info->Service Code", "CODE_MULTILOOKUP", string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(this.AddOptionsetField(dictParams, "SERVICE_CODE", mbr.ServiceCodeA));

            // CLAIM|CLAIM|CLAIM_STATUS_CODE
            dictParams = this.SetOptionsetFieldParam("d10d87e2add259a2775c8e4c548aed0f5d20ee73334df791b5735aa058aa7e21", "=", "Claim Search->Claim->Claim Info->Claim Status", "CODE_MULTILOOKUP", string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(this.AddOptionsetField(dictParams, "CLAIM_STATUS", mbr.ClaimStatusA));

            // CLAIM|ADJUSTER_ENTITY|ENTITY_ID
            dictParams = this.SetOptionsetFieldParam("665bf61d79259da91b4e8718f99c9e0d03168c22529ca6a6fa593b50bd3a0253", "=", "Claim Search->Adjuster->Claim Adjuster lookup", "CODE_MULTILOOKUP", string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(this.AddOptionsetField(dictParams, "ADJUSTERS", mbr.ClaimAjusterA));

            // CLAIM|EVENT|DEPT_EID
            dictParams = this.SetOptionsetFieldParam("f565d419006c2a54a83baeab64f9ff67ae10263ce426d52f", "=", "Claim Search->EVENT->Event Info->Department", "CODE_MULTILOOKUP", string.Empty, string.Empty);

            filterCriteria.SearchFields.Add(this.AddOptionsetField(dictParams, "DEPARTMENT", mbr.OrganizationHirearchyA));
            objExtractToolsOption.filterCriteria.Add(filterCriteria);
        }

        private void SetOptionSetForEntity(Mbr mbr, ExtractToolsOptionset objExtractToolsOption, UserLogin objUser, SysSettings objSysSettings)
        {
            FilterCriteria filterCriteria = new FilterCriteria();
            OptionsetField objOptionsetField = new OptionsetField();
            Dictionary<string, object> dictParams;
            List<Codes> lstCodeId = new List<Codes>();

            if (mbr.PeopleTableIds.Count > 0 && mbr.EntityTableIds.Count == 0)
            {
                lstCodeId = mbr.PeopleTableIds;
            }
            else if (mbr.EntityTableIds.Count > 0 && mbr.PeopleTableIds.Count == 0)
            {
                lstCodeId = mbr.EntityTableIds;
            }
            else if (mbr.PeopleTableIds.Count > 0 && mbr.EntityTableIds.Count > 0)
            {
                lstCodeId = mbr.PeopleTableIds.Concat(mbr.EntityTableIds).ToList();
            }

            if (mbr.IncludeSuffix)
            {
                // ENTITY|ENTITY_SUPP|ATTY_SUF_TEXT
                filterCriteria.DisplayFields.Add(this.AddOptionsetDisplayField("5b18733b9227b143d815e25b9272f94d2f1ff0afafd2663edcbf4284e4e10045", mbr.IncludeSuffix, "People/Entity Search->Entity (All People/Org./Entities) Supplemental->Entity Supplemental->Entity Suffix"));
            }

            string fromDate = this.GetLastRunDate(mbr.ExportDateOnUIForEntity, mbr.ExportFromDate, objUser);

            // ENTITY|ENTITY|DTTM_RCD_LAST_UPD
            dictParams = this.SetOptionsetFieldParam("5b18733b9227b1433394a0d5383cf2429665ddc5edd72e5f29423dbd86eb90c2", ">=", "People/Entity Search->ENTITY->Entity/People Info->Entity Last Updated Date", "DATE", fromDate, string.Empty);
            filterCriteria.SearchFields.Add(this.AddOptionsetField(dictParams, string.Empty, null));

            // ENTITY|ENTITY|ENTITY_TABLE_ID
            dictParams = this.SetOptionsetFieldParam("5b18733b9227b1437cf616e0432a0d4b7014babd3307aa1fd7a034738740e05e", "=", "People/Entity Search->ENTITY->Entity/People Info->Type", "CODE_MULTILOOKUP", string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(this.AddOptionsetField(dictParams, "4|5|7", lstCodeId));
            if (objSysSettings.UseEntityRole)
            {
                List<Codes> lstCode = this.GetEntityCategoryCodeIdFromRelatedCode(objUser, mbr.Entity_Category);
                dictParams = this.SetOptionsetFieldParam("5b18733b9227b143353de6bfc85c5c8e8bf534d5bf84c5ebe997c0b0da9b90ef", "=", "Entity Search->ENTTITY CATEGORY->Entity->Entity/People Info->Category", "CODE_MULTILOOKUP", string.Empty, string.Empty);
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
                objOptionsetField.FieldLink = dictParams["fieldLink"].ToString();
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
                fromDate = Conversion.GetUIDate(Convert.ToString(dt), objUser.objUser.NlsCode.ToString(), objUser.Configuration, objUser.ConnectionStrings);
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
