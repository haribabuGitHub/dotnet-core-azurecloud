
namespace Claims.Schduler.DaLegacyCommon
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Text;
    using Renci.SshNet;

    class FTP
    {
        enum eFTPfunction
        {
            NONE,
            PULL,
            PUSH,
            DELETE,
            RENAME,
            MAKEDIR,
            FILESIZE,
            FILELIST,
            DETAILEDLIST,
            CONNECT,
            LESS,
            PASSWORD,
            MISSING,
            ERROR,
            UNZIP,
            ZIP,
            DIS,
            TEST
        };


        string ftpServer;       // <add key="ftpSite"  value="(ftpsite.com)"/>
        string ftpUserID;       // <add key="ftpLogin" value="(username)"/>
        string ftpPassword;     // <add key="ftpPass"  value="(encrypted password)"/>
        string ftpFolderPath;   // <add key="ftpPath"  value="(ftp root folder)"/>
        string sftpkey;         // </>//asharma590
        string sftp;
        public Boolean success2 = false;

        public string ftpSite { get { return ftpServer; } set { ftpServer = value; } }
        public string ftpLogin { get { return ftpUserID; } set { ftpUserID = value; } }
        public string ftpPass { get { return ftpPassword; } set { ftpPassword = value; } }
        public string ftpPath { get { return ftpFolderPath; } set { ftpFolderPath = value; } }
        public string sftpval { get { return sftp; } set { sftp = value; } }
        public string sftpkeys { get { return sftpkey; } set { sftpkey = value; } }

        public string keyfile = string.Empty;
        public string sshkey = string.Empty;
        public string fname = string.Empty;
        string uri = string.Empty;
        public string[] alllist = null;
        public string allfiles = string.Empty;
        public bool flag = false;
        public int i = 0;
        public int n = 0;



        private static string ReplaceInvalids(string newFilename, IEnumerable<char> invalidChars)
        {
            foreach (char c in invalidChars)
            {
                newFilename = newFilename.Replace(c, 'X');                          //replaces all invalid chars with an X
            }

            return newFilename;
        }

        public bool ExecuteSFtpFunction(Enum inEnum, string filename = "", string path = "")//string sftpkey,string ftpPassword,string ftpServer,string ftpUserID,
        {
            bool sftpSuccess = true;
            try
            {
                var methods = new List<AuthenticationMethod>();
                FileInfo fileInf = null;
                string host = ftpServer.ToString();
                string username = ftpUserID.ToString().Trim();
                if (!string.IsNullOrEmpty(sftpkey))
                {
                    PrivateKeyFile keyFile = new PrivateKeyFile(sftpkey);
                    var keyFiles = new[] { keyFile };
                    methods.Add(new PrivateKeyAuthenticationMethod(username, keyFiles));
                }
                if (!string.IsNullOrEmpty(ftpPassword))
                {
                    methods.Add(new PasswordAuthenticationMethod(username, ftpPassword));
                }

                ConnectionInfo con = new ConnectionInfo(host, 22, username, methods.ToArray());
                using var client = new SftpClient(con);
                try
                {
                    client.Connect();
                    fileInf = new FileInfo(filename);
                    string remoteFilePath;
                    string localFilePath;
                    localFilePath = filename;
                    remoteFilePath = ftpFolderPath + "/" + fileInf.Name;
                    string localFileHandle = String.Empty;
                    eFTPfunction eFunction = (eFTPfunction)inEnum;
                    switch (eFunction)
                    {
                        case eFTPfunction.PUSH:
                            {
                                try
                                {
                                    using FileStream fs = new FileStream(localFilePath, FileMode.Open); client.BufferSize = 4 * 1024;
                                    client.UploadFile(fs, remoteFilePath);
                                }
                                catch (Exception)
                                {
                                    sftpSuccess = false;
                                }
                            }
                            break;
                        case eFTPfunction.PULL:
                            {
                                try
                                {
                                    localFilePath = path + filename;
                                    using Stream file1 = File.OpenWrite(localFilePath);
                                    client.DownloadFile(remoteFilePath, file1);
                                }
                                catch (Exception)
                                {
                                    sftpSuccess = false;
                                }
                            }
                            break;
                    }
                    client.Disconnect();
                }
                catch (Renci.SshNet.Common.SftpPathNotFoundException)
                {
                    sftpSuccess = false;
                    //DIBase.InfoMessage = "Remote directory does not exists.";
                }
                catch (Renci.SshNet.Common.SshConnectionException)
                {
                    sftpSuccess = false;
                    //DIBase.InfoMessage = "Unable to establish the socket connection.";
                }
                catch (Renci.SshNet.Common.SshAuthenticationException)
                {
                    sftpSuccess = false;
                    //DIBase.InfoMessage = "Authentication with SFTP server failed";
                }
            }
            catch (Exception ex)
            {
                sftpSuccess = false;
                //DIBase.InfoMessage = "SFTP file transfer failed. ";
            }
            return sftpSuccess;
        }

        /// <summary>
        /// Executes FTP functions: DETAILEDLIST, FILELIST, and handles WILDCARDs
        /// </summary>
        /// <param name="inEnum"></param>
        /// <param name="filename"></param>
        /// <param name="path"></param>
        /// <param name="bWildCard"></param>
        /// <returns></returns>

        public string[] ExecuteSFtpFunctionGet(Enum inEnum, string filename = "", string path = "", bool bWildCard = false)
        {
            try
            {
                var methods = new List<AuthenticationMethod>();
                string host = ftpServer.ToString();
                string username = ftpUserID.ToString().Trim();
                AddSftpAuthenticationMethods(methods, username);

                ConnectionInfo con = new ConnectionInfo(host, 22, username, methods.ToArray());
                using var client = new SftpClient(con);
                try
                {
                    client.Connect();
                    eFTPfunction eFunction = (eFTPfunction)inEnum;
                    switch (eFunction)
                    {
                        case eFTPfunction.FILELIST:
                            {
                                var ftpFolderPaths = client.ListDirectory(ftpFolderPath).ToList();
                                if (ftpFolderPaths.Count == 2)
                                {
                                    alllist = null;
                                    //DIBase.InfoMessage = "No files found";
                                }
                                else
                                {
                                    GetAllFileList(bWildCard, ftpFolderPaths);
                                    alllist = allfiles.Split(',');
                                }
                            }
                            break;
                    }
                    client.Disconnect();
                }
                catch (Renci.SshNet.Common.SftpPathNotFoundException)
                {
                    alllist = null;
                    //DIBase.InfoMessage = "Remote directory does not exists.";
                }
                catch (Renci.SshNet.Common.SshConnectionException)
                {
                    alllist = null;
                    //DIBase.InfoMessage = "Unable to establish the socket connection.";
                }
                catch (Renci.SshNet.Common.SshAuthenticationException)
                {
                    alllist = null;
                    //DIBase.InfoMessage = "Authentication with SFTP server failed";
                }
            }
            catch (Exception ex)
            {
                alllist = null;
                //DIBase.InfoMessage = "SFTP file transfer failed. ";
            }
            return alllist;
        }

        private void GetAllFileList(bool bWildCard, List<Renci.SshNet.Sftp.SftpFile> ftpFolderPaths)
        {
            foreach (var file in ftpFolderPaths)
            {
                if (file.Length == 0)
                {
                    continue;
                }

                fname = file.Name;
                bool extension = false;
                bool extension1 = false;
                if (bWildCard)
                {
                    string fileextension = ".pdf";
                    extension = fname.Contains(fileextension);
                    string fileextension1 = ".tif";
                    extension1 = fname.Contains(fileextension1);
                }

                if ((bWildCard && (extension || extension1)) || !bWildCard)
                {
                    allfiles = allfiles == "" ? fname : allfiles + "," + fname;
                }
            }
        }

        private void AddSftpAuthenticationMethods(List<AuthenticationMethod> methods, string username)
        {
            if (!string.IsNullOrEmpty(sftpkey))
            {
                PrivateKeyFile keyFile = new PrivateKeyFile(sftpkey);
                var keyFiles = new[] { keyFile };
                methods.Add(new PrivateKeyAuthenticationMethod(username, keyFiles));
            }
            if (!string.IsNullOrEmpty(ftpPassword))
            {
                methods.Add(new PasswordAuthenticationMethod(username, ftpPassword));
            }
        }

        /// <summary>
        /// Executes FTP functions: DELETE, PULL (DOWNLOAD), PUSH (UPLOAD), RENAME, and MAKEDIR
        /// </summary>
        /// <param name="inEnum"></param>
        /// <param name="filename"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public bool ExecuteFtpFunction(Enum inEnum, string filename = "", string path = "")
        {
            //Buffer size is set to 2kb
            int bufferSize = (2 * 1024);
            int contentLen = 0;
            string result = String.Empty;
            string localFileHandle = String.Empty;
            FtpWebRequest reqFTP = null;
            FtpWebResponse response = null;
            Stream ftpStream = null;
            StreamReader readStream = null;
            FileStream outputStream = null;
            FileInfo fileInf = null;
            eFTPfunction eFunction = (eFTPfunction)inEnum;
            switch (eFunction)
            {
                case eFTPfunction.DELETE:
                    uri = String.Format("ftp://{0}/{1}/{2}", ftpServer, ftpFolderPath, filename);
                    reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(uri));
                    reqFTP.Credentials = new NetworkCredential(ftpUserID, ftpPassword);
                    reqFTP.Method = WebRequestMethods.Ftp.DeleteFile;
                    reqFTP.KeepAlive = false;
                    break;
                case eFTPfunction.PULL:
                    localFileHandle = String.Format("{0}{1}", path, filename);
                    uri = String.Format("ftp://{0}/{1}//{2}", ftpServer, ftpFolderPath, filename);
                    reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(uri));
                    reqFTP.Credentials = new NetworkCredential(ftpUserID, ftpPassword);
                    reqFTP.Method = WebRequestMethods.Ftp.DownloadFile;
                    reqFTP.UseBinary = true;
                    break;
                case eFTPfunction.PUSH:
                    {
                        if (!File.Exists(filename))
                        {
                            return false;
                        }
                        fileInf = new FileInfo(filename);
                        uri = String.Format("ftp://{0}/{1}/{2}", ftpServer, ftpFolderPath, fileInf.Name);
                        reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(uri));         //Create FtpWebRequest object from the Uri provided
                        reqFTP.Credentials = new NetworkCredential(ftpUserID, ftpPassword); //Provide the WebPermission Credentials
                        reqFTP.Method = WebRequestMethods.Ftp.UploadFile;                   //Specify the command to be executed.
                        reqFTP.UseBinary = true;                                            //Specify the data transfer type.
                        reqFTP.ReadWriteTimeout = -1;
                        reqFTP.Timeout = -1;
                        reqFTP.Proxy = null;
                        reqFTP.ContentLength = fileInf.Length;                              //Notify the server about the size of the uploaded file
                        reqFTP.KeepAlive = true;
                        break;
                    }
                case eFTPfunction.RENAME:
                    {
                        string currentFilename = filename;
                        string newFilename = path;

                        uri = String.Format("ftp://{0}/{1}/{2}", ftpServer, ftpFolderPath, currentFilename);

                        IEnumerable<char> invalidChars = Enumerable.Concat(Path.GetInvalidFileNameChars(), Path.GetInvalidPathChars());
                        newFilename = ReplaceInvalids(newFilename, invalidChars);

                        reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(uri));
                        reqFTP.Credentials = new NetworkCredential(ftpUserID, ftpPassword);
                        reqFTP.Method = WebRequestMethods.Ftp.Rename;
                        reqFTP.UseBinary = true;
                        reqFTP.RenameTo = newFilename;

                        break;
                    }
                case eFTPfunction.MAKEDIR:
                    {
                        string dirName = path;
                        IEnumerable<char> invalidChars = Enumerable.Concat(Path.GetInvalidFileNameChars(), Path.GetInvalidPathChars());
                        dirName = ReplaceInvalids(dirName, invalidChars);
                        uri = String.Format("ftp://{0}/{1}/{2}/", ftpServer, ftpFolderPath, dirName);
                        reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(uri));
                        reqFTP.Credentials = new NetworkCredential(ftpUserID, ftpPassword);
                        reqFTP.Method = WebRequestMethods.Ftp.MakeDirectory;
                        reqFTP.UseBinary = true;
                    }
                    break;
            }

            if (reqFTP == null)
            {
                return false;
            }

            try
            {
                switch (eFunction)
                {
                    case eFTPfunction.DELETE:
                        {
                            using (response = (FtpWebResponse)reqFTP.GetResponse())
                            {
                                long size = response.ContentLength;
                                ftpStream = response.GetResponseStream();
                                readStream = new StreamReader(ftpStream);
                                result = readStream.ReadToEnd();
                            }

                            string slogMessage = String.Format("{0} was deleted from the FTP server.", filename);
                            break;
                        }
                    case eFTPfunction.PULL:
                        {
                            using (response = (FtpWebResponse)reqFTP?.GetResponse())
                            {
                                outputStream = new FileStream(localFileHandle, FileMode.Create, FileAccess.Write);
                                ftpStream = response.GetResponseStream();

                                long cl = response.ContentLength;
                                byte[] buffer = new byte[bufferSize];
                                int bytesRead = ftpStream.Read(buffer, 0, bufferSize);

                                while (bytesRead != 0)
                                {
                                    outputStream.Write(buffer, 0, bytesRead);
                                    bytesRead = ftpStream.Read(buffer, 0, bufferSize);
                                }
                            }
                            break;
                        }
                    case eFTPfunction.PUSH:
                        {
                            using (response = (FtpWebResponse)reqFTP.GetResponse())
                            {
                                byte[] buff = new byte[bufferSize];
                                outputStream = fileInf.OpenRead();                          //Opens a file stream to read the file to be uploaded

                                ftpStream = reqFTP.GetRequestStream();                      //Stream to which the file to be upload is written
                                contentLen = outputStream.Read(buff, 0, bufferSize);        //Read from the file stream 2kb at a time

                                while (contentLen != 0)                                     //Until Stream content ends
                                {
                                    ftpStream.Write(buff, 0, contentLen);                   //Write Content from the file stream to the FTP Upload Stream
                                    contentLen = outputStream.Read(buff, 0, bufferSize);
                                }

                                reqFTP.GetResponse().Close();
                            }
                            break;
                        }
                    case eFTPfunction.MAKEDIR:
                    case eFTPfunction.RENAME:
                        {
                            using (response = (FtpWebResponse)reqFTP.GetResponse())
                            {
                                ftpStream = response.GetResponseStream();
                            }
                            break;
                        }
                    default:
                        break;
                }
            }
            catch (WebException webex)
            {

                ErrorStatusMessage((FtpWebResponse)webex.Response, webex);

                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                ftpStream?.Close();
                readStream?.Close();
                response?.Close();
                outputStream?.Close();
            }

            return true;
        }

        public string[] ExecuteFtpFunction(Enum inEnum, string filename = "", string path = "", bool bWildCard = false)
        {
            int ch = 0;
            string ReturnStr = String.Empty;
            string line = String.Empty;
            string[] downloadFiles;
            StringBuilder result = new StringBuilder();

            FtpWebRequest reqFTP = null;
            FtpWebResponse webResponse = null;
            WebResponse response = null;
            Stream responseStream = null;
            StreamReader reader = null;

            eFTPfunction eFunction = (eFTPfunction)inEnum;

            switch (eFunction)
            {
                case eFTPfunction.DETAILEDLIST:
                    {
                        uri = String.Format("ftp://{0}/{1}/", ftpServer, ftpFolderPath);
                        reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(uri));
                        reqFTP.Credentials = new NetworkCredential(ftpUserID, ftpPassword);
                        reqFTP.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
                        break;
                    }
                case eFTPfunction.FILELIST:
                    {
                        if (bWildCard)
                        {
                            string WildCard = filename;

                            uri = String.Format("ftp://{0}/{1}/{2}", ftpServer, ftpFolderPath, WildCard);

                            reqFTP = WebRequest.Create(uri) as FtpWebRequest;
                        }
                        else
                        {
                            uri = String.Format("ftp://{0}/{1}/", ftpServer, ftpFolderPath);

                            reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(uri));
                        }

                        reqFTP.Credentials = new NetworkCredential(ftpUserID, ftpPassword);
                        reqFTP.Method = WebRequestMethods.Ftp.ListDirectory;                        //Specify we're listing a directory
                        reqFTP.UseBinary = true;

                        break;
                    }
            }

            if (reqFTP == null)
            {
                return null;
            }

            try
            {
                if (bWildCard)
                {
                    using (webResponse = (FtpWebResponse)reqFTP.GetResponse())
                    {
                        responseStream = webResponse.GetResponseStream();

                        while ((ch = responseStream.ReadByte()) != -1)
                            ReturnStr = ReturnStr + Convert.ToChar(ch);                             //Convert the response to a string
                    }
                }
                else
                {
                    using (response = reqFTP.GetResponse())
                    {
                        reader = new StreamReader(response.GetResponseStream());

                        line = reader.ReadLine();

                        while (line != null)
                        {
                            result.Append(line);
                            result.Append("\n");
                            line = reader.ReadLine();
                        }
                    }
                }
            }
            catch (WebException webex)
            {
                ErrorStatusMessage((FtpWebResponse)webex.Response, webex);
                //DIBase.bFtpConnTest = false;
                downloadFiles = null;
                return downloadFiles;
            }
            catch (Exception ex)
            {
                //DIBase.ErrorMessage = ex.Message + " at line " + DIBase.GetLineNumber(ex);//akumar523
                //DIBase.bFtpConnTest = false;
                downloadFiles = null;
                return downloadFiles;
            }
            finally
            {
                //clean up
                if (reader != null)
                    reader.Close();

                if (response != null)
                    response.Close();

                if (webResponse != null)
                    webResponse.Close();

                if (responseStream != null)
                    responseStream.Close();
            }

            if (bWildCard)
            {
                string[] sep = { "\r\n" };
                downloadFiles = ReturnStr.Split(sep, StringSplitOptions.RemoveEmptyEntries);            //Split the string by new line

                return downloadFiles;
            }
            else
            {
                if (result.Length == 0)
                {
                    downloadFiles = null;

                    return downloadFiles;
                }
                else
                {
                    result.Remove(result.ToString().LastIndexOf('\n'), 1);

                    return result.ToString().Split('\n');
                }
            }
        }

        /// <summary>
        /// Error Handler
        /// </summary>
        /// <param name="statusCode"></param>
        /// <returns></returns>
        public void ErrorStatusMessage(FtpWebResponse retResponse, WebException webex)
        {
            string StatusDesc = String.Empty;
            string sLogMessage = String.Empty;
            FtpStatusCode statusCode = retResponse.StatusCode;
            WebExceptionStatus webexStatus = webex.Status;
            switch (statusCode)
            {
                case FtpStatusCode.AccountNeeded:
                case FtpStatusCode.ActionAbortedLocalProcessingError:
                case FtpStatusCode.ActionAbortedUnknownPageType:
                case FtpStatusCode.ActionNotTakenFilenameNotAllowed:
                case FtpStatusCode.ActionNotTakenFileUnavailable:
                case FtpStatusCode.ActionNotTakenFileUnavailableOrBusy:
                case FtpStatusCode.ActionNotTakenInsufficientSpace:
                case FtpStatusCode.ArgumentSyntaxError:
                case FtpStatusCode.BadCommandSequence:
                case FtpStatusCode.CantOpenData:
                case FtpStatusCode.ClosingControl:
                case FtpStatusCode.ClosingData:
                case FtpStatusCode.CommandExtraneous:
                case FtpStatusCode.CommandNotImplemented:
                case FtpStatusCode.CommandOK:
                case FtpStatusCode.CommandSyntaxError:
                case FtpStatusCode.ConnectionClosed:
                case FtpStatusCode.DataAlreadyOpen:
                case FtpStatusCode.DirectoryStatus:
                case FtpStatusCode.EnteringPassive:
                case FtpStatusCode.FileActionAborted:
                case FtpStatusCode.FileActionOK:
                case FtpStatusCode.FileCommandPending:
                case FtpStatusCode.FileStatus:
                case FtpStatusCode.LoggedInProceed:
                case FtpStatusCode.NeedLoginAccount:
                case FtpStatusCode.NotLoggedIn:
                case FtpStatusCode.OpeningData:
                case FtpStatusCode.PathnameCreated:
                case FtpStatusCode.RestartMarker:
                case FtpStatusCode.SendPasswordCommand:
                case FtpStatusCode.SendUserCommand:
                case FtpStatusCode.ServerWantsSecureSession:
                case FtpStatusCode.ServiceNotAvailable:
                case FtpStatusCode.ServiceTemporarilyNotAvailable:
                case FtpStatusCode.SystemType:
                    StatusDesc = retResponse.StatusDescription;
                    sLogMessage = String.Format("{0}: {1}", retResponse.StatusCode, StatusDesc);
                    break;
                case FtpStatusCode.Undefined:
                default:
                    switch (webexStatus)
                    {
                        case WebExceptionStatus.CacheEntryNotFound:
                        case WebExceptionStatus.ConnectFailure:
                        case WebExceptionStatus.ConnectionClosed:
                        case WebExceptionStatus.KeepAliveFailure:
                        case WebExceptionStatus.MessageLengthLimitExceeded:
                        case WebExceptionStatus.NameResolutionFailure:
                        case WebExceptionStatus.Pending:
                        case WebExceptionStatus.PipelineFailure:
                        case WebExceptionStatus.ProtocolError:
                        case WebExceptionStatus.ProxyNameResolutionFailure:
                        case WebExceptionStatus.ReceiveFailure:
                        case WebExceptionStatus.RequestCanceled:
                        case WebExceptionStatus.RequestProhibitedByCachePolicy:
                        case WebExceptionStatus.RequestProhibitedByProxy:
                        case WebExceptionStatus.SecureChannelFailure:
                        case WebExceptionStatus.SendFailure:
                        case WebExceptionStatus.ServerProtocolViolation:
                        case WebExceptionStatus.Success:
                        case WebExceptionStatus.Timeout:
                        case WebExceptionStatus.TrustFailure:
                        case WebExceptionStatus.UnknownError:
                            StatusDesc = retResponse.StatusDescription;
                            if (String.IsNullOrEmpty(StatusDesc))
                                StatusDesc = webex.Message;

                            sLogMessage = String.Format("{0}: {1}", webexStatus, StatusDesc);
                            break;
                        default:
                            break;
                    }
                    break;
            }

            sLogMessage = sLogMessage.ToString().TrimEnd(Environment.NewLine.ToCharArray());
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public static void OverwriteConsoleMessage(string message)
        {
            Console.CursorLeft = 0;
            int maxCharacterWidth = Console.WindowWidth - 10;

            if (message.Length > maxCharacterWidth)
            {
                message = message.Substring(0, maxCharacterWidth - 3) + "...";
            }

            message += new string(' ', maxCharacterWidth - message.Length);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(message);
            Console.ResetColor();
        }
    }
}