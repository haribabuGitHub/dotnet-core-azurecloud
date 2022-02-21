using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mail;
using System.Net.Http;
using Newtonsoft.Json;
using System.IO;
using Claims.ExceptionTypes;

namespace Claims.Common
{
    public class SendgridAPIProvider : IAPIProvider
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
                SendGridAPI objSendGridAPIContent = new SendGridAPI();
                //Populate data.
                objSendGridAPIContent = GetSendGridAPIObject(objMailMessage);

                //Create final Sendgrid request for sending email.
                HttpClient sendgrid = new HttpClient();
                sendgrid.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue(
                        "Bearer", sApiKey);
                string jsonRequest = JsonConvert.SerializeObject(objSendGridAPIContent);
                var result = sendgrid.PostAsync(sApiURL,
                    new StringContent(jsonRequest, System.Text.Encoding.UTF8,
                    "application/json")).Result;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("SendgridAPIProvider.SendEmailWithAPIProvider.Error"), p_objException);
            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="objMailMessage"></param>
        /// <returns></returns>
        private SendGridAPI GetSendGridAPIObject(MailMessage objMailMessage)
        {
            SendGridAPI objSendGridAPI = new SendGridAPI();

            //Prepare data for send grid class for sending email.
            To objTo = new To();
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
                    objTo.email = sToEmailList.Substring(0, sToEmailList.LastIndexOf(";"));
                }

                Cc objCc = new Cc();
                string sCcEmailList = string.Empty;
                if (objMailMessage.CC.Count() > 0)
                {
                    // Prepare final mail list with comma seprated.
                    foreach (MailAddress strCc in objMailMessage.CC)
                    {
                        sCcEmailList = sCcEmailList + strCc + ";";
                    }
                    objCc.email = sCcEmailList.Substring(0, sCcEmailList.LastIndexOf(";"));
                }

                Bcc objBcc = new Bcc();
                string sBccEmailList = string.Empty;
                if (objMailMessage.Bcc.Count() > 0)
                {
                    // Prepare final mail list with comma seprated.
                    foreach (MailAddress strBcc in objMailMessage.Bcc)
                    {
                        sBccEmailList = sBccEmailList + strBcc + ";";
                    }
                    objBcc.email = sBccEmailList.Substring(0, sBccEmailList.LastIndexOf(";"));
                }


                From objFrom = new From();
                objFrom.email = Convert.ToString(objMailMessage.From);

                Content objContent = new Content();
                objContent.type = "text/html";
                objContent.value = objMailMessage.Body;

                List<Content> lstcontent = new List<Content>();
                lstcontent.Add(objContent);

                //To Email list.
                List<To> lstto = new List<To>();
                lstto.Add(objTo);

                //Cc Email list.
                List<Cc> lstcc = new List<Cc>();
                if (objCc.email != null)
                    lstcc.Add(objCc);

                //Bcc Email list.
                List<Bcc> lstBcc = new List<Bcc>();
                if (objBcc.email != null)
                    lstBcc.Add(objBcc);

                Personalization objPersonalization = new Personalization();
                objPersonalization.to = lstto;
                if (lstcc.Count > 0)
                    objPersonalization.cc = lstcc;
                objPersonalization.subject = objMailMessage.Subject;

                List<Personalization> lstpersonalizations = new List<Personalization>();
                lstpersonalizations.Add(objPersonalization);

                //Attachement file, if any available for email functionality.
                List<EmailAttachment> lstattachement = new List<EmailAttachment>();
                if (objMailMessage.Attachments.Count() > 0)
                {
                    for (int iIndex = 0; iIndex < objMailMessage.Attachments.Count(); iIndex++)
                    {
                        EmailAttachment objattachement = new EmailAttachment();
                        string sTempPath = ((System.IO.FileStream)objMailMessage.Attachments[iIndex].ContentStream).Name;
                        string sFilename = objMailMessage.Attachments[iIndex].Name;
                        string sFileType = sFilename.Substring(sFilename.LastIndexOf(".") + 1, sFilename.Length - sFilename.LastIndexOf(".") - 1);
                        objattachement.content = Convert.ToBase64String(File.ReadAllBytes(sTempPath));
                        objattachement.filename = objMailMessage.Attachments[iIndex].Name;
                        objattachement.type = "application/" + sFileType;
                        objattachement.disposition = "attachment";
                        lstattachement.Add(objattachement);
                    }
                }

                //Create final class for Sendgrid request.         
                objSendGridAPI.from = objFrom;
                objSendGridAPI.content = lstcontent;
                objSendGridAPI.personalizations = lstpersonalizations;
                if (lstattachement.Count() > 0)
                    objSendGridAPI.attachments = lstattachement;

                return objSendGridAPI;
            }

            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("SendgridAPIProvider.GetSendGridAPIObject.Error"), p_objException);
            }
        }
    }
}
