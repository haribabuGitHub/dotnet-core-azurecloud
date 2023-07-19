using Claims.Common;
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

        //sbose34 added a paramter Globals class 
        public MongoDblayer(Globals Globals)
        {
            MongoErrorJsonmongoDbHelper = new MongoDbHelper<StagingErrorJson>(Globals.StagingConnectionString, Globals.StagingDatabaseName);
            ProcessLogObjectmongoDbHelper = new MongoDbHelper<ProcessLogObject>(Globals.StagingConnectionString, Globals.StagingDatabaseName);
            ImportToolDataModelmongoDbHelper = new MongoDbHelper<ImportToolDataModel>(Globals.StagingConnectionString, Globals.StagingDatabaseName);
        }

        // <summary>
        // Save json to Mongo Db
        // </summary>


        public static StagingErrorJson ConvertBsonToErrorObject(BsonDocument bsonDocument)
        {
            var dotNetObj = BsonTypeMapper.MapToDotNetValue(bsonDocument);
            string json = System.Text.Json.JsonSerializer.Serialize(dotNetObj);
            StagingErrorJson MongoErrorJson = Newtonsoft.Json.JsonConvert.DeserializeObject<StagingErrorJson>(json);
            return MongoErrorJson;
        }
        public static ProcessLogObject ConvertBsonToLogObject(BsonDocument bsonDocument)
        {
            var dotNetObj = BsonTypeMapper.MapToDotNetValue(bsonDocument);
            string json = System.Text.Json.JsonSerializer.Serialize(dotNetObj);
            ProcessLogObject ProcessLogObject = Newtonsoft.Json.JsonConvert.DeserializeObject<ProcessLogObject>(json);
            return ProcessLogObject;
        }
        //sbose34 added a paramter Globals class 
        public List<ImportToolDataModel> GetValidRecordsforDataImport(Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            Expression<Func<ImportToolDataModel, bool>> predicate = null;
            if (Globals.ImportTaskSpecific && Globals.JobId > 0)
            {
                predicate = x => x.ClaimsDsnName == Globals.DSNName && x.ClientId == Globals.ClientId && x.IsValidObject && x.ValidationDone && !x.RecordImported && !x.ImportError && !x.ImportWarning && (string.IsNullOrEmpty(x.ClaimsRefId) || x.ClaimsRefId == "0") && x.JobId == Globals.JobId && !x.IsImporting;
            }
            else if (Globals.IsSilentmode)
            {
                predicate = x => x.ClaimsDsnName == Globals.DSNName && x.ClientId == Globals.ClientId && x.IsValidObject && x.ValidationDone && !x.RecordImported && !x.ImportError && !x.ImportWarning && (string.IsNullOrEmpty(x.ClaimsRefId) || x.ClaimsRefId == "0") && x.JobId == Globals.JobId && !x.IsImporting && x.ValidatingMachineId == CommonService.GetLocalIPAddress();
            }
            else
            {
                predicate = x => x.ClaimsDsnName == Globals.DSNName && x.ClientId == Globals.ClientId && x.IsValidObject && x.ValidationDone && !x.RecordImported && !x.ImportError && !x.ImportWarning && (string.IsNullOrEmpty(x.ClaimsRefId) || x.ClaimsRefId == "0") && !x.IsImporting;
            }

            List<ImportToolDataModel> validrecords = ImportToolDataModelmongoDbHelper.GetRecords(Globals.ImportType, predicate);



            return validrecords;
        }

        //sbose34 added a paramter Globals class 
        public ImportToolDataModel GetValidRecordforDataImport(Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            List<ImportToolDataModel> validrecords = GetValidRecordsforDataImport(Globals);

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
                ImportToolDataModel.ImportingMachineId = CommonService.GetLocalIPAddress();

                ImportToolDataModelmongoDbHelper.UpdateRecord(Globals.ImportType, x => x.Id == ImportToolDataModel.Id, ImportToolDataModel);
            }


            return ImportToolDataModel;
        }

        public ImportToolDataModel GetRecordforDataValidation(Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            List<ImportToolDataModel> validrecords = null;
            ImportToolDataModel validarecord = null;
            validrecords = GetDataValidationRecords(Globals);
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
                validarecord.ValidatingMachineId = CommonService.GetLocalIPAddress();
                this.ImportToolDataModelmongoDbHelper.UpdateRecord(Globals.ImportType, x => x.Id == validarecord.Id, validarecord);
            }
            return validarecord;
        }


        public bool ValidateParallelRecord(ImportToolDataModel importToolDataModel, Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            importToolDataModel.IsValidating = true;
            importToolDataModel.ValidatingMachineId = CommonService.GetLocalIPAddress();
            return this.ImportToolDataModelmongoDbHelper.UpdateRecord(Globals.ImportType, x => x.Id == importToolDataModel.Id && !x.IsValidating, importToolDataModel);
        }

        public bool ImportParallelRecord(ImportToolDataModel importToolDataModel, Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            importToolDataModel.IsImporting = true;
            importToolDataModel.ImportingMachineId = CommonService.GetLocalIPAddress();
            return ImportToolDataModelmongoDbHelper.UpdateRecord(Globals.ImportType, x => x.Id == importToolDataModel.Id && !x.IsImporting, importToolDataModel);
        }

        public List<ImportToolDataModel> GetDataValidationRecords(Globals Globals)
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

        public List<ImportToolDataModel> GetDataValidationRecordsSilentMode(Globals Globals)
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

        public List<ImportToolDataModel> GetRecordsforDataVerification(Globals Globals)
        {
            List<ImportToolDataModel> validrecords = null;


            Expression<Func<ImportToolDataModel, bool>> predicate = null;

            predicate = x => x.ClaimsDsnName == Globals.DSNName && x.ClientId == Globals.ClientId && !x.IsValidating && x.JobId == 0 && x.Revalidate;

            validrecords = this.ImportToolDataModelmongoDbHelper.GetRecords(Globals.ImportType, predicate);

            return validrecords;
        }

        public void ReplaceCollection(ImportToolDataModel importModel, Globals Globals)
        {
            this.ImportToolDataModelmongoDbHelper.UpdateRecord(Globals.ImportType, x => x.Id == importModel.Id, importModel);
        }


        public ImportToolDataModel GetRecordFromIdValue(string idvalue, string machineidentifier, Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            List<ImportToolDataModel> validrecords = null;
            validrecords = new List<ImportToolDataModel>();

            switch (machineidentifier.ToUpper())
            {
                case "VALIDATINGMACHINEID":

                    validrecords = this.ImportToolDataModelmongoDbHelper.GetRecords(Globals.ImportType, x => x.Id == idvalue && x.ValidatingMachineId == CommonService.GetLocalIPAddress());

                    break;
                case "IMPORTINGMACHINEID":

                    validrecords = this.ImportToolDataModelmongoDbHelper.GetRecords(Globals.ImportType, x => x.Id == idvalue && x.ImportingMachineId == CommonService.GetLocalIPAddress());

                    break;

            }


            if ((validrecords != null) && (validrecords.Count > 0))
            {
                return validrecords[0];

            }
            return null;
        }

        public bool VerifyValidMachineId(string idvalue, Globals Globals)
        {
            ImportToolDataModel importToolDataModel = GetRecordFromIdValue(idvalue, "validatingmachineid", Globals);

            if (importToolDataModel != null)
            {
                return true;
            }
            return false;
        }

        public bool VerifyImportMachineId(string idvalue, Globals Globals)
        {
            ImportToolDataModel importToolDataModel = GetRecordFromIdValue(idvalue, "importingmachineid", Globals);

            if (importToolDataModel != null)
            {
                return true;
            }
            return false;
        }


        private static IMongoDatabase GetMongoConnection(Globals Globals)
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

                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }


        public void SaveJsonInStagingDb(string outputJson, Globals Globals, Dictionary<string, dynamic> dict) //sbose34 postgre changes
        {
            IMongoDatabase _database;
            try
            {
                _database = GetMongoConnection(Globals);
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

                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }

        public void SaveerrorJsonToDatabase(string outputJson, string errorType, Globals Globals)
        {
            IMongoDatabase _database;
            try
            {
                _database = GetMongoConnection(Globals);
                BsonDocument document = BsonDocument.Parse(outputJson);
                var authColl = _database.GetCollection<BsonDocument>(errorType);
                authColl.InsertOne(document);

            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);

                throw;
            }
        }


        public List<ProcessLogObject> SelectProcessLog(string collectionname, Globals Globals)
        {
            List<ProcessLogObject> validrecords = null;


            validrecords = this.ProcessLogObjectmongoDbHelper.GetRecords(collectionname, x => x.Jobid == Globals.JobId);
            return validrecords;
        }

        public List<StagingErrorJson> SelectStagingErrorJsonLog(string collectionname, Globals Globals)
        {
            List<StagingErrorJson> validrecords;
            validrecords = this.MongoErrorJsonmongoDbHelper.GetRecords(collectionname, x => x.Jobid == Globals.JobId);
            return validrecords;
        }

        public void DeleteFromStaging(string collectionname, Globals Globals)
        {
            this.ProcessLogObjectmongoDbHelper.DeleteManyRecord(collectionname, x => x.Jobid == Globals.JobId);
        }

        public List<ImportToolDataModel> GetStagingRecordsForJobId(Globals Globals)
        {

            return this.ImportToolDataModelmongoDbHelper.GetRecords(Globals.ImportType, x => x.JobId == Globals.JobId);

        }

    }
}
