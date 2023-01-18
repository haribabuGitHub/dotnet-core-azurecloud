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
        //sbose34 added a paramter Globals class
        public void ProcessMdbData(char separator, Globals Globals)
        {
            _dependencyfile.ProcessData(separator, Globals);
        }
        //sbose34 added a paramter Globals class
        public void ProcessCsvData(char separator, Globals Globals)
        {
            _dependencyfile.ProcessData(separator, Globals);
        }
        //sbose34 changes for pipe
        //sbose34 added a paramter Globals class
        public void ProcessPipeHL(char separator, Globals Globals)
        {
            _dependencyfile.ProcessData(separator, Globals);
        }
        //sbose34 added for PPY TEXT
        //sbose34 added a paramter Globals class
        public void ProcessTextData(char separator, Globals Globals)
        {
            _dependencyfile.ProcessData(separator, Globals);
        }
        //sbose34 added for MDBCorvel
        //sbose34 added a paramter Globals class
        public void ProcessMdbCorvel(char separator, Globals Globals)
        {
            _dependencyfile.ProcessData(separator, Globals);
        }
        //sbose34 added for PIPECorvel
        //sbose34 added a paramter Globals class
        public void ProcessPIPECorvel(char separator, Globals Globals)
        {
            _dependencyfile.ProcessData(separator, Globals);
        }
        //sbose34 added for BEAKON
        //sbose34 added a paramter Globals class
        public void ProcessXML(char separator, Globals Globals)
        {
            _dependencyfile.ProcessData(separator, Globals);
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
