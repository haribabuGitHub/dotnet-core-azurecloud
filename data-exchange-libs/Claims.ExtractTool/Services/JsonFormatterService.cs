using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace Claims.ExtractTool.Services
{
    public class JsonFormatterService : IFormatterService
    {
        private readonly Mapping _mapping;
        private readonly IHelperService _helper;
        private readonly ModificationProfile _profile;        
        private readonly List<string> _headers = null;
        internal readonly IFileService _fileService;        
        private readonly JArray jHeaderList;
        private readonly JArray jDetailList;
        private readonly JArray jTrailerList;
        internal readonly JArray jFinalList;  
        private readonly Globals _globals;

        public JsonFormatterService(IHelperService helper, Mapping mapping, IOptions<ModificationProfile> profile, IFileService fileService, Globals globals)
        {
            _mapping = mapping;
            _helper = helper;
            _profile = profile.Value;
            _fileService = fileService;
            _globals = globals;
            _headers = new List<string>();            
            jHeaderList = new JArray();
            jDetailList = new JArray();
            jTrailerList = new JArray();
            jFinalList = new JArray();
        }

        public void FormatDocument(Dictionary<string, object> obj, ref bool IsValidRecord, ExtractRecord ExtractRecordMapping)
        {
            JObject JRow = new JObject();
            List<string> missingValues = new List<string>();            
            bool addRow = this.GenerateRowForExtract(obj,missingValues, JRow, ExtractRecordMapping);
            addRow = addRow && IsValidRecord;
            AddFinalResultRow(addRow, JRow, missingValues, obj);
            IsValidRecord = addRow;
        }

        public void FormatHeader(JArray List, dynamic ChildList, bool IsGroupHeader)
        {   
            if (_mapping.DisplayHeaderRecord)
            {
                _mapping.HeaderRecords.ForEach(header =>
                {
                    if (header.IsGroupHeader == IsGroupHeader)
                    {
                        Dictionary<string, object> HeaderObject = _helper.CallRuleEngineForHeader(header, List);
                        JObject jHeader = new JObject();
                        header.HeaderFields.ForEach(field =>
                        {
                            string value = _helper.GetHeaderTrailerValuesForRow(field, _profile, List, ChildList, HeaderObject);
                            string propName = string.IsNullOrEmpty(field.Text) ? field.Key : field.Text;
                            if (!string.IsNullOrEmpty(propName))
                            {
                                jHeader.Add(propName, value);
                            }
                        });
                        jHeaderList.Add(jHeader);
                        _globals.TotalRows++;
                    }
                });
                
            }
        }

        public void FormatTrailer(JArray List, dynamic ChildList, bool IsGroupTrailor)
        {
            if (_mapping.DisplayTrailerRecord)
            {
                _mapping.TrailerRecords.ForEach(trailer =>
                {
                    if (trailer.IsGroupTrailor == IsGroupTrailor)
                    {
                        Dictionary<string, object> TrailerObject = _helper.CallRuleEngineForTrailer(trailer, List);
                        JObject jTrailer = new JObject();
                        trailer.TrailerFields.ForEach(field =>
                        {
                            string value = _helper.GetHeaderTrailerValuesForRow(field, _profile, List, ChildList, TrailerObject);
                            string propName = string.IsNullOrEmpty(field.Text) ? field.Key : field.Text;
                            if (!string.IsNullOrEmpty(propName))
                            {
                                jTrailer.Add(propName, value);
                            }
                        });

                        jTrailerList.Add(jTrailer);
                        _globals.TotalRows++;
                    }
                });

            }
        }                   
       
        public void MergeAllStrings()
        {
            if (jHeaderList.Count > 0)
            {
                jFinalList.Merge(jHeaderList);
            }
            if (jDetailList.Count > 0)
            {
                jFinalList.Merge(jDetailList);
            }
            if (jTrailerList.Count > 0)
            {
                jFinalList.Merge(jTrailerList);
            }
            jHeaderList.Clear();
            jDetailList.Clear();
            jTrailerList.Clear();
        }

        public virtual void MergeStaticHeadersWithGroupedData()
        {
            if (jHeaderList.Count > 0)
            {
                jFinalList.Merge(jHeaderList);

            }
            jHeaderList.Clear();
        }

        public virtual void MergeStaticTrailorsWithGroupedData()
        {
            if (jTrailerList.Count > 0)
            {
                jFinalList.Merge(jTrailerList);
            }
            jTrailerList.Clear();
        }

        public virtual void WriteDocument(ExportDetails exportDetails)
        {            
            if (_globals.IsAPIExport)
            {
                if (_globals.APIResponse.TryGetValue(_globals.Module, out ExtractToolResponse globalsModule))
                {
                    globalsModule.Response = jFinalList;
                }
                else
                {
                    ExtractToolResponse modelresponse = new ExtractToolResponse();
                    modelresponse.Response = jFinalList;
                    _globals.APIResponse.Add(_globals.Module, modelresponse);
                }
            }
            else
            {
                string content = JsonConvert.SerializeObject(jFinalList);
                _fileService.WriteFile(content, exportDetails);
            }
        }

        public static void DeepCopyJObjects(Dictionary<string, object> srcObj, JObject destObj)
        {
            foreach (KeyValuePair<string, object> srcKey in srcObj)
            {
                destObj.Add(srcKey.Key, srcKey.Value.ToString());
            }
        }

        private void AddFinalResultRow(bool addRow, JObject JRow, List<string> missingValues, Dictionary<string, object> obj)
        {
            if (addRow)
            {                                
                jDetailList.Add(JRow);
                _globals.TotalRows++;
            }
            else
            {
                Dictionary<string, string> primaryFieldValues = new Dictionary<string, string>();
                foreach (string primarykey in _mapping.PrimaryFields)
                {
                    primaryFieldValues.Add(primarykey, _helper.GetPrimaryFieldValue(obj, primarykey));
                }

                _helper.AddValidationLogForMissingValues(missingValues, primaryFieldValues);                
            }
        }

        private bool GenerateRowForExtract(Dictionary<string, object> obj, List<string> missingValues, JObject jRow, ExtractRecord ExtractRecordMapping)
        {
            bool addRow = true;
            bool addValue = true;
            bool isValidRecord = true;
            ExtractRecordMapping.DisplayFields.ForEach(x =>
            {
                addValue = true;
                Profile profile = null;
                var value = "";

                if (string.IsNullOrEmpty(x.Profile))
                {
                    profile = new Profile();
                    value = _helper.GetPropertryValue(obj, x, profile);
                    profile.Length = value.Length;
                }
                else if (_profile.Profiles.ContainsKey(x.Profile))
                {
                    profile = _profile.Profiles[x.Profile];
                    value = _helper.GetPropertryValue(obj, x, profile);
                }
                addRow = _helper.CheckForRequiredField(x, value, missingValues);

                if (addRow && profile != null)
                {
                    addValue = !profile.IgnoreInExtract;
                    var pvalue = _helper.ProcessProfile(profile, value);
                    value = string.IsNullOrEmpty(pvalue) ? value : pvalue;
                }

                if (addValue)
                {
                    string HeaderText = "";
                    if (_mapping.ApplyHeadingProfile)
                    {
                        HeaderText = _helper.ProcessHeaderProfile(_headers, x.Text, profile, _mapping.ApplyHeadingProfile);
                    }
                    else
                    {
                        HeaderText = _helper.ReplaceBlankWithSpace(x.Text);
                    }
                    jRow.Add(HeaderText, value);
                    _headers.Add(HeaderText);
                }
            });
            isValidRecord = _helper.IsValidRecord(obj);
            _helper.ShouldAddRow(missingValues, ref addRow, isValidRecord);

            return addRow;
        }      

    }
}
