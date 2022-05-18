namespace Utilities.API.Helpers.TaskManager
{
    using System.Collections.Generic;
    using Claims.Cache;
    using Claims.Models;
    using Claims.Security;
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
        /// <param name="mbr">MBR model.</param>
        /// <param name="userLogin">user login.</param>
        /// <param name="configKeys">config keys.</param>
        /// <returns>return true or false.</returns>
        public bool SaveMBR(MBR mbr, UserLogin userLogin, IConfiguration configKeys)
        {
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
            };

            if (mbr.TaskManager.SubTaskType.ToUpper() == TMConstants.SUBTASK_EXTRACT)
            {
                objTMModel.SubModule = mbr.ExportTypeA.Desc.ToUpper();
                objTMModel.ConfigName = mbr.ExportTypeA.ShortCode;
                objTMModel.ExtractToolOptionSet = this.MBRExtractOptionSet(mbr);
            }
            else if (mbr.TaskManager.SubTaskType.ToUpper() == TMConstants.SUBTASK_IMPORT)
            {
                // for import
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
        /// <param name="configName">config name.</param>
        /// <param name="isNew">Auto Populate Option set value.</param>
        /// <returns>oject of MBR class.</returns>
        public MBR GetMBRData(int optionsetId, UserLogin userLogin, IConfiguration configuration, string subTaskType, string configName, bool isNew = false)
        {
            
            MBR mbr = new MBR();
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            string optionSetName = string.Empty;
            string json = helper.GetOptionsetConfigJson(optionsetId, "MBR", subTaskType, ref configName, out optionSetName);
            if (!string.IsNullOrEmpty(json))
            {
                mbr = JsonConvert.DeserializeObject<MBR>(json);
                mbr.OptionSetName = optionSetName;
                mbr.ExportTypeA.Desc = configName;
                LocalCache objCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, userLogin.ConnectionStrings);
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
        public string GetMBRJson(MBR mbr)
        {
            return JsonConvert.SerializeObject(mbr);
        }

        private ExtractToolsOptionset MBRExtractOptionSet(MBR mbr)
        {
            ExtractToolsOptionset optionSet = new ExtractToolsOptionset();
            this.SetOptionSetForClaim(mbr, optionSet);
            return optionSet;
        }

        private void SetOptionSetForClaim(MBR mbr, ExtractToolsOptionset optionSet)
        {
            FilterCriteria filterCriteria = new FilterCriteria();
            filterCriteria.SearchFields.Add(this.AddOptionsetField("d10d87e2add259a2290fccb106d8c454a28e53b57f688f73e37a858ee6e9423c", ">=", "", "", mbr.ExportDateOnUIForEntity, "Claim Search->Claim->Claim Info->Claim Last Updated Date"));
            optionSet.filterCriteria.Add(filterCriteria);
        }

        private OptionsetField AddOptionsetField(string fieldLink, string operation, string codeId, string codeTable, string startDate, string fieldDescription)
        {
            OptionsetField objOptionsetField = new OptionsetField();
            objOptionsetField.FieldLink = fieldLink;
            objOptionsetField.Operation = operation;
            objOptionsetField.StartDate = startDate;
            objOptionsetField.CodeTable = codeTable;
            //objOptionsetField.CodeValues = addCodeValues(codeId);
            objOptionsetField.FieldDescription = fieldDescription;

            if (codeId.Contains(","))
            {
                objOptionsetField.CodeList = codeId;//With comma
            }
            else
            {
                objOptionsetField.CodeId = codeId;
            }

            return objOptionsetField;
        }
    }
}
