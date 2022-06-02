using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.ExtractTool.Interfaces
{
    public interface ICommon
    {
        public string GetProcessLogFilePath();
        public string GetValidationLogFilePath();
        public string GetExtractResultFilePath();
        public void AttachTMfiles();
        public dynamic CallAPI(string sUrl, string methodtype, dynamic inputobject);
    }
}
