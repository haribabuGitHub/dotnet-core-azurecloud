using Claims.ExtractTool.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.ExtractTool.Interfaces
{
    public interface IFormatterHelperService
    {
        public bool GenerateRowForExtract(Dictionary<string, object> obj, ModificationProfile _profile, List<string> _headers, List<string> missingValues, List<string> values);
    }
}
