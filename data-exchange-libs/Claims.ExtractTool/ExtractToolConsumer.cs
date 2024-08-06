using System;
using System.Collections.Generic;
using System.IO;
using Claims.Common;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Newtonsoft.Json;
using Claims.ExtractTool.Services;
using System.Net.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Linq;
using Claims.Security.Encryption;
using System.Diagnostics;
using Claims.ImportExtract.Models;
using System.Net;
using Claims.Models;

namespace Claims.ExtractTool
{
    public class ExtractToolConsumer
    {
        private readonly Globals oGlobals;
        private readonly Dictionary<string, string> dictGlobals;        
        ILogger _jobLogger;
        public ExtractToolConsumer()
        {
            oGlobals = new Globals();
            dictGlobals = new Dictionary<string, string>();
        }
        
        public IDictionary<string, ExtractToolResponse> InitiateExtractProcess(Dictionary<string, string> DicParms, ILogger jobLogger, ConnectionStrings connectionStrings = null, IConfiguration configuration = null)
        {
            this._jobLogger = jobLogger;
            LogService logService = null;
            
            try
            {
                oGlobals.ClientId = GetValueFromDictionary(DicParms, "clientid");
                oGlobals.LanguageCode = GetValueFromDictionary(DicParms, "languageCode");
                oGlobals.ConnectionStrings = connectionStrings;
                oGlobals.Configuration = configuration;
                Initialize();
                if (_jobLogger != null)
                {
                    WriteInJobLogger(Globalization.GetString("Claims.Scheduler.ExtractTool.ProcessStarted", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode));                    
                }        
                dictGlobals.Add("LanguageCode", oGlobals.LanguageCode);
                dictGlobals.Add("clientid", oGlobals.ClientId);                
                GetParameters(DicParms);
                SetJobFilesDirectory();                
                GetOptionSet(DicParms);
                SetOutPutFileName();
                logService = new LogService(oGlobals, _jobLogger);
               

                var builder = Host.CreateDefaultBuilder()
                    .ConfigureAppConfiguration(config =>
                    {
                        config.AddJsonFile(oGlobals.MappingFile);
                        config.AddInMemoryCollection(dictGlobals);                        
                    })
                    .ConfigureServices((ctx, services) =>
                    {
                        services.AddHttpClient();
                        services.AddSingleton(typeof(LogService), logService);
                        services.AddSingleton(typeof(Globals), oGlobals);
                        services.ConfigureServices(ctx.Configuration);
                        
                    })
                    .Build();

                var service = builder.Services.GetRequiredService<IExtractToolService>();                
                service.Begin();                
                builder.StopAsync();                
            }
            catch (Exception ex)
            {
                string Message = GetExceptionInfo(ex, oGlobals);
                if (_jobLogger != null)
                {
                    _jobLogger.LogError("{Message}", Message);

                }
                else
                {
                    Console.WriteLine(Message);
                }
                if (logService != null)
                {
                    logService.WriteProcessLog(null);
                    logService.WriteValidationLog(null);
                    logService.WriteInformationLog(null);

                }
                throw;
            }
            if(oGlobals.APIResponse == null)
            {
                oGlobals.APIResponse = new Dictionary<string, ExtractToolResponse>();
            }
            if (oGlobals.IsAPIExport)
            {
                if (oGlobals.ExtractToolCompletionCodes.Any(x => x == SchedulerJobStatusCodes.CompletedWithErrors))
                {
                    oGlobals.APIResponse.Add("completioncode", new ExtractToolResponse() { HttpResponseStatus = HttpStatusCode.InternalServerError });
                }
                else
                {
                    oGlobals.APIResponse.Add("completioncode", new ExtractToolResponse() { HttpResponseStatus = HttpStatusCode.OK });
                }
            }
            else if (oGlobals.ExtractToolCompletionCodes.Any(x => x == SchedulerJobStatusCodes.CompletedWithErrors))
            {
                oGlobals.APIResponse.Add("completioncode", new ExtractToolResponse() { CompletionCode = SchedulerJobStatusCodes.CompletedWithErrors });
            }
            else if(oGlobals.ExtractToolCompletionCodes.Any(x => x == SchedulerJobStatusCodes.CompletedWithValidationErrors))
            {
                oGlobals.APIResponse.Add("completioncode", new ExtractToolResponse() { CompletionCode = SchedulerJobStatusCodes.CompletedWithValidationErrors });
            }
            else
            {
                oGlobals.APIResponse.Add("completioncode", new ExtractToolResponse() { CompletionCode = SchedulerJobStatusCodes.Completed });
            }

            return oGlobals.APIResponse;
        }

