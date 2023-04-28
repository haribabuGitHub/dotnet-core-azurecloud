using ImportTools.Interfaces;
using ImportTools.Models;

namespace ImportTools.Helpers
{
    public class Consumer
    {
        readonly IProcessFile _dependencyfile;
        readonly IInsertData _depRmx;
        readonly IValidateRecord _depIValidateRecord;
        readonly IDataVerification _depIDataVerification;

        //sbose34 added a paramter Globals class
        public Consumer(CommonService.ServiceResolver serviceAccessor, IInsertData depRmx, IValidateRecord depIValidateRecord, IDataVerification depIDataVerification, Globals Globals)
        {
            _depRmx = depRmx;
            _dependencyfile = serviceAccessor(Globals.FileFormat);
            _depIValidateRecord = depIValidateRecord;
            _depIDataVerification = depIDataVerification;
        }

        public bool ProcessData(char separator, Globals Globals)
        {
            bool result = _dependencyfile.ProcessData(separator, Globals);
            return result;
        }
        //sbose34 added a paramter Globals class
        public void ValidateData(Globals Globals)
        {
            _depIValidateRecord.ValidateData(Globals);
        }
        //sbose34 added a paramter Globals class
        public void DataVerification(Globals Globals)
        {
            _depIDataVerification.CreateJson(Globals);
        }
        //sbose34 added a paramter Globals class
        public void SaveDatatormA(Globals Globals)
        {
            _depRmx.SaveDatatormA(Globals);
        }
    }
}
