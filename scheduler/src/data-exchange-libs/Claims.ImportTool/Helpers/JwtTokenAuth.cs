using Claims.Common;
using Claims.Security.Encryption;
using ImportTools.Models;
using System;
using System.Dynamic;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace ImportTools.Helpers
{
    //sbose34 changes class from static to non static
    public class JwtTokenAuth
    {
        //sbose34 added a parameter of Globals class object
        public void GetRMAJWT(Globals Globals)
        {
            string jwt = string.Empty;
            try
            {
                LoggingProcess.ProcessLogger("Start for GetRMAJWT token", (int)LoggingProcess.LogType.Information, Globals);

                dynamic thirdPartyAuthentication = new ExpandoObject();
                thirdPartyAuthentication.Audience = Globals.Audience;
                thirdPartyAuthentication.ClientId = Globals.ClientId;
                thirdPartyAuthentication.DsnName = Globals.DSNName;
                thirdPartyAuthentication.UserName = Globals.UserName;
                thirdPartyAuthentication.Password = Globals.Password;
                thirdPartyAuthentication.IsSAMLSSOEnabled = false;
                thirdPartyAuthentication.IsFromUX = true;

                using (HttpClient client = new HttpClient())
                {
                    string sUrl = Globals.appsettingsConfig.rmAApiUrl + "/authentications/thirdparty";

                    string sJsonString = JsonSerializer.Serialize(thirdPartyAuthentication);
                    LoggingProcess.ProcessLogger("json-"+sJsonString+"Url-"+sUrl+"ClientID-"+ Globals.ClientId, (int)LoggingProcess.LogType.Information, Globals);
                    LoggingProcess.ProcessLogger("EncryptClientID-" + RMCryptography.EncryptString(Globals.ClientId), (int)LoggingProcess.LogType.Information, Globals);

                    client.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(Globals.ClientId.ToString()));//clientid cryptography
                    HttpResponseMessage response = client.PostAsync(sUrl, new StringContent(sJsonString, Encoding.UTF8, "application/json")).Result;
                    jwt = JsonSerializer.Deserialize<string>(response.Content.ReadAsStringAsync().Result);
                    if (string.IsNullOrEmpty(jwt))
                    {

                        Exception exception = new Exception(Globalization.GetString("Claims.Scheduler.ImportExport.rmAUXToolsError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()));
                        LoggingProcess.ProcessLogger(exception.Message, (int)LoggingProcess.LogType.Error, Globals);
                        throw exception;
                    }
                }

                Globals.AuthToken = jwt;

                LoggingProcess.ProcessLogger("JwtToken-" + Globals.AuthToken, (int)LoggingProcess.LogType.Information, Globals);


            }
            catch (Exception ex)
            {

                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportExport.JWTError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }
    }
}
