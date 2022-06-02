using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace Claims.ExtractTool.Interfaces
{
    public interface IFormatterService
    {
        void FormatDocument(JObject obj);
        void FormatDocument(Dictionary<string,object> obj , ref bool IsValidRecord);        
        void FormatTrailer(JArray List);
        public void FormatTrailer(JArray List, bool IsGroupTrailor);
        void FormatHeader(JArray List);
        public void FormatHeader(JArray List, bool IsGroupHeader);
        void WriteDocument(string content = "");
        void MergeHeader();
        void MergeTrailer();
        void MergeAllStrings();
        void MergeStaticHeadersWithGroupedData();

        void MergeStaticTrailorsWithGroupedData();
    }
}
