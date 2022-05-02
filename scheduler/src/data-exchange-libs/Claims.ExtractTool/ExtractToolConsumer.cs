using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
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
        public static void InitiateExtractProcess(string[] args)
        {
            try
            {
                Initialize();
                GetConfiguration();
                LogService.AddProcessLog("Process started.");
                System.AppDomain.CurrentDomain.UnhandledException += UnhandledExceptionTrapper;
                GetParameters(args);
                GetOptionSet();               

                var builder = Host.CreateDefaultBuilder(args)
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
                LogService.AddProcessLog(ex.Message, "1001 ^*^*^ ");
                LogService.WriteProcessLog();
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
            LogService.AddProcessLog(e.ExceptionObject.ToString(), "1001 ^*^*^ ");
            LogService.WriteProcessLog();
        }

        private static void GetOptionSet()
        {
            LogService.AddProcessLog("Getting Optionset");
            string OptionSetJsonString;
            Globals.OptionSet = new Optionset();
            if (Globals.IsSilentmode)
            {
                LogService.AddProcessLog("Getting Optionset from file.");
                if (!File.Exists(Globals.OptionSetFile))
                {
                    string error = "Option set File does not exists at the given location - " + Globals.OptionSetFile;
                    LogService.AddProcessLog(error);
                    Exception exception = new Exception(error);
                    throw exception;
                }
                OptionSetJsonString = File.ReadAllText(Globals.OptionSetFile);
            }
            else
            {
                LogService.AddProcessLog("Getting Optionset from database.");
                OptionSetJsonString = AssureClaimsService.CallAssureClaimsAPI(Globals.AppSettings.AssureClaimsBaseUrl + "/extracttools/optionset/" + Globals.OptionSetId, HttpMethod.Get.ToString(), Globals.OptionSetId);
            }
            Dictionary<string, Optionset> dOptionSet = JsonConvert.DeserializeObject<Dictionary<string, Optionset>>(OptionSetJsonString);
            Globals.OptionSet = dOptionSet[Globals.Module.ToUpper()];
            Globals.OptionSet.Module = Globals.Module;
            Globals.OptionSet.SubModule = Globals.SubModule;
        }

        private static void GetParameters(string[] p_args)
        {
            if (Array.FindIndex(p_args, x => x.Contains("--dsn")).Equals(-1) ||
                Array.FindIndex(p_args, x => x.Contains("--username")).Equals(-1) ||
                Array.FindIndex(p_args, x => x.Contains("--password")).Equals(-1) ||
                Array.FindIndex(p_args, x => x.Contains("--clientid")).Equals(-1) ||
                Array.FindIndex(p_args, x => x.Contains("--module")).Equals(-1) ||
                Array.FindIndex(p_args, x => x.Contains("--fc")).Equals(-1) ||
                Array.FindIndex(p_args, x => x.Contains("--fl")).Equals(-1) ||
                Array.FindIndex(p_args, x => x.Contains("--mappingfile")).Equals(-1) ||
                Array.FindIndex(p_args, x => x.Contains("--optionfile")).Equals(-1))
            {
                Exception exception = new Exception("Invalid arguments provided.");
                throw exception;
            }
            
            Globals.DSN = p_args[Array.FindIndex(p_args, x => x.Contains("--dsn")) + 1].ToString();
            Globals.UserName = p_args[Array.FindIndex(p_args, x => x.Contains("--username")) + 1].ToString();
            Globals.Password = p_args[Array.FindIndex(p_args, x => x.Contains("--password")) + 1].ToString();
            Globals.ClientId = p_args[Array.FindIndex(p_args, x => x.Contains("--clientid")) + 1].ToString();
            Globals.Module = p_args[Array.FindIndex(p_args, x => x.Contains("--module")) + 1].ToString();
            Globals.SubModule = p_args[Array.FindIndex(p_args, x => x.Contains("--submodule")) + 1].ToString();
            Globals.Module = Globals.Module + "-" + Globals.SubModule;
            int index = Array.FindIndex(p_args, x => x.Contains("--optionsetid"));
            Globals.OptionSetId = (index == -1) ? "0" : p_args[index + 1].ToString();
            index = Array.FindIndex(p_args, x => x.Contains("-jb"));
            Globals.JobId = (index == -1) ? 0 : Convert.ToInt32(p_args[index].ToString().Substring(3));
            Globals.FileLocationDetails = p_args[Array.FindIndex(p_args, x => x.Contains("--fc")) + 1].ToString();
            Globals.FileLocationType = p_args[Array.FindIndex(p_args, x => x.Contains("--fl")) + 1].ToString();
            Globals.MappingFile = p_args[Array.FindIndex(p_args, x => x.Contains("--mappingfile")) + 1].ToString();
            Globals.OptionSetFile = p_args[Array.FindIndex(p_args, x => x.Contains("--optionfile")) + 1].ToString();
            Globals.MappingFile = Globals.MappingFile.Replace("#^#replacespace#^#", " ");
            Globals.OptionSetFile = Globals.OptionSetFile.Replace("#^#replacespace#^#", " ");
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
            LogService.AddProcessLog("argument count is " + p_args.Length);
            LogService.AddProcessLog("user is " + Globals.UserName);            
            LogService.AddProcessLog("dsn " + Globals.DSN);            
            LogService.AddProcessLog("module " + Globals.Module);
            LogService.AddProcessLog("submodule " + Globals.SubModule);
            LogService.AddProcessLog("Job Id is " + Globals.JobId.ToString());
            LogService.AddProcessLog("Optionset Id is " + Globals.OptionSetId.ToString());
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
        public static void GetConfiguration()
        {
            LogService.AddProcessLog("Get Configuration");
            Globals.AppSettings.RiskmasterBaseUrl = System.Configuration.ConfigurationManager.AppSettings["RiskmasterBaseUrl"];
            Globals.AppSettings.AssureClaimsBaseUrl = System.Configuration.ConfigurationManager.AppSettings["AssureClaimsBaseUrl"];
            Globals.AppSettings.OutputLogDirectory = System.Configuration.ConfigurationManager.AppSettings["OutputLogDirectory"];
            Globals.AppSettings.HttpClientTimeOut = Convert.ToDouble(string.IsNullOrEmpty(System.Configuration.ConfigurationManager.AppSettings["HttpClientTimeOut"]) ? "15" : System.Configuration.ConfigurationManager.AppSettings["HttpClientTimeOut"]);
        }
    }
}
