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
using System.Linq;
using Claims.Common;

namespace Claims.ExtractTool.Services
{
    public enum LogType
    {
        Error = 1, Information = 2, Vaildation = 3
    }
    public class CommonService : ICommon
    {        
        private readonly Globals _globals;
        public CommonService(Globals globals)
        {            
            _globals = globals;
        }
       
        public string GetProcessLogFilePath()
        {
            string OutputLogDirectory = Path.Combine(_globals.AppSettings.OutputLogDirectory, _globals.JobDirectory);
            return Path.Combine(OutputLogDirectory, _globals.ProcessLogFileName);
        }

        public string GetValidationLogFilePath()
        {
            string OutputLogDirectory = Path.Combine(_globals.AppSettings.OutputLogDirectory, _globals.JobDirectory);
            return Path.Combine(OutputLogDirectory, _globals.ValidationLogFileName);
        }
        public string GetExtractResultFilePath()
        {
            string OutputLogDirectory = Path.Combine(_globals.AppSettings.OutputLogDirectory, _globals.JobDirectory);
            return Path.Join(OutputLogDirectory, _globals.OutputFileName);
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
                        FileName = _globals.ProcessLogFileName.Split(".")[0],
                        JobId = _globals.JobId
                    };
                    listTaskManagerLogsModel.Add(TaskManagerLogsModel);
                    if (!_globals.IsSilentmode)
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
                        FileName = _globals.ValidationLogFileName.Split(".")[0],
                        JobId = _globals.JobId
                    };
                    listTaskManagerLogsModel.Add(TaskManagerLogsModel);
                    if (!_globals.IsSilentmode)
                    {
                        File.Delete(GetValidationLogFilePath());
                    }
                }
                if (File.Exists(GetExtractResultFilePath()))
                {
                    TaskManagerLogsModel = new TaskManagerLogsModel
                    {
                        FileExtension = _globals.OutputFileName.Split(".")[1],
                        FileName = _globals.OutputFileName.Split(".")[0],
                        JobId = _globals.JobId,
                        FileContent = Convert.ToBase64String(File.ReadAllBytes(GetExtractResultFilePath()))
                    };
                    listTaskManagerLogsModel.Add(TaskManagerLogsModel);
                    if (!_globals.IsSilentmode)
                    {
                        File.Delete(GetExtractResultFilePath());
                    }
                }
                if (!_globals.IsSilentmode)
                {
                    string OutputLogDirectory = Path.Combine(_globals.AppSettings.OutputLogDirectory, _globals.JobDirectory);
                    Directory.Delete(OutputLogDirectory, true);
                }
                if (listTaskManagerLogsModel.Count > 0)
                {                    
                    CallAPI("taskmanager/logs", "POST", listTaskManagerLogsModel);
                }
            }
            catch (Exception e)
            {
                Exception ex = new Exception(string.Format(Globalization.GetString("Claims.Scheduler.ExtractTool.ErrorForTMFiles", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode), e.Message));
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
                    client.Timeout = TimeSpan.FromMinutes(_globals.AppSettings.HttpClientTimeOut);
                    client.BaseAddress = new Uri(_globals.AppSettings.RiskmasterBaseUrl + pathSeparator + sUrl);
                    client.DefaultRequestHeaders.Add("clientId", _globals.EncryptedClientId);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", _globals.AuthToken);
                    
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

        public void PrepareFilesForTMDatabase(List<TaskManagerLogsModel> listTaskManagerLogsModel, string SourceDirectory)
        {
            // Get information about the output directory
            var dir = new DirectoryInfo(SourceDirectory);

            // Check if the source directory exists
            if (!dir.Exists)
                throw new DirectoryNotFoundException(string.Format(Globalization.GetString("Claims.Scheduler.ExtractTool.SourceDirNotFound", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode), dir.FullName));

            // Cache directories before we start copying
            DirectoryInfo[] dirs = dir.GetDirectories();


            // Get the files in the source directory and copy to the destination directory
            foreach (FileInfo file in dir.GetFiles())
            {
                TaskManagerLogsModel TaskManagerLogsModel = new TaskManagerLogsModel
                {
                    FileExtension = file.Name.Split(".")[1],
                    FileContent = Convert.ToBase64String(File.ReadAllBytes(file.FullName)),
                    FileName = file.Name.Split(".")[0],
                    JobId = _globals.JobId,
                    FolderName = GetFolderName(file.Name)
                };
                if (_globals.TimeStampAppendedToFile)
                {
                    TaskManagerLogsModel.AddTimestamp = false;
                }
                else
                {
                    TaskManagerLogsModel.AddTimestamp = true;
                }
                listTaskManagerLogsModel.Add(TaskManagerLogsModel);

            }

            // recursively copy all files under sub directories if any
            foreach (DirectoryInfo subDir in dirs)
            {                
                PrepareFilesForTMDatabase(listTaskManagerLogsModel, subDir.FullName);
            }

        }

        public string GetFolderName(string FileName)
        {
            return Convert.ToString(_globals.ExtractFileDetails.Where(x => x.FileName == FileName).Select(x => x.FolderName).FirstOrDefault());
        }

        public void AttachFilesInTMDatabase()
        {       
            List<TaskManagerLogsModel> listTaskManagerLogsModel = new List<TaskManagerLogsModel>();
            PrepareFilesForTMDatabase(listTaskManagerLogsModel, _globals.AppSettings.OutputLogDirectory);
            if (listTaskManagerLogsModel.Count > 0)
            {
                CallAPI("taskmanager/logs", "POST", listTaskManagerLogsModel);
            }            
            Directory.Delete(_globals.AppSettings.OutputLogDirectory, true);
        }

    }   
}
