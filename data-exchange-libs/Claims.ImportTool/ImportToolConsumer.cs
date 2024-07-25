using Claims.Common;
using Claims.ExceptionTypes;
using Claims.ImportExtract.Models;
using Claims.ImportTools.Helpers;
using ImportTools.Helpers;
using ImportTools.Interfaces;
using ImportTools.Models;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;


namespace Claims.ImportTools
{
    //sbose34 changes static class to non static class
    public class ImportToolConsumer
    {
        public enum OptionsetKeys
        {
            MainTab,
            GlobalTab,
            PaymentTab
        }
        readonly Globals Globals = new Globals();
        bool result = true;
        private void InitiateProcess(ServiceProvider serviceProvider, ILoggingProcess _Logger, Globals Globals)
        {
            try
            {
                
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ProcessStarted", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);

                CommonService.GetConfiguration(Globals);
                GetOptionSet();

                var objConsumer = serviceProvider.GetService<Consumer>();
                var _DbLayer = serviceProvider.GetService<IdatabaseCommonLayer>();

                BaseHelper baseHelper = new BaseHelper(false, _DbLayer, _Logger, Globals);
                switch (Globals.Mode.ToUpper())
                {
                    case "READFILE":


                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ReadFileMode", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                        FileProcessing(_DbLayer, _Logger, baseHelper,objConsumer);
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
                            FileProcessing(_DbLayer, _Logger, baseHelper, objConsumer);
                            LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.FileProcessed", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                            objConsumer.ValidateData(Globals);
                        }
                        //sbose34 added for standalone application
                        else
                        {
                            BaseHelper.ReadMetaData(Globals);
                            objConsumer.ValidateData(Globals);
                        }

                        break;
                    case "DATAIMPORT":
                        //sbose34 added for standalone application
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.DataImportMode", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);

                        BaseHelper.ReadMetaData(Globals);
                        objConsumer.SaveDatatormA(Globals);
                        break;
                    case "BOTH":
                        Globals.ImportTaskSpecific = true;
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ValidationMode", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                        FileProcessing(_DbLayer, _Logger, baseHelper, objConsumer);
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

        public int InitiateImportProcess(Dictionary<string, string> args, Microsoft.Extensions.Logging.ILogger jobLogger)
        {
            try
            {
                Globals.Logger = jobLogger;
                Globals.ClientId = GetValueFromDictionary(args, "clientid");
                Globals.LanguageCode = GetValueFromDictionary(args, "languageCode");

                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ParsingArguments", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);

                Globals.IsSilentmode = Convert.ToBoolean(GetValueFromDictionary(args, "silentmode"));
              
                    if (args.Count != 18)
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
                Globals.DatabaseType = GetValueFromDictionary(args, "databasetype");
                Globals.RiskmasterAPI = GetValueFromDictionary(args, "RiskmasterAPI");
                Globals.ClaimsAPI = GetValueFromDictionary(args, "DataAnalyticsAPI");
                Globals.ImportToolAPI = GetValueFromDictionary(args, "ImportToolAPI");
                Globals.AssureClaimsFileUploadAPI = GetValueFromDictionary(args, "AssureClaimsFileUploadAPI");
                Globals.HTTPClientTimeOut = GetValueFromDictionary(args, "HTTPClientTimeOut");
                ConfigServices ConfigServices = new ConfigServices();
                var serviceProvider = ConfigServices.ConfigureServices(Globals);
                var loggingProcess = serviceProvider.GetService<ILoggingProcess>();
                InitiateProcess(serviceProvider, loggingProcess, Globals);
                loggingProcess.CreateLogfiles(Globals);

                if (Globals.JobId > 0)
                {
                    AttachTMfiles();
                    var objDiary = serviceProvider.GetService<IDiary>();
                    objDiary.CreateDiaryDataVerification(Globals);
                    objDiary.CreateDiaryForValidation(Globals);//psable added for dairy send changes
                }
                if (Globals.validationerrorcount > 0)
                {
                    return (int)SchedulerJobStatusCodes.CompletedWithValidationErrors;
                }
                else if (Globals.importerrorcount > 0) 
                {
                    return (int)SchedulerJobStatusCodes.CompletedWithErrors;
                }
                else
                {
                    return (int)SchedulerJobStatusCodes.Completed;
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
        }
        private void AttachTMfiles()
        {
            List<TaskManagerLogsModel> listTaskManagerLogsModel = new List<TaskManagerLogsModel>();
            
                TaskManagerLogsModel TaskManagerLogsModel;

                if (File.Exists(Globals.FileName) && (!string.IsNullOrEmpty(Globals.Inputfilename)))
                {
                    TaskManagerLogsModel = new TaskManagerLogsModel
                    {
                        FileExtension = System.IO.Path.GetExtension(Globals.Inputfilename).TrimStart('.'),
                        FileName = System.IO.Path.GetFileNameWithoutExtension(Globals.Inputfilename),
                        JobId = Globals.JobId,
                        FileContent = Convert.ToBase64String(File.ReadAllBytes(Globals.FileName))
                    };
                    listTaskManagerLogsModel.Add(TaskManagerLogsModel);

                }
                    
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
                    var response= Common.CallAPI(sURL, "POST", listTaskManagerLogsModel, Globals).Result;
                    ApiMessage apiMsg = JsonConvert.DeserializeObject<ApiMessage>(response);
                    if (apiMsg != null && !string.IsNullOrEmpty(apiMsg.Message))
                    {
                        throw new RMAppException(Globalization.GetString("Claims.Scheduler.ImportTool.AttachTmJob", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + apiMsg.Message);
                    }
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
                Globals.UploadId = ImportToolsOptionset.UploadId;
                Globals.DataVerification = ImportToolsOptionset.PerformDataVerification;
                Globals.AllowParallelProcessing = ImportToolsOptionset.AllowParallelProcessing;
                Globals.ExcludedProcessorCount = ImportToolsOptionset.ExcludedProcessorCount;
                Globals.OptionsetName = ImportToolsOptionset.OptionsetName;
                Globals.PerformDataVerification = ImportToolsOptionset.PerformDataVerification;
                Globals.SupplementalMappingType = ImportToolsOptionset.SupplementalMappingType; //added  for supplementals
                //psable added for RMA-102437
                
                Globals.DiaryNotificationToAdj = ImportToolsOptionset.DiaryNotificationToAdj;
                Globals.DiaryNotificationToUser = ImportToolsOptionset.DiaryNotificationToUser;
                Globals.DiaryUser = ImportToolsOptionset.DiaryUser;
                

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
                // Handle the optionset compatibility
                bool isKeyPresent = CheckOtionsetCompatibility(Globals.ImportToolsOptionset);

                if (isKeyPresent)
                {
                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ExceptionOptionset", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Error, Globals);
                }
                else
                {
                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + e.Message, (int)LoggingProcess.LogType.Error, Globals);
                }
                throw;
            }
        }
        private bool CheckOtionsetCompatibility(dynamic jsonResponse)
        {
            if (jsonResponse == null)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Error, Globals);
                return false;
            }

            if (jsonResponse is IDictionary<string, object> dictionary)
            {
                bool isPresent = Enum.GetValues(typeof(OptionsetKeys))
                    .Cast<OptionsetKeys>()
                    .Any(key => dictionary.ContainsKey(key.ToString()));

                return isPresent;
            }
            else
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Error, Globals);
            }

