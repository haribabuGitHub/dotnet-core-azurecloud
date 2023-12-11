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
    using Claims.ExtractTool.Models;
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
            ExtractOptionSetCollection extractToolOptionSetCollection = new ExtractOptionSetCollection();
            Dictionary<string, string> customParameter = new Dictionary<string, string>(customTask.CustomParameter, StringComparer.CurrentCultureIgnoreCase);

            if (customParameter.ContainsKey("module"))
            {
                string module;
                customParameter.TryGetValue("module", out module);

                if (!string.IsNullOrEmpty(module))
                {
                    if (json.SelectToken("Tools").SelectToken(module) != null)
                    {
                        this.SetExtractToolOptionSetCollection(json, module, customParameter, objHelper, objUser, extractToolOptionSetCollection);

                        Dictionary<string, dynamic> dictParam = new Dictionary<string, dynamic>
            {
                { module, extractToolOptionSetCollection },
            };
                        string importExtractOptionSetJson = JsonConvert.SerializeObject(dictParam);
                        ImportExtractOptions tMModel = new ImportExtractOptions();
                        tMModel.OptionSetName = "CustomExtractJob";
                        tMModel.OptionSetId = customTask.TaskManager.OptionSetId;
                        tMModel.ConfigJson = string.Empty;
                        tMModel.OptionSetJson = string.Empty;
                        tMModel.TaskTypeId = customTask.TaskManager.TaskType;
                        tMModel.SubTaskTypeId = customTask.TaskManager.SubTaskId;
                        tMModel.ConfigId = 0;
                        customTask.TaskManager.OptionSetId = objHelper.SaveOptionSetJson(tMModel, importExtractOptionSetJson);
                    }
                    else
                    {
                        throw new RMAppException(Globalization.GetString("ValidateValidModuleError", objUser.ClientId));
                    }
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
        public void SetExtractToolOptionSetCollection(JObject json, string moduleKey, Dictionary<string, string> customParameter, ImportExtractHelper objHelper, UserLogin objUser, ExtractOptionSetCollection extractToolOptionSetCollection)
        {
            var searchFields = json.SelectToken("Tools").SelectToken(moduleKey).SelectToken("searchFields").Children();
            FilterCriteria filterCriteria = new FilterCriteria();
            ExtractOptionset objExtractToolsOption = new ExtractOptionset();
            objExtractToolsOption.optionSetExtractRecordsDetails = new List<OptionSetExtractRecordsDetails>();
            OptionSetExtractRecordsDetails extractRecord = new OptionSetExtractRecordsDetails();
            extractRecord.ExtractIdentifier = "Default";

            foreach (var item in searchFields)
            {
                SearchField field = item.ToObject<SearchField>();
                if (customParameter.ContainsKey(field.Text.ToLower().Replace(" ", "_")) && customParameter[field.Text.ToLower().Replace(" ", "_")] != null)
                {
                    filterCriteria.SearchFields.Add(this.SetSearchField(field, objHelper, customParameter, objUser));
                }
            }

            extractRecord.FilterCriteria.Add(filterCriteria);
            objExtractToolsOption.optionSetExtractRecordsDetails.Add(extractRecord);
            extractToolOptionSetCollection.OptionSetArray.Add(objExtractToolsOption);
        }

        /// <summary>
        /// SetSearchField.
        /// </summary>
        /// <param name="objOptionsetField">objOptionsetField.</param>
        /// <param name="oHelper">oHelper.</param>
        /// <param name="customParameter">customParameter.</param>
        /// <param name="objUser">objUser.</param>
        /// <returns>OptionsetField object.</returns>
        public SearchField SetSearchField(SearchField objOptionsetField, ImportExtractHelper oHelper, Dictionary<string, string> customParameter, UserLogin objUser)
        {
            string fieldValue1 = customParameter[objOptionsetField.Text.ToLower().Replace(" ", "_")].ToString();
            switch (objOptionsetField.Type.ToUpper())
            {
                case TMConstants.DateFieldType:
                    {
                        List<string> lsitDates;
                        if (!string.IsNullOrEmpty(fieldValue1))
                        {
                            lsitDates = fieldValue1.Split("-").ToList();
                            objOptionsetField = this.ValidateDate(objOptionsetField, lsitDates, objUser);
                        }

                        break;
                    }

                case TMConstants.BooleanFieldType:
                    {
                        if (!string.IsNullOrEmpty(fieldValue1))
                        {
                            objOptionsetField = this.ValidateBool(objOptionsetField, fieldValue1, objUser);
                        }

                        break;
                    }

                case TMConstants.TextFieldType:
                    {
                        objOptionsetField.SearchInputValue = fieldValue1;
                        break;
                    }

                case TMConstants.CodeFieldType:
                    {
                        List<string> lsitShortCodes;
                        if (!string.IsNullOrEmpty(fieldValue1))
                        {
                            lsitShortCodes = fieldValue1.Split(",").ToList();
                            if (lsitShortCodes != null && lsitShortCodes.Count > 0)
                            {
                                objOptionsetField.CodeValues = oHelper.AddCodeValuesByShortCode(lsitShortCodes, objOptionsetField, objUser);
                            }
                        }

                        break;
                    }

                case TMConstants.CurrencyFieldType:
                    {
                        List<string> lsitCurrency;
                        if (!string.IsNullOrEmpty(fieldValue1))
                        {
                            lsitCurrency = fieldValue1.Split("-").ToList();
                            objOptionsetField = this.ValidateCurrency(objOptionsetField, lsitCurrency, objUser);
                        }

                        break;
                    }
            }

            return objOptionsetField;
        }

        /// <summary>
        /// ValidateBool.
        /// </summary>
        /// <param name="objOptionsetField">objOptionsetField.</param>
        /// <param name="fieldValue1">lsitDates.</param>
        /// <param name="objUser">objUser.</param>
        /// <returns>OptionsetField.</returns>
        public SearchField ValidateBool(SearchField objOptionsetField, string fieldValue1, UserLogin objUser)
        {
            if (bool.TryParse(fieldValue1, out _))
            {
                if (fieldValue1.ToUpper() == "FALSE")
                {
                    objOptionsetField.SearchInputValue = "true";
                    objOptionsetField.Operation = "<>";
                }
                else
                {
                    objOptionsetField.SearchInputValue = fieldValue1;
                    objOptionsetField.Operation = "=";
                }
            }
            else
            {
                throw new RMAppException(Globalization.GetString("ValidateboolError", objUser.ClientId) + " " + objOptionsetField.Text);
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
        public SearchField ValidateDate(SearchField objOptionsetField, List<string> lsitDates, UserLogin objUser)
        {
            if (lsitDates != null && lsitDates.Count > 0)
            {
                if (!DateTime.TryParseExact(lsitDates[0], "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                {
                    throw new RMAppException(objOptionsetField.Text + " " + Globalization.GetString("ValidateDateError", objUser.ClientId));
                }
                else
                {
                    objOptionsetField.StartDate = lsitDates[0];
                }

                if (lsitDates.Count == 2)
                {
                    if (!DateTime.TryParseExact(lsitDates[1], "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                    {
                        throw new RMAppException(objOptionsetField.Text + " " + Globalization.GetString("ValidateDateError", objUser.ClientId));
                    }
                    else
                    {
                        objOptionsetField.EndDate = lsitDates[1];
                    }
                }
            }

            return objOptionsetField;
        }

        /// <summary>
        /// ValidateCurrency.
        /// </summary>
        /// <param name="objOptionsetField">objOptionsetField.</param>
        /// <param name="lsitCurrency">lsitCurrency.</param>
        /// <param name="objUser">objUser.</param>
        /// <returns>OptionsetField.</returns>
        public SearchField ValidateCurrency(SearchField objOptionsetField, List<string> lsitCurrency, UserLogin objUser)
        {
            if (double.TryParse(lsitCurrency[0], out _))
            {
                objOptionsetField.StartCurrency = lsitCurrency[0];
            }
            else
            {
                throw new RMAppException(Globalization.GetString("ValidateCuurrencyError", objUser.ClientId) + " " + objOptionsetField.Text);
            }

            if (lsitCurrency.Count == 2)
            {
                if (double.TryParse(lsitCurrency[1], out _))
                {
                    objOptionsetField.EndCurrency = lsitCurrency[1];
                }
                else
                {
                    throw new RMAppException(Globalization.GetString("ValidateCuurrencyError", objUser.ClientId) + " " + objOptionsetField.Text);
                }
        }

            return objOptionsetField;
        }
    }
}
