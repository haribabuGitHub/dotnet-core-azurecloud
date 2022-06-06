using System;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Newtonsoft.Json;

namespace Claims.ExtractTool.Services
{
    public class AssureClaimsService : HttpService, IAssureClaimsService
    {
        private readonly ExtractToolHttpHeaders _headers;
        private readonly Globals Globals;
        private readonly IHttpClientFactory _httpClientFactory;
        public AssureClaimsService(IHttpClientFactory httpClientFactory, Globals globals) : base(httpClientFactory, globals)
        {
            Globals = globals;
            _httpClientFactory = httpClientFactory;
            _headers = new ExtractToolHttpHeaders
            {
                { "Authorization", $"bearer {this.GetAuthToken()}" },
                { "clientId", Globals.ClientId}
            };
        }

        public async Task<T> CallRiskmasterAPI<T>(string uri, HttpMethod method, object data = null)
        {
            var token = _headers.GetValues("Authorization").FirstOrDefault();
            token = token.Replace("bearer ", "");
            _headers.Remove("Authorization");
            _headers.Add("Authorization", token);
            string url = Globals.AppSettings.RiskmasterBaseUrl + uri;
            return await this.CallAPI<T>(url, method, data);
        }

        public async Task<T> CallAssureClaimsAPI<T>(string uri, HttpMethod method, object data = null)
        {
            string url = Globals.AppSettings.AssureClaimsBaseUrl + uri;
            return await this.CallAPI<T>(url, method, data);
        }
        private async Task<T> CallAPI<T>(string url, HttpMethod method, object data = null)
        {   
            switch (method.Method)
            {
                case "GET":
                    {
                        return await this.Get<T>(url, _headers);
                    }
                case "PUT":
                    {
                        return await this.Put<T>(url, data, _headers);
                    }
                case "POST":
                    {
                        return await this.Post<T>(url, data, _headers);
                    }
                case "DELETE":
                    {
                        return await this.Delete<T>(url, _headers);
                    }
                default:
                    {
                        throw null;
                    }
            }
        }

        private string GetAuthToken()
        {
            return Globals.AuthToken;
        }

        public static dynamic CallAssureClaimsAPI(string sUrl, string methodtype, dynamic inputobject, string AuthToken, double HttpClientTimeOut, string ClientId)
        {
            dynamic objreturn = new ExpandoObject();           
            using (HttpClient client = new HttpClient())
            {
                string sJsonString = string.Empty;
                string urlParameters = string.Empty;
                HttpResponseMessage response = null;
                try
                {
                    response = new HttpResponseMessage();
                    client.Timeout = TimeSpan.FromMinutes(HttpClientTimeOut);
                    client.BaseAddress = new Uri(sUrl);
                    client.DefaultRequestHeaders.Add("clientId", ClientId.ToString());
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", AuthToken);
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
                        Exception e = new Exception(response.Content.ReadAsStringAsync().Result);
                        throw e;
                    }

                    try
                    {
                        if (response != null)
                        {
                            objreturn = response.Content.ReadAsStringAsync().Result;
                        }
                    }
                    catch (Exception innerException)
                    {
                        Exception e = new Exception(innerException.Message);
                        throw e;
                    }
                }
                catch (Exception ex)
                {
                    Exception e = new Exception(ex.Message);
                    throw e;
                }
            }
            return objreturn;
        }
    }
}
