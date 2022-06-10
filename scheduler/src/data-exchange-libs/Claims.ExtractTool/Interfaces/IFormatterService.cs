using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace Claims.ExtractTool.Interfaces
{
    public interface IFormatterService
    {        
        void FormatDocument(Dictionary<string,object> obj , ref bool IsValidRecord);        
        public void FormatTrailer(JArray List, bool IsGroupTrailor);        
        public void FormatHeader(JArray List, bool IsGroupHeader);
        void WriteDocument(string content = "");
        void MergeAllStrings();
        void MergeStaticHeadersWithGroupedData();

        void MergeStaticTrailorsWithGroupedData();
    }
}
