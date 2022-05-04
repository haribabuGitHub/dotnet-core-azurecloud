using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Claims.ExtractTool.Models;
using Newtonsoft.Json;

namespace Claims.ExtractTool.Services
{
    public static class Common
    {
        public static string GetResourcesFilePath(string file)
        {
            return Path.Combine(Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Resources"), file);
        }

        public static string GetProcessLogFilePath()
        {
            string OutputLogDirectory = Path.Combine(Globals.AppSettings.OutputLogDirectory, Globals.SubDirForLog);
            return Path.Combine(OutputLogDirectory, Globals.ProcessLogFileName);
        }

        public static string GetValidationLogFilePath()
        {
            string OutputLogDirectory = Path.Combine(Globals.AppSettings.OutputLogDirectory, Globals.SubDirForLog);
            return Path.Combine(OutputLogDirectory, Globals.ValidationLogFileName);
        }
        public static string GetExtractResultFilePath()
        {
            return Path.Join(Globals.AppSettings.OutputLogDirectory, Globals.OutputFileName);
        }
        public static void AttachTMfiles()
        {
            List<TaskManagerLogsModel> listTaskManagerLogsModel = new List<TaskManagerLogsModel>();
            TaskManagerLogsModel TaskManagerLogsModel;
            try
            {
                if (File.Exists(GetProcessLogFilePath()))
                {
                    TaskManagerLogsModel = new TaskManagerLogsModel();
                    TaskManagerLogsModel.FileExtension = "txt";
                    TaskManagerLogsModel.FileContent = Convert.ToBase64String(File.ReadAllBytes(GetProcessLogFilePath()));
                    TaskManagerLogsModel.FileName = Globals.ProcessLogFileName.Split(".")[0];
                    TaskManagerLogsModel.JobId = Globals.JobId;
                    listTaskManagerLogsModel.Add(TaskManagerLogsModel);
                    if (!Globals.IsSilentmode)
                    {
                        File.Delete(GetProcessLogFilePath());
                    }
                }
                if (File.Exists(GetValidationLogFilePath()))
                {
                    TaskManagerLogsModel = new TaskManagerLogsModel();
                    TaskManagerLogsModel.FileExtension = "txt";
                    TaskManagerLogsModel.FileContent = Convert.ToBase64String(File.ReadAllBytes(GetValidationLogFilePath()));
                    TaskManagerLogsModel.FileName = Globals.ValidationLogFileName.Split(".")[0];
                    TaskManagerLogsModel.JobId = Globals.JobId;
                    listTaskManagerLogsModel.Add(TaskManagerLogsModel);
                    if (!Globals.IsSilentmode)
                    {
                        File.Delete(GetValidationLogFilePath());
                    }
                }
                if (File.Exists(GetExtractResultFilePath()))
                {
                    TaskManagerLogsModel = new TaskManagerLogsModel();
                    TaskManagerLogsModel.FileExtension = Globals.OutputFileName.Split(".")[1];
                    TaskManagerLogsModel.FileName = Globals.OutputFileName.Split(".")[0];
                    TaskManagerLogsModel.JobId = Globals.JobId;
                    TaskManagerLogsModel.FileContent = Convert.ToBase64String(File.ReadAllBytes(GetExtractResultFilePath()));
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
                    Common.CallAPI("taskmanager/logs", "POST", listTaskManagerLogsModel);
                }
            }
            catch (Exception e)
            {
                Exception ex = new Exception("Error occured while saving TM Files." + e.Message);
                throw ex;
            }
        }

        public static dynamic CallAPI(string sUrl, string methodtype, dynamic inputobject)
        {
            dynamic objreturn = new ExpandoObject();

            if (string.IsNullOrEmpty(Globals.AuthToken))
            {
                JwtTokenAuth.GetRMAJWT();
            }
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
                    client.DefaultRequestHeaders.Add("clientId", Globals.ClientId.ToString());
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

        public static string ReplaceBlankWithSpace(string text)
        {
            return text.Replace("SBLANK", " ");
        }

        /// <summary>
        /// Replaces the special character to words.
        /// </summary>
        /// <param name="strReplace">The string replace.</param>
        /// <returns>strRepalceString.</returns>
        internal static string ReplaceSpecialCharacterToWords(string strReplace)
        {
            string strRepalceString = strReplace.Replace(" ", "SBLANK").Replace("/", "SBSLASH")
                    .Replace("~", "STILED").Replace("!", "SXCLAIMATION").Replace("@", "SATADD")
                    .Replace("#", "SHASH").Replace("$", "SDOLLAR").Replace("%", "SPERCENT").Replace("^", "SCAP")
                    .Replace("&", "SAMPERSAND").Replace("*", "SSTAR").Replace("(", "SUBRACE").Replace(")", "SLBRACE")
                    .Replace("-", "SDASH").Replace("\"", "SFSLASH").Replace("?", "SQUES").Replace(".", "SDOTS");
            return strRepalceString;
        }

        public static string GetCommaSeparatedString(List<string> list)
        {
            StringBuilder commaSeparatedString = new StringBuilder();
            foreach (string value in list)
            {
                if (commaSeparatedString.Length == 0)
                {
                    commaSeparatedString.Append(value);
                }
                else
                {
                    commaSeparatedString.Append(", ");
                    commaSeparatedString.Append(value);
                }
            }
            return commaSeparatedString.ToString();
        }
    }
}
