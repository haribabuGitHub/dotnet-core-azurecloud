using Claims.Common;
using ImportTools.Helpers;
using ImportTools.Interfaces;
using ImportTools.Models;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;


namespace Claims.ImportTools
{
    enum Separator
    {
        Comma = ',',
        Pipe = '|',
        Space = ' '
    }
    //sbose34 changes static class to non static class
    public class ImportToolConsumer
    {
        readonly Globals Globals = new Globals();
        bool result = true;
        private void InitiateProcess(ServiceProvider serviceProvider, ILoggingProcess _Logger, Globals Globals)
        {
            try
            {
                CommonService Common = null;
                Common = new CommonService();


                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ProcessStarted", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);

                Common.GetConfiguration(Globals);

                GetOptionSet();

                var objConsumer = serviceProvider.GetService<Consumer>();
                var _DbLayer = serviceProvider.GetService<IdatabaseCommonLayer>();

                BaseHelper baseHelper = new BaseHelper(false, _DbLayer, _Logger, Globals);
                switch (Globals.Mode.ToUpper())
                {
                    case "READFILE":


                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ReadFileMode", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                        switch (Globals.FileFormat)
                        {
                            case "MDB":

                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MBR.ProcessMDB", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Space, Globals);
                                break;
                            case "CSV":

                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MBR.ProcessCSV", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Comma, Globals); break;
                            case "PIPE":

                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MBR.ProcessPIPE", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Pipe, Globals); break;
                            case "PIPEMULTIPLESPLITS":

                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MBR.ProcessPIPEMULTIPLESPILITS", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Pipe, Globals); break; //sbose34 changes for pipe
                            case "ACCOUNT_NUMBER_LENGTH_10":

                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.PositivePay.Process10DigitAccountNumberFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Space, Globals);
                                InsertStagingData(baseHelper);
                                break; //sbose34 added for PPY
                            case "MDBCORVEL":

                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MBR.ProcessMDBCorvel", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Space, Globals);
                                break;
                            case "PIPECORVEL":

                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MBR.ProcessPIPECorvel", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Pipe, Globals);
                                break;
                            case "ACCOUNT_NUMBER_LENGTH_13":

                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.PositivePay.Process13DigitAccountNumberFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Space, Globals);
                                InsertStagingData(baseHelper);
                                break; //sbose34 added for PPY
                            case "XML":

                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.CustomImport.ProcessXMLFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Space, Globals);
                                break; // sbose34 added for BEAKON
                            case "QUERY":
                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MMSEA.ProcessQUERYFILE", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Space, Globals);
                                InsertStagingData(baseHelper);
                                break; //sbose34 added of MMSEA for Query Response
                            case "CLAIM":
                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MMSEA.ProcessCLAIMFILE", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                baseHelper.ReadMetaData(Globals); //sbose34 added for claim response RMA- 99987 -start
                                result = FileAuthentication(Globals, objConsumer, baseHelper);
                                break;//sbose34 added of MMSEA for Claim Response -end

                        }
                        break;
                    case "DATAVERIFICATION":
                        Globals.ImportTaskSpecific = true;
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.DataVerification", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                        objConsumer.DataVerification(Globals);
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ValidationMode", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                        objConsumer.ValidateData(Globals);
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.DataImportMode", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                        objConsumer.SaveDatatormA(Globals);
                        break;
                    case "VALIDATION":
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ValidationMode", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                        if (!Globals.IsSilentmode)
                        {
                            Globals.ImportTaskSpecific = true;
                            switch (Globals.FileFormat)
                            {
                                case "MDB":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MBR.ProcessMDB", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessData((char)Separator.Space, Globals);
                                    break;
                                case "CSV":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MBR.ProcessCSV", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessData((char)Separator.Comma, Globals); break;
                                case "PIPE":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MBR.ProcessPIPE", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessData((char)Separator.Pipe, Globals); break;
                                case "PIPEMULTIPLESPLITS":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MBR.ProcessPIPEMULTIPLESPILITS", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);

                                    objConsumer.ProcessData((char)Separator.Pipe, Globals); break;
                                case "ACCOUNT_NUMBER_LENGTH_10":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.PositivePay.Process10DigitAccountNumberFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessData((char)Separator.Space, Globals);
                                    InsertStagingData(baseHelper);
                                    break; ////sbose34 added for PPY
                                case "MDBCORVEL":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MBR.ProcessMDBCorvel", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessData((char)Separator.Space, Globals);
                                    break;
                                case "PIPECORVEL":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MBR.ProcessPIPECorvel", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessData((char)Separator.Pipe, Globals);
                                    break;
                                case "ACCOUNT_NUMBER_LENGTH_13":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.PositivePay.Process13DigitAccountNumberFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessData((char)Separator.Space, Globals);
                                    InsertStagingData(baseHelper);
                                    break; //sbose34 added for PPY
                                case "XML":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.CustomImport.ProcessXMLFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessData((char)Separator.Space, Globals);
                                    break; // sbose34 added for BEAKON
                                case "QUERY":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MMSEA.ProcessQUERYFILE", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessData((char)Separator.Space, Globals);
                                    InsertStagingData(baseHelper);
                                    break; //sbose34 added of MMSEA for Query Response
                                case "CLAIM":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MMSEA.ProcessCLAIMFILE", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    result = FileAuthentication(Globals, objConsumer, baseHelper);
                                    break;//sbose34 added of MMSEA for Claim Response -end

                            }
                            LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.FileProcessed", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                            objConsumer.ValidateData(Globals);
                        }
                        //sbose34 added for standalone application
                        else
                        {
                            baseHelper.ReadMetaData(Globals);
                            objConsumer.ValidateData(Globals);
                        }

