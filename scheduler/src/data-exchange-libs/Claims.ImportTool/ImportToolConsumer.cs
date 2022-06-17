using Claims.Common;
using ImportTools.Helpers;
using ImportTools.Interfaces;
using ImportTools.Models;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.IO;


namespace Claims.ImportTools
{
    //sbose34 changes static class to non static class
    public class ImportToolConsumer
    {
        readonly Globals Globals = new Globals();
        private void InitiateProcess(ServiceProvider serviceProvider, ILoggingProcess _Logger, Globals Globals)
        {
            try
            {
                CommonService Common = null;
                Common = new CommonService();


                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessStarted", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);

                Common.GetConfiguration(Globals);

                GetOptionSet();

                var objConsumer = serviceProvider.GetService<Consumer>();
                var _DbLayer = serviceProvider.GetService<IdatabaseCommonLayer>();

                BaseHelper baseHelper = new BaseHelper(false, _DbLayer, _Logger, Globals);
                switch (Globals.ImportToolsOptionset.MainTab.Mode)
                {
                    case "READFILE":


                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ReadFileMode", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                        switch (Globals.FileFormat)
                        {
                            case "MDB":

                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessMDB", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessMdbData(' ', Globals);
                                break;
                            case "CSV":

                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessCSV", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessCsvData(',', Globals); break;
                            case "PIPE":

                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessPIPE", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessCsvData('|', Globals); break;
                            case "PIPEMULTIPLESPLITS":

                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessPIPEMULTIPLESPILITS", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessPipeHL('|', Globals); break; //sbose34 changes for pipe
                            case "ACCOUNT_NUMBER_LENGTH_10":

                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.Process10DigitAccountNumberFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessTextData(' ', Globals); break; //sbose34 added for PPY
                            case "MDBCORVEL":

                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessMDBCorvel", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessMdbCorvel(' ', Globals);
                                break;
                            case "PIPECORVEL":

                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessPIPECorvel", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessPIPECorvel('|', Globals);
                                break;
                            case "ACCOUNT_NUMBER_LENGTH_13":

                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.Process13DigitAccountNumberFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessTextData(' ', Globals); break; //sbose34 added for PPY
                            case "XML":

                                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessXMLFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                objConsumer.ProcessXML(' ', Globals);
                                break; // sbose34 added for BEAKON

                        }
                        break;
                    case "DATAVERIFICATION":
                        Globals.ImportTaskSpecific = true;
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.DataVerification", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                        objConsumer.DataVerification(Globals);
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ValidationMode", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                        objConsumer.ValidateData(Globals);
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.DataImportMode", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                        objConsumer.SaveDatatormA(Globals);
                        break;
                    case "VALIDATION":
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ValidationMode", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                        if (!Globals.IsSilentmode)
                        {
                            Globals.ImportTaskSpecific = true;
                            switch (Globals.FileFormat)
                            {
                                case "MDB":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessMDB", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessMdbData(' ', Globals);
                                    break;
                                case "CSV":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessCSV", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessCsvData(',', Globals); break;
                                case "PIPE":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessPIPE", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessCsvData('|', Globals); break;
                                case "PIPEMULTIPLESPLITS":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessPIPEMULTIPLESPILITS", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessPipeHL('|', Globals); break; //sbose34 changes for pipe
                                case "ACCOUNT_NUMBER_LENGTH_10":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.Process10DigitAccountNumberFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessTextData(' ', Globals); break; ////sbose34 added for PPY
                                case "MDBCORVEL":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessMDBCorvel", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessMdbCorvel(' ', Globals);
                                    break;
                                case "PIPECORVEL":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessPIPECorvel", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessPIPECorvel('|', Globals);
                                    break;
                                case "ACCOUNT_NUMBER_LENGTH_13":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.Process13DigitAccountNumberFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessTextData(' ', Globals); break; //sbose34 added for PPY
                                case "XML":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessXMLFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessXML(' ', Globals);
                                    break; // sbose34 added for BEAKON

                            }
                            LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.FileProcessed", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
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
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.DataImportMode", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);

                        baseHelper.ReadMetaData(Globals);
                        objConsumer.SaveDatatormA(Globals);
                        break;
                    case "BOTH":
                        Globals.ImportTaskSpecific = true;
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ValidationMode", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                        //if (!Globals.IsSilentmode)
                        {
                            switch (Globals.FileFormat)
                            {
                                case "MDB":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessMDB", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessMdbData(' ', Globals);
                                    break;
                                case "CSV":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessCSV", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessCsvData(',', Globals); break;
                                case "PIPE":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessPIPE", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessCsvData('|', Globals); break;
                                case "PIPEMULTIPLESPLITS":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessPIPEMULTIPLESPILITS", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessPipeHL('|', Globals); break; //sbose34 changes for pipe
                                case "ACCOUNT_NUMBER_LENGTH_10":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.Process10DigitAccountNumberFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessTextData(' ', Globals);
                                    break; ////sbose34 added for PPY
                                case "MDBCORVEL":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessMDBCorvel", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessMdbCorvel(' ', Globals);
                                    break;
                                case "PIPECORVEL":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessPIPECorvel", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessPIPECorvel('|', Globals);
                                    break;
                                case "ACCOUNT_NUMBER_LENGTH_13":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.Process13DigitAccountNumberFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessTextData(' ', Globals);
                                    break; //sbose34 added for PPY
                                case "XML":
                                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessXMLFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                                    objConsumer.ProcessXML(' ', Globals);
                                    break; // sbose34 added for BEAKON


                            }
                            LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.FileProcessed", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                            LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ValidateData", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                            objConsumer.ValidateData(Globals);
                            LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ValidationDone", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                        }
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.DataImportMode", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                        objConsumer.SaveDatatormA(Globals);
                        break;
                }


                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ProcessCompleted", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }
        public void InitiateImportProcess(Dictionary<string, string> args, Microsoft.Extensions.Logging.ILogger jobLogger)
        {


            try
            {
                Globals.Logger = jobLogger;
                Globals.ClientId = GetValueFromDictionary(args, "clientid");
                Globals.LanguageCode = GetValueFromDictionary(args, "languageCode");

                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.ParsingArguments", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);

                Globals.IsSilentmode = Convert.ToBoolean(GetValueFromDictionary(args, "silentmode"));

                if (Globals.IsSilentmode)
                {
                    if (args.Count != 12)
                    {
                        Exception exception = new Exception(Globalization.GetString("Claims.Scheduler.ImportExport.InvalidArguments", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()));
                        LoggingProcess.ProcessLogger(exception.Message, (int)LoggingProcess.LogType.Error, Globals);
                        throw exception;
                    }
                }
                else
                {
                    if (args.Count != 15)
                    {
                        Exception exception = new Exception(Globalization.GetString("Claims.Scheduler.ImportExport.InvalidArguments", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()));
                        LoggingProcess.ProcessLogger(exception.Message, (int)LoggingProcess.LogType.Error, Globals);
                        throw exception;
                    }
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
                    Globals.OptionSetFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImportResources", "optionset.json");
                    Globals.FieldMappingfile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImportResources", "fieldsmapping.json");
                }
                else
                {
                    Globals.JobId = Convert.ToInt32(GetValueFromDictionary(args, "jobid"));
                    Globals.OptionSetId = Convert.ToInt32(GetValueFromDictionary(args, "optionsetid"));
                    Globals.FieldMappingfile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImportResources", "fieldsmapping.json");
                }
                Globals.DatabaseType = GetValueFromDictionary(args, "databasetype");
                Globals.RiskmasterAPI = GetValueFromDictionary(args, "RiskmasterAPI");
                Globals.HTTPClientTimeOut = GetValueFromDictionary(args, "HTTPClientTimeOut");

                ConfigServices ConfigServices = new ConfigServices();
                var serviceProvider = ConfigServices.ConfigureServices(Globals);
                var loggingProcess = serviceProvider.GetService<ILoggingProcess>();
                InitiateProcess(serviceProvider, loggingProcess, Globals);
                loggingProcess.CreateLogfiles(Globals);

                LoggingProcess.ProcessLogger("Reach To check JobID-"+ Globals.JobId.ToString() + "to create AttachTMfiles", (int)LoggingProcess.LogType.Information, Globals);
                LoggingProcess.ProcessLogger("Reach To check OptionSetId-" + Globals.OptionSetId.ToString(), (int)LoggingProcess.LogType.Information, Globals);

                if (Globals.JobId > 0)
                {
                    AttachTMfiles();
                    var objDiary = serviceProvider.GetService<IDiary>();
                    objDiary.CreateDiary(Globals);
                }
            }

            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message + " " + ex.InnerException, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
            finally
            {

                if (File.Exists(Globals.FileName))
                {
                    File.Delete(Globals.FileName);
                }

            }
        }
        private void AttachTMfiles()
        {
            LoggingProcess.ProcessLogger("Reach To create AttachTMfiles", (int)LoggingProcess.LogType.Information, Globals);

            List<TaskManagerLogsModel> listTaskManagerLogsModel = new List<TaskManagerLogsModel>();
            try
            {

                TaskManagerLogsModel TaskManagerLogsModel;
                if (File.Exists(Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + Globals.ProcessLog + "_" + Globals.JobId + ".csv"))
                {
                    LoggingProcess.ProcessLogger("Reach To ProcessLog", (int)LoggingProcess.LogType.Information, Globals);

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
                    LoggingProcess.ProcessLogger("Reach To ImportErrors", (int)LoggingProcess.LogType.Information, Globals);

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
                    LoggingProcess.ProcessLogger("Reach To ImportWarnings", (int)LoggingProcess.LogType.Information, Globals);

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
                    LoggingProcess.ProcessLogger("Reach To ValidationError", (int)LoggingProcess.LogType.Information, Globals);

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

                LoggingProcess.ProcessLogger("JobID-" + Globals.JobId.ToString(), (int)LoggingProcess.LogType.Information, Globals);
                LoggingProcess.ProcessLogger("OptionSetID-" + Globals.OptionSetId.ToString(), (int)LoggingProcess.LogType.Information, Globals);
                if (listTaskManagerLogsModel.Count > 0)
                {
                    LoggingProcess.ProcessLogger("Taskmanager log CallAPI", (int)LoggingProcess.LogType.Information, Globals);
                    CommonService Common = new CommonService();
                    Common.CallAPI("taskmanager/logs", "POST", listTaskManagerLogsModel, Globals);
                    LoggingProcess.ProcessLogger("JobID-"+Globals.JobId.ToString(), (int)LoggingProcess.LogType.Information, Globals);
                    LoggingProcess.ProcessLogger("OptionSetID-" + Globals.OptionSetId.ToString(), (int)LoggingProcess.LogType.Information, Globals);

                }
            }
            catch (Exception e)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + e.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }


        private void GetOptionSet()
        {
            try
            {

                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.GetOptionset", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                ImportToolsOptionset ImportToolsOptionset;
                if (!Globals.IsSilentmode)
                {
                    CommonService Common = new CommonService();
                    string sResponse = Common.CallAPI("importtools/optionset/" + Globals.OptionSetId, "GET", null, Globals);
                    ImportToolsOptionset = Newtonsoft.Json.JsonConvert.DeserializeObject<ImportToolsOptionset>(sResponse);
                }
                else
                {
                    string soptionset = File.ReadAllText(Globals.OptionSetFile);
                    ImportToolsOptionset = Newtonsoft.Json.JsonConvert.DeserializeObject<ImportToolsOptionset>(soptionset);
                }
                Globals.ImportToolsOptionset = ImportToolsOptionset;


                Globals.FileFormat = Globals.ImportToolsOptionset.MainTab.FileFormat.ShortCode;
                Globals.ImportType = Globals.ImportToolsOptionset.MainTab.ImportType.ShortCode;
                Globals.Inputfilename = Globals.ImportToolsOptionset.GlobalTab.FileName;
                Globals.Inputfilename = Globals.Inputfilename.Replace("." + Globals.FileFormat.ToLower(), "");
                Globals.DataVerification = Globals.ImportToolsOptionset.GlobalTab.PerformDataVerification;

                if (Globals.DataVerification)
                {
                    Globals.ImportToolsOptionset.MainTab.Mode = "DATAVERIFICATION";
                }

            }
            catch (Exception e)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + e.Message, (int)LoggingProcess.LogType.Error, Globals);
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
                Exception exception = new Exception(Globalization.GetString("Claims.Scheduler.ImportExport.InvalidArguments", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()));
                LoggingProcess.ProcessLogger(exception.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw exception;
            }
        }

    }
}
