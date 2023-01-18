using ImportTools.Interfaces;
using ImportTools.Models;
using NpgsqlTypes;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ImportTools.Helpers
{
    public class PostgreDbLayer : IdatabaseCommonLayer
    {

        readonly PostGreHelper<ImportToolDataModel> ImportToolDataModelPostgreDbHelper;
        readonly PostGreHelper<ProcessLogObject> ProcessLogObjectPostgreDbHelper;
        readonly PostGreHelper<StagingErrorJson> StagingErrorJsonDbHelper;

        //sbose34 added a paramter Globals class 
        public PostgreDbLayer(Globals Globals)
        {

            StagingErrorJsonDbHelper = new PostGreHelper<StagingErrorJson>(Globals);
            ProcessLogObjectPostgreDbHelper = new PostGreHelper<ProcessLogObject>(Globals);
            ImportToolDataModelPostgreDbHelper = new PostGreHelper<ImportToolDataModel>(Globals);
        }

        public void SaveJsonInStagingDb(string outputJson, Globals Globals)
        {
            var parm = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@jsonValue", outputJson, NpgsqlDbType.Jsonb);
            string cmdst = "insert into " + Globals.ImportType + "(Data) values(@jsonValue)";
            IDbDataParameter[] parameters = { parm };
            this.ImportToolDataModelPostgreDbHelper.SaveRecord(cmdst, parameters);
        }


        public List<ImportToolDataModel> GetDataValidationRecords(Globals Globals)
        {
            List<ImportToolDataModel> validrecords;
            Dictionary<string, dynamic> dicParam = new Dictionary<string, dynamic>
            {
                { "@ClaimsDsnName", Globals.DSNName },
                { "@ClientId", Globals.ClientId },
                { "@IsValidating", "true" }
            };

            StringBuilder cmdst = new StringBuilder("Select Data from " + Globals.ImportType + " Where ");

            if (Globals.ImportTaskSpecific && Globals.JobId > 0)
            {
                dicParam.Add("@JobId", Globals.JobId.ToString());
                cmdst.Append("DATA->> 'ClaimsDsnName' =@ClaimsDsnName and DATA->> 'ClientId' = @ClientId and DATA->> 'IsValidating' <> @IsValidating  and DATA->> 'JobId' = @JobId");

            }
            else
            {
                cmdst.Append("DATA->> 'ClaimsDsnName' =@ClaimsDsnName and DATA->> 'ClientId' = @ClientId and DATA->> 'IsValidating' <> @IsValidating ");
            }

            validrecords = this.ImportToolDataModelPostgreDbHelper.GetRecords(cmdst.ToString(), dicParam);

            return validrecords;
        }

        public List<ImportToolDataModel> GetDataValidationRecordsSilentMode(Globals Globals)
        {
            List<ImportToolDataModel> validrecords;

            StringBuilder cmdst = new StringBuilder("Select Data from " + Globals.ImportType + " Where ");

            Dictionary<string, dynamic> dicParam = new Dictionary<string, dynamic>
            {
                { "@ClaimsDsnName", Globals.DSNName },
                { "@ClientId", Globals.ClientId },
                { "@IsValidating", "true" }
            };

            cmdst.Append("DATA->> 'ClaimsDsnName' = @ClaimsDsnName and DATA->> 'IsValidating' <> @IsValidating and DATA->> 'ClientId' = @ClientId ");
            if (Globals.ImportTaskSpecific && Globals.JobId > 0)
            {
                dicParam.Add("@JobId", Globals.JobId.ToString());
                cmdst.Append(" and DATA->> 'JobId' = @JobId");
            }

            cmdst.Append(" Limit 100");

            validrecords = this.ImportToolDataModelPostgreDbHelper.GetRecords(cmdst.ToString(), dicParam);

            return validrecords;
        }


        public List<ImportToolDataModel> GetValidRecordsforDataImport(Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = new CommonService();
            StringBuilder cmdst = new StringBuilder("Select Data from " + Globals.ImportType + " Where");

            Dictionary<string, dynamic> dicParam = new Dictionary<string, dynamic>
            {
                { "@ClaimsDsnName", Globals.DSNName },
                { "@ClientId", Globals.ClientId },
                { "@IsValidObject", "true" },
                { "@ValidationDone", "true" },
                { "@RecordImported", "true" },
                { "@ImportError", "true" },
                { "@ImportWarning", "true" },
                { "@IsImporting", "true" }
            };


            cmdst.Append(" DATA->> 'ClaimsDsnName' = @ClaimsDsnName and DATA->> 'ClientId' = @ClientId");
            cmdst.Append(" and DATA->> 'IsValidObject' = @IsValidObject and DATA->> 'ValidationDone' =@ValidationDone and DATA->> 'RecordImported' <> @RecordImported ");
            cmdst.Append(" and DATA->> 'ImportError' <> @ImportError and DATA->> 'ImportWarning' <> @ImportWarning ");
            cmdst.Append(" and (DATA->> 'ClaimsRefId' <> '0' OR DATA->> 'ClaimsRefId' <> '') and DATA->> 'IsImporting' <> @IsImporting");

            if (Globals.ImportTaskSpecific && Globals.JobId > 0)
            {
                dicParam.Add("@JobId", Globals.JobId.ToString());
                cmdst.Append(" and DATA->> 'JobId' = @JobId");

            }
            else if (Globals.IsSilentmode)
            {
                dicParam.Add("@JobId", Globals.JobId.ToString());
                dicParam.Add("@ValidatingMachineId", Common.GetLocalIPAddress());

                cmdst.Append(" and DATA->> 'JobId' = @JobId and DATA->> 'ValidatingMachineId' = @ValidatingMachineId  ");
            }

            List<ImportToolDataModel> validrecords = ImportToolDataModelPostgreDbHelper.GetRecords(cmdst.ToString(), dicParam);

            return validrecords;
        }

        //sbose34 added a paramter Globals class 
        public List<ProcessLogObject> SelectProcessLog(string collectionname, Globals Globals)
        {
            List<ProcessLogObject> validrecords;
            string cmdst;
            Dictionary<string, dynamic> dicParam = new Dictionary<string, dynamic>
            {
                { "@jobid", Globals.JobId.ToString() }
            };
            cmdst = "Select Data from " + collectionname + " Where DATA->> 'Jobid' =@jobid";
            validrecords = this.ProcessLogObjectPostgreDbHelper.GetRecords(cmdst, dicParam);
            return validrecords;
        }
        //sbose34 added a paramter Globals class 
        public bool ValidateParallelRecord(ImportToolDataModel importToolDataModel, Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = new CommonService();
            importToolDataModel.IsValidating = true;
            importToolDataModel.ValidatingMachineId = Common.GetLocalIPAddress();

            string sreturnvalue = Newtonsoft.Json.JsonConvert.SerializeObject(importToolDataModel);
            string Cmdtext;

            var parm = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@id", importToolDataModel.Id, NpgsqlDbType.Varchar);
            var parm1 = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@isValidating", importToolDataModel.IsValidating.ToString(), NpgsqlDbType.Varchar);
            var parm2 = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@data", sreturnvalue, NpgsqlDbType.Jsonb);

            Cmdtext = "UPDATE " + Globals.ImportType + "  SET DATA= @data WHERE DATA->>'Id'=@id and DATA->>'IsValidating'<> @isValidating";
            IDbDataParameter[] parameters = { parm, parm1, parm2 };

            return this.ImportToolDataModelPostgreDbHelper.UpdateOrDeleteJsonRecord(Cmdtext, parameters);

        }
        //sbose34 added a paramter Globals class 
        public bool ImportParallelRecord(ImportToolDataModel importToolDataModel, Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = new CommonService();
            importToolDataModel.IsImporting = true;
            importToolDataModel.ImportingMachineId = Common.GetLocalIPAddress();

            string sreturnvalue = Newtonsoft.Json.JsonConvert.SerializeObject(importToolDataModel);
            string Cmdtext;

            var parm = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@Id", importToolDataModel.Id, NpgsqlDbType.Varchar);
            var parm1 = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@IsImporting", importToolDataModel.IsImporting.ToString(), NpgsqlDbType.Varchar);
            var parm2 = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@data", sreturnvalue, NpgsqlDbType.Jsonb);

            Cmdtext = "UPDATE " + Globals.ImportType + "  SET Data= @data WHERE Data->>'Id'=@Id and Data->>'IsImporting'<> @IsImporting";
            IDbDataParameter[] parameters = { parm, parm1, parm2 };

            return ImportToolDataModelPostgreDbHelper.UpdateOrDeleteJsonRecord(Cmdtext, parameters);

        }
        //sbose34 added a paramter Globals class 
        public bool VerifyValidMachineId(string idvalue, Globals Globals)
        {
            ImportToolDataModel importToolDataModel = GetRecordFromIdValue(idvalue, "validatingmachineid", Globals);

            if (importToolDataModel != null)
            {
                return true;
            }
            return false;
        }
        //sbose34 added a paramter Globals class 
        public ImportToolDataModel GetRecordFromIdValue(string idvalue, string machineidentifier, Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = new CommonService();
            List<ImportToolDataModel> validrecords;
            validrecords = new List<ImportToolDataModel>();

            StringBuilder cmdst = new StringBuilder("Select Data from " + Globals.ImportType + " Where ");
            Dictionary<string, dynamic> dicParam = new Dictionary<string, dynamic>
            {
                { "@Id", idvalue }
            };

            switch (machineidentifier.ToUpper())
            {
                case "VALIDATINGMACHINEID":
                    dicParam.Add("@ValidatingMachineId", Common.GetLocalIPAddress());
                    cmdst.Append("DATA->> 'Id' = @Id  and DATA->> 'ValidatingMachineId' = @ValidatingMachineId");
                    validrecords = this.ImportToolDataModelPostgreDbHelper.GetRecords(cmdst.ToString(), dicParam);


                    break;
                case "IMPORTINGMACHINEID":
                    dicParam.Add("@ImportingMachineId", Common.GetLocalIPAddress());
                    cmdst.Append("DATA->> 'Id' = @Id  and DATA->> 'ImportingMachineId' = @ImportingMachineId");
                    validrecords = this.ImportToolDataModelPostgreDbHelper.GetRecords(cmdst.ToString(), dicParam);

                    break;

            }

            if ((validrecords != null) && (validrecords.Count > 0))
            {
                return validrecords[0];

            }
            return null;
        }
        //sbose34 added a paramter Globals class 
        public void SaveerrorJsonToDatabase(string outputJson, string errorType, Globals Globals)
        {
            var parm = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@jsonValue", outputJson, NpgsqlDbType.Jsonb);
            string cmdst = "insert into " + errorType + "(Data) values(@jsonValue)";
            IDbDataParameter[] parameters = { parm };
            this.ImportToolDataModelPostgreDbHelper.database.ExecuteNonQuery(cmdst, CommandType.Text, parameters);
        }
        //sbose34 added a paramter Globals class 
        public void ReplaceCollection(ImportToolDataModel importModel, Globals Globals)
        {
            string sreturnvalue = Newtonsoft.Json.JsonConvert.SerializeObject(importModel);
            string Cmdtext;

            var parm = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@Id", importModel.Id, NpgsqlDbType.Varchar);
            var parm1 = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@data", sreturnvalue, NpgsqlDbType.Jsonb);

            Cmdtext = "UPDATE " + Globals.ImportType + "  SET Data= @data WHERE Data->>'Id'=@Id ";
            IDbDataParameter[] parameters = { parm, parm1 };

            this.ImportToolDataModelPostgreDbHelper.UpdateOrDeleteJsonRecord(Cmdtext, parameters);
        }
        //sbose34 added a paramter Globals class 
        public bool VerifyImportMachineId(string idvalue, Globals Globals)
        {
            ImportToolDataModel importToolDataModel = GetRecordFromIdValue(idvalue, "importingmachineid", Globals);

            if (importToolDataModel != null)
            {
                return true;
            }
            return false;
        }
        //sbose34 added a paramter Globals class 
        public List<StagingErrorJson> SelectStagingErrorJsonLog(string collectionname, Globals Globals)
        {
            List<StagingErrorJson> validrecords;
            Dictionary<string, dynamic> dicParam = new Dictionary<string, dynamic>
            {
                { "@jobid", Globals.JobId.ToString() }
            };
            string cmdst = "Select Data from " + collectionname + " Where DATA->> 'Jobid' =@jobid";
            validrecords = this.StagingErrorJsonDbHelper.GetRecords(cmdst, dicParam);
            return validrecords;
        }
        //sbose34 added a paramter Globals class 
        public void DeleteFromStaging(string collectionname, Globals Globals)
        {
            string Cmdtext;

            var parm = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@Id", Globals.JobId.ToString(), NpgsqlDbType.Varchar);
            Cmdtext = "Delete from " + collectionname + "  WHERE data->>'Jobid'=@Id ";
            IDbDataParameter[] parameters = { parm };
            this.ImportToolDataModelPostgreDbHelper.UpdateOrDeleteJsonRecord(Cmdtext, parameters);
        }
        //sbose34 added a paramter Globals class 
        public List<ImportToolDataModel> GetStagingRecordsForJobId(Globals Globals)
        {
            Dictionary<string, dynamic> dicParam = new Dictionary<string, dynamic>
            {
                { "@JobId", Globals.JobId }
            };
            string cmdst = "Select Data from " + Globals.ImportType + " Where DATA->> 'JobId' =@JobId";
            return this.ImportToolDataModelPostgreDbHelper.GetRecords(cmdst, dicParam);


        }
        //sbose34 added a paramter Globals class 
        public List<ImportToolDataModel> GetRecordsforDataVerification(Globals Globals)
        {
            List<ImportToolDataModel> validrecords;

            Dictionary<string, dynamic> dicParam = new Dictionary<string, dynamic>
            {
                { "@ClaimsDsnName", Globals.DSNName },
                { "@ClientId", Globals.ClientId }
            };
            StringBuilder cmdst = new StringBuilder("Select Data from " + Globals.ImportType + " Where ");
            cmdst.Append("DATA->> 'ClaimsDsnName' = @ClaimsDsnName and DATA->> 'ClientId' = @ClientId and DATA->> 'IsValidating' <> 'true'  and DATA->> 'JobId' = '0' and DATA->> 'Revalidate' = 'true'");
            validrecords = this.ImportToolDataModelPostgreDbHelper.GetRecords(cmdst.ToString(), dicParam);

            return validrecords;
        }
    }
}