        private static string GetExceptionInfo(Exception exception, Globals oGlobals)
        {
            ExceptionInfo exceptionInfo = new ExceptionInfo();
            
            // Get stack trace and frame for the exception with source file information
            var st = new StackTrace(exception, true);
            var frame = st.GetFrame(0);
            string ErrorOccurred = Globalization.GetString("Claims.Scheduler.ExtractTool.ErrOccurred", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode);
            string Errormessage = Globalization.GetString("Claims.Scheduler.ExtractTool.Errmessage", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode);

            // Get the Class Name, Method name and line number from the stack frame
            exceptionInfo.ClassName = frame.GetMethod().DeclaringType.FullName;
            exceptionInfo.MethodName = frame.GetMethod().Name;
            exceptionInfo.LineNumber = frame.GetFileLineNumber();
            exceptionInfo.ExceptionMessage = string.Format(ErrorOccurred + " Class Name: {0}, Method Name: {1}, Line Number: {2}", exceptionInfo.ClassName, exceptionInfo.MethodName, exceptionInfo.LineNumber + " " + Errormessage + " " + exception.Message);
            return exceptionInfo.ExceptionMessage;
        }

        private void GetOptionSet(Dictionary<string, string> DicParms)
        {

            WriteInJobLogger(Globalization.GetString("Claims.Scheduler.ExtractTool.GettingOptionset", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode));
            string OptionSetJsonString;
            string token = string.Empty;
            oGlobals.OptionSetCollection = new List<ExtractOptionset>();
            JwtParameters jwtParms = new JwtParameters();
            jwtParms.ClientId = oGlobals.EncryptedClientId;
            jwtParms.DsnName = oGlobals.DSN;
            jwtParms.UserName = oGlobals.UserName;
            jwtParms.Password = oGlobals.Password;
            jwtParms.LanguageCode = oGlobals.LanguageCode;
            jwtParms.RiskmasterBaseUrl = oGlobals.AppSettings.RiskmasterBaseUrl;
            jwtParms.TimeOut = oGlobals.AppSettings.HttpClientTimeOut;

            WriteInJobLogger(Globalization.GetString("Claims.Scheduler.ExtractTool.GettingJWT", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode));

            if (string.IsNullOrEmpty(oGlobals.AuthToken))
            {
                token = JwtTokenAuth.GetRMAJWT(jwtParms, _jobLogger);
                oGlobals.AuthToken = token;
                oGlobals.IsAPIExport = false;
            }

            if (oGlobals.IsSilentmode)
            {
                if (!oGlobals.IsAPIExport)
                {
                    WriteInJobLogger(Globalization.GetString("Claims.Scheduler.ExtractTool.OptionsetFromFile", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode));

                    if (!File.Exists(oGlobals.OptionSetFile))
                    {
                        string error = Globalization.GetString("Claims.Scheduler.ExtractTool.OptionSetFileNotFound", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode) + oGlobals.OptionSetFile;
                        WriteInJobLogger(error);
                        Exception exception = new Exception(error);
                        throw exception;
                    }
                    OptionSetJsonString = File.ReadAllText(oGlobals.OptionSetFile);
                }
                else
                {
                    OptionSetJsonString = GetValueFromDictionary(DicParms, "optionset");
                }

            }
            else
            {
                WriteInJobLogger(Globalization.GetString("Claims.Scheduler.ExtractTool.OptionsetFromDB", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode));
                OptionSetJsonString = AssureClaimsService.CallAssureClaimsAPI(oGlobals.AppSettings.DataAnalyticsUrl + "/dataanalytics/optionset/" + oGlobals.OptionSetId, HttpMethod.Get.ToString(), oGlobals.OptionSetId, token, oGlobals.AppSettings.HttpClientTimeOut, oGlobals.EncryptedClientId);
            }

            Dictionary<string, ExtractOptionSetCollection> dOptionSet;
            dOptionSet = JsonConvert.DeserializeObject<Dictionary<string, ExtractOptionSetCollection>>(OptionSetJsonString);
            ExtractOptionSetCollection oCollection = dOptionSet[oGlobals.Module.ToUpper()];

            for(int i =0; i < oCollection.OptionSetArray.Count; i++)
            {
                //handle upgarde scnerios. as the optionset json structure has changed over the releases, customer upgrading to latest versions would face the issue if its not handled.
                if (oCollection.OptionSetArray[i].optionSetExtractRecordsDetails == null || (oCollection.OptionSetArray[i].optionSetExtractRecordsDetails != null && oCollection.OptionSetArray[i].optionSetExtractRecordsDetails.Count == 0))
                {
                    List<OptionSetExtractRecordsDetails> coll = new List<OptionSetExtractRecordsDetails>();
                    coll.Add(new OptionSetExtractRecordsDetails() { ExtractIdentifier = "Default", FilterCriteria = oCollection.OptionSetArray[i].FilterCriteria });
                    oCollection.OptionSetArray[i].optionSetExtractRecordsDetails = coll;
                }
                //back compatibiity code handling ends 
            }
            oGlobals.OptionSetCollection = oCollection.OptionSetArray;
            foreach (ExtractOptionset opSet in oGlobals.OptionSetCollection)
            {
                opSet.Module = oGlobals.Module;
                opSet.SubModule = oGlobals.SubModule;

            }
        }

