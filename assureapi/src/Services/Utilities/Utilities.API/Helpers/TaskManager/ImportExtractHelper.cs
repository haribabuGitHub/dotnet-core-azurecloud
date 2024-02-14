// <copyright file="ImportExtractHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Reflection;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;
    using Amazon;
    using Amazon.S3;
    using Amazon.S3.Model;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.ExtractTool.Models;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
	 using ImportTools.Models;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Namotion.Reflection;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Quartz;
    using Renci.SshNet;
    using Utilities.Application.Models.TaskManager;
    using Codes = Claims.Models.Codes;

    /// <summary>
    /// Import-Extract Task Helper class.
    /// </summary>
    public class ImportExtractHelper
    {
        /// <summary>
        /// The user login.
        /// </summary>
        private readonly UserLogin objUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImportExtractHelper"/> class.
        /// </summary>
        /// <param name="objUserLogin">objUserLogin.</param>
        public ImportExtractHelper(UserLogin objUserLogin)
        {
            this.objUser = objUserLogin;
        }

        /// <summary>
        /// Saves the task for data exchange modules.
        /// </summary>
        /// <param name="tMModel">tMModel.</param>
        /// <param name="cronExpressionString">cronExpressionString.</param>
        /// <param name="cronType">cronType.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <returns>true or false.</returns>
        public bool ProcessRequest(ImportExtractOptions tMModel, string cronExpressionString, string cronType, IConfiguration configKeys)
        {
            string dateTime = Conversion.GetOverRideDate(this.objUser.ClientId, configKeys, this.objUser.ConnectionStrings).ToShortDateString() + " " + Conversion.GetOverRideDate(this.objUser.ClientId, configKeys, this.objUser.ConnectionStrings).ToShortTimeString();
            if (!string.IsNullOrEmpty(cronExpressionString) && !cronType.Equals("-1"))
            {
                try
                {
                    _ = new CronExpression(cronExpressionString).GetNextValidTimeAfter(Convert.ToDateTime(dateTime)).Value.LocalDateTime;
                }
                catch
                {
                    throw new RMAppException(Globalization.GetString("invalidCronExpression", this.objUser.ClientId));
                }
            }

            this.SaveOptionSetSettings(tMModel);

            if ((!string.IsNullOrEmpty(tMModel.SubTaskNameId) && (tMModel.SubTaskNameId.ToUpper() == TMConstants.SubTaskExtract)) || tMModel.ModuleName.ToString().ToUpper() == TMConstants.TenMISC.ToUpper() || tMModel.ModuleName.ToString().ToUpper() == TMConstants.IvansConst.ToUpper())
            {
                tMModel.OptionSetId = this.SaveTMOptionsetForExtract(tMModel);
            }
            else if ((!string.IsNullOrEmpty(tMModel.SubTaskNameId) && (tMModel.SubTaskNameId.ToUpper() == TMConstants.SubTaskImport)) || tMModel.ModuleName.ToString().ToUpper() == TMConstants.CustomImport.ToUpper() || (tMModel.ModuleName.ToString().ToUpper() == TMConstants.PUSConst) || tMModel.ModuleName.ToString().ToUpper() == TMConstants.HRConst.ToUpper())
            {
                tMModel.OptionSetId = this.SaveTMOptionsetForImport(tMModel);
            }

            this.SaveTaskmanagerXML(tMModel, configKeys);
            this.ProcessDeleteFile(tMModel, configKeys);

            return true;
        }

        /// <summary>
        /// ProcessDeleteFile.
        /// </summary>
        /// <param name="tMModel">tMModel.</param>
        /// <param name="configKeys">configKeys.</param>
        public void ProcessDeleteFile(ImportExtractOptions tMModel, IConfiguration configKeys)
        {
            if (!tMModel.ReadFileFromConfiguredPath && !string.IsNullOrEmpty(tMModel.UploadId) && !string.IsNullOrEmpty(this.objUser.AuthToken))
            {
                bool isSavedToConfiguredPath = this.UploadFileToConfiguredPath(tMModel, configKeys);
                if (isSavedToConfiguredPath)
                {
                    // Delete from temp path
                    this.DeleteFileFromTempLocation(tMModel, configKeys);
                }
            }

            if (tMModel.ReadFileFromConfiguredPath && !string.IsNullOrEmpty(tMModel.UploadId) && !string.IsNullOrEmpty(this.objUser.AuthToken))
            {
                // Delete from temp path
                this.DeleteFileFromTempLocation(tMModel, configKeys);
            }
        }

        /// <summary>
        /// Get config id.
        /// </summary>
        /// <param name="taskTypeId">taskTypeId.</param>
        /// <param name="subTaskTypeId">subTaskTypeId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configName">configName.</param>
        /// <returns>return config id.</returns>
        public int GetConfigId(int taskTypeId, int subTaskTypeId, UserLogin userLogin, string configName)
        {
            StringBuilder configWhereClause = new StringBuilder();
            configWhereClause.AppendFormat(@" TASK_TYPE_ID = {0}", taskTypeId);
            configWhereClause.AppendFormat(@" AND SUB_TASK_ID = {0} ", subTaskTypeId);
            configWhereClause.AppendFormat(@" AND DSNID = {0} ", userLogin.objRiskmasterDatabase.DataSourceId);
            if (!string.IsNullOrEmpty(configName))
            {
                configWhereClause.AppendFormat(@" AND CONFIG_NAME = '{0}'", configName);
            }

            if (userLogin.UserId != 0)
            {
                configWhereClause.AppendFormat(@" AND USERID = {0}", userLogin.UserId);
            }

            return Convert.ToInt32(this.CheckIfEntryExists("DATA_INTEGRATOR_CONFIG", "CONFIG_ID", userLogin.ConnectionStrings.TaskManagerDataSource, configWhereClause.ToString()));
        }

        /// <summary>
        /// Gets optionset config json.
        /// </summary>
        /// <param name="iOptionsetId">iOptionsetId.</param>
        /// <param name="taskTypeText">taskTypeText.</param>
        /// <param name="subTaskType">subTaskType.</param>
        /// <param name="dsnId">dsnId.</param>
        /// <param name="configName">config name.</param>
        /// <param name="userId">UserID.</param>
        /// <returns>option set config json.</returns>
        public ImportExtractOptions GetOptionsetConfigJson(int iOptionsetId, string taskTypeText, string subTaskType, int dsnId, string configName = "", int userId = 0)
        {
            ImportExtractOptions optionSet = new ImportExtractOptions();
            StringBuilder sql = new StringBuilder();

            if (iOptionsetId > 0)
            {
                sql.Append(@"SELECT TASK_TYPE,SUB_TASK_ID,DSNID,CONFIG_JSON,OPTIONSET_NAME,'" + configName + "' AS CONFIG_NAME, CONFIG_ID, SUPP_CONFIG_JSON FROM TM_OPTIONSET ");
                sql.AppendFormat("WHERE OPTIONSET_ID = {0} AND DSNID={1} ", iOptionsetId, dsnId);
            }
            else
            {
                int taskTypeId = this.GetTaskandSubTaskId(taskTypeText, subTaskType, out int subTaskId);
                sql.AppendFormat(@"SELECT TASK_TYPE_ID AS TASK_TYPE,SUB_TASK_ID,DSNID,CONFIG_JSON, '' AS OPTIONSET_NAME, CONFIG_NAME,CONFIG_ID, '' AS SUPP_CONFIG_JSON FROM DATA_INTEGRATOR_CONFIG WHERE TASK_TYPE_ID = {0} AND SUB_TASK_ID = {1}  ", taskTypeId, subTaskId);
                if (!string.IsNullOrEmpty(configName))
                {
                    sql.AppendFormat(@" AND CONFIG_NAME = '{0}'", configName);
                }

                if (userId != 0)
                {
                    sql.AppendFormat(@" AND USERID = '{0}'", userId);
                }

                if (dsnId != 0)
                {
                    sql.AppendFormat(@" AND DSNID = '{0}'", dsnId);
                }

                sql.Append(" ORDER BY CONFIG_ID DESC ");
                optionSet.TaskTypeId = taskTypeId;
                optionSet.SubTaskTypeId = subTaskId;
            }

            using (DbReader reader = DbFactory.ExecuteReader(this.objUser.ConnectionStrings.TaskManagerDataSource, sql.ToString()))
            {
                if (reader.Read())
                {
                    optionSet.ConfigJson = Conversion.ConvertObjToStr(reader.GetValue("CONFIG_JSON"));
                    optionSet.SuppConfigJson = Conversion.ConvertObjToStr(reader.GetValue("SUPP_CONFIG_JSON"));
                    optionSet.TaskTypeId = Conversion.CastToType<int>(Conversion.ConvertObjToStr(reader.GetValue("TASK_TYPE")), out _);
                    optionSet.SubTaskTypeId = Conversion.CastToType<int>(Conversion.ConvertObjToStr(reader.GetValue("SUB_TASK_ID")), out _);

                    if (iOptionsetId > 0)
                    {
                        optionSet.OptionSetName = Conversion.ConvertObjToStr(reader.GetValue("OPTIONSET_NAME"));
                    }

                    int iconfigId = Conversion.CastToType<int>(Conversion.ConvertObjToStr(reader.GetValue("CONFIG_ID")), out _);
                    optionSet.ConfigId = string.IsNullOrEmpty(iconfigId.ToString()) ? 0 : iconfigId;
                }
            }

            if (string.IsNullOrEmpty(subTaskType) && optionSet.SubTaskTypeId != 0)
            {
                subTaskType = this.GetSubTaskNameId(optionSet.SubTaskTypeId);
            }

            optionSet.SubTaskNameId = subTaskType;

            optionSet.OptionSetId = iOptionsetId;
            return optionSet;
        }

        /// <summary>
        /// GetTaskandSubTaskId.
        /// </summary>
        /// <param name="taskTypeText">taskTypeText.</param>
        /// <param name="subTaskType">subTaskType.</param>
        /// <param name="subTaskTypeId">subTaskTypeId.</param>
        /// <returns>task type id.</returns>
        public int GetTaskandSubTaskId(string taskTypeText, string subTaskType, out int subTaskTypeId)
        {
            int taskTypeId = 0;
            subTaskTypeId = 0;
            Dictionary<string, string> dictParams = new Dictionary<string, string>
            {
                { "subTaskType", subTaskType.Trim() },
                { "TASK_NAME", taskTypeText.Trim() },
            };
            string sSQL = "SELECT TM_TASK_TYPE.TASK_TYPE_ID, TM_SUB_TASK_TYPE.SUB_TASK_ID FROM TM_TASK_TYPE LEFT OUTER JOIN TM_SUB_TASK_TYPE ON TM_TASK_TYPE.TASK_TYPE_ID = TM_SUB_TASK_TYPE.TASK_TYPE_ID AND TM_SUB_TASK_TYPE.SUB_TASK_NAME_ID= ~subTaskType~  WHERE TM_TASK_TYPE.NAME = ~TASK_NAME~ ";
            using DbReader objReader = DbFactory.ExecuteReader(this.objUser.ConnectionStrings.TaskManagerDataSource, sSQL, dictParams);
            if (objReader.Read())
            {
                taskTypeId = objReader.GetInt32("TASK_TYPE_ID");
                subTaskTypeId = objReader.GetInt32("SUB_TASK_ID");
            }

            return taskTypeId;
        }

        /// <summary>
        /// GetSubTaskId.
        /// </summary>
        /// <param name="taskTypeId">TaskTypeId.</param>
        /// <param name="subTaskType">subTaskType.</param>
        /// <param name="subTaskName">subTaskName.</param>
        /// <returns>sub task type id.</returns>
        public int GetSubTaskId(int taskTypeId, string subTaskType, out string subTaskName)
        {
            int subTaskTypeId = 0;
            subTaskName = string.Empty;
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
               { "subTaskType", subTaskType.Trim() },
               { "TASK_TYPE_ID", taskTypeId },
            };
            string sSQL = "SELECT TM_SUB_TASK_TYPE.SUB_TASK_ID,TM_SUB_TASK_TYPE.SUB_TASK_NAME FROM TM_SUB_TASK_TYPE WHERE TM_SUB_TASK_TYPE.SUB_TASK_NAME_ID= ~subTaskType~  AND TM_SUB_TASK_TYPE.TASK_TYPE_ID = ~TASK_TYPE_ID~ ";
            using DbReader objReader = DbFactory.ExecuteReader(this.objUser.ConnectionStrings.TaskManagerDataSource, sSQL, dictParams);
            if (objReader.Read())
            {
                subTaskTypeId = objReader.GetInt32("SUB_TASK_ID");
                subTaskName = objReader.GetString("SUB_TASK_NAME");
            }

            return subTaskTypeId;
        }

        /// <summary>
        /// GetSubTaskNameId.
        /// </summary>
        /// <param name="subTaskId">subTaskId.</param>
        /// <returns>sub task type name id.</returns>
        public string GetSubTaskNameId(int subTaskId)
        {
            string subTaskNameId = string.Empty;
            if (subTaskId == 0)
            {
                return subTaskNameId;
            }

            Dictionary<string, int> dictParams = new Dictionary<string, int>
            {
               { "subTaskId", subTaskId },
            };
            string sSQL = "SELECT TM_SUB_TASK_TYPE.SUB_TASK_NAME_ID FROM TM_SUB_TASK_TYPE WHERE TM_SUB_TASK_TYPE.SUB_TASK_ID= ~subTaskId~ ";
            using DbReader objReader = DbFactory.ExecuteReader(this.objUser.ConnectionStrings.TaskManagerDataSource, sSQL, dictParams);
            if (objReader.Read())
            {
                subTaskNameId = objReader.GetString("SUB_TASK_NAME_ID");
            }

            return subTaskNameId;
        }

        /// <summary>
        /// SetOptionsetFieldParam.
        /// </summary>
        /// <param name="fieldLink">fieldLink.</param>
        /// <param name="operation">operation.</param>
        /// <param name="fieldDescription">fieldDescription.</param>
        /// <param name="fieldType">fieldType.</param>
        /// <param name="fieldValue1">fieldValue1.</param>
        /// <param name="fieldValue2">fieldValue2.</param>
        /// <returns>dictionary object.</returns>
        public Dictionary<string, object> SetOptionsetFieldParam(string fieldLink, string operation, string fieldDescription, string fieldType, string fieldValue1, string fieldValue2)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "fieldLink", fieldLink },
                { "operation", operation },
                { "fieldDescription", fieldDescription },
                { "fieldType", fieldType },
                { "fieldValue1", fieldValue1 },
                { "fieldValue2", fieldValue2 },
            };
            return dictParams;
        }

        /// <summary>
        /// AddOptionsetDisplayField.
        /// </summary>
        /// <param name="fieldLink">fieldLink.</param>
        /// <param name="fieldValue">fieldValue.</param>
        /// <param name="fieldDescription">fieldDescription.</param>
        /// <param name="encryptFieldLink">encryptFieldLink.</param>
        /// <param name="sendToSearchApi">sendToSearchApi.</param>
        /// <returns>OptionsetDisplayField object.</returns>
        public DisplayField AddOptionsetDisplayField(string fieldLink, bool fieldValue, string fieldDescription, bool encryptFieldLink = true, bool sendToSearchApi = true)
        {
            if (encryptFieldLink)
            {
                string[] arr = fieldLink.Split("|");
                fieldLink = CommonFunctions.GetEncryptedSearchFieldLink(arr[0], arr[1], arr[2]);
            }

            DisplayField objOptionsetDisplayField = new DisplayField
            {
                FieldLink = fieldLink,
                Visible = fieldValue,
                FieldDescription = fieldDescription,
                SendToSearchApi = sendToSearchApi,
            };
            return objOptionsetDisplayField;
        }

        /// <summary>
        /// AddOptionsetField.
        /// </summary>
        /// <param name="dictParams">dictParams.</param>
        /// <param name="codeTable">codeTable.</param>
        /// <param name="lstCodeId">lstCodeId.</param>
        /// <param name="lstSearchInput">lstSearchInput.</param>
        /// <returns>OptionsetField object.</returns>
        public SearchField AddOptionsetField(Dictionary<string, object> dictParams, string codeTable, List<Codes> lstCodeId, List<SearchInputValues> lstSearchInput = null)
        {
            SearchField objOptionsetField = new SearchField();
            if (dictParams != null)
            {
                string[] arr = dictParams["fieldLink"].ToString().Split("|");
                string fieldLink = CommonFunctions.GetEncryptedSearchFieldLink(arr[0], arr[1], arr[2]);

                objOptionsetField.FieldLink = fieldLink;
                objOptionsetField.Operation = dictParams["operation"].ToString();
                objOptionsetField.FieldDescription = dictParams["fieldDescription"].ToString();

                switch (dictParams["fieldType"].ToString().ToUpper())
                {
                    case TMConstants.DateFieldType:
                        {
                            objOptionsetField.StartDate = dictParams["fieldValue1"] == null ? string.Empty : dictParams["fieldValue1"].ToString();
                            objOptionsetField.EndDate = dictParams["fieldValue2"] == null ? string.Empty : dictParams["fieldValue2"].ToString();
                            break;
                        }

                    case TMConstants.BooleanFieldType:
                    case TMConstants.TextFieldType:
                        {
                            objOptionsetField.SearchInputValue = dictParams["fieldValue1"].ToString();
                            break;
                        }

                    case TMConstants.CodeFieldType:
                        {
                            objOptionsetField.CodeTable = codeTable;
                            if (lstCodeId != null && lstCodeId.Count > 0)
                            {
                                objOptionsetField.CodeValues = this.AddCodeValues(lstCodeId);
                            }

                            break;
                        }

                    case TMConstants.CurrencyFieldType:
                        {
                            objOptionsetField.StartCurrency = dictParams["fieldValue1"].ToString();
                            objOptionsetField.EndCurrency = dictParams["fieldValue1"].ToString();
                            break;
                        }

                    case TMConstants.NumericFieldType:
                        {
                            objOptionsetField.SearchInputArray = lstSearchInput;
                            break;
                        }
                }
            }

            return objOptionsetField;
        }

        /// <summary>
        /// GetLastRunDate.
        /// </summary>
        /// <param name="lastRunDate">lastRunDate.</param>
        /// <param name="exportDateOnUI">exportDateOnUI.</param>
        /// <param name="objUser">objUser.</param>
        /// <returns>last run date in yyyymmdd.</returns>
        public string GetLastRunDate(string lastRunDate, string exportDateOnUI, UserLogin objUser)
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

        /// <summary>
        /// SetAdditionalSettings.
        /// </summary>
        /// <param name="key">key.</param>
        /// <param name="value">value.</param>
        /// <returns>AdditionalSettings object.</returns>
        public AdditionalSettings SetAdditionalSettings(string key, object value)
        {
            AdditionalSettings objsetting = new AdditionalSettings
            {
                Key = key,
                Value = value,
            };
            return objsetting;
        }

        /// <summary>
        /// AddCodeValues.
        /// </summary>
        /// <param name="codeId">codeId.</param>
        /// <returns>List of code values.</returns>
        public List<CodeValue> AddCodeValues(List<Codes> codeId)
        {
            CodeValue objCodeValue;
            List<CodeValue> lstCode = new List<CodeValue>();
            if (codeId.Count > 0)
            {
                foreach (var item in codeId)
                {
                    objCodeValue = new CodeValue
                    {
                        CodeId = item.Id.ToString(),
                        ShortCode = item.ShortCode.ToString(),
                    };
                    lstCode.Add(objCodeValue);
                }
            }

            return lstCode;
        }

        /// <summary>
        /// AddCodeValuesByShortCode.
        /// </summary>
        /// <param name="shortCode">shortCode.</param>
        /// <param name="oOptionsetField">oOptionsetField.</param>
        /// <param name="objUser">objUser.</param>
        /// <returns>lstCode.</returns>
        public List<CodeValue> AddCodeValuesByShortCode(List<string> shortCode, SearchField oOptionsetField, UserLogin objUser)
        {
            CodeValue objCodeValue;
            LocalCache objCache = new LocalCache(objUser.objRiskmasterDatabase.ConnectionString, objUser.ClientId, objUser.Configuration, objUser.ConnectionStrings);
            List<CodeValue> lstCode = new List<CodeValue>();

            foreach (var item in shortCode)
            {
                int iCodeID = objCache.GetCodeId(item, oOptionsetField.CodeTable);
                if (iCodeID != 0)
                {
                    objCodeValue = new CodeValue
                    {
                        CodeId = iCodeID.ToString(),
                        ShortCode = item,
                    };
                    lstCode.Add(objCodeValue);
                }
                else
                {
                    throw new RMAppException(Globalization.GetString("ValidateShortCodeError", objUser.ClientId) + " " + oOptionsetField.Text);
                }
            }

            return lstCode;
        }

        /// <summary>
        /// GetCodeListData.
        /// </summary>
        /// <param name="tablename">tablename.</param>
        /// <param name="connectionString">connectionString.</param>
        /// /// <param name="shortcodes">shortcodes.</param>
        /// <returns>lstItem.</returns>
        public List<SubTaskType> GetCodeListData(string tablename, string connectionString, List<string> shortcodes)
        {
            List<SubTaskType> lstItem = new List<SubTaskType>();
            StringBuilder sql = new StringBuilder();
            StringBuilder inClause = new StringBuilder();
            sql.Append("SELECT CODES.CODE_ID,CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES ");
            sql.Append("INNER JOIN CODES_TEXT ON CODES_TEXT.CODE_ID = CODES.CODE_ID ");
            sql.Append("INNER JOIN GLOSSARY ON GLOSSARY.TABLE_ID= CODES.TABLE_ID ");
            sql.Append(" WHERE CODES.DELETED_FLAG <> -1 AND UPPER(GLOSSARY.SYSTEM_TABLE_NAME) = ");
            sql.Append("'" + tablename + "'");
            sql.Append("AND CODES.SHORT_CODE ");
            if (shortcodes.Count > 1)
            {
                sql.Append(" IN (");
                foreach (string str in shortcodes)
                {
                    if (string.IsNullOrEmpty(inClause.ToString()))
                    {
                        inClause.Append("'" + str + "'");
                    }
                    else
                    {
                        inClause.Append(",'" + str + "'");
                    }
                }

                if (!string.IsNullOrEmpty(inClause.ToString()))
                {
                    inClause.Append(" )");
                }

                sql.Append(inClause);
            }
            else if (shortcodes.Count == 1)
            {
                sql.Append("=");
                sql.Append("'" + shortcodes[0].ToString() + "'");
            }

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
        /// Get json option set model.
        /// </summary>
        /// <param name="obj">obj.</param>
        /// <returns>string.</returns>
        public string PrepareOptionSetConfigJson(object obj)
        {
            Dictionary<string, object> dictObj = new Dictionary<string, object>();
            var optionsetProps = obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p => p.GetCustomAttributes(typeof(OptionsetPropertyAttribute)).Any()).ToList();

            foreach (var prop in optionsetProps)
            {
                dictObj.Add(prop.Name, prop.GetValue(obj));
            }

            return JsonConvert.SerializeObject(dictObj);
        }

        /// <summary>
        /// Get json option set model.
        /// </summary>
        /// <param name="obj">obj.</param>
        /// <returns>string.</returns>
        /// sbose34 changes for RMA 100727
        public string PrepareImportOptionSetConfigJson(object obj)
        {
            dynamic items = obj;
            items.AllowParallelProcessing = Convert.ToBoolean(RMConfigurationManager.GetAppkeys("AllowParallelProcessing", this.objUser.objRiskmasterDatabase.ConnectionString, this.objUser.ClientId, this.objUser.Configuration));
            items.ExcludedProcessorCount = Convert.ToInt32(RMConfigurationManager.GetAppkeys("Excludedprocessorcount", this.objUser.objRiskmasterDatabase.ConnectionString, this.objUser.ClientId, this.objUser.Configuration));
            Dictionary<string, object> dictObj = new Dictionary<string, object>();
            var optionsetProps = obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p => p.GetCustomAttributes(typeof(ImportOptionsetPropertyAttribute)).Any()).ToList();
            foreach (var prop in optionsetProps)
            {
                string propName = prop.Name;
                object[] attrs = prop.GetCustomAttributes(true);

                foreach (object attr in attrs)
                {
                    ImportOptionsetPropertyAttribute authAttr = attr as ImportOptionsetPropertyAttribute;
                    if ((authAttr != null) && (!string.IsNullOrEmpty(authAttr.JsonProertyName)))
                    {
                        propName = authAttr.JsonProertyName;
                    }
                }

                dictObj.Add(propName, prop.GetValue(obj));
            }

            return JsonConvert.SerializeObject(dictObj);
        }

        /// <summary>
        /// SetCodelist.
        /// </summary>
        /// <param name="shortCode">shortCode.</param>
        /// <param name="tableName">tableName.</param>
        /// <param name="objCache">objCache.</param>
        /// <param name="lstcodes">lstcodes.</param>
        public void SetCodelist(string shortCode, string tableName, LocalCache objCache, List<Codes> lstcodes)
        {
            lstcodes.Add(new Codes { ShortCode = shortCode, Id = objCache.GetCodeId(shortCode, tableName) });
        }

        /// <summary>
        /// GetEntityCategoryCodeIdFromRelatedCode.
        /// </summary>
        /// <param name="objUser">shortCode.</param>
        /// <param name="codeId">tableName.</param>
        /// <returns>List<Codes></Codes>.</returns>
        public List<Codes> GetEntityCategoryCodeIdFromRelatedCode(UserLogin objUser, List<Codes> codeId)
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

        /// <summary>
        /// Saves Option set in databse.
        /// </summary>
        /// <param name="options">Import / Extract option set parameters.</param>
        /// <param name="importExtractOptionSetJson">Optionset Json.</param>
        /// <returns>Optionset Id.</returns>
        public int SaveOptionSetJson(ImportExtractOptions options, string importExtractOptionSetJson)
        {
            int iOptionsetId = options.OptionSetId;

            DbWriter dbWriter = DbFactory.GetDbWriter(this.objUser.ConnectionStrings.TaskManagerDataSource);
            dbWriter.Tables.Add("TM_OPTIONSET");
            dbWriter.Fields.Add("OPTIONSET_NAME", options.OptionSetName);
            dbWriter.Fields.Add("JSON_STRING", importExtractOptionSetJson);
            dbWriter.Fields.Add("DSNID", this.objUser.objRiskmasterDatabase.DataSourceId);
            dbWriter.Fields.Add("TASK_TYPE", options.TaskTypeId);
            dbWriter.Fields.Add("DTTM_LAST_RUN", null);
            dbWriter.Fields.Add("CONFIG_JSON", options.OptionSetJson);
            dbWriter.Fields.Add("SUB_TASK_ID", options.SubTaskTypeId);
            dbWriter.Fields.Add("SUPP_CONFIG_JSON", options.SuppConfigJson);

            if (iOptionsetId == 0)
            {
                iOptionsetId = this.GetNextOptionsetId();
                dbWriter.Fields.Add("OPTIONSET_ID", iOptionsetId);
            }
            else
            {
                dbWriter.Where.Add("OPTIONSET_ID= " + iOptionsetId);
            }

            dbWriter.Execute();
            return iOptionsetId;
        }

        /// <summary>
        /// Gets the Supplemental Mappings and information.
        /// </summary>
        /// <param name="suppInfoReq">Model for Supplemental Information Request Parameters.</param>
        /// <returns>Supplentals info for dynamic configutations.</returns>
        public DASupplementals GetSupplementalInfo(DASupplementalsInfoRequest suppInfoReq)
        {
            DASupplementals daSupplementals = new DASupplementals();
            List<DASupplementalInfo> lstSuppInfo = new List<DASupplementalInfo>();
            daSupplementals.SupplementalsInfo = lstSuppInfo;
            daSupplementals.SuppCategoryList = GetSuppCategoriesForModule(suppInfoReq);

            daSupplementals.SuppCategoryList.ForEach(suppCat =>
            {
                DASupplementalInfo suppInfo = new DASupplementalInfo();
                suppInfo.SuppCatId = suppCat.SuppCateId;

                suppInfo.SuppCategoryTableName = suppCat.SuppTableName;

                suppInfo.SuppMapView = GetSuppTables(suppCat.SuppCateId, suppInfoReq.TaskTypeId, suppInfoReq.SubTaskId, suppInfoReq.UserLogin);

                suppInfo.SuppViewFields = GetSupplementalFields(suppInfo.SuppMapView, suppInfoReq.UserLogin, suppInfoReq.TaskTypeText);

                suppInfo.SuppMapping = this.GetSupplementalMapping(suppInfoReq, suppInfo);
                lstSuppInfo.Add(suppInfo);
            });

            return daSupplementals;
        }

        /// <summary>
        /// Validate Dynamic Supplementals.
        /// </summary>
        /// <param name="dynamicSupplementals">dynamicSupplementals.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <exception cref="RMAppException">Exception.</exception>
        public void ValidateDynamicSupplementals(DASupplementals dynamicSupplementals, UserLogin userLogin)
        {
            List<ImportTools.Models.MappingConfigField> duplicateObj = new List<ImportTools.Models.MappingConfigField>();
            List<string> duplicateFields = new List<string>();

            dynamicSupplementals?.SupplementalsInfo.ForEach(suppInfo =>
            {
                var mappedQuery = suppInfo.SuppMapping.Where(x => x.MapFlag && x.DynamicSupplemental);
                if (mappedQuery != null)
                {
                    List<ImportTools.Models.MappingConfigField> mappedFields = mappedQuery.ToList();
                    duplicateFields = mappedFields.GroupBy(x => x.Fieldlink).Where(g => g.Count() > 1).Select(group => group.Key).ToList();
                    duplicateObj = mappedFields.Where(p => duplicateFields.Contains(p.Fieldlink)).ToList();
                }
            });
            if (duplicateObj.Count > 0)
            {
                string concatenatedFields = string.Join(", ", duplicateFields.Select(p => p));
                string concatenatedFieldNames = string.Join(", ", duplicateObj.Select(p => p.SourceFieldName));
                if (duplicateFields.Count == 1)
                {
                    throw new RMAppException(string.Format(Globalization.GetString("singleDuplicateFieldValidation", userLogin.ClientId), concatenatedFields, concatenatedFieldNames));
                }
                else
                {
                    throw new RMAppException(string.Format(Globalization.GetString("multipleDuplicateFieldValidation", userLogin.ClientId), concatenatedFields, concatenatedFieldNames));
                }
            }
        }

        /// <summary>
        /// Check if entry exists in the Database as per the values specified.
        /// </summary>
        /// <param name="tableName">Table Name.</param>
        /// <param name="outColumn">out column.</param>
        /// <param name="connectionString">RMA ConnectionString.</param>
        /// <param name="whereClause">Where Condition.</param>
        /// <returns>The value of the column id.</returns>
        public object CheckIfEntryExists(string tableName, string outColumn, string connectionString, string whereClause = "")
        {
            StringBuilder sql = new StringBuilder();
            object outColumnValue = 0;
            sql.Append("SELECT ");
            if (!string.IsNullOrEmpty(outColumn))
            {
                sql.AppendFormat(" {0} ", outColumn);
            }

            sql.AppendFormat(@" FROM {0}", tableName);

            if (!string.IsNullOrEmpty(whereClause))
            {
                sql.AppendFormat(" WHERE {0}", whereClause);
            }

            try
            {
                using (DbReader reader = DbFactory.ExecuteReader(connectionString, sql.ToString()))
                {
                    if (reader.Read())
                    {
                        outColumnValue = reader.GetValue(0);
                    }
                }

                return outColumnValue;
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Gets the List of Supplemental Tables.
        /// </summary>
        /// <param name="catId">Supp Cate id.</param>
        /// <param name="taskTypeId">task type id.</param>
        /// <param name="subTaskId">sub task id.</param>
        /// <param name="objUser">User log in object.</param>
        /// <returns>List of Supplemental Tables.</returns>
        private static List<DASupplementalTables> GetSuppTables(int catId, int taskTypeId, int subTaskId, UserLogin objUser)
        {
            List<DASupplementalTables> listSuppTables = new List<DASupplementalTables>();
            Dictionary<string, int> dictParams = new Dictionary<string, int>
            {
                { "CAT_ID", catId },
                { "TASK_TYPE_ID", taskTypeId },
                { "SUB_TASK_ID", subTaskId },
            };
            string sql = "SELECT DISTINCT TABLE_ID,SYSTEM_TABLE_NAME  FROM DA_SUPP_GLOSSARY WHERE CAT_ID= ~CAT_ID~ AND TASK_TYPE_ID = ~TASK_TYPE_ID~ AND SUB_TASK_ID = ~SUB_TASK_ID~";

            using (DbReader reader = DbFactory.ExecuteReader(objUser.ConnectionStrings.TaskManagerDataSource, sql, dictParams))
            {
                while (reader.Read())
                {
                    listSuppTables.Add(new DASupplementalTables
                    {
                        TableId = Conversion.ConvertObjToInt(reader.GetValue("TABLE_ID"), objUser.ClientId),
                        SystemTableName = Conversion.ConvertObjToStr(reader.GetValue("SYSTEM_TABLE_NAME")),
                    });
                }
            }

            return listSuppTables;
        }

        /// <summary>
        /// Gets the list of supp fields for given supp tables for a supp category.
        /// </summary>
        /// <param name="lstSuppTables">List of Supp Tables for given category.</param>
        /// <param name="objUser">User Log in object.</param>
        /// <param name="taskTypeText">Task Type Text.</param>
        /// <returns>Returns Supplemental fields.</returns>
        private static List<DASupplementalFields> GetSupplementalFields(List<DASupplementalTables> lstSuppTables, UserLogin objUser, string taskTypeText)
        {
            StringBuilder sql = new StringBuilder();
            Dictionary<string, string> dictParams;
            List<DASupplementalFields> lstSuppFields = new List<DASupplementalFields>();
            lstSuppTables.ForEach(suppTable =>
            {
                dictParams = new Dictionary<string, string> { { "SUPP_TABLE_NAME", suppTable.SystemTableName }, };
                sql.Append("SELECT DISTINCT UPPER(SD.SYS_FIELD_NAME) AS FIELD_NAME, SD.FIELD_ID, SD.FIELD_SIZE, FIELD_TYPE, MULTISELECT, CODE_FILE_ID FROM SUPP_DICTIONARY SD ");
                sql.Append(" WHERE SD.SUPP_TABLE_NAME = ~SUPP_TABLE_NAME~ ");
                if (taskTypeText.ToUpper() == TMConstants.PUSConst.ToUpper() || taskTypeText.ToUpper() == TMConstants.HRConst.ToUpper())
                {
                    sql.Append(" AND SD.FIELD_TYPE IN (0,1,2,3,4,6,8,9) ");
                }

                sql.Append(" AND SD.DELETE_FLAG = 0 ");
                using (DbReader reader = DbFactory.ExecuteReader(objUser.objRiskmasterDatabase.ConnectionString, sql.ToString(), dictParams))
                {
                    while (reader.Read())
                    {
                        lstSuppFields.Add(new DASupplementalFields
                        {
                            FieldId = Conversion.ConvertObjToInt(reader.GetValue("FIELD_ID"), objUser.ClientId),
                            FieldName = Conversion.ConvertObjToStr(reader.GetValue("FIELD_NAME")),
                            DataBaseFieldSize = Conversion.ConvertObjToInt(reader.GetValue("FIELD_SIZE"), objUser.ClientId),
                            SuppTableName = suppTable.SystemTableName,
                            FieldType = Conversion.ConvertObjToInt(reader.GetValue("FIELD_TYPE"), objUser.ClientId),
                            MultiSelect = Conversion.ConvertObjToBool(reader.GetValue("MULTISELECT"), objUser.ClientId),
                            FieldTypeString = GetFieldTypeStringForSupp(Conversion.ConvertObjToInt(reader.GetValue("FIELD_TYPE"), objUser.ClientId)),
                            CodeTableId = Conversion.ConvertObjToInt(reader.GetValue("CODE_FILE_ID"), objUser.ClientId),
                        });
                    }
                }
            });

            return lstSuppFields;
        }

        /// <summary>
        /// GetFiedTypeString.
        /// </summary>
        /// <param name="fieldType">Field Type.</param>
        /// <returns>fieldType string.</returns>
        private static string GetFieldTypeStringForSupp(int fieldType)
        {
            switch (fieldType)
            {
                case 0:
                    return "SUPPTYPETEXT";
                case 1:
                    return "SUPPTYPENUMBER";
                case 2:
                    return "SUPPTYPECURRENCY";
                case 3:
                    return "SUPPTYPEDATE";
                case 4:
                    return "SUPPTYPETIME";
                case 5:
                    return "SUPPTYPEMEMO";
                case 6:
                    return "SUPPTYPECODE";
                case 7:
                    return "SUPPTYPEPRIMARYKEY";
                case 8:
                    return "SUPPTYPEENTITY";
                case 9:
                    return "SUPPTYPESTATE";
                case 10:
                    return "SUPPTYPECLAIMLOOKUP";
                case 11:
                    return "SUPPTYPEFREETEXT";
                case 12:
                    return "SUPPTYPEEVENTLOOKUP";
                case 13:
                    return "SUPPTYPEVEHICLELOOKUP";
                case 14:
                    return "SUPPTYPEMULTICODE";
                case 15:
                    return "SUPPTYPEMULTISTATE";
                case 16:
                    return "SUPPTYPEMULTIENTITY";
                case 22:
                    return "SUPPTYPEUSERLOOKUP";
                case 25:
                    return "SUPPTYPEHTML";
                case 31:
                    return "SUPPTYPECHECKBOX";
                case 42:
                    return "SUPPTYPEEMAIL";
            }

            return string.Empty;
        }

        /// <summary>
        /// Updates the mapped field properties from supp dictionary.
        /// </summary>
        /// <param name="mapped">mapped field to be updated.</param>
        /// <param name="suppInfo">supp dictionary.</param>
        /// <param name="tmModel">Import Export option parameters.</param>
        private static void UpdateMappedSuppField(ImportTools.Models.MappingConfigField mapped, DASupplementalInfo suppInfo, ImportExtractOptions tmModel)
        {
            DASupplementalFields suppField = suppInfo.SuppViewFields.FirstOrDefault(x => x.SuppTableName == mapped.SuppTableName && x.FieldName == mapped.Fieldlink);
            if (suppField != null)
            {
                mapped.DataBaseFieldSize = suppField.DataBaseFieldSize;
                mapped.Type = GetFieldTypeStringForSupp(suppField.FieldType);
                mapped.FieldTypeId = suppField.FieldType;
                if (tmModel.ModuleName.ToLower() == "pus")
                {
                    mapped.Required = true;
                }
            }
        }

        /// <summary>
        /// Update Import Tool optionset with supp config.
        /// </summary>
        /// <param name="mappedFields">mappedFields.</param>
        /// <param name="tmModel">tmModel.</param>
        /// <param name="supCatTableName">supplementalcategory table name.</param>
        /// <returns>dictionay object.</returns>
        private static Dictionary<string, object> UpdateImportToolOptionSetWithSuppJson(List<ImportTools.Models.MappingConfigField> mappedFields, ImportExtractOptions tmModel, string supCatTableName)
        {
            Dictionary<string, object> dictObj = JsonConvert.DeserializeObject<Dictionary<string, object>>(tmModel.ImportToolsOptionset);
            if (dictObj != null && dictObj.ContainsKey("Supplementals"))
            {
                dictObj["Supplementals"] = mappedFields;
            }
            else
            {
                dictObj?.Add("Supplementals", mappedFields);
            }

            if (dictObj != null && dictObj.ContainsKey("SupplementalMappingType"))
            {
                dictObj["SupplementalMappingType"] = supCatTableName;
            }
            else
            {
                dictObj?.Add("SupplementalMappingType", supCatTableName);
            }

            return dictObj;
        }

        /// <summary>
        /// Gets Supp Category for given Task, sub task and module.
        /// </summary>
        /// <param name="suppInfoReq">DASupplementalsInfoRequest.</param>
        /// <returns>List of Supplemental Categories.</returns>
        private static List<DASuppCategory> GetSuppCategoriesForModule(DASupplementalsInfoRequest suppInfoReq)
        {
            // need to remove system table name from here as it will give duplicate supp categories for HR interface
            StringBuilder sql = new StringBuilder();
            List<DASuppCategory> lstItem = new List<DASuppCategory>();
            DASuppCategory objItem;
            Dictionary<string, int> dictParams = new Dictionary<string, int>
            {
                { "TASK_TYPE_ID", suppInfoReq.TaskTypeId },
                { "SUB_TASK_ID", suppInfoReq.SubTaskId },
            };
            sql.Append("SELECT DISTINCT DA_SUPP_CATEGORY.CAT_ID, DA_SUPP_CATEGORY.CATEGORY_NAME, DA_SUPP_CATEGORY.SUPP_TABLE_NAME FROM DA_SUPP_GLOSSARY ");
            sql.Append("INNER JOIN DA_SUPP_CATEGORY ON DA_SUPP_GLOSSARY.CAT_ID = DA_SUPP_CATEGORY.CAT_ID ");
            sql.Append("WHERE DA_SUPP_GLOSSARY.TASK_TYPE_ID = ~TASK_TYPE_ID~ AND DA_SUPP_GLOSSARY.SUB_TASK_ID = ~SUB_TASK_ID~");

            if (suppInfoReq.ModuleId != 0)
            {
                sql.Append(" AND DA_SUPP_GLOSSARY.MODULE_ID = ~MODULE_ID~ ");
                dictParams.Add("MODULE_ID", suppInfoReq.ModuleId);
            }

            int index = 0;
            using (DbReader reader = DbFactory.ExecuteReader(suppInfoReq.UserLogin.ConnectionStrings.TaskManagerDataSource, sql.ToString(), dictParams))
            {
                while (reader.Read())
                {
                    objItem = new DASuppCategory
                    {
                        SuppCateId = Conversion.CastToType<int>(Conversion.ConvertObjToStr(reader.GetValue("CAT_ID")), out _),
                        Value = index++,
                        Label = reader.GetString("CATEGORY_NAME"),
                        SuppTableName = reader.GetString("SUPP_TABLE_NAME"),
                    };
                    lstItem.Add(objItem);
                }
            }

            return lstItem;
        }

        /// <summary>
        /// Gets Supplemtal Fields from Import Tool Field Mappings which becomes a collection of all fields available for mapping.
        /// </summary>
        /// <param name="suppInfoReq">Model for Supplemental Information Request Parameters.</param>
        /// <returns>Supplemtal Fields from Import Tool Field Mapping.</returns>
        private static List<ImportTools.Models.MappingConfigField> ReadDynamicSuppFieldsFromFieldMapping(DASupplementalsInfoRequest suppInfoReq, DASupplementalInfo suppInfo)
        {
            List<ImportTools.Models.MappingConfigField> lstSuppFields1 = new List<ImportTools.Models.MappingConfigField>();

            if (suppInfoReq.ImportExportType == ImportExport.IMPORT)
            {
                JObject json = JObject.Parse(File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImportResources", "fieldsmapping.json")));
                if (suppInfoReq.TaskTypeText == "CUSTOM IMPORT")
                {
                    var section1 = json.SelectToken("Mapping").SelectToken("Tools").SelectToken("['" + suppInfoReq.TaskTypeText + "']").SelectToken(suppInfoReq.ImportType).SelectToken("Metadata").SelectToken("['Fields']").Children();
                    JArray jArr1 = JArray.FromObject(section1);
                    lstSuppFields1 = jArr1.ToObject<List<ImportTools.Models.MappingConfigField>>();
                }
                else
                {
                    var section1 = json.SelectToken("Mapping").SelectToken("Tools").SelectToken("['" + suppInfoReq.TaskTypeText + "']").SelectToken(suppInfoReq.FileFormat).SelectToken(suppInfoReq.ImportType).SelectToken("['Fields']").Children();
                    JArray jArr1 = JArray.FromObject(section1);
                    lstSuppFields1 = jArr1.ToObject<List<ImportTools.Models.MappingConfigField>>();
                }
            }
            else if (suppInfoReq.ImportExportType == ImportExport.EXPORT)
            {
                JObject json = JObject.Parse(File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ExtractResources", "mapping.json")));
                var section1 = json.SelectToken("Tools").SelectToken("['" + suppInfoReq.TaskTypeText + "']").SelectToken("displayFields").Children();
                JArray jArr1 = JArray.FromObject(section1);
                lstSuppFields1 = jArr1.ToObject<List<ImportTools.Models.MappingConfigField>>();
            }

            List<ImportTools.Models.MappingConfigField> lstDynamicSuppFields = new List<ImportTools.Models.MappingConfigField>();
            var lstDSupp = lstSuppFields1.Where(x => x.DynamicSupplemental && x.DynamicSuppCategories.Select(y => y.SuppCatId).ToList().Contains(suppInfo.SuppCatId));
            if (lstDSupp != null)
            {
                lstDynamicSuppFields = lstDSupp.ToList();
            }

            return lstDynamicSuppFields;
        }

        /// <summary>
        /// Copes properties of source object to desination object.
        /// </summary>
        /// <param name="src">Source object.</param>
        /// <param name="dest">Destination object.</param>
        private static void DeepCopy(object src, object dest)
        {
            var srcprops = src.GetType().GetProperties();
            foreach (var prop in srcprops)
            {
                var destprop = dest.GetType().GetProperties().FirstOrDefault(x => x.Name == prop.Name);
                if (destprop != null)
                {
                    destprop.SetValue(dest, prop.GetValue(src));
                }
            }
        }

        /// <summary>
        /// Saves Dynamic supplemental mapping in import tool optionset json.
        /// </summary>
        /// <param name="tmModel">model with parameters.</param>
        private void SaveDynamicSupplementalsToImportOptionset(ImportExtractOptions tmModel)
        {
            if (tmModel.ProcessDynamicSupplementals)
            {
                DASupplementals dynamicSupplementals = tmModel.DynamicSupplementals;
                List<ImportTools.Models.MappingConfigField> mappedFields = new List<ImportTools.Models.MappingConfigField>();

                if (dynamicSupplementals != null)
                {
                    dynamicSupplementals.SupplementalsInfo.ForEach(suppInfo =>
                    {
                        var mappedFieldsQuery = suppInfo.SuppMapping.Where(x => x.MapFlag && x.DynamicSupplemental);
                        if (mappedFieldsQuery != null)
                        {
                            List<ImportTools.Models.MappingConfigField> tempMappedFields = mappedFieldsQuery.ToList();

                            tempMappedFields.ForEach(mapped =>
                            {
                                UpdateMappedSuppField(mapped, suppInfo, tmModel);
                            });
                            this.SaveUserSuppMappingInDatabse(tmModel, suppInfo.SuppCatId, tempMappedFields);
                            mappedFields.AddRange(tempMappedFields);

                            string result = string.Empty;
                            result = tmModel.TryGetPropertyValue("SubTaskNameId", result);

                            if (!string.IsNullOrEmpty(result) && (result == "IMPORT"))
                            {
                                Dictionary<string, object> dictObj = UpdateImportToolOptionSetWithSuppJson(mappedFields, tmModel, suppInfo.SuppCategoryTableName);
                                tmModel.ImportToolsOptionset = JsonConvert.SerializeObject(dictObj);
                            }
                        }
                    });

                    tmModel.SuppConfigJson = JsonConvert.SerializeObject(dynamicSupplementals);
                }
            }
        }

        /// <summary>
        /// SaveUserSuppMappingInDatabse.
        /// </summary>
        /// <param name="tmModel">Import Extarct Model.</param>
        /// <param name="suppCatId">Supp Cat Id.</param>
        /// <param name="mappedSuppFields">Mapped Supp Field.</param>
        private void SaveUserSuppMappingInDatabse(ImportExtractOptions tmModel, int suppCatId, List<ImportTools.Models.MappingConfigField> mappedSuppFields)
        {
            StringBuilder sqlins = new StringBuilder();
            string sqlDelete = "DELETE FROM DA_USER_SUPP_MAP WHERE CONFIG_ID=~CONFIG_ID~ AND USER_ID=~USER_ID~ AND DSN_ID=~DSN_ID~ AND TASK_TYPE_ID=~TASK_TYPE_ID~ AND SUB_TASK_ID = ~SUB_TASK_ID~ AND CAT_ID=~CAT_ID~ AND MODULE_ID = ~MODULE_ID~";
            Dictionary<string, object> dictParam = new Dictionary<string, object>();
            dictParam.Add("CONFIG_ID", tmModel.ConfigId);
            dictParam.Add("USER_ID", this.objUser.UserId);
            dictParam.Add("DSN_ID", this.objUser.objRiskmasterDatabase.DataSourceId);
            dictParam.Add("TASK_TYPE_ID", tmModel.TaskTypeId);
            dictParam.Add("SUB_TASK_ID", tmModel.SubTaskTypeId);
            dictParam.Add("CAT_ID", suppCatId);
            dictParam.Add("MODULE_ID", tmModel.DynamicSuppModuleId);
            DbFactory.ExecuteNonQuery(this.objUser.ConnectionStrings.TaskManagerDataSource, sqlDelete, dictParam);

            mappedSuppFields.ForEach(mappedField =>
            {
                sqlins.Clear();
                sqlins.Append("INSERT INTO DA_USER_SUPP_MAP (CONFIG_ID,USER_ID,USER_FIELD_NAME,MAP_FLAG,FIELD_TYPE,MAPPED_TABLE,MAPPED_FIELD,NULL_FLAG,TASK_TYPE_ID,SUB_TASK_ID,CAT_ID,DSN_ID,MODULE_ID) ");
                sqlins.Append(" VALUES(~CONFIG_ID~, ~USER_ID~, ~USER_FIELD_NAME~, ~MAP_FLAG~, ~FIELD_TYPE~, ~MAPPED_TABLE~,~MAPPED_FIELD~,~NULL_FLAG~,~TASK_TYPE_ID~,~SUB_TASK_ID~,~CAT_ID~,~DSN_ID~,~MODULE_ID~)");
                dictParam = new Dictionary<string, object>();
                dictParam.Add("CONFIG_ID", tmModel.ConfigId);
                dictParam.Add("USER_ID", this.objUser.UserId);
                dictParam.Add("USER_FIELD_NAME", mappedField.SourceFieldName);
                dictParam.Add("MAP_FLAG", mappedField.MapFlag);
                dictParam.Add("FIELD_TYPE", mappedField.FieldTypeId);
                dictParam.Add("MAPPED_TABLE", mappedField.SuppTableName);
                dictParam.Add("MAPPED_FIELD", mappedField.Fieldlink);
                dictParam.Add("NULL_FLAG", !mappedField.Required);
                dictParam.Add("TASK_TYPE_ID", tmModel.TaskTypeId);
                dictParam.Add("SUB_TASK_ID", tmModel.SubTaskTypeId);
                dictParam.Add("CAT_ID", suppCatId);
                dictParam.Add("DSN_ID", this.objUser.objRiskmasterDatabase.DataSourceId);
                dictParam.Add("MODULE_ID", tmModel.DynamicSuppModuleId);
                DbFactory.ExecuteNonQuery(this.objUser.ConnectionStrings.TaskManagerDataSource, sqlins.ToString(), dictParam);
            });
        }

        /// <summary>
        /// saves/updates data integratopr config table to retain last job's optionset details entered by user.
        /// </summary>
        /// <param name="tMModel">tMModel.</param>
        private void SaveOptionSetSettings(ImportExtractOptions tMModel)
        {
            StringBuilder configWhereClause = new StringBuilder();
            configWhereClause.AppendFormat(@" TASK_TYPE_ID = {0}", tMModel.TaskTypeId);
            configWhereClause.AppendFormat(@" AND SUB_TASK_ID = {0} ", tMModel.SubTaskTypeId);
            configWhereClause.AppendFormat(@" AND DSNID = {0} ", this.objUser.objRiskmasterDatabase.DataSourceId);
            if (!string.IsNullOrEmpty(tMModel.ConfigName))
            {
                configWhereClause.AppendFormat(@" AND CONFIG_NAME = '{0}'", tMModel.ConfigName);
            }

            if (tMModel.ConfigUserId != 0)
            {
                configWhereClause.AppendFormat(@" AND USERID = {0}", this.objUser.UserId);
            }

            Dictionary<string, object> dictParam = new Dictionary<string, object>();
            int configId = Convert.ToInt32(this.CheckIfEntryExists("DATA_INTEGRATOR_CONFIG", "CONFIG_ID", this.objUser.ConnectionStrings.TaskManagerDataSource, configWhereClause.ToString()));
            if (configId > 0)
            {
                tMModel.ConfigId = configId;
                string sqlins = "UPDATE DATA_INTEGRATOR_CONFIG SET CONFIG_JSON = ~CONFIG_JSON~ WHERE TASK_TYPE_ID =  ~TASK_TYPE_ID~  AND SUB_TASK_ID = ~SUB_TASK_ID~ AND DSNID=~DSNID~ AND CONFIG_NAME = ~CONFIG_NAME~  ";
                dictParam.Add("CONFIG_JSON", tMModel.OptionSetJson);
                dictParam.Add("SUPP_CONFIG_JSON", tMModel.SuppUserConfigJson);
                dictParam.Add("TASK_TYPE_ID", tMModel.TaskTypeId);
                dictParam.Add("SUB_TASK_ID", tMModel.SubTaskTypeId);
                dictParam.Add("DSNID", this.objUser.objRiskmasterDatabase.DataSourceId);
                dictParam.Add("CONFIG_NAME", tMModel.ConfigName);
                dictParam.Add("CONFIG_ID", configId);
                DbFactory.ExecuteNonQuery(this.objUser.ConnectionStrings.TaskManagerDataSource, sqlins, dictParam);
            }
            else
            {
                string sqlins = "INSERT INTO DATA_INTEGRATOR_CONFIG (CONFIG_ID,CONFIG_NAME,TASK_TYPE_ID, SUB_TASK_ID, USERID, CONFIG_JSON,IS_DELETED,DSNID)  VALUES(~CONFIG_ID~, ~CONFIG_NAME~, ~TASK_TYPE_ID~, ~SUB_TASK_TYPE_ID~, ~USERID~, ~CONFIG_JSON~,~IS_DELETED~,~DSNID~)";
                string sqlmaxid = "(Select(MAX(CONFIG_ID) + 1) FROM DATA_INTEGRATOR_CONFIG)";

                int maxid = Conversion.CastToType<int>(Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.objUser.ConnectionStrings.TaskManagerDataSource, sqlmaxid)), out _);
                if (maxid == 0)
                {
                    maxid++;
                }

                dictParam.Add("CONFIG_ID", maxid);
                dictParam.Add("CONFIG_NAME", tMModel.ConfigName);
                dictParam.Add("TASK_TYPE_ID", tMModel.TaskTypeId);
                dictParam.Add("SUB_TASK_TYPE_ID", tMModel.SubTaskTypeId);
                dictParam.Add("USERID", this.objUser.UserId);
                dictParam.Add("CONFIG_JSON", tMModel.OptionSetJson);
                dictParam.Add("IS_DELETED", 0);
                dictParam.Add("DSNID", this.objUser.objRiskmasterDatabase.DataSourceId);
                DbFactory.ExecuteNonQuery(this.objUser.ConnectionStrings.TaskManagerDataSource, sqlins, dictParam);
                tMModel.ConfigId = maxid;
            }

            this.SaveDynamicSupplementalsToImportOptionset(tMModel);
        }

        /// <summary>
        /// Save Taskmanager XML.
        /// </summary>
        /// <param name="objJobPreferences">Job Preferences.</param>
        /// <param name="configKeys">Config Keys.</param>
        private void SaveTaskmanagerXML(ImportExtractOptions objJobPreferences, IConfiguration configKeys)
        {
            Infrastructure.UtilitiesAdaptor.TaskManager objTaskManager = new Infrastructure.UtilitiesAdaptor.TaskManager(this.objUser, this.objUser.ClientId, configKeys, this.objUser.ConnectionStrings);
            XmlDocument objXmlIn = new XmlDocument();
            string taskManagerXml = objJobPreferences.TaskManagerXml;

            if (!string.IsNullOrEmpty(taskManagerXml))
            {
                objXmlIn.LoadXml(taskManagerXml);
                if (objXmlIn.SelectSingleNode("//OptionsetId") != null)
                {
                    objXmlIn.SelectSingleNode("//OptionsetId").InnerText = objJobPreferences.OptionSetId.ToString();
                    XmlNode xmlnode1 = objXmlIn.SelectSingleNode("//TaskName");
                    if (xmlnode1 != null && !xmlnode1.InnerText.Contains("-OP-"))
                    {
                        xmlnode1.InnerText = xmlnode1.InnerText + "-OP-" + objJobPreferences.OptionSetId.ToString();
                    }
                }

                XmlElement objSubModuleElement = objXmlIn.CreateElement("SubModule");
                objSubModuleElement.InnerText = objJobPreferences.SubModule;
                objXmlIn.DocumentElement.AppendChild(objSubModuleElement);
                objTaskManager.SaveSettings(objXmlIn);
            }
        }

        /// <summary>
        /// Saves the option set and returns the option set id.
        /// </summary>
        /// <param name="extractToolOption">extractToolOption.</param>
        /// <returns>Option Set Id from Tm_optionset table.</returns>
        private int SaveTMOptionsetForExtract(ImportExtractOptions extractToolOption)
        {
            Dictionary<string, dynamic> dictParam = new Dictionary<string, dynamic>
            {
                { extractToolOption.ModuleName.ToUpper() + (string.IsNullOrEmpty(extractToolOption?.SubModule) ? string.Empty : ("-" + extractToolOption?.SubModule)), extractToolOption.ExtractToolOptionSetCollection },
            };
            string importExtractOptionSetJson = JsonConvert.SerializeObject(dictParam);
            return this.SaveOptionSetJson(extractToolOption, importExtractOptionSetJson);
        }

        /// <summary>
        /// The GetNextOptionsetId.
        /// </summary>
        /// <param name="this.objUser">user log in.</param>
        /// <returns>NextOptionsetId.</returns>
        private int GetNextOptionsetId()
        {
            return Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.objUser.ConnectionStrings.TaskManagerDataSource, "SELECT MAX(OPTIONSET_ID) FROM TM_OPTIONSET"), this.objUser.ClientId) + 1;
        }

        /// <summary>
        /// Saves the option set and returns the option set id.
        /// </summary>
        /// <param name="importToolOption">extractToolOption.</param>
        /// <returns>Option Set Id from Tm_optionset table.</returns>
        private int SaveTMOptionsetForImport(ImportExtractOptions importToolOption)
        {
            if (importToolOption.ProcessDynamicSupplementals)
            {
                importToolOption.DynamicSupplementals?.SupplementalsInfo.ForEach(suppInfo =>
                    {
                        var mappedQuery = suppInfo.SuppMapping.Where(x => x.MapFlag && x.DynamicSupplemental);
                        if (mappedQuery != null)
                        {
                            List<ImportTools.Models.MappingConfigField> mappedFields = mappedQuery.ToList();
                            importToolOption.SuppConfigJson = JsonConvert.SerializeObject(mappedFields);
                        }
                    });
            }

            return this.SaveOptionSetJson(importToolOption, importToolOption.ImportToolsOptionset);
        }

        /// <summary>
        /// Gets Supplemntal mappings.
        /// </summary>
        /// <param name="suppInfoReq">Model for Supplemental Information Request Parameters.</param>
        /// <param name="suppInfo">suppInfo.</param>
        /// <returns>Supplemntal fields already mapped by user for given configuration and other fields available for mapping.</returns>
        private List<ImportTools.Models.MappingConfigField> GetSupplementalMapping(DASupplementalsInfoRequest suppInfoReq, DASupplementalInfo suppInfo)
        {
            List<DASupplementalTables> suppTables = suppInfo.SuppMapView;
            List<DASupplementalFields> suppViewFields = suppInfo.SuppViewFields;
            List<ImportTools.Models.MappingConfigField> lstAllSuppFields = ReadDynamicSuppFieldsFromFieldMapping(suppInfoReq, suppInfo);
            List<ImportTools.Models.MappingConfigField> lstUserMappedSuppFields = this.GetUserDefinedDynamicSuppFieldsMapping(suppInfoReq, suppInfo);
            lstAllSuppFields.ForEach(suppField =>
            {
                List<DynamicSuppCategoriesFromMapping> dynamicSuppCategories = suppField.DynamicSuppCategories;
                ImportTools.Models.MappingConfigField userMapSupField = lstUserMappedSuppFields.FirstOrDefault(x => x.SourceFieldName == suppField.SourceFieldName);
                if (userMapSupField != null)
                {
                    DeepCopy(userMapSupField, suppField);
                }

                suppField.DynamicSuppCategories = dynamicSuppCategories;

                // set the deualt supp table name in case only one supp table is available for mapping
                if (string.IsNullOrEmpty(suppField.SuppTableName) && (suppTables != null && suppTables.Count == 1))
                {
                    suppField.SuppTableName = suppTables[0].SystemTableName;
                }

                DASupplementalFields suppDictField = suppViewFields.FirstOrDefault(x => x.SuppTableName == suppField.SuppTableName && x.FieldName == suppField.Fieldlink);
                if (suppDictField != null)
                {
                    suppField.DataBaseFieldSize = suppDictField.DataBaseFieldSize;
                    suppField.Type = suppDictField.FieldTypeString;
                    suppField.FieldTypeId = suppDictField.FieldType;
                }
            });
            return lstAllSuppFields;
        }

        /// <summary>
        /// Gets Supplemntal mapping from databse for given user and configuration.
        /// </summary>
        /// <param name="suppInfoReq">Model for Supplemental Information Request Parameters.</param>
        /// <returns>Supplemental Mappings done by user for given configuration.</returns>
        private List<ImportTools.Models.MappingConfigField> GetUserDefinedDynamicSuppFieldsMapping(DASupplementalsInfoRequest suppInfoReq, DASupplementalInfo suppInfo)
        {
            List<ImportTools.Models.MappingConfigField> lstSuppMapp = new List<ImportTools.Models.MappingConfigField>();
            if (suppInfoReq.OptionsetId <= 0)
            {
                StringBuilder sql = new StringBuilder();
                Dictionary<string, int> dictParams = new Dictionary<string, int>
                {
                    { "CONFIG_ID", suppInfoReq.ConfigId },
                    { "USER_ID", suppInfoReq.UserLogin.UserId },
                    { "TASK_TYPE_ID", suppInfoReq.TaskTypeId },
                    { "SUB_TASK_ID", suppInfoReq.SubTaskId },
                    { "DSN_ID", this.objUser.objRiskmasterDatabase.DataSourceId },
                    { "CAT_ID", suppInfo.SuppCatId },
                    { "MODULE_ID", suppInfoReq.ModuleId },
                };

                sql.Append("SELECT USER_FIELD_NAME, MAP_FLAG, FIELD_TYPE, MAPPED_TABLE, MAPPED_FIELD, NULL_FLAG ");
                sql.Append(" FROM DA_USER_SUPP_MAP WHERE CONFIG_ID = ~CONFIG_ID~ AND USER_ID = ~USER_ID~ AND TASK_TYPE_ID= ~TASK_TYPE_ID~ AND SUB_TASK_ID = ~SUB_TASK_ID~ AND DSN_ID=~DSN_ID~ AND CAT_ID = ~CAT_ID~ AND MODULE_ID=~MODULE_ID~ ");
                using (DbReader reader = DbFactory.ExecuteReader(suppInfoReq.UserLogin.ConnectionStrings.TaskManagerDataSource, sql.ToString(), dictParams))
                {
                    while (reader.Read())
                    {
                        ImportTools.Models.MappingConfigField suppMap = new ImportTools.Models.MappingConfigField()
                        {
                            SourceFieldName = reader.GetString("USER_FIELD_NAME"),
                            MapFlag = Conversion.ConvertObjToBool(reader.GetValue("MAP_FLAG"), suppInfoReq.UserLogin.ClientId),
                            Type = reader.GetString("FIELD_TYPE"),
                            SuppTableName = reader.GetString("MAPPED_TABLE"),
                            Fieldlink = reader.GetString("MAPPED_FIELD"),
                            Required = !Conversion.ConvertObjToBool(reader.GetValue("NULL_FLAG"), suppInfoReq.UserLogin.ClientId),
                            DynamicSupplemental = true,
                        };

                        // it might happen that that the previously mapped supp field is now deleted from supp dictionary. in such cases, exclude the suppmental field.
                        if (suppInfo.SuppViewFields.Count(x => x.SuppTableName == suppMap.SuppTableName && x.FieldName == suppMap.Fieldlink) > 0)
                        {
                            lstSuppMapp.Add(suppMap);
                        }
                    }
                }
            }
            else
            {
                string sql = "SELECT SUPP_CONFIG_JSON FROM TM_OPTIONSET WHERE OPTIONSET_ID=~OPTIONSET_ID~";
                Dictionary<string, int> dictParams = new Dictionary<string, int>
                {
                    { "OPTIONSET_ID", suppInfoReq.OptionsetId },
                };

                using (DbReader reader = DbFactory.ExecuteReader(this.objUser.ConnectionStrings.TaskManagerDataSource, sql, dictParams))
                {
                    if (reader.Read())
                    {
                        string suppConfigJsonForMappedFields = reader.GetString("SUPP_CONFIG_JSON");
                        lstSuppMapp = JsonConvert.DeserializeObject<List<ImportTools.Models.MappingConfigField>>(suppConfigJsonForMappedFields);
                    }
                }
            }

            return lstSuppMapp;
        }

        /// <summary>
        /// Upload File to Configured Path.
        /// </summary>
        /// <param name="tMModel">tMModel.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <returns>Is File upload to Configured Path.</returns>
        private bool UploadFileToConfiguredPath(ImportExtractOptions tMModel, IConfiguration configKeys)
        {
            bool isSavedToConfiguredPath = false;
            SysSettings sysSettingsGlobal = new SysSettings(this.objUser.objRiskmasterDatabase.ConnectionString, this.objUser.ClientId, this.objUser.Configuration, this.objUser.ConnectionStrings);

            try
            {
                using (var httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri(configKeys.GetValue<string>("ResourceAPIBaseUrl"));
                    httpClient.DefaultRequestHeaders.Accept.Clear();
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", this.objUser.AuthToken.Replace("bearer", string.Empty));
                    if (configKeys.GetValue<bool>("CloudDeployed"))
                    {
                        httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(this.objUser.ClientId.ToString()));
                    }

                    var response = httpClient.GetAsync("upload/" + tMModel.UploadId);
                    if (response.Result.IsSuccessStatusCode)
                    {
                        byte[] bytearray = response.Result.Content.ReadAsAsync<byte[]>().Result;
                        if (bytearray == null)
                        {
                            throw new RMAppException(Globalization.GetString("Claims.Scheduler.ImportTool.GetTempFileError", this.objUser.ClientId));
                        }

                        try
                        {
                            string fileLocatioType = sysSettingsGlobal.ImportToolFileLocSelection;
                            string fileName = tMModel.ImportFileName + "." + tMModel.OptionSetId;
                            switch (fileLocatioType.ToLower())
                            {
                                case "sftp":
                                    this.UploadFileToSFTP(bytearray, sysSettingsGlobal, fileName);
                                    break;
                                case "sharedpath":
                                    this.WriteFileToSharedPath(bytearray, sysSettingsGlobal.ImportToolSharedLocation, fileName);
                                    break;
                                case "s3aws":
                                    this.UploadFileToS3AWS(bytearray, sysSettingsGlobal, fileName);
                                    break;
                            }
                        }
                        catch (Exception ex)
                        {
                            throw new RMAppException(Globalization.GetString("Claims.Scheduler.ImportTool.CopyFileToConfiguredPathError", this.objUser.ClientId), ex);
                        }

                        isSavedToConfiguredPath = true;
                    }
                    else
                    {
                        string errorMsg = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("Claims.Scheduler.ImportTool.GetTempFileError", this.objUser.ClientId, this.objUser.objUser.NlsCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result;
                        throw new RMAppException(errorMsg);
                    }
                }

                return isSavedToConfiguredPath;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete File from Temp Path.
        /// </summary>
        /// <param name="tMModel">tMModel.</param>
        /// <param name="configKeys">configKeys.</param>
        private void DeleteFileFromTempLocation(ImportExtractOptions tMModel, IConfiguration configKeys)
        {
            using var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(configKeys.GetValue<string>("ResourceAPIBaseUrl"));
            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", this.objUser.AuthToken.Replace("bearer", string.Empty));
            if (configKeys.GetValue<bool>("CloudDeployed"))
            {
                httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(this.objUser.ClientId.ToString()));
            }

            var response = httpClient.DeleteAsync("upload/" + tMModel.UploadId + "/files/" + tMModel.ImportFileName).Result;
        }

        private void WriteFileToSharedPath(byte[] bytearray, string sharedLocation, string fileName)
        {
            File.WriteAllBytes(Path.Combine(sharedLocation, fileName), bytearray);
        }

        private void UploadFileToSFTP(byte[] bytearray, SysSettings sysSettingsGlobal, string fileName)
        {
            using var client = new SftpClient(sysSettingsGlobal.ImportToolServer, sysSettingsGlobal.ImportToolUserId, sysSettingsGlobal.ImportToolPassword);
            client.Connect();
            using var stream = new MemoryStream();
            stream.Write(bytearray, 0, bytearray.Length);
            stream.Position = 0;
            client.ChangeDirectory(sysSettingsGlobal.ImportToolFolder);
            client.UploadFile(stream, fileName, true);
        }

        private int UploadFileToS3AWS(byte[] bytearray, SysSettings sysSettingsGlobal, string fileName)
        {
            return this.StoreFile(bytearray, sysSettingsGlobal, fileName).Result;
        }

        private async Task<int> StoreFile(byte[] bytearray, SysSettings sysSettingsGlobal, string fileName)
        {
            IAmazonS3 client = null;

            try
            {
                if (!string.IsNullOrEmpty(sysSettingsGlobal.ImportExtractToolSecretKey) && !string.IsNullOrEmpty(sysSettingsGlobal.ImportExtractToolAccesKey))
                {
                    client = new AmazonS3Client(sysSettingsGlobal.ImportExtractToolAccesKey, sysSettingsGlobal.ImportExtractToolSecretKey, RegionEndpoint.GetBySystemName(sysSettingsGlobal.ImportExtractToolRegion));
                }
                else
                {
                    client = new AmazonS3Client(RegionEndpoint.GetBySystemName(sysSettingsGlobal.ImportExtractToolRegion));
                }

                // Check S3 Bucket Exists or not
                S3Bucket objS3bk = new S3Bucket
                {
                    BucketName = sysSettingsGlobal.ImportExtractToolBucketName,
                };
                ListBucketsResponse response = await client.ListBucketsAsync();

                if (response.Buckets.Contains(objS3bk))
                {
                    PutBucketRequest request = new PutBucketRequest();
                    request.BucketName = sysSettingsGlobal.ImportExtractToolBucketName;
                    await client.PutBucketAsync(request);
                }

                PutObjectRequest objrequest = new PutObjectRequest()
                {
                    BucketName = sysSettingsGlobal.ImportExtractToolBucketName,
                    Key = sysSettingsGlobal.ImportExtractToolFilepath + "/" + fileName,
                };

                using var stream = new MemoryStream();
                stream.Write(bytearray, 0, bytearray.Length);
                stream.Position = 0;
                objrequest.InputStream = stream;

                await client.PutObjectAsync(objrequest);
                return 1;
            }
            finally
            {
                if (client != null)
                {
                    client.Dispose();
                }
            }
        }
    }
}
