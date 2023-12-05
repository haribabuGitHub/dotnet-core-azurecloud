using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Dynamic;
using Microsoft.Extensions.Logging;
using Claims.Common;
using Claims.ExtractTool.Models;
using Claims.Security.Encryption;

namespace Claims.ExtractTool.Services
{
    public class JwtTokenAuth
    {

        protected JwtTokenAuth()
        {
            
        }
        public static string GetRMAJWT( JwtParameters jwtParms, ILogger logger)
        {
            string jwt = string.Empty;
            string sJsonString = string.Empty;
            string responseString = string.Empty;
            try
            {
                dynamic thirdPartyAuthentication = new ExpandoObject();
                thirdPartyAuthentication.Audience = "rmAUXTools";
                thirdPartyAuthentication.ClientId = jwtParms.ClientId;
                thirdPartyAuthentication.DsnName = jwtParms.DsnName;
                thirdPartyAuthentication.UserName = jwtParms.UserName;
                thirdPartyAuthentication.Password = jwtParms.Password;
                thirdPartyAuthentication.IsSAMLSSOEnabled = false;
                thirdPartyAuthentication.IsFromUX = true;

                using (HttpClient client = new HttpClient())
                {
                    string sUrl = jwtParms.RiskmasterBaseUrl + "/authentications/thirdparty";
                    sJsonString = JsonSerializer.Serialize(thirdPartyAuthentication);
                    client.Timeout = TimeSpan.FromMinutes(jwtParms.TimeOut);
                    client.DefaultRequestHeaders.Add("clientId", jwtParms.ClientId);

                    HttpResponseMessage response = client.PostAsync(sUrl, new StringContent(sJsonString, Encoding.UTF8, "application/json")).Result;
                    responseString = response.Content.ReadAsStringAsync().Result;
                    if (responseString.ToLower().Contains("unauthorized"))
                    {
                        string error = Globalization.GetString("Claims.Scheduler.ExtractTool.ErrorUpdatingJWT", Convert.ToInt32(RMCryptography.DecryptString(jwtParms.ClientId)), jwtParms.LanguageCode);
                        Exception exception = new Exception(error);
                        throw exception;
                    }
                    jwt = JsonSerializer.Deserialize<string>(responseString);
                    if (string.IsNullOrEmpty(jwt))
                    {
                        string error = Globalization.GetString("Claims.Scheduler.ExtractTool.AudienceIsSetup", Convert.ToInt32(RMCryptography.DecryptString(jwtParms.ClientId)), jwtParms.LanguageCode);
                        Exception exception = new Exception(error);
                        throw exception;
                    }
                }

                return jwt;
            }
            catch (Exception ex)
            {
                StringBuilder sb = new StringBuilder();
                string error = Globalization.GetString("Claims.Scheduler.ExtractTool.ErrorFetchingJWT", Convert.ToInt32(RMCryptography.DecryptString(jwtParms.ClientId)), jwtParms.LanguageCode);
                sb.AppendLine(error);
                string log = sb.ToString();
                sb.AppendLine(ex.Message);
                logger.LogError("{log}",log);
                Exception exception = new Exception(sb.ToString());
                throw exception;
            }
        }
    }
}
