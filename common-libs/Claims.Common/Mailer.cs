namespace Claims.Common
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Net;
    using System.Net.Mail;
    using Claims.ExceptionTypes;
    using Claims.Models;

    /// <summary>
    /// Performs all e-mail operations using the System.Net.Mail library
    /// </summary>
    public class Mailer : IDisposable
    {
        #region Member Variables

        /// <summary>
        /// Comprises the Mail Message for the e-mail message
        /// </summary>
        private MailMessage m_objMailMessage;
        #endregion

        #region Properties
        /// <summary>
        /// To address
        /// </summary>
        public string To { get; set; }
        /// <summary>
        /// CC address
        /// </summary>
        public string Cc { get; set; }
        /// <summary>
        /// BCC address
        /// </summary>
        public string Bcc { get; set; }
        /// <summary>
        /// From address
        /// </summary>
        public string From { get; set; }

        /// <summary>
        /// Subject of the mail
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Body of the mail
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// ClientId 
        /// </summary>
        public int ClientId { get; set; }

        /// <summary>
        /// Set true to display Body as an HTML page.
        /// </summary>
        public bool IsBodyHtml
        {
            get;
            set;
        }

        /// <summary>
        /// Gets and sets the Smtp Server
        /// used for sending e-mail messages
        /// </summary>
        public string SmtpServer { get; set; }
        //mbegum6 for RMA-58088 start
        /// <summary>
        /// Gets and sets the Smtp User name
        /// used for sending e-mail messages
        /// </summary>
        public string SmtpUserName { get; set; }
        /// <summary>
        /// Gets and sets the Smtp password
        /// used for sending e-mail messages
        /// </summary>
        public string SmtpPassword { get; set; }
        //mbegum6 for RMA-58088 end

        //rsushilaggar Added Alternate domain & replyto domain field in the settings screen MITS 28280 
        public string SenderAlternateDomain { get; set; }
        public string SenderReplytoDomain { get; set; }

        //mbegum6 for RMA-60288 - start
        /// <summary>
        /// Gets or sets the EmailProviderProtocol.
        /// </summary>
        /// <value>
        /// The  EmailProviderProtocol.
        /// </value>
        public string EmailProviderProtocol { get; set; }

        /// <summary>
        /// Gets or sets the APIProvider.
        /// </summary>
        /// <value>
        /// The  APIProvider.
        /// </value>
        public string APIProvider { get; set; }

        /// <summary>
        /// Gets or sets the APIProviderURL.
        /// </summary>
        /// <value>
        /// The  APIProviderURL.
        /// </value>
        public string APIProviderURL { get; set; }

        /// <summary>
        /// Gets or sets the APIProviderkey.
        /// </summary>
        /// <value>
        /// The  APIProviderkey.
        /// </value>
        public string APIProviderkey { get; set; }

        /// <summary>
        /// Gets or sets the APIProviderDomain.
        /// </summary>
        /// <value>
        /// The  APIProviderDomain.
        /// </value>
        public string APIProviderDomain { get; set; }

        /// <summary>
        /// Gets or sets the AdminEmailAddress.
        /// </summary>
        /// <value>
        /// The  AdminEmailAddress.
        /// </value>
        public string AdminEmailAddress { get; set; }


        #endregion
        public enum EmailProviderProtocolTypes
        {
            SMTP = 1,
            API = 2
        }

        //mbegum6 for RMA-60288 - end
        #region Constructor

        //mbahl3
        /// <summary>
        /// Constructor for scripting class
        /// </summary>
        public Mailer(ConnectionStrings connectionStrings)
        {
            if (CommonFunctions.CheckCallingStack("Riskmaster.Scripting"))
            {
                this.From = string.Empty;
                this.To = string.Empty;
                this.Cc = string.Empty;
                this.Bcc = string.Empty;
                this.Subject = string.Empty;
                this.Body = string.Empty;
                this.IsBodyHtml = false;
                this.ClientId = 0;
                m_objMailMessage = new MailMessage();
                DataTable dtSettings = RMConfigurationSettings.GetSMTPServerSettings(this.ClientId, connectionStrings);
                if (dtSettings.Rows.Count > 0)
                {
                    this.SmtpServer = dtSettings.Rows[0]["SMTP_SERVER"].ToString();
                    this.SenderAlternateDomain = dtSettings.Rows[0]["ALTERNATE_DOMAIN"].ToString();
                    this.SenderReplytoDomain = dtSettings.Rows[0]["REPLYTO_DOMAIN"].ToString();
                }
            }
            else
                throw new RMAppException("Mailer" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
        }

        /// <summary>
        /// Default constructor
        /// which initializes all default values
        /// </summary>
        public Mailer(int p_iClientId, ConnectionStrings connectionStrings)
        {
            this.From = string.Empty;
            this.To = string.Empty;
            this.Cc = string.Empty;
            this.Bcc = string.Empty;
            this.Subject = string.Empty;
            this.Body = string.Empty;
            this.IsBodyHtml = false;
            this.ClientId = p_iClientId;
            m_objMailMessage = new MailMessage();
            DataTable dtSettings = RMConfigurationSettings.GetSMTPServerSettings(p_iClientId, connectionStrings);
            if (dtSettings.Rows.Count > 0)
            {
                this.SmtpServer = dtSettings.Rows[0]["SMTP_SERVER"].ToString();
                this.SenderAlternateDomain = dtSettings.Rows[0]["ALTERNATE_DOMAIN"].ToString();
                this.SenderReplytoDomain = dtSettings.Rows[0]["REPLYTO_DOMAIN"].ToString();
                this.SmtpUserName = dtSettings.Rows[0]["SMTP_USER_NAME"].ToString();
                this.SmtpPassword = dtSettings.Rows[0]["SMTP_PASSWORD"].ToString();
                this.EmailProviderProtocol = dtSettings.Rows[0]["EMAIL_PROVIDER_PROTOCOL"].ToString();
                this.APIProvider = dtSettings.Rows[0]["API_PROVIDER"].ToString();
                this.APIProviderURL = dtSettings.Rows[0]["API_PROVIDER_URL"].ToString();
                this.APIProviderkey = dtSettings.Rows[0]["API_PROVIDER_KEY"].ToString();
                this.APIProviderDomain = dtSettings.Rows[0]["API_PROVIDER_DOMAIN"].ToString();
                this.AdminEmailAddress = dtSettings.Rows[0]["ADMIN_EMAIL_ADDRESS"].ToString();
            }
        }

        #endregion

        #region Send mail
        /// <summary>
        /// Send an e-mail
        /// </summary>
        public void SendMail()
        {
            const string RECIPIENT_DELIMITER = ",";
            List<string> sTolist = GetRecipients(this.To, RECIPIENT_DELIMITER);
            List<string> sCclist = GetRecipients(this.Cc, RECIPIENT_DELIMITER);
            List<string> sBcclist = GetRecipients(this.Bcc, RECIPIENT_DELIMITER);
            try
            {
                sTolist.ForEach(strTo =>
                {
                    m_objMailMessage.To.Add(new MailAddress(strTo));
                });

                sCclist.ForEach(strCC =>
                {
                    m_objMailMessage.CC.Add(new MailAddress(strCC));
                });

                sBcclist.ForEach(strBCC =>
                {
                    m_objMailMessage.Bcc.Add(new MailAddress(strBCC));
                });

                m_objMailMessage.Subject = this.Subject;
                m_objMailMessage.Body = this.Body;
                m_objMailMessage.IsBodyHtml = this.IsBodyHtml;

                //rsushilaggar Added Alternate domain & replyto domain field in the settings screen MITS 28280 
                if (!string.IsNullOrEmpty(this.SenderAlternateDomain))
                {
                    string sFromAddress = this.From;
                    sFromAddress = sFromAddress.Substring(0, sFromAddress.IndexOf('@') + 1);
                    sFromAddress += this.SenderAlternateDomain;
                    m_objMailMessage.From = new MailAddress(sFromAddress);
                }
                else
                {
                    m_objMailMessage.From = new MailAddress(this.From);
                }

                if (!string.IsNullOrEmpty(this.SenderReplytoDomain))
                {
                    string sFromAddress = this.From;
                    sFromAddress = sFromAddress.Substring(0, sFromAddress.IndexOf('@') + 1);
                    sFromAddress += this.SenderReplytoDomain;
                    m_objMailMessage.ReplyToList.Add(new MailAddress(sFromAddress));
                }
                if (this.EmailProviderProtocol == ((EmailProviderProtocolTypes.API).ToString()).ToLower())
                {
                    IApiProvider objAPIProvider = null;
                    objAPIProvider = ApiProviderFactory.CreateAPIProviderFactory(ApiProviderCommonFunctions.APIProviderType(this.APIProvider));
                    objAPIProvider.SendEmailWithAPIProvider(m_objMailMessage, this.APIProviderURL, this.APIProviderDomain, this.APIProviderkey);
                }
                else
                {
                    if ((!string.IsNullOrEmpty(this.SmtpUserName)) && (!string.IsNullOrEmpty(this.SmtpPassword)))
                    {
                        SmtpClient client = null;
                        if (this.SmtpServer.Split(':').Length > 1)
                        {
                            client = new SmtpClient(this.SmtpServer.Split(':')[0], int.Parse(this.SmtpServer.Split(':')[1]))
                            {
                                EnableSsl = false,
                            };
                        }
                        else
                        {
                            client = new SmtpClient(this.SmtpServer);
                        }
                        client.Credentials = new NetworkCredential(this.SmtpUserName, this.SmtpPassword);
                        client.Send(m_objMailMessage);
                        client.Dispose();
                    }
                    else
                    {
                        SmtpClient client = new SmtpClient(this.SmtpServer);
                        client.Send(m_objMailMessage);
                        client.Dispose();
                    }
                }
            }
            catch (SmtpException p_objException)
            {
                throw new SmtpException(Globalization.GetString("Mailer.SMTPServer.Error", this.ClientId), p_objException);//Changed by Amitosh for mits 24446 (03/29/2011)
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("Mailer.SendMail.Error", this.ClientId), p_objException);
            }
            finally
            {
                m_objMailMessage?.Dispose();
            }
        }

        /// <summary>
        /// Scripting assembly overload for SendMail
        /// </summary>     
        public static void SendMail(MailMessage mailMsg, ConnectionStrings connectionStrings)
        {
            if (CommonFunctions.CheckCallingStack("Riskmaster.Scripting"))
            {
                SendMail(mailMsg, 0, connectionStrings);
            }
            else
            {
                throw new RMAppException("SendMail" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
            }
        }


        /// <summary>
        /// Sends an e-mail with the specified MailMessage
        /// </summary>
        /// <param name="mailMsg"></param>
        /// <param name="iClientId"></param>
        public static void SendMail(MailMessage mailMsg, int p_iClientId, ConnectionStrings connectionStrings)
        {
            try
            {
                string sSmtpUserName = string.Empty;
                string sSmtpPassword = string.Empty;
                string sSmtpServer = string.Empty;
                string emailProviderProtocol = string.Empty;
                string apiProvider = string.Empty;
                string sAPIProviderURL = string.Empty;
                string sAPIProviderkey = string.Empty;
                string sAPIProviderDomain = string.Empty;
                DataTable dtSMTPSettings = RMConfigurationSettings.GetSMTPServerSettings(p_iClientId, connectionStrings);
                if (dtSMTPSettings.Rows.Count > 0)
                {
                    sSmtpServer = dtSMTPSettings.Rows[0]["SMTP_SERVER"].ToString();
                    sSmtpUserName = dtSMTPSettings.Rows[0]["SMTP_USER_NAME"].ToString();
                    sSmtpPassword = dtSMTPSettings.Rows[0]["SMTP_PASSWORD"].ToString();
                    emailProviderProtocol = dtSMTPSettings.Rows[0]["EMAIL_PROVIDER_PROTOCOL"].ToString();
                    apiProvider = dtSMTPSettings.Rows[0]["API_PROVIDER"].ToString();
                    sAPIProviderURL = dtSMTPSettings.Rows[0]["API_PROVIDER_URL"].ToString();
                    sAPIProviderkey = dtSMTPSettings.Rows[0]["API_PROVIDER_KEY"].ToString();
                    sAPIProviderDomain = dtSMTPSettings.Rows[0]["API_PROVIDER_DOMAIN"].ToString();
                }
                if (emailProviderProtocol == ((EmailProviderProtocolTypes.API).ToString()).ToLower())
                {
                    IApiProvider objAPIProvider = null;
                    objAPIProvider = ApiProviderFactory.CreateAPIProviderFactory(ApiProviderCommonFunctions.APIProviderType(apiProvider));
                    objAPIProvider.SendEmailWithAPIProvider(mailMsg, sAPIProviderURL, sAPIProviderDomain, sAPIProviderkey);
                }
                else
                {
                    if ((!string.IsNullOrEmpty(sSmtpUserName)) && (!string.IsNullOrEmpty(sSmtpPassword)))
                    {
                        SmtpClient client = new SmtpClient(sSmtpServer)
                        {
                            Credentials = new NetworkCredential(sSmtpUserName, sSmtpPassword),
                        };
                        client.Send(mailMsg);
                        client.Dispose();
                    }
                    else
                    {
                        SmtpClient client = new SmtpClient(RMConfigurationSettings.GetSMTPServer(p_iClientId, connectionStrings));
                        client.Send(mailMsg);
                        client.Dispose();
                    }
                }
            }//try
            catch (SmtpException p_objException)
            {
                throw new RMAppException(Globalization.GetString("Mailer.SendMail.Error", p_iClientId), p_objException);
            } // catch
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("Mailer.SendMail.Error", p_iClientId), p_objException);
            }
        }//method: SendMail

        /// <summary>
        /// Get a list of all the specified recipients
        /// </summary>
        /// <param name="strRecipients">string specifying all available recipients for a mail message</param>
        /// <param name="strDelimiter">string specifying a separation delimiter</param>
        /// <returns>generic string list which contains all available recipients</returns>
        private static List<string> GetRecipients(string strRecipients, string strDelimiter)
        {
            string[] arrRecipients = strRecipients.Split((strDelimiter).ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            List<string> arrParsedRecipients = new List<string>();

            foreach (string strRecipient in arrRecipients)
            {
                if (!string.IsNullOrEmpty(strRecipient))
                {
                    arrParsedRecipients.Add(strRecipient);
                } // if

            } // foreach

            return arrParsedRecipients;
        }
        #endregion

        #region Add Attachment

        /// Name			: AddAttachment
        /// Author			: Aditya Babbar
        /// Date Created	: 22-Dec-2004
        /// ************************************************************
        /// Amendment History
        /// ************************************************************
        /// Date Amended	*   Amendment       *           Author
        ///	2007.07.06		*	System.Net.Mail			*   Tom Regan
        ///					*				    *	
        /// ************************************************************		
        /// <summary>
        /// Adds an attachment to the mail message.
        /// </summary>
        /// <param name="p_sAttachmentFile">
        ///		Fully Qualified Attachment Filename
        /// </param>
        public void AddAttachment(string p_sAttachmentFile)
        {
            try
            {
                if (p_sAttachmentFile.Length > 0)
                {
                    Attachment objMailAttachment = new Attachment(p_sAttachmentFile);
                    m_objMailMessage.Attachments.Add(objMailAttachment);
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("Mailer.AddAttachment.Error", this.ClientId), p_objException);
            }
        }
        //JIRA 34767 start
        public void AddAttachment(string p_sAttachmentFile, System.IO.MemoryStream objFileStream)
        {
            try
            {
                if (p_sAttachmentFile.Length > 0)
                {
                    Attachment objMailAttachment = new Attachment(objFileStream, p_sAttachmentFile);
                    m_objMailMessage.Attachments.Add(objMailAttachment);
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("Mailer.AddAttachment.Error", this.ClientId), p_objException);
            }
        }
        #endregion

        #region IDisposable Members

        /// Name			: Dispose
        /// Author			: Aditya Babbar
        /// Date Created	: 22-Dec-2004
        /// ************************************************************
        /// Amendment History
        /// ************************************************************
        /// Date Amended	*   Amendment   *    Author
        ///					*				*
        ///					*				*	
        /// ************************************************************		
        /// <summary>
        /// Release all the resources.
        /// </summary>
        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool isDispose)
        {
            if (isDispose)
            {
                m_objMailMessage = null;
            }
        }
        #endregion
    }
}
