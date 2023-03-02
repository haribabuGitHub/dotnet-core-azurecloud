// <copyright file="CustomExtractHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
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
            ImportExtractHelper objHelper = new ImportExtractHelper(objUser);
            JObject json = JObject.Parse(File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ExtractResources", "mapping.json")));
            ExtractToolOptionSetCollection extractToolOptionSetCollection = new ExtractToolOptionSetCollection();
            Dictionary<string, string> customParameter = new Dictionary<string, string>(customTask.CustomParameter, StringComparer.CurrentCultureIgnoreCase);

            if (customParameter.ContainsKey("module"))
            {
                string module;
                customTask.CustomParameter.TryGetValue("module", out module);
                string submodule;
                customTask.CustomParameter.TryGetValue("submodule", out submodule);
                string moduleKey;

                moduleKey = !string.IsNullOrEmpty(submodule) ? module + "-" + submodule : module;
                if (!string.IsNullOrEmpty(moduleKey) && json.SelectToken("Tools").SelectToken(moduleKey) != null)
                {
                    this.SetExtractToolOptionSetCollection(json, moduleKey, customParameter, objHelper, objUser, extractToolOptionSetCollection);

                    Dictionary<string, dynamic> dictParam = new Dictionary<string, dynamic>
            {
                { module + (string.IsNullOrEmpty(submodule) ? string.Empty : ("-" + submodule)), extractToolOptionSetCollection },
            };
                    string importExtractOptionSetJson = JsonConvert.SerializeObject(dictParam);
                    customTask.TaskManager.OptionSetId = objHelper.SaveOptionSetJson("CustomExtractJob", customTask.TaskManager.OptionSetId, importExtractOptionSetJson, string.Empty, customTask.TaskManager.TaskType, customTask.TaskManager.SubTaskId);
                }
                else
                {
                    throw new RMAppException(Globalization.GetString("ValidateSearchFieldError", objUser.ClientId));
                }
            }
            else
            {
                throw new RMAppException(Globalization.GetString("ValidateModuleError", objUser.ClientId));
            }
        }

        /// <summary>
        /// SetExtractToolOptionSetCollection.
        /// </summary>
        /// <param name="json">json.</param>
        /// <param name="moduleKey">moduleKey.</param>
        /// <param name="customParameter">customParameter.</param>
        /// <param name="objHelper">objHelper.</param>
        /// <param name="objUser">objUser.</param>
        /// <param name="extractToolOptionSetCollection">extractToolOptionSetCollection.</param>
        public void SetExtractToolOptionSetCollection(JObject json, string moduleKey, Dictionary<string, string> customParameter, ImportExtractHelper objHelper, UserLogin objUser, ExtractToolOptionSetCollection extractToolOptionSetCollection)
        {
            var searchFields = json.SelectToken("Tools").SelectToken(moduleKey).SelectToken("searchFields").Children();
            FilterCriteria filterCriteria = new FilterCriteria();
            ExtractToolsOptionset objExtractToolsOption = new ExtractToolsOptionset();

            foreach (var item in searchFields)
            {
                OptionsetField field = item.ToObject<OptionsetField>();
                if (customParameter.ContainsKey(field.Text.ToLower()) && customParameter[field.Text.ToLower()] != null)
                {
                    filterCriteria.SearchFields.Add(this.SetSearchField(field, objHelper, customParameter[field.Text.ToLower()].ToString(), objUser));
                }
            }

            objExtractToolsOption.filterCriteria.Add(filterCriteria);
            extractToolOptionSetCollection.OptionSetArray.Add(objExtractToolsOption);
        }

        /// <summary>
        /// SetSearchField.
        /// </summary>
        /// <param name="objOptionsetField">objOptionsetField.</param>
        /// <param name="oHelper">oHelper.</param>
        /// <param name="fieldValue1">fieldValue1.</param>
        /// <param name="objUser">objUser.</param>
        /// <returns>OptionsetField object.</returns>
        public OptionsetField SetSearchField(OptionsetField objOptionsetField, ImportExtractHelper oHelper, string fieldValue1, UserLogin objUser)
        {
            switch (objOptionsetField.Type.ToUpper())
            {
                case TMConstants.DateFieldType:
                    {
                        List<string> lsitDates;
                        lsitDates = fieldValue1.Split("-").ToList();

                        objOptionsetField = this.ValidateDate(objOptionsetField, lsitDates, objUser);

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
                        List<string> lsitShortCodes;

                        lsitShortCodes = fieldValue1.Split(",").ToList();
                        if (lsitShortCodes != null && lsitShortCodes.Count > 0)
                        {
                            objOptionsetField.CodeValues = oHelper.AddCodeValuesByShortCode(lsitShortCodes, objOptionsetField.CodeTable, objUser);
                        }

                        break;
                    }

                case TMConstants.CurrencyFieldType:
                    {
                        List<string> lsitCurrency;
                        lsitCurrency = fieldValue1.Split("-").ToList();
                        if (lsitCurrency != null && lsitCurrency.Count > 0)
                        {
                            objOptionsetField.StartCurrency = lsitCurrency[0];
                            if (lsitCurrency[1] != null)
                            {
                                objOptionsetField.EndCurrency = lsitCurrency[1];
                            }
                        }

                        break;
                    }
            }

            return objOptionsetField;
        }

        /// <summary>
        /// ValidateDate.
        /// </summary>
        /// <param name="objOptionsetField">objOptionsetField.</param>
        /// <param name="lsitDates">lsitDates.</param>
        /// <param name="objUser">objUser.</param>
        /// <returns>OptionsetField.</returns>
        public OptionsetField ValidateDate(OptionsetField objOptionsetField, List<string> lsitDates, UserLogin objUser)
        {
            if (lsitDates != null && lsitDates.Count > 0)
            {
                if (!DateTime.TryParseExact(lsitDates[0], "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                {
                    throw new RMAppException(Globalization.GetString("ValidateStartDateError1", objUser.ClientId));
                }
                else
                {
                    objOptionsetField.StartDate = lsitDates[0];
                }

                if (lsitDates[1] != null)
                {
                    if (!DateTime.TryParseExact(lsitDates[1], "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                    {
                        throw new RMAppException(Globalization.GetString("ValidateEndDateError1", objUser.ClientId));
                    }
                    else
                    {
                        objOptionsetField.EndDate = lsitDates[1];
                    }
                }
            }

            return objOptionsetField;
        }
    }
}
