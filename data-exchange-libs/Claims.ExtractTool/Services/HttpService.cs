using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Claims.ExtractTool.Models;
using Newtonsoft.Json;
using Claims.Models;

namespace Claims.ExtractTool.Services
{
    public abstract class HttpService
    {        
        private readonly Globals _globals;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly LogService _logService;
        protected HttpService(IHttpClientFactory httpClientFactory,Globals globals, LogService logService)
        {
            _httpClientFactory = httpClientFactory;
            _globals = globals;
            _logService = logService;
        }

        protected async Task<T> Get<T>(string uri, ExtractToolHttpHeaders headers = null)
        {   
            using var message = new HttpRequestMessage();
            message.Method = HttpMethod.Get;
            message.RequestUri = new Uri(uri);
            return await this.ProcessHttpRequestMessage<T>(message, headers);
        }

        protected async Task<T> Post<T>(string uri, object data, ExtractToolHttpHeaders headers = null)
        {
            string sJsonString = JsonConvert.SerializeObject(data);
            _logService.AddProcessLog("search request : " + sJsonString);
            using var message = new HttpRequestMessage();
            message.Method = HttpMethod.Post;
            message.RequestUri = new Uri(uri);
            message.Content = new StringContent(sJsonString, Encoding.UTF8, "application/json");            
            return await this.ProcessHttpRequestMessage<T>(message, headers);
        }

        protected async Task<T> Put<T>(string uri, object data, ExtractToolHttpHeaders headers = null)
        {
            string sJsonString = JsonConvert.SerializeObject(data);
            using var message = new HttpRequestMessage();
            message.Method = HttpMethod.Put;
            message.RequestUri = new Uri(uri);
            message.Content = new StringContent(sJsonString, Encoding.UTF8, "application/json");
            return await this.ProcessHttpRequestMessage<T>(message, headers);
        }

        protected async Task<T> Delete<T>(string uri, ExtractToolHttpHeaders headers = null)
        {
            using var message = new HttpRequestMessage();
            message.Method = HttpMethod.Delete;
            message.RequestUri = new Uri(uri);
            return await this.ProcessHttpRequestMessage<T>(message, headers);
        }

        #region Private methods
        private async Task<T> ProcessHttpRequestMessage<T>(HttpRequestMessage message, ExtractToolHttpHeaders headers = null)
        {
            _logService.AddProcessLog(message.RequestUri.AbsoluteUri, (int)LogType.Information);
            if (headers != null)
            {
                using var header = headers.GetEnumerator();
                while (header.MoveNext())
                {
                    message.Headers.Add(header.Current.Key, header.Current.Value);
                    _logService.AddProcessLog("header key :" + header.Current.Key + ", Header Value : " + header.Current.Value);
                }
            }
            HttpClient client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromMinutes(_globals.AppSettings.HttpClientTimeOut);
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.SystemDefault | SecurityProtocolType.Tls12;
            var response = await client.SendAsync(message);
            var result = await response.Content.ReadAsStringAsync();
            ApiMessage apiMsg = JsonConvert.DeserializeObject<ApiMessage>(result);
            if (apiMsg != null && !string.IsNullOrEmpty(apiMsg.Message))
            {
                _logService.AddProcessLog(apiMsg.Message, (int)LogType.Error);
            }
            return JsonConvert.DeserializeObject<T>(result);
        }

        #endregion
    }
}
