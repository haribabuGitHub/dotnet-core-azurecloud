using System.Collections.Generic;
using Claims.ExtractTool.Models;
using Newtonsoft.Json.Linq;

namespace Claims.ExtractTool.Interfaces
{
    public interface IFormatterService
    {        
        void FormatDocument(Dictionary<string,object> obj , ref bool IsValidRecord, ExtractRecord ExtractRecordMapping);        
        void FormatTrailer(JArray List, dynamic ChildList, bool IsGroupTrailor);        
        void FormatHeader(JArray List, dynamic ChildList, bool IsGroupHeader);
        void WriteDocument(ExportDetails exportDetails);
        void MergeAllStrings();
        void MergeStaticHeadersWithGroupedData();
        void MergeStaticTrailorsWithGroupedData();
    }
}
