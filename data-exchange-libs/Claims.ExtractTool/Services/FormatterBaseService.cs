using System;
using System.Collections.Generic;
using System.Text;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace Claims.ExtractTool.Services
{
    public class FormatterBaseService : IFormatterService
    {
        private readonly Mapping _mapping;
        private readonly IHelperService _helper;
        private readonly IFormatterHelperService _formatterhelper;
        private readonly ModificationProfile _profile;
        private readonly StringBuilder _stringBuilder;
        private readonly List<string> _headers = null;
        private readonly IFileService _fileService;       
        private readonly StringBuilder _headerString;
        private readonly StringBuilder _trailerString;
        private readonly StringBuilder _allData;
        private readonly Globals Globals;        
      

        /// <summary>
        /// FormatterBaseService is basically a base implementation for FIXED Length and CSV file formats. all methods are same for both the 
        /// service except the join chanracter and the file extention. So we created a common base implementation for both of these file formats.
        /// </summary>
        /// <param name="mapping">Mapping Object.</param>
        /// <param name="claimService">Asusre Claim Service.</param>
        /// <param name="logService">Log Service.</param>
        /// <param name="profile">Profiles.</param>
        /// <param name="fileService">File Service.</param>
        /// <param name="globals">Globals Instance.</param>
        /// <param name="exportType">Export Type Enum (FIXEDLENGTH or CSV)</param>    
        public FormatterBaseService(Mapping mapping, IHelperService helper, IAssureClaimsService claimService, LogService logService, IOptions<ModificationProfile> profile, IFileService fileService, Globals globals)
        {            
            _mapping = mapping;
            _formatterhelper = new FormatterHelperService(helper, mapping);
            _helper = helper; 
            _profile = profile.Value;
            _fileService = fileService;
            _stringBuilder = new StringBuilder();
            _headerString = new StringBuilder();
            _trailerString = new StringBuilder();
            _allData = new StringBuilder();
            _headers = new List<string>();
            Globals = globals;
           
            if (string.IsNullOrEmpty(_mapping.JoinCharactor))
            {
                _mapping.JoinCharactor = "";
            }            
        }
        public virtual void FormatDocument(Dictionary<string, object> obj, ref bool IsValidRecord, ExtractRecord ExtractRecordMapping)
        {
            List<string> values = new List<string>();
            List<string> missingValues = new List<string>();            
            bool addRow = _formatterhelper.GenerateRowForExtract(obj, _profile, _headers, missingValues, values, ExtractRecordMapping);
            addRow = addRow && IsValidRecord;
            AddFinalResultRow(addRow, values, missingValues, obj);
            IsValidRecord = addRow;
        }
        
        public virtual void FormatTrailer(JArray List, dynamic ChildList, bool IsGroupTrailor)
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
                            string value = _helper.GetHeaderTrailerValuesForRow(field, _profile, List, ChildList, TrailerObject);
                            values.Add(value);
                        });

                        AddTrailerRow(values);
                    }
                });

            }
        }
        
        public virtual void FormatHeader(JArray List, dynamic ChildList, bool IsGroupHeader)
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
                            string value = _helper.GetHeaderTrailerValuesForRow(field, _profile, List, ChildList, HeaderObject);
                            values.Add(value);
                        });
                        AddHeaderRow(values);
                    }
                });
            }
        }
       
        public virtual void MergeAllStrings()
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

        public virtual void MergeStaticHeadersWithGroupedData()
        {
            if (_headerString.Length > 0)
            {
                _allData.Insert(0, Environment.NewLine);//prepand
                _allData.Insert(0, _headerString);//prepand

            }
            _headerString.Clear();
        }

        public virtual void MergeStaticTrailorsWithGroupedData()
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

        public virtual void WriteDocument(ExportDetails exportDetails)
        {            
            if (_headers != null && _mapping.DisplayColumnHeads)
            {
                StringBuilder sbHeadings = new StringBuilder();
                if (!string.IsNullOrEmpty(_mapping.HeadingJoinCharactor))
                {
                    sbHeadings.AppendJoin(_mapping.HeadingJoinCharactor, _headers);
                }
                else
                {
                    sbHeadings.AppendJoin(_mapping.JoinCharactor, _headers);
                }
                _allData.Insert(0, Environment.NewLine);//prepand                                                        
                _allData.Insert(0, sbHeadings.ToString());
            }
            if (Globals.IsAPIExport)
            {
                if (Globals.APIResponse.TryGetValue(Globals.Module, out ExtractToolResponse GlobalsModule))
                {
                    GlobalsModule.Response = _allData;
                }
                else
                {
                    ExtractToolResponse modelresponse = new ExtractToolResponse();
                    modelresponse.Response = _allData;
                    Globals.APIResponse.Add(Globals.Module, modelresponse);
                }
            }
			else
			{
            _fileService.WriteFile(_allData.ToString(), exportDetails);
			}
        }

        private void AddFinalResultRow(bool addRow, List<string> values, List<string> missingValues, Dictionary<string, object> obj)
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
                Dictionary<string, string> primaryFieldValues = new Dictionary<string, string>();
                foreach(string primarykey in _mapping.PrimaryFields)
                {                    
                    primaryFieldValues.Add(primarykey, _helper.GetPrimaryFieldValue(obj, primarykey));
                }
                
                _helper.AddValidationLogForMissingValues(missingValues, primaryFieldValues);                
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
        private void AddTrailerRow(List<string> values)
        {
            if (!string.IsNullOrEmpty(_trailerString.ToString()))
            {
                _trailerString.AppendLine();
            }
            _trailerString.AppendJoin(_mapping.JoinCharactor, values);
            Globals.TotalRows++;
        }

    }
}
