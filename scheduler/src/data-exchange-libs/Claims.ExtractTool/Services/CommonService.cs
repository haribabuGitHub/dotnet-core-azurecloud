using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Newtonsoft.Json;

namespace Claims.ExtractTool.Services
{
    public enum LogType
    {
        Error = 1, Information = 2, Vaildation = 3
    }
    public class CommonService : ICommon
    {        
        private readonly Globals Globals;
        public CommonService(Globals globals)
        {            
            Globals = globals;
        }
       
        public string GetProcessLogFilePath()
        {
            string OutputLogDirectory = Path.Combine(Globals.AppSettings.OutputLogDirectory, Globals.SubDirForLog);
            return Path.Combine(OutputLogDirectory, Globals.ProcessLogFileName);
        }

        public string GetValidationLogFilePath()
        {
            string OutputLogDirectory = Path.Combine(Globals.AppSettings.OutputLogDirectory, Globals.SubDirForLog);
            return Path.Combine(OutputLogDirectory, Globals.ValidationLogFileName);
        }
        public string GetExtractResultFilePath()
        {
            string OutputLogDirectory = Path.Combine(Globals.AppSettings.OutputLogDirectory, Globals.SubDirForLog);
            return Path.Join(OutputLogDirectory, Globals.OutputFileName);
        }
        public void AttachTMfiles()
        {
            List<TaskManagerLogsModel> listTaskManagerLogsModel = new List<TaskManagerLogsModel>();
            TaskManagerLogsModel TaskManagerLogsModel;
            try
            {
                if (File.Exists(GetProcessLogFilePath()))
                {
                    TaskManagerLogsModel = new TaskManagerLogsModel
                    {
                        FileExtension = "txt",
                        FileContent = Convert.ToBase64String(File.ReadAllBytes(GetProcessLogFilePath())),
                        FileName = Globals.ProcessLogFileName.Split(".")[0],
                        JobId = Globals.JobId
                    };
                    listTaskManagerLogsModel.Add(TaskManagerLogsModel);
                    if (!Globals.IsSilentmode)
                    {
                        File.Delete(GetProcessLogFilePath());
                    }
                }
                if (File.Exists(GetValidationLogFilePath()))
                {
                    TaskManagerLogsModel = new TaskManagerLogsModel
                    {
                        FileExtension = "txt",
                        FileContent = Convert.ToBase64String(File.ReadAllBytes(GetValidationLogFilePath())),
                        FileName = Globals.ValidationLogFileName.Split(".")[0],
                        JobId = Globals.JobId
                    };
                    listTaskManagerLogsModel.Add(TaskManagerLogsModel);
                    if (!Globals.IsSilentmode)
                    {
                        File.Delete(GetValidationLogFilePath());
                    }
                }
                if (File.Exists(GetExtractResultFilePath()))
                {
                    TaskManagerLogsModel = new TaskManagerLogsModel
                    {
                        FileExtension = Globals.OutputFileName.Split(".")[1],
                        FileName = Globals.OutputFileName.Split(".")[0],
                        JobId = Globals.JobId,
                        FileContent = Convert.ToBase64String(File.ReadAllBytes(GetExtractResultFilePath()))
                    };
                    listTaskManagerLogsModel.Add(TaskManagerLogsModel);
                    if (!Globals.IsSilentmode)
                    {
                        File.Delete(GetExtractResultFilePath());
                    }
                }
                if (!Globals.IsSilentmode)
                {
                    string OutputLogDirectory = Path.Combine(Globals.AppSettings.OutputLogDirectory, Globals.SubDirForLog);
                    Directory.Delete(OutputLogDirectory, true);
                }
                if (listTaskManagerLogsModel.Count > 0)
                {                    
                    CallAPI("taskmanager/logs", "POST", listTaskManagerLogsModel);
                }
            }
            catch (Exception e)
            {
                Exception ex = new Exception("Error occured while saving TM Files." + e.Message);
                throw ex;
            }
        }

        public dynamic CallAPI(string sUrl, string methodtype, dynamic inputobject)
        {
            dynamic objreturn = new ExpandoObject();
            using (HttpClient client = new HttpClient())
            {
                string sJsonString = string.Empty;
                string urlParameters = string.Empty;
                HttpResponseMessage response = null;
                string pathSeparator = "/";
                try
                {                    
                    client.Timeout = TimeSpan.FromMinutes(Globals.AppSettings.HttpClientTimeOut);
                    client.BaseAddress = new Uri(Globals.AppSettings.RiskmasterBaseUrl + pathSeparator + sUrl);
                    client.DefaultRequestHeaders.Add("clientId", Globals.EncryptedClientId);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", Globals.AuthToken);
                    
                    System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    switch (methodtype.ToUpper())
                    {
                        case "GET":
                            response = client.GetAsync(urlParameters).Result;
                            break;
                        case "DELETE":
                            response = client.DeleteAsync(urlParameters).Result;
                            break;
                        case "POST":
                            sJsonString = JsonConvert.SerializeObject(inputobject);
                            response = client.PostAsync(urlParameters, new StringContent(sJsonString, Encoding.UTF8, "application/json")).Result;
                            break;
                    }

                    if (response != null && response.StatusCode != HttpStatusCode.OK)
                    {
                        Exception exception = new Exception(response.Content.ReadAsStringAsync().Result);
                        throw exception;
                    }

                    if (response != null)
                    {
                        objreturn = response.Content.ReadAsStringAsync().Result;
                    }
                }
                catch (Exception ex)
                {
                    Exception exception = new Exception(ex.Message);
                    throw exception;
                }
            }
            return objreturn;
        }

        
    }

   
}
