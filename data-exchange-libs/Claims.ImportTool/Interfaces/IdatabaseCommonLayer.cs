using ImportTools.Models;
using System.Collections.Generic;

namespace ImportTools.Interfaces
{
   public interface IdatabaseCommonLayer
    {
        //sbose34 added a parameter of Globals class object
        List<ImportToolDataModel> GetDataValidationRecordsSilentMode(Globals Globals);
        bool ValidateParallelRecord(ImportToolDataModel importToolDataModel, Globals Globals);
        bool VerifyValidMachineId(string idvalue, Globals Globals);
        List<ImportToolDataModel> GetDataValidationRecords(Globals Globals);
        void SaveJsonInStagingDb(string outputJson, Globals Globals, Dictionary<string,dynamic> dict);
        void ReplaceCollection(ImportToolDataModel importModel, Globals Globals);
        List<ImportToolDataModel> GetRecordsforDataVerification(Globals Globals);
        List<ProcessLogObject> SelectProcessLog(string collectionname, Globals Globals);
        List<ImportToolDataModel> GetStagingRecordsForJobId(Globals Globals);
        void DeleteFromStaging(string collectionname, Globals Globals);
        bool VerifyImportMachineId(string idvalue, Globals Globals);
        List<ImportToolDataModel> GetValidRecordsforDataImport(Globals Globals);
        bool ImportParallelRecord(ImportToolDataModel importToolDataModel, Globals Globals);
        void SaveerrorJsonToDatabase(string outputJson, string errorType, Globals Globals);
        List<StagingErrorJson> SelectStagingErrorJsonLog(string collectionname, Globals Globals);

    }
}
