// <copyright file="CustomExtractHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Xml;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// Custom-Extract Task Helper class.
    /// </summary>
    public class CustomExtractHelper
    {
        /// <summary>
        /// SaveCustomExtractOptionSet.
        /// </summary>
        /// <param name="customTask">customTask.</param>
        /// <param name="objUser">objUser.</param>
        public void SaveCustomExtractOptionSet(CustomTask customTask, UserLogin objUser)
        {
            ExtractToolsOptionset objExtractToolsOption = new ExtractToolsOptionset();
            FilterCriteria filterCriteria = new FilterCriteria();
            ImportExtractHelper objHelper = new ImportExtractHelper(objUser);
            JObject json = JObject.Parse(File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ExtractResources", "mapping.json")));
            ExtractToolOptionSetCollection extractToolOptionSetCollection = new ExtractToolOptionSetCollection();

            // check for the key module and submodule
            if (customTask.CustomParameter.ContainsKey("module"))
            {
                string module;
                customTask.CustomParameter.TryGetValue("module", out module);
                string submodule;
                customTask.CustomParameter.TryGetValue("submodule", out submodule);
                string moduleKey;
                if (!string.IsNullOrEmpty(submodule))
                {
                    moduleKey = module + "-" + submodule;
                }
                else
                {
                    moduleKey = module;
                }

                var searchFields = json.SelectToken("Tools").SelectToken(moduleKey).SelectToken("searchFields").Children();

                foreach (var item in searchFields)
                {
                    OptionsetField field = item.ToObject<OptionsetField>();
                    if (customTask.CustomParameter.ContainsKey(field.Text))
                    {
                        filterCriteria.SearchFields.Add(this.SetSearchField(field, objHelper, customTask.CustomParameter[field.Text].ToString(), string.Empty, null));
                    }
                }

                objExtractToolsOption.filterCriteria.Add(filterCriteria);
                extractToolOptionSetCollection.OptionSetArray.Add(objExtractToolsOption);

                // loop thorugh customTask.CustomParameter
                Dictionary<string, dynamic> dictParam = new Dictionary<string, dynamic>
            {
                { module + (string.IsNullOrEmpty(submodule) ? string.Empty : ("-" + submodule)), extractToolOptionSetCollection },
            };
                string importExtractOptionSetJson = JsonConvert.SerializeObject(dictParam);
                customTask.TaskManager.OptionSetId = objHelper.SaveOptionSetJson("ExtractToolsOptionName", 0, importExtractOptionSetJson, string.Empty, customTask.TaskManager.TaskType, customTask.TaskManager.SubTaskId);
            }
        }

        /// <summary>
        /// SetSearchField.
        /// </summary>
        /// <param name="objOptionsetField">objOptionsetField.</param>
        /// <param name="oHelper">oHelper.</param>
        /// <param name="fieldValue1">fieldValue1.</param>
        /// <param name="fieldValue2">fieldValue2.</param>
        /// <param name="lstCodeId">lstCodeId.</param>
        /// <returns>OptionsetField object.</returns>
        public OptionsetField SetSearchField(OptionsetField objOptionsetField, ImportExtractHelper oHelper, string fieldValue1, string fieldValue2, List<Codes> lstCodeId)
        {
            switch (objOptionsetField.FieldType.ToUpper())
            {
                case TMConstants.DateFieldType:
                    {
                        objOptionsetField.StartDate = fieldValue1;
                        objOptionsetField.EndDate = fieldValue2;
                        break;
                    }

                case TMConstants.BooleanFieldType:
                case TMConstants.TextFieldType:
                    {
                        objOptionsetField.SearchInputValue = fieldValue1;
                        break;
                    }

                case TMConstants.CodeFieldType:
                    {
                        // int codeid = objcache.getcodeid(fieldvalue1,objOptionsetField.CodeTable")
                        if (lstCodeId != null && lstCodeId.Count > 0)
                        {
                            objOptionsetField.CodeValues = oHelper.AddCodeValues(lstCodeId);
                        }

                        break;
                    }

                case TMConstants.CurrencyFieldType:
                    {
                        objOptionsetField.StartCurrency = fieldValue1;
                        objOptionsetField.EndCurrency = fieldValue1;
                        break;
                    }
            }

            return objOptionsetField;
        }

        /// <summary>
        /// GetConfig.
        /// </summary>
        /// <param name="iTaskTypeId">iTaskTypeId.</param>
        /// <param name="objUser">objUser.</param>
        /// <returns>iCustomTaskType.</returns>
        public int GetConfig(int iTaskTypeId, UserLogin objUser)
        {
            string sConfig;
            XmlDocument xmlDocument;
            int iCustomTaskType = 0;
            string querySQL = "SELECT CONFIG FROM TM_TASK_TYPE WHERE TASK_TYPE_ID =" + iTaskTypeId;
            using (DbReader reader = DbFactory.ExecuteReader(objUser.ConnectionStrings.TaskManagerDataSource, querySQL))
            {
                if (reader.Read())
                {
                    sConfig = reader.GetString("CONFIG");
                    xmlDocument = new XmlDocument();
                    xmlDocument.LoadXml(sConfig);
                    XmlNode taskNode = xmlDocument.SelectSingleNode("Task");
                    iCustomTaskType = Convert.ToInt32(taskNode.Attributes["CustomTaskTypeId"].Value);
                }
            }

            return iCustomTaskType;
        }
    }
}
