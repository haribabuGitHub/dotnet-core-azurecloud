using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using Claims.Common;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Claims.ExtractTool.Services
{
    public class ExtractToolService : IExtractToolService
    {
        private readonly IHelperService _helper;
        private readonly IAssureClaimsService _claimsService;
        private readonly Mapping _mapping;        
        private readonly IFormatterService _formatter;        
        private readonly Globals Globals;
        private readonly LogService LogService;
        private readonly ICommon CommonService;
        public ExtractToolService(IHelperService helper, IAssureClaimsService claimsService, IOptions<Mapping> mapping, IFormatterService formatter, LogService logService, ICommon common, Globals globals)
        {
            _helper = helper;
            _claimsService = claimsService;
            _mapping = mapping.Value;            
            _formatter = formatter;            
            Globals = globals;            
            LogService = logService;
            CommonService = common;
        }
        public void Begin()
        {
            CallSearchAPI();
            //write logs at the end.
            LogService.WriteProcessLog();
            LogService.WriteValidationLog();
            if (Globals.JobId > 0)
            {
                CommonService.AttachTMfiles();
            }
        }
        private void CallSearchAPI()
        {
            //LogService.AddProcessLog("Extract Service Started.", (int)LogType.Information);
            LogService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.ExtractServiceStarted", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LogType.Information);
            AssureClaimsResponse<SearchResult> finalResults = new AssureClaimsResponse<SearchResult>() { Response = new SearchResult() };
            //LogService.AddProcessLog(" Preparing Search Request.", (int)LogType.Information);
            LogService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.PreparingSearchRequest", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LogType.Information);

            Globals.OptionSet.FilterCriteria.ForEach(criteria =>
            {
                var search = new SearchMain() { SearchFields = new List<Field>() };
                MappingForSearchFields(criteria, search);
                search.DisplayFields = new List<Field>();
                MappingForDisplayFields(criteria, search);
                search.ViewName = "";
                search.LookUpId = "0";
                search.IgnoreDynamiSearchSsnMask = true;
                search.DoNotFormatCurrencyAmount = _mapping.DoNotFormatCurrencyAmount;
                search.SendAllResults = true;

                string url = $"/{_mapping.SearchCategory.ToLower()}";
                if (!string.IsNullOrEmpty(_mapping.SortColumns))
                {
                    url += $"?_sort={_mapping.SortColumns}";
                }
                //LogService.AddProcessLog(" Sending Extract Request.", (int)LogType.Information);
                LogService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.SendingExtractRequest", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LogType.Information);
                AssureClaimsResponse<SearchResult> result = _claimsService.CallAssureClaimsAPI<AssureClaimsResponse<SearchResult>>(url, HttpMethod.Post, search).Result;
                if (result.Response != null && result.Response.List.Count > 0)
                {

                    if (finalResults != null && finalResults.Response != null && finalResults.Response.List != null)
                    {
                        JArray Finallist = (JArray)finalResults.Response.List;
                        Finallist.Merge((JArray)result.Response.List);
                    }
                    else
                    {
                        finalResults.Response.List = result.Response.List;
                    }
                }
            });
            TransformExtract(finalResults);            
        }
        private void MappingForSearchFields(FilterCriteria criteria, SearchMain search)
        {
            _mapping.SearchFields.ForEach(f =>
            {
                Field field = new Field()
                {
                    Operation = "="
                };
                _helper.DeepCopy(f, field);
                var optionsetMapping = criteria.SearchFields.FirstOrDefault(x => x.FieldLink == f.FieldLink);
                if (optionsetMapping != null)
                {
                    _helper.DeepCopy(optionsetMapping, field);
                }
                field.Operation = string.IsNullOrEmpty(field.Operation) ? "=" : field.Operation;
                search.SearchFields.Add(field);
            });

            criteria.SearchFields.ForEach(f =>
            {
                Field field = new Field()
                {
                    Operation = "="
                };
                _helper.DeepCopy(f, field);
                var mappingField = _mapping.SearchFields.FirstOrDefault(x => x.FieldLink == f.FieldLink);
                if (mappingField == null)
                {
                    field.Operation = string.IsNullOrEmpty(field.Operation) ? "=" : field.Operation;
                    search.SearchFields.Add(field);
                }
               
            });
        }
        private void MappingForDisplayFields(FilterCriteria criteria, SearchMain search)
        {
            _mapping.DisplayFields.ForEach(f =>
            {
                DisplayField optionsetMapping = criteria.DisplayFields.FirstOrDefault(x => x.FieldLink == f.FieldLink);
                if (ShouldAddDisplayField(optionsetMapping, f.FieldLink))
                {
                    Field field = new Field();
                    _helper.DeepCopy(f, field);
                    field.Operation = string.IsNullOrEmpty(field.Operation) ? "=" : field.Operation;
                    search.DisplayFields.Add(field);
                }
            });
        }
        private void TransformExtract(AssureClaimsResponse<SearchResult> result)
        {
            //LogService.AddProcessLog("Extract Response Received.", (int)LogType.Information);
            LogService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.ExtractResponse", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LogType.Information);
            if (result.Response != null && result.Response.List != null)
            {
                var list = (JArray)result.Response.List;
                var preResponse = ProcessPreExtractEvents(result);
                if (preResponse != null && preResponse.ResultList != null)
                {
                    list = (JArray)preResponse.ResultList;
                }
                if (preResponse != null && preResponse.Errors != null && preResponse.Errors.Count > 0)
                {
                    //LogService.AddProcessLog(" Error Occured while executing rule engine script for pre extract. " + _helper.GetCommaSeparatedString(GetScriptErrors(preResponse.Errors)), (int)LogType.Error);
                    LogService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.ErrorForPreExtract", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + _helper.GetCommaSeparatedString(GetScriptErrors(preResponse.Errors)), (int)LogType.Error);
                }

                ProcessDataManipulation(list);               
                ProcessPostExtractEvents();
                WriteDocument(result);
            }
            else
            {
                //LogService.AddProcessLog(" No records found for the extract.", (int)LogType.Information);
                LogService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.NoRecordsForExtract", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LogType.Information);
            }           
        }
        private bool ShouldAddDisplayField(DisplayField displayField, string fieldLink)
        {
            if (displayField != null && !displayField.Visible)
            {
                return false;
            }
            else if (string.IsNullOrEmpty(fieldLink))
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        private List<string> GetScriptErrors(Dictionary<string, List<string>> errors)
        {
            List<string> ValidationError = new List<string>();
            if (errors != null && errors.ContainsKey("validationerrors"))
            {
                ValidationError = errors["validationerrors"];
            }
            return ValidationError;
        }
        private RuleEngine ProcessPreExtractEvents(AssureClaimsResponse<SearchResult> result)
        {
            if (_mapping.PreExtractRuleEngine)
            {
                var ruleEnginePreExtract = new RuleEngine
                {
                    OptionSet = Globals.OptionSet,
                    ResultList = result.Response.List,
                    Errors = new Dictionary<string, List<string>>()
                };
                return _claimsService.CallRiskmasterAPI<RuleEngine>("/extracttoolpreextract", HttpMethod.Post, ruleEnginePreExtract).Result;
            }
            else
            {
                return null;
            }
        }
        private void ProcessPostExtractEvents()
        {
            if (_mapping.PostExtractRuleEngine)
            {
                var ruleEnginePostExtract = new RuleEngine
                {
                    OptionSet = Globals.OptionSet,
                    Errors = new Dictionary<string, List<string>>()
                };
                var reResponsePostExtract = _claimsService.CallRiskmasterAPI<RuleEngine>("/extracttoolpostextract", HttpMethod.Post, ruleEnginePostExtract).Result;
                if (reResponsePostExtract != null && reResponsePostExtract.Errors != null && reResponsePostExtract.Errors.Count > 0)
                {
                    //LogService.AddProcessLog(" Error Occured executing rule engine script for post extract events." + _helper.GetCommaSeparatedString(GetScriptErrors(reResponsePostExtract.Errors)), (int)LogType.Error);
                    LogService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.PostExtractEvents", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + _helper.GetCommaSeparatedString(GetScriptErrors(reResponsePostExtract.Errors)),(int)LogType.Error);
                }
            }   
        }
        private void ProcessDataManipulation(JArray list)
        {
            if (!string.IsNullOrEmpty(_mapping.GroupBy))
            {
                var distictGroupByValues = list.Select(x => x[_mapping.GroupBy].ToString()).Distinct().ToList();
                distictGroupByValues.ForEach(a =>
                {
                    ProcessEachRecordManipulation(list, a);
                    var grpRecords = list.Where(x => x[_mapping.GroupBy].ToString() == a);
                    var groupedList = new JArray(grpRecords);
                    ProcessHeaderRecord(groupedList, true);
                    ProcessTrailerRecord(groupedList, true);
                    MergeAllData();
                });
               MergeGroupStaticHeaders(list);
               MergeGroupStaticTrailors(list);
            }
            else
            {
                ProcessEachRecordManipulation(list, string.Empty);
                ProcessHeaderRecord(list);
                ProcessTrailerRecord(list);
                MergeAllData();
            }
        }
      
        private void ProcessEachRecordManipulation(JArray List, string GroupByFieldValue)
        {
            bool IsValidRecord = true;
            foreach (var e in List)
            {
                if (!string.IsNullOrEmpty(GroupByFieldValue) && e.Value<string>(_mapping.GroupBy) != GroupByFieldValue)
                {
                    continue;
                }
                var InputObject = e;
                var ruleEngine = new RuleEngine
                {
                    InputObject = InputObject,
                    OptionSet = Globals.OptionSet,
                    Errors = new Dictionary<string, List<string>>()
                };
                if (_mapping.DataManipulatiOnRuleEngine)
                {
                    var reResponse = _claimsService.CallRiskmasterAPI<RuleEngine>("/extracttooldatamanipulation", HttpMethod.Post, ruleEngine).Result;

                    if (reResponse != null && reResponse.InputObject != null)
                    {
                        InputObject = reResponse.InputObject;
                    }
                    WriteScriptErrorsForDataManipulation(reResponse);
                }


                JObject json = (JObject)JsonConvert.DeserializeObject(InputObject.ToString());
                Dictionary<string, object> dInputObject = new Dictionary<string, object>(json.ToObject<IDictionary<string, object>>(), StringComparer.CurrentCultureIgnoreCase);
                _formatter.FormatDocument(dInputObject, ref IsValidRecord);
                e["IsValidRecord"] = IsValidRecord;
                // copy the formatted object/row back to orignal list so that a final updated list is available at end 
                _helper.DeepCopyJObjects(dInputObject, (JObject)e);
            }
        }

        

        private void ProcessHeaderRecord(JArray List, bool IsGroupHeader = true)
        {
            _formatter.FormatHeader(List, IsGroupHeader);
        }
        private void ProcessTrailerRecord(JArray List, bool IsGroupTrailor = true)
        {
            _formatter.FormatTrailer(List, IsGroupTrailor);
        }
        private void MergeAllData()
        {
            _formatter.MergeAllStrings();
        }

        private void WriteDocument(AssureClaimsResponse<SearchResult> result)
        {
            if (_mapping.ExportType.Equals("json", StringComparison.InvariantCultureIgnoreCase))
            {
                //LogService.AddProcessLog(" Saving Extract Response in Json Format.");
                LogService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.SavingExtractResponse", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()));
                var jsonstr = JsonConvert.SerializeObject(result);
                _formatter.WriteDocument(jsonstr);
            }
            else
            {
                _formatter.WriteDocument();
            }
        }

        private void WriteScriptErrorsForDataManipulation(RuleEngine reResponse)
        {            
            if (reResponse != null && reResponse.Errors != null && reResponse.Errors.Count > 0)
            {
                //LogService.AddProcessLog(" Error Occured while executing rule engine script for data manipulation. " + _helper.GetCommaSeparatedString(GetScriptErrors(reResponse.Errors)));
                LogService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.ExecutingRuleEngine", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + _helper.GetCommaSeparatedString(GetScriptErrors(reResponse.Errors)));
            }
        }

        private void MergeGroupStaticHeaders(JArray list)
        {
            ProcessHeaderRecord(list, false);
            _formatter.MergeStaticHeadersWithGroupedData();
        }
        private void MergeGroupStaticTrailors(JArray list)
        {
            ProcessTrailerRecord(list, false);
            _formatter.MergeStaticTrailorsWithGroupedData();
        }

    }
}

