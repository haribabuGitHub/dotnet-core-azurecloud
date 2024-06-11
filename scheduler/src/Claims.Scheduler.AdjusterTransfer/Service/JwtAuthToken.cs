using Claims.Common;
using Claims.Scheduler.AdjusterTransfer.Models;
using Claims.Security.Encryption;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;


using System.Text.Json;
namespace Claims.Scheduler.AdjusterTransfer.Service
{
    public class JwtAuthToken
    {
        protected JwtAuthToken()
        {
        }
        public static string GetRMAJWT(JwtAuthparamenter jwtParms, ILogger logger)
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
                        string error = Globalization.GetString("Claims.Scheduler.AdjusterTransfer.ErrorUpdatingJWT", Convert.ToInt32(RMCryptography.DecryptString(jwtParms.ClientId)), jwtParms.LanguageCode);
                        Exception exception = new Exception(error);
                        throw exception;
                    }
                    jwt = JsonSerializer.Deserialize<string>(responseString);
                    if (string.IsNullOrEmpty(jwt))
                    {
                        string error = Globalization.GetString("Claims.Scheduler.AdjusterTransfer.AudienceIsSetup", Convert.ToInt32(RMCryptography.DecryptString(jwtParms.ClientId)), jwtParms.LanguageCode);
                        Exception exception = new Exception(error);
                        throw exception;
                    }
                }
                return jwt;
            }
            catch (Exception ex)
            {
                StringBuilder sb = new StringBuilder();
                string error = Globalization.GetString("Claims.Scheduler.AdjusterTransfer.ErrorFetchingJWT", Convert.ToInt32(RMCryptography.DecryptString(jwtParms.ClientId)), jwtParms.LanguageCode);
                sb.AppendLine(error);
                sb.AppendLine(ex.Message);
                Exception exception = new Exception(sb.ToString());
                throw exception;
            }
        }
    }
}
