using ImportTools.Models;
using System.Collections.Generic;

namespace ImportTools.Interfaces
{
   public interface IdatabaseCommonLayer
    {
        List<ImportToolDataModel> GetDataValidationRecordsSilentMode();
        bool ValidateParallelRecord(ImportToolDataModel importToolDataModel);
        bool VerifyValidMachineId(string idvalue);
        List<ImportToolDataModel> GetDataValidationRecords();
        void SaveJsonInStagingDb(string outputJson);
        void ReplaceCollection(ImportToolDataModel importModel);
        List<ImportToolDataModel> GetRecordsforDataVerification();
        List<ProcessLogObject> SelectProcessLog(string collectionname);
        List<ImportToolDataModel> GetStagingRecordsForJobId();
        void DeleteFromStaging(string collectionname);
        bool VerifyImportMachineId(string idvalue);
        List<ImportToolDataModel> GetValidRecordsforDataImport();
        bool ImportParallelRecord(ImportToolDataModel importToolDataModel);
        void SaveerrorJsonToDatabase(string outputJson, string errorType);
        List<StagingErrorJson> SelectStagingErrorJsonLog(string collectionname);

    }
}
