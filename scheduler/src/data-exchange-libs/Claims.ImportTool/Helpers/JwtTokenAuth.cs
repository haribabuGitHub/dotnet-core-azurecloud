using ImportTools.Models;
using System;
using System.Dynamic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Claims.Security.Encryption;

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
                    jwt = JsonSerializer.Deserialize<string>(response.Content.ReadAsStringAsync().Result);
                    if (string.IsNullOrEmpty(jwt))
                    {

                        Exception exception = new Exception("Please make sure audience 'rmAUXTools' is setup in the system.");
                        LoggingProcess.ProcessLogger(exception.Message, (int)LoggingProcess.LogType.Error, Globals);
                        throw exception;
                    }
                }

                Globals.AuthToken = jwt;

            }
            catch (Exception ex)
            {

                LoggingProcess.ProcessLogger("An error occured while fetching JWT: " + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }
    }
}
