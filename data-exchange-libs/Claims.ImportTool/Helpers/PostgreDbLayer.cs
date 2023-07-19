using ImportTools.Interfaces;
using ImportTools.Models;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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

        //sbose34 changes for RMA-100724-start
        public void SaveJsonInStagingDb(string outputJson, Globals Globals, Dictionary <string,dynamic> dict)
        {
            if (Globals.ImportTaskType == "CUSTOM IMPORT")
            {
                CreateTableStagingDb(Globals);
            }

            IDbDataParameter param;
            IDbDataParameter[] parameters=new IDbDataParameter[15];
            int i = 3;

            parameters[0] = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@jsonValue", outputJson, NpgsqlDbType.Jsonb);
            parameters[1] = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@jobid", Globals.JobId, NpgsqlDbType.Integer);
            parameters[2] = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@claimrefid", string.Empty, NpgsqlDbType.Varchar);

            foreach (var item in dict)
            { 
             param = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@" + item.Key, item.Value, NpgsqlDbType.Varchar);
             parameters[i] = param;
             i++;
            }

            string cmdst = "insert into " + Globals.ImportType + "(Data,jobid,claimrefid,id,dsnname,clientid,validatingmachineid,importingmachineid,validationdone,isvalidating,isvalidobject,recordimported,isimporting,importwarning,importerror) values(@jsonValue,@jobid,@claimrefid,@id,@dsnname,@clientid,@validatingmachineid,@importingmachineid,@validationdone,@isvalidating,@isvalidobject,@recordimported,@isimporting,@importwarning,@importerror)";
            this.ImportToolDataModelPostgreDbHelper.SaveRecord(cmdst, parameters);
        }

        public void CreateTableStagingDb(Globals Globals)
        {
            StringBuilder sb = new StringBuilder();
            string sqlCmd;
            Int64 count = 0;

            sqlCmd = string.Format("SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = '" + Globals.ImportType.ToLower() + "'");
            Int64 resulttableexists = (Int64)this.ImportToolDataModelPostgreDbHelper.database.GetScalarValue(sqlCmd, System.Data.CommandType.Text, null);

            sqlCmd = string.Format("SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '" + Globals.ImportType.ToLower() + "'");
            count = (Int64)this.ImportToolDataModelPostgreDbHelper.database.GetScalarValue(sqlCmd, System.Data.CommandType.Text, null);

            if (resulttableexists == 1 && count == 1)
            {
                sqlCmd = string.Format("DROP TABLE " + Globals.ImportType.ToLower());
                this.ImportToolDataModelPostgreDbHelper.database.ExecuteNonQuery(sqlCmd, System.Data.CommandType.Text, null);
                count = 0;
            }
            if (count == 0)
            {
                string[] str = { "id", "dsnname", "clientid", "jobid", "validatingmachineid", "importingmachineid", "validationdone", "isvalidating", "isvalidobject", "recordimported", "isimporting", "importwarning", "importerror", "claimrefid" };
                string datatype = "character varying";

                foreach (var item in str.AsQueryable().SkipLast(1))
                {
                    sb.Append(item + " ");
                    sb.Append(datatype + ",");
                }

                sb.Append(str.AsQueryable().Last() + " ");
                sb.Append(datatype + ") ");

                sqlCmd = string.Format("CREATE TABLE " + Globals.ImportType.ToLower() + " (data jsonb,{0}", sb);
                this.ImportToolDataModelPostgreDbHelper.database.ExecuteNonQuery(sqlCmd, System.Data.CommandType.Text, null);
                foreach (var item in str)
                {
                    sqlCmd = "CREATE INDEX IDX_" + item + "_" + Globals.ImportType.ToLower() + " ON " + Globals.ImportType.ToLower() + "(" + item + ")";
                    this.ImportToolDataModelPostgreDbHelper.database.ExecuteNonQuery(sqlCmd, System.Data.CommandType.Text, null);
                }
            }
        }
        public List<ImportToolDataModel> GetDataValidationRecords(Globals Globals)
        {
            List<ImportToolDataModel> validrecords;
            Dictionary<string, dynamic> dicParam = new Dictionary<string, dynamic>
            {
                { "@ClaimsDsnName", Globals.DSNName },
                { "@ClientId", Globals.ClientId },
                { "@IsValidating", "True" },
                {"@validationdone","False" }
            };

            StringBuilder cmdst = new StringBuilder("Select Data from " + Globals.ImportType + " Where ");

            if (Globals.ImportTaskSpecific && Globals.JobId > 0)
            {
                dicParam.Add("@JobId", Globals.JobId.ToString());
                cmdst.Append("dsnname =@ClaimsDsnName and clientid = @ClientId and isvalidating <> @IsValidating  and jobid = @JobId and validationdone = @validationdone");
            }
            else
            {
                cmdst.Append("dsnname =@ClaimsDsnName and clientid = @ClientId and isvalidating <> @IsValidating and validationdone = @validationdone");
            }
            cmdst.Append(" Limit 100");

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
                { "@IsValidating", "True" }
            };

            cmdst.Append("dsnname = @ClaimsDsnName and clientid = @ClientId and isvalidating <> @IsValidating");

            if (Globals.ImportTaskSpecific && Globals.JobId > 0)
            {
                dicParam.Add("@JobId", Globals.JobId.ToString());
                cmdst.Append(" and jobid = @JobId");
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
                { "@IsValidObject", "True" },
                { "@ValidationDone", "True" },
                { "@RecordImported", "True" },
                { "@ImportError", "True" },
                { "@ImportWarning", "True" },
                { "@IsImporting", "True" }
            };

            cmdst.Append(" dsnname = @ClaimsDsnName and clientid = @ClientId");
            cmdst.Append(" and isvalidobject = @IsValidObject and validationdone =@ValidationDone and recordimported <> @RecordImported ");
            cmdst.Append(" and importerror <> @ImportError and importwarning <> @ImportWarning ");
            cmdst.Append(" and (claimrefid <> '0' OR claimrefid <> '') and isimporting <> @IsImporting");

            if (Globals.ImportTaskSpecific && Globals.JobId > 0)
            {
                dicParam.Add("@JobId", Globals.JobId.ToString());
                cmdst.Append(" and jobid = @JobId");

            }
            else if (Globals.IsSilentmode)
            {
                dicParam.Add("@JobId", Globals.JobId.ToString());
                dicParam.Add("@ValidatingMachineId", CommonService.GetLocalIPAddress());
                cmdst.Append(" and jobid = @JobId and validatingmachineid = @ValidatingMachineId  ");
            }
            cmdst.Append(" Limit 100");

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
            importToolDataModel.ValidatingMachineId = CommonService.GetLocalIPAddress();

            string sreturnvalue = Newtonsoft.Json.JsonConvert.SerializeObject(importToolDataModel);
            string Cmdtext;
            IDbDataParameter[] parameters = (IDbDataParameter[])CreateParmsforParalleRecord(importToolDataModel, sreturnvalue);

            Cmdtext = "UPDATE " + Globals.ImportType + "  SET Data= @data, validatingmachineid=@validatingmachineid,isvalidating=@isValidating, isvalidobject=@validobject,recordimported=@recordimported,isimporting=@isimporting,importerror=@importerror,importwarning=@importwarning,validationdone=@validationdone WHERE Id = @Id and isvalidating <> @isValidating";
            
            return this.ImportToolDataModelPostgreDbHelper.UpdateOrDeleteJsonRecord(Cmdtext, parameters);

        }
        //sbose34 added a paramter Globals class 
        public bool ImportParallelRecord(ImportToolDataModel importToolDataModel, Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = new CommonService();
            importToolDataModel.IsImporting = true;
            importToolDataModel.ImportingMachineId = CommonService.GetLocalIPAddress();

            string sreturnvalue = Newtonsoft.Json.JsonConvert.SerializeObject(importToolDataModel);
            string Cmdtext;
            IDbDataParameter[] parameters = (IDbDataParameter[])CreateParmsforParalleRecord(importToolDataModel, sreturnvalue);

            Cmdtext = "UPDATE " + Globals.ImportType + "  SET Data= @data, validatingmachineid=@validatingmachineid,isvalidating=@isValidating, isvalidobject=@validobject,recordimported=@recordimported,isimporting=@isimporting,importerror=@importerror,importwarning=@importwarning,validationdone=@validationdone WHERE Id = @Id and isimporting <> @IsImporting";
            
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
                    dicParam.Add("@ValidatingMachineId", CommonService.GetLocalIPAddress());
                    cmdst.Append("Id = @Id  and validatingmachineid = @ValidatingMachineId");
                    validrecords = this.ImportToolDataModelPostgreDbHelper.GetRecords(cmdst.ToString(), dicParam);


                    break;
                case "IMPORTINGMACHINEID":
                    dicParam.Add("@ImportingMachineId", CommonService.GetLocalIPAddress());
                    cmdst.Append("Id = @Id  and importingmachineid = @ImportingMachineId");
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
            var parm2= this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@isvalidating", importModel.IsValidating.ToString(), NpgsqlDbType.Varchar);
            var parm3 = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@validobject", importModel.IsValidObject.ToString(), NpgsqlDbType.Varchar);
            var parm4= this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@recordimported", importModel.RecordImported.ToString(), NpgsqlDbType.Varchar);
            var parm5 = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@isimporting", importModel.IsImporting.ToString(), NpgsqlDbType.Varchar);
            var parm6 = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@importerror", importModel.ImportError.ToString(), NpgsqlDbType.Varchar);
            var parm7=this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@importwarning", importModel.ImportWarning.ToString(), NpgsqlDbType.Varchar);
            var parm8=this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@validationdone", importModel.ValidationDone.ToString(), NpgsqlDbType.Varchar);
            var parm9= this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@claimrefid", importModel.ClaimsRefId.ToString(), NpgsqlDbType.Varchar);
            Cmdtext = "UPDATE " + Globals.ImportType + "  SET Data= @data, isvalidating=@isvalidating,isvalidobject=@validobject,recordimported=@recordimported,isimporting=@isimporting,importerror=@importerror,importwarning=@importwarning,validationdone=@validationdone,claimrefid=@claimrefid WHERE Id = @Id ";

             IDbDataParameter[] parameters = { parm1, parm2,parm3,parm4,parm5,parm6,parm7,parm8,parm9,parm};
           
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
                { "@JobId", Globals.JobId.ToString() }
            };
            string cmdst = "Select Data from " + Globals.ImportType + " Where jobid =@JobId";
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
            cmdst.Append("dsnname = @ClaimsDsnName and clientid = @ClientId and isvalidating <> 'true'  and jobid = '0' and DATA->> 'Revalidate' = 'true'");
            validrecords = this.ImportToolDataModelPostgreDbHelper.GetRecords(cmdst.ToString(), dicParam);

            return validrecords;
        }

        public IDataParameter[] CreateParmsforParalleRecord(ImportToolDataModel importToolDataModel, string sreturnvalue)
        {
            
            var parm = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@id", importToolDataModel.Id, NpgsqlDbType.Varchar);
            var parm1 = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@isValidating", importToolDataModel.IsValidating.ToString(), NpgsqlDbType.Varchar);
            var parm2 = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@data", sreturnvalue, NpgsqlDbType.Jsonb);
            var parm3 = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@validatingmachineid", importToolDataModel.ValidatingMachineId, NpgsqlDbType.Varchar);
            var parm4 = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@validobject", importToolDataModel.IsValidObject.ToString(), NpgsqlDbType.Varchar);
            var parm5 = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@recordimported", importToolDataModel.RecordImported.ToString(), NpgsqlDbType.Varchar);
            var parm6 = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@isimporting", importToolDataModel.IsImporting.ToString(), NpgsqlDbType.Varchar);
            var parm7 = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@importerror", importToolDataModel.ImportError.ToString(), NpgsqlDbType.Varchar);
            var parm8 = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@importwarning", importToolDataModel.ImportWarning.ToString(), NpgsqlDbType.Varchar);
            var parm9 = this.ImportToolDataModelPostgreDbHelper.database.CreateParam("@validationdone", importToolDataModel.ValidationDone.ToString(), NpgsqlDbType.Varchar);
            
            IDbDataParameter[] parameters = { parm, parm1, parm2, parm3, parm4, parm5, parm6, parm7, parm8, parm9 };

            return parameters;
        }
        //sbose34 changes for RMA-100724-end
    }
}
