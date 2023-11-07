namespace Claims.FileStorage
{
    using Amazon;
    using Amazon.S3;
    using Amazon.S3.Model;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Data;
    using System.IO;
    using System.Text;
    using System.Threading.Tasks;

    public class FileStorageManager
    {
        private readonly string m_sDestinationStoragePath;
        private readonly string sRegion;
        private readonly int m_iClientId;
        public FileStorageType FileStorageType { get; set; }

        public FileStorageManager(FileStorageType p_iStorageType, string p_sDestinationStoragePath, int p_iClientId, UserLogin userlogin)
        {
            FileStorageType = p_iStorageType;
            m_sDestinationStoragePath = p_sDestinationStoragePath;
            m_iClientId = p_iClientId;
            sRegion = userlogin.Configuration.GetValue<string>("Region");
        }

        public async Task<int> StoreFile(string p_sSourceFileName, string p_sDestinationFileName)
        {
            int iReturnValue;
            string sPathOnly = "";
            string sFNOnly = "";

            try
            {
                if (string.IsNullOrEmpty(p_sSourceFileName))
                    throw new InvalidValueException
                        (Globalization.GetString("FileStorageManager.StoreFile.SourceFileNotSpecified", m_iClientId));

                if (string.IsNullOrEmpty(p_sDestinationFileName))
                    throw new InvalidValueException
                        (Globalization.GetString("FileStorageManager.StoreFile.DestinationFileNotSpecified", m_iClientId));

                // If the file to be copied in the File Store does not exist
                // Raise error
                if (!File.Exists(p_sSourceFileName))
                    throw new FileInputOutputException
                        (Globalization.GetString("FileStorageManager.StoreFile.SourceFileNotExist", m_iClientId));

                this.ParseFilePath(p_sDestinationFileName, ref sPathOnly, ref sFNOnly);

                switch (FileStorageType)
                {
                    case FileStorageType.S3BucketStorage:
                        IAmazonS3 client;
                        using (client = new AmazonS3Client(RegionEndpoint.GetBySystemName(sRegion)))
                        {
                            try
                            {
                                S3Bucket objS3bk = new ()
                                {
                                    BucketName = m_sDestinationStoragePath,
                                };
                                ListBucketsResponse response = await client.ListBucketsAsync();
                                if (response.Buckets.Contains(objS3bk))
                                {
                                    PutBucketRequest request = new ()
                                    {
                                        BucketName = m_sDestinationStoragePath,
                                    };
                                    await client.PutBucketAsync(request);
                                }
                                PutObjectRequest objrequest = new ()
                                {
                                    BucketName = m_sDestinationStoragePath,
                                    Key = "Attachments/" + sFNOnly
                                };
                                MemoryStream ms = new ();
                                using (FileStream file = new (p_sSourceFileName, FileMode.Open, FileAccess.Read))
                                {
                                    byte[] bytes = new byte[file.Length];
                                    file.Read(bytes, 0, (int)file.Length);
                                    ms.Write(bytes, 0, (int)file.Length);
                                }
                                objrequest.InputStream = ms;
                                _ = await client.PutObjectAsync(objrequest);
                            }
                            catch (AmazonS3Exception exception)
                            {
                                throw new FileInputOutputException
                                (Globalization.GetString("FileStorageManager.StoreFile.DestinationPathNotExist", m_iClientId), exception);
                            }
                        }
                        break;
                    case FileStorageType.FileSystemStorage:
                        try
                        {
                            File.Copy(p_sSourceFileName, this.MaterializeFilename(sPathOnly, sFNOnly), true);
                        }
                        catch (System.IO.DirectoryNotFoundException p_objException)
                        {
                            throw new FileInputOutputException
                                (Globalization.GetString("FileStorageManager.StoreFile.DestinationPathNotExist", m_iClientId), p_objException);
                        }
                        break;
                    case FileStorageType.DatabaseStorage:
                        ValidateDestinationStoragePath();
                        int iFileId = this.GetNextUID("DOCUMENT_STORAGE");
                        StringBuilder sbSql = new ();
                        sbSql.Remove(0, sbSql.Length);
                        sbSql.Append("SELECT STORAGE_ID FROM DOCUMENT_STORAGE WHERE ");
                        sbSql.Append(" UPPER(FILENAME) = UPPER('" + sFNOnly.Replace("'", "''") + "') ");
                        sbSql.Append(" AND DIR_PATH = '" + sPathOnly.Replace("'", "''") + "'");
                        bool bUpdate = false;
                        DbReader objReader;
                        using (objReader = DbFactory.GetDbReader(m_sDestinationStoragePath, sbSql.ToString()))
                        {
                            if (objReader.Read())
                                bUpdate = true;
                        }

                        DbWriter objWriter = DbFactory.GetDbWriter(m_sDestinationStoragePath);
                        objWriter.Tables.Add("DOCUMENT_STORAGE");
                        objWriter.Fields.Add("STORAGE_ID", iFileId);
                        objWriter.Fields.Add("FILENAME", sFNOnly);
                        objWriter.Fields.Add("DIR_PATH", sPathOnly);
                        objWriter.Fields.Add("STORE_TYPE", 0);
                        objWriter.Fields.Add("DOC_BLOB", this.FileAsByteArray(p_sSourceFileName));

                        if (bUpdate)
                            objWriter.Where.Add(" FILENAME='" + sFNOnly.Replace("'", "''")
                                + "' AND DIR_PATH = '" + sPathOnly.Replace("'", "''") + "'");

                        objWriter.Execute();
                        objWriter.Reset(true);
                        break;
                }

                iReturnValue = 1;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.StoreFile.Error", m_iClientId), p_objException);
            }
            return iReturnValue;
        }

        private void ParseFilePath(string p_sFilePath, ref string p_sPath, ref string p_sFileName)
        {
            int iPosition;
            try
            {
                iPosition = p_sFilePath.LastIndexOf(@"\");
                if (iPosition == -1)
                {
                    p_sFileName = p_sFilePath;
                    p_sPath = @"\";
                }
                else
                {
                    p_sFileName = p_sFilePath.Substring(iPosition + 1);
                    p_sPath = p_sFilePath.Substring(0, iPosition);

                    // Make sure path has \ in front of it. No relative pathing allowed.
                    if (!p_sPath.StartsWith('\\'))
                        p_sPath = @"\" + p_sPath;
                    // Strip off trailing \
                    if (iPosition != 0 && p_sPath.EndsWith('\\'))
                        p_sPath = p_sPath.Substring(0, p_sPath.Length - 1);
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.ParseFilePath.Error", m_iClientId), p_objException);
            }
        }
        /// <summary>
        /// ValidateDestinationStoragePath.
        /// </summary>
        private void ValidateDestinationStoragePath()
        {
            if ((m_sDestinationStoragePath == null) || (m_sDestinationStoragePath.Trim() == ""))
            {
                throw new InvalidValueException
                    (Globalization.GetString("FileStorageManager.DeleteFile.DestPathNotSpecified", m_iClientId));
            }
        }

        public int GetNextUID(string p_sTableName)
        {
            int iNextUID = 0;
            int iRows = 0;
            int iCollisionRetryCount = 0;
            int iErrRetryCount = 0;
            const int COLLISION_RETRY_COUNT = 1000;
            const int ERROR_RETRY_COUNT = 5;
            try
            {
                ValidateDestinationStoragePath();
                DbConnection objConn;
                using (objConn = DbFactory.GetDbConnection(m_sDestinationStoragePath))
                {
                    StringBuilder sbSql = new ();
                    do
                    {
                        if (objConn is not null && objConn.State != ConnectionState.Open)
                        {
                            objConn.Open();

                            sbSql.Remove(0, sbSql.Length);
                            sbSql.Append("SELECT NEXT_UNIQUE_ID FROM DOCSTORE_IDS WHERE ");
                            sbSql.Append(" SYSTEM_TABLE_NAME = '" + p_sTableName + "'");
                            DbReader objReader;
                            using (objReader = objConn.ExecuteReader(sbSql.ToString()))
                            {
                                CheckIfReader(true, "FileStorageManager.GetNextUID.NoSuchTable");
                                iNextUID = Conversion.ConvertObjToInt(objReader?.GetValue("NEXT_UNIQUE_ID"), m_iClientId);
                            }

                            int iOrigUID = iNextUID;
                            iNextUID = IncrementNextUID(iOrigUID, iNextUID);
                            try
                            {
                                iRows = UpdateStorageNextUniqueId(objConn, p_sTableName, iNextUID, sbSql, iOrigUID);
                            }
                            catch (Exception p_objException)
                            {
                                iErrRetryCount++;
                                ErrorRetryCount(iErrRetryCount, ERROR_RETRY_COUNT, p_objException);
                            }
                        }

                        if (iRows == 1)
                        {
                            return iNextUID - 1;
                        }
                        else
                            iCollisionRetryCount++;

                    } while ((iErrRetryCount < ERROR_RETRY_COUNT) && (iCollisionRetryCount < COLLISION_RETRY_COUNT));
                    CollisionTimeout(iCollisionRetryCount, COLLISION_RETRY_COUNT);

                    return 0;
                }
            }
            catch (InvalidValueException)
            {
                throw;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.GetNextUID.Error", m_iClientId), p_objException);
            }
        }

        private static int UpdateStorageNextUniqueId(DbConnection objConn, string p_sTableName, int iNextUID, StringBuilder sbSql, int iOrigUID)
        {
            sbSql.Remove(0, sbSql.Length);
            sbSql.Append("UPDATE DOCSTORE_IDS SET NEXT_UNIQUE_ID = " + iNextUID);
            sbSql.Append(" WHERE SYSTEM_TABLE_NAME = '" + p_sTableName + "'");
            if (iOrigUID != 0)
            {
                sbSql.Append(" AND NEXT_UNIQUE_ID = " + iOrigUID);
            }

            return objConn.ExecuteNonQuery(sbSql.ToString());
        }

        private void ErrorRetryCount(int errRetryCount, int rtyCount, Exception p_objException)
        {
            if (errRetryCount >= rtyCount)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.GetNextUID.ErrorModifyingDB", m_iClientId), p_objException);
            }
        }
        private static int IncrementNextUID(int iOrigUID, int iNextUID) => iOrigUID != default ? iNextUID + 1 : 2;

        private void CollisionTimeout(int collisionRetryCount, int colRetryCnt)
        {
            if (collisionRetryCount >= colRetryCnt)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.GetNextUID.CollisionTimeout", m_iClientId));
            }
        }
        private void CheckIfReader(bool isThrowEx, string errorMsgContent)
        {
            if (isThrowEx)
            {
                throw new RMAppException
                                    (Globalization.GetString(errorMsgContent, m_iClientId));
            }
        }

        private byte[] FileAsByteArray(string p_sFileName)
        {
            byte[] arrRet;
            try
            {
                BinaryReader objBReader;
                FileStream objFStream;
                using (objFStream = new FileStream(p_sFileName, FileMode.Open))
                using (objBReader = new BinaryReader(objFStream))
                    arrRet = objBReader.ReadBytes((int)objFStream.Length);
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.FileAsByteArray.Error", m_iClientId), p_objException);
            }
            return arrRet;
        }

        private string MaterializeFilename(string p_sPath, string p_sFileName)
        {
            string sRetFileName;
            string sDestPath;
            try
            {
                if ((m_sDestinationStoragePath == null) || (m_sDestinationStoragePath.Trim() == ""))
                    throw new InvalidValueException
                        (Globalization.GetString("FileStorageManager.MaterializeFilename.DestPathNotSpecified", m_iClientId));

                sDestPath = m_sDestinationStoragePath;
                if (sDestPath.EndsWith('\\'))
                    sDestPath = sDestPath[0..^1];

                if (!p_sPath.StartsWith('\\'))
                    p_sPath = @"\" + p_sPath;

                sDestPath += p_sPath;
                if (!sDestPath.EndsWith('\\'))
                    sDestPath += @"\";

                sDestPath += p_sFileName;

                sRetFileName = sDestPath;

                return sRetFileName;
            }
            catch (InvalidValueException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.MaterializeFilename.Error", m_iClientId), p_objException);
            }

        }
    }
}
