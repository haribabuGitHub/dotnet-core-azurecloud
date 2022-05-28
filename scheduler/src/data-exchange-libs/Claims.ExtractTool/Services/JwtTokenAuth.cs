using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Claims.ExtractTool.Models;
using System.Dynamic;

namespace Claims.ExtractTool.Services
{
    public static class JwtTokenAuth
    {        
        public static string GetRMAJWT()
        {
            LogService.AddProcessLog("Getting JWT Token.", (int)LogService.LogType.Information);
            string jwt = string.Empty;
            try
            {
                if (string.IsNullOrEmpty(Globals.AuthToken))
                {
                    dynamic thirdPartyAuthentication = new ExpandoObject();
                    thirdPartyAuthentication.Audience = Globals.Audience;
                    thirdPartyAuthentication.ClientId = Globals.ClientId;
                    thirdPartyAuthentication.DsnName = Globals.DSN;
                    thirdPartyAuthentication.UserName = Globals.UserName;
                    thirdPartyAuthentication.Password = Globals.Password;
                    thirdPartyAuthentication.IsSAMLSSOEnabled = false;
                    thirdPartyAuthentication.IsFromUX = true;

                    using (HttpClient client = new HttpClient())
                    {
                        string sUrl = Globals.AppSettings.RiskmasterBaseUrl + "/authentications/thirdparty";
                        string sJsonString = JsonSerializer.Serialize(thirdPartyAuthentication);
                        client.DefaultRequestHeaders.Add("clientId", Globals.ClientId.ToString());
                        HttpResponseMessage response = client.PostAsync(sUrl, new StringContent(sJsonString, Encoding.UTF8, "application/json")).Result;
                        jwt = JsonSerializer.Deserialize<string>(response.Content.ReadAsStringAsync().Result);
                        if (string.IsNullOrEmpty(jwt))
                        {
                            string error = "Please make sure audience 'rmAUXTools' is setup in the system.";
                            LogService.AddProcessLog(error, (int)LogService.LogType.Error);
                            Exception exception = new Exception(error);
                            throw exception;
                        }
                    }                    
                    Globals.AuthToken = jwt;
                }
                return Globals.AuthToken;
            }
            catch (Exception ex)
            {
                string error = "An error occured while fetching JWT: " + ex.Message;
                LogService.AddProcessLog(error, (int)LogService.LogType.Error);
                LogService.WriteProcessLog();
                LogService.WriteValidationLog();
                Exception exception = new Exception(error);
                throw exception;
            }
        }
    }
}
