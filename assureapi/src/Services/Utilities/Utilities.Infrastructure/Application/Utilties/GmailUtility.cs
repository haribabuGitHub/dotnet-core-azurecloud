namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using Claims.Common;
    using Claims.Security.Encryption;
    using Google.Apis.Auth.OAuth2;
    using Google.Apis.Gmail.v1;
    using Google.Apis.Gmail.v1.Data;
    using Google.Apis.Services;
    using Google.Apis.Util.Store;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// A public class to read emails using google api
    /// </summary>
    public class GmailUtility
    {
        #region Private Variables
        /// <summary>
        /// Scope vaariable of gmail
        /// </summary>
        private static string[] Scopes = { GmailService.Scope.MailGoogleCom };
        /// <summary>
        /// Name of Application
        /// </summary>
        private static string ApplicationName = "rma";
        /// <summary>
        /// RMAutitlity Object
        /// </summary>
        private RMAUtility objrmaUtility = null;

        /// <summary>
        /// 
        /// </summary>
        private const string sGmailAuthFileName = "Google.Apis.Auth.OAuth2.Responses.TokenResponse-user";

        /// <summary>
        /// 
        /// </summary>
        private long lReadMessageCount = 0;

        /// <summary>
        /// 
        /// </summary>
        private long lValidMessageCount = 0;

        /// <summary>
        /// 
        /// </summary>
        private string sClaimLog = string.Empty;
        /// <summary>
        /// 
        /// </summary>
        private string sEvevntLog = string.Empty;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;
        #endregion

        #region Constructor
        /// <summary>
        /// A class constructor to initialize RMAUtility object
        /// </summary>
        /// <param name="objrmaUtility"></param>
        public GmailUtility(RMAUtility objrmaUtility, IConfiguration configJson)
        {
            this.objrmaUtility = objrmaUtility;
            configKeys = configJson;
        }
        #endregion

        #region Public Method
        /// <summary>
        /// A function can be used to read email from google api
        /// </summary>
        public bool ReadEmailAPI(string clientId)
        {
            UserCredential credential = null;
            IList<Message> messages = null;
            GmailService service = null;
            string DSNId = this.objrmaUtility.DSNId;
            bool bIsFilePreserved = false;
            bool bIsFileExistLocal = false;
            try
            {
                string credPath = string.Empty;
                try
                {
                    if (ConfigurationManager.AppSettings["BasePath"] != null)
                    {
                        credPath = Path.GetFullPath(ConfigurationManager.AppSettings["BasePath"].ToString());
                    }
                    else
                    {
                        throw new Exception("Base path not defined.");
                    }
                    credPath = credPath + @"\userdata\GmailSync\credentials\" + ("Client_" + RMCryptography.EncryptString(clientId) + "_" + DSNId);
                    if (!Directory.Exists(credPath))
                    {
                        Directory.CreateDirectory(credPath);
                    }
                    if (IsColudStorage())
                    {
                        bIsFileExistLocal = IsFileExist(credPath);
                        bIsFilePreserved = GetPreserveFileFromDB(Conversion.ConvertStrToInteger(clientId), DSNId, credPath, bIsFileExistLocal);
                    }
                    CommonFunctions.DebugModeLog(message: "Gmail authentication process has been started.", bIsDebugMode: objrmaUtility.IsDebugMode);
                    Task<UserCredential> userCredentialTask = Task.Run(() =>
                    GoogleWebAuthorizationBroker.AuthorizeAsync(
                        new ClientSecrets { ClientId = objrmaUtility.MailSetupInfo["clientId"], ClientSecret = objrmaUtility.MailSetupInfo["secret"] },
                        Scopes,
                        "user",
                        CancellationToken.None,
                        new FileDataStore(credPath, true)));
                    bool bResult = userCredentialTask.Wait(180000);
                    if (bResult)
                    {
                        CommonFunctions.DebugModeLog(message: "Gmail authorization has been completed successfully.", bIsDebugMode: objrmaUtility.IsDebugMode);
                        credential = userCredentialTask.Result;
                        if (IsColudStorage() && !bIsFilePreserved)
                        {
                            PreserveFileInDB(Conversion.ConvertStrToInteger(clientId), DSNId, credPath);
                        }
                    }
                    else
                    {
                        throw new Exception("Permission on Gmail account is required, please run the GmailSync.exe directly and login to gmail.");
                    }
                }
                catch (Exception ex)
                {
                    this.objrmaUtility.CallErrorHandler(ex);
                    return false;
                }
                service = new GmailService(new BaseClientService.Initializer()
                {
                    HttpClientInitializer = credential,
                    ApplicationName = ApplicationName,
                });
                UsersResource.LabelsResource.ListRequest request = service.Users.Labels.List("me");
                UsersResource.MessagesResource.ListRequest requestm = service.Users.Messages.List(objrmaUtility.MailSetupInfo["email"]);
                requestm.Q = "-has:drive is:unread";

                Console.WriteLine("Please wait, System started reading mails from gmail account and transferring them to rmA.");
                messages = requestm.Execute().Messages;

                if (messages != null && messages.Count > 0)
                {
                    foreach (var messageItem in messages)
                    {
                        UsersResource.MessagesResource.GetRequest m = service.Users.Messages.Get(objrmaUtility.MailSetupInfo["email"], messageItem.Id);
                        string sSubjectDetails = "";
                        Message me = m.Execute();
                        string sClaimDetails = "";
                        IList<MessagePartHeader> head = me.Payload.Headers;
                        var result = head.Where(s => s.Name == "Subject").Select(o => o.Value);
                        foreach (string value in result)
                        {
                            sSubjectDetails = value;
                        }
                        result = head.Where(s => s.Name == "From").Select(o => o.Value);
                        foreach (string value in result)
                        {
                            sClaimDetails = value.Split(" ".ToCharArray())[0];
                            sClaimDetails = sClaimDetails.Replace("\"", "");
                        }
                        IList<MessagePart> parts = me.Payload.Parts;
                        bool bCompleteUploadResult = false;
                        string sTempFilePath = "";
                        foreach (MessagePart part in parts)
                        {
                            FileStream fs = null;
                            byte[] fileByteArray = null;
                            string filename = "";
                            if (part.Parts != null)
                            {
                                foreach (MessagePart part1 in part.Parts)
                                {
                                    if (part1.MimeType == "text/html")
                                    {
                                        String sub = "";
                                        sub = sSubjectDetails;
                                        try
                                        {
                                            sub = RemoveSpecialCharacters(sub);
                                        }
                                        catch
                                        {
                                            sClaimDetails = "";
                                            sub = RemoveSpecialCharacters(sub);
                                        }
                                       
                                        fileByteArray = FromBase64ForUrlString(part1.Body.Data);
                                        sTempFilePath = GetSMPath() + sub + ".htm";
                                        File.WriteAllBytes(sTempFilePath, fileByteArray);
                                        fs = new FileStream(sTempFilePath, FileMode.Open);
                                        bool bUploadResult = objrmaUtility.UploadAttachment(sub, sub + ".htm", fs, fileByteArray, sClaimDetails,
                                                            sSubjectDetails, objrmaUtility.MailSetupInfo, ref sClaimLog, ref sEvevntLog);
                                        bCompleteUploadResult = bUploadResult;
                                        if (bUploadResult)
                                        {
                                            MarkMailUnread(service, messageItem);
                                        }
                                        fs.Dispose();
                                        DeleteTempFile(sTempFilePath);
                                    }
                                }
                            }
                            var body = Base64UrlDecode(part.Body.Data);
                            if (part.Filename != null && part.Filename.Length > 0)
                            {
                                filename = part.Filename;
                                string attId = part.Body.AttachmentId;
                                MessagePartBody attachPart = service.Users.Messages.Attachments.Get("me", messageItem.Id, attId).Execute();
                                String attachData = attachPart.Data.Replace('-', '+');
                                attachData = attachData.Replace('_', '/');
                                String sub = sSubjectDetails;
                                sub = RemoveSpecialCharacters(sub);
                                fileByteArray = Convert.FromBase64String(attachData);
                                sTempFilePath = GetSMPath() + part.Filename;
                                File.WriteAllBytes(sTempFilePath, fileByteArray);
                                fs = new FileStream(sTempFilePath, FileMode.Open);
                                bool bUploadResult = objrmaUtility.UploadAttachment(sub, filename, fs, fileByteArray, sClaimDetails, sSubjectDetails,
                                                    objrmaUtility.MailSetupInfo, ref sClaimLog, ref sEvevntLog);
                                bCompleteUploadResult = bUploadResult;
                                if (bUploadResult)
                                {
                                    MarkMailUnread(service, messageItem);
                                }
                                fs.Dispose();
                                DeleteTempFile(sTempFilePath);
                            }
                            else
                            {
                                if (part.MimeType == "text/html")
                                {
                                    String sub = sSubjectDetails;
                                    try
                                    {
                                        sub = RemoveSpecialCharacters(sub);
                                    }
                                    catch
                                    {
                                        sClaimDetails = "";
                                        sub = RemoveSpecialCharacters(sub);
                                    }
                                    fileByteArray = Encoding.ASCII.GetBytes(body);
                                    sTempFilePath = GetSMPath() + sub + ".htm";
                                    File.WriteAllBytes(sTempFilePath, fileByteArray);
                                    fs = new FileStream(sTempFilePath, FileMode.Open);
                                    bool bUploadResult = objrmaUtility.UploadAttachment(sub, sub + ".htm", fs, fileByteArray, sClaimDetails, sSubjectDetails,
                                                        objrmaUtility.MailSetupInfo, ref sClaimLog, ref sEvevntLog);
                                    bCompleteUploadResult = bUploadResult;
                                    if (bUploadResult)
                                    {
                                        MarkMailUnread(service, messageItem);
                                    }
                                    fs.Dispose();
                                    DeleteTempFile(sTempFilePath);
                                }
                            }

                        }
                        if (bCompleteUploadResult)
                        {
                            ++lValidMessageCount;
                        }
                    }
                }

                LogTaskDetails(messages);
                return true;
            }
            catch (Exception ex)
            {
                this.objrmaUtility.CallErrorHandler(ex);
                return false;
            }
        }
        #endregion

        #region Private Method
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sFilePath"></param>
        private void DeleteTempFile(string sFilePath)
        {
            try
            {
                if (File.Exists(sFilePath))
                {
                    File.Delete(sFilePath);
                }
            }
            catch { }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="messages"></param>
        private void LogTaskDetails(IList<Message> messages)
        {
            string sLogMessage = "\n\nTask Summary: \n";
            sLogMessage += "\tFound " + (messages != null ? messages.Count.ToString() : "0") + " unread email(s). \n";

            if (messages != null && messages.Count > 0)
            {
                sLogMessage += "\tNotes: (An email can contain multiple message parts where atleast 1 part will be a text messsage and other(s) will be attached file(s)  which can be more than one.) \n";
                sLogMessage += "\t" + lReadMessageCount + " mail message part(s) from " + lValidMessageCount.ToString() + " valid unread mail(s) has been read and transferred to rmA as attachment(s). Also, marked those email(s) as read in gmail account.\n";
            }
            if (lReadMessageCount > 0)
            {
                if (!string.IsNullOrEmpty(sClaimLog))
                {
                    sLogMessage += "\t" + sClaimLog.Split(',').Length.ToString() + " Attachment(s) transferred to claim(s) : " + string.Join(",", sClaimLog.Split(',').Distinct().ToArray()) + "\n";
                }
                if (!string.IsNullOrEmpty(sEvevntLog))
                {
                    sLogMessage += "\t" + sEvevntLog.Split(',').Length.ToString() + " Attachment(s) transferred to event(s) : " + string.Join(",", sEvevntLog.Split(',').Distinct().ToArray()) + "\n";
                }
            }
            sLogMessage += "\n";
            objrmaUtility.CallLogMessageHandler(sLogMessage);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="service"></param>
        /// <param name="messageItem"></param>
        private void MarkMailUnread(GmailService service, Message messageItem)
        {
            ++lReadMessageCount;
            ModifyThreadRequest mods = new ModifyThreadRequest();
            mods.RemoveLabelIds = new List<string>() { "UNREAD" };
            service.Users.Threads.Modify(mods, "me", messageItem.ThreadId).Execute();
        }

        /// <summary>
        /// function to decode string into base64 Decode
        /// </summary>
        /// <param name="input"></param>
        /// <returns>return decoded base64 string</returns>
        private static string Base64UrlDecode(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "<strong>Message body was not returned from Google</strong>";

            string InputStr = input.Replace("-", "+").Replace("_", "/");
            return System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(InputStr));
        }

        /// <summary>
        /// function to convert Base64 string to string
        /// </summary>
        /// <param name="base64ForUrlInput">Base64 string</param>
        /// <returns></returns>
        private static byte[] FromBase64ForUrlString(string base64ForUrlInput)
        {
            int padChars = (base64ForUrlInput.Length % 4) == 0 ? 0 : (4 - (base64ForUrlInput.Length % 4));
            StringBuilder result = new StringBuilder(base64ForUrlInput, base64ForUrlInput.Length + padChars);
            result.Append(String.Empty.PadRight(padChars, '='));
            result.Replace('-', '+');
            result.Replace('_', '/');
            return Convert.FromBase64String(result.ToString());
        }

        /// <summary>
        /// Used to remove special characters from string
        /// </summary>
        /// <param name="str"></param>
        /// <returns>return string without special characters</returns>
        private static string RemoveSpecialCharacters(string str)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in str)
            {
                if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == '.' || c == '_')
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetSMPath()
        {
            string sSMPath = "";
            try
            {
                if (ConfigurationManager.AppSettings["SMPath"] != null)
                {
                    sSMPath = ConfigurationManager.AppSettings["SMPath"].ToString();
                    sSMPath += @"\GmailSync";
                    if (!Directory.Exists(sSMPath))
                    {
                        Directory.CreateDirectory(sSMPath);
                    }
                }
            }
            catch
            {

            }
            if (!string.IsNullOrEmpty(sSMPath))
            {
                sSMPath += @"\";
            }
            return sSMPath;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private bool IsColudStorage()
        {
            bool bIsCloudDeployed = false;
            try
            {
                if (ConfigurationManager.AppSettings["CloudDeployed"] != null)
                {
                    if (ConfigurationManager.AppSettings["CloudDeployed"].ToLower() == "true")
                    {
                        bIsCloudDeployed = true;
                    }
                }
            }
            catch
            {
                throw;
            }
            return bIsCloudDeployed;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private bool IsFileExist(string sCredPath)
        {
            bool bIsFileExist = false;
            if (File.Exists(sCredPath + @"\" + sGmailAuthFileName))
            {
                bIsFileExist = true;
            }
            return bIsFileExist;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="DSNId"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        private bool PreserveFileInDB(int clientId, string DSNId, string filePath)
        {
            bool bResult = false;
            try
            {
                string sConnStr = this.objrmaUtility.GetConnectionString();
                string sFileName = ("Client_" + RMCryptography.EncryptString(clientId.ToString()) + "_" + DSNId);
                if (File.Exists(filePath + @"\" + sGmailAuthFileName))
                {
                    CommonFunctions.InsertTempFileIntoDB(configKeys, sFileName, sConnStr, clientId,
                        CommonFunctions.StorageType.Permanent, "", CommonFunctions.FileType.None, 0, File.ReadAllBytes(filePath + @"\" + sGmailAuthFileName));
                    bResult = true;
                }
            }
            catch
            {
                throw;
            }
            return bResult;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="iClientId"></param>
        /// <param name="sDSNId"></param>
        /// <param name="sFilePath"></param>
        /// <param name="bFileExistLocal"></param>
        /// <returns></returns>
        private bool GetPreserveFileFromDB(int iClientId, string sDSNId, string sFilePath, bool bFileExistLocal)
        {
            bool bResult = false;
            try
            {
                string sConnStr = this.objrmaUtility.GetConnectionString();
                string sFileName = ("Client_" + RMCryptography.EncryptString(iClientId.ToString()) + "_" + sDSNId);
                MemoryStream fileMemoryStream = CommonFunctions.RetreiveTempFileFromDB(configKeys, sFileName, "", sConnStr, iClientId,
                    CommonFunctions.StorageType.Permanent, "");
                if (fileMemoryStream != null && !bFileExistLocal)
                {
                    FileStream file = new FileStream((sFilePath + @"\" + sGmailAuthFileName), FileMode.Create, FileAccess.Write);
                    fileMemoryStream.WriteTo(file);
                    file.Close();
                    fileMemoryStream.Close();
                    bResult = true;
                }
                else if (fileMemoryStream != null)
                {
                    bResult = true;
                }
            }
            catch
            {
                throw;
            }
            return bResult;
        }
        #endregion
    }
}
