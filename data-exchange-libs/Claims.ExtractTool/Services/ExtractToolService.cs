using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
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
                _logService.AddProcessLog("OutputLogDirectory1" + Path.Combine(_Globals.AppSettings.OutputLogDirectory, _Globals.JobDirectory));
                _logService.AddProcessLog("OutputLogDirectory2" + Path.Combine(_Globals.AppSettings.OutputLogDirectory, _Globals.ProcessLogFileName));

            }
            else
            {
                if (Directory.Exists(_Globals.AppSettings.OutputLogDirectory))
                {
                    Directory.Delete(_Globals.AppSettings.OutputLogDirectory, true);
                }
            }
        }
        private static Dictionary<string, object> GetChildResultList(Dictionary<string, AssureClaimsResponse<SearchResult>> dChildSearchResultList)
        {
            dynamic ChildListToReturn = new Dictionary<string, object>();
            foreach (KeyValuePair<string, AssureClaimsResponse<SearchResult>> child in dChildSearchResultList)
            {
                ChildListToReturn.Add(child.Key, child.Value.Response.List);
            }
            return ChildListToReturn;
        }
        private static void UpdateMappingFeildsFromOptionSet(ExtractOptionset OptionSet, Mapping _mapping, ExtractRecord _extractRecord)
        {
            var ExtractOptionSet = OptionSet.optionSetExtractRecordsDetails.FirstOrDefault(x => x.ExtractIdentifier == _extractRecord.ExtractIdentifier);
            if (ExtractOptionSet != null)
            {
                ExtractOptionSet.FilterCriteria.ForEach(criteria =>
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
        }
        private void CallSearchAPI()
        {
            Dictionary<string, IFormatterService> ExportFormatters;
            _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.ExtractServiceStarted", Convert.ToInt32(_Globals.ClientId), _Globals.LanguageCode), (int)LogType.Information);
            _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.PreparingSearchRequest", Convert.ToInt32(_Globals.ClientId), _Globals.LanguageCode), (int)LogType.Information);
            AssureClaimsResponse<SearchResult> finalResults;
            
            Dictionary<string, AssureClaimsResponse<SearchResult>> dSerachAPIResults = new Dictionary<string, AssureClaimsResponse<SearchResult>>();
            Dictionary<string, AssureClaimsResponse<SearchResult>> dChildSearchResultList = new Dictionary<string, AssureClaimsResponse<SearchResult>>( StringComparer.CurrentCultureIgnoreCase);

            _mappingCollection.MappingArray.ForEach(_mapping =>
                {
                    #region set Extract Pattern and ExtractRecordDetails
                    if (_mapping.ExtractPattern == null)
                    {
                        _mapping.ExtractPattern = new ExtractPatternDetails() { ExtractPattern = "Default", RelationKey = string.Empty, ParentIdentifier = "Default" };
                    }

                    if (_mapping.ExtractRecordsDetails == null)
                    {
                        _mapping.ExtractRecordsDetails = new List<ExtractRecord>
                        {
                            new ExtractRecord()
                            {
                                DisplayFields = _mapping.DisplayFields,
                                SearchFields = _mapping.SearchFields,
                                SearchAPIDetails = new SearchDetails() { SearchCategory = _mapping.SearchCategory, SearchName = _mapping.SearchName, SortColumns = _mapping.SortColumns },
                                ExtractIdentifier = "Default"
                            }
                        };
                    }
                    #endregion

                    _Globals.CurrentMappingObject = _mapping;
                    #region set Extract Formatters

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

                    _mapping.InHouseValidation ??= new InHouseValidationDetails();

                    _mapping.ExportDetails.ForEach(exportType =>
                    {
                        ExportFormatters.Add(exportType.ExportFormat, GetFormatterService(exportType.ExportFormat, _mapping));
                    });
                    #endregion
                    
                    finalResults = new AssureClaimsResponse<SearchResult>() { Response = new SearchResult() };
                    _Globals.TotalRows = 0;
                    

                    _Globals.OptionSet = _Globals.OptionSetCollection.FirstOrDefault(x => x.Identifier == _mapping.Identifier);
                    if (_Globals.OptionSet != null)
                    {
                        _Globals.OptionSet.OptionSetId = Convert.ToInt32(_Globals.OptionSetId);
                        _mapping.ExtractRecordsDetails.ForEach(extractRecords =>
                        {
                            #region Set Search API Details
                            if (extractRecords.SearchAPIDetails == null)
                            {
                                extractRecords.SearchAPIDetails = new SearchDetails()
                                { 
                                    SearchCategory = _mapping.SearchCategory, 
                                    SearchName = _mapping.SearchName, 
                                    SortColumns = _mapping.SortColumns 
                                };
                            }
                            #endregion

                            finalResults = SetParentChildList(_mapping, extractRecords, finalResults, dChildSearchResultList, dSerachAPIResults);
                        });
                        
                        TransformExtract(finalResults, _mapping, ExportFormatters, dChildSearchResultList);
                    }
                });
            
        }
        private AssureClaimsResponse<SearchResult> SetParentChildList(Mapping _mapping, ExtractRecord extractRecords, AssureClaimsResponse<SearchResult> finalResults, Dictionary<string, AssureClaimsResponse<SearchResult>> dChildSearchResultList, Dictionary<string, AssureClaimsResponse<SearchResult>> dSerachAPIResults)
        {
            if (string.IsNullOrEmpty(_mapping.ApiLink))
            {
                if (extractRecords.ExtractIdentifier == _mapping.ExtractPattern.ParentIdentifier)
                {
                    // create Parent List
                    finalResults = GetSearchAPIResult(_mapping, _Globals.OptionSet, extractRecords);
                }
                else
                {
                    // create child list
                    dChildSearchResultList.Add(extractRecords.ExtractIdentifier, GetSearchAPIResult(_mapping, _Globals.OptionSet, extractRecords));
                }
            }
            else if (!string.IsNullOrEmpty(_mapping.ApiLink))
            {
                if (dSerachAPIResults.ContainsKey(_mapping.ApiLink))
                {
                    UpdateMappingFeildsFromOptionSet(_Globals.OptionSet, _mapping, extractRecords);
                    if (extractRecords.ExtractIdentifier == _mapping.ExtractPattern.ParentIdentifier)
                    {
                        finalResults = dSerachAPIResults[_mapping.ApiLink];
                    }
                    else
                    {
                        dChildSearchResultList.Add(extractRecords.ExtractIdentifier, dSerachAPIResults[_mapping.ApiLink]);
                    }
                }
                else if (extractRecords.ExtractIdentifier == _mapping.ExtractPattern.ParentIdentifier)
                {
                    finalResults = GetSearchAPIResult(_mapping, _Globals.OptionSet, extractRecords);
                    dSerachAPIResults.Add(_mapping.ApiLink, finalResults);
                }
                else
                {
                    dChildSearchResultList.Add(extractRecords.ExtractIdentifier, GetSearchAPIResult(_mapping, _Globals.OptionSet, extractRecords));
                }
                
            }
            return finalResults;
        }
        private AssureClaimsResponse<SearchResult> GetSearchAPIResult(Mapping _mapping, ExtractOptionset OptionSet, ExtractRecord _extractRecord)
        {
            OptionSet = this.UpdateOptionSetForSerach(_mapping, OptionSet);
            AssureClaimsResponse<SearchResult> finalResults = new AssureClaimsResponse<SearchResult>() { Response = new SearchResult() };
            var ExtractOptionSet = OptionSet.optionSetExtractRecordsDetails.FirstOrDefault(x => x.ExtractIdentifier == _extractRecord.ExtractIdentifier);
            if (ExtractOptionSet != null)
            {
                ExtractOptionSet.FilterCriteria.ForEach(criteria =>
                {
                    var search = new SearchMain() { SearchFields = new List<Field>() };
                    MappingForSearchFields(criteria, search, _mapping, _extractRecord);
                    search.DisplayFields = new List<Field>();
                    MappingForDisplayFields(criteria, search, _mapping, _extractRecord);
                    search.ViewName = "";
                    search.LookUpId = "0";
                    search.IgnoreDynamiSearchSsnMask = true;
                    search.DoNotFormatCurrencyAmount = _mapping.DoNotFormatCurrencyAmount;
                    search.IncludeDeletedEntities = _mapping.IncludeDeletedEntities;

                    search.SendAllResults = true;

                    string url = $"/{_extractRecord.SearchAPIDetails.SearchCategory.ToLower()}";
                    if (!string.IsNullOrEmpty(_extractRecord.SearchAPIDetails.SortColumns))
                    {
                        url += $"?_sort={_extractRecord.SearchAPIDetails.SortColumns}";
                    }
                    GetFinalResultList(OptionSet, url, search, finalResults);
                });
            }           

            return finalResults;
        }
        private ExtractOptionset UpdateOptionSetForSerach(Mapping _mapping, ExtractOptionset OptionSet)
        {
            if (_mapping.UpdateSearchCriteriaRuleEngine)
            {
                RuleEngine searchCriteriaResponse = ProcessSearchCriteriaUpdateRuleEngineEvent(_mapping, OptionSet);
                if (searchCriteriaResponse != null)
                {
                    JObject jOpSet = (JObject)searchCriteriaResponse.OptionSet;
                    OptionSet = JsonConvert.DeserializeObject<ExtractOptionset>(jOpSet.ToString());
                }
            }   
            return OptionSet;
        }
        private void GetFinalResultList(ExtractOptionset OptionSet,string url, SearchMain search, AssureClaimsResponse<SearchResult> finalResults)
        {
            if (!OptionSet.IgnoreSearchExecution)
            {
                _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.SendingExtractRequest", Convert.ToInt32(_Globals.ClientId), _Globals.LanguageCode), (int)LogType.Information);
                AssureClaimsResponse<SearchResult> result = _claimsService.CallAssureClaimsAPI<AssureClaimsResponse<SearchResult>>(url, HttpMethod.Post, search).Result;
                if (result.Response != null && result.Response.List.Count > 0)
                {
                    if ( finalResults.Response != null && finalResults.Response.List != null)
                    {
                        JArray Finallist = (JArray)finalResults.Response.List;
                        Finallist.Merge((JArray)result.Response.List);
                    }
                    else
                    {
                        finalResults.Response.List = result.Response.List;
                    }
                }
            }
        }
        private void MappingForSearchFields(FilterCriteria criteria, SearchMain search, Mapping _mapping, ExtractRecord _extractRecord)
        {
            List<SearchField> searchFields = GetSearchFields(_mapping, _extractRecord);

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
            if (_extractRecord.SearchFields != null)
            {
                criteria.SearchFields.ForEach(f =>
                 {
                    Field field = new Field()
                    {
                        Operation = "="
                    };
                    _helper.DeepCopy(f, field);


                    var mappingField = _extractRecord.SearchFields.FirstOrDefault(x => x.FieldLink == f.FieldLink);
                    if (mappingField == null)
                    {
                        field.Operation = string.IsNullOrEmpty(field.Operation) ? "=" : field.Operation;
                        search.SearchFields.Add(field);
                    }
                });
            }   
        }
        private List<SearchField> GetSearchFields(Mapping _mapping, ExtractRecord _extractRecord)
        {
            // fall back for modules that does not have this node
            List<SearchField> searchFields = new List<SearchField>();
            if (!string.IsNullOrEmpty(_mapping.ApiLink))
            {
                if (_apiLink.APIDetails.TryGetValue(_mapping.ApiLink,out ApiDetails mappingApiLink))

                {
                    searchFields = mappingApiLink.SearchFields;
                    _mapping.SearchFields = searchFields;
                }
                else
                {
                    //write log
                }
            }
            else
            {
                searchFields = _extractRecord.SearchFields;
            }
            return searchFields;
        }        
        private void MappingForDisplayFields(FilterCriteria criteria, SearchMain search, Mapping _mapping, ExtractRecord _extractRecord)
        {
            _extractRecord.DisplayFields.ForEach(mappingDisplayField =>
            {
                UpdateFieldLinkForDisplayField(criteria, mappingDisplayField);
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
            if (!string.IsNullOrEmpty(_mapping.ApiLink) && _apiLink.APIDetails.TryGetValue(_mapping.ApiLink, out ApiDetails mappingApiLink))
            {
                List<DisplayField> DisplayFields = mappingApiLink.DisplayFields;
                DisplayFields.ForEach(f =>
                {
                    Field field = new Field();
                    _helper.DeepCopy(f, field);
                    field.Operation = string.IsNullOrEmpty(field.Operation) ? "=" : field.Operation;
                    search.DisplayFields.Add(field);
                });
            }
        }
        private static DisplayField GetOptionSetDisplayField(FilterCriteria criteria, DisplayField mappingDisplayField)
        {
            DisplayField opDisplayField = null;
            if (criteria.DisplayFields != null)
            {
                if (mappingDisplayField.DynamicSupplemental)
                {
                    opDisplayField = criteria.DisplayFields.FirstOrDefault(x => x.FieldLink == mappingDisplayField.FieldLink && x.SourceFieldName == mappingDisplayField.SourceFieldName && x.DynamicSupplemental == mappingDisplayField.DynamicSupplemental);
            }
            else
            {
                    opDisplayField = criteria.DisplayFields.FirstOrDefault(x => x.FieldLink == mappingDisplayField.FieldLink && !x.DynamicSupplemental);
                }
                return opDisplayField;
            }
            
            return null;
        }
        private static void UpdateFieldLinkForDisplayField(FilterCriteria criteria, DisplayField mappingDisplayField)
        {
            if (criteria.DisplayFields != null)
            {
                DisplayField opDisplayField = criteria.DisplayFields.FirstOrDefault(x => x.SourceFieldName == mappingDisplayField.SourceFieldName && mappingDisplayField.DynamicSupplemental);
                if (opDisplayField != null)
                {
                    mappingDisplayField.FieldLink = opDisplayField.FieldLink;
                }
            }
        }
        private static void SetProfileForDisplayFielld(DisplayField opDisplayField, DisplayField mappingDisplayField)
        {
            if (opDisplayField != null && !opDisplayField.Visible)
            {
                mappingDisplayField.Profile = Globals.IgnoreFieldInExtract;
            }
        }
        private static bool ShouldSendToSearchAPI(DisplayField opDisplayField, DisplayField mappingDisplayField)
        {
            bool SendToSearchApi = mappingDisplayField.SendToSearchApi;
            if (opDisplayField != null)
            {
                SendToSearchApi = opDisplayField.SendToSearchApi;
            }
            return SendToSearchApi;
        }
        private void TransformExtract(AssureClaimsResponse<SearchResult> result, Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters, Dictionary<string, AssureClaimsResponse<SearchResult>> dChildSearchResultList)
        {   
            if ((result.Response != null && result.Response.List != null) || _Globals.OptionSet.IgnoreSearchExecution)
            {
                UpdateExtractProcessLog();
                var list = (JArray)result.Response.List;
                dynamic ChildList = null;
                var preResponse = ProcessPreExtractEvents(result, _mapping, dChildSearchResultList);
                if ( preResponse != null && preResponse.ResultList != null)
                {
                    list = (JArray)preResponse.ResultList;
                    if (preResponse.tmpRuleEngineObject != null)
                    {
                        tmpRuleEngineObject = preResponse.tmpRuleEngineObject;
                    }
                    if (preResponse.ChildResultList != null)
                    {
                        ChildList = preResponse.ChildResultList;
                    }
                }
                UpdatePreResponseErrors(preResponse);
                if (list != null)
                {
                    ProcessDataManipulation(list, _mapping, ExportFormmaters, ChildList);
                }

                ProcessPostExtractEvents(list, _mapping, ChildList);
                _helper.ExtractRecordsDetailsProcessLogs(list);
                WriteDocument(_mapping, ExportFormmaters);
            }
            else
            {
                _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.NoRecordsForExtract", Convert.ToInt32(_Globals.ClientId), _Globals.LanguageCode), (int)LogType.Information);
                WriteBlankFilesWhenNoData(_mapping, ExportFormmaters);
            }          
        }

        private void UpdateExtractProcessLog()
        {
            if (!_Globals.OptionSet.IgnoreSearchExecution)
            {
                _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.ExtractResponse", Convert.ToInt32(_Globals.ClientId), _Globals.LanguageCode), (int)LogType.Information);
            }
        }

        private void UpdatePreResponseErrors(RuleEngine preResponse)
        {
            if (preResponse != null && preResponse.Errors != null && preResponse.Errors.Count > 0)
            {
                if (preResponse.Errors.ContainsKey("validationerrors"))
                {
                    _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.ErrorForPreExtract", Convert.ToInt32(_Globals.ClientId), _Globals.LanguageCode) + _helper.GetCommaSeparatedString(GetScriptErrors(preResponse.Errors)), (int)LogType.Error);
                }
                AddScriptValidationLogs(preResponse.Errors);
                AddScriptInformationLogs(preResponse.Errors);
            }
        }
        private void WriteBlankFilesWhenNoData(Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters)
        {
            WriteDocument(_mapping, ExportFormmaters);
        }
        private void AddScriptValidationLogs(Dictionary<string, List<string>> logs)
        {
            var logList = logs.Select(logKey => logKey.Key).Where(logKey => _Globals.ExtractValidationLogKeys.Any(x => x.Contains(logKey.Split('_')[0]))).Select(logKey => logs[logKey].Select(log => (logKey, log))).ToList();
            if (logList.Count > 0)
            {
                foreach (var validationlog in logList.SelectMany(x => x).Select(x => x).Select(x => x))
                {
                    _logService.AddValidationLog(validationlog.log, validationlog.logKey);

                }
            }
        }
        private void AddScriptInformationLogs(Dictionary<string, List<string>> logs)
        {
            var logList = logs.Select(logKey => logKey.Key).Where(logKey => _Globals.ExtractInformationLogKeys.Any(x => x.Contains(logKey.Split('_')[0]))).Select(logKey => logs[logKey].Select(log => (logKey, log))).ToList();
            if (logList.Count > 0)
            {
                foreach (var informationlog in logList.SelectMany(x => x).Select(x => x).Select(x => x))
                {
                    _logService.AddInformationLog(informationlog.log, informationlog.logKey);

                }
            }
        }
        private static bool ShouldAddDisplayField(string FieldLink, bool SendToSearchApi)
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
        private static List<string> GetScriptErrors(Dictionary<string, List<string>> errors)
        {
            List<string> ValidationError = new List<string>();
            if (errors != null && errors.ContainsKey("validationerrors"))
            {
                ValidationError = errors["validationerrors"];
            }
            return ValidationError;
        }
        private RuleEngine ProcessSearchCriteriaUpdateRuleEngineEvent(Mapping _mapping, ExtractOptionset OptionSet)
        {
            if (_mapping.UpdateSearchCriteriaRuleEngine)
            {
                var ruleEngineExtract = new RuleEngine
                {
                    OptionSet = OptionSet,                    
                    Errors = new Dictionary<string, List<string>>(),
                    tmpRuleEngineObject = tmpRuleEngineObject,
                    Mapping = _mapping
                };
                ruleEngineExtract.Errors.Add("UpdateSearchCriteriaValidationErrors", new List<string>());
                return _claimsService.CallRiskmasterAPI<RuleEngine>("/extracttoolupdateserachcriteria", HttpMethod.Post, ruleEngineExtract).Result;
            }
            else
            {
                return null;
            }
        }
        private RuleEngine ProcessPreExtractEvents(AssureClaimsResponse<SearchResult> result, Mapping _mapping, Dictionary<string, AssureClaimsResponse<SearchResult>> dChildSearchResultList)
        {
            RuleEngine ruleEngineObj = new();
            
            if (_mapping.PreExtractRuleEngine)
            {
                var ruleEnginePreExtract = new RuleEngine
                {
                    OptionSet = _Globals.OptionSet,
                    ResultList = result.Response.List,
                    Errors = new Dictionary<string, List<string>>(),
                    tmpRuleEngineObject = tmpRuleEngineObject,
                    Mapping = _mapping,
                    ChildResultList = GetChildResultList(dChildSearchResultList)
                };
                ruleEnginePreExtract.Errors.Add("PreExtractValidationErrors", new List<string>());
                ruleEngineObj =  _claimsService.CallRiskmasterAPI<RuleEngine>("/extracttoolpreextract", HttpMethod.Post, ruleEnginePreExtract).Result;
            }
            if (_mapping.InHouseValidation.ApplyInHouseValidation)
            {
                var inHouseRuleEngineObj = new RuleEngine
                {
                    OptionSet = _Globals.OptionSet,
                    ResultList = ruleEngineObj.ResultList,
                    Errors = new Dictionary<string, List<string>>(),
                    tmpRuleEngineObject = tmpRuleEngineObject,
                    Mapping = _mapping,
                    ChildResultList = ruleEngineObj.ChildResultList
                };
                ruleEngineObj = InHouseValidationEvents(inHouseRuleEngineObj, _mapping, Enums.InHouseValidationExtractEvents.PREEXTRACT);
            }
            return ruleEngineObj;
        }

        private RuleEngine InHouseValidationEvents(RuleEngine ruleEngine, Mapping _mapping, Enum processEvent)//Pranav
        {
            try
            {
                Assembly assembly = Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"Claims.{_mapping.InHouseValidation.AssemblyName.ToUpper()}.dll"));
                Type type = assembly.GetType($"Claims.{_mapping.InHouseValidation.AssemblyName.ToUpper()}.{_mapping.InHouseValidation.AssemblyName}", true);
                MethodInfo method = type.GetMethod("Execute");
                object[] parms = { ruleEngine, _Globals, processEvent };
                object classObject = Activator.CreateInstance(type, parms);

                return (RuleEngine)method.Invoke(classObject, new object[] { });
            }

            catch (Exception e)
            {
                Exception ex = new Exception(string.Format(Globalization.GetString("Claims.Scheduler.ExtractTool.InHouseValidationError", Convert.ToInt32(_Globals.ClientId), _Globals.LanguageCode), e.Message));
                throw ex;
            }
            
        }
        private void ProcessPostExtractEvents(JArray list, Mapping _mapping, dynamic childList)
        {
            RuleEngine ruleEngineObj = new();

            if (_mapping.PostExtractRuleEngine)
            {
                var ruleEnginePostExtract = new RuleEngine
                {
                    OptionSet = _Globals.OptionSet,
                    ResultList = list,
                    Mapping = _mapping,
                    tmpRuleEngineObject = tmpRuleEngineObject,
                    Errors = new Dictionary<string, List<string>>()
                };
                ruleEnginePostExtract.Errors.Add("PostExtractValidationErrors", new List<string>());

                ruleEngineObj = _claimsService.CallRiskmasterAPI<RuleEngine>("/extracttoolpostextract", HttpMethod.Post, ruleEnginePostExtract).Result;
            }

            if (_mapping.InHouseValidation.ApplyInHouseValidation)
            {
                var inHouseRuleEngineObj = new RuleEngine
                {
                    OptionSet = _Globals.OptionSet,
                    ResultList = ruleEngineObj.ResultList,
                    tmpRuleEngineObject = tmpRuleEngineObject,
                    Mapping = _mapping,
                    ChildResultList = childList
                };
                ruleEngineObj = InHouseValidationEvents(inHouseRuleEngineObj, _mapping, Enums.InHouseValidationExtractEvents.POSTEXTRACT);
            }

            if (ruleEngineObj != null && ruleEngineObj.Errors != null && ruleEngineObj.Errors.Count > 0)
            {
                if (ruleEngineObj.Errors.ContainsKey("validationerrors"))
                {
                    _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.PostExtractEvents", Convert.ToInt32(_Globals.ClientId), _Globals.LanguageCode) + _helper.GetCommaSeparatedString(GetScriptErrors(ruleEngineObj.Errors)), (int)LogType.Error);
                }
                AddScriptValidationLogs(ruleEngineObj.Errors);
                AddScriptInformationLogs(ruleEngineObj.Errors);

            }
        }
        private void ProcessDataManipulation(JArray list, Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters, dynamic ChildList)
        {
            if (!string.IsNullOrEmpty(_mapping.GroupBy))
            {
                var distictGroupByValues = list.Select(x => x[_mapping.GroupBy].ToString()).Distinct().ToList();
                distictGroupByValues.ForEach(a =>
                {
                    ProcessEachRecordManipulation(list, a, _mapping, ExportFormmaters, ChildList);
                    var grpRecords = list.Where(x => x[_mapping.GroupBy].ToString() == a);
                    var groupedList = new JArray(grpRecords);
                    ProcessHeaderRecord(groupedList, ChildList, _mapping, ExportFormmaters, true);
                    ProcessTrailerRecord(groupedList, ChildList, _mapping, ExportFormmaters, true);
                    MergeAllData(_mapping, ExportFormmaters);
                });
               MergeGroupStaticHeaders(list, ChildList, _mapping, ExportFormmaters);
               MergeGroupStaticTrailors(list, ChildList, _mapping, ExportFormmaters);
            }
            else
            {
                ProcessEachRecordManipulation(list, string.Empty, _mapping,ExportFormmaters, ChildList);
                ProcessHeaderRecord(list, ChildList, _mapping, ExportFormmaters);
                ProcessTrailerRecord(list, ChildList, _mapping, ExportFormmaters);
                MergeAllData(_mapping, ExportFormmaters);
            }
        }      
        private void ProcessEachRecordManipulation(JArray List, string GroupByFieldValue, Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters, dynamic ChildList)
        {
            // get display fields for aprent record
            ExtractRecord parentExtractMapping = _mapping.ExtractRecordsDetails.FirstOrDefault(x => x.ExtractIdentifier == _mapping.ExtractPattern.ParentIdentifier);

            //process parent list
            foreach (var e in List)
            {
                bool IsValidRecord = true;
                if (!string.IsNullOrEmpty(GroupByFieldValue) && e.Value<string>(_mapping.GroupBy) != GroupByFieldValue)
                {
                    continue;
                }
                var InputObject = e;               
                
                JObject json = (JObject)JsonConvert.DeserializeObject(InputObject.ToString());
                Dictionary<string, object> dInputObject = new Dictionary<string, object>(json.ToObject<IDictionary<string, object>>(), StringComparer.CurrentCultureIgnoreCase);
               
                // when a mapping has multiple export type, we assume that the same result set is to be generated in different file format.
                _mapping.ExportDetails.ForEach(formatter =>
                    {                        
                        _Globals.CurrentExportFormat = formatter.ExportFormat;
                        if (dInputObject.TryGetValue("IsValidRecord", out object value))
                        {
                            IsValidRecord = Convert.ToBoolean(value);
                        }
                        ExportFormmaters[formatter.ExportFormat].FormatDocument(dInputObject, ref IsValidRecord, parentExtractMapping);
                    });
                e["IsValidRecord"] = IsValidRecord;
                // copy the formatted object/row back to orignal list so that a final updated list is available at end. note that profile formatted values are not updated back to orignal list.
                _helper.DeepCopyJObjects(dInputObject, (JObject)e);
                _helper.CreateDiary((Dictionary<string, object>)e.ToObject<IDictionary<string, object>>());
                if (ChildList != null)
                {
                ProcessChildRecordManipulation(ChildList, dInputObject, _mapping, ExportFormmaters);
                }
            }
        }
        private void ProcessChildRecordManipulation(dynamic ChildList, Dictionary<string, object> parentObject, Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters)
        {
            string ParentKey = _mapping.ExtractPattern.RelationKey;
            string ParentKeyValue = _helper.GetPropertryValueByName(parentObject, ParentKey);
            bool IsValidRecord = false;
            foreach (var eachChildList in ChildList)
            {
                ExtractRecord childExtractMapping = _mapping.ExtractRecordsDetails.FirstOrDefault(x => x.ExtractIdentifier == eachChildList.Key);
                if (childExtractMapping != null)
                {

                    JArray list = (JArray) eachChildList.Value;
                    var ChildRows = list.Where(x => x[ParentKey].ToString() == ParentKeyValue).ToList();

                    foreach (var e in ChildRows)
                    {
                        var InputObject = e;

                        JObject json = (JObject)JsonConvert.DeserializeObject(InputObject.ToString());
                        Dictionary<string, object> dInputObject = new Dictionary<string, object>(json.ToObject<IDictionary<string, object>>(), StringComparer.CurrentCultureIgnoreCase);

                        // when a mapping has multiple export type, we assume that the same result set is to be generated in different file format.
                        _mapping.ExportDetails.ForEach(formatter =>
                        {
                            _Globals.CurrentExportFormat = formatter.ExportFormat;
                            if (dInputObject.TryGetValue("IsValidRecord", out object value))
                            {
                                IsValidRecord = Convert.ToBoolean(value);
                            }
                            ExportFormmaters[formatter.ExportFormat].FormatDocument(dInputObject, ref IsValidRecord, childExtractMapping);
                        });
                    e["IsValidRecord"] = IsValidRecord;
                        // copy the formatted object/row back to orignal list so that a final updated list is available at end. note that profile formatted values are not updated back to orignal list.
                        _helper.DeepCopyJObjects(dInputObject, (JObject)e);
                        _helper.CreateDiary((Dictionary<string, object>)e.ToObject<IDictionary<string, object>>());
                    }
                }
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
        private static void ProcessHeaderRecord(JArray List, dynamic ChildList, Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters, bool IsGroupHeader = true)
        {            
            _mapping.ExportDetails.ForEach(x =>
            {                
                ExportFormmaters[x.ExportFormat].FormatHeader(List, ChildList, IsGroupHeader);
            });
           
        }
        private static void ProcessTrailerRecord(JArray List, dynamic ChildList, Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters, bool IsGroupTrailor = true)
        {
            _mapping.ExportDetails.ForEach(x =>
            {                
                ExportFormmaters[x.ExportFormat].FormatTrailer(List, ChildList, IsGroupTrailor);
            });            
        }
        private static void MergeAllData(Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters)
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
                string FileNAme = string.IsNullOrEmpty(x.ExportFileName) ? string.Empty : x.ExportFileName;
                _helper.ReplacePropertyWithDynamicValue(ref FileNAme);
                x.ExportFileName = FileNAme;
                ExportFormmaters[x.ExportFormat].WriteDocument(x);
                if (!string.IsNullOrEmpty(x.ValidationLogFileName))
                {
                    _Globals.ValidationLogFileName = x.ValidationLogFileName.Replace(".", "") + ".txt";
                }
                if (!string.IsNullOrEmpty(x.InformationLogFileName))
                {
                    _Globals.InformationLogFileName = x.InformationLogFileName.Replace(".", "") + ".txt";
                }

                _logService.WriteProcessLog(x);
                _logService.WriteValidationLog(x);
                _logService.WriteInformationLog(x);

                if (x.CopyJobLogs && !_Globals.IsAPIExport)
                {
                    _fileService.UploadLogFiles(x);
                }
            });
        }       
        private void MergeGroupStaticHeaders(JArray list,dynamic ChildList, Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters)
        {
            ProcessHeaderRecord(list, ChildList, _mapping, ExportFormmaters, false);
            _mapping.ExportDetails.ForEach(x =>
            {             
                ExportFormmaters[x.ExportFormat].MergeStaticHeadersWithGroupedData();
            });           
        }
        private void MergeGroupStaticTrailors(JArray list, dynamic ChildList, Mapping _mapping, Dictionary<string, IFormatterService> ExportFormmaters)
        {
            ProcessTrailerRecord(list, ChildList, _mapping, ExportFormmaters, false);
            _mapping.ExportDetails.ForEach(x =>
            {                
                ExportFormmaters[x.ExportFormat].MergeStaticTrailorsWithGroupedData();
            });
        }       

    }
}

