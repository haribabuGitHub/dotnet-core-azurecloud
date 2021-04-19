namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;

    /// <summary>
    /// A class can be used to manage user session and access other RMA api route
    /// </summary>
    public class RMAUtility
    {
        #region event handler
        /// <summary>
        /// A delegate to handle Exception
        /// </summary>
        /// <param name="exception">Exception class object</param>
        /// <param name="objRMAUtility">RMA utility class object</param>
        public delegate void ErrorHandler(Exception exception, RMAUtility objRMAUtility = null);

        /// <summary>
        /// A event To Log Error
        /// </summary>
        public event ErrorHandler ErrorHandlerEvent;

        /// <summary>
        /// A delegate to handle log messages
        /// </summary>
        /// <param name="Message">Exception class object</param>
        /// <param name="objRMAUtility">RMA utility class object</param>
        public delegate void LogHandler(string Message, RMAUtility objRMAUtility = null);

        /// <summary>
        /// A event To Log Message
        /// </summary>
        public event LogHandler LogHandlerEvent;


        #endregion

        #region public properties
        /// <summary>
        /// Mail Sync type
        /// </summary>
        private enum MailSyncType { extentions = 0, mailforwording = 1, both = 2 };

        /// <summary>
        /// A property to get or set  mail setting information
        /// </summary>
        public Dictionary<string, string> MailSetupInfo;

        /// <summary>
        /// A property to get or set client id
        /// </summary>
        public int ClientId { get; set; }

        /// <summary>
        /// A property to get or set DSN name
        /// </summary>
        public string DSN { get; set; }

        /// <summary>
        /// A property to get or set DSN id
        /// </summary>
        public string DSNId { get; set; }

        /// <summary>
        /// A property to get or set user name
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// get or set password
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        ///A property to get or set unique name for generating token
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// A property to get or set session id
        /// </summary>
        public string SessionId { get; set; }

        /// <summary>
        /// Enable if user provide debug mode
        /// </summary>
        public bool IsDebugMode { get; set; }

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        #endregion

        public RMAUtility(IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }

        #region Public method

        /// <summary>
        /// Upload attachement information
        /// </summary>
        /// <param name="subject">Subject of mail</param>
        /// <param name="filename">File name</param>
        /// <param name="fs">File Stream of attachment file</param>
        /// <param name="fileContent">Mail content stream</param>
        /// <param name="claim">Claim</param>
        /// <param name="subjectDetails">Subject details of mail</param>
        /// <param name="mailSetupInfo">Mail Setups</param>
        /// <param name="claimDetails">Uploaded Claim Details</param>
        /// <param name="eventDetails">Uploaded Event Details</param>
        /// <param name="validMessageCount">Valid Message Count</param>
        /// <returns></returns>
        public bool UploadAttachment(string subject, string filename, FileStream fs, byte[] fileContent, string claim, string subjectDetails,
            Dictionary<string, string> mailSetupInfo, ref string claimDetails, ref string eventDetails)
        {
            bool bIsUploadCompleted = false;
            HttpResponseMessage oFailureResult = null;
            Dictionary<string, string> document = new Dictionary<string, string>();
            try
            {
                string sRMXUserName = this.UserName;
                string sDSNName = this.DSN;
                long lFileSize = fileContent.Length;

                document.Add("classId", null);
                document.Add("ClassDesc", null);
                document.Add("TypeId", null);
                document.Add("TypeDesc", null);
                document.Add("CategoryId", null);
                document.Add("CategoryDesc", null);
                document.Add("NoteId", null);
                document.Add("Notes", string.Empty);
                document.Add("Keywords", string.Empty);
                document.Add("Title", subject);
                document.Add("Subject", subject);
                string sFileIdentifier = (filename + "$^$" + lFileSize.ToString() + Conversion.ToDbDateTime(DateTime.Now));
                bool verifyMailResult = VerifyMail(claim, subjectDetails, ref document, mailSetupInfo);
                if (verifyMailResult == false)
                {
                    return verifyMailResult;
                }
                document.Add("DocumentAttachmentlst", filename);
                document.Add("DocumentIdentifierList", sFileIdentifier);
                document.Add("FileSizelst", lFileSize.ToString());
                double dSizeInMB = (lFileSize / 1024f) / 1024f;
                HttpResponseMessage result = null;

                if (dSizeInMB >= 10.00)
                {
                    result = SplitAndUploadFile(fileContent, sFileIdentifier, filename);
                }
                else
                {
                    CommonFunctions.DebugModeLog(message: "\t Transferring " + filename + " to rmA.", inSameLine: true, bIsDebugMode: this.IsDebugMode);
                    //CommonFunctions.RunConsoleLoader("Uploading....");
                    Task<HttpResponseMessage> uploadTask = Task.Run(() =>
                        HttpClientUtility.SendHttpMultipartContentRequest(GetBasePath(), "RiskmasterAPI/upload", sFileIdentifier, this.SessionId, this.ClientId.ToString(),
                        this.DSN, fileContent, filename, lFileSize, this.UserName)
                    );
                    uploadTask.Wait();
                    result = uploadTask.Result;
                }

                if (result.IsSuccessStatusCode)
                {
                    string sFileName = JsonConvert.DeserializeObject<string>(result.Content.ReadAsStringAsync().Result);
                    string inputJson = JsonConvert.SerializeObject(document);
                    HttpResponseMessage httpResponseMessage = HttpClientUtility.SendHttpRequest(GetBasePath(), "RiskmasterAPI/attachments", "application/json", new HttpMethod("POST"), this.SessionId, this.ClientId.ToString(), inputJson).Result;
                    if (httpResponseMessage.IsSuccessStatusCode)
                    {
                        bIsUploadCompleted = true;
                        Dictionary<string, string> uploadResult = JsonConvert.DeserializeObject<Dictionary<string, string>>(httpResponseMessage.Content.ReadAsStringAsync().Result);
                        if (uploadResult != null)
                        {
                            if (uploadResult.ContainsKey("type"))
                            {
                                string sMessage = uploadResult["type"];
                                if (sMessage == "2")
                                {
                                    bIsUploadCompleted = false;
                                    HttpStatusCode code = HttpStatusCode.BadRequest;
                                    var content = new { Message = sMessage };
                                    oFailureResult = new HttpResponseMessage(code)
                                    {
                                        ReasonPhrase = sMessage,
                                        RequestMessage = new HttpRequestMessage(HttpMethod.Post, (GetBasePath() + "/RiskmasterAPI/attachments")),
                                        //todo
                                        //Content = new ObjectContent(content.GetType(), content, new JsonMediaTypeFormatter())
                                    };
                                }
                            }
                        }
                        if (bIsUploadCompleted)
                        {
                        string sdocumentType = string.Empty;
                        string sdocumentTypeInfo = string.Empty;
                        if (document.TryGetValue("AttachTable", out sdocumentType))
                        {
                            document.TryGetValue("AttachDocInfo", out sdocumentTypeInfo);
                            if (sdocumentType.ToLower() == "claim")
                            {
                                claimDetails += ((string.IsNullOrEmpty(claimDetails) ? "" : ",") + sdocumentTypeInfo);
                            }
                            else if (sdocumentType.ToLower() == "event")
                            {
                                eventDetails += ((string.IsNullOrEmpty(eventDetails) ? "" : ",") + sdocumentTypeInfo);
                            }
                        }
                        oFailureResult = httpResponseMessage;
                    }
                }
                else
                {
                    oFailureResult = result;
                    }
                }
            }
            catch (Exception ex)
            {
                CallErrorHandler(ex);
            }
            finally
            {
                if (bIsUploadCompleted)
                {
                    CommonFunctions.DebugModeLog("\t STATUS : Successfully Completed.", false, ConsoleColor.Green, bIsDebugMode: this.IsDebugMode);
                }
                else
                {
                    if (oFailureResult != null)
                    {
                        CommonFunctions.DebugModeLog("\t STATUS : Failed.", false, ConsoleColor.Red, bIsDebugMode: this.IsDebugMode);
                        string Message = oFailureResult.Content.ReadAsStringAsync().Result;
                        CommonFunctions.DebugModeLog("\n\t ( Failure Reason : " + Message + ") \n", false, ConsoleColor.DarkRed, bIsDebugMode: this.IsDebugMode);
                    }
                }
            }
            return bIsUploadCompleted;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="claim"></param>
        /// <param name="subjectDetails"></param>
        /// <param name="document"></param>
        /// <param name="mailSetupInfo"></param>
        /// <returns></returns>
        public bool VerifyMail(string claim, string subjectDetails, ref Dictionary<string, string> document, Dictionary<string, string> mailSetupInfo)
        {
            bool returnResult = true;
            string type = "";
            bool extensionsSyncType = mailSetupInfo.ContainsKey("extensions") && mailSetupInfo["extensions"] != null && mailSetupInfo["extensions"].ToLower() == "true";
            bool mailForwardingSyncType = mailSetupInfo.ContainsKey("mailforwarding") && mailSetupInfo["mailforwarding"] != null && mailSetupInfo["mailforwarding"].ToLower() == "true";
            string claimSubjectStartWith = "";
            string evevntSubjectStartWith = "";
            string patternSeperator = "";
            if (extensionsSyncType && !mailForwardingSyncType)
            {
                if (claim != "")
                {
                    try
                    {
                        patternSeperator = ">>";
                        type = claim.Split(new string[] { patternSeperator }, StringSplitOptions.None)[0];
                        subjectDetails = claim;
                        claimSubjectStartWith = "clm";
                        evevntSubjectStartWith = "evt";
                        returnResult = AttachMailInfo(type, claimSubjectStartWith, evevntSubjectStartWith, subjectDetails, patternSeperator, ref document);
                    }
                    catch
                    {
                        returnResult = false;
                    }
                }
            }
            else if (!extensionsSyncType && mailForwardingSyncType)
            {
                if (!string.IsNullOrEmpty(subjectDetails))
                {
                    string subjectPattern = mailSetupInfo["pattern"];
                    patternSeperator = mailSetupInfo["patternSeperator"];
                    try
                    {
                        claimSubjectStartWith = mailSetupInfo["claimPattern"];
                        evevntSubjectStartWith = mailSetupInfo["eventPattern"];
                        type = subjectDetails.Split(new string[] { patternSeperator }, StringSplitOptions.None)[0];
                        returnResult = AttachMailInfo(type, claimSubjectStartWith, evevntSubjectStartWith, subjectDetails, patternSeperator, ref document);
                    }
                    catch
                    {
                        returnResult = false;
                    }
                }
            }
            else if (extensionsSyncType && mailForwardingSyncType)
            {
                bool foundInHead = false;
                string orignalSubjectDetails = subjectDetails;
                if (claim != "")
                {
                    try
                    {
                        patternSeperator = ">>";
                        type = claim.Split(new string[] { patternSeperator }, StringSplitOptions.None)[0];
                        subjectDetails = claim;
                        claimSubjectStartWith = "clm";
                        evevntSubjectStartWith = "evt";
                        foundInHead = AttachMailInfo(type, claimSubjectStartWith, evevntSubjectStartWith, subjectDetails, patternSeperator, ref document);
                        returnResult = foundInHead;
                        if (!foundInHead)
                        {
                            subjectDetails = orignalSubjectDetails;
                        }
                    }
                    catch
                    {
                        returnResult = false;
                        subjectDetails = orignalSubjectDetails;
                    }
                }

                if (!foundInHead && !string.IsNullOrEmpty(subjectDetails))
                {
                    string subjectPattern = mailSetupInfo["pattern"];
                    patternSeperator = mailSetupInfo["patternSeperator"];
                    try
                    {
                        claimSubjectStartWith = mailSetupInfo["claimPattern"];
                        evevntSubjectStartWith = mailSetupInfo["eventPattern"];
                        type = subjectDetails.Split(new string[] { patternSeperator }, StringSplitOptions.None)[0]; ;
                        returnResult = AttachMailInfo(type, claimSubjectStartWith, evevntSubjectStartWith, subjectDetails, patternSeperator, ref document);
                    }
                    catch
                    {
                        returnResult = false;
                    }
                }
            }
            return returnResult;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="claimSubjectStartWith"></param>
        /// <param name="evevntSubjectStartWith"></param>
        /// <param name="subjectDetails"></param>
        /// <param name="patternSeperator"></param>
        /// <param name="document"></param>
        /// <returns></returns>
        public bool AttachMailInfo(string type, string claimSubjectStartWith, string evevntSubjectStartWith, string subjectDetails, string patternSeperator, ref Dictionary<string, string> document)
        {
            string id = "";
            if (type.ToLower() == claimSubjectStartWith.ToLower())
            {
                try
                {
                    id = subjectDetails.Substring(patternSeperator.Length + subjectDetails.IndexOf(patternSeperator), subjectDetails.Length - (patternSeperator.Length + subjectDetails.IndexOf(patternSeperator)));
                    document.Add("FolderId", "0");
                    document.Add("AttachTable", "claim");
                    document.Add("AttachDocInfo", id);
                    return SetAttachmentRecordInfo("claim", id, ref document);
                }
                catch
                {
                    return false;
                }
            }
            else if (type.ToLower() == evevntSubjectStartWith.ToLower())
            {
                try
                {
                    id = subjectDetails.Substring(patternSeperator.Length + subjectDetails.IndexOf(patternSeperator), subjectDetails.Length - (patternSeperator.Length + subjectDetails.IndexOf(patternSeperator)));
                    document.Add("FolderId", "0");
                    document.Add("AttachTable", "event");
                    document.Add("AttachDocInfo", id);
                    return SetAttachmentRecordInfo("event", id, ref document);
                }
                catch
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// A function use to authenticate user and provide login token
        /// </summary>
        /// <returns>Retrun true if use authenticated successfully and login token is generated else return false</returns>
        public bool UserSession()
        {
            CommonFunctions.DebugModeLog(message: "User Authentication Process Started.", bIsDebugMode: this.IsDebugMode);
            bool returnResult = false;
            string isLoginSuccessful = string.Empty;
            Dictionary<string, Dictionary<string, string>> requestData = null;
            Dictionary<string, string> oAuthData = null;
            try
            {
                oAuthData = new Dictionary<string, string>();
                oAuthData.Add("UserName", this.UserName);
                oAuthData.Add("Password", this.Password);
                oAuthData.Add("DsnName", this.DSN);
                oAuthData.Add("ClientId", this.ClientId.ToString());
                oAuthData.Add("ClientToken", this.ClientId != 0 ? RMCryptography.EncryptString(this.ClientId.ToString()) : this.ClientId.ToString());
                oAuthData.Add("IsFromUX", "true");
                oAuthData.Add("Audience", this.Name);
                oAuthData.Add("isSamlSso", "false");
                requestData = new Dictionary<string, Dictionary<string, string>>();
                requestData.Add("oAuthData", oAuthData);
                string inputJson = JsonConvert.SerializeObject(requestData);
                HttpResponseMessage httpResponseMessage = HttpClientUtility.SendHttpRequest(GetBasePath(), "RMService/Authenticate/login", "application/json", new HttpMethod("POST"), this.SessionId, this.ClientId.ToString(), inputJson).Result;
                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    CommonFunctions.DebugModeLog(message: "User authentication successfull .", bIsDebugMode: this.IsDebugMode);
                    isLoginSuccessful = JsonConvert.DeserializeObject<string>(httpResponseMessage.Content.ReadAsStringAsync().Result);
                    if (!string.IsNullOrEmpty(isLoginSuccessful) && isLoginSuccessful.Split('|').ToList().Contains("True"))
                    {
                        oAuthData["UserName"] = RMCryptography.EncryptString(this.UserName);
                        oAuthData["Password"] = RMCryptography.EncryptString(this.Password);
                        requestData["oAuthData"] = oAuthData;
                        inputJson = JsonConvert.SerializeObject(requestData);
                        CommonFunctions.DebugModeLog(message: "Accessing DSN information.", bIsDebugMode: this.IsDebugMode);
                        httpResponseMessage = HttpClientUtility.SendHttpRequest(GetBasePath(), "RMService/Authenticate/dsn", "application/json", new HttpMethod("POST"), this.SessionId, this.ClientId.ToString(), inputJson).Result;
                        if (httpResponseMessage.IsSuccessStatusCode)
                        {
                            CommonFunctions.DebugModeLog(message: "DSN information accessed.", bIsDebugMode: this.IsDebugMode);
                            bool isDsnExist = false;
                            List<Dictionary<string, string>> DSNList = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(httpResponseMessage.Content.ReadAsStringAsync().Result);
                            for (int i = 0; i < DSNList.Count; i++)
                            {
                                string Key = DSNList[i]["Key"];
                                if (Key.ToLower() == DSN.ToLower())
                                {
                                    this.DSNId = DSNList[i]["Value"];
                                    isDsnExist = true;
                                    break;
                                }
                            }
                            if (isDsnExist)
                            {
                                oAuthData.Add("DsnId", this.DSNId);
                                inputJson = JsonConvert.SerializeObject(requestData);
                                CommonFunctions.DebugModeLog(message: "Createing JWT token.", bIsDebugMode: this.IsDebugMode);
                                httpResponseMessage = HttpClientUtility.SendHttpRequest(GetBasePath(), "RMService/Authenticate/session", "application/json", new HttpMethod("POST"), this.SessionId, this.ClientId.ToString(), inputJson).Result;
                                if (httpResponseMessage.IsSuccessStatusCode)
                                {
                                    CommonFunctions.DebugModeLog(message: "JWT token created successfully.", bIsDebugMode: this.IsDebugMode);
                                    this.SessionId = JsonConvert.DeserializeObject<string>(httpResponseMessage.Content.ReadAsStringAsync().Result);
                                    returnResult = true;
                                }
                                else
                                {
                                    CallErrorHandler(new Exception("Session can not created."));
                                }
                            }
                            else
                            {
                                CallErrorHandler(new Exception("DSN does not exist."));
                            }
                        }
                        else
                        {
                            string Message = httpResponseMessage.Content.ReadAsStringAsync().Result;
                            CallErrorHandler(new Exception(Message));
                        }
                    }
                    else
                    {
                        CallErrorHandler(new Exception("Unauthorized user."));
                        return returnResult;
                    }
                }
                else
                {
                    string Message = httpResponseMessage.Content.ReadAsStringAsync().Result;
                    CallErrorHandler(new Exception(Message));
                    return returnResult;
                }
            }
            catch (Exception ex)
            {
                CallErrorHandler(ex);
            }
            finally
            {
                if (oAuthData != null)
                    oAuthData = null;
            }
            return returnResult;
        }

        /// <summary>
        /// Get gmail sync setup information
        /// </summary>
        /// <returns>return true if  sync setup information exist else false.</returns>
        public async Task<bool> GetGmailSetup()
        {
            bool returnResult = false;
            try
            {
                CommonFunctions.DebugModeLog(message: "Accessing gmail sync setup information.", bIsDebugMode: this.IsDebugMode);
                MailSetupInfo = GetMailSyncSetup();
                if (MailSetupInfo != null)
                {
                    Console.WriteLine("Gmail authentication setup has been accessed.");
                    this.UserName = MailSetupInfo["userName"];
                    this.ClientId = Conversion.ConvertStrToInteger(MailSetupInfo["rmaClientId"]);
                    this.DSN = MailSetupInfo["dsn"];
                    this.DSNId = MailSetupInfo["dsnId"];
                    if (MailSetupInfo.Count > 0)
                    {
                        returnResult = true;
                    }
                }
                else
                {
                    CallErrorHandler(new Exception("Gmail authentication information not available, go to utility > gmail sync setup application and save gmail authentication information."));
                }
            }
            catch (Exception ex)
            {
                CallErrorHandler(ex);
            }
            return returnResult;
        }

        /// <summary>
        /// Remove session from server
        /// </summary>
        public bool Signout()
        {
            bool returnResult = false;
            HttpResponseMessage httpResponseMessage = null;
            try
            {
                Dictionary<string, string> oAuthData = new Dictionary<string, string>();
                oAuthData.Add("message", "Logout from UX");
                string inputJson = JsonConvert.SerializeObject(oAuthData);
                httpResponseMessage = HttpClientUtility.SendHttpRequest(GetBasePath(), "RiskmasterUI/RMXPortal/AsyncrhonousCallBack.aspx/LogoutCallFromUX", "application/json", new HttpMethod("POST"), this.SessionId, this.ClientId.ToString(), inputJson).Result;
                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    returnResult = true;
                }
            }
            catch (Exception)
            {
                CallErrorHandler(new Exception("User session not terminated correctly."));
            }
            return returnResult;
        }

        /// <summary>
        /// A function used to hit error handler event
        /// </summary>
        /// <param name="ex"></param>
        public void CallErrorHandler(Exception ex)
        {
            if (ErrorHandlerEvent != null)
            {
                ErrorHandlerEvent(ex, this);
            }
        }

        /// <summary>
        /// A function used to hit error handler event
        /// </summary>
        /// <param name="Message"></param>
        public void CallLogMessageHandler(string Message)
        {
            if (LogHandlerEvent != null)
            {
                LogHandlerEvent(Message, this);
            }
        }

        /// <summary>
        /// get connection string
        /// </summary>
        /// <returns></returns>
        public string GetConnectionString()
        {
            return new UserLogin(this.UserName, this.DSN, this.ClientId, configKeys, connectionStrings).objRiskmasterDatabase.ConnectionString;
        }
        #endregion

        #region Private function
        /// <summary>
        /// Use to set the attachment record id and psid
        /// </summary>
        /// <param name="sAttachmentFor">for claim or event</param>
        /// <param name="sDocumentNumber">claim/event number</param>
        /// <param name="objDocument">objected ref to set info</param>
        private bool SetAttachmentRecordInfo(string sAttachmentFor, string sDocumentNumber, ref Dictionary<string, string> objDocument)
        {
            bool bResult = false;
            DbReader objReader = null;
            string sConnectionString = GetConnectionString();
            if (!string.IsNullOrEmpty(sConnectionString))
            {
                if (sAttachmentFor.ToLower() == "claim")
                {
                    string sSQL = "SELECT CLAIM_ID,EVENT_ID,LINE_OF_BUS_CODE FROM CLAIM WHERE CLAIM_NUMBER='" + sDocumentNumber + "'";
                    int sPsId = 0;
                    objReader = DbFactory.ExecuteReader(sConnectionString, sSQL);
                    if (objReader.Read())
                    {
                        objDocument.Add("AttachRecordId", objReader.GetValue("CLAIM_ID").ToString());
                        switch (Conversion.ConvertObjToInt(objReader.GetValue("LINE_OF_BUS_CODE"), this.ClientId))
                        {
                            case 241:
                                sPsId = 150;
                                break;
                            case 243:
                                sPsId = 3000;
                                break;
                            case 242:
                                sPsId = 6000;
                                break;
                            case 844:
                                sPsId = 60000;
                                break;
                            case 845:
                                sPsId = 40000;
                                break;
                            case 847:
                                sPsId = 4700000;
                                break;
                        }
                        bResult = true;
                    }
                    objDocument.Add("PsId", sPsId.ToString());
                }
                else
                if (sAttachmentFor.ToLower() == "event")
                {
                    string sEventSQL = "SELECT EVENT_ID FROM EVENT WHERE EVENT_NUMBER='" + sDocumentNumber + "'";

                    objReader = DbFactory.ExecuteReader(sConnectionString, sEventSQL);
                    if (objReader.Read())
                    {
                        objDocument.Add("AttachRecordId", objReader.GetValue("EVENT_ID").ToString());
                        bResult = true;
                    }
                }
            }

            return bResult;
        }

        /// <summary>
        /// Split file in chunk and Upload
        /// </summary>
        /// <param name="fileContent"></param>
        /// <param name="sFileIdentifier"></param>
        /// <param name="sFileName"></param>
        /// <param name=""></param>
        /// <returns></returns>
        private HttpResponseMessage SplitAndUploadFile(byte[] fileContent, string sFileIdentifier, string sFileName)
        {
            byte[] fileStreamBuffer = fileContent;
            HttpResponseMessage result = null;
            int beginFrom = -1;
            CommonFunctions.DebugModeLog(message: "\t Start transferring " + sFileName + " (Large file) to rmA.", inSameLine: true, bIsDebugMode: this.IsDebugMode);
            using (MemoryStream objFileStream = new MemoryStream(fileContent))
            {
                byte[] buffer = new byte[10000000];
                int bytesRead = objFileStream.Read(buffer, 0, buffer.Length);

                while (bytesRead > 0)
                {
                    Task<HttpResponseMessage> uploadTask = Task.Run(() =>
                                    HttpClientUtility.SendHttpMultipartContentRequest(GetBasePath(), "RiskmasterAPI/upload", sFileIdentifier, this.SessionId,
                                    this.ClientId.ToString(), this.DSN, buffer, sFileName, fileContent.Length, this.UserName, null, (beginFrom + 1),
                                    (beginFrom + bytesRead), fileContent.Length, true)
                                );
                    uploadTask.Wait();
                    result = uploadTask.Result;
                    if (!result.IsSuccessStatusCode)
                    {
                        break;
                    }
                    else
                    {
                        beginFrom = (beginFrom + bytesRead);
                        bytesRead = objFileStream.Read(buffer, 0, buffer.Length);
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Get base service url
        /// </summary>
        /// <returns>base service url from app setting file</returns>
        private string GetBasePath()
        {
            string sBaseAddress = string.Empty;
            if (string.IsNullOrEmpty(configKeys.GetValue<string>("BaseServiceUrl")))
            {
                sBaseAddress = configKeys.GetValue<string>("BaseServiceUrl");
            }
            else
            {
                throw new Exception("Base service url is not configured, please contact administrator");
            }

            return sBaseAddress;
        }

        /// <summary>
        /// Access mail sync setup
        /// </summary>
        /// <returns>MailSyncSetupDetails</returns>
        public Dictionary<string, string> GetMailSyncSetup()
        {
            Dictionary<string, string> objMailSyncSetupDetails = null;
            try
            {
                HttpResponseMessage httpResponseMessage = HttpClientUtility.SendHttpRequest(GetBasePath(), "RiskmasterAPI/mailsyncsetup", "application/json", new HttpMethod("GET"), this.SessionId, this.ClientId.ToString()).Result;
                if (httpResponseMessage.IsSuccessStatusCode)
                {
                   string sobjMailSyncSetupDetails = httpResponseMessage.Content.ReadAsStringAsync().Result;
                    objMailSyncSetupDetails = JsonConvert.DeserializeObject<Dictionary<string, string>>(sobjMailSyncSetupDetails);
                    if (objMailSyncSetupDetails != null)
                    {
                    string[] sepratedPattern = objMailSyncSetupDetails["pattern"].Split(new string[] { " OR " }, StringSplitOptions.None);
                    if (sepratedPattern.Length > 0 && sepratedPattern.Length == 2)
                    {
                        objMailSyncSetupDetails["claimPattern"] = sepratedPattern[0].Split(new string[] { objMailSyncSetupDetails["patternSeperator"] }, StringSplitOptions.None)[0];
                        objMailSyncSetupDetails["eventPattern"] = sepratedPattern[1].Split(new string[] { objMailSyncSetupDetails["patternSeperator"] }, StringSplitOptions.None)[0];
                        }
                    }
                }

            }
            catch (Exception p_objException)
            {
                throw p_objException;
            }
            return objMailSyncSetupDetails;
        }

        private string ConvertSyncTypeToBool(int syncType, MailSyncType convertFor)
        {
            if (syncType == (int)convertFor || syncType == (int)MailSyncType.both)
            {
                return "true";
            }
            return "false";
        }
        #endregion
    }
}
