// <copyright file="HRInterfaceHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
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
    using Unity.Interception.Utilities;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// HRINTERFACEHelper.
    /// </summary>
    public class HRInterfaceHelper : IHRInterface
    {
        /// <summary>
        /// Get HR Data.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subTaskType.</param>
        /// <param name="configName">configName.</param>
        /// <returns>oject of HR_INTERFACE class.</returns>
        public HRInterface GetHrData(int optionsetId, UserLogin userLogin, string subTaskType, string configName)
        {
            HRInterface hr = new HRInterface();
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            ImportExtractOptions optionSet = helper.GetOptionsetConfigJson(optionsetId, TMConstants.HRConst, subTaskType, userLogin.DatabaseId, configName);
            if (optionSet != null && !string.IsNullOrEmpty(optionSet.ConfigJson))
            {
                try
                {
                    hr = JsonConvert.DeserializeObject<HRInterface>(optionSet.ConfigJson);
                    hr.OptionSetName = optionSet.OptionSetName;
                    hr.TaskManager.SubTaskType = optionSet.SubTaskNameId;
                }
                catch (Exception)
                {
                    if (optionsetId >= 0)
                    {
                        throw;
                    }
                    else
                    {
                        hr = new HRInterface();
                    }

                    // else do nothing as we are just trying to populate the object from saved config. if it fails deserialization, means the saved config is not valid as of now
                }
            }
            else if (optionSet != null)
            {
                hr.TaskManager.SubTaskType = optionSet.SubTaskNameId;
            }
            else
            {
                hr.TaskManager.SubTaskType = subTaskType;
            }

            if (subTaskType.ToUpper() == TMConstants.SubTaskImport)
            {
                BindImportData(hr, userLogin, optionsetId, optionSet, configName);
            }
            else
            {
                BindExtractData(hr, userLogin, optionsetId, optionSet, configName);
            }

            return hr;
        }

        /// <summary>
        /// Saves HRInterface Job.
        /// </summary>
        /// <param name="scheduleId">ScheduleId.</param>
        /// <param name="hr">HRInterface model.</param>
        /// <param name="userLogin">user login.</param>
        /// <param name="configKeys">config keys.</param>
        /// <returns>return true or false.</returns>
        public bool SaveHr(int scheduleId, HRInterface hr, UserLogin userLogin, IConfiguration configKeys)
        {
            if (scheduleId != hr.TaskManager.ScheduleId)
            {
                throw new RMAppException(Globalization.GetString("TaskUpdate.InvalidScheduleId.Error", userLogin.ClientId));
            }

            hr.TaskManager.SystemModuleName = TMConstants.HRConst.ToUpper();
            ImportExtractHelper importExtract = new ImportExtractHelper(userLogin);
            hr.TaskManager.SubTaskId = importExtract.GetSubTaskId(hr.TaskManager.TaskType, hr.TaskManager.SubTaskType, out string subTaskName);
            hr.TaskManager.SubTaskLabel = subTaskName;
            hr.TaskManager.SubTaskName = subTaskName;
            ImportExtractOptions objTMModel = new ImportExtractOptions
            {
                TaskManagerXml = new MessageTemplateHelper().MessageTemplateForTaskManager(hr.TaskManager, userLogin),
                OptionSetJson = importExtract.PrepareOptionSetConfigJson(hr),
                OptionSetName = hr.OptionSetName,
                OptionSetId = hr.TaskManager.OptionSetId,
                TaskTypeId = hr.TaskManager.TaskType,
                SubTaskTypeId = hr.TaskManager.SubTaskId,
                SubTaskNameId = hr.TaskManager.SubTaskType,
                ModuleName = TMConstants.HRConst.ToUpper(),
                ConfigName = TMConstants.HRConst.ToUpper(),
            };

            if (hr.TaskManager.SubTaskType.ToUpper() == TMConstants.SubTaskImport)
            {
                objTMModel.ImportToolsOptionset = HRImportOptionSet(hr, userLogin);
                objTMModel.ProcessDynamicSupplementals = true;
                hr.ImportTypeModulesList = GetModuleDetails(objTMModel, userLogin);
                objTMModel.DynamicSuppModuleId = Convert.ToInt32(hr.ImportTypeModulesList.Find(x => x.Label.Equals(hr.ImportTypeA)).Value);

                if (hr.ImportTypeA.ToLower().Equals("employee"))
                {
                    importExtract.ValidateDynamicSupplementals(hr.EmployeeImportDynamicSupplementals, userLogin);
                    SetSupplementalProp(hr.EmployeeImportDynamicSupplementals, hr.ImportTypeA);
                    objTMModel.DynamicSupplementals = hr.EmployeeImportDynamicSupplementals;
                }
                else
                {
                    importExtract.ValidateDynamicSupplementals(hr.PaymentImportDynamicSupplementals, userLogin);
                    SetSupplementalProp(hr.PaymentImportDynamicSupplementals, hr.ImportTypeA);
                    objTMModel.DynamicSupplementals = hr.PaymentImportDynamicSupplementals;
                }
            }
            else if (hr.TaskManager.SubTaskType.ToUpper() == TMConstants.SubTaskExtract)
            {
                // if export type is payment or vendor id validation.
                DASupplementals extractDynamicSupp = new DASupplementals();

                // if export type is payment or vendor id validation.
                if (hr.ExportType == 1)
                {
                    extractDynamicSupp = hr.PaymentExtractDynamicSupplementals;
                    objTMModel.ProcessDynamicSupplementals = true;
                    importExtract.ValidateDynamicSupplementals(hr.PaymentExtractDynamicSupplementals, userLogin);
                    ValidatePaymentExtractDynamicSupplementals(hr.PaymentExtractDynamicSupplementals, userLogin);
                }
                else if (hr.ExportType == 3)
                {
                    extractDynamicSupp = hr.VendorIdValidationDynamicSupplementals;
                    objTMModel.ProcessDynamicSupplementals = true;

                    // vendor id validation dynamic supplementals
                    importExtract.ValidateDynamicSupplementals(hr.VendorIdValidationDynamicSupplementals, userLogin);
                }
                else
                {
                    objTMModel.ProcessDynamicSupplementals = false;
                }

                string whereClause = string.Format("TASK_TYPE_ID={0} AND SUB_TASK_ID={1} AND MODULE_ID={2}", objTMModel.TaskTypeId, objTMModel.SubTaskTypeId, hr.ExportType);

                objTMModel.SubModule = Convert.ToString(importExtract.CheckIfEntryExists("DA_TASK_SUBTASK_MODULE_MAP", "MODULE_NAME", userLogin.ConnectionStrings.TaskManagerDataSource, whereClause)).ToUpper();
                objTMModel.DynamicSupplementals = extractDynamicSupp;
                objTMModel.DynamicSuppModuleId = hr.ExportType;
                objTMModel.ExtractToolOptionSetCollection = this.HrInterfaceExtractOptionSet(hr, userLogin);
            }

            importExtract.ProcessRequest(objTMModel, hr.TaskManager.CronExpression, hr.TaskManager.CronType, configKeys);
            return false;
        }

        /// <summary>
        /// Sets the Supplementals Property.
        /// </summary>
        /// <param name="daSupplementals">daSupplementals.</param>
        /// <param name="importType">importType.</param>
        private static void SetSupplementalProp(DASupplementals daSupplementals, string importType)
        {
            daSupplementals.SupplementalsInfo.ForEach(suppInfo =>
            {
                var userSuppFields = suppInfo.SuppMapping.Where(x => x.MapFlag && x.DynamicSupplemental);
                List<ImportTools.Models.MappingConfigField> userMappedSuppFields = userSuppFields.ToList();

                if (userMappedSuppFields.Count > 0)
                {
                    userMappedSuppFields.ForEach(z =>
                    {
                        DASupplementalFields suppViewFields = suppInfo.SuppViewFields.Find(x => x.FieldTypeString == "SUPPTYPENUMBER" && x.FieldName == z.Fieldlink);

                        if (suppViewFields != null)
                        {
                            if (importType.ToLower() == "employee")
                            {
                                z.SuppTypeMaxLength = 10;
                            }
                            else
                            {
                                z.ByPassValidation = true;
                            }
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Validate Dynamic Supplementals.
        /// </summary>
        /// <param name="dynamicSupplementals">dynamicSupplementals.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <exception cref="RMAppException">Exception.</exception>
        private static void ValidatePaymentExtractDynamicSupplementals(DASupplementals dynamicSupplementals, UserLogin userLogin)
        {
            LocalCache objCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            DASupplementalInfo paymentSupplementals = dynamicSupplementals.SupplementalsInfo.Find(x => x.SuppCatId == 1);
            if (paymentSupplementals != null)
            {
                var specialHandlingMappedSuppFields = paymentSupplementals.SuppMapping.Where(x => x.MapFlag && x.DynamicSupplemental && (x.SourceFieldName.ToLower() == "separate checks" || x.SourceFieldName.ToLower() == "payment terms"));
                if (specialHandlingMappedSuppFields.Any())
                {
                    int yes_no_table_id = objCache.GetTableId("YES_NO");
                    var suppFieldWithYesNoCodeFileQuery = paymentSupplementals.SuppViewFields.Where(x => x.CodeTableId == yes_no_table_id);
                    List<string> suppFieldWithYesNoCodeFile = new List<string>();
                    if (suppFieldWithYesNoCodeFileQuery.Any())
                    {
                        suppFieldWithYesNoCodeFile = suppFieldWithYesNoCodeFileQuery.Select(x => x.FieldName).ToList();
                    }

                    ValidationErrorLoggingForSupplementals(suppFieldWithYesNoCodeFile, specialHandlingMappedSuppFields, yes_no_table_id, userLogin);
                }
                ValidateSpecialHandlingFieldForPaymentSupp(dynamicSupplementals, userLogin);
            }
        }
        private static void ValidateSpecialHandlingFieldForPaymentSupp(DASupplementals dynamicSupplementals, UserLogin userLogin)
        {
            LocalCache objCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            DASupplementalInfo paymentSupplementals = dynamicSupplementals.SupplementalsInfo.Find(x => x.SuppCatId == 1);
            if (paymentSupplementals != null)
            {
                var specialHandlingMappedSuppField = paymentSupplementals.SuppMapping.Find(x => x.MapFlag && x.DynamicSupplemental && x.SourceFieldName.ToLower() == "special handling");
                if (specialHandlingMappedSuppField != null)
                {
                    var suppFieldWithCodeFileQuery = paymentSupplementals.SuppViewFields.Where(x => x.CodeTableId > 0);
                    List<string> suppFieldWithCodeFile = new List<string>();
                    if (suppFieldWithCodeFileQuery.Any())
                    {
                        suppFieldWithCodeFile = suppFieldWithCodeFileQuery.Select(x => x.FieldName).ToList();
                    }
                    ValidationErrorLoggingForSpeacialHandlingSuppField(suppFieldWithCodeFile, specialHandlingMappedSuppField, userLogin);
                }
            }
        }
        private static void ValidationErrorLoggingForSpeacialHandlingSuppField(List<string> suppFieldWithCodeFile, ImportTools.Models.MappingConfigField specialHandlingMappedSuppField, UserLogin userLogin)
        {
            string validationMessage = string.Empty;
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            if (specialHandlingMappedSuppField != null)
            {
                string whereClause = string.Format("UPPER(SUPP_TABLE_NAME) = '{0}' AND UPPER(SYS_FIELD_NAME) = '{1}'", specialHandlingMappedSuppField.SuppTableName, specialHandlingMappedSuppField.Fieldlink);
                int codeTableId = Convert.ToInt32(helper.CheckIfEntryExists("SUPP_DICTIONARY", "CODE_FILE_ID", userLogin.objRiskmasterDatabase.ConnectionString, whereClause));
                if (codeTableId <= 0)
                {
                    if (suppFieldWithCodeFile != null && suppFieldWithCodeFile.Count >= 1)
                    {
                        string validCodeFields = string.Join(",", suppFieldWithCodeFile);
                        GetInValidCodeFieldsMessage(userLogin, specialHandlingMappedSuppField.SourceFieldName, validCodeFields);
                    }
                    else
                    {
                        GetNoCodeFieldsAvailableMessage(userLogin, specialHandlingMappedSuppField.SourceFieldName);
                    }
                }
            }
        }
        private static void GetInValidCodeFieldsMessage(UserLogin userLogin, string sourceFieldName, string validCodeFields)
        {
            if (Globalization.GetString("InValidYesNoFields", userLogin.ClientId).Contains("BlankKey"))
            {
                throw new RMAppException(Globalization.GetString("InValidYesNoFields", userLogin.ClientId));
            }
            else
            {
                string validationMessage = string.Format(Globalization.GetString("InValidYesNoFields", userLogin.ClientId), sourceFieldName, validCodeFields);
                throw new RMAppException(validationMessage);
            }
        }
        private static void GetNoCodeFieldsAvailableMessage(UserLogin userLogin, string sourceFieldName)
        {
            if (Globalization.GetString("NoCodeFieldsAvailable", userLogin.ClientId).Contains("BlankKey"))
            {
                throw new RMAppException(Globalization.GetString("NoCodeFieldsAvailable", userLogin.ClientId));
            }
            else
            {
                string validationMessage = string.Format(Globalization.GetString("NoCodeFieldsAvailable", userLogin.ClientId), sourceFieldName);
                throw new RMAppException(validationMessage);
            }
        }

        /// <summary>
        /// Validation Error logging for Supplementals.
        /// </summary>
        /// <param name="suppFieldWithYesNoCodeFile">suppFieldWithYesNoCodeFile.</param>
        /// <param name="specialHandlingMappedSuppFields">specialHandlingMappedSuppFields.</param>
        /// <param name="yes_no_table_id">yes_no_table_id.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <exception cref="RMAppException">Exception.</exception>
        private static void ValidationErrorLoggingForSupplementals(List<string> suppFieldWithYesNoCodeFile, IEnumerable<ImportTools.Models.MappingConfigField> specialHandlingMappedSuppFields, int yes_no_table_id, UserLogin userLogin)
        {
            string validationMessage = string.Empty;
            string inValidFields = string.Empty;
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            specialHandlingMappedSuppFields.ForEach(field =>
            {
                string whereClause = string.Format("UPPER(SUPP_TABLE_NAME) = '{0}' AND UPPER(SYS_FIELD_NAME) = '{1}'", field.SuppTableName, field.Fieldlink);
                int codeTableId = Convert.ToInt32(helper.CheckIfEntryExists("SUPP_DICTIONARY", "CODE_FILE_ID", userLogin.objRiskmasterDatabase.ConnectionString, whereClause));
                
                inValidFields = GetInvalidField(codeTableId, yes_no_table_id, field, inValidFields);
                
            });
            if (suppFieldWithYesNoCodeFile != null && suppFieldWithYesNoCodeFile.Count > 1)
            {
                if (!string.IsNullOrEmpty(inValidFields))
                {
                    string validYesNoFields = string.Join(",", suppFieldWithYesNoCodeFile);

                    if (Globalization.GetString("InValidYesNoFields", userLogin.ClientId).Contains("BlankKey"))
                    {
                        throw new RMAppException(Globalization.GetString("InValidYesNoFields", userLogin.ClientId));
                    }
                    else
                    {
                        validationMessage = string.Format(Globalization.GetString("InValidYesNoFields", userLogin.ClientId), inValidFields, validYesNoFields);
                        throw new RMAppException(validationMessage);
                    }
                }
            }
            else if (!string.IsNullOrEmpty(inValidFields))
            {
                if (Globalization.GetString("NoYesNoFieldsAvailable", userLogin.ClientId).Contains("BlankKey"))
                {
                    throw new RMAppException(Globalization.GetString("NoYesNoFieldsAvailable", userLogin.ClientId));
                }
                else
                {
                    validationMessage = string.Format(Globalization.GetString("NoYesNoFieldsAvailable", userLogin.ClientId), inValidFields);
                    throw new RMAppException(validationMessage);
                }
                
            }
        }

        /// <summary>
        /// Get Invalid Field.
        /// </summary>
        /// <param name="codeTableId">codeTableId.</param>
        /// <param name="yes_no_table_id">yes_no_table_id.</param>
        /// <param name="field">field.</param>
        private static string GetInvalidField(int codeTableId, int yes_no_table_id, ImportTools.Models.MappingConfigField field, string inValidFields)
        {
            if (codeTableId != yes_no_table_id)
            {
                inValidFields = string.IsNullOrEmpty(inValidFields) ? field.SourceFieldName : inValidFields + " and " + field.SourceFieldName;
            }
            return inValidFields;
        }

        /// <summary>
        /// Get Bind Extract Data.
        /// </summary>
        /// <param name="objHR">HR interface object.</param>
        /// <param name="userlogin">userlogin.</param>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="optionSet">optionSet.</param>
        /// <param name="configName">configName.</param>
        private static void BindExtractData(HRInterface objHR, UserLogin userlogin, int optionsetId, ImportExtractOptions optionSet, string configName)
        {
            objHR.ExportTypeList = GetModuleDetails(optionSet, userlogin);

            if (optionsetId >= 0)
            {
                BindDynamicSupplementals(objHR, userlogin, optionsetId, optionSet, configName);
            }

            BindEntityRole(objHR, userlogin);
        }

        /// <summary>
        /// Get Bind entity role.
        /// </summary>
        /// <param name="objHR">objHR.</param>
        /// <param name="userlogin">userlogin.</param>
        private static void BindEntityRole(HRInterface objHR, UserLogin userlogin)
        {
            SysSettings sysSettingsGlobal = new SysSettings(userlogin.objRiskmasterDatabase.ConnectionString, userlogin.ClientId, userlogin.Configuration, userlogin.ConnectionStrings);

            objHR.IsEntityRole = sysSettingsGlobal.UseEntityRole;
        }

        /// <summary>
        /// Bind supplmentals for HR Interface.
        /// </summary>
        /// <param name="objHR">HR interface object.</param>
        /// <param name="userlogin">User login object.</param>
        /// <param name="optionsetId">optionset id.</param>
        /// <param name="optionSet">optionset.</param>
        /// <param name="configName">config name.</param>
        private static void BindDynamicSupplementals(HRInterface objHR, UserLogin userlogin, int optionsetId, ImportExtractOptions optionSet, string configName)
        {
            if (optionSet != null)
            {
                ImportExtractHelper helper = new ImportExtractHelper(userlogin);
                DASupplementalsInfoRequest suppReq = new DASupplementalsInfoRequest();
                suppReq.ConfigId = optionSet.ConfigId;
                suppReq.TaskTypeId = optionSet.TaskTypeId;
                suppReq.SubTaskId = optionSet.SubTaskTypeId;
                suppReq.UserLogin = userlogin;

                if (optionsetId >= 0)
                {
                    suppReq.OptionsetId = 0;
                    suppReq.ConfigId = helper.GetConfigId(suppReq.TaskTypeId, suppReq.SubTaskId, userlogin, configName);
                }
                else
                {
                    suppReq.OptionsetId = optionsetId;
                }

                if (objHR.TaskManager.SubTaskType.ToUpper() == TMConstants.SubTaskExtract)
                {
                    BindExtractSupplementals(objHR, suppReq, helper);
                }
                else
                {
                    BindImportSupplementals(objHR, suppReq, helper);
                }
            }
        }

        private static void BindExtractSupplementals(HRInterface objHR, DASupplementalsInfoRequest suppReq, ImportExtractHelper helper)
        {
            objHR.ExportTypeList.ForEach(exportType =>
            {
                suppReq.ImportExportType = ImportExport.EXPORT;
                suppReq.TaskTypeText = TMConstants.HRConst.Trim().ToUpper() + "-" + exportType.Label.ToUpper();
                suppReq.ModuleId = Convert.ToInt32(exportType.Value);
                if (suppReq.ModuleId == 1)
                {
                    objHR.PaymentExtractDynamicSupplementals = helper.GetSupplementalInfo(suppReq);
                    if (objHR.PaymentExtractDynamicSupplementals == null)
                    {
                        objHR.PaymentExtractDynamicSupplementals = new DASupplementals();
                    }
                }
                else if (suppReq.ModuleId == 3)
                {
                    objHR.VendorIdValidationDynamicSupplementals = helper.GetSupplementalInfo(suppReq);
                    if (objHR.VendorIdValidationDynamicSupplementals == null)
                    {
                        objHR.VendorIdValidationDynamicSupplementals = new DASupplementals();
                    }
                }
            });
        }

        private static string HRImportOptionSet(HRInterface hr, UserLogin userLogin)
        {
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            string optionSet = helper.PrepareImportOptionSetConfigJson(hr);
            return optionSet;
        }

        private static void BindImportData(HRInterface objRequest, UserLogin userLogin, int optionsetId, ImportExtractOptions optionSet, string configName)
        {
            List<string> importTypeSCodes = new List<string>();
            List<string> tasktypeSCodes = new List<string>();
            List<string> workDaysPerWeek = new List<string>();
            List<string> empMatchCriteria = new List<string>();
            List<string> supMatchCriteria = new List<string>();

            empMatchCriteria.Add("EmpNumber");
            empMatchCriteria.Add("EmpSSN");
            empMatchCriteria.Add("EmpNumberIfNotThenSSN");
            empMatchCriteria.Add("EmpNumberAndLastName");
            supMatchCriteria.Add("FirstAndLastName");
            supMatchCriteria.Add("FirstAndLastNameSSN");
            supMatchCriteria.Add("FirstAndLastNameEmpNum");
            supMatchCriteria.Add("FirstLastNameEmpNumSSN");

            tasktypeSCodes.Add("HR_INTERFACE");
            importTypeSCodes.Add("EMPLOYEE");
            importTypeSCodes.Add("Payment");

            workDaysPerWeek.Add("5");
            workDaysPerWeek.Add("6");
            workDaysPerWeek.Add("7");
            ImportExtractHelper objHelper = new ImportExtractHelper(userLogin);
            LocalCache objCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            objRequest.ImportTaskTypeList = objHelper.GetCodeListData("IMPORT_TASK_TYPE", userLogin.objRiskmasterDatabase.ConnectionString, tasktypeSCodes);
            objRequest.ImportTypeList = objHelper.GetCodeListData("IMPORT_TYPE", userLogin.objRiskmasterDatabase.ConnectionString, importTypeSCodes);
            objRequest.ImportTaskType = "HR_INTERFACE";

            objRequest.WorkDaysPerWeekList = objHelper.GetCodeListData("HRINTERFACE_DFLT_WRKDY_PRWK", userLogin.objRiskmasterDatabase.ConnectionString, workDaysPerWeek);
            objRequest.EmployeeMatchCriteriaList = objHelper.GetCodeListData("HRINTERFACE_EMP_CRITERIA", userLogin.objRiskmasterDatabase.ConnectionString, empMatchCriteria);
            objRequest.SupervisorMatchCriteriaList = objHelper.GetCodeListData("HRINTERFACE_SPRVSR_CRITERIA", userLogin.objRiskmasterDatabase.ConnectionString, supMatchCriteria);

            if (objRequest.ModeTypeA.Id == 0)
            {
                string shortCode = string.Empty;
                string codeDesc = string.Empty;
                objRequest.ModeTypeA.Id = objCache.GetShortCodeId("BOTH", "MODE_TYPE");
                objCache.GetCodeInfo(objRequest.ModeTypeA.Id, ref shortCode, ref codeDesc);
                objRequest.ModeTypeA.ShortCode = shortCode;
                objRequest.ModeTypeA.Desc = codeDesc;
            }

            // Same as Mode Type these should not be empty.
            objRequest.WorkDaysPerWeek = string.IsNullOrEmpty(objRequest.WorkDaysPerWeek) ? "5" : objRequest.WorkDaysPerWeek;
            objRequest.EmployeeMatchCriteria = string.IsNullOrEmpty(objRequest.EmployeeMatchCriteria) ? "EmpNumber" : objRequest.EmployeeMatchCriteria;
            objRequest.SupervisorMatchCriteria = string.IsNullOrEmpty(objRequest.SupervisorMatchCriteria) ? "FirstAndLastName" : objRequest.SupervisorMatchCriteria;
            objRequest.ImportTypeModulesList = GetModuleDetails(optionSet, userLogin);
            if (optionsetId >= 0)
            {
                BindDynamicSupplementals(objRequest, userLogin, optionsetId, optionSet, configName);
            }
        }

        private static List<SubTaskType> GetModuleDetails(ImportExtractOptions optionSet, UserLogin userLogin)
        {
            Dictionary<string, int> dictParams = new Dictionary<string, int>
                {
                    { "TASK_TYPE_ID", optionSet.TaskTypeId },
                };

            StringBuilder sSQL = new StringBuilder();
            sSQL.Append(" SELECT MODULE_ID,MODULE_NAME FROM DA_TASK_SUBTASK_MODULE_MAP WHERE TASK_TYPE_ID = ~TASK_TYPE_ID~ ");
            if (optionSet.SubTaskTypeId != 0)
            {
                sSQL.Append(" AND SUB_TASK_ID = ~SUB_TASK_ID~ ");
                dictParams.Add("SUB_TASK_ID", optionSet.SubTaskTypeId);
            }

            List<SubTaskType> subTaskTypes = new List<SubTaskType>();
            using DbReader objReader = DbFactory.ExecuteReader(userLogin.ConnectionStrings.TaskManagerDataSource, sSQL.ToString(), dictParams);
            while (objReader.Read())
            {
                string moduleName = objReader.GetString("MODULE_NAME");
                string moduleId = objReader.GetInt32("MODULE_ID").ToString();
                subTaskTypes.Add(new SubTaskType() { Label = moduleName, Value = moduleId });
            }

            return subTaskTypes;
        }

        private static void BindImportSupplementals(HRInterface hr, DASupplementalsInfoRequest suppReq, ImportExtractHelper helper)
        {
            hr.ImportTypeModulesList.ForEach(importType =>
            {
                suppReq.ImportExportType = ImportExport.IMPORT;
                suppReq.TaskTypeText = TMConstants.HRConst.ToUpper().Trim();
                suppReq.ImportType = importType.Label;
                suppReq.ModuleId = Convert.ToInt32(importType.Value);

                if (suppReq.ModuleId.Equals(4))
                {
                    suppReq.FileFormat = "TEXT";
                    hr.EmployeeImportDynamicSupplementals = helper.GetSupplementalInfo(suppReq);
                    hr.EmployeeImportDynamicSupplementals ??= new DASupplementals();
                }
                else
                {
                    suppReq.FileFormat = "CHARACTERS_FILE_FORMAT_79";
                    hr.PaymentImportDynamicSupplementals = helper.GetSupplementalInfo(suppReq);
                    hr.PaymentImportDynamicSupplementals ??= new DASupplementals();
                }
            });
        }

        private static void SetOptionSetForPaymentOrVendorIdExtract(ExtractOptionSetCollection extractToolOptionSetCollection, UserLogin objUser, HRInterface objHr)
        {
            LocalCache objCache = new LocalCache(objUser.objRiskmasterDatabase.ConnectionString, objUser.ClientId, objUser.Configuration, objUser.ConnectionStrings);
            ExtractOptionset objExtractToolsOption = new ExtractOptionset();
            objExtractToolsOption.optionSetExtractRecordsDetails = new List<OptionSetExtractRecordsDetails>();
            OptionSetExtractRecordsDetails extractRecord = new OptionSetExtractRecordsDetails();
            extractRecord.ExtractIdentifier = "Default";
            FilterCriteria filterCriteria = new FilterCriteria();
            ImportExtractHelper objHelper = new ImportExtractHelper(objUser);
            Dictionary<string, object> dictParams;
            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|PAYMENT_FLAG", "=", "Payment Search->Funds->Funds->Payment Flag", TMConstants.BooleanFieldType, "true", string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));
            List<SearchInputValues> svalues = new List<SearchInputValues>();
            svalues.Add(new SearchInputValues() { Value = "0" });
            svalues.Add(new SearchInputValues() { Value = "null" });
            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|PS_EXTRACTED", "=", "Funds/Funds/PS_EXtracted", TMConstants.NumericFieldType, string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null, svalues));
            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|VOID_FLAG", "<>", "Payment Search->Funds->Funds->Void Flag", TMConstants.BooleanFieldType, "true", string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));
            List<Codes> lstcodes = new List<Codes>();
            objHelper.SetCodelist("R", "CHECK_STATUS", objCache, lstcodes);
            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|STATUS_CODE", "=", "Payment Search->Funds->Funds->Check Status", TMConstants.CodeFieldType, string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "CHECK_STATUS", lstcodes));
            AddDynamicSuppFieldsToExtractOptionSet(objHr, filterCriteria, objHelper, objUser);
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("TestExport", objHr.TestExport));
            extractRecord.FilterCriteria.Add(filterCriteria);
            objExtractToolsOption.optionSetExtractRecordsDetails.Add(extractRecord);
            extractToolOptionSetCollection.OptionSetArray.Add(objExtractToolsOption);
        }

        private static void AddDynamicSuppFieldsToExtractOptionSet(HRInterface objHr, FilterCriteria filterCriteria, ImportExtractHelper objHelper, UserLogin userLogin)
        {
            if (objHr.ExportType == 1 && objHr.PaymentExtractDynamicSupplementals != null)
            {
                AddDynamicSuppFieldAsDisplayField(objHr, objHr.PaymentExtractDynamicSupplementals, filterCriteria, objHelper, userLogin);
            }
            else if (objHr.ExportType == 3 && objHr.VendorIdValidationDynamicSupplementals != null)
            {
                AddDynamicSuppFieldAsDisplayField(objHr, objHr.VendorIdValidationDynamicSupplementals, filterCriteria, objHelper, userLogin);
            }
        }

        private static void AddDynamicSuppFieldAsDisplayField(HRInterface objHr, DASupplementals dynamicSupplementals, FilterCriteria filterCriteria, ImportExtractHelper objHelper, UserLogin userLogin)
        {
            dynamicSupplementals.SupplementalsInfo.ForEach(suppInfo =>
            {
                var mappedFieldsQuery = suppInfo.SuppMapping.Where(x => x.MapFlag && x.DynamicSupplemental && !string.IsNullOrEmpty(x.Fieldlink));
                if (mappedFieldsQuery.Any())
                {
                    List<ImportTools.Models.MappingConfigField> mappedSuppFields = mappedFieldsQuery.ToList();
                    if (mappedSuppFields.Any())
                    {
                        mappedSuppFields.ForEach(suppField =>
                        {
                            string fieldLink = "FUNDS" + "|" + suppField.SuppTableName + "|" + suppField.Fieldlink;
                            filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField(fieldLink, true, suppField.SourceFieldName, true, true, suppField.SourceFieldName, true));
                            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings(suppField.SourceFieldName, suppField.Fieldlink));
                        });
                    }

                    if (objHr.IsEntityRole && (suppInfo.SuppCatId == 6 || suppInfo.SuppCatId == 7 || suppInfo.SuppCatId == 8))
                    {
                        LocalCache objCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
                        filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("VendorIdSuppTableForEntityRoleOn", objCache.GetTableId(suppInfo.SuppCategoryTableName)));
                    }
                }
                SetDisplayFieldForSpecialHandling(suppInfo, filterCriteria, objHelper);
            });
        }
        private static void SetDisplayFieldForSpecialHandling(DASupplementalInfo suppInfo, FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            if (suppInfo.SuppCatId == 1)
            {
                var speacialHandlingField = suppInfo.SuppMapping.Find(x => !x.MapFlag && x.DynamicSupplemental && (x.SourceFieldName.ToLower() == "special handling" || x.SourceFieldName.ToLower() == "separate checks"));
                if (speacialHandlingField != null)
                {
                    filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField(string.Empty, false, "Special Handling", false, true, speacialHandlingField.SourceFieldName, true));
                }
                var separateChecksField = suppInfo.SuppMapping.Find(x => !x.MapFlag && x.DynamicSupplemental && x.SourceFieldName.ToLower() == "separate checks");
                if (separateChecksField != null)
                {
                    filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField(string.Empty, false, "Separate Checks", false, true, separateChecksField.SourceFieldName, true));
                // if separate checks is not mapped, check memo is also not extracted.
                    filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("FUNDS|FUNDS|CHECK_MEMO", false, "Payment->Check Memo", true, true, string.Empty, false));
                }
            }
        }

        private ExtractOptionSetCollection HrInterfaceExtractOptionSet(HRInterface hr,  UserLogin objUser)
        {
            ExtractOptionSetCollection extractToolOptionSetCollection = new ExtractOptionSetCollection();
            SysSettings sysSettingsGlobal = new SysSettings(objUser.objRiskmasterDatabase.ConnectionString, objUser.ClientId, objUser.Configuration, objUser.ConnectionStrings);

            // Payment Extract
            if (hr.ExportType == 1 || hr.ExportType == 3)
            {
                SetOptionSetForPaymentOrVendorIdExtract(extractToolOptionSetCollection, objUser, hr);
            }
            if (hr.ExportType == 2)
            {
                this.SetOptionSetForPayee(extractToolOptionSetCollection, objUser, hr);
            }

            return extractToolOptionSetCollection;
        }

        private void SetOptionSetForPayee(ExtractOptionSetCollection extractToolOptionSetCollection, UserLogin objUser, HRInterface hr)
        {
            ExtractOptionset objExtractToolsOption = new ExtractOptionset();
            objExtractToolsOption.optionSetExtractRecordsDetails = new List<OptionSetExtractRecordsDetails>();
            OptionSetExtractRecordsDetails extractRecord = new OptionSetExtractRecordsDetails();
            extractRecord.ExtractIdentifier = "Default";
            FilterCriteria filterCriteria = new FilterCriteria();
            ImportExtractHelper objHelper = new ImportExtractHelper(objUser);
            Dictionary<string, object> dictParams;
            dictParams = objHelper.SetOptionsetFieldParam("ENTITY|ENTITY|IS_VALID_PAYEE", "=", "People/Entity Search->Entity/People Info->Is Valid Payee?", TMConstants.BooleanFieldType, "true", string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("TestExport", hr.TestExport));
            extractRecord.FilterCriteria.Add(filterCriteria);
            objExtractToolsOption.optionSetExtractRecordsDetails.Add(extractRecord);
            extractToolOptionSetCollection.OptionSetArray.Add(objExtractToolsOption);
        }
    }
}