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
    public class SendgridApiProvider : IApiProvider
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
                SendGridApi objSendGridAPIContent = GetSendGridAPIObject(objMailMessage);

                //Create final Sendgrid request for sending email.
                HttpClient sendgrid = new HttpClient();
                sendgrid.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue(
                        "Bearer", sApiKey);
                string jsonRequest = JsonConvert.SerializeObject(objSendGridAPIContent);
                _ = sendgrid.PostAsync(sApiURL,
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
        private static SendGridApi GetSendGridAPIObject(MailMessage objMailMessage)
        {
            SendGridApi objSendGridAPI = new SendGridApi();

            //Prepare data for send grid class for sending email.
            To objTo = new To();
            string sToEmailList = string.Empty;
            try
            {
                if (objMailMessage.To.Count > 0)
                {
                    // Prepare final mail list with comma seprated.
                    foreach (MailAddress strTo in objMailMessage.To)
                    {
                        sToEmailList = $"{sToEmailList}{strTo};";
                    }

                    objTo.Email = sToEmailList.Substring(0, sToEmailList.LastIndexOf(";"));
                }

                Cc objCc = new Cc();
                string sCcEmailList = string.Empty;
                if (objMailMessage.CC.Count > 0)
                {
                    // Prepare final mail list with comma seprated.
                    foreach (MailAddress strCc in objMailMessage.CC)
                    {
                        sCcEmailList = $"{sCcEmailList}{strCc};";
                    }

                    objCc.Email = sCcEmailList.Substring(0, sCcEmailList.LastIndexOf(";"));
                }

                Bcc objBcc = new Bcc();
                string sBccEmailList = string.Empty;
                if (objMailMessage.Bcc.Count > 0)
                {
                    foreach (MailAddress strBcc in objMailMessage.Bcc)
                    {
                        sBccEmailList = $"{sBccEmailList}{strBcc};";
                    }
                    objBcc.Email = sBccEmailList.Substring(0, sBccEmailList.LastIndexOf(";"));
                }


                From objFrom = new From
                {
                    Email = Convert.ToString(objMailMessage.From),
                };

                Content objContent = new Content
                {
                    Type = "text/html",
                    Value = objMailMessage.Body,
                };

                List<Content> lstcontent = new List<Content>
                {
                    objContent,
                };

                //To Email list.
                List<To> lstto = new List<To>
                {
                    objTo,
                };

                //Cc Email list.
                List<Cc> lstcc = new List<Cc>();
                if (objCc.Email != null)
                    lstcc.Add(objCc);

                //Bcc Email list.
                List<Bcc> lstBcc = new List<Bcc>();
                if (objBcc.Email != null)
                    lstBcc.Add(objBcc);

                Personalization objPersonalization = new Personalization
                {
                    To = lstto,
                };

                if (lstcc.Count > 0)
                    objPersonalization.Cc = lstcc;
                objPersonalization.Subject = objMailMessage.Subject;

                List<Personalization> lstpersonalizations = new List<Personalization>
                {
                    objPersonalization,
                };

                //Attachement file, if any available for email functionality.
                List<EmailAttachment> lstattachement = AddAttachmentsForEmail(objMailMessage);

                //Create final class for Sendgrid request.         
                objSendGridAPI.From = objFrom;
                objSendGridAPI.Content = lstcontent;
                objSendGridAPI.Personalizations = lstpersonalizations;
                if (lstattachement.Count > 0)
                    objSendGridAPI.Attachments = lstattachement;

                return objSendGridAPI;
            }

            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("SendgridAPIProvider.GetSendGridAPIObject.Error"), p_objException);
            }
        }

        private static List<EmailAttachment> AddAttachmentsForEmail(MailMessage objMailMessage)
        {
            List<EmailAttachment> lstattachement = new List<EmailAttachment>();
            if (objMailMessage.Attachments.Count > 0)
            {
                for (int iIndex = 0; iIndex < objMailMessage.Attachments.Count; iIndex++)
                {
                    EmailAttachment objattachement = new EmailAttachment();
                    string sTempPath = ((System.IO.FileStream)objMailMessage.Attachments[iIndex].ContentStream).Name;
                    string sFilename = objMailMessage.Attachments[iIndex].Name;
                    string sFileType = sFilename.Substring(sFilename.LastIndexOf(".") + 1, sFilename.Length - sFilename.LastIndexOf(".") - 1);
                    objattachement.Content = Convert.ToBase64String(File.ReadAllBytes(sTempPath));
                    objattachement.Filename = objMailMessage.Attachments[iIndex].Name;
                    objattachement.Type = "application/" + sFileType;
                    objattachement.Disposition = "attachment";
                    lstattachement.Add(objattachement);
                }
            }

            return lstattachement;
        }
    }
}