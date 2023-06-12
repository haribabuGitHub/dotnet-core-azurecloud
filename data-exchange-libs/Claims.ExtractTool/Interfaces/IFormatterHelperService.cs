using Claims.ExtractTool.Models;
using System.Collections.Generic;

namespace Claims.ExtractTool.Interfaces
{
    public interface IFormatterHelperService
    {
        public bool GenerateRowForExtract(Dictionary<string, object> obj, ModificationProfile _profile, List<string> _headers, List<string> missingValues, List<string> values, ExtractRecord ExtractRecordMapping);
    }
}
