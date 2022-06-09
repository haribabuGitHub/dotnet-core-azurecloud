using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;


namespace Claims.ExtractTool.Services
{
    public class FixedLengthFormtterService : IFormatterService
    {
        private readonly Mapping _mapping;
        private readonly IHelperService _helper;
        private readonly ModificationProfile _profile;
        private readonly StringBuilder _stringBuilder;
        private readonly List<string> _headers = null;
        private readonly IFileService _fileService;
        private readonly string primaryFieldHeader;
        private string primaryFieldValue;
        private readonly StringBuilder _headerString;
        private readonly StringBuilder _trailerString;
        private readonly List<string> _headerFollowedByDetails;
        private readonly StringBuilder _allData;
        private readonly Globals Globals;
        public FixedLengthFormtterService(IOptions<Mapping> mapping, IHelperService helper, IOptions<ModificationProfile> profile, IFileService fileService, Globals globals)
        {
            _mapping = mapping.Value;
            _helper = helper;
            _profile = profile.Value;
            _fileService = fileService;            
            _stringBuilder = new StringBuilder();
            _headerString = new StringBuilder();
            _trailerString = new StringBuilder();
            _allData = new StringBuilder();
            _headerFollowedByDetails = new List<string>();
            Globals = globals;        
            if (string.IsNullOrEmpty(_mapping.JoinCharactor)) {
                _mapping.JoinCharactor = "";
            }

            if (_mapping.DisplayColumnHeads)
            {
                _headers = _mapping.DisplayFields.Select(x => x.Text).ToList();                
            }
            primaryFieldHeader = _mapping.DisplayFields.Where(x => x.IsPrimaryField).Select(x => x.Text).FirstOrDefault().ToString();           
        }
        public void FormatDocument(Dictionary<string,object> obj ,ref bool IsValidRecord)
        {
            List<string> values = new List<string>();
            List<string> missingValues = new List<string>();
            primaryFieldValue = _helper.GetPrimaryFieldValue(obj, primaryFieldHeader);
            bool addRow = _helper.GenerateRowForExtract(obj, _profile, _headers, missingValues, values);
            AddFinalResultRow(addRow, values, missingValues);
            IsValidRecord = addRow;
        }
        public void FormatDocument(JObject obj)
        {
            //will be removed later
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
                        List<string> values = new List<string>();
                        trailer.TrailerFields.ForEach(field =>
                        {
                            string value = _helper.GetHeaderTrailerValuesForRow(field, _profile, List, TrailerObject);
                            values.Add(value);
                        });

                        AddTrailerRow(values);
                    }
                });
               
            }
        }

        public void FormatTrailer(JArray List)
        {
            //will implement later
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
                        List<string> values = new List<string>();
                        header.HeaderFields.ForEach(field =>
                        {
                            string value = _helper.GetHeaderTrailerValuesForRow(field, _profile, List, HeaderObject);
                            values.Add(value);
                        });
                        AddHeaderRow(values);
                    }
                });                
            }
        }
        public void FormatHeader(JArray List)
        {
            //will implement later
        }
        public void MergeAllStrings()
        {
            if (_allData.Length > 0)
            {
                _allData.AppendLine();
            }
            if (_headerString.Length > 0)
            {
                _allData.AppendJoin(_mapping.JoinCharactor, _headerString);
            }
            if (_stringBuilder.Length > 0)
            {
                if (_allData.Length > 0 && _headerString.Length > 0)
                {
                    _allData.AppendLine();
                }
                _allData.AppendJoin(_mapping.JoinCharactor, _stringBuilder);                
            }
            if (_trailerString.Length > 0)
            {
                if (_allData.Length > 0)
                {
                    _allData.AppendLine();
                }
                _allData.AppendJoin(_mapping.JoinCharactor, _trailerString);
            }
            _headerString.Clear();
            _stringBuilder.Clear();
            _trailerString.Clear();
        }

        public void MergeStaticHeadersWithGroupedData()
        {
            if (_headerString.Length > 0)
            {
                _allData.Insert(0, Environment.NewLine);//prepand
                _allData.Insert(0, _headerString);//prepand

            }
            _headerString.Clear();
        }

        public void MergeStaticTrailorsWithGroupedData()
        {
            if (_trailerString.Length > 0)
            {
                if (_allData.Length > 0)
                {
                    _allData.AppendLine();
                }
                _allData.AppendJoin(_mapping.JoinCharactor, _trailerString);
            }
            _trailerString.Clear();
        }

        public void WriteDocument(string content = "")
        {
            if (_headers != null && _mapping.DisplayColumnHeads)
            {
                _allData.AppendJoin(_mapping.JoinCharactor, _headers);
                _allData.AppendLine();
            }           
            _fileService.WriteFile(_allData.ToString());
        }

        private void AddFinalResultRow(bool addRow, List<string> values, List<string> missingValues)
        {
            if (addRow)
            {
                if (_stringBuilder.Length > 0)
                {
                    _stringBuilder.AppendLine();
                }
                _stringBuilder.AppendJoin(_mapping.JoinCharactor, values); 
                Globals.TotalRows++;
            }
            else
            {
                _helper.AddLog(missingValues, primaryFieldHeader, primaryFieldValue);
            }            
        }
        private void AddHeaderRow(List<string> values)
        {
            if (!string.IsNullOrEmpty(_headerString.ToString()))
            {
                _headerString.AppendLine();
            }
            _headerString.AppendJoin(_mapping.JoinCharactor, values);            
            Globals.TotalRows++;
        }

        public void MergeHeader()
        {
            var finalSb = new StringBuilder();
            if (_headerString != null && _mapping.DisplayHeaderRecord)
            {
                finalSb.AppendJoin(_mapping.JoinCharactor, _headerString);
                finalSb.AppendLine();
                finalSb.AppendJoin(_mapping.JoinCharactor, _stringBuilder);
            }
            _headerFollowedByDetails.Add(finalSb.ToString());
            _stringBuilder.Clear();
            _headerString.Clear();
        }

        private void AddTrailerRow(List<string> values)
        {
            if (!string.IsNullOrEmpty(_trailerString.ToString()))
            {
                _trailerString.AppendLine();
            }
            _trailerString.AppendJoin(_mapping.JoinCharactor, values);            
            Globals.TotalRows++;
        }
        public void MergeTrailer()
        {
            if (_trailerString != null && _mapping.DisplayTrailerRecord)
            {
                _stringBuilder.AppendJoin(_mapping.JoinCharactor, _trailerString);
                _stringBuilder.AppendLine();
                _trailerString.Clear();
            }
        }       

    }
}
