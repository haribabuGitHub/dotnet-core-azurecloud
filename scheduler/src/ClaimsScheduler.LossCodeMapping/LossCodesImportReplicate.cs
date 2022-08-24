namespace Claims.Scheduler.LossCodesImportReplicate
{
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Shared.Business.PolicyInterface;
    using Claims.Shared.SharedFunctions;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.IO;
    using System.Text;

    public class LossCodesImportReplicate
    {
        // Fields to hold commandline arguements.
        private bool isReplicationTask = false;
        private string base64ImportFile = string.Empty;
        private int replicationSourcePolicysystemId = 0;
        private string destinaionPolicySystemIds = string.Empty;
        private int jobId = 0;
        private int clientId = 0;

        private readonly IConfiguration configKeys;
        private readonly ILogger logger;
        private UserLogin userlogin;
        private readonly LocalCache localcache;
        private readonly LossCodeMapping sharedFunc = null;
        private readonly ConnectionStrings connectionStrings = null;

        private string GlobalString(string resourceKey) => $" {Globalization.GetString(resourceKey, clientId, this.userlogin.objUser.NlsCode.ToString())} ";
        private void Log(string resourceKey) => this.logger.LogInformation(this.GlobalString(resourceKey));
        private string GetPolicySystemName(int policysystemid) => Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.userlogin.objRiskmasterDatabase.ConnectionString, $"SELECT  POLICY_SYSTEM_NAME FROM POLICY_X_WEB WHERE POLICY_SYSTEM_ID= {policysystemid}")) ?? String.Empty;
        public LossCodesImportReplicate(Dictionary<string, string> parms, IConfiguration configuration, ConnectionStrings connectionStrings, ILogger logger)
        {
            this.configKeys = configuration;
            this.logger = logger;
            InputData(parms, configuration, connectionStrings);
            this.localcache = new LocalCache(this.userlogin.objRiskmasterDatabase.ConnectionString, this.clientId, configuration, connectionStrings);
            this.sharedFunc = new LossCodeMapping(this.userlogin);
            this.connectionStrings = connectionStrings;
        }

        private void InputData(Dictionary<string, string> args, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            if (args != null && args.Count > 0)
            {
                this.clientId = Convert.ToInt32(args["clientid"]);
                this.userlogin = new UserLogin(args["loginname"], args["datasource"], this.clientId, configuration, connectionStrings);
                this.isReplicationTask = Conversion.ConvertStrToBool(args["isreplicate"]);
                this.base64ImportFile = args["filecontent"];
                this.replicationSourcePolicysystemId = Conversion.ConvertObjToInt(args["replicationsourcepolicysystemid"], this.clientId);
                this.destinaionPolicySystemIds = args["destinationpolicysystemids"];
                this.jobId = Convert.ToInt32(args["jobid"]);
            }
        }
        public string Execute()
        {
            StringBuilder logInfo;

            string fileName, filePath;
            DataTable objDataTable;

            if (this.userlogin.DatabaseId <= 0)
            {
                throw new RMAppException(this.GlobalString("Claims.Scheduler.LossCodesImportReplicate.Authentication"));
            }

            objDataTable = GetLossCodeMappingCodes();

            var rmConfigurator = new RMConfigurator(this.configKeys);
            filePath = rmConfigurator.TempPath + "\\LossCodeMappingImport\\";
            fileName = "LossCodeMapping" + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".LOG";

            if (objDataTable != null)
            {
                logInfo = new StringBuilder();

                GetLogPrefix();
                
                foreach (string sPolicySystemId in this.destinaionPolicySystemIds.Split(','))
                {
                    ValidateAndSaveMappings(logInfo, objDataTable, sPolicySystemId);
                }

                if (File.Exists(filePath + fileName))
                {
                    File.Delete(filePath + fileName);
                }

                using var objStream = new StreamWriter(filePath + fileName);
                objStream.Write(logInfo.ToString());
                objStream.Close();
                FileToDatabase(fileName, Convert.ToString(this.jobId), filePath);
            }

            return this.GlobalString("Claims.Scheduler.LossCodesImportReplicate.TaskSuccessMessage");
        }

        private void ValidateAndSaveMappings(StringBuilder logInfo, DataTable objDataTable, string sPolicySystemId)
        {
            string policySystemName, errorMessage = String.Empty;
            LossCodeMapping.MappingStatus mappingStatus;

            foreach (DataRow dr in objDataTable.Rows)
            {

                mappingStatus = this.sharedFunc.SaveMapping(Conversion.ConvertStrToInteger(sPolicySystemId), dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), this.isReplicationTask, ref errorMessage);

                GetMappingKeys(out string policyLob, out string coverageType, out string lossCode, dr);

                policySystemName = GetPolicySystemName(Conversion.ConvertStrToInteger(sPolicySystemId.Split("_")[0]));

                // Will append in the stringbuilder logInfo.
                FailedMappingReason(logInfo, mappingStatus, policyLob, coverageType, lossCode, policySystemName, errorMessage);
            }
        }

        private void GetMappingKeys(out string policyLob, out string coverageType, out string lossCode, DataRow dr)
        {
            if (this.isReplicationTask)
            {
                policyLob = this.localcache.GetShortCode(Conversion.ConvertObjToInt(dr[0], this.clientId));
                coverageType = this.localcache.GetShortCode(Conversion.ConvertObjToInt(dr[1], this.clientId));
                lossCode = this.localcache.GetShortCode(Conversion.ConvertObjToInt(dr[2], this.clientId));
            }
            else
            {
                policyLob = Conversion.ConvertObjToStr(dr[0]);
                coverageType = Conversion.ConvertObjToStr(dr[1]);
                lossCode = Conversion.ConvertObjToStr(dr[2]);
            }
        }

        private void GetLogPrefix()
        {
            if (this.isReplicationTask)
            {
                this.Log("Claims.Scheduler.LossCodesImportReplicate.ReplicationStart");
            }
            else
            {
                this.Log("Claims.Scheduler.LossCodesImportReplicate.ImportStart");
            }
        }

        DataTable GetLossCodeMappingCodes()
        {
            DataTable objDataTable = null;

            if (this.isReplicationTask)
            {
                using DataSet objDataSet = DbFactory.GetDataSet(this.userlogin.objRiskmasterDatabase.ConnectionString, $"SELECT POLICY_LOB, CVG_TYPE_CODE, LOSS_CODE FROM CVG_LOSS_LOB_MAPPING WHERE POLICY_SYSTEM_ID = {this.replicationSourcePolicysystemId}", this.clientId);

                if ((objDataSet != null) && (objDataSet.Tables[0] != null))
                {
                    objDataTable = objDataSet.Tables[0];
                }
            }
            else
            {
                objDataTable = GetDataTable(Conversion.ConvertObjToStr(this.base64ImportFile));
            }

            return objDataTable;
        }

        public void FileToDatabase(string sFileName, string iJobId, string sFilePath)
        {
            byte[] fileData = null;

            try
            {
                using var stream = new FileStream(sFilePath + sFileName, FileMode.Open, FileAccess.Read);
                fileData = new byte[stream.Length];
                stream.Read(fileData, 0, (int)stream.Length);
                stream.Close();
            }
            catch (Exception)
            {
                this.Log("Claims.Scheduler.LossCodesImportReplicate.ZipFileReadError");
                throw;
            }

            try
            {
                this.Log("Claims.Scheduler.LossCodesImportReplicate.AttachFileNotification");
                DbWriter writer = DbFactory.GetDbWriter(this.connectionStrings.TaskManagerDataSource);
                writer.Tables.Add("TM_JOBS_DOCUMENT");
                writer.Fields.Add("TM_FILE_ID", iJobId);
                writer.Fields.Add("JOB_ID", iJobId);
                writer.Fields.Add("FILE_NAME", sFileName);
                writer.Fields.Add("FILE_DATA", fileData);
                writer.Fields.Add("CONTENT_TYPE", String.Empty);
                writer.Fields.Add("CONTENT_LENGTH", fileData.Length);
                writer.Execute();

                this.Log("Claims.Scheduler.LossCodesImportReplicate.AttachFileSuccess");

                if (File.Exists(sFileName))
                {
                    File.Delete(sFileName);
                }
            }
            catch (Exception)
            {
                this.Log("Claims.Scheduler.LossCodesImportReplicate.AttachFileError");
                throw;
            }
        }

        private DataTable GetDataTable(string fileContent)
        {
            var rmConfigurator = new RMConfigurator(this.configKeys);
            string sFilePath = rmConfigurator.TempPath + "\\LossCodeMappingImport", xlsxFilePath, sFileName;

            sFileName = "ImportFile_" + this.userlogin.UserId + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
            xlsxFilePath = sFilePath + "\\" + sFileName;
            ITempFileInterface objFile = TempFileStorageFactory.CreateInstance(StorageTypeEnumeration.TempStorageType.FileSystem);
            var keyValues = new Dictionary<string, string>() { { "filepath", sFilePath }, { "filename", sFileName } };
            objFile.Add(keyValues, Convert.FromBase64String(fileContent));
            DataTable datatable = ExcelHandler.ExtractExcelSheetValuesToDataTable(xlsxFilePath);

            if (File.Exists(xlsxFilePath))
            {
                File.Delete(xlsxFilePath);
            }

            return datatable;
        }

        private void FailedMappingReason(StringBuilder logInfo, LossCodeMapping.MappingStatus mappingStatus, string policyLob, string coverageType, string lossCode, string policySystemName, string errorMessage = "")
        {
            string resourceKey = string.Empty;

            if (mappingStatus == LossCodeMapping.MappingStatus.DuplicateMappingExists)
            {
                resourceKey = "Claims.Scheduler.LossCodesImportReplicate.DuplicateMappingText";
            }
            else if (mappingStatus == LossCodeMapping.MappingStatus.ErrorOccured)
            {
                resourceKey = "Claims.Scheduler.LossCodesImportReplicate.DuplicateMappingText";
            }

            logInfo.AppendLine(this.GlobalString(resourceKey) + this.GlobalString("Claims.Scheduler.LossCodesImportReplicate.PolicyLob") + policyLob + this.GlobalString("Claims.Scheduler.LossCodesImportReplicate.CoverageType") + coverageType + this.GlobalString("Claims.Scheduler.LossCodesImportReplicate.LossCode") + lossCode + this.GlobalString("Claims.Scheduler.LossCodesImportReplicate.PolicySystem") + policySystemName);
            logInfo.AppendLine(Environment.NewLine);

            if (mappingStatus == LossCodeMapping.MappingStatus.ErrorOccured)
            {
                logInfo.AppendLine(this.GlobalString("Claims.Scheduler.LossCodesImportReplicate.ErrorMessageCaption"));
                logInfo.AppendLine(errorMessage);
                logInfo.AppendLine(Environment.NewLine);
            }
        }
    }
}
