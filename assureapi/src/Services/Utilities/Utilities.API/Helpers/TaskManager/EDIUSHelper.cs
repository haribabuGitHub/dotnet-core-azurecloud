// <copyright file="EDIUSHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Claims.Cache;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.ExtractTool.Models;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// EdiUSHelper.
    /// </summary>
    public class EdiUSHelper : IEdiUS
    {
        /// <summary>
        /// Get ediUS Data.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subTaskType.</param>
        /// <param name="configName">configName.</param>
        /// <returns>object of ediUS class.</returns>
        public EdiUS GetEdiUSData(int optionsetId, UserLogin userLogin, string subTaskType, string configName)
        {
            EdiUS ediUS = new EdiUS();
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            ImportExtractOptions optionSet = helper.GetOptionsetConfigJson(optionsetId, TMConstants.EdiUSConst, subTaskType, userLogin.DatabaseId, configName);
            if (optionSet != null && !string.IsNullOrEmpty(optionSet.ConfigJson))
            {
                try
                {
                    ediUS = JsonConvert.DeserializeObject<EdiUS>(optionSet.ConfigJson);
                    ediUS.OptionSetName = optionSet.OptionSetName;
                    ediUS.TaskManager.SubTaskType = optionSet.SubTaskNameId;
                }
                catch (Exception)
                {
                    if (optionsetId >= 0)
                    {
                        throw;
                    }
                    else
                    {
                        ediUS = new EdiUS();
                    }

                    // else do nothing as we are just trying to populate the object from saved config. if it fails deserialization, means the saved config is not valid as of now
                }
            }

            if (subTaskType.ToUpper() == TMConstants.SubTaskExtract)
            {
                BindExportData(ediUS, userLogin);
            }

            return ediUS;
        }

        /// <summary>
        /// Saves ediUS Job.
        /// </summary>
        /// <param name="scheduleId">ScheduleId.</param>
        /// <param name="EdiUS">EdiUS model.</param>
        /// <param name="userLogin">user login.</param>
        /// <param name="configKeys">config keys.</param>
        /// <returns>return true or false.</returns>
        public bool SaveEdiUS(int scheduleId, EdiUS EdiUS, UserLogin userLogin, IConfiguration configKeys)
        {
            if (scheduleId != EdiUS.TaskManager.ScheduleId)
            {
                throw new RMAppException(Globalization.GetString("TaskUpdate.InvalidScheduleId.Error", userLogin.ClientId));
            }

            EdiUS.TaskManager.SystemModuleName = TMConstants.EdiUSConst;
            ImportExtractHelper importExtract = new ImportExtractHelper(userLogin);
            EdiUS.TaskManager.SubTaskId = importExtract.GetSubTaskId(EdiUS.TaskManager.TaskType, EdiUS.TaskManager.SubTaskType, out string subTaskName);

            EdiUS.TaskManager.SubTaskLabel = subTaskName;
            EdiUS.TaskManager.SubTaskName = subTaskName;
            ImportExtractOptions objTMModel = new ImportExtractOptions
            {
                TaskManagerXml = new MessageTemplateHelper().MessageTemplateForTaskManager(EdiUS.TaskManager, userLogin),
                OptionSetJson = importExtract.PrepareOptionSetConfigJson(EdiUS),
                OptionSetName = EdiUS.OptionSetName,
                OptionSetId = EdiUS.TaskManager.OptionSetId,
                TaskTypeId = EdiUS.TaskManager.TaskType,
                SubTaskTypeId = EdiUS.TaskManager.SubTaskId,
                SubTaskNameId = EdiUS.TaskManager.SubTaskType,
                ModuleName = TMConstants.EdiUSConst,
                ConfigName = TMConstants.EdiUSConst,
            };

            if (EdiUS.TaskManager.SubTaskType.ToUpper() == TMConstants.SubTaskImport)
            {
                objTMModel.ImportToolsOptionset = EdiUSOptionSet(EdiUS, userLogin);
            }
            else
            {
                objTMModel.SubModule = EdiUS.ExportType.ShortCode.ToUpper();
                objTMModel.ExtractToolOptionSetCollection = EdiUSExtractOptionSet(EdiUS, userLogin);
            }

            importExtract.ProcessRequest(objTMModel, EdiUS.TaskManager.CronExpression, EdiUS.TaskManager.CronType, configKeys);
            return false;
        }

        private static void BindExportData(EdiUS ediUS, UserLogin userLogin)
        {
            List<string> exportCriteriaList = new List<string>();
            List<string> dateCriteriaList = new List<string>();

            exportCriteriaList.Add("defineCriteria");
            exportCriteriaList.Add("specifyClaims");

            dateCriteriaList.Add("None");
            dateCriteriaList.Add("claimDate");
            dateCriteriaList.Add("eventDate");
            dateCriteriaList.Add("dateReported");
            dateCriteriaList.Add("indemnityPaid");

            ImportExtractHelper objHelper = new ImportExtractHelper(userLogin);

            ediUS.ExportCriteriaList = objHelper.GetCodeListData("EDI_US_EXTRCT_CRITERIA_LIST", userLogin.objRiskmasterDatabase.ConnectionString, exportCriteriaList);
            ediUS.DateCriteriaList = objHelper.GetCodeListData("EDI_US_EXTRCT_DATE_CRITERIA", userLogin.objRiskmasterDatabase.ConnectionString, dateCriteriaList);
        }

        private static string EdiUSOptionSet(EdiUS ediUS, UserLogin userLogin)
        {
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            string optionSet = helper.PrepareImportOptionSetConfigJson(ediUS);
            return optionSet;
        }

        private static ExtractOptionSetCollection EdiUSExtractOptionSet(EdiUS ediUS, UserLogin objUser)
        {
            ExtractOptionSetCollection extractToolOptionSetCollection = new ExtractOptionSetCollection();
            SetOptionSet(ediUS, extractToolOptionSetCollection, objUser);
            return extractToolOptionSetCollection;
        }

        private static void SetOptionSet(EdiUS ediUS, ExtractOptionSetCollection extractToolOptionSetCollection, UserLogin userLogin)
        {
            ExtractOptionset optionSet = new ExtractOptionset();
            LocalCache objCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            optionSet.optionSetExtractRecordsDetails = new List<OptionSetExtractRecordsDetails>();
            OptionSetExtractRecordsDetails extractRecord = new OptionSetExtractRecordsDetails();
            ImportExtractHelper objHelper = new ImportExtractHelper(userLogin);
            FilterCriteria filterCriteria = new FilterCriteria();
            Dictionary<string, object> dictParams;

            if (ediUS.ExportCriteria == "specifyClaims")
            {
                dictParams = objHelper.SetOptionsetFieldParam("CLAIM|CLAIM|CLAIM_NUMBER", "=", "Claim Search->Claim->Claim Info->Claim Number", TMConstants.TextFieldType, ediUS.ClaimNumber, string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));
                extractRecord.FilterCriteria.Add(filterCriteria);
                extractRecord.ExtractIdentifier = TMConstants.EdiUSElement148;
                optionSet.optionSetExtractRecordsDetails.Add(extractRecord);
                extractRecord = new OptionSetExtractRecordsDetails();
                extractRecord.FilterCriteria.Add(filterCriteria);
                extractRecord.ExtractIdentifier = TMConstants.EdiUSElementR21;
                optionSet.optionSetExtractRecordsDetails.Add(extractRecord);
            }
            else
            {
                if (ediUS.ExportType.ShortCode.ToUpper().Contains("FROI_REL"))
                {
                    filterCriteria = new FilterCriteria();
                    extractRecord = CreateExtractDetailCriteriaForEdiUSExtract(ediUS, filterCriteria, objHelper, objCache, userLogin);
                    extractRecord.ExtractIdentifier = TMConstants.EdiUSElement148;
                    optionSet.optionSetExtractRecordsDetails.Add(extractRecord);
                    filterCriteria = new FilterCriteria();
                    extractRecord = CreateExtractDetailCriteriaForEdiUSExtract(ediUS, filterCriteria, objHelper, objCache, userLogin);
                    extractRecord.ExtractIdentifier = TMConstants.EdiUSElementR21;
                    optionSet.optionSetExtractRecordsDetails.Add(extractRecord);
                }
            }

            extractToolOptionSetCollection.OptionSetArray.Add(optionSet);
        }

        private static OptionSetExtractRecordsDetails CreateExtractDetailCriteriaForEdiUSExtract(EdiUS ediUS, FilterCriteria filterCriteria, ImportExtractHelper objHelper, LocalCache objCache, UserLogin userLogin)
        {
            OptionSetExtractRecordsDetails extractRecord = new OptionSetExtractRecordsDetails();
            List<Codes> lobCodes = new List<Codes>();

            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("FileName", ediUS.FileName));
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("TestExport", ediUS.TestExport));
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("TestProdIndicator", ediUS.TestExport ? "T" : "P"));
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("UseSupplementalField", ediUS.UseSupplementalField));

            lobCodes.Add(new Codes() { Id = 243 });

            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(objHelper.SetOptionsetFieldParam("CLAIM|CLAIM|LINE_OF_BUS_CODE", "=", "Claim Search->Claim->Claim Info->Line of Business", TMConstants.CodeFieldType, string.Empty, string.Empty), "LINE_OF_BUSINESS", lobCodes)); // Added the code id of WC claim by default for search since EdiUS only extract WC Claims.

            if (ediUS.UseSupplementalField)
            {
                SupplementalFilter(filterCriteria, ediUS, objHelper, objCache);
            }

            DateCriteriaFilter(filterCriteria, ediUS, objHelper, userLogin);
            AdvanceOptFilterCriteria(filterCriteria, ediUS, objHelper, objCache, userLogin);
            extractRecord.FilterCriteria.Add(filterCriteria);

            return extractRecord;
        }

        private static void SupplementalFilter(FilterCriteria filterCriteria, EdiUS ediUS, ImportExtractHelper objHelper, LocalCache objCache)
        {
            Dictionary<string, object> dictParams;
            List<Codes> suppFieldCriteria = new List<Codes>();
            objHelper.SetCodelist("R", "EDI_FILING_STATUS", objCache, suppFieldCriteria);
            if (ediUS.ExportType.ShortCode.ToUpper().Contains("FROI_REL_3"))
            {
                dictParams = objHelper.SetOptionsetFieldParam("CLAIM|CLAIM_SUPP|FROI_STATUS_R3", "=", "Claim Search->Claim(DI/GC/PC/VA/WC/HC/LC) Supplemental->Claim Supplemental->EDI IAIABC R3 SROI Filing Status", TMConstants.CodeFieldType, string.Empty, string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "EDI_FILING_STATUS", suppFieldCriteria));
            }
        }

        private static void DateCriteriaFilter(FilterCriteria filterCriteria, EdiUS ediUS, ImportExtractHelper objHelper, UserLogin userLogin)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            List<Codes> lstPayIndemTypeCodes = new List<Codes>();
            List<Codes> lstCheckStatus = new List<Codes>();
            LocalCache objCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);

            switch (ediUS.SelectedDateCriteria.ToLower())
            {
                case "eventdate":
                    dictParams = objHelper.SetOptionsetFieldParam("CLAIM|EVENT|DATE_OF_EVENT", "BETWEEN", "Claim Search->EVENT->Event Info->Event Date", TMConstants.DateFieldType, ediUS.FromDate, ediUS.ToDate);
                    filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));
                    break;
                case "claimdate":
                    dictParams = objHelper.SetOptionsetFieldParam("CLAIM|CLAIM|DATE_OF_CLAIM", "BETWEEN", "Claim Search->Claim->Claim Info->Claim Date", TMConstants.DateFieldType, ediUS.FromDate, ediUS.ToDate);
                    filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));
                    break;
                case "datereported":
                    dictParams = objHelper.SetOptionsetFieldParam("CLAIM|EVENT|DATE_REPORTED", "BETWEEN", "Claim Search->EVENT->Event Info->Date Reported", TMConstants.DateFieldType, ediUS.FromDate, ediUS.ToDate);
                    filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));
                    break;
                case "indemnitypaid":
                    string[] payIndemTypeCodes = new string[] { "010", "020", "021", "030", "040", "050", "051", "070", "080", "090", "210", "230", "240", "242", "250", "251", "270", "410", "500", "510", "520", "521", "524", "530", "540", "541", "550", "551", "570", "580", "590" };
                    for (int i = 0; i < payIndemTypeCodes.Length; i++)
                    {
                        objHelper.SetCodelist(payIndemTypeCodes[i], "CHECK_STATUS", objCache, lstPayIndemTypeCodes);
                    }

                    filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "CHECK_STATUS", lstPayIndemTypeCodes));

                    objHelper.SetCodelist("P", "CHECK_STATUS", objCache, lstCheckStatus);
                    dictParams = objHelper.SetOptionsetFieldParam("CLAIM|FUNDS|STATUS_CODE", "=", "Claim Search->Funds->Funds->Check Status", TMConstants.CodeFieldType, string.Empty, string.Empty);
                    filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "CHECK_STATUS", lstCheckStatus));

                    dictParams = objHelper.SetOptionsetFieldParam("CLAIM|FUNDS|STOP_PAY_FLAG", "=", "Claim Search->Funds->Funds->Stop Pay?", TMConstants.BooleanFieldType, "false", string.Empty);
                    filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));

                    dictParams = objHelper.SetOptionsetFieldParam("CLAIM|FUNDS|VOID_FLAG", "=", "Claim Search->Funds->Funds->Void?", TMConstants.BooleanFieldType, "false", string.Empty);
                    filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));

                    dictParams = objHelper.SetOptionsetFieldParam("CLAIM|FUNDS|TRANS_DATE", "BETWEEN", "Claim Search->Funds->Funds->Check Transaction Date", TMConstants.DateFieldType, ediUS.FromDate, ediUS.ToDate);
                    filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));
                    break;
                default:
                    // it means no date criteria is selected(None)
                    break;
            }
        }

        private static void AdvanceOptFilterCriteria(FilterCriteria filterCriteria, EdiUS ediUS, ImportExtractHelper objHelper, LocalCache objCache, UserLogin userLogin)
        {
            Dictionary<string, object> dictParams;

            if (ediUS.SelectedStatesList.Count > 0)
            {
                dictParams = objHelper.SetOptionsetFieldParam("CLAIM|CLAIM|FILING_STATE_ID", "=", "Claim Search->Claim->Claim Info->WC Jurisdiction", TMConstants.CodeFieldType, string.Empty, string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "STATES", ediUS.SelectedStatesList));
            }

            if (ediUS.SelectedClaimTypesList.Count > 0)
            {
                dictParams = objHelper.SetOptionsetFieldParam("CLAIM|CLAIM|CLAIM_TYPE_CODE", "=", "Claim Search->Claim->Claim Info->Claim Type", TMConstants.CodeFieldType, string.Empty, string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "CLAIM_TYPE", ediUS.SelectedClaimTypesList));
            }

            if (ediUS.SelectedOrgHierarchyList.Count > 0)
            {
                dictParams = objHelper.SetOptionsetFieldParam("CLAIM|EVENT|DEPT_EID", "=", "Claim Search->EVENT->Event Info->Department", TMConstants.CodeFieldType, string.Empty, string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, null, AddOrgHierarchyList(ediUS, objHelper, objCache, userLogin)));
            }
        }

        private static List<Codes> AddOrgHierarchyList(EdiUS ediUS, ImportExtractHelper objHelper, LocalCache objCache, UserLogin userLogin)
        {
            List<Codes> deptIds = new List<Codes>();
            StringBuilder orgChilren = new StringBuilder();
            Dictionary<int, int> dicDeptIDAndParentId = new Dictionary<int, int>();
            ediUS.SelectedOrgHierarchyList.ForEach(orgHier =>
            {
                int orgTableId = objCache.GetOrgTableId(orgHier.Id);
                if (string.IsNullOrEmpty(orgChilren.ToString()))
                {
                    orgChilren.Append(objHelper.GetOrgHierarchyDepartments(orgHier.Id, orgTableId, userLogin, ref dicDeptIDAndParentId));
                }
                else
                {
                    string departmentsIds = objHelper.GetOrgHierarchyDepartments(orgHier.Id, orgTableId, userLogin, ref dicDeptIDAndParentId);
                    if (!string.IsNullOrEmpty(departmentsIds))
                    {
                        orgChilren.Append("," + departmentsIds);
                    }
                }
            });

            string[] arr = orgChilren.ToString().Split(",");
            for (int i = 0; i < arr.Length; i++)
            {
                Codes codes = new Codes
                {
                    Id = Conversion.ConvertStrToInteger(arr[i]),
                };
                deptIds.Add(codes);
            }

            return deptIds;
        }
    }
}