using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claims.ExtractTool.Services
{
    public class JsonFormatterService : IFormatterService
    {
        private readonly Mapping _mapping;
        private readonly IHelperService _helper;
        private readonly ModificationProfile _profile;        
        private readonly List<string> _headers = null;
        private readonly IFileService _fileService;
        private readonly string primaryFieldHeader;
        private readonly JArray jHeaderList;
        private readonly JArray jDetailList;
        private readonly JArray jTrailerList;
        private readonly JArray jFinalList;  
        private readonly Globals _globals;

        public JsonFormatterService(IOptions<Mapping> mapping, IHelperService helper, IOptions<ModificationProfile> profile, IFileService fileService, Globals globals)
        {
            _mapping = mapping.Value;
            _helper = helper;
            _profile = profile.Value;
            _fileService = fileService;
            _globals = globals;
            primaryFieldHeader = _mapping.DisplayFields.Where(x => x.IsPrimaryField).Select(x => x.Text).FirstOrDefault().ToString();
            jHeaderList = new JArray();
            jDetailList = new JArray();
            jTrailerList = new JArray();
            jFinalList = new JArray();
        }

        public void FormatDocument(Dictionary<string, object> obj, ref bool IsValidRecord)
        {
            List<string> values = new List<string>();
            List<string> missingValues = new List<string>();
            string primaryFieldValue = _helper.GetPrimaryFieldValue(obj, primaryFieldHeader);
            bool addRow = _helper.GenerateRowForExtract(obj, _profile, _headers, missingValues, values);
            AddFinalResultRow(addRow, obj, missingValues, primaryFieldValue);
            IsValidRecord = addRow;
        }

        public void FormatHeader(JArray List, bool IsGroupHeader)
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
                            string value = _helper.GetHeaderTrailerValuesForRow(field, _profile, List, HeaderObject);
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

        public void FormatTrailer(JArray List, bool IsGroupTrailor)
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
                            string value = _helper.GetHeaderTrailerValuesForRow(field, _profile, List, TrailerObject);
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

        public void WriteDocument(string content = "")
        {
            content = JsonConvert.SerializeObject(jFinalList);            
            _fileService.WriteFile(content);
        }

        private void AddFinalResultRow(bool addRow, Dictionary<string, object> obj, List<string> missingValues, string primaryFieldValue)
        {
            if (addRow)
            {
                JObject jObj = new JObject();
                _helper.DeepCopyJObjects(obj, jObj);
                jDetailList.Add(jObj);
                _globals.TotalRows++;
            }
            else
            {
                _helper.AddLog(missingValues, primaryFieldHeader, primaryFieldValue);
            }
        }
    }
}
