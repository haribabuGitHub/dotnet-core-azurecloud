
namespace Claims.Schduler.DaLegacyCommon
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Text;
    using Renci.SshNet;

    class Ftp
    {
        enum FTPfunction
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

        public Boolean success2 = false;

        public string FtpSite { get; set; }
        public string FtpLogin { get; set; }
        public string FtpPass { get; set; }
        public string FtpPath { get; set; }
        public string Sftpval { get; set; }
        public string Sftpkeys { get; set; }

        public string keyfile = string.Empty;
        public string sshkey = string.Empty;
        public string fname = string.Empty;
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
                string host = FtpSite.ToString();
                string username = FtpLogin.ToString().Trim();
                if (!string.IsNullOrEmpty(Sftpkeys))
                {
                    PrivateKeyFile keyFile = new PrivateKeyFile(Sftpkeys);
                    var keyFiles = new[] { keyFile };
                    methods.Add(new PrivateKeyAuthenticationMethod(username, keyFiles));
                }
                if (!string.IsNullOrEmpty(FtpPass))
                {
                    methods.Add(new PasswordAuthenticationMethod(username, FtpPass));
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
                    remoteFilePath = FtpPath + "/" + fileInf.Name;
                    FTPfunction eFunction = (FTPfunction)inEnum;
                    switch (eFunction)
                    {
                        case FTPfunction.PUSH:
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
                        case FTPfunction.PULL:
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
                }
                catch (Renci.SshNet.Common.SshConnectionException)
                {
                    sftpSuccess = false;
                }
                catch (Renci.SshNet.Common.SshAuthenticationException)
                {
                    sftpSuccess = false;
                }
            }
            catch (Exception)
            {
                sftpSuccess = false;
                throw;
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
            var methods = new List<AuthenticationMethod>();
            string host = FtpSite.ToString();
            string username = FtpLogin.ToString().Trim();
            AddSftpAuthenticationMethods(methods, username);

            ConnectionInfo con = new ConnectionInfo(host, 22, username, methods.ToArray());
            using var client = new SftpClient(con);
            client.Connect();
            FTPfunction eFunction = (FTPfunction)inEnum;
            switch (eFunction)
            {
                case FTPfunction.FILELIST:
                    {
                        var ftpFolderPaths = client.ListDirectory(FtpPath).ToList();
                        if (ftpFolderPaths.Count == 2)
                        {
                            alllist = null;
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
            if (!string.IsNullOrEmpty(Sftpkeys))
            {
                PrivateKeyFile keyFile = new PrivateKeyFile(Sftpkeys);
                var keyFiles = new[] { keyFile };
                methods.Add(new PrivateKeyAuthenticationMethod(username, keyFiles));
            }
            if (!string.IsNullOrEmpty(FtpPass))
            {
                methods.Add(new PasswordAuthenticationMethod(username, FtpPass));
            }
        }

        /// <summary>
        /// Executes FTP functions: DELETE, PULL (DOWNLOAD), PUSH (UPLOAD), RENAME, and MAKEDIR
        /// </summary>
        /// <param name="inEnum"></param>
        /// <param name="filename"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public bool ExecuteFtpFunction(Enum inEnum, DIMaintenance maintenance ,string filename = "", string path = "")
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
            FTPfunction eFunction = (FTPfunction)inEnum;
            string uri;
            switch (eFunction)
            {
                case FTPfunction.DELETE:
                    uri = String.Format("ftp://{0}/{1}/{2}", FtpSite, FtpPath, filename);
                    reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(uri));
                    reqFTP.Credentials = new NetworkCredential(FtpLogin, FtpPass);
                    reqFTP.Method = WebRequestMethods.Ftp.DeleteFile;
                    reqFTP.KeepAlive = false;
                    break;
                case FTPfunction.PULL:
                    localFileHandle = String.Format("{0}{1}", path, filename);
                    uri = String.Format("ftp://{0}/{1}//{2}", FtpSite, FtpPath, filename);
                    reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(uri));
                    reqFTP.Credentials = new NetworkCredential(FtpLogin, FtpPass);
                    reqFTP.Method = WebRequestMethods.Ftp.DownloadFile;
                    reqFTP.UseBinary = true;
                    break;
                case FTPfunction.PUSH:
                    {
                        if (!File.Exists(filename))
                        {
                            return false;
                        }
                        fileInf = new FileInfo(filename);
                        uri = String.Format("ftp://{0}/{1}/{2}", FtpSite, FtpPath, fileInf.Name);
                        reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(uri));         //Create FtpWebRequest object from the Uri provided
                        reqFTP.Credentials = new NetworkCredential(FtpLogin, FtpPass); //Provide the WebPermission Credentials
                        reqFTP.Method = WebRequestMethods.Ftp.UploadFile;                   //Specify the command to be executed.
                        reqFTP.UseBinary = true;                                            //Specify the data transfer type.
                        reqFTP.ReadWriteTimeout = -1;
                        reqFTP.Timeout = -1;
                        reqFTP.Proxy = null;
                        reqFTP.ContentLength = fileInf.Length;                              //Notify the server about the size of the uploaded file
                        reqFTP.KeepAlive = true;
                        break;
                    }
                case FTPfunction.RENAME:
                    {
                        string currentFilename = filename;
                        string newFilename = path;

                        uri = String.Format("ftp://{0}/{1}/{2}", FtpSite, FtpPath, currentFilename);

                        IEnumerable<char> invalidChars = Enumerable.Concat(Path.GetInvalidFileNameChars(), Path.GetInvalidPathChars());
                        newFilename = ReplaceInvalids(newFilename, invalidChars);

                        reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(uri));
                        reqFTP.Credentials = new NetworkCredential(FtpLogin, FtpPass);
                        reqFTP.Method = WebRequestMethods.Ftp.Rename;
                        reqFTP.UseBinary = true;
                        reqFTP.RenameTo = newFilename;

                        break;
                    }
                case FTPfunction.MAKEDIR:
                    {
                        string dirName = path;
                        IEnumerable<char> invalidChars = Enumerable.Concat(Path.GetInvalidFileNameChars(), Path.GetInvalidPathChars());
                        dirName = ReplaceInvalids(dirName, invalidChars);
                        uri = String.Format("ftp://{0}/{1}/{2}/", FtpSite, FtpPath, dirName);
                        reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(uri));
                        reqFTP.Credentials = new NetworkCredential(FtpLogin, FtpPass);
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
                    case FTPfunction.DELETE:
                        {
                            using (response = (FtpWebResponse)reqFTP.GetResponse())
                            {
                                ftpStream = response.GetResponseStream();
                                readStream = new StreamReader(ftpStream);
                                result = readStream.ReadToEnd();
                            }

                            maintenance.InfoMessage = $"{filename} was deleted from the FTP server.";
                            break;
                        }
                    case FTPfunction.PULL:
                        {
                            using (response = (FtpWebResponse)reqFTP?.GetResponse())
                            {
                                outputStream = new FileStream(localFileHandle, FileMode.Create, FileAccess.Write);
                                ftpStream = response.GetResponseStream();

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
                    case FTPfunction.PUSH:
                        {
                            using (response = (FtpWebResponse)reqFTP.GetResponse())
                            {
                                byte[] buff = new byte[bufferSize];
                                outputStream = fileInf?.OpenRead();                          //Opens a file stream to read the file to be uploaded

                                ftpStream = reqFTP.GetRequestStream();                      //Stream to which the file to be upload is written
                                if (outputStream != null)
                                {
                                    contentLen = outputStream.Read(buff, 0, bufferSize);        //Read from the file stream 2kb at a time
                                    while (contentLen != 0)                                     //Until Stream content ends
                                    {
                                        ftpStream.Write(buff, 0, contentLen);                   //Write Content from the file stream to the FTP Upload Stream
                                        contentLen = outputStream.Read(buff, 0, bufferSize);
                                    }
                                }
                                reqFTP.GetResponse().Close();
                            }
                            break;
                        }
                    case FTPfunction.MAKEDIR:
                    case FTPfunction.RENAME:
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
            catch (WebException)
            {
                throw;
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

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public string[] ExecuteFtpFunction(Enum inEnum, bool bWildCard, string filename = "", string path = "")
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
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
            FTPfunction eFunction = (FTPfunction)inEnum;
            string uri;
            switch (eFunction)
            {
                case FTPfunction.DETAILEDLIST:
                    {
                        uri = String.Format("ftp://{0}/{1}/", FtpSite, FtpPath);
                        reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(uri));
                        reqFTP.Credentials = new NetworkCredential(FtpLogin, FtpPass);
                        reqFTP.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
                        break;
                    }
                case FTPfunction.FILELIST:
                    {
                        if (bWildCard)
                        {
                            string WildCard = filename;
                            uri = String.Format("ftp://{0}/{1}/{2}", FtpSite, FtpPath, WildCard);
                            reqFTP = WebRequest.Create(uri) as FtpWebRequest;
                        }
                        else
                        {
                            uri = String.Format("ftp://{0}/{1}/", FtpSite, FtpPath);
                            reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(uri));
                        }
                        reqFTP.Credentials = new NetworkCredential(FtpLogin, FtpPass);
                        reqFTP.Method = WebRequestMethods.Ftp.ListDirectory;                        //Specify we're listing a directory
                        reqFTP.UseBinary = true;
                        break;
                    }
            }

            if (reqFTP == null)
            {
#pragma warning disable S1168 // Empty arrays and collections should be returned instead of null
                return null;
#pragma warning restore S1168 // Empty arrays and collections should be returned instead of null
            }

            try
            {
                if (bWildCard)
                {
                    using (webResponse = (FtpWebResponse)reqFTP.GetResponse())
                    {
                        responseStream = webResponse.GetResponseStream();

                        while ((ch = responseStream.ReadByte()) != -1)
                            ReturnStr = $"{ReturnStr}{Convert.ToChar(ch)}";                             //Convert the response to a string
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
            catch (Exception)
            {
                downloadFiles = null;
                return downloadFiles;
            }
            finally
            {
                reader?.Close();
                response?.Close();
                webResponse?.Close();
                responseStream?.Close();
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