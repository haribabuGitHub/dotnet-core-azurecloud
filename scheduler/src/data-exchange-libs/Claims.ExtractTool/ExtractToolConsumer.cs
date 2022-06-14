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

namespace Claims.ExtractTool
{
    public class ExtractToolConsumer
    {
        private readonly Globals oGlobals;
        private readonly Dictionary<string, string> dictGlobals;
        LogService logService;        
        public ExtractToolConsumer()
        {
            oGlobals = new Globals();
            dictGlobals = new Dictionary<string, string>();
        }

        
        public void InitiateExtractProcess(Dictionary<string, string> DicParms, ILogger jobLogger)
        {            
            try
            {
                //jobLogger.LogInformation("Process started.", (int)LogType.Information);
                logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.ProcessStarted", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode.ToString()), (int)LogType.Information);
                Initialize();
                dictGlobals.Add("OutputLogDirectory", Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ExtractResources"));                                
                oGlobals.AppSettings.OutputLogDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ExtractResources");                
                GetParameters(DicParms, jobLogger);
                SetLogDirectory();
                logService = new LogService(dictGlobals, jobLogger, oGlobals);
                //logService.AddProcessLog("Process started.", (int)LogType.Information);
                logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.ProcessStarted", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode.ToString()), (int)LogType.Information);
                GetOptionSet(jobLogger);
                SetOutPutFileName();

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
                jobLogger.LogError(ex.Message);
                if (logService != null)
                {
                    logService.WriteProcessLog();
                    logService.WriteValidationLog();
                }
                throw;
            }
            
        }

        private void GetOptionSet(ILogger logger)
        {
            //logService.AddProcessLog("Getting Optionset", (int)LogType.Information);
            logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.GettingOptionset", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode.ToString()), (int)LogType.Information);
            string OptionSetJsonString;
            oGlobals.OptionSet = new Optionset();
            if (oGlobals.IsSilentmode)
            {
                //logService.AddProcessLog("Getting Optionset from file.", (int)LogType.Information);
                logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.OptionsetFromFile", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode.ToString()), (int)LogType.Information);
                if (!File.Exists(oGlobals.OptionSetFile))
                {
                    string error = "Option set File does not exists at the given location - " + oGlobals.OptionSetFile;
                    logService.AddProcessLog(error, (int)LogType.Error);
                    Exception exception = new Exception(error);
                    throw exception;
                }
                OptionSetJsonString = File.ReadAllText(oGlobals.OptionSetFile);
            }
            else
            {
                //logService.AddProcessLog("Getting Optionset from database.", (int)LogType.Information);
                logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.OptionsetFromDB", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode.ToString()), (int)LogType.Information);
                JwtTokenAuth tokenService = new JwtTokenAuth();
                //logService.AddProcessLog("Getting JWT Token.", (int)LogType.Information);
                logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.GettingJWT", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode.ToString()), (int)LogType.Information);
                string token = tokenService.GetRMAJWT(oGlobals.ClientId, oGlobals.DSN, oGlobals.UserName, oGlobals.Password, oGlobals.AppSettings.RiskmasterBaseUrl, logger, oGlobals.AppSettings.HttpClientTimeOut);
                oGlobals.AuthToken = token;
                OptionSetJsonString = AssureClaimsService.CallAssureClaimsAPI(oGlobals.AppSettings.AssureClaimsBaseUrl + "/extracttools/optionset/" + oGlobals.OptionSetId, HttpMethod.Get.ToString(), oGlobals.OptionSetId, token, oGlobals.AppSettings.HttpClientTimeOut, oGlobals.EncryptedClientId);
            }                      
            Dictionary<string, Optionset> dOptionSet = JsonConvert.DeserializeObject<Dictionary<string, Optionset>>(OptionSetJsonString);
            oGlobals.OptionSet = dOptionSet[oGlobals.Module.ToUpper()];
            oGlobals.OptionSet.Module = oGlobals.Module;
            oGlobals.OptionSet.SubModule = oGlobals.SubModule;
        }

        private void GetParameters(Dictionary<string, string> DicParms, ILogger jobLogger)
        {
            oGlobals.DSN = GetValueFromDictionary(DicParms, "dsn");
            oGlobals.UserName = GetValueFromDictionary(DicParms, "username");
            oGlobals.Password = GetValueFromDictionary(DicParms, "password");
            oGlobals.ClientId = GetValueFromDictionary(DicParms, "clientid");
            oGlobals.EncryptedClientId = RMCryptography.EncryptString(oGlobals.ClientId);
            oGlobals.Module = GetValueFromDictionary(DicParms, "module");
            oGlobals.SubModule = GetValueFromDictionary(DicParms, "submodule");
            oGlobals.Module = oGlobals.Module + "-" + oGlobals.SubModule;
            oGlobals.OptionSetId = !DicParms.ContainsKey("optionsetid") ? "0" : GetValueFromDictionary(DicParms, "optionsetid");
            oGlobals.JobId = !DicParms.ContainsKey("jobid") ? 0 : Convert.ToInt32(GetValueFromDictionary(DicParms, "jobid"));
            oGlobals.FileLocationDetails = GetValueFromDictionary(DicParms, "fc");
            oGlobals.FileLocationType = GetValueFromDictionary(DicParms, "fl");
            dictGlobals.Add("Module", oGlobals.Module);
            switch (oGlobals.FileLocationType)
            {
                case "SHAREDPATH":
                    oGlobals.FileLocation = oGlobals.FileLocationDetails;
                    dictGlobals.Add("FileLocation", GetValueFromDictionary(DicParms, "fl"));
                    break;
                case "SFTP":
                    if (oGlobals.FileLocationDetails.Split("--").Length != 4)
                    {
                        Exception exception1 = new Exception("Invalid configuration for SFTP.");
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
                        Exception exception1 = new Exception("Invalid configuration for S3 Bucket Storage.");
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


            if (oGlobals.JobId > 0)
            {                
                oGlobals.IsSilentmode = false;
            }
            else
            {                
                oGlobals.IsSilentmode = true;
            }
            if (oGlobals.IsSilentmode)
            {   
                oGlobals.MappingFile = GetValueFromDictionary(DicParms, "mappingfile");
                oGlobals.OptionSetFile = GetValueFromDictionary(DicParms, "optionfile");
                oGlobals.OptionSetFile = oGlobals.OptionSetFile.Replace("#^#replacespace#^#", " ");
                oGlobals.MappingFile = oGlobals.MappingFile.Replace("#^#replacespace#^#", " ");
            }
            else
            {
                oGlobals.MappingFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ExtractResources", "mapping.json");
                oGlobals.AppSettings.RiskmasterBaseUrl = GetValueFromDictionary(DicParms, "RiskmasterAPI");
                oGlobals.AppSettings.AssureClaimsBaseUrl = GetValueFromDictionary(DicParms, "SearchAPI");
                oGlobals.AppSettings.HttpClientTimeOut = Convert.ToDouble(string.IsNullOrEmpty(GetValueFromDictionary(DicParms, "HTTPClientTimeOut")) ? "15" : DicParms["HTTPClientTimeOut"]);
            }


            //jobLogger.LogInformation("argument count is " + DicParms.Count, (int)LogType.Information);
            jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.Extracttools.ArgumentCount", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode.ToString()) + DicParms.Count, (int)LogType.Information);

            //jobLogger.LogInformation("user is " + oGlobals.UserName, (int)LogType.Information);
            jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.Extracttools.User", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode.ToString()) + oGlobals.UserName, (int)LogType.Information);

            //jobLogger.LogInformation("dsn " + oGlobals.DSN, (int)LogType.Information);
            jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.Extracttools.DSN", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode.ToString()) + oGlobals.DSN, (int)LogType.Information);

            //jobLogger.LogInformation("module " + oGlobals.Module, (int)LogType.Information);
            jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.Extracttools.Module", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode.ToString()) + oGlobals.Module, (int)LogType.Information);

            //jobLogger.LogInformation("submodule " + oGlobals.SubModule, (int)LogType.Information);
            jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.Extracttools.SubModule", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode.ToString()) + oGlobals.SubModule, (int)LogType.Information);
            //jobLogger.LogInformation("Job Id is " + oGlobals.JobId.ToString(), (int)LogType.Information);
            jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.Extracttools.JobId", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode.ToString()) + oGlobals.JobId.ToString(), (int)LogType.Information);
            //jobLogger.LogInformation("Optionset Id is " + oGlobals.OptionSetId.ToString(), (int)LogType.Information);
            jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.Extracttools.OptionsetId", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode.ToString()) + oGlobals.OptionSetId.ToString(), (int)LogType.Information);
        }

        private string GetValueFromDictionary(Dictionary<string, string> dictKeys, string key)
        {
            if (dictKeys.ContainsKey(key))
            {
                return dictKeys[key];
            }
            else
            {
                //Exception exception = new Exception("Invalid arguments provided.");
                Exception exception = new Exception(Globalization.GetString("Claims.Scheduler.Extracttools.InvalidArguments", Convert.ToInt32(oGlobals.ClientId), oGlobals.LanguageCode.ToString()));

                throw exception;
            }

        }
        private void Initialize()
        {
            oGlobals.AppSettings = new AppSettingsConfig();
            oGlobals.ProcessLogCollection = new List<string>();//pending
            oGlobals.ValidationLogCollection = new List<string>();//pending
            oGlobals.ProcessLogFileName = "Processlog.txt";
            oGlobals.ValidationLogFileName = "ValidationErrors.txt";
            oGlobals.TotalRows = 0;//pending

            dictGlobals.Add("ProcessLogFileName", "Processlog.txt");
            dictGlobals.Add("ValidationLogFileName", "ValidationErrors.txt");
        }

        private void SetLogDirectory()
        {
            DateTime dtNow = System.DateTime.Now;
            string LogDir = oGlobals.Module.ToUpper() + "-" + oGlobals.JobId + "-" + dtNow.ToString("yyyyMMdd") + "-" + dtNow.ToString("HHmm");
            dictGlobals.Add("SubDirForLog", LogDir);
            oGlobals.SubDirForLog = LogDir;
        }

        private void SetOutPutFileName()
        {
            string module = string.IsNullOrEmpty(oGlobals.SubModule) ? oGlobals.Module : oGlobals.SubModule;
            string filename = GetValueFromAdditionalSettings("FileName");
            filename = string.IsNullOrEmpty(filename) ? filename : filename.Split(".")[0];
            module = string.IsNullOrEmpty(filename) ? module + "_" + "Export_" : filename + "_";
            oGlobals.OutputFileName = module + System.DateTime.Now.ToString("yyyyMMddHHmmss");
            dictGlobals.Add("OutputFileName", oGlobals.OutputFileName);
        }

        private string GetValueFromAdditionalSettings(string keyName)
        {
            string value = string.Empty;
            oGlobals.OptionSet.FilterCriteria.ForEach(criteria =>
            {
                var Setting = criteria.AdditionalSettings.FirstOrDefault(x => x.Key == keyName);
                if (Setting != null)
                {
                    value = Setting.Value.ToString();
                }
            });

            return value;

        }
    }
}