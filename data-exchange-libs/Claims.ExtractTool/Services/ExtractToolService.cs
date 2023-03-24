using System;
using System.Collections.Generic;
using System.IO;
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
        private readonly MappingCollection _mappingCollection;        
        private readonly IFileService _fileService;
        private readonly ApiLink _apiLink;        
        private readonly IOptions<ModificationProfile> _profile;        
        private readonly Globals _Globals;
        private readonly LogService _logService;
        private readonly ICommon CommonService;
        private readonly RootNode _root;
        private dynamic tmpRuleEngineObject;
        #pragma warning disable S107 // Methods should not have too many parameters
        public ExtractToolService(IHelperService helper, IAssureClaimsService claimsService, MappingCollection mappingColl, LogService logService, ICommon common, Globals globals, IOptions<ApiLink> apiLink, IOptions<ModificationProfile> profile, IFileService fileService, RootNode root)
        #pragma warning disable S107 // Methods should not have too many parameters
        {
            _root = root;
            _helper = helper;
            _claimsService = claimsService;
            _mappingCollection = mappingColl;
            _apiLink = apiLink.Value;            
            _fileService = fileService;
            _profile = profile;
            _Globals = globals;            
            _logService = logService;
            CommonService = common;
        }        

        public void Begin()
        {
            CallSearchAPI();
            // write logs at the end.
            if (_Globals.JobId > 0)
            {
                CommonService.AttachFilesInTMDatabase();
            }
            else
            {
                if (Directory.Exists(_Globals.AppSettings.OutputLogDirectory))
                {
                    Directory.Delete(_Globals.AppSettings.OutputLogDirectory, true);
                }
            }
        }
        private void CallSearchAPI()
        {
            Dictionary<string, IFormatterService> ExportFormatters;
            _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.ExtractServiceStarted", Convert.ToInt32(_Globals.ClientId), _Globals.LanguageCode), (int)LogType.Information);
            _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.PreparingSearchRequest", Convert.ToInt32(_Globals.ClientId), _Globals.LanguageCode), (int)LogType.Information);
            AssureClaimsResponse<SearchResult> finalResults;
            
            Dictionary<string, AssureClaimsResponse<SearchResult>> dSerachAPIResults = new Dictionary<string, AssureClaimsResponse<SearchResult>>();
            _mappingCollection.MappingArray.ForEach(_mapping =>
                {
                    ExportFormatters = new Dictionary<string, IFormatterService>();
                    if (_mapping.ExportDetails == null || _mapping.ExportDetails.Count == 0)
                    {
                        ExportDetails exDetails = new ExportDetails()
                        {
                            ExportTypeEnum = (Enums.ExportType)Enum.Parse(typeof(Enums.ExportType), _mapping.ExportType.ToUpper(), true),
                            ExportFormat = _mapping.ExportType.ToUpper(),
                        };
                        _mapping.ExportDetails = new List<ExportDetails>();
                        _mapping.ExportDetails.Add(exDetails);
                    }

                    _mapping.ExportDetails.ForEach(exportType =>
                    {
                        ExportFormatters.Add(exportType.ExportFormat, GetFormatterService(exportType.ExportFormat, _mapping));
                    });

                    finalResults = new AssureClaimsResponse<SearchResult>() { Response = new SearchResult() };
                    _Globals.TotalRows = 0;
                    _Globals.OptionSet = _Globals.OptionSetCollection.FirstOrDefault(x => x.Identifier == _mapping.Identifier);
                    if (string.IsNullOrEmpty(_mapping.ApiLink))
                    {                        
                        finalResults = GetSearchAPIResult(_mapping, _Globals.OptionSet);
                        TransformExtract(finalResults, _mapping, ExportFormatters);
                    }
                    else if (!string.IsNullOrEmpty(_mapping.ApiLink))
                    {
                        if (dSerachAPIResults.ContainsKey(_mapping.ApiLink))
                        {
                            UpdateMappingFeildsFromOptionSet(_Globals.OptionSet, _mapping);
                            TransformExtract(dSerachAPIResults[_mapping.ApiLink], _mapping, ExportFormatters);
                        }
                        else
                        {
                            finalResults = GetSearchAPIResult(_mapping, _Globals.OptionSet);
                            dSerachAPIResults.Add(_mapping.ApiLink, finalResults);
                            TransformExtract(finalResults, _mapping, ExportFormatters);
                        }
                    }
                });
            
        }
        private AssureClaimsResponse<SearchResult> GetSearchAPIResult(Mapping _mapping, Optionset OptionSet)
        {
            AssureClaimsResponse<SearchResult> finalResults = new AssureClaimsResponse<SearchResult>() { Response = new SearchResult() };
            OptionSet.FilterCriteria.ForEach(criteria =>
            {
                var search = new SearchMain() { SearchFields = new List<Field>() };
                MappingForSearchFields(criteria, search, _mapping);
                search.DisplayFields = new List<Field>();
                MappingForDisplayFields(criteria, search, _mapping);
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
                _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.SendingExtractRequest", Convert.ToInt32(_Globals.ClientId), _Globals.LanguageCode), (int)LogType.Information);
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
            return finalResults;
        }
        private void MappingForSearchFields(FilterCriteria criteria, SearchMain search, Mapping _mapping)
        {
            List<SearchField> searchFields = GetSearchFields(_mapping);

            searchFields.ForEach(f =>
            {
                Field field = new Field();
                _helper.DeepCopy(f, field);
                var optionsetMapping = criteria.SearchFields.FirstOrDefault(x => x.FieldLink == f.FieldLink
                );
                if (optionsetMapping != null)
                {
                    _helper.DeepCopy(optionsetMapping, field);
                }



                field.Operation = string.IsNullOrEmpty(field.Operation) ? f.Operation : field.Operation;
                if (string.IsNullOrEmpty(field.Operation))
                {
                    field.Operation = "=";
                }
                search.SearchFields.Add(field);
            });
            if (_mapping.SearchFields != null)
            {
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
        }

        private List<SearchField> GetSearchFields(Mapping _mapping)
        {
            List<SearchField> searchFields = new List<SearchField>();
            if (!string.IsNullOrEmpty(_mapping.ApiLink))
            {
                if (_apiLink.APIDetails.ContainsKey(_mapping.ApiLink))
                {
                    searchFields = _apiLink.APIDetails[_mapping.ApiLink].SearchFields;
                    _mapping.SearchFields = searchFields;
                }
                else
                {
                    //write log
                }
            }
            else
            {
                searchFields = _mapping.SearchFields;
            }
            return searchFields;
        }
        private void UpdateMappingFeildsFromOptionSet(Optionset OptionSet, Mapping _mapping)
        {
            OptionSet.FilterCriteria.ForEach(criteria =>
            {
                _mapping.DisplayFields.ForEach(mappingDisplayField =>
                {
                    DisplayField opDisplayField = criteria.DisplayFields.FirstOrDefault(x => x.FieldLink == mappingDisplayField.FieldLink);
                    if (opDisplayField != null && !opDisplayField.Visible)
                    {
                        mappingDisplayField.Profile = Globals.IgnoreFieldInExtract;
                    }
                });
            });
        }
        private void MappingForDisplayFields(FilterCriteria criteria, SearchMain search, Mapping _mapping)
        {
            _mapping.DisplayFields.ForEach(mappingDisplayField =>
            {
                DisplayField opDisplayField = GetOptionSetDisplayField(criteria, mappingDisplayField);
                bool SendToSearchApi = ShouldSendToSearchAPI(opDisplayField, mappingDisplayField);
                SetProfileForDisplayFielld(opDisplayField, mappingDisplayField);

                if (ShouldAddDisplayField(mappingDisplayField.FieldLink, SendToSearchApi))
                {
                    Field field = new Field();
                    _helper.DeepCopy(mappingDisplayField, field);
                    field.Operation = string.IsNullOrEmpty(field.Operation) ? "=" : field.Operation;
                    search.DisplayFields.Add(field);
                }
            });
            if (!string.IsNullOrEmpty(_mapping.ApiLink) && _apiLink.APIDetails.ContainsKey(_mapping.ApiLink))
            {
                List<DisplayField> DisplayFields = _apiLink.APIDetails[_mapping.ApiLink].DisplayFields;
                DisplayFields.ForEach(f =>
                {
                    Field field = new Field();
                    _helper.DeepCopy(f, field);
                    field.Operation = string.IsNullOrEmpty(field.Operation) ? "=" : field.Operation;
                    search.DisplayFields.Add(field);
                });
            }
        }

        private DisplayField GetOptionSetDisplayField(FilterCriteria criteria, DisplayField mappingDisplayField)
        {
            DisplayField opDisplayField = null;
            if (criteria.DisplayFields != null)
            {
                opDisplayField = criteria.DisplayFields.FirstOrDefault(x => x.FieldLink == mappingDisplayField.FieldLink);
                return opDisplayField;
            }
            else
            {
                return null;
            }
            
        }

        private void SetProfileForDisplayFielld(DisplayField opDisplayField, DisplayField mappingDisplayField)
        {
            if (opDisplayField != null && !opDisplayField.Visible)
            {
                mappingDisplayField.Profile = Globals.IgnoreFieldInExtract;
            }
        }

        private bool ShouldSendToSearchAPI(DisplayField opDisplayField, DisplayField mappingDisplayField)
        {
            bool SendToSearchApi = mappingDisplayField.SendToSearchApi;
            if (opDisplayField != null)
            {
                SendToSearchApi = opDisplayField.SendToSearchApi;
            }
            return SendToSearchApi;
        }

        private void TransformExtract(AssureClaimsResponse<SearchResult> result, Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters)
        {            
            _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.ExtractResponse", Convert.ToInt32(_Globals.ClientId), _Globals.LanguageCode), (int)LogType.Information);
            if (result.Response != null && result.Response.List != null)
            {
                var list = (JArray)result.Response.List;
                var preResponse = ProcessPreExtractEvents(result, _mapping);
                if (preResponse != null && preResponse.ResultList != null)
                {
                    list = (JArray)preResponse.ResultList;
                    if (preResponse.tmpRuleEngineObject != null)
                    {
                        tmpRuleEngineObject = preResponse.tmpRuleEngineObject;
                    }
                }
                if (preResponse != null && preResponse.Errors != null && preResponse.Errors.Count > 0)
                {
                    if (preResponse.Errors.ContainsKey("validationerrors"))
                    {
                        _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.ErrorForPreExtract", Convert.ToInt32(_Globals.ClientId), _Globals.LanguageCode) + _helper.GetCommaSeparatedString(GetScriptErrors(preResponse.Errors)), (int)LogType.Error);
                    }
                    AddScriptValidationLogs(preResponse.Errors);
                }

                ProcessDataManipulation(list, _mapping, ExportFormmaters);
                ProcessPostExtractEvents(list, _mapping);
                WriteDocument(_mapping, ExportFormmaters);
            }
            else
            {
                _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.NoRecordsForExtract", Convert.ToInt32(_Globals.ClientId), _Globals.LanguageCode), (int)LogType.Information);
                WriteBlankFilesWhenNoData(_mapping, ExportFormmaters);
            }          
        }

        private void WriteBlankFilesWhenNoData(Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters)
        {
            WriteDocument(_mapping, ExportFormmaters);
        }

        private void AddScriptValidationLogs(Dictionary<string,List<string>> logs)
        {
            foreach(var logKey  in logs.Select(logKey => logKey.Key))
            {
                if(logKey.ToLower() == "PreExtractValidationLogs".ToLower() || logKey.ToLower() == "PostExtractValidationLogs".ToLower())
                {
                    foreach(var log in logs[logKey])
                    {
                        _logService.AddValidationLog(log);
                    }                    
                }
            }
        }
        private bool ShouldAddDisplayField(string FieldLink, bool SendToSearchApi)
        {
            if (string.IsNullOrEmpty(FieldLink))
            {
                return false;
            }
            else if (SendToSearchApi)
            {
                return true;
            }
            return false;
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
        private RuleEngine ProcessPreExtractEvents(AssureClaimsResponse<SearchResult> result, Mapping _mapping)
        {
            if (_mapping.PreExtractRuleEngine)
            {
                var ruleEnginePreExtract = new RuleEngine
                {
                    OptionSet = _Globals.OptionSet,
                    ResultList = result.Response.List,
                    Errors = new Dictionary<string, List<string>>(),
                    tmpRuleEngineObject = tmpRuleEngineObject
                };
                ruleEnginePreExtract.Errors.Add("PreExtractValidationErrors", new List<string>());
                return _claimsService.CallRiskmasterAPI<RuleEngine>("/extracttoolpreextract", HttpMethod.Post, ruleEnginePreExtract).Result;
            }
            else
            {
                return null;
            }
        }
        private void ProcessPostExtractEvents(JArray list, Mapping _mapping)
        {
            if (_mapping.PostExtractRuleEngine)
            {
                var ruleEnginePostExtract = new RuleEngine
                {
                    OptionSet = _Globals.OptionSet,
                    ResultList = list,
                    Errors = new Dictionary<string, List<string>>()
                };
                ruleEnginePostExtract.Errors.Add("PostExtractValidationErrors", new List<string>());
                var reResponsePostExtract = _claimsService.CallRiskmasterAPI<RuleEngine>("/extracttoolpostextract", HttpMethod.Post, ruleEnginePostExtract).Result;
                if (reResponsePostExtract != null && reResponsePostExtract.Errors != null && reResponsePostExtract.Errors.Count > 0)
                {
                    if (reResponsePostExtract.Errors.ContainsKey("validationerrors"))
                    {
                    _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.PostExtractEvents", Convert.ToInt32(_Globals.ClientId), _Globals.LanguageCode) + _helper.GetCommaSeparatedString(GetScriptErrors(reResponsePostExtract.Errors)),(int)LogType.Error);
                    }
                    AddScriptValidationLogs(reResponsePostExtract.Errors);
                }
            }   
        }
        private void ProcessDataManipulation(JArray list, Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters)
        {
            if (!string.IsNullOrEmpty(_mapping.GroupBy))
            {
                var distictGroupByValues = list.Select(x => x[_mapping.GroupBy].ToString()).Distinct().ToList();
                distictGroupByValues.ForEach(a =>
                {
                    ProcessEachRecordManipulation(list, a, _mapping, ExportFormmaters);
                    var grpRecords = list.Where(x => x[_mapping.GroupBy].ToString() == a);
                    var groupedList = new JArray(grpRecords);
                    ProcessHeaderRecord(groupedList, _mapping, ExportFormmaters, true);
                    ProcessTrailerRecord(groupedList, _mapping, ExportFormmaters, true);
                    MergeAllData(_mapping, ExportFormmaters);
                });
               MergeGroupStaticHeaders(list, _mapping, ExportFormmaters);
               MergeGroupStaticTrailors(list, _mapping, ExportFormmaters);
            }
            else
            {
                ProcessEachRecordManipulation(list, string.Empty, _mapping,ExportFormmaters);
                ProcessHeaderRecord(list, _mapping, ExportFormmaters);
                ProcessTrailerRecord(list, _mapping, ExportFormmaters);
                MergeAllData(_mapping, ExportFormmaters);
            }
        }      
        private void ProcessEachRecordManipulation(JArray List, string GroupByFieldValue, Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters)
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
                    OptionSet = _Globals.OptionSet,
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
               
                // when a mapping has multiple export type, we assume that the same result set is to be generated in different file format.
                _mapping.ExportDetails.ForEach(formatter =>
                    {                        
                        _Globals.CurrentExportFormat = formatter.ExportFormat;
                        ExportFormmaters[formatter.ExportFormat].FormatDocument(dInputObject, ref IsValidRecord);
                    });
                e["IsValidRecord"] = IsValidRecord;
                // copy the formatted object/row back to orignal list so that a final updated list is available at end. note that profile formatted values are not updated back to orignal list.
                _helper.DeepCopyJObjects(dInputObject, (JObject)e);
                _helper.AddCustomLog(dInputObject, "ValidationMessage");
            }
        }

        private IFormatterService GetFormatterService(string ExportType, Mapping _mapping)
        {
            switch (ExportType.ToUpper())
            {
                case "CSV":
                    {
                        return new CsvFormatterService(_mapping, _helper, _claimsService, _logService, _profile, _fileService, _Globals);
                    }

                case "FIXEDLENGTH":
                    {
                        return new FixedLengthFormtterService(_mapping, _helper, _claimsService, _logService, _profile, _fileService, _Globals);
                    }
                case "JSON":
                    {
                        return new JsonFormatterService(_helper, _mapping, _profile, _fileService, _Globals);

                    }
                case "EXCEL":
                    {
                        return new ExcelFormatterService(_mapping, _helper, _profile, _fileService, _Globals);
                    }
                case "ADVANCEDJSON":
                    {
                        return new AdvancedJsonFormatterService(_mapping, _helper, _profile, _fileService, _root, _Globals);
                    }
                default:
                    {
                        string msg = Globalization.GetString("Claims.Scheduler.ExtractTool.ExportTypeNotSupported", Convert.ToInt32(_Globals.ClientId), _Globals.LanguageCode);
                        msg = string.Format(msg, ExportType);
                        Exception ex = new Exception(msg);
                        throw ex;
                    }

            }
        }

        private void ProcessHeaderRecord(JArray List, Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters, bool IsGroupHeader = true)
        {            
            _mapping.ExportDetails.ForEach(x =>
            {                
                ExportFormmaters[x.ExportFormat].FormatHeader(List, IsGroupHeader);
            });
           
        }
        private void ProcessTrailerRecord(JArray List, Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters, bool IsGroupTrailor = true)
        {
            _mapping.ExportDetails.ForEach(x =>
            {                
                ExportFormmaters[x.ExportFormat].FormatTrailer(List, IsGroupTrailor);
            });            
        }
        private void MergeAllData(Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters)
        {
            _mapping.ExportDetails.ForEach(x =>
            {                
                ExportFormmaters[x.ExportFormat].MergeAllStrings();
            });
            
        }
        private void WriteDocument(Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters)
        {
            _mapping.ExportDetails.ForEach(x =>
            {
                ExportFormmaters[x.ExportFormat].WriteDocument(x);
                if (!string.IsNullOrEmpty(x.LogFileName))
                {
                    _Globals.ValidationLogFileName = x.LogFileName.Replace(".", "") + ".txt";
                }

                _logService.WriteProcessLog(x);
                _logService.WriteValidationLog(x);
                if (x.CopyJobLogs && !_Globals.IsAPIExport)
                {
                    _fileService.UploadLogFiles(x);
                }
            });
        }
        private void WriteScriptErrorsForDataManipulation(RuleEngine reResponse)
        {            
            if (reResponse != null && reResponse.Errors != null && reResponse.Errors.Count > 0 && reResponse.Errors.ContainsKey("validationerrors"))
            {
                _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.ExecutingRuleEngine", Convert.ToInt32(_Globals.ClientId), _Globals.LanguageCode) + _helper.GetCommaSeparatedString(GetScriptErrors(reResponse.Errors)));
            }
        }
        private void MergeGroupStaticHeaders(JArray list, Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters)
        {
            ProcessHeaderRecord(list, _mapping, ExportFormmaters, false);
            _mapping.ExportDetails.ForEach(x =>
            {             
                ExportFormmaters[x.ExportFormat].MergeStaticHeadersWithGroupedData();
            });           
        }
        private void MergeGroupStaticTrailors(JArray list, Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters)
        {
            ProcessTrailerRecord(list, _mapping, ExportFormmaters, false);
            _mapping.ExportDetails.ForEach(x =>
            {                
                ExportFormmaters[x.ExportFormat].MergeStaticTrailorsWithGroupedData();
            });
        }

    }
}

