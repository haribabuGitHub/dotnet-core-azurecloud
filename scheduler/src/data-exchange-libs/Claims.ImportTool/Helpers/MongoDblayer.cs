using ImportTools.Interfaces;
using ImportTools.Models;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace ImportTools.Helpers
{
    public class MongoDblayer : IdatabaseCommonLayer
    {

        private readonly MongoDbHelper<ImportToolDataModel> ImportToolDataModelmongoDbHelper = null;
        private readonly MongoDbHelper<ProcessLogObject> ProcessLogObjectmongoDbHelper = null;
        private readonly MongoDbHelper<StagingErrorJson> MongoErrorJsonmongoDbHelper = null;
        public MongoDblayer()
        {
            MongoErrorJsonmongoDbHelper = new MongoDbHelper<StagingErrorJson>(Globals.StagingConnectionString, Globals.StagingDatabaseName);
            ProcessLogObjectmongoDbHelper = new MongoDbHelper<ProcessLogObject>(Globals.StagingConnectionString, Globals.StagingDatabaseName);
            ImportToolDataModelmongoDbHelper = new MongoDbHelper<ImportToolDataModel>(Globals.StagingConnectionString, Globals.StagingDatabaseName);
        }

        // <summary>
        // Save json to Mongo Db
        // </summary>


        public StagingErrorJson ConvertBsonToErrorObject(BsonDocument bsonDocument)
        {
            var dotNetObj = BsonTypeMapper.MapToDotNetValue(bsonDocument);
            string json = System.Text.Json.JsonSerializer.Serialize(dotNetObj);
            StagingErrorJson MongoErrorJson = Newtonsoft.Json.JsonConvert.DeserializeObject<StagingErrorJson>(json);
            return MongoErrorJson;
        }
        public ProcessLogObject ConvertBsonToLogObject(BsonDocument bsonDocument)
        {
            var dotNetObj = BsonTypeMapper.MapToDotNetValue(bsonDocument);
            string json = System.Text.Json.JsonSerializer.Serialize(dotNetObj);
            ProcessLogObject ProcessLogObject = Newtonsoft.Json.JsonConvert.DeserializeObject<ProcessLogObject>(json);
            return ProcessLogObject;
        }
        public List<ImportToolDataModel> GetValidRecordsforDataImport()
        {

            Expression<Func<ImportToolDataModel, bool>> predicate = null;
            if (Globals.ImportTaskSpecific && Globals.JobId > 0)
            {
                predicate = x => x.ClaimsDsnName == Globals.DSNName && x.ClientId == Globals.ClientId && x.IsValidObject && x.ValidationDone && !x.RecordImported && !x.ImportError && !x.ImportWarning && (string.IsNullOrEmpty(x.ClaimsRefId) || x.ClaimsRefId == "0") && x.JobId == Globals.JobId && !x.IsImporting;
            }
            else if (Globals.IsSilentmode)
            {
                predicate = x => x.ClaimsDsnName == Globals.DSNName && x.ClientId == Globals.ClientId && x.IsValidObject && x.ValidationDone && !x.RecordImported && !x.ImportError && !x.ImportWarning && (string.IsNullOrEmpty(x.ClaimsRefId) || x.ClaimsRefId == "0") && x.JobId == Globals.JobId && !x.IsImporting && x.ValidatingMachineId == Common.GetLocalIPAddress();
            }
            else
            {
                predicate = x => x.ClaimsDsnName == Globals.DSNName && x.ClientId == Globals.ClientId && x.IsValidObject && x.ValidationDone && !x.RecordImported && !x.ImportError && !x.ImportWarning && (string.IsNullOrEmpty(x.ClaimsRefId) || x.ClaimsRefId == "0") && !x.IsImporting;
            }

            List<ImportToolDataModel> validrecords = ImportToolDataModelmongoDbHelper.GetRecords(Globals.ImportType, predicate);



            return validrecords;
        }

        public ImportToolDataModel GetValidRecordforDataImport()
        {
            List<ImportToolDataModel> validrecords = GetValidRecordsforDataImport();

            ImportToolDataModel ImportToolDataModel = null;

            if ((validrecords != null) && (validrecords.Count > 0))
            {
                Random random = new Random();
                int irandom = 1;
                if (validrecords.Count > 1)
                {
                    irandom = random.Next(1, validrecords.Count);
                }

                ImportToolDataModel = validrecords[irandom - 1];
                ImportToolDataModel.IsImporting = true;
                ImportToolDataModel.ImportingMachineId = Common.GetLocalIPAddress();

                ImportToolDataModelmongoDbHelper.UpdateRecord(Globals.ImportType, x => x.Id == ImportToolDataModel.Id, ImportToolDataModel);
            }


            return ImportToolDataModel;
        }
        public ImportToolDataModel GetRecordforDataValidation()
        {
            List<ImportToolDataModel> validrecords = null;
            ImportToolDataModel validarecord = null;
            validrecords = GetDataValidationRecords();
            if ((validrecords != null) && (validrecords.Count > 0))
            {
                Random random = new Random();
                int irandom = 1;
                if (validrecords.Count > 1)
                {
                    irandom = random.Next(1, validrecords.Count);
                }

                validarecord = validrecords[irandom - 1];
                validarecord.IsValidating = true;
                validarecord.ValidatingMachineId = Common.GetLocalIPAddress();
                this.ImportToolDataModelmongoDbHelper.UpdateRecord(Globals.ImportType, x => x.Id == validarecord.Id, validarecord);
            }
            return validarecord;
        }

        public bool ValidateParallelRecord(ImportToolDataModel importToolDataModel)
        {
            importToolDataModel.IsValidating = true;
            importToolDataModel.ValidatingMachineId = Common.GetLocalIPAddress();
            return this.ImportToolDataModelmongoDbHelper.UpdateRecord(Globals.ImportType, x => x.Id == importToolDataModel.Id && !x.IsValidating, importToolDataModel);
        }
        public bool ImportParallelRecord(ImportToolDataModel importToolDataModel)
        {
            importToolDataModel.IsImporting = true;
            importToolDataModel.ImportingMachineId = Common.GetLocalIPAddress();
            return ImportToolDataModelmongoDbHelper.UpdateRecord(Globals.ImportType, x => x.Id == importToolDataModel.Id && !x.IsImporting, importToolDataModel);
        }
        public List<ImportToolDataModel> GetDataValidationRecords()
        {
            List<ImportToolDataModel> validrecords = null;





            Expression<Func<ImportToolDataModel, bool>> predicate = null;
            if (Globals.ImportTaskSpecific && Globals.JobId > 0)
            {
                predicate = x => x.ClaimsDsnName == Globals.DSNName && x.ClientId == Globals.ClientId && !x.IsValidating && x.JobId == Globals.JobId;
            }
            else
            {
                predicate = x => x.ClaimsDsnName == Globals.DSNName && x.ClientId == Globals.ClientId && !x.IsValidating;
            }

            validrecords = this.ImportToolDataModelmongoDbHelper.GetRecords(Globals.ImportType, predicate);

            return validrecords;
        }
        public List<ImportToolDataModel> GetDataValidationRecordsSilentMode()
        {
            List<ImportToolDataModel> validrecords = null;





            Expression<Func<ImportToolDataModel, bool>> predicate = null;
            if (Globals.ImportTaskSpecific && Globals.JobId > 0)
            {
                predicate = x => x.ClaimsDsnName == Globals.DSNName && x.ClientId == Globals.ClientId && !x.IsValidating && x.JobId == Globals.JobId;
            }
            else
            {
                predicate = x => x.ClaimsDsnName == Globals.DSNName && x.ClientId == Globals.ClientId && !x.IsValidating;
            }

            validrecords = this.ImportToolDataModelmongoDbHelper.GetRecords(Globals.ImportType, predicate, true);

            return validrecords;
        }

        public List<ImportToolDataModel> GetRecordsforDataVerification()
        {
            List<ImportToolDataModel> validrecords = null;


            Expression<Func<ImportToolDataModel, bool>> predicate = null;

            predicate = x => x.ClaimsDsnName == Globals.DSNName && x.ClientId == Globals.ClientId && !x.IsValidating && x.JobId == 0 && x.Revalidate;

            validrecords = this.ImportToolDataModelmongoDbHelper.GetRecords(Globals.ImportType, predicate);

            return validrecords;
        }
        public void ReplaceCollection(ImportToolDataModel importModel)
        {
            this.ImportToolDataModelmongoDbHelper.UpdateRecord(Globals.ImportType, x => x.Id == importModel.Id, importModel);
        }

        public ImportToolDataModel GetRecordFromIdValue(string idvalue, string machineidentifier)
        {
            List<ImportToolDataModel> validrecords = null;
            validrecords = new List<ImportToolDataModel>();

            switch (machineidentifier.ToUpper())
            {
                case "VALIDATINGMACHINEID":

                    validrecords = this.ImportToolDataModelmongoDbHelper.GetRecords(Globals.ImportType, x => x.Id == idvalue && x.ValidatingMachineId == Common.GetLocalIPAddress());

                    break;
                case "IMPORTINGMACHINEID":

                    validrecords = this.ImportToolDataModelmongoDbHelper.GetRecords(Globals.ImportType, x => x.Id == idvalue && x.ImportingMachineId == Common.GetLocalIPAddress());

                    break;

            }


            if ((validrecords != null) && (validrecords.Count > 0))
            {
                return validrecords[0];

            }
            return null;
        }
        public bool VerifyValidMachineId(string idvalue)
        {
            ImportToolDataModel importToolDataModel = GetRecordFromIdValue(idvalue, "validatingmachineid");

            if (importToolDataModel != null)
            {
                return true;
            }
            return false;
        }
        public bool VerifyImportMachineId(string idvalue)
        {
            ImportToolDataModel importToolDataModel = GetRecordFromIdValue(idvalue, "importingmachineid");

            if (importToolDataModel != null)
            {
                return true;
            }
            return false;
        }


        private IMongoDatabase GetMongoConnection()
        {
            try
            {
                IMongoDatabase _database = null;
                var client = new MongoClient(Globals.StagingConnectionString);

                _database = client.GetDatabase(Globals.StagingDatabaseName);
                return _database;
            }
            catch (Exception ex)
            {

                LoggingProcess.ProcessLogger(ex.Message, (int)LoggingProcess.LogType.Error);
                throw;
            }
        }

        public void SaveJsonInStagingDb(string outputJson)
        {
            IMongoDatabase _database;
            try
            {
                _database = this.GetMongoConnection();
                BsonDocument document = BsonDocument.Parse(outputJson);

                var authColl = _database.GetCollection<BsonDocument>(Globals.ImportType);
                if (!Globals.IndexCreated)
                {
                    var keys = Builders<BsonDocument>.IndexKeys.Ascending("ClaimsDsnName").Ascending("ClientId").Ascending("IsValidObject").Ascending("IsValidating")
                        .Ascending("ValidationDone");
                    var model = new CreateIndexModel<BsonDocument>(keys);

                    authColl.Indexes.CreateOne(model);
                    Globals.IndexCreated = true;

                    keys = Builders<BsonDocument>.IndexKeys.Ascending("ClaimsDsnName").Ascending("ClientId").Ascending("IsImporting").Ascending("IsValidObject")
                        .Ascending("RecordImported");
                    model = new CreateIndexModel<BsonDocument>(keys);
                    authColl.Indexes.CreateOne(model);
                }
                authColl.InsertOne(document);

            }
            catch (Exception ex)
            {

                LoggingProcess.ProcessLogger(ex.Message, (int)LoggingProcess.LogType.Error);
                throw;
            }
        }

        public void SaveerrorJsonToDatabase(string outputJson, string errorType)
        {
            IMongoDatabase _database;
            try
            {
                _database = this.GetMongoConnection();
                BsonDocument document = BsonDocument.Parse(outputJson);
                var authColl = _database.GetCollection<BsonDocument>(errorType);
                authColl.InsertOne(document);

            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(ex.Message, (int)LoggingProcess.LogType.Error);

                throw;
            }
        }

        public List<ProcessLogObject> SelectProcessLog(string collectionname)
        {
            List<ProcessLogObject> validrecords = null;


            validrecords = this.ProcessLogObjectmongoDbHelper.GetRecords(collectionname, x => x.Jobid == Globals.JobId);
            return validrecords;
        }
        public List<StagingErrorJson> SelectStagingErrorJsonLog(string collectionname)
        {
            List<StagingErrorJson> validrecords;
            validrecords = this.MongoErrorJsonmongoDbHelper.GetRecords(collectionname, x => x.Jobid == Globals.JobId);
            return validrecords;
        }
        public void DeleteFromStaging(string collectionname)
        {
            this.ProcessLogObjectmongoDbHelper.DeleteManyRecord(collectionname, x => x.Jobid == Globals.JobId);
        }

        public List<ImportToolDataModel> GetStagingRecordsForJobId()
        {

            return this.ImportToolDataModelmongoDbHelper.GetRecords(Globals.ImportType, x => x.JobId == Globals.JobId);

        }

    }
}
