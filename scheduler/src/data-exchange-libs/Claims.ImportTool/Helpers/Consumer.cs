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

        public Consumer(Common.ServiceResolver serviceAccessor, IInsertData depRmx, IValidateRecord depIValidateRecord, IDataVerification depIDataVerification)
        {
            _depRmx = depRmx;
            _dependencyfile = serviceAccessor(Globals.FileFormat);
            _depIValidateRecord = depIValidateRecord;
            _depIDataVerification = depIDataVerification;
        }
        public void ProcessMdbData(char separator)
        {
            _dependencyfile.ProcessData(separator);
        }

        public void ProcessCsvData(char separator)
        {
            _dependencyfile.ProcessData(separator);
        }
        //sbose34 changes for pipe
        public void ProcessPipeHL(char separator)
        {
            _dependencyfile.ProcessData(separator);
        }
        //sbose34 added for PPY TEXT
        public void ProcessTextData(char separator)
        {
            _dependencyfile.ProcessData(separator);
        }
        //sbose34 added for MDBCorvel
        public void ProcessMdbCorvel(char separator)
        {
            _dependencyfile.ProcessData(separator);
        }
        //sbose34 added for PIPECorvel
        public void ProcessPIPECorvel(char separator)
        {
            _dependencyfile.ProcessData(separator);
        }
        //sbose34 added for BEAKON
        public void ProcessXML(char separator)
        {
            _dependencyfile.ProcessData(separator);
        }
        public void ValidateData()
        {
            _depIValidateRecord.ValidateData();
        }

        public void DataVerification()
        {
            _depIDataVerification.CreateJson();
        }

        public void SaveDatatormA()
        {
            _depRmx.SaveDatatormA();
        }
    }
}
