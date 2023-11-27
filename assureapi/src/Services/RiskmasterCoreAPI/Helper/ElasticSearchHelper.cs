using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using ElasticSearchAPI.Models;

namespace ElasticSearchAPI.Helper
{
    public class ElasticSearchHelper
    {
        // Todo :: Messages to come from DB. Remove after testing
        public static string SuccessMessage = "Operation Completed Successfully";
        public APIMessageModel CallElasticAPI(string apiUrl, string httpVerb, string jsonContent, string licenseType, string httpsUserName, string httpsPassword)
        {
            try
            {               
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    string sJsonString = jsonContent;
                    string urlParameters = string.Empty;
                    

                    if(!string.IsNullOrEmpty(httpsUserName) && !string.IsNullOrEmpty(httpsPassword))
                    {
                        var base64authorization = Convert.ToBase64String(Encoding.ASCII.GetBytes(httpsUserName + ":" + httpsPassword));
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64authorization);
                    }

                    HttpResponseMessage response = new HttpResponseMessage();                    
                    switch (httpVerb)
                    {
                        case "GET":
                            response = client.GetAsync(urlParameters).Result;                            
                            break;
                        case "POST":
                            response = client.PostAsync(urlParameters, new StringContent(sJsonString, Encoding.UTF8, "application/json")).Result;
                            break;
                        case "PUT":
                            response = client.PutAsync(urlParameters, new StringContent(sJsonString, Encoding.UTF8, "application/json")).Result;
                            break;
                        case "DELETE":
                            response = client.DeleteAsync(urlParameters).Result;
                            break;
                        case "HEAD":
                            response = client.SendAsync(new HttpRequestMessage(HttpMethod.Head, apiUrl)).Result;
                            break;
                    }
                    
                    if (response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.Created)
                    {
                        return new APIMessageModel()
                        {
                            Type = "Ok",
                            Message = SuccessMessage,
                            Status = 200,
                            Response = response,
                            BasePath = ConfigModel.JsonPath
                        };
                    }
                    else if(response.StatusCode == HttpStatusCode.NotFound)
                    {
                        return new APIMessageModel()
                        {
                            Type = "NotFound",
                            Message = response.RequestMessage.ToString(),
                            Status = 404,
                            Response = response,
                            BasePath = ConfigModel.JsonPath
                        };
                    }
                    else
                    {
                        var ErrMsg = JsonSerializer.Deserialize<CreateIndexErrorModel>(response.Content.ReadAsStringAsync().Result);
                        return new APIMessageModel()
                        {
                            Type = ErrMsg.error.type,
                            Message = ErrMsg.error.reason,
                            Status = ErrMsg.status,
                            Response = response,
                            BasePath = ConfigModel.JsonPath
                        };                        
                    }
                }
            }
            catch (Exception ex)
            {
                // Todo :: Logging & Exception Handling
                return new APIMessageModel()
                {
                    Type = "Exception",
                    Message = ex.Message + " - " + ex.Source,
                    BasePath = ConfigModel.JsonPath
                };
            }           
        }
        public string ReadJsonFile(string fileName)
        {
            string jsonOutput = string.Empty;
            using (StreamReader sr = new StreamReader(fileName))
            {
                jsonOutput = sr.ReadToEnd();
            }
            return jsonOutput;
        }                
    }
}
