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
        protected JwtTokenAuth()
        {

        }
        public static void GetRMAJWT(Globals Globals)
        {
            string jwt = string.Empty;
            try
            {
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
                    client.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(Globals.ClientId.ToString()));//clientid cryptography
                    HttpResponseMessage response = client.PostAsync(sUrl, new StringContent(sJsonString, Encoding.UTF8, "application/json")).Result;
                    string responseString = response.Content.ReadAsStringAsync().Result;
                    if (responseString.ToLower().Contains("unauthorized"))
                    {
                        Exception exception = new Exception(Globalization.GetString("Claims.Scheduler.ImportTool.ErrorUpdatingJWT", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()));
                        LoggingProcess.ProcessLogger(exception.Message, (int)LoggingProcess.LogType.Error, Globals);
                        throw exception;
                    }
                    jwt = JsonSerializer.Deserialize<string>(response.Content.ReadAsStringAsync().Result);
                    if (string.IsNullOrEmpty(jwt))
                    {

                        Exception exception = new Exception(Globalization.GetString("Claims.Scheduler.ImportTool.rmAUXToolsError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()));
                        LoggingProcess.ProcessLogger(exception.Message, (int)LoggingProcess.LogType.Error, Globals);
                        throw exception;
                    }
                }

                Globals.AuthToken = jwt;
            }
            catch (Exception ex)
            {

                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.JWTError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }
    }
}
