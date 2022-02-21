using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mail;
using System.Net.Http;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Dynamic;
using Microsoft.CSharp.RuntimeBinder;
using System.IO;
using Claims.ExceptionTypes;

namespace Claims.Common
{
    public class MailgunAPIProvider : IAPIProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="objMailMessage"></param>
        /// <param name="sApiURL"></param>
        /// <param name="sApiDomain"></param>
        /// <param name="sApiKey"></param>
        public void SendEmailWithAPIProvider(MailMessage objMailMessage, string sApiURL, string sApiDomain, string sApiKey)
        {
            try
            {
                dynamic objExpandoMailgunAPI = new ExpandoObject();
                //Populate Expando Object for Mailgun.
                objExpandoMailgunAPI = GetMailgunAPIObject(objMailMessage);
                var dictionaryEmail = JsonConvert.DeserializeObject<Dictionary<string, string>>(JsonConvert.SerializeObject(objExpandoMailgunAPI));

                HttpClient MailgunClient = new HttpClient();
                MailgunClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(UTF8Encoding.UTF8.GetBytes("api" + ":" + sApiKey)));

                // Create multipart with content as well as with attachement.
                var Finalcontent = new MultipartFormDataContent();
                // Create Multipart - content for email - 
                foreach (var keyValuePair in dictionaryEmail)
                {
                    Finalcontent.Add(new StringContent(keyValuePair.Value), keyValuePair.Key);
                }
                // Create Multipart - content for attachement -  
                if (objMailMessage.Attachments.Count() > 0)
                {
                    for (int iIndex = 0; iIndex < objMailMessage.Attachments.Count(); iIndex++)
                    {
                        string sTempPath = ((System.IO.FileStream)objMailMessage.Attachments[iIndex].ContentStream).Name;
                        string sFilename = objMailMessage.Attachments[iIndex].Name;
                        ByteArrayContent AttachmentContent = new ByteArrayContent(File.ReadAllBytes(sTempPath));
                        AttachmentContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                        {
                            Name = "attachment",
                            FileName = sFilename,
                        };
                        Finalcontent.Add(AttachmentContent);
                    }
                }
                //Process the request.
                var result = MailgunClient.PostAsync(sApiURL + sApiDomain + "/messages", Finalcontent).Result;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("MailgunAPIProvider.SendEmailWithAPIProvider.Error"), p_objException);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="objMailMessage"></param>
        /// <returns></returns>
        private dynamic GetMailgunAPIObject(MailMessage objMailMessage)
        {
            MailgunAPI objMailgunAPI = new MailgunAPI();

            string sToEmailList = string.Empty;
            try
            {
                if (objMailMessage.To.Count() > 0)
                {
                    // Prepare final mail list with comma seprated.
                    foreach (MailAddress strTo in objMailMessage.To)
                    {
                        sToEmailList = sToEmailList + strTo + ";";
                    }
                    sToEmailList = sToEmailList.Substring(0, sToEmailList.LastIndexOf(";"));
                }

                string sCcEmailList = string.Empty;
                if (objMailMessage.CC.Count() > 0)
                {
                    // Prepare final mail list with comma seprated.
                    foreach (MailAddress strCc in objMailMessage.CC)
                    {
                        sCcEmailList = sCcEmailList + strCc + ";";
                    }
                    sCcEmailList = sCcEmailList.Substring(0, sCcEmailList.LastIndexOf(";"));
                }

                string sBccEmailList = string.Empty;
                if (objMailMessage.Bcc.Count() > 0)
                {
                    // Prepare final mail list with comma seprated.
                    foreach (MailAddress strBcc in objMailMessage.Bcc)
                    {
                        sBccEmailList = sBccEmailList + strBcc + ";";
                    }
                    sBccEmailList = sBccEmailList.Substring(0, sBccEmailList.LastIndexOf(";"));
                }

                objMailgunAPI.to = sToEmailList;
                if (!string.IsNullOrEmpty(sCcEmailList))
                    objMailgunAPI.cc = sCcEmailList;
                if (!string.IsNullOrEmpty(sBccEmailList))
                    objMailgunAPI.bcc = sBccEmailList;
                objMailgunAPI.from = Convert.ToString(objMailMessage.From);
                objMailgunAPI.subject = objMailMessage.Subject;
                objMailgunAPI.html = objMailMessage.Body;

                // return objMailgunEmail;

                return ReClasser.ConvertToObjectWithoutPropertiesWithNullValues(objMailgunAPI);
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("MailgunAPIProvider.GetMailgunAPIObject.Error"), p_objException);
            }
        }

    }
    public static class ReClasser
    {
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="objectToTransform"></param>
        /// <returns></returns>
        public static dynamic ConvertToObjectWithoutPropertiesWithNullValues<T>(this T objectToTransform)
        {
            var t = objectToTransform.GetType();
            var returndynamicClass = new ExpandoObject() as IDictionary<string, object>;
            foreach (var pr in t.GetProperties())
            {
                var val = pr.GetValue(objectToTransform);
                if (val is string && string.IsNullOrWhiteSpace(val.ToString()))
                {
                }
                else if (val == null)
                {
                }
                else
                {
                    returndynamicClass.Add(pr.Name, val);
                }
            }
            return returndynamicClass;
        }
    }
}
