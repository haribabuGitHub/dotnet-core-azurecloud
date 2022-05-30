using System;
using System.Collections.Generic;
using System.IO;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Newtonsoft.Json;
using Claims.ExtractTool.Services;
using System.Net.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Claims.ExtractTool
{
    public static class ExtractToolConsumer
    {
        public static void InitiateExtractProcess(Dictionary<string,string> DicParms, Microsoft.Extensions.Logging.ILogger jobLogger)
        {
            try
            {
                LogService.Logger = jobLogger;
                Initialize();
                LogService.AddProcessLog("Process started.", (int)LogService.LogType.Information);
                System.AppDomain.CurrentDomain.UnhandledException += UnhandledExceptionTrapper;
                GetParameters(DicParms);
                GetOptionSet();               

                var builder = Host.CreateDefaultBuilder()
                    .ConfigureAppConfiguration(config =>
                    {
                        config.AddJsonFile(Globals.MappingFile);
                    })
                    .ConfigureServices((ctx, services) =>
                    {
                        services.ConfigureServices(ctx.Configuration);
                    })
                    .Build();

                var service = builder.Services.GetRequiredService<IExtractToolService>();
                service.Begin();
                LogService.WriteProcessLog();
                LogService.WriteValidationLog();
                if (Globals.JobId > 0)
                {
                    Common.AttachTMfiles();
                }
                builder.StopAsync();
            }
            catch(Exception ex)
            {
                LogService.AddProcessLog(ex.Message, (int)LogService.LogType.Error);
                LogService.WriteProcessLog();
                throw ;
            }
            finally
            {
                if (!string.IsNullOrEmpty(Globals.AuthToken))
                {
                    Common.CallAPI("authentications/Logout", "DELETE", null);
                }
            }
        }

        public static void UnhandledExceptionTrapper(object sender, UnhandledExceptionEventArgs e)
        {
            LogService.AddProcessLog(e.ExceptionObject.ToString(), (int)LogService.LogType.Error);
            LogService.WriteProcessLog();
        }

        private static void GetOptionSet()
        {
            LogService.AddProcessLog("Getting Optionset", (int)LogService.LogType.Information);
            string OptionSetJsonString;
            Globals.OptionSet = new Optionset();
            if (Globals.IsSilentmode)
            {
                LogService.AddProcessLog("Getting Optionset from file.", (int)LogService.LogType.Information);
                if (!File.Exists(Globals.OptionSetFile))
                {
                    string error = "Option set File does not exists at the given location - " + Globals.OptionSetFile;
                    LogService.AddProcessLog(error, (int)LogService.LogType.Error);
                    Exception exception = new Exception(error);
                    throw exception;
                }
                OptionSetJsonString = File.ReadAllText(Globals.OptionSetFile);
            }
            else
            {
                LogService.AddProcessLog("Getting Optionset from database.", (int)LogService.LogType.Information);
                OptionSetJsonString = AssureClaimsService.CallAssureClaimsAPI(Globals.AppSettings.AssureClaimsBaseUrl + "/extracttools/optionset/" + Globals.OptionSetId, HttpMethod.Get.ToString(), Globals.OptionSetId);
            }
            Dictionary<string, Optionset> dOptionSet = JsonConvert.DeserializeObject<Dictionary<string, Optionset>>(OptionSetJsonString);
            Globals.OptionSet = dOptionSet[Globals.Module.ToUpper()];
            Globals.OptionSet.Module = Globals.Module;
            Globals.OptionSet.SubModule = Globals.SubModule;
        }

        private static void GetParameters(Dictionary<string,string> DicParms)
        {
            Globals.DSN = GetValueFromDictionary(DicParms, "dsn");
            Globals.UserName = GetValueFromDictionary(DicParms, "username");
            Globals.Password = GetValueFromDictionary(DicParms, "password") ;
            Globals.ClientId = GetValueFromDictionary(DicParms, "clientid");
            Globals.Module = GetValueFromDictionary(DicParms, "module"); 
            Globals.SubModule = GetValueFromDictionary(DicParms, "submodule");
            Globals.Module =  Globals.Module + "-" + Globals.SubModule;
            Globals.OptionSetId = !DicParms.ContainsKey("optionsetid")?"0": GetValueFromDictionary(DicParms, "optionsetid");  
            Globals.JobId = !DicParms.ContainsKey("jobid") ? 0 : Convert.ToInt32(GetValueFromDictionary(DicParms, "jobid")); 
            Globals.FileLocationDetails = GetValueFromDictionary(DicParms, "fc");
            Globals.FileLocationType = GetValueFromDictionary(DicParms, "fl"); 
            
            switch (Globals.FileLocationType)
            {
                case "SHAREDPATH":
                    Globals.FileLocation = Globals.FileLocationDetails;
                    break;
                case "SFTP":
                    if (Globals.FileLocationDetails.Split("--").Length != 4)

                    {
                        Exception exception1 = new Exception("Invalid configuration for SFTP.");
                        throw exception1;
                    }
                    else
                    {
                        Globals.SftpServer = Globals.FileLocationDetails.Split("--")[0];
                        Globals.SftpUserId = Globals.FileLocationDetails.Split("--")[1];
                        Globals.SftpPass = Globals.FileLocationDetails.Split("--")[2];
                        Globals.SftpFolder = Globals.FileLocationDetails.Split("--")[3];
                    }
                    break;
                case "S3AWS":
                    string[] arr = Globals.FileLocationDetails.Split("--");
                    if (arr.Length != 5)
                    {
                        Exception exception1 = new Exception("Invalid configuration for S3 Bucket Storage.");
                        throw exception1;
                    }
                    else
                    {
                        Globals.S3AccessKey = arr[0];
                        Globals.S3SecretKey = arr[4];
                        Globals.S3Bucket = arr[1];
                        Globals.FileLocation = arr[2];
                        Globals.S3Region = arr[3];
                    }
                    break;
            }


            if (Globals.JobId > 0)
            {
                Globals.IsSilentmode = false;
            }
            else
            {
                Globals.IsSilentmode = true;
            }
            if (Globals.IsSilentmode)
            {
                Globals.MappingFile = GetValueFromDictionary(DicParms, "mappingfile");
                Globals.OptionSetFile = GetValueFromDictionary(DicParms, "optionfile");
                Globals.OptionSetFile = Globals.OptionSetFile.Replace("#^#replacespace#^#", " ");
                Globals.MappingFile = Globals.MappingFile.Replace("#^#replacespace#^#", " ");

            }
            else
            {
                Globals.MappingFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ExtractResources", "mapping.json");
                Globals.AppSettings.RiskmasterBaseUrl = GetValueFromDictionary( DicParms,"RiskmasterAPI");
                Globals.AppSettings.AssureClaimsBaseUrl = GetValueFromDictionary( DicParms,"SearchAPI");
                Globals.AppSettings.HttpClientTimeOut = Convert.ToDouble(string.IsNullOrEmpty(GetValueFromDictionary(DicParms,"HTTPClientTimeOut")) ? "15" : DicParms["HTTPClientTimeOut"]);
            }

            Globals.AppSettings.OutputLogDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ExtractResources");

            LogService.AddProcessLog("argument count is " + DicParms.Count, (int)LogService.LogType.Information);
            LogService.AddProcessLog("user is " + Globals.UserName, (int)LogService.LogType.Information);            
            LogService.AddProcessLog("dsn " + Globals.DSN, (int)LogService.LogType.Information);            
            LogService.AddProcessLog("module " + Globals.Module, (int)LogService.LogType.Information);
            LogService.AddProcessLog("submodule " + Globals.SubModule, (int)LogService.LogType.Information);
            LogService.AddProcessLog("Job Id is " + Globals.JobId.ToString(), (int)LogService.LogType.Information);
            LogService.AddProcessLog("Optionset Id is " + Globals.OptionSetId.ToString(), (int)LogService.LogType.Information);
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
                throw exception;
            }

        }
        public static void Initialize()
        {
            Globals.AppSettings = new AppSettingsConfig();
            Globals.ProcessLogCollection = new List<string>();
            Globals.ValidationLogCollection = new List<string>();            
            Globals.ProcessLogFileName = "Processlog.txt";
            Globals.ValidationLogFileName = "ValidationErrors.txt";
            Globals.TotalRows = 0;
        }
    }
}
