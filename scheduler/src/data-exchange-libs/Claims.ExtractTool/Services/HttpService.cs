using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Claims.ExtractTool.Models;
using Newtonsoft.Json;

namespace Claims.ExtractTool.Services
{
    public abstract class HttpService
    {
        private readonly HttpClient _client;

        protected HttpService()
        {
            _client = new HttpClient();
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
            if (headers != null)
            {
                using var header = headers.GetEnumerator();
                while (header.MoveNext())
                {
                    message.Headers.Add(header.Current.Key, header.Current.Value);
                }
            }

            ServicePointManager.SecurityProtocol |= SecurityProtocolType.SystemDefault | SecurityProtocolType.Tls12;
            var response = await _client.SendAsync(message);
            var result = await response.Content.ReadAsStringAsync();
            if (response.StatusCode != HttpStatusCode.OK)
            {
                LogService.AddProcessLog(result, (int)LogService.LogType.Information);
            }
            return JsonConvert.DeserializeObject<T>(result);
        }

        #endregion
    }
}
