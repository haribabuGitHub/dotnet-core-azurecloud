using ImportTools.Models;
using System.Collections.Generic;

namespace ImportTools.Interfaces
{
   public interface ILoggingProcess
    {
        //sbose34 added a parameter of Globals class object
        void CreateLogfiles(Globals Globals);
        void LogValidationErrorsinStaging(ImportToolDataModel importToolDataModel, Globals Globals);
        void WriteLoginStaging(string Errs, string errortype, dynamic sourceobject, Globals Globals,string fieldname,string srecordname);
        void LogErrorsinStaging(List<string> Errs, string errortype, dynamic sourceobject, Globals Globals, string fieldname, string srecordname);
    }
}
