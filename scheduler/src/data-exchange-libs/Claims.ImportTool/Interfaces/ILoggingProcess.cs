using ImportTools.Models;
using System.Collections.Generic;

namespace ImportTools.Interfaces
{
   public interface ILoggingProcess
    {
        void CreateLogfiles();
        void LogValidationErrorsinStaging(ImportToolDataModel importToolDataModel);
        void WriteLoginStaging(string Errs, string errortype, dynamic sourceobject);
        void LogErrorsinStaging(List<string> Errs, string errortype, dynamic sourceobject);
    }
}