            return false;
        }
        private string GetValueFromDictionary(Dictionary<string, string> dictKeys, string key)
        {
            if (dictKeys.TryGetValue(key,out string KeyValue))
            {
                return KeyValue;
            }
            else
            {
                Exception exception = new Exception(Globalization.GetString("Claims.Scheduler.ImportTool.InvalidArguments", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()));
                LoggingProcess.ProcessLogger(exception.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw exception;
            }
        }

        private void FileProcessing(IdatabaseCommonLayer _DbLayer,ILoggingProcess _Logger,BaseHelper baseHelper,Consumer objConsumer)
        {
            
            LoggingProcess.ProcessLogger(Globals.FileFormat + " " + Globalization.GetString("Claims.Scheduler.ImportTool.FileProcessing", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
            baseHelper.ReadConfig(Globals);
            if (Globals.HeaderRawConfig != null && Globals.TrailerRawConfig != null)
            {
                LoggingProcess.ProcessLogger(Globals.FileFormat + " " + Globalization.GetString("Claims.Scheduler.ImportTool.ProcessHeaderTrailerFileforAuthentication", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                result = ProcessFileAuthentication.FileAuthentication(_DbLayer, _Logger, Globals);
            }
            if (result)
            {
                objConsumer.ProcessData(Globals.Metadata.Seperator, Globals);
            }
        }
        

    }
}