                        break;
                    case "DATAIMPORT":
                        //sbose34 added for standalone application
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.DataImportMode", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);

                        baseHelper.ReadMetaData(Globals);
                        objConsumer.SaveDatatormA(Globals);
                        break;
                    case "BOTH":
                        Globals.ImportTaskSpecific = true;
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ValidationMode", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);

                        switch (Globals.FileFormat.ToUpper())
                        {
                            case "MDB":
                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MBR.ProcessMDB", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Space, Globals);
                                break;
                            case "CSV":
                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MBR.ProcessCSV", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Comma, Globals); break;
                            case "PIPE":
                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MBR.ProcessPIPE", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Pipe, Globals); break;
                            case "PIPEMULTIPLESPLITS":
                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MBR.ProcessPIPEMULTIPLESPILITS", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Pipe, Globals); break; //sbose34 changes for pipe
                            case "ACCOUNT_NUMBER_LENGTH_10":
                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.PositivePay.Process10DigitAccountNumberFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Space, Globals);
                                InsertStagingData(baseHelper);
                                break; ////sbose34 added for PPY
                            case "MDBCORVEL":
                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MBR.ProcessMDBCorvel", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Space, Globals);
                                break;
                            case "PIPECORVEL":
                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MBR.ProcessPIPECorvel", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Pipe, Globals);
                                break;
                            case "ACCOUNT_NUMBER_LENGTH_13":
                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.PositivePay.Process13DigitAccountNumberFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Space, Globals);
                                InsertStagingData(baseHelper);
                                break; //sbose34 added for PPY
                            case "XML":
                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.CustomImport.ProcessXMLFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Space, Globals);
                                break; // sbose34 added for BEAKON
                            case "QUERY":
                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MMSEA.ProcessQUERYFILE", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessData((char)Separator.Space, Globals);
                                InsertStagingData(baseHelper);
                                break; //sbose34 added of MMSEA for Query Response
                            case "CLAIM":
                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.MMSEA.ProcessCLAIMFILE", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                result = FileAuthentication(Globals, objConsumer, baseHelper);
                                break;
                        }
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.FileProcessed", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                        if (result)
                        {
                            LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ValidateData", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                            objConsumer.ValidateData(Globals);
                            LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ValidationDone", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                            LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.DataImportMode", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                            objConsumer.SaveDatatormA(Globals);
                        }

                        break;
                }

                
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ProcessCompleted", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);

            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }
        //sbose34 added for RMA-99987
        public bool FileAuthentication(Globals Globals, Consumer objConsumer, BaseHelper baseHelper)
        {
            LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ProcessHeaderTrailerFileforAuthentication", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
            result = objConsumer.ProcessData((char)Separator.Space, Globals);

            if (result)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ProcessHeaderTrailerFileAuthenticationPassed", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ProcessFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                InsertStagingData(baseHelper);
                Globals.ImportToolDataModel = null;
            }
            else
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ProcessHeaderTrailerFileAuthenticationFailed", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Error, Globals);
            }
            return result;
        }

        private void InsertStagingData(BaseHelper baseHelper)
        {
            ExpandoObject rowobj;

            foreach (var item in Globals.DetailsJson)
            {
                rowobj = (ExpandoObject)item;
                baseHelper.InsertfileDataintoStaging(rowobj, item["RequiredFields"], Globals, item["Sourceobject"]);
                ((IDictionary<String, Object>)rowobj).Clear();
            }
            Globals.DetailsJson = null;
        }
        public dynamic InitiateImportProcess(Dictionary<string, string> args, Microsoft.Extensions.Logging.ILogger jobLogger)
        {
            string response = string.Empty;


            try
            {
                Globals.Logger = jobLogger;
                Globals.ClientId = GetValueFromDictionary(args, "clientid");
                Globals.LanguageCode = GetValueFromDictionary(args, "languageCode");

                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ParsingArguments", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);

                Globals.IsSilentmode = Convert.ToBoolean(GetValueFromDictionary(args, "silentmode"));
              
                    if (args.Count != 16)
                    {
                        Exception exception = new Exception(Globalization.GetString("Claims.Scheduler.ImportTool.InvalidArguments", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()));
                        LoggingProcess.ProcessLogger(exception.Message, (int)LoggingProcess.LogType.Error, Globals);
                        throw exception;
                    }
                
                Globals.DSNName = GetValueFromDictionary(args, "dsn");
                Globals.UserName = GetValueFromDictionary(args, "username");

                Globals.Password = GetValueFromDictionary(args, "password");

                Globals.FileLocation = GetValueFromDictionary(args, "fc");
                Globals.FileLocationType = GetValueFromDictionary(args, "fl");

                Globals.StagingConnectionString = GetValueFromDictionary(args, "stagingconstring");
                Globals.StagingDatabaseName = GetValueFromDictionary(args, "stagingdatabasename");

                if (Globals.IsSilentmode)
                {
                   Globals.OptionSetFile = GetValueFromDictionary(args, "optionfile");
                   Globals.FieldMappingfile = GetValueFromDictionary(args, "mappingfile");
                }
                else
                {
                    Globals.JobId = Convert.ToInt32(GetValueFromDictionary(args, "jobid"));
                    Globals.OptionSetId = Convert.ToInt32(GetValueFromDictionary(args, "optionsetid"));
                    Globals.FieldMappingfile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImportResources", "fieldsmapping.json");
                }

                LoggingProcess.ProcessLogger(Globals.FieldMappingfile, (int)LoggingProcess.LogType.Information, Globals);
                LoggingProcess.ProcessLogger(AppDomain.CurrentDomain.BaseDirectory, (int)LoggingProcess.LogType.Information, Globals);

                Globals.DatabaseType = GetValueFromDictionary(args, "databasetype");
                Globals.RiskmasterAPI = GetValueFromDictionary(args, "RiskmasterAPI");
                Globals.ClaimsAPI = GetValueFromDictionary(args, "DataAnalyticsAPI");
                Globals.HTTPClientTimeOut = GetValueFromDictionary(args, "HTTPClientTimeOut");

                ConfigServices ConfigServices = new ConfigServices();
                var serviceProvider = ConfigServices.ConfigureServices(Globals);
                var loggingProcess = serviceProvider.GetService<ILoggingProcess>();
                InitiateProcess(serviceProvider, loggingProcess, Globals);
                loggingProcess.CreateLogfiles(Globals);

                if (Globals.JobId > 0)
                {
                    response= AttachTMfiles();
                    var objDiary = serviceProvider.GetService<IDiary>();
                    objDiary.CreateDiaryDataVerification(Globals);
                    objDiary.CreateDiaryForValidation(Globals);//psable added for dairy send changes
                }
            }

            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message + " " + ex.InnerException, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
            finally
            {

                if (File.Exists(Globals.FileName))
                {
                    File.Delete(Globals.FileName);
                }

            }
            return response;
        }
        private dynamic AttachTMfiles()
        {
            List<TaskManagerLogsModel> listTaskManagerLogsModel = new List<TaskManagerLogsModel>();
            
            try
            {

                TaskManagerLogsModel TaskManagerLogsModel;
                if (File.Exists(Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + Globals.ProcessLog + "_" + Globals.JobId + ".csv"))
                {
                    TaskManagerLogsModel = new TaskManagerLogsModel
                    {
                        FileExtension = "csv",
                        FileContent = Convert.ToBase64String(File.ReadAllBytes(Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + Globals.ProcessLog + "_" + Globals.JobId + ".csv")),
                        FileName = Globals.ProcessLog,
                        JobId = Globals.JobId
                    };
                    listTaskManagerLogsModel.Add(TaskManagerLogsModel);
                    File.Delete(Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + Globals.ProcessLog + "_" + Globals.JobId + ".csv");
                }
                if (File.Exists(Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + Globals.ImportErrors + "_" + Globals.JobId + ".csv"))
                {
                    TaskManagerLogsModel = new TaskManagerLogsModel
                    {
                        FileExtension = "csv",
                        JobId = Globals.JobId,
                        FileName = Globals.ImportErrors,
                        FileContent = Convert.ToBase64String(File.ReadAllBytes(Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + Globals.ImportErrors + "_" + Globals.JobId + ".csv"))
                    };
                    listTaskManagerLogsModel.Add(TaskManagerLogsModel);
                    File.Delete(Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + Globals.ImportErrors + "_" + Globals.JobId + ".csv");
                }
                if (File.Exists(Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + Globals.ImportWarnings + "_" + Globals.JobId + ".csv"))
                {
                    TaskManagerLogsModel = new TaskManagerLogsModel
                    {
                        FileExtension = "csv",
                        FileName = Globals.ImportWarnings,
                        JobId = Globals.JobId,
                        FileContent = Convert.ToBase64String(File.ReadAllBytes(Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + Globals.ImportWarnings + "_" + Globals.JobId + ".csv"))
                    };
                    listTaskManagerLogsModel.Add(TaskManagerLogsModel);
                    File.Delete(Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + Globals.ImportWarnings + "_" + Globals.JobId + ".csv");
                }
                if (File.Exists(Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + Globals.ValidationErrors + "_" + Globals.JobId + ".csv"))
                {
                    TaskManagerLogsModel = new TaskManagerLogsModel
                    {
                        FileExtension = "csv",
                        JobId = Globals.JobId,
                        FileName = Globals.ValidationErrors,
                        FileContent = Convert.ToBase64String(File.ReadAllBytes(Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + Globals.ValidationErrors + "_" + Globals.JobId + ".csv"))
                    };
                    listTaskManagerLogsModel.Add(TaskManagerLogsModel);
                    File.Delete(Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + Globals.ValidationErrors + "_" + Globals.JobId + ".csv");
                }
                if (File.Exists(Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + Globals.ValidationWarnings + "_" + Globals.JobId + ".csv"))
                {
                    TaskManagerLogsModel = new TaskManagerLogsModel
                    {
                        FileExtension = "csv",
                        JobId = Globals.JobId,
                        FileName = Globals.ValidationWarnings,
                        FileContent = Convert.ToBase64String(File.ReadAllBytes(Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + Globals.ValidationWarnings + "_" + Globals.JobId + ".csv"))
                    };
                    listTaskManagerLogsModel.Add(TaskManagerLogsModel);
                    File.Delete(Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + Globals.ValidationWarnings + "_" + Globals.JobId + ".csv");
                }

                if (listTaskManagerLogsModel.Count > 0)
                {
                    CommonService Common = new CommonService();
                    string sURL = Globals.appsettingsConfig.rmAApiUrl + Path.AltDirectorySeparatorChar + "taskmanager/logs";
                    string response= Common.CallAPI(sURL, "POST", listTaskManagerLogsModel, Globals).Result;
                    return response;
                }
                return null;
            }
            catch (Exception e)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + e.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }


        private void GetOptionSet()
        {
            try
            {

                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.GetOptionset", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                ImportToolsOptionset ImportToolsOptionset=null;
                string soptionset;
                dynamic optionset = null;
                if (!Globals.IsSilentmode)
                {
                    CommonService Common = new CommonService();
                    string surl = Globals.appsettingsConfig.claimsApiUrl + "/dataanalytics/optionset/";
                    LoggingProcess.ProcessLogger(surl, (int)LoggingProcess.LogType.Information, Globals);
                    dynamic sResponse = Common.CallAPI(surl + Globals.OptionSetId, "GET", null, Globals).Result;//sbose34 changes for RMA - 103026

                    ImportToolsOptionset = Newtonsoft.Json.JsonConvert.DeserializeObject<ImportToolsOptionset>(sResponse);
                    var dynamic = JsonConvert.DeserializeObject<ExpandoObject>(sResponse);
                    Globals.ImportToolsOptionset = dynamic;
                }
                else
                {
                    
                    soptionset   = File.ReadAllText(Globals.OptionSetFile);
                    optionset = soptionset;
                    ImportToolsOptionset = Newtonsoft.Json.JsonConvert.DeserializeObject<ImportToolsOptionset>(soptionset);
                   var  dynamic = JsonConvert.DeserializeObject<ExpandoObject>(optionset);
                    Globals.ImportToolsOptionset = dynamic;
                }
                
                
                Globals.FileFormat = ImportToolsOptionset.FileFormat.ShortCode;
                Globals.ImportType = ImportToolsOptionset.ImportType;
                Globals.ImportTaskType = ImportToolsOptionset.ImportTaskType;
                Globals.Inputfilename = ImportToolsOptionset.FileName;
                Globals.Inputfilename = Globals.Inputfilename.Replace("." + Globals.FileFormat.ToLower(), "");
                Globals.DataVerification = ImportToolsOptionset.PerformDataVerification;
                Globals.AllowParallelProcessing = ImportToolsOptionset.AllowParallelProcessing;
                Globals.OptionsetName = ImportToolsOptionset.OptionsetName;
                Globals.PerformDataVerification = ImportToolsOptionset.PerformDataVerification;
                //psable added for RMA-102437
                
                Globals.DiaryNotificationToAdj = ImportToolsOptionset.DiaryNotificationToAdj;
                

                if (Globals.DataVerification)
                {
                    Globals.Mode = "DATAVERIFICATION";
                }
                else
                {
                    Globals.Mode = ImportToolsOptionset.ModeType.ShortCode;
                }
            }
            catch (Exception e)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + e.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }
        private string GetValueFromDictionary(Dictionary<string, string> dictKeys, string key)
        {
            if (dictKeys.ContainsKey(key))
            {
                return dictKeys[key];
            }
            else
            {
                Exception exception = new Exception(Globalization.GetString("Claims.Scheduler.ImportTool.InvalidArguments", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()));
                LoggingProcess.ProcessLogger(exception.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw exception;
            }
        }

    }
}
