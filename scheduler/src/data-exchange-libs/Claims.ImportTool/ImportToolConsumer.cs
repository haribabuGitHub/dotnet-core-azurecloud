using ImportTools.Helpers;
using ImportTools.Interfaces;
using ImportTools.Models;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.IO;

namespace Claims.ImportTools
{
    public static class ImportToolConsumer
    {
        private static void InitiateProcess(ServiceProvider serviceProvider, ILoggingProcess _Logger)
        {
            try
            {

                LoggingProcess.ProcessLogger("Process started. ", (int)LoggingProcess.LogType.Information);

                Common.GetConfiguration();

                GetOptionSet();

                var objConsumer = serviceProvider.GetService<Consumer>();
                var _DbLayer = serviceProvider.GetService<IdatabaseCommonLayer>();

                BaseHelper baseHelper = new BaseHelper(false, _DbLayer, _Logger);
                switch (Globals.ImportToolsOptionset.MainTab.Mode)
                {
                    case "READFILE":

                        LoggingProcess.ProcessLogger("Read File mode.", (int)LoggingProcess.LogType.Information);
                        switch (Globals.FileFormat)
                        {
                            case "MDB":

                                LoggingProcess.ProcessLogger("Process mdb.", (int)LoggingProcess.LogType.Information);
                                objConsumer.ProcessMdbData(' ');
                                break;
                            case "CSV":

                                LoggingProcess.ProcessLogger("Process csv.", (int)LoggingProcess.LogType.Information);
                                objConsumer.ProcessCsvData(','); break;
                            case "PIPE":

                                LoggingProcess.ProcessLogger("Process PIPE.", (int)LoggingProcess.LogType.Information);
                                objConsumer.ProcessCsvData('|'); break;
                            case "PIPEMULTIPLESPLITS":

                                LoggingProcess.ProcessLogger("Process PIPEMULTIPLESPILITS.", (int)LoggingProcess.LogType.Information);
                                objConsumer.ProcessPipeHL('|'); break; //sbose34 changes for pipe
                            case "ACCOUNT_NUMBER_LENGTH_10":

                                LoggingProcess.ProcessLogger("Process PIPEMULTIPLESPILITS.", (int)LoggingProcess.LogType.Information);
                                objConsumer.ProcessTextData(' '); break; //sbose34 added for PPY
                            case "MDBCORVEL":

                                LoggingProcess.ProcessLogger("Process mdb corvel.", (int)LoggingProcess.LogType.Information);
                                objConsumer.ProcessMdbCorvel(' ');
                                break;
                            case "PIPECORVEL":

                                LoggingProcess.ProcessLogger("Process pipe corvel.", (int)LoggingProcess.LogType.Information);
                                objConsumer.ProcessPIPECorvel('|');
                                break;
                            case "ACCOUNT_NUMBER_LENGTH_13":

                                LoggingProcess.ProcessLogger("Process 13-Digit Account Number File.", (int)LoggingProcess.LogType.Information);
                                objConsumer.ProcessTextData(' '); break; //sbose34 added for PPY
                            case "XML":

                                LoggingProcess.ProcessLogger("Process for XML File.", (int)LoggingProcess.LogType.Information);
                                objConsumer.ProcessXML(' ');
                                break; // sbose34 added for BEAKON

                        }
                        break;
                    case "DATAVERIFICATION":
                        Globals.ImportTaskSpecific = true;
                        LoggingProcess.ProcessLogger("Data verification.", (int)LoggingProcess.LogType.Information);
                        objConsumer.DataVerification();
                        LoggingProcess.ProcessLogger("Validation mode.", (int)LoggingProcess.LogType.Information);
                        objConsumer.ValidateData();
                        LoggingProcess.ProcessLogger("data import mode.", (int)LoggingProcess.LogType.Information);
                        objConsumer.SaveDatatormA();
                        break;
                    case "VALIDATION":
                        LoggingProcess.ProcessLogger("Validation mode.", (int)LoggingProcess.LogType.Information);
                        if (!Globals.IsSilentmode)
                        {
                            Globals.ImportTaskSpecific = true;
                            switch (Globals.FileFormat)
                            {
                                case "MDB":
                                    LoggingProcess.ProcessLogger("Process mdb.", (int)LoggingProcess.LogType.Information);
                                    objConsumer.ProcessMdbData(' ');
                                    break;
                                case "CSV":
                                    LoggingProcess.ProcessLogger("Process csv.", (int)LoggingProcess.LogType.Information);
                                    objConsumer.ProcessCsvData(','); break;
                                case "PIPE":
                                    LoggingProcess.ProcessLogger("Process PIPE.", (int)LoggingProcess.LogType.Information);
                                    objConsumer.ProcessCsvData('|'); break;
                                case "PIPEMULTIPLESPLITS":
                                    LoggingProcess.ProcessLogger("Process PIPEMULTIPLESPILITS.", (int)LoggingProcess.LogType.Information);
                                    objConsumer.ProcessPipeHL('|'); break; //sbose34 changes for pipe
                                case "ACCOUNT_NUMBER_LENGTH_10":
                                    LoggingProcess.ProcessLogger("Process 10-Digit Account Number File", (int)LoggingProcess.LogType.Information);
                                    objConsumer.ProcessTextData(' '); break; ////sbose34 added for PPY
                                case "MDBCORVEL":
                                    LoggingProcess.ProcessLogger("Process mdb corvel.", (int)LoggingProcess.LogType.Information);
                                    objConsumer.ProcessMdbCorvel(' ');
                                    break;
                                case "PIPECORVEL":
                                    LoggingProcess.ProcessLogger("Process pipe corvel.", (int)LoggingProcess.LogType.Information);
                                    objConsumer.ProcessPIPECorvel('|');
                                    break;
                                case "ACCOUNT_NUMBER_LENGTH_13":
                                    LoggingProcess.ProcessLogger("Process 13-Digit Account Number File.", (int)LoggingProcess.LogType.Information);
                                    objConsumer.ProcessTextData(' '); break; //sbose34 added for PPY
                                case "XML":
                                    LoggingProcess.ProcessLogger("Process for XML File.", (int)LoggingProcess.LogType.Information);
                                    objConsumer.ProcessXML(' ');
                                    break; // sbose34 added for BEAKON

                            }
                            LoggingProcess.ProcessLogger("File Processed.", (int)LoggingProcess.LogType.Information);
                            objConsumer.ValidateData();
                        }
                        //sbose34 added for standalone application
                        else
                        {
                            baseHelper.ReadMetaData();
                            objConsumer.ValidateData();
                        }

                        break;
                    case "DATAIMPORT":
                        //sbose34 added for standalone application
                        LoggingProcess.ProcessLogger("data import mode.", (int)LoggingProcess.LogType.Information);

                        baseHelper.ReadMetaData();
                        objConsumer.SaveDatatormA();
                        break;
                    case "BOTH":
                        Globals.ImportTaskSpecific = true;
                        LoggingProcess.ProcessLogger("Validation mode.", (int)LoggingProcess.LogType.Information);
                        //if (!Globals.IsSilentmode)
                        {
                            switch (Globals.FileFormat)
                            {
                                case "MDB":
                                    LoggingProcess.ProcessLogger("Process mdb.", (int)LoggingProcess.LogType.Information);
                                    objConsumer.ProcessMdbData(' ');
                                    break;
                                case "CSV":
                                    LoggingProcess.ProcessLogger("Process csv.", (int)LoggingProcess.LogType.Information);
                                    objConsumer.ProcessCsvData(','); break;
                                case "PIPE":
                                    LoggingProcess.ProcessLogger("Process PIPE.", (int)LoggingProcess.LogType.Information);
                                    objConsumer.ProcessCsvData('|'); break;
                                case "PIPEMULTIPLESPLITS":
                                    LoggingProcess.ProcessLogger("Process PIPEMULTIPLESPILITS.", (int)LoggingProcess.LogType.Information);
                                    objConsumer.ProcessPipeHL('|'); break; //sbose34 changes for pipe
                                case "ACCOUNT_NUMBER_LENGTH_10":
                                    LoggingProcess.ProcessLogger("Process 10-Digit Account Number File.", (int)LoggingProcess.LogType.Information);
                                    objConsumer.ProcessTextData(' ');
                                    break; ////sbose34 added for PPY
                                case "MDBCORVEL":
                                    LoggingProcess.ProcessLogger("Process mdb corvel.", (int)LoggingProcess.LogType.Information);
                                    objConsumer.ProcessMdbCorvel(' ');
                                    break;
                                case "PIPECORVEL":
                                    LoggingProcess.ProcessLogger("Process pipe corvel.", (int)LoggingProcess.LogType.Information);
                                    objConsumer.ProcessPIPECorvel('|');
                                    break;
                                case "ACCOUNT_NUMBER_LENGTH_13":
                                    LoggingProcess.ProcessLogger("Process 13-Digit Account Number File.", (int)LoggingProcess.LogType.Information);
                                    objConsumer.ProcessTextData(' ');
                                    break; //sbose34 added for PPY
                                case "XML":
                                    LoggingProcess.ProcessLogger("Process for XML File.", (int)LoggingProcess.LogType.Information);
                                    objConsumer.ProcessXML(' ');
                                    break; // sbose34 added for BEAKON


                            }
                            LoggingProcess.ProcessLogger("File Processed.", (int)LoggingProcess.LogType.Information);
                            LoggingProcess.ProcessLogger("Validate Data.", (int)LoggingProcess.LogType.Information);
                            objConsumer.ValidateData();
                            LoggingProcess.ProcessLogger("Validation Done.", (int)LoggingProcess.LogType.Information);
                        }
                        LoggingProcess.ProcessLogger("data import mode.", (int)LoggingProcess.LogType.Information);
                        objConsumer.SaveDatatormA();
                        break;
                }


                LoggingProcess.ProcessLogger("Process completed.", (int)LoggingProcess.LogType.Information);
            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(ex.Message, (int)LoggingProcess.LogType.Error);
                throw;
            }
        }
        public static void InitiateImportProcess(Dictionary<string, string> args, Microsoft.Extensions.Logging.ILogger jobLogger)
        {


            try
            {
                Globals.Logger = jobLogger;

                LoggingProcess.ProcessLogger("Parsing arguments. ", (int)LoggingProcess.LogType.Information);

                Globals.IsSilentmode = Convert.ToBoolean(GetValueFromDictionary(args, "isSilentmode"));
                Globals.DataVerification = Convert.ToBoolean(GetValueFromDictionary(args, "dataVerification"));
                if (Globals.IsSilentmode)
                {
                    if (args.Count != 15)
                    {
                        Exception exception = new Exception("Incorrect Number of Arguments (16 are required)");
                        LoggingProcess.ProcessLogger(exception.Message, (int)LoggingProcess.LogType.Error);
                        throw exception;
                    }
                }
                else
                {
                    if (args.Count != 17)
                    {
                        Exception exception = new Exception("Invalid Arguments");
                        LoggingProcess.ProcessLogger(exception.Message, (int)LoggingProcess.LogType.Error);
                        throw exception;
                    }
                }
                Globals.DSNName = GetValueFromDictionary(args, "dsnName");
                Globals.UserName = GetValueFromDictionary(args, "userName");

                Globals.Password = GetValueFromDictionary(args, "password");
                Globals.ClientId = GetValueFromDictionary(args, "clientId");
                Globals.FileLocation = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImportResources");
                Globals.FileLocationType = GetValueFromDictionary(args, "fileLocationType");

                Globals.StagingConnectionString = GetValueFromDictionary(args, "stagingConnectionString");
                Globals.StagingDatabaseName = GetValueFromDictionary(args, "stagingDatabaseName");

                if (Globals.IsSilentmode)
                {
                    Globals.OptionSetFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImportResources", "optionset.json");
                    Globals.FieldMappingfile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImportResources", "fieldsmapping.json");
                }
                else
                {
                    Globals.JobId = Convert.ToInt32(GetValueFromDictionary(args, "jobid"));
                    Globals.OptionSetId = Convert.ToInt32(GetValueFromDictionary(args, "optionSetId"));
                    Globals.FieldMappingfile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImportResources", "fieldsmapping.json");
                }
                Globals.DatabaseType = GetValueFromDictionary(args, "DIStagingDatabaseType");
                Globals.RiskmasterAPI = GetValueFromDictionary(args, "RiskmasterAPI");
                Globals.HTTPClientTimeOut = GetValueFromDictionary(args, "HTTPClientTimeOut");


                var serviceProvider = ConfigServices.ConfigureServices();
                var loggingProcess = serviceProvider.GetService<ILoggingProcess>();

                InitiateProcess(serviceProvider, loggingProcess);
                loggingProcess.CreateLogfiles();

                if (Globals.JobId > 0)
                {
                    AttachTMfiles();
                    var objDiary = serviceProvider.GetService<IDiary>();
                    objDiary.CreateDiary();
                }
            }

            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(ex.Message + " " + ex.InnerException, (int)LoggingProcess.LogType.Error);
                throw;
            }
            finally
            {

                if (File.Exists(Globals.FileName))
                {
                    File.Delete(Globals.FileName);
                }
                if (!string.IsNullOrEmpty(Globals.AuthToken))
                {
                    Common.CallAPI("authentications/Logout", "DELETE", null);
                }
            }
        }
        private static void AttachTMfiles()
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
                if (listTaskManagerLogsModel.Count > 0)
                {
                    Common.CallAPI("taskmanager/logs", "POST", listTaskManagerLogsModel);
                }
            }
            catch (Exception e)
            {
                LoggingProcess.ProcessLogger(e.Message, (int)LoggingProcess.LogType.Error);
                throw;
            }
        }


        private static void GetOptionSet()
        {
            try
            {

                LoggingProcess.ProcessLogger("Get Optionset. ", (int)LoggingProcess.LogType.Information);
                ImportToolsOptionset ImportToolsOptionset;
                if (!Globals.IsSilentmode)
                {
                    string sResponse = Common.CallAPI("importtools/optionset/ImportTools/" + Globals.OptionSetId, "GET", null);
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

                if (Globals.DataVerification)
                {
                    Globals.ImportToolsOptionset.MainTab.Mode = "DATAVERIFICATION";
                }

            }
            catch (Exception e)
            {
                LoggingProcess.ProcessLogger(e.Message, (int)LoggingProcess.LogType.Error);
                throw;
            }
        }
        private static string GetValueFromDictionary(Dictionary<string, string> dictKeys, string key)
        {
            if (dictKeys.ContainsKey(key))
            {
                return dictKeys[key];
            }
            else
            {
                Exception exception = new Exception("Invalid arguments provided.");
                LoggingProcess.ProcessLogger(exception.Message, (int)LoggingProcess.LogType.Error);
                throw exception;
            }
        }

    }
}
