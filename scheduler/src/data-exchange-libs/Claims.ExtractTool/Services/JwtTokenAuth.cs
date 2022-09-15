using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Dynamic;
using Microsoft.Extensions.Logging;
using Claims.Common;
using Claims.ExtractTool.Models;

namespace Claims.ExtractTool.Services
{
    public class JwtTokenAuth
    {
        private readonly Globals _globals;

        public JwtTokenAuth(Globals globals)
        {
            _globals = globals;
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
                    jwt = JsonSerializer.Deserialize<string>(responseString);
                    if (string.IsNullOrEmpty(jwt))
                    {
                        string error = Globalization.GetString("Claims.Scheduler.1099-MISC.AudienceIsSetup", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode);
                        Exception exception = new Exception(error);
                        throw exception;
                    }
                }

                return jwt;
            }
            catch (Exception ex)
            {
                StringBuilder sb = new StringBuilder();
                string error = Globalization.GetString("Claims.Scheduler.1099-MISC.ErrorFetchingJWT", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode);
                sb.AppendLine(error);
                sb.AppendLine(ex.Message);
                logger.LogError(sb.ToString());
                Exception exception = new Exception(sb.ToString());
                throw exception;
            }
        }
    }
}
