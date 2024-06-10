using System;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Claims.Scheduler.AdjusterTransfer.Interface;
using Claims.Security;
using Claims.Security.Encryption;
using Newtonsoft.Json;

namespace Claims.Scheduler.AdjusterTransfer.Service
{
    public class RiskmasterApiService:IRiskmasterApiCall
    {
         public  dynamic CallRiskmasterAPI(string sUrl, string methodtype, dynamic inputobject,string tokenkey, string baseurl,int ClientId)
        {
            dynamic objreturn = new ExpandoObject();
            using (HttpClient client = new HttpClient())
            {
                string sJsonString = string.Empty;
                string urlParameters = string.Empty;
                HttpResponseMessage response = null;
                string pathSeparator = "/";
                try
                {
                    client.BaseAddress = new Uri(baseurl + pathSeparator + sUrl);
                    client.DefaultRequestHeaders.Add("ClientId", ClientId.ToString() != "0" ? RMCryptography.EncryptString(ClientId.ToString()) : ClientId.ToString());
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", tokenkey);
                    switch (methodtype.ToUpper())
                    {
                        case "GET":
                            response = client.GetAsync(urlParameters).Result;
                            break;
                        case "DELETE":
                            response = client.DeleteAsync(urlParameters).Result;
                            break;
                        case "POST":
                            sJsonString = JsonConvert.SerializeObject(inputobject);
                            response = client.PostAsync(urlParameters, new StringContent(sJsonString, Encoding.UTF8, "application/json")).Result;
                            break;
                    }
                    if (response != null && response.StatusCode != HttpStatusCode.OK)
                    {
                        Exception exception = new Exception(response.Content.ReadAsStringAsync().Result);
                        throw exception;
                    }
                    if (response != null)
                    {
                        objreturn = response.Content.ReadAsStringAsync().Result;
                    }
                }
                catch (Exception ex)
                {
                    Exception exception = new Exception(ex.Message);
                    throw exception;
                }
            }
            return objreturn;
        }
    }
}