        private void GetParameters(Dictionary<string, string> DicParms)
        {
            if (DicParms.ContainsKey("token"))
            {
                oGlobals.AuthToken = GetValueFromDictionary(DicParms, "token");
                if (!string.IsNullOrEmpty(oGlobals.AuthToken))
                {
                    oGlobals.IsAPIExport = true;
                }
                else
                {
                    string error = Globalization.GetString("Claims.Scheduler.ExtractTool.InValidToken", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode);
                    WriteInJobLogger(error);
                    Exception ex = new Exception(error);
                    throw ex;
                }
            }

            if (!oGlobals.IsAPIExport)
            {
                oGlobals.DSN = GetValueFromDictionary(DicParms, "dsn");
                oGlobals.UserName = GetValueFromDictionary(DicParms, "username");
                oGlobals.UserId = GetValueFromDictionary(DicParms, "userid");
                oGlobals.Password = GetValueFromDictionary(DicParms, "password");
                oGlobals.JobId = !DicParms.ContainsKey("jobid") ? 0 : Convert.ToInt32(GetValueFromDictionary(DicParms, "jobid"));
                oGlobals.FileLocationDetails = GetValueFromDictionary(DicParms, "fc");
                oGlobals.FileLocationType = GetValueFromDictionary(DicParms, "fl");                
            }

            oGlobals.OptionSetId = !DicParms.ContainsKey("optionsetid") ? "0" : GetValueFromDictionary(DicParms, "optionsetid");
            oGlobals.ClientId = GetValueFromDictionary(DicParms, "clientid");
            oGlobals.EncryptedClientId = RMCryptography.EncryptString(oGlobals.ClientId);
            oGlobals.Module = GetValueFromDictionary(DicParms, "module");
            oGlobals.SubModule = GetValueFromDictionary(DicParms, "submodule");
            if (!string.IsNullOrEmpty(oGlobals.SubModule))
            {
                oGlobals.Module = oGlobals.Module + "-" + oGlobals.SubModule;
            }

            dictGlobals.Add("Module", oGlobals.Module);
            SetFileLocationType();

            this.SetSilentMode();
            this.ReadMappingOptionSetParams(DicParms);
            this.WriteParametersLog(DicParms);
        }

