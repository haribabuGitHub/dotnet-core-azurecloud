namespace Claims.Application.UtilitiesAdaptor
{
    using System;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Formatting;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading.Tasks;
    using System.Web.Http;
    using Claims.Security.Encryption;

    /// <summary>
    /// A class can used to send a http request based on verbs.
    /// </summary>
    public class HttpClientUtility
    {
        /// <summary>
        /// Send a HTTP request to provided base address and route 
        /// </summary>
        /// <param name="baseAddress">The base address of http request.</param>
        /// <param name="route">The actual route of function you want hit.</param>
        /// <param name="mediaType">MediaType to send in header.</param>
        /// <param name="httpMethod">Http verbs</param>
        /// <param name="sessionId">Authontication Token</param>
        /// <param name="clientId">Client Id</param>
        /// <param name="requestData">Data to be send via request</param>
        /// <returns>HttpResponseMessage.</returns>
        public static async Task<HttpResponseMessage> SendHttpRequest(string baseAddress, string route, string mediaType, HttpMethod httpMethod, string sessionId, string clientId = null, string requestData = null)
        {
            HttpResponseMessage response = null;
            HttpStatusCode code = 0;
            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(baseAddress);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(mediaType));
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", sessionId);
                    if (!string.IsNullOrEmpty(clientId))
                    {
                        client.DefaultRequestHeaders.Add("ClientId", clientId != "0" ? RMCryptography.EncryptString(clientId) : clientId);
                    }

                    client.DefaultRequestHeaders.Add("IsFromUX", "true");
                    response = await SendRequestAccordingToHttpVerb(baseAddress, route, httpMethod.Method, client, response, requestData).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                code = HttpStatusCode.BadRequest;
                var content = new { Message = ex.Message };
                response = new HttpResponseMessage(code)
                {
                    ReasonPhrase = ex.Message,
                    RequestMessage = new HttpRequestMessage(httpMethod, baseAddress + "/" + route),
                    Content = new ObjectContent(content.GetType(), content, new JsonMediaTypeFormatter()),
                };
            }

            return response;
        }

        /// <summary>
        /// Upload file.
        /// </summary>
        /// <param name="baseAddress">The base address.</param>
        /// <param name="route">The route.</param>
        /// <param name="fileIdentifier">The file identifier.</param>
        /// <param name="sessionId">The user Token.</param>
        /// <param name="clientId">User Client Id.</param>
        /// <param name="DSN">User data source name.</param>
        /// <param name="fileBytes">The file in bytes.</param>
        /// <param name="fileName">The file name.</param>
        /// <param name="fileSize">The file size.</param>
        /// <param name="userName">The user name.</param>
        /// <param name="objMultipartContent">The Multi part Content.</param>
        /// <param name="lContentRangeFrom">The Content Range From.</param>
        /// <param name="lContentRangeTo">The Content Range to.</param>
        /// <param name="lContentLength">The Content length.</param>
        /// <param name="bAddContentRange">The Content Range.</param>
        /// <returns>A Http Response Message.</returns>
        public static async Task<HttpResponseMessage> SendHttpMultipartContentRequest(string baseAddress, string route, string fileIdentifier, string sessionId, string clientId, string DSN = null, byte[] fileBytes = null, string fileName = null, long fileSize = 0, string userName = null, MultipartContent objMultipartContent = null, long lContentRangeFrom = 0, long lContentRangeTo = 0, long lContentLength = 0, bool bAddContentRange = false)
        {
            HttpResponseMessage response = null;
            HttpStatusCode code = 0;
            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(baseAddress);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", sessionId);
                    client.DefaultRequestHeaders.Add("X-File-Identifier", fileIdentifier);
                    client.DefaultRequestHeaders.Add("ClientId", clientId != "0" ? RMCryptography.EncryptString(clientId) : clientId);
                    client.DefaultRequestHeaders.Add("UserName", RMCryptography.EncryptString(userName));
                    client.DefaultRequestHeaders.Add("DsnName", DSN);
                    if (objMultipartContent == null)
                    {
                        var fileContent = new ByteArrayContent(fileBytes);
                        fileContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                        {
                            FileName = fileName,
                        };
                        fileContent.Headers.Add("X-File-Identifier", fileIdentifier);
                        fileContent.Headers.Add("ClientId", clientId != "0" ? RMCryptography.EncryptString(clientId) : clientId);
                        fileContent.Headers.Add("UserName", RMCryptography.EncryptString(userName));
                        fileContent.Headers.Add("DsnName", DSN);
                        objMultipartContent = new MultipartContent();
                        if (bAddContentRange)
                        {
                            objMultipartContent.Headers.ContentRange = new ContentRangeHeaderValue(lContentRangeFrom, lContentRangeTo, fileSize);
                        }

                        objMultipartContent.Add(fileContent);
                    }

                    response = await SendRequestAccordingToHttpVerb(baseAddress, route, "POSTMULTIPARTCONTENT", client, response, null, objMultipartContent);
                }
            }
            catch (Exception ex)
            {
                code = HttpStatusCode.BadRequest;
                var content = new { Message = ex.Message };
                response = new HttpResponseMessage(code)
                {
                    ReasonPhrase = ex.Message,
                    RequestMessage = new HttpRequestMessage(HttpMethod.Post, baseAddress + "/" + route),
                    Content = new ObjectContent(content.GetType(), content, new JsonMediaTypeFormatter()),
                };
            }

            return response;
        }

        /// <summary>
        /// Send Http request according to http verbs.
        /// </summary>
        /// <param name="baseUrl">The base address of http request.</param>
        /// <param name="route">The actual route of function you want hit.</param>
        /// <param name="httpVerb">Http verbs</param>
        /// <param name="httpClient">HttpClient Object</param>
        /// <param name="httpResponseMessage">HttpResponseMessage Object</param>
        /// <param name="requestData">Data to be send via request</param>
        /// <returns>The Http Response Message.</returns>
        private static async Task<HttpResponseMessage> SendRequestAccordingToHttpVerb(string baseUrl, string route, string httpVerb, HttpClient httpClient, HttpResponseMessage httpResponseMessage, string requestData = null, MultipartContent multipartContentData = null)
        {
            switch (httpVerb)
            {
                case "GET":
                    httpResponseMessage = await httpClient.GetAsync(route).ConfigureAwait(false);
                    break;
                case "POST":
                    HttpContent inputContent = new StringContent(requestData, Encoding.UTF8, "application/json");
                    httpResponseMessage = await httpClient.PostAsync(route, inputContent);
                    break;
                case "POSTMULTIPARTCONTENT":
                    httpResponseMessage = await httpClient.PostAsync(route, multipartContentData);
                    break;

            }
            return httpResponseMessage;
        }
    }
}
