using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Dynamic;
using Microsoft.Extensions.Logging;

namespace Claims.ExtractTool.Services
{
    public class JwtTokenAuth
    {

        public JwtTokenAuth()
        {

        }
        public string GetRMAJWT(string ClientId, string DsnName, string UserName, string Password, string RiskmasterBaseUrl, ILogger logger, Double TimeOut)
        {
            string jwt = string.Empty;
            string sJsonString = string.Empty;
            string responseString = string.Empty;
            try
            {
                dynamic thirdPartyAuthentication = new ExpandoObject();
                thirdPartyAuthentication.Audience = "rmAUXTools";
                thirdPartyAuthentication.ClientId = ClientId;
                thirdPartyAuthentication.DsnName = DsnName;
                thirdPartyAuthentication.UserName = UserName;
                thirdPartyAuthentication.Password = Password;
                thirdPartyAuthentication.IsSAMLSSOEnabled = false;
                thirdPartyAuthentication.IsFromUX = true;

                using (HttpClient client = new HttpClient())
                {
                    string sUrl = RiskmasterBaseUrl + "/authentications/thirdparty";
                    sJsonString = JsonSerializer.Serialize(thirdPartyAuthentication);
                    client.Timeout = TimeSpan.FromMinutes(TimeOut);
                    client.DefaultRequestHeaders.Add("clientId", ClientId);

                    HttpResponseMessage response = client.PostAsync(sUrl, new StringContent(sJsonString, Encoding.UTF8, "application/json")).Result;
                    responseString = response.Content.ReadAsStringAsync().Result;
                    jwt = JsonSerializer.Deserialize<string>(response.Content.ReadAsStringAsync().Result);
                    if (string.IsNullOrEmpty(jwt))
                    {
                        string error = "Please make sure audience 'rmAUXTools' is setup in the system.";
                        Exception exception = new Exception(error);
                        throw exception;
                    }
                }

                return jwt;
            }
            catch (Exception ex)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(" An error occured while fetching JWT:");
                sb.AppendLine(" url is " + RiskmasterBaseUrl + "/authentications/thirdparty ");
                sb.AppendLine(" client id is " + ClientId);
                sb.AppendLine(" user name is " + UserName);
                sb.AppendLine(" dsn is " + DsnName);
                sb.AppendLine(" pass is " + Password);
                sb.AppendLine(" request string is " + sJsonString);
                sb.AppendLine(" response string is " + responseString);
                sb.AppendLine(" error is " + ex.Message);
                logger.LogError(sb.ToString());
                Exception exception = new Exception(sb.ToString());
                throw exception;
            }
        }
    }
}