        private void SetFileLocationType()
        {
            switch (oGlobals.FileLocationType)
            {
                case "SHAREDPATH":
                    oGlobals.FileLocation = oGlobals.FileLocationDetails;
                    break;

                case "SFTP":
                    if (oGlobals.FileLocationDetails.Split("--").Length != 4)
                    {
                        string error = Globalization.GetString("Claims.Scheduler.ExtractTool.InvalidConfigForSFTP", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode);
                        WriteInJobLogger(error);
                        Exception exception1 = new Exception(error);
                        throw exception1;
                    }
                    else
                    {
                        oGlobals.SftpServer = oGlobals.FileLocationDetails.Split("--")[0];
                        oGlobals.SftpUserId = oGlobals.FileLocationDetails.Split("--")[1];
                        oGlobals.SftpPass = oGlobals.FileLocationDetails.Split("--")[2];
                        oGlobals.SftpFolder = oGlobals.FileLocationDetails.Split("--")[3];
                    }

                    break;
                case "S3AWS":
                    string[] arr = oGlobals.FileLocationDetails.Split("--");
                    if (arr.Length != 5)
                    {
                        string error = Globalization.GetString("Claims.Scheduler.ExtractTool.InvalidConfigForS3", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode);
                        WriteInJobLogger(error);
                        Exception exception1 = new Exception(error);
                        throw exception1;
                    }
                    else
                    {
                        oGlobals.S3AccessKey = arr[0];
                        oGlobals.S3SecretKey = arr[4];
                        oGlobals.S3Bucket = arr[1];
                        oGlobals.FileLocation = arr[2];
                        oGlobals.S3Region = arr[3];
                    }

                    break;
            }
        }

        private void WriteParametersLog(Dictionary<string, string> DicParms)
        {
            if (_jobLogger != null)
            {
                WriteInJobLogger(GetResourceValue("Claims.Scheduler.ExtractTool.ArgumentCount") + DicParms.Count);
                WriteInJobLogger(GetResourceValue("Claims.Scheduler.ExtractTool.User") + oGlobals.UserName);
                WriteInJobLogger(GetResourceValue("Claims.Scheduler.ExtractTool.DSN") + oGlobals.DSN);
                WriteInJobLogger(GetResourceValue("Claims.Scheduler.ExtractTool.SubModule") + oGlobals.SubModule);
                WriteInJobLogger(GetResourceValue("Claims.Scheduler.ExtractTool.JobId") + oGlobals.JobId.ToString());
                WriteInJobLogger(GetResourceValue("Claims.Scheduler.ExtractTool.OptionsetId") + oGlobals.OptionSetId.ToString());
            }
        }

        private void SetSilentMode()
        {
            if (oGlobals.JobId > 0)
            {
                oGlobals.IsSilentmode = false;
            }
            else
            {
                oGlobals.IsSilentmode = true;
            }
        }

        private void ReadMappingOptionSetParams(Dictionary<string, string> DicParms)
        {
            if (oGlobals.IsSilentmode)
            {
                oGlobals.MappingFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ExtractResources", "mapping.json");
                oGlobals.OptionSetFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ExtractResources", "optionset.json");
                oGlobals.OptionSetFile = oGlobals.OptionSetFile.Replace("#^#replacespace#^#", " ");
                oGlobals.MappingFile = oGlobals.MappingFile.Replace("#^#replacespace#^#", " ");
                oGlobals.AppSettings.RiskmasterBaseUrl = GetValueFromDictionary(DicParms, "RiskmasterAPI");
                oGlobals.AppSettings.AssureClaimsSearchUrl = GetValueFromDictionary(DicParms, "SearchAPI");
                oGlobals.AppSettings.DataAnalyticsUrl = GetValueFromDictionary(DicParms, "DataAnalyticsAPI");
                oGlobals.AppSettings.HttpClientTimeOut = Convert.ToDouble(string.IsNullOrEmpty(GetValueFromDictionary(DicParms, "HTTPClientTimeOut")) ? "15" : DicParms["HTTPClientTimeOut"]);
            }
            else
            {
                oGlobals.MappingFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ExtractResources", "mapping.json");
                oGlobals.AppSettings.RiskmasterBaseUrl = GetValueFromDictionary(DicParms, "RiskmasterAPI");
                oGlobals.AppSettings.AssureClaimsSearchUrl = GetValueFromDictionary(DicParms, "SearchAPI");
                oGlobals.AppSettings.DataAnalyticsUrl = GetValueFromDictionary(DicParms, "DataAnalyticsAPI");
                oGlobals.AppSettings.HttpClientTimeOut = Convert.ToDouble(string.IsNullOrEmpty(GetValueFromDictionary(DicParms, "HTTPClientTimeOut")) ? "15" : DicParms["HTTPClientTimeOut"]);
            }
          
            ValidateURLs();
        }

        private void ValidateURLs()
        {
            oGlobals.AppSettings.RiskmasterBaseUrl = oGlobals.AppSettings.RiskmasterBaseUrl.EndsWith("/") ? oGlobals.AppSettings.RiskmasterBaseUrl.Substring(0, oGlobals.AppSettings.RiskmasterBaseUrl.Length - 1) : oGlobals.AppSettings.RiskmasterBaseUrl;
            oGlobals.AppSettings.AssureClaimsSearchUrl = oGlobals.AppSettings.AssureClaimsSearchUrl.EndsWith("/") ? oGlobals.AppSettings.AssureClaimsSearchUrl.Substring(0, oGlobals.AppSettings.AssureClaimsSearchUrl.Length - 1) : oGlobals.AppSettings.AssureClaimsSearchUrl;
            oGlobals.AppSettings.DataAnalyticsUrl = oGlobals.AppSettings.DataAnalyticsUrl.EndsWith("/") ? oGlobals.AppSettings.DataAnalyticsUrl.Substring(0, oGlobals.AppSettings.DataAnalyticsUrl.Length - 1) : oGlobals.AppSettings.DataAnalyticsUrl;
        }

        private string GetResourceValue(string ResourceKey)
        {
            return Globalization.GetString(ResourceKey, Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode);
        }

        private void WriteInJobLogger(string Message)
        {
            oGlobals.ProcessLogCollection.Add(Message);
            if (_jobLogger != null)
            {
                _jobLogger.LogInformation("{Message}", Message);
            }
        }

        private string GetValueFromDictionary(Dictionary<string, string> dictKeys, string key)
        { 
            if (dictKeys.TryGetValue(key, out string Key))
            {
                return Key;
            }
            else if (key == "userid")
            {
                // this is required for client upgrading to latest versions. User id was added later as parameters and client's existing jobs may not have user id
                return string.Empty;
            }
            else
            {
                string Message = GetResourceValue("Claims.Scheduler.ExtractTool.InvalidArguments");
                Message += "(" + key + ")";
                WriteInJobLogger(Message);                
                Exception exception = new Exception(Message);
                throw exception;
            }

        }
        private void Initialize()
        {
            oGlobals.AppSettings = new AppSettingsConfig();
            oGlobals.OptionSetCollection = new List<ExtractOptionset>();
            oGlobals.ProcessLogCollection = new List<string>();
            oGlobals.ValidationLogCollection = new List<string>();
            oGlobals.ProcessLogFileName = "Processlog.txt";
            oGlobals.ValidationLogFileName = "ValidationErrors.txt";
            oGlobals.InformationLogFileName = "InformationLog.txt";
            oGlobals.TotalRows = 0;//pending
            oGlobals.ExtractFileDetails = new List<FileDetails>();
            oGlobals.APIResponse = new Dictionary<string, ExtractToolResponse>();
        }

        private void SetJobFilesDirectory()
        {
            oGlobals.TimeStamp = System.DateTime.Now.ToString("yyyyMMddHHmmss");
            string TempDirPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ExtractResources");
            string SubDirJob = oGlobals.Module.ToUpper() + "-" + oGlobals.JobId + "-" + oGlobals.TimeStamp;
            TempDirPath = Path.Combine(TempDirPath, SubDirJob);         
            oGlobals.AppSettings.OutputLogDirectory = TempDirPath;
            oGlobals.JobDirectory = SubDirJob;
        }

        private void SetOutPutFileName() 
        {
            string module = string.IsNullOrEmpty(oGlobals.SubModule) ? oGlobals.Module : oGlobals.SubModule;
            string filename = GetValueFromAdditionalSettings("FileName");
            filename = string.IsNullOrEmpty(filename) ? filename : filename.Split(".")[0];
            module = string.IsNullOrEmpty(filename) ? module + "_" + "Export" : filename;
            oGlobals.OutputFileName = module;
        }

        private string GetValueFromAdditionalSettings(string keyName)
        {
            string value = string.Empty;
            
            oGlobals.OptionSetCollection.ForEach(optionset =>
            {
                optionset.optionSetExtractRecordsDetails.ForEach(extractRecords =>
                {
                    extractRecords.FilterCriteria.ForEach(criteria =>
                    {
                        if (criteria.AdditionalSettings != null)
                        {
                            var Setting = criteria.AdditionalSettings.FirstOrDefault(x => x.Key == keyName);
                            if (Setting != null && string.IsNullOrEmpty(value))
                            {
                                value = Setting.Value.ToString();
                            }
                        }
                    });
                });                                   
            });                

            return value;

        }
    }
}