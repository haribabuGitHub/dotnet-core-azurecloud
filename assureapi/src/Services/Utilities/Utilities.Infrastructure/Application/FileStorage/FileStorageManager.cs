

using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using Claims.Models;
using System.Threading.Tasks;
using System.Threading;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using DocumentFormat.OpenXml.Office2013.PowerPoint.Roaming;
using Org.BouncyCastle.Asn1.Cmp;

namespace Utilities.Infrastructure.FileStorage
{
    /// <summary>	
    ///	This class contains methods to handle the files that are being kept at the Document Storage.
    ///	Document Storage can either be File System or Database. 
    /// </summary>
    public class FileStorageManager
    {

        #region Member Variables

        /// <summary>
        /// File Storage Type (File System or Database) 
        /// </summary>
        private StorageType m_enmStorageType;

        /// <summary>
        /// Destination Storage Path
        /// </summary>
        private string m_sDestinationStoragePath;
        private int m_iStorageId;
        private int m_iClientId;
        private string sRegion = string.Empty;
        private int nextStorageId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;
        #endregion

        #region Properties

        /// <summary>
        /// Storage Type. If set, it overrides the value set for the application from the configuration file.
        /// </summary>
        public StorageType FileStorageType
        {
            get
            {
                return m_enmStorageType;
            }
            set
            {
                m_enmStorageType = value;
            }
        }

        /// <summary>
        /// Storage Path. If set, it overrides the value set for the application from the configuration file.
        /// </summary>
        public string DestinationStoragePath
        {
            get
            {
                return m_sDestinationStoragePath;
            }
            set
            {
                if (value != null)
                {
                    m_sDestinationStoragePath = value;
                }
                else
                {
                    m_sDestinationStoragePath = string.Empty;
                }
            }
        }
        /// <summary>
		/// This will track updating the stored document in database server. Tanuj
		/// </summary>
		public int StorageId
        {
            get
            {
                return m_iStorageId;
            }
            set
            {
                m_iStorageId = value;
            }
        }

        /// <summary>
        /// DOCUMENT_STORAGE NEXT_UNIQUE_ID 
        /// </summary>
        public int NextStorageId
        {
            get
            {
                return nextStorageId;
            }
            set
            {
                nextStorageId = value;
            }
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Constructor
        /// </summary>
        public FileStorageManager(int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_iClientId = p_iClientId;
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;
            sRegion = configJson.GetValue<string>("Region");
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_iStorageType">Storage Type (File System or Database)</param>
        /// <param name="p_sDestinationStoragePath">Destination storage path. If the storage type is File System then File System path else if the storage type is database then database connection string.</param>
        /// <param name="p_iClientId">Client Id</param>
        /// <param name="configJson">Appsetting Configuration</param>
        /// <param name="ConnectionStringKeys">Connection strings</param>

        public FileStorageManager(StorageType p_iStorageType, string p_sDestinationStoragePath, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_enmStorageType = p_iStorageType;
            m_sDestinationStoragePath = p_sDestinationStoragePath;
            m_iClientId = p_iClientId;
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;
            sRegion = configJson.GetValue<string>("Region");
        }
        #endregion

        public async Task<int> UpdateDocumentFile(byte[] p_objFileContents, string p_sDestinationFileName)
        {
            int iReturnValue = 0;
            string sPathOnly = "";
            string sFNOnly = "";
            int iFileId = 0;
            StringBuilder sbSql = null;
            DbWriter objWriter = null;
            DbReader objReader = null;
            FileStream objFileStream = null;
            BinaryWriter objBinaryWriter = null;
            bool bUpdate = false;

            try
            {
                CheckFileSpecified(p_sDestinationFileName, "FileStorageManager.StoreFile.DestinationFileNotSpecified");
                ValidateNullContent(p_objFileContents);

                this.ParseFilePath(p_sDestinationFileName, ref sPathOnly, ref sFNOnly);
                switch (m_enmStorageType)
                {
                    case StorageType.S3BucketStorage:
                        IAmazonS3 client;
                        using (client = new AmazonS3Client(RegionEndpoint.GetBySystemName(sRegion)))
                        {
                            S3Bucket objS3bk = new S3Bucket();
                            objS3bk.BucketName = m_sDestinationStoragePath;
                            ListBucketsResponse responsebucket = await client.ListBucketsAsync();
                            if (responsebucket.Buckets.Contains(objS3bk))
                            {
                                PutBucketRequest request = new PutBucketRequest();
                                request.BucketName = m_sDestinationStoragePath;
                                await client.PutBucketAsync(request);
                            }

                            try
                            {
                                PutObjectRequest request = new PutObjectRequest()
                                {
                                    BucketName = m_sDestinationStoragePath,
                                    Key = "Attachments/" + p_sDestinationFileName
                                };
                                request.InputStream = new MemoryStream(p_objFileContents);
                                PutObjectResponse response = await client.PutObjectAsync(request);
                            }
                            catch (AmazonS3Exception)
                            {
                            }
                        }
                        break;
                    case StorageType.FileSystemStorage:
                        try
                        {
                            DeleteFileIfExists(sPathOnly, sFNOnly);
                            using (objFileStream = new FileStream(this.MaterializeFilename(sPathOnly, sFNOnly),
                                FileMode.Create))
                            using (objBinaryWriter = new BinaryWriter(objFileStream))
                            {
                                objBinaryWriter.Write(p_objFileContents);
                            }

                        }
                        catch (System.IO.DirectoryNotFoundException p_objException)
                        {
                            throw new FileInputOutputException
                                (Globalization.GetString("FileStorageManager.StoreFile.DestinationPathNotExist", m_iClientId), p_objException);
                        }
                        break;
                    case StorageType.DatabaseStorage:
                        ValidateDestinationStoragePath();

                        iFileId = this.GetNextUID("DOCUMENT_STORAGE");
                        sbSql = new StringBuilder();
                        sbSql.Remove(0, sbSql.Length);
                        sbSql.Append("SELECT STORAGE_ID FROM DOCUMENT_STORAGE WHERE");
                        sbSql.Append(" UPPER(FILENAME) = UPPER('" + sFNOnly.Replace("'", "''") + "')  AND ");
                        sbSql.Append(" DIR_PATH = '" + sPathOnly.Replace("'", "''") + "'");
                        bUpdate = false;
                        using (objReader = DbFactory.GetDbReader(m_sDestinationStoragePath, sbSql.ToString()))
                        {
                            if (objReader.Read())
                                bUpdate = true;
                        }

                        objWriter = DbFactory.GetDbWriter(m_sDestinationStoragePath);
                        objWriter.Tables.Add("DOCUMENT_STORAGE");
                        objWriter.Fields.Add("STORAGE_ID", iFileId);
                        objWriter.Fields.Add("FILENAME", sFNOnly);
                        objWriter.Fields.Add("DIR_PATH", sPathOnly);
                        objWriter.Fields.Add("STORE_TYPE", 0);
                        objWriter.Fields.Add("DOC_BLOB", p_objFileContents);

                        if (bUpdate)
                            objWriter.Where.Add(" FILENAME='" + sFNOnly.Replace("'", "''") +
                                                    "' AND DIR_PATH = '" + sPathOnly.Replace("'", "''") + "'");

                        objWriter.Execute();
                        objWriter.Reset(true);
                        break;
                }

                iReturnValue = 1;
            }
            catch (FileInputOutputException p_objException)
            {
                throw p_objException;
            }
            catch (InvalidValueException p_objException)
            {
                throw p_objException;
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.StoreFile.Error", m_iClientId), p_objException);
            }
            finally
            {
                sbSql = null;
                objWriter = null;
            }
            return iReturnValue;
        }


        #region Public Methods

        /// <summary>
        ///	This method will store specified file in the document storage. It will overwrite any existing file with same name and path in the destination store.
        /// </summary>
        /// <param name="p_sSourceFileName">Fully qualified DOS or UNC path to the file to store</param>
        /// <param name="p_sDestinationFileName">A document storage relative path + filename Examples are \README.DOC, \SMNET\README.DOC, \RDMS\LOSSENGINE\README.DOC, etc.</param>
        /// <returns>1 - Success; 0 - Failure</returns>
        public async Task<int> StoreFile(string p_sSourceFileName, string p_sDestinationFileName)
        {
            int iReturnValue = 0;
            string sPathOnly = "";
            string sFNOnly = "";
            int iFileId = 0;
            StringBuilder sbSql = null;
            DbWriter objWriter = null;
            DbReader objReader = null;
            bool bUpdate = false;

            try
            {
                CheckFileSpecified(p_sSourceFileName, "FileStorageManager.StoreFile.SourceFileNotSpecified");
                CheckFileSpecified(p_sSourceFileName, "FileStorageManager.StoreFile.DestinationFileNotSpecified");
                ValidateFileExistence(p_sSourceFileName);


                this.ParseFilePath(p_sDestinationFileName, ref sPathOnly, ref sFNOnly);

                switch (m_enmStorageType)
                {
                    case StorageType.S3BucketStorage:
                        IAmazonS3 client;
                        using (client = new AmazonS3Client(RegionEndpoint.GetBySystemName(sRegion)))
                        {
                            PutObjectResponse objresponse = null;
                            try
                            {
                                S3Bucket objS3bk = new S3Bucket();
                                objS3bk.BucketName = m_sDestinationStoragePath;
                                ListBucketsResponse response = await client.ListBucketsAsync();
                                if (response.Buckets.Contains(objS3bk))
                                {
                                    PutBucketRequest request = new PutBucketRequest();
                                    request.BucketName = m_sDestinationStoragePath;
                                    await client.PutBucketAsync(request);
                                }
                                PutObjectRequest objrequest = new PutObjectRequest()
                                {
                                    BucketName = m_sDestinationStoragePath,
                                    Key = "Attachments/" + sFNOnly
                                };
                                MemoryStream ms = new MemoryStream();
                                using (FileStream file = new FileStream(p_sSourceFileName, FileMode.Open, FileAccess.Read))
                                {
                                    byte[] bytes = new byte[file.Length];
                                    file.Read(bytes, 0, (int)file.Length);
                                    ms.Write(bytes, 0, (int)file.Length);
                                }
                                objrequest.InputStream = ms;
                                objresponse = await client.PutObjectAsync(objrequest);
                            }
                            catch (AmazonS3Exception)
                            {
                            }
                        }
                        break;
                    case StorageType.FileSystemStorage:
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
                    case StorageType.DatabaseStorage:
                        ValidateDestinationStoragePath();
                        iFileId = this.GetNextUID("DOCUMENT_STORAGE");
                        sbSql = new StringBuilder();
                        sbSql.Remove(0, sbSql.Length);
                        sbSql.Append("SELECT STORAGE_ID FROM DOCUMENT_STORAGE WHERE ");
                        sbSql.Append(" UPPER(FILENAME) = UPPER('" + sFNOnly.Replace("'", "''") + "') ");
                        sbSql.Append(" AND DIR_PATH = '" + sPathOnly.Replace("'", "''") + "'");
                        bUpdate = false;
                        using (objReader = DbFactory.GetDbReader(m_sDestinationStoragePath, sbSql.ToString()))
                        {
                            if (objReader.Read())
                                bUpdate = true;
                        }

                        objWriter = DbFactory.GetDbWriter(m_sDestinationStoragePath);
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
                        this.StorageId = iFileId;
                        break;
                }
                iReturnValue = 1;
            }
            catch (FileInputOutputException p_objException)
            {
                throw p_objException;
            }
            catch (InvalidValueException p_objException)
            {
                throw p_objException;
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.StoreFile.Error", m_iClientId), p_objException);
            }
            return iReturnValue;
        }


        /// <summary>This method will store the binary stream in the document storage. It will overwrite any existing file with same name and path in the destination store.
        /// </summary>
        /// <param name="p_objFileContents">Binary stream to be stored in the document storage</param>
        /// <param name="p_sDestinationFileName">A document storage relative path + filename Examples are \README.DOC, \SMNET\README.DOC, \RDMS\LOSSENGINE\README.DOC, etc.</param>
        /// <returns>1 - Success; 0 - Failure</returns>
        public async Task<int> StoreFile(MemoryStream p_objFileContents, string p_sDestinationFileName)
        {
            int iReturnValue = 0;
            string sPathOnly = "";
            string sFNOnly = "";
            int iFileId = 0;
            StringBuilder sbSql = null;
            DbWriter objWriter = null;
            DbReader objReader = null;
            FileStream objFileStream = null;
            BinaryWriter objBinaryWriter = null;
            bool bUpdate = false;

            try
            {
                CheckFileSpecified(p_sDestinationFileName, "FileStorageManager.StoreFile.DestinationFileNotSpecified");
                ValidateMemoryStream(p_objFileContents, "FileStorageManager.StoreFile.NullContents");
                this.ParseFilePath(p_sDestinationFileName, ref sPathOnly, ref sFNOnly);
                switch (m_enmStorageType)
                {
                    case StorageType.S3BucketStorage:
                        IAmazonS3 client;
                        using (client = new AmazonS3Client(RegionEndpoint.GetBySystemName(sRegion)))
                        {

                            S3Bucket objS3bk = new S3Bucket();
                            objS3bk.BucketName = m_sDestinationStoragePath;
                            ListBucketsResponse responsebucket = await client.ListBucketsAsync();
                            if (responsebucket.Buckets.Contains(objS3bk))
                            {
                                PutBucketRequest request = new PutBucketRequest();
                                request.BucketName = m_sDestinationStoragePath;
                                await client.PutBucketAsync(request);
                            }

                            try
                            {
                                PutObjectRequest request = new PutObjectRequest()
                                {
                                    BucketName = m_sDestinationStoragePath,
                                    Key = "Attachments/" + p_sDestinationFileName
                                };
                                request.InputStream = p_objFileContents;
                                PutObjectResponse response = await client.PutObjectAsync(request);
                            }
                            catch (AmazonS3Exception)
                            {
                            }
                        }
                        break;
                    case StorageType.FileSystemStorage:
                        try
                        {
                            using (objFileStream = new FileStream(this.MaterializeFilename(sPathOnly, sFNOnly),
                                FileMode.Create))
                            using (objBinaryWriter = new BinaryWriter(objFileStream))
                            {
                                objBinaryWriter.Write(p_objFileContents.ToArray());
                                p_objFileContents.Close();
                            }
                        }
                        catch (System.IO.DirectoryNotFoundException p_objException)
                        {
                            throw new FileInputOutputException
                                (Globalization.GetString("FileStorageManager.StoreFile.DestinationPathNotExist", m_iClientId), p_objException);
                        }
                        break;
                    case StorageType.DatabaseStorage:
                        CheckFileSpecified(m_sDestinationStoragePath, "FileStorageManager.StoreFile.DestPathNotSpecified");
                        iFileId = NextStorageId != 0 ? NextStorageId : this.GetNextUID("DOCUMENT_STORAGE");
                        sbSql = new StringBuilder();
                        sbSql.Remove(0, sbSql.Length);
                        sbSql.Append("SELECT STORAGE_ID FROM DOCUMENT_STORAGE WHERE");
                        sbSql.Append(" UPPER(FILENAME) = UPPER('" + sFNOnly.Replace("'", "''") + "') AND ");
                        sbSql.Append(" DIR_PATH = '" + sPathOnly.Replace("'", "''") + "'");
                        bUpdate = false;
                        bUpdate = CheckIfReader(objReader);

                        objWriter = DbFactory.GetDbWriter(m_sDestinationStoragePath);
                        objWriter.Tables.Add("DOCUMENT_STORAGE");
                        objWriter.Fields.Add("STORAGE_ID", iFileId);
                        objWriter.Fields.Add("FILENAME", sFNOnly);
                        objWriter.Fields.Add("DIR_PATH", sPathOnly);
                        objWriter.Fields.Add("STORE_TYPE", 0);
                        objWriter.Fields.Add("DOC_BLOB", p_objFileContents.ToArray());

                        if (bUpdate)
                            objWriter.Where.Add(" FILENAME='" + sFNOnly.Replace("'", "''") +
                                                    "' AND DIR_PATH = '" + sPathOnly.Replace("'", "''") + "'");

                        objWriter.Execute();
                        objWriter.Reset(true);
                        break;
                }

                iReturnValue = 1;
            }
            catch (FileInputOutputException p_objException)
            {
                throw p_objException;
            }
            catch (InvalidValueException p_objException)
            {
                throw p_objException;
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.StoreFile.Error", m_iClientId), p_objException);
            }
            return iReturnValue;
        }

        /// <summary>
        /// This method updates the BLOB stored in database.
        /// </summary>
        /// <param name="p_sSourceFile">file to be dumped.</param>

        public async Task<int> StoreLargeFile(Stream p_objFileContents, string p_sDestinationFileName, string p_sFileSize)
        {
            int iReturnValue = 0;
            string sPathOnly = "";
            string sFNOnly = "";
            int iFileId = 0;
            StringBuilder sbSql = null;
            DbWriter objWriter = null;
            DbReader objReader = null;
            bool bUpdate = false;
            bool bResult = false;
            try
            {
                CheckFileSpecified(p_sDestinationFileName, "FileStorageManager.StoreFile.DestinationFileNotSpecified");
                ValidateStream(p_objFileContents, "FileStorageManager.StoreFile.NullContents");

                this.ParseFilePath(p_sDestinationFileName, ref sPathOnly, ref sFNOnly);

                switch (m_enmStorageType)
                {
                    case StorageType.S3BucketStorage:
                        IAmazonS3 client;
                        using (client = new AmazonS3Client(RegionEndpoint.GetBySystemName(sRegion)))
                        {
                            PutObjectResponse objresponse = null;
                            try
                            {
                                //Check S3 Bucket Exists or not
                                S3Bucket objS3bk = new S3Bucket();
                                objS3bk.BucketName = m_sDestinationStoragePath;
                                ListBucketsResponse response = await client.ListBucketsAsync();
                                if (response.Buckets.Contains(objS3bk))
                                {
                                    PutBucketRequest request = new PutBucketRequest();
                                    request.BucketName = m_sDestinationStoragePath;
                                    await client.PutBucketAsync(request);
                                }
                                // simple object put
                                PutObjectRequest objrequest = new PutObjectRequest()
                                {
                                    BucketName = m_sDestinationStoragePath,
                                    Key = "Attachments/" + p_sDestinationFileName
                                };
                                objrequest.InputStream = p_objFileContents;
                                objrequest.Headers.ContentLength = long.Parse(p_sFileSize);
                                objresponse = await client.PutObjectAsync(objrequest);
                            }
                            catch (AmazonS3Exception)
                            {
                            }
                            bResult = objresponse != null ? true : false;
                        }
                        break;
                    case StorageType.FileSystemStorage:
                        bResult = StoreLargeStream_FileSystem(p_objFileContents, sPathOnly, sFNOnly);
                        break;
                    case StorageType.DatabaseStorage:
                        ValidateDestinationStoragePath();
                        iFileId = this.GetNextUID("DOCUMENT_STORAGE");
                        sbSql = new StringBuilder();
                        sbSql.Remove(0, sbSql.Length);
                        sbSql.Append("SELECT STORAGE_ID FROM DOCUMENT_STORAGE WHERE");
                        sbSql.Append(" UPPER(FILENAME) = UPPER('" + sFNOnly.Replace("'", "''") + "') AND ");
                        sbSql.Append(" DIR_PATH = '" + sPathOnly.Replace("'", "''") + "'");
                        bUpdate = false;
                        using (objReader = DbFactory.GetDbReader(m_sDestinationStoragePath, sbSql.ToString()))
                        {
                            bUpdate = CheckIfReader(objReader);
                        }


                        objWriter = DbFactory.GetDbWriter(m_sDestinationStoragePath);
                        objWriter.Tables.Add("DOCUMENT_STORAGE");
                        objWriter.Fields.Add("STORAGE_ID", iFileId);
                        objWriter.Fields.Add("FILENAME", sFNOnly);
                        objWriter.Fields.Add("DIR_PATH", sPathOnly);
                        objWriter.Fields.Add("STORE_TYPE", 0);

                        if (bUpdate)
                        {
                            objWriter.Where.Add(" FILENAME='" + sFNOnly.Replace("'", "''") +
                                                    "' AND DIR_PATH = '" + sPathOnly.Replace("'", "''") + "'");
                        }

                        objWriter.Execute();
                        objWriter.Reset(true);

                        StoreStream(m_sDestinationStoragePath, p_objFileContents, iFileId, p_sFileSize);
                        break;
                }

                iReturnValue = 1;
            }
            catch (FileInputOutputException p_objException)
            {
                throw p_objException;
            }
            catch (InvalidValueException p_objException)
            {
                throw p_objException;
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw p_objException;
            }
            return iReturnValue;
        }

        private void StoreStream(string destinationStoragePath, Stream p_objFileContents, int fileId, string p_sFileSize)
        {
            string attachSizeWithoutChunk = string.Empty;
            if (DbFactory.IsOracleDatabase(destinationStoragePath))
            {
                StoreLargeStream_Oracle(p_objFileContents, fileId);
            }
            else
            {
                attachSizeWithoutChunk = RMConfigurationManager.GetNameValueSectionSettings("AtachmentSize", connectionStrings.RMXSecurity, m_iClientId, localConfig)["AttachmentSizeWithoutChunk"];

                if (Convert.ToInt32(p_sFileSize) < Convert.ToInt32(attachSizeWithoutChunk))
                {
                    StoreStreamWithChunking_SqlServer(p_objFileContents, fileId, Convert.ToInt32(p_sFileSize));
                }
                else
                {
                    StoreLargeStream_SqlServer(p_objFileContents, fileId);
                }
            }
        }

        public async Task<long> GetFileSize(string p_sDestinationFileName)
        {
            string sPathOnly = "";
            string sFNOnly = "";
            long lFileSize = 0;
            FileStream fStream = null;

            try
            {
                if ((p_sDestinationFileName == null) || (p_sDestinationFileName.Trim() == ""))
                    throw new InvalidValueException
                        (Globalization.GetString("FileStorageManager.StoreFile.DestinationFileNotSpecified", m_iClientId));


                this.ParseFilePath(p_sDestinationFileName, ref sPathOnly, ref sFNOnly);
                switch (m_enmStorageType)
                {
                    case StorageType.S3BucketStorage:
                        IAmazonS3 client;
                        using (client = new AmazonS3Client(RegionEndpoint.GetBySystemName(sRegion)))
                        {

                            try
                            {
                                GetObjectRequest request = new GetObjectRequest()
                                {
                                    BucketName = m_sDestinationStoragePath,
                                    Key = "Attachments/" + p_sDestinationFileName
                                };

                                using (GetObjectResponse response = await client.GetObjectAsync(request))
                                {
                                    lFileSize = response.Headers.ContentLength;
                                }
                            }
                            catch (AmazonS3Exception)
                            {
                            }
                        }
                        break;
                    case StorageType.FileSystemStorage:
                        using (fStream = File.Open(this.MaterializeFilename(sPathOnly, sFNOnly), FileMode.Open))
                            lFileSize = fStream.Length;
                        break;
                    case StorageType.DatabaseStorage:
                        if ((m_sDestinationStoragePath == null) || (m_sDestinationStoragePath.Trim() == ""))
                            throw new InvalidValueException
                                (Globalization.GetString("FileStorageManager.StoreFile.DestPathNotSpecified", m_iClientId));

                        lFileSize = DbFactory.IsOracleDatabase(m_sDestinationStoragePath) == true ? RetrieveFileSize_Oracle(sFNOnly, sPathOnly) : RetrieveFileSize_SqlServer(sFNOnly, sPathOnly);
                        break;
                }
            }
            catch (System.UnauthorizedAccessException p_objException)
            {
                throw new RMAppException
                        (Globalization.GetString("FileStorageManager.GetFileSize.NotHavePermission", m_iClientId), p_objException);
            }
            catch (System.IO.IOException p_objException)
            {
                throw new RMAppException
                        (Globalization.GetString("FileStorageManager.GetFileSize.FileNotExist", m_iClientId), p_objException);
            }
            catch (InvalidValueException p_objException)
            {
                throw p_objException;
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw p_objException;
            }
            return lFileSize;
        }

        private bool StoreLargeStream_Oracle(Stream sourceStream, int pi_StorageId)
        {
            OracleConnection orclCon = null;
            OracleCommand orclCmd = null;
            OracleBlob myLob = null;
            OracleTransaction orclTrans = null;
            String strSQL = string.Empty;
            int offset = 0;
            byte[] b_Buffer = null;
            int BUFFER_LENGTH = 32768;
            BinaryReader b_Reader = null;
            bool bResult = false;
            string connectionString = string.Empty;
            try
            {
                using (b_Reader = new System.IO.BinaryReader(sourceStream))
                {
                    using (orclCon = new OracleConnection(TranslateConnectionStringToNative(m_sDestinationStoragePath)))
                    {
                        orclCon.Open();
                        orclTrans = orclCon.BeginTransaction();
                        using (orclCmd = orclCon.CreateCommand())
                        {
                            orclCmd.Transaction = orclTrans;
                            strSQL = "DECLARE xx BLOB; BEGIN DBMS_LOB.CREATETEMPORARY(xx, false, 0); :TempBLOB := xx; END;";
                            OracleParameter parmData = new OracleParameter();
                            parmData.Direction = ParameterDirection.Output;
                            parmData.OracleDbType = OracleDbType.Blob;
                            parmData.ParameterName = "TempBLOB";
                            orclCmd.Parameters.Add(parmData);
                            orclCmd.CommandText = strSQL;
                            orclCmd.ExecuteNonQuery();
                            myLob = (OracleBlob)orclCmd.Parameters[0].Value;
                            b_Buffer = b_Reader.ReadBytes(BUFFER_LENGTH);

                            while (b_Buffer.Length > 0)
                            {
                                myLob.Write(b_Buffer, offset, b_Buffer.Length);
                                b_Buffer = b_Reader.ReadBytes(BUFFER_LENGTH);
                            }

                            myLob.Write(b_Buffer, offset, b_Buffer.Length);
                            strSQL = "UPDATE DOCUMENT_STORAGE SET DOC_BLOB=:TEXT_Lob WHERE STORAGE_ID=" + pi_StorageId;
                            orclCmd = orclCon.CreateCommand();
                            orclCmd.Transaction = orclTrans;
                            parmData = new OracleParameter();
                            parmData.Direction = ParameterDirection.Input;
                            parmData.OracleDbType = OracleDbType.Blob;
                            parmData.ParameterName = "TEXT_Lob";
                            parmData.Value = myLob;
                            orclCmd.Parameters.Add(parmData);
                            orclCmd.CommandText = strSQL;
                            orclCmd.ExecuteNonQuery();
                        }
                        orclTrans.Commit();
                        bResult = true;
                        return bResult;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private bool StoreLargeStream_SqlServer(Stream sourceStream, int pi_StorageId)
        {
            SqlConnection sqlCon = null;
            SqlCommand sqlCmd = null;
            String strSQL = string.Empty;
            int BUFFER_LENGTH = 12768;
            BinaryReader br = null;
            Byte[] Buffer = null;
            SqlCommand cmdUploadBinary = null;
            SqlParameter OffsetParam = null;
            SqlParameter BytesParam = null;
            bool bResult = false;
            int Offset = 0;
            string connectionString = string.Empty;
            try
            {
                connectionString = m_sDestinationStoragePath.Substring(m_sDestinationStoragePath.IndexOf(';') + 1);
                using (sqlCon = new SqlConnection(connectionString))
                using (sqlCmd = new SqlCommand("SET NOCOUNT ON;UPDATE DOCUMENT_STORAGE SET DOC_BLOB = 0x0 WHERE STORAGE_ID =" + pi_StorageId, sqlCon))
                {
                    sqlCon.Open();
                    sqlCmd.ExecuteNonQuery();
                    using (br = new System.IO.BinaryReader(sourceStream))
                    {
                        Offset = 0;
                        Buffer = br.ReadBytes(BUFFER_LENGTH);
                        cmdUploadBinary = new SqlCommand();
                        cmdUploadBinary.Connection = sqlCon;
                        cmdUploadBinary.CommandTimeout = 6000;
                        cmdUploadBinary.CommandText = "UPDATE DOCUMENT_STORAGE SET DOC_BLOB.write(@Bytes,@Offset," + Buffer.Length + ") WHERE STORAGE_ID =" + pi_StorageId;
                        OffsetParam = cmdUploadBinary.Parameters.Add("@Offset", SqlDbType.Int);
                        OffsetParam.Value = Offset;
                        BytesParam = cmdUploadBinary.Parameters.Add("@Bytes", SqlDbType.Binary, BUFFER_LENGTH);
                        BytesParam.Value = Buffer;

                        while (Buffer.Length > 0)
                        {
                            cmdUploadBinary.ExecuteNonQuery();
                            Offset += Buffer.Length;
                            OffsetParam.Value = Offset;
                            Buffer = br.ReadBytes(BUFFER_LENGTH);
                            BytesParam.Value = Buffer;
                        }
                    }
                    bResult = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return bResult;
        }

        private bool StoreStreamWithChunking_SqlServer(Stream sourceStream, int pi_StorageId, int p_sFileSize)
        {
            DbConnection sqlCon = null;
            DbCommand sqlCmd = null;
            String strSQL = string.Empty;
            int BUFFER_LENGTH = 12768;
            BinaryReader br = null;
            Byte[] Buffer = null;
            int iMaxSizeLimit = 0;
            Byte[] content = null;
            bool bResult = false;
            int Offset = 0;
            string connectionString = string.Empty;
            string attachSizeWithoutChunk = string.Empty;
            try
            {
                connectionString = m_sDestinationStoragePath.Substring(m_sDestinationStoragePath.IndexOf(';') + 1);
                attachSizeWithoutChunk = RMConfigurationManager.GetNameValueSectionSettings("AtachmentSize", connectionStrings.RMXSecurity, m_iClientId, localConfig)["AttachmentSizeWithoutChunk"];
                iMaxSizeLimit = Convert.ToInt32(attachSizeWithoutChunk);
                content = new Byte[p_sFileSize];
                using (sqlCon = DbFactory.GetDbConnection(m_sDestinationStoragePath))
                {
                    sqlCon.Open();
                    sqlCmd = sqlCon.CreateCommand();
                    sqlCmd.CommandType = CommandType.Text;
                    using (br = new System.IO.BinaryReader(sourceStream))
                    {
                        Offset = 0;
                        Buffer = br.ReadBytes(BUFFER_LENGTH);
                        while (Buffer.Length > 0)
                        {
                            Buffer.CopyTo(content, Offset);
                            Offset += Buffer.Length;
                            Buffer = br.ReadBytes(BUFFER_LENGTH);
                            if (Offset > iMaxSizeLimit)
                                throw new Exception("File size exceeds limit Configuration file,so need chunking.");
                        }
                    }
                    sqlCmd.CommandText = "UPDATE DOCUMENT_STORAGE SET DOC_BLOB = @Bytes WHERE STORAGE_ID = " + pi_StorageId;
                    sqlCmd.CommandTimeout = 6000;
                    DbParameter objParam = null;
                    sqlCmd.Parameters.Clear();
                    objParam = sqlCmd.CreateParameter();
                    objParam.Direction = System.Data.ParameterDirection.Input;
                    objParam.ParameterName = "@Bytes";
                    objParam.DbType = DbType.Binary;
                    objParam.Value = content;
                    objParam.Size = Offset;
                    sqlCmd.Parameters.Add(objParam);
                    sqlCmd.ExecuteNonQuery();
                    sqlCmd = null;
                    objParam = null;
                    bResult = true;
                }
            }
            catch (Exception ex)
            {
                throw new RMAppException("Error occurred while storing large file to SQL Server document database.", ex);
            }
            return bResult;
        }

        private bool StoreLargeStream_FileSystem(Stream sourceStream, string p_sPath, string p_sFileName)
        {
            FileStream targetStream = null;
            BinaryWriter objBinaryWriter = null;
            string tempFilename = string.Empty;
            const int BufferLen = 4096;
            byte[] buffer = new byte[BufferLen];
            int count = 0;
            bool bResult = false;
            try
            {
                try
                {
                    targetStream = new FileStream(this.MaterializeFilename(p_sPath, p_sFileName), FileMode.Create);
                }
                catch (System.IO.DirectoryNotFoundException p_objException)
                {
                    throw new FileInputOutputException
                        (Globalization.GetString("FileStorageManager.StoreFile.DestinationPathNotExist", m_iClientId), p_objException);
                }

                using (targetStream)
                {
                    using (objBinaryWriter = new BinaryWriter(targetStream))
                    {
                        buffer = new byte[BufferLen];
                        count = 0;
                        while ((count = sourceStream.Read(buffer, 0, BufferLen)) > 0)
                        {
                            objBinaryWriter.Write(buffer, 0, count);
                            objBinaryWriter.Flush();
                        }
                    }
                }

                bResult = true;
                return bResult;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void UpdateFile(MemoryStream p_sSourceFile)
        {

            DbWriter objWriter = null;
            try
            {
                if (p_sSourceFile == null)
                    throw new InvalidValueException
                        (Globalization.GetString("FileStorageManager.StoreFile.NullContents", m_iClientId));


                if (m_enmStorageType == StorageType.DatabaseStorage)
                {
                    using (objWriter = DbFactory.GetDbWriter(m_sDestinationStoragePath))
                    {
                        objWriter.Tables.Add("DOCUMENT_STORAGE");
                        objWriter.Fields.Add("DOC_BLOB", p_sSourceFile.ToArray());
                        objWriter.Where.Add("STORAGE_ID = " + m_iStorageId.ToString());
                        objWriter.Execute();
                        objWriter.Reset(true);
                    }
                }
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.UpdateFile.Error", m_iClientId), p_objException);
            }
        }

        public async Task<MemoryStream> RetrieveFile(string p_sFileName)
        {
            string sPathOnly = "";
            string sFNOnly = "";
            MemoryStream objFileStream = null;
            DbReader objReader = null;
            StringBuilder sbSQL = null;
            byte[] arrDocBlob = null;
            string sFileName = "";
            try
            {
                ValidateFileName(p_sFileName);
                this.ParseFilePath(p_sFileName, ref sPathOnly, ref sFNOnly);
                switch (m_enmStorageType)
                {
                    case StorageType.S3BucketStorage:
                        IAmazonS3 client;
                        using (client = new AmazonS3Client(RegionEndpoint.GetBySystemName(sRegion)))
                        {
                            try
                            {
                                GetObjectRequest request = new GetObjectRequest()
                                {
                                    BucketName = m_sDestinationStoragePath,
                                    Key = "Attachments/" + p_sFileName
                                };

                                using (GetObjectResponse response = await client.GetObjectAsync(request))
                                {
                                    RMConfigurator objRMconfig = new RMConfigurator(localConfig);
                                    p_sFileName = objRMconfig.TempPath + "\\" + this.MaterializeFilename(sPathOnly, sFNOnly);
                                    if (File.Exists(p_sFileName))
                                    {
                                        File.Delete(p_sFileName);
                                    }
                                    await response.WriteResponseStreamToFileAsync(p_sFileName, false, CancellationToken.None);
                                    FileStream oFileStream = (new System.IO.FileStream(p_sFileName, System.IO.FileMode.Open, System.IO.FileAccess.Read));
                                    objFileStream = StreamToMemory(oFileStream);
                                }
                            }
                            catch (AmazonS3Exception)
                            {
                                throw new FileInputOutputException(Globalization.GetString("FileStorageManager.RetrieveFile.SourceFileNotExist", m_iClientId));
                            }
                        }
                        break;
                    case StorageType.FileSystemStorage:
                        sFileName = this.MaterializeFilename(sPathOnly, sFNOnly);
                        ValidateFileExistence(sFileName, sFNOnly);

                        objFileStream = new MemoryStream(this.FileAsByteArray(sFileName));
                        break;
                    case StorageType.DatabaseStorage:
                        ValidateDestinationStoragePath();

                        sbSQL = new StringBuilder();
                        sbSQL.Remove(0, sbSQL.Length);
                        sbSQL.Append("SELECT DOC_BLOB FROM DOCUMENT_STORAGE WHERE");
                        sbSQL.Append(" UPPER(FILENAME) = UPPER('" + sFNOnly.Replace("'", "''") + "') ");
                        sbSQL.Append(" AND DIR_PATH = '" + sPathOnly.Replace("'", "''") + "'");
                        using (objReader = DbFactory.GetDbReader(m_sDestinationStoragePath, sbSQL.ToString()))
                        {
                            if (objReader.Read())
                            {
                                arrDocBlob = objReader.GetAllBytes("DOC_BLOB");
                                if (arrDocBlob != null)
                                    objFileStream = new MemoryStream(arrDocBlob);
                            }
                            else
                            {
                                throw new FileInputOutputException
                                    (Globalization.GetString("FileStorageManager.RetrieveFile.SourceFileNotExist", m_iClientId));
                            }
                        }
                        break;
                }

                return objFileStream;
            }

            catch (InvalidValueException p_objException)
            {
                throw p_objException;
            }
            catch (FileInputOutputException p_objException)
            {
                throw p_objException;
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.RetrieveFile.Error", m_iClientId), p_objException);
            }
        }

        private void ValidateFileName(string p_sFileName)
        {
            if ((p_sFileName == null) || (p_sFileName.Trim() == ""))
                throw new InvalidValueException
                    (Globalization.GetString("FileStorageManager.RetrieveFile.FileNotSpecified", m_iClientId));
        }
        private void ValidateMemoryStream(MemoryStream p_objFileContents, string errorCodeMessage)
        {
            if (p_objFileContents == null)
                throw new InvalidValueException
                    (Globalization.GetString(errorCodeMessage, m_iClientId));
        }
        private void ValidateStream(Stream p_objFileContents, string errorCodeMessage)
        {
            if (p_objFileContents == null)
                throw new InvalidValueException
                    (Globalization.GetString(errorCodeMessage, m_iClientId));
        }

        private void ValidateFileExistence(string fileName, string fnOnly = null)
        {
            if (!File.Exists(fileName))
            {
                if (!string.IsNullOrEmpty(fnOnly))
                {
                    throw new FileInputOutputException
                        (string.Format(Globalization.GetString("FileStorageManager.RetrieveFile.SourceFileNotExist", m_iClientId), fnOnly));
                }
                else
                {
                    throw new FileInputOutputException
                        (string.Format(Globalization.GetString("FileStorageManager.RetrieveFile.SourceFileNotExist", m_iClientId)));
                }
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

        private void DeleteFileIfExists(string p_sOutputFileName, string sPathOnly, string sFNOnly)
        {
            if ((p_sOutputFileName == null) || (p_sOutputFileName.Length == 0))
            {
                RMConfigurator objRMconfig = new RMConfigurator(localConfig);
                p_sOutputFileName = objRMconfig.TempPath + "\\" + this.MaterializeFilename(sPathOnly, sFNOnly);
            }
            if (File.Exists(p_sOutputFileName))
            {
                File.Delete(p_sOutputFileName);
            }
        }
        private void DeleteFileIfExists(string pathOnly, string fnOnly)
        {
            if (File.Exists(this.MaterializeFilename(pathOnly, fnOnly)))
            {
                File.Delete(this.MaterializeFilename(pathOnly, fnOnly));
            }
        }

        private void CheckFileSpecified(string pathFileName, string errorCodeMessage, string sFNOnly = null)
        {
            if ((pathFileName == null) || (pathFileName.Trim() == ""))
                throw new InvalidValueException
                    (Globalization.GetString(errorCodeMessage, m_iClientId));
            else if (!File.Exists(pathFileName))
            {
                throw new FileInputOutputException
                    (string.Format(Globalization.GetString("FileStorageManager.RetrieveFile.SourceFileNotExist", m_iClientId), sFNOnly));
            }
        }

        private void ValidateNullContent(byte[] objFileContents)
        {
            if (objFileContents == null)
                throw new InvalidValueException
                    (Globalization.GetString("FileStorageManager.StoreFile.NullContents", m_iClientId));
        }
        private MemoryStream StreamToMemory(FileStream fileStream)
        {
            MemoryStream memoryStream = new MemoryStream();
            memoryStream.SetLength(fileStream.Length);
            fileStream.Read(memoryStream.GetBuffer(), 0, (int)fileStream.Length);
            memoryStream.Flush();
            fileStream.Close();
            memoryStream.Close();
            return memoryStream;
        }

        private void FileNotExist(string tempFileDestinationPath)
        {
            if (!File.Exists(tempFileDestinationPath))
                throw new FileInputOutputException("Temp File not generated properly");
        }

        public async Task<FileDetail> RetrieveLargeFile(string p_sFileName, string p_sStreamFilePath)
        {
            string sPathOnly = "";
            string sFNOnly = "";
            FileStream objFileStream = null;
            string sFileName = "";
            string tempFileDestinationPath = string.Empty;
            string completedFileDestinationPath = string.Empty;
            FileDetail objFileDetail = new FileDetail();
            try
            {
                CheckFileSpecified(p_sFileName, "FileStorageManager.RetrieveFile.FileNotSpecified");

                this.ParseFilePath(p_sFileName, ref sPathOnly, ref sFNOnly);
                switch (m_enmStorageType)
                {
                    case StorageType.S3BucketStorage:
                        IAmazonS3 client;
                        using (client = new AmazonS3Client(RegionEndpoint.GetBySystemName(sRegion)))
                        {

                            try
                            {
                                GetObjectRequest request = new GetObjectRequest()
                                {
                                    BucketName = m_sDestinationStoragePath,
                                    Key = "Attachments/" + p_sFileName
                                };

                                using (GetObjectResponse response = await client.GetObjectAsync(request))
                                {
                                    RMConfigurator objRMconfig = new RMConfigurator(localConfig);
                                    sFileName = objRMconfig.TempPath + "\\" + this.MaterializeFilename(sPathOnly, sFNOnly);
                                    if (File.Exists(sFileName))
                                    {
                                        File.Delete(sFileName);
                                    }
                                    await response.WriteResponseStreamToFileAsync(sFileName, false, CancellationToken.None);
                                    objFileStream = new System.IO.FileStream(sFileName, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                                    p_sStreamFilePath = sFileName;
                                }
                            }
                            catch (AmazonS3Exception)
                            {
                                throw new FileInputOutputException(string.Format(Globalization.GetString("FileStorageManager.RetrieveFile.SourceFileNotExist", m_iClientId), sFNOnly));
                            }
                        }
                        break;
                    case StorageType.FileSystemStorage:
                        sFileName = this.MaterializeFilename(sPathOnly, sFNOnly);
                        ValidateFileExistence(sFileName, sFNOnly);
                        p_sStreamFilePath = sFileName;
                        break;
                    case StorageType.DatabaseStorage:
                        CheckFileSpecified(m_sDestinationStoragePath, "FileStorageManager.RetrieveFile.DestPathNotSpecified");

                        if (!System.IO.Directory.Exists(RMConfigurationManager.GetAppSetting(localConfig, "BasePath") + "\\uploadtemp\\"))
                            System.IO.Directory.CreateDirectory(RMConfigurationManager.GetAppSetting(localConfig, "BasePath") + "\\uploadtemp\\");

                        tempFileDestinationPath = RMConfigurationManager.GetAppSetting(localConfig, "BasePath") + "\\uploadtemp\\" + System.Guid.NewGuid().ToString() + "_Temp";

                        if (DbFactory.IsOracleDatabase(m_sDestinationStoragePath))
                        {
                            RetrieveLargeStream_Oracle(sFNOnly, sPathOnly, tempFileDestinationPath);
                        }
                        else
                        {
                            RetrieveLargeStream_SQLServer(sFNOnly, sPathOnly, tempFileDestinationPath);
                        }

                        FileNotExist(tempFileDestinationPath);

                        completedFileDestinationPath = tempFileDestinationPath.Replace("_Temp", "_Completed");
                        File.Move(tempFileDestinationPath, completedFileDestinationPath);
                        objFileStream = new System.IO.FileStream(completedFileDestinationPath, System.IO.FileMode.Open, System.IO.FileAccess.Read);

                        p_sStreamFilePath = completedFileDestinationPath;
                        break;

                }
                objFileDetail.fileContent = objFileStream;
                objFileDetail.filePath = p_sStreamFilePath;
                return objFileDetail;
            }

            catch (InvalidValueException p_objException)
            {
                throw p_objException;
            }
            catch (DirectoryNotFoundException p_objException)
            {
                throw p_objException;
            }
            catch (FileInputOutputException p_objException)
            {
                throw p_objException;
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.RetrieveFile.Error", m_iClientId), p_objException);
            }
        }
        private bool RetrieveLargeStream_Oracle(string ps_FNOnly, string ps_PathOnly, string ps_DestinationPath)
        {
            string connectionString = string.Empty;
            OracleConnection orclCon = null;
            OracleCommand orclCmd = null;
            OracleDataReader orclReader = null;
            OracleBlob myLob = null;
            String strSQL = string.Empty;
            byte[] buffer = null;
            int BUFFER_LENGTH = 32768; // Chunk size.
            FileStream objStream = null;
            bool bResult = false;
            StringBuilder sbSQL = null;
            int actualLength = 0;

            try
            {
                using (orclCon = new OracleConnection(TranslateConnectionStringToNative(m_sDestinationStoragePath)))
                {
                    orclCon.Open();
                    using (orclCmd = orclCon.CreateCommand())
                    {
                        sbSQL = new StringBuilder();
                        sbSQL.Append("SELECT DOC_BLOB FROM DOCUMENT_STORAGE WHERE");
                        sbSQL.Append(" UPPER(FILENAME) = UPPER('" + ps_FNOnly.Replace("'", "''") + "') ");
                        sbSQL.Append(" AND DIR_PATH = '" + ps_PathOnly + "'");
                        orclCmd.CommandText = sbSQL.ToString();
                        using (orclReader = orclCmd.ExecuteReader())
                        {
                            using (objStream = new System.IO.FileStream(ps_DestinationPath, System.IO.FileMode.Create, System.IO.FileAccess.Write))
                            {
                                orclReader.Read();
                                if (!orclReader.HasRows)
                                {
                                    throw new RMAppException(string.Format(Globalization.GetString("FileStorageManager.RetrieveFile.SourceFileNotExist", m_iClientId), ps_FNOnly));
                                }
                                myLob = orclReader.GetOracleBlob(0);
                                buffer = new byte[BUFFER_LENGTH];
                                while ((actualLength = myLob.Read(buffer, 0, buffer.Length)) > 0)
                                {
                                    objStream.Write(buffer, 0, actualLength);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return bResult;
        }

        private bool RetrieveLargeStream_SQLServer(string ps_FNOnly, string ps_PathOnly, string ps_DestinationPath)
        {
            FileStream objStream = null;
            Byte[] objBuffer = null;
            SqlConnection objCon = null;
            int PictureCol = 0;
            int BUFFER_LENGTH = 32768;
            string connectionString = string.Empty;
            SqlCommand cmdGetPointer = null;
            SqlParameter LengthOutParam = null;
            SqlParameter StorageIdOutParam = null;
            SqlCommand cmdReadBinary = null;
            SqlParameter SizeParam = null;
            SqlParameter OffsetParam = null;
            SqlDataReader dr = null;
            int Offset = 0;
            bool bResult = false;
            StringBuilder sbSQL = null;
            try
            {
                connectionString = m_sDestinationStoragePath.Substring(m_sDestinationStoragePath.IndexOf(';') + 1);
                using (objCon = new SqlConnection(connectionString))
                {
                    sbSQL = new StringBuilder();
                    sbSQL.Append("SELECT @StoreId=STORAGE_ID,@Length=DataLength(DOC_BLOB) FROM DOCUMENT_STORAGE WHERE");
                    sbSQL.Append(" UPPER(FILENAME) = UPPER('" + ps_FNOnly.Replace("'", "''") + "') ");
                    sbSQL.Append(" AND DIR_PATH = '" + ps_PathOnly + "'");
                    cmdGetPointer = new SqlCommand(sbSQL.ToString(), objCon);
                    LengthOutParam = cmdGetPointer.Parameters.Add("@Length", SqlDbType.Int);
                    LengthOutParam.Direction = ParameterDirection.Output;
                    StorageIdOutParam = cmdGetPointer.Parameters.Add("@StoreId", SqlDbType.Int);
                    StorageIdOutParam.Direction = ParameterDirection.Output;
                    objCon.Open();
                    cmdGetPointer.ExecuteNonQuery();
                    cmdGetPointer = null;
                    sbSQL.Remove(0, sbSQL.Length);
                    objBuffer = new Byte[BUFFER_LENGTH];
                    using (cmdReadBinary = new SqlCommand("SELECT SUBSTRING(DOCUMENT_STORAGE.DOC_BLOB,@Offset,@Size) as Buff FROM DOCUMENT_STORAGE WHERE STORAGE_ID=" + StorageIdOutParam.Value, objCon))
                    {
                        SizeParam = cmdReadBinary.Parameters.Add("@Size", SqlDbType.Int);
                        OffsetParam = cmdReadBinary.Parameters.Add("@Offset", SqlDbType.Int);
                        using (objStream = new System.IO.FileStream(ps_DestinationPath, System.IO.FileMode.Create, System.IO.FileAccess.Write))
                        {
                            OffsetParam.Value = Offset + 1;

                            do
                            {
                                if (LengthOutParam.Value is DBNull)
                                {
                                    throw new RMAppException(string.Format(Globalization.GetString("FileStorageManager.RetrieveFile.SourceFileNotExist", m_iClientId), ps_FNOnly));
                                }
                                if ((Offset + BUFFER_LENGTH) >= System.Convert.ToInt32(LengthOutParam.Value))
                                    SizeParam.Value = System.Convert.ToInt32(LengthOutParam.Value) - Offset;
                                else SizeParam.Value = BUFFER_LENGTH;

                                using (dr = cmdReadBinary.ExecuteReader(CommandBehavior.SingleResult))
                                {
                                    dr.Read();
                                    dr.GetBytes(PictureCol, 0, objBuffer, 0, System.Convert.ToInt32(SizeParam.Value));
                                }
                                objStream.Write(objBuffer, 0, System.Convert.ToInt32(SizeParam.Value));
                                Offset += BUFFER_LENGTH;
                                OffsetParam.Value = Offset + 1;
                            } while (Offset < System.Convert.ToInt32(LengthOutParam.Value));
                        }
                    }
                }
                bResult = true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return bResult;
        }

        public string TranslateConnectionStringToNative(string sConnectionString)
        {
            string strParsedConnectionString = string.Empty, strProviderConnectionString = string.Empty;
            strParsedConnectionString = RemoveNameValuePair(sConnectionString, "driver");
            string ORCL_REGEX = "(Server=(?<TNS_NAME>[^;]+);Dbq=(?<TNS_NAME>[^;]+);UID=(?<UID>[^;]+);PWD=(?<PWD>[^;]+);)|(DBQ=(?<TNS_NAME>[^;]+);UID=(?<UID>[^;]+);PWD=(?<PWD>[^;]+);)";
            string ORCL_REPLACE_REGEX = "Data Source=${TNS_NAME};User Id=${UID};Password=${PWD};";
            strProviderConnectionString = Regex.Replace(strParsedConnectionString, ORCL_REGEX, ORCL_REPLACE_REGEX, RegexOptions.IgnoreCase);
            return strProviderConnectionString;
        }

        private static string RemoveNameValuePair(string sSource, string sItemName)
        {
            string[] sPairs = sSource.Split(';');
            string[] sPair = null;
            for (int i = 0; i < sPairs.Length; i++)
            {
                sPair = sPairs[i].Split('=');
                if (sPair[0].Trim().Equals(sItemName, StringComparison.OrdinalIgnoreCase))
                    return String.Join(";", sPairs, 0, i) + String.Join(";", sPairs, i + 1, ((sPairs.Length - i) - 1));
            }
            return sSource;
        }

        private long RetrieveFileSize_Oracle(string ps_FNOnly, string ps_PathOnly)
        {
            long lFileSize = 0;
            string connectionString = string.Empty;
            string[] arrConnectionString;
            OracleConnection orclCon = null;
            OracleCommand orclCmd = null;
            OracleDataReader orclReader = null;
            StringBuilder sbSQL = null;

            try
            {
                arrConnectionString = m_sDestinationStoragePath.Split(';');
                for (int item = 0; item < arrConnectionString.GetUpperBound(0); item++)
                {
                    if (arrConnectionString[item] != string.Empty)
                    {
                        if ((arrConnectionString[item].IndexOf("Driver=") == -1) && (arrConnectionString[item].IndexOf("DBQ=") == -1))
                        {
                            connectionString += arrConnectionString[item] + ";";
                        }
                    }
                }

                using (orclCon = new OracleConnection(TranslateConnectionStringToNative(m_sDestinationStoragePath)))
                {
                    orclCon.Open();
                    using (orclCmd = orclCon.CreateCommand())
                    {
                        sbSQL = new StringBuilder();
                        sbSQL.Append("SELECT DBMS_LOB.GETLENGTH(DOC_BLOB) FROM DOCUMENT_STORAGE WHERE");
                        sbSQL.Append(" UPPER(FILENAME) = UPPER(:FNOnly) ");
                        sbSQL.Append(" AND DIR_PATH = :PathOnly");
                        orclCmd.Parameters.Add("FNOnly", ps_FNOnly.Replace("'", "\'"));
                        orclCmd.Parameters.Add("PathOnly", ps_PathOnly);
                        orclCmd.CommandText = sbSQL.ToString();
                        using (orclReader = orclCmd.ExecuteReader())
                        {
                            if (orclReader.Read())
                                lFileSize = orclReader.GetInt64(0);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lFileSize;
        }

        private long RetrieveFileSize_SqlServer(string ps_FNOnly, string ps_PathOnly)
        {
            DbConnection objCon = null;
            string connectionString = string.Empty;
            DbReader docReader = null;
            StringBuilder sbSQL = null;
            long lFileSize = 0;

            try
            {
                using (objCon = DbFactory.GetDbConnection(this.m_sDestinationStoragePath))
                {
                    objCon.Open();
                    sbSQL = new StringBuilder();
                    sbSQL.Append("SELECT DataLength(DOC_BLOB) length FROM DOCUMENT_STORAGE WHERE");
                    sbSQL.Append(" FILENAME = ~FNOnly~");
                    sbSQL.Append(" AND DIR_PATH = ~PathOnly~");
                    Dictionary<string, string> dictParams = new Dictionary<string, string>();
                    dictParams.Add("FNOnly", ps_FNOnly.Replace("'", "\'"));
                    dictParams.Add("PathOnly", ps_PathOnly);
                    using (docReader = DbFactory.ExecuteReader(m_sDestinationStoragePath, sbSQL.ToString(), dictParams))
                    {
                        docReader.Read();
                        lFileSize = (long)docReader.GetValue(0);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lFileSize;
        }


        /// <summary>This method retrieves a file from the document store and stores it in a temporary OS file system file or at the path specified to the method. Temporary file will be created in temporary directory and  will have the name specified in the document store - including its original extension.
        /// </summary>
        /// <param name="p_sFileName">Name of the file to be retrieved from document store (A document storage relative path + filename) Examples are \README.DOC, \SMNET\README.DOC, \RDMS\LOSSENGINE\README.DOC, etc.</param>
        /// <param name="p_sOutputFileName">A UNC or DOS path + filename to write the file to</param>
        /// <returns>Complete UNC or DOS file path (path + filename) of the file requested</returns>
        public async Task<string> RetrieveFile(string p_sFileName, string p_sOutputFileName, string p_sUserName)
        {
            string sFNOnly = "";
            string sPathOnly = "";
            string sRetFileName = "";

            string sTemp = "";
            int iPosition = 0;
            int iRetry = 0;
            const int NO_OF_RETRY = 25;
            string sSQL = string.Empty;
            try
            {
                CheckFileSpecified(p_sFileName, "FileStorageManager.RetrieveFile.FileNotSpecified");

                this.ParseFilePath(p_sFileName, ref sPathOnly, ref sFNOnly);
                switch (m_enmStorageType)
                {
                    case StorageType.S3BucketStorage:
                        IAmazonS3 client;
                        using (client = new AmazonS3Client(RegionEndpoint.GetBySystemName(sRegion)))
                        {
                            try
                            {
                                GetObjectRequest request = new GetObjectRequest()
                                {
                                    BucketName = m_sDestinationStoragePath,
                                    Key = "Attachments/" + p_sFileName
                                };

                                using (GetObjectResponse response = await client.GetObjectAsync(request))
                                {

                                    DeleteFileIfExists(p_sOutputFileName, sPathOnly, sFNOnly);
                                    await response.WriteResponseStreamToFileAsync(p_sOutputFileName, false, CancellationToken.None);
                                    sRetFileName = p_sOutputFileName;
                                }
                            }
                            catch (AmazonS3Exception)
                            {
                                throw new FileInputOutputException(Globalization.GetString("FileStorageManager.RetrieveFile.SourceFileNotExist", m_iClientId));
                            }
                        }
                        break;
                    case StorageType.FileSystemStorage:
                        sRetFileName = this.MaterializeFilename(sPathOnly, sFNOnly);
                        CheckFileSpecified(sRetFileName, "FileStorageManager.RetrieveFile.SourceFileNotExist", sFNOnly);
                        break;
                    case StorageType.DatabaseStorage:
                        if ((m_sDestinationStoragePath == null) || (m_sDestinationStoragePath.Trim() == ""))
                            throw new InvalidValueException
                                (Globalization.GetString("FileStorageManager.RetrieveFile.DestPathNotSpecified", m_iClientId));

                        if ((p_sOutputFileName == null) || (p_sOutputFileName.Length == 0))
                            p_sOutputFileName = Path.GetTempPath() + sFNOnly;

                        if (!Directory.Exists(p_sOutputFileName.Substring(0, p_sOutputFileName.LastIndexOf("\\"))))
                        {
                            throw new FileInputOutputException(Globalization.GetString("FileStorageManager.RetrieveFile.DestinationPathNotExist"));
                        }
                        sRetFileName = RetrieveLargeStream(sFNOnly, sPathOnly, p_sOutputFileName, iRetry, NO_OF_RETRY);


                        break;
                }

                return sRetFileName;
            }
            catch (FileInputOutputException p_objException)
            {
                throw p_objException;
            }
            catch (InvalidValueException p_objException)
            {
                throw p_objException;
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.RetrieveFile.Error", m_iClientId), p_objException);
            }
        }

        /// <summary>This method copies a file from one place in the document storage to another. It will overwrite any existing file with same name and path in the destination store. </summary>
        /// <param name="p_sSourceFileName">File in document storage that which needs to be copied  (document storage relative path + filename).</param>
        /// <param name="p_sDestinationFileName">Name of the file to which contents of the source file are copied </param>
        /// <returns>1 - Success; 0 - Failure</returns>
        public async Task<int> CopyFile(string p_sSourceFileName, string p_sDestinationFileName)
        {
            string sPathOnly = "";
            string sFNOnly = "";
            int iFileId = 0;
            int iReturnValue = 0;
            DbReader objReader = null;
            string sSourceFile = "";
            string sDestFile = "";
            StringBuilder sbSql = null;
            DbWriter objWriter = null;
            try
            {
                CheckFileSpecified(p_sSourceFileName, "FileStorageManager.CopyFile.SourceFileNotSpecified");
                CheckFileSpecified(p_sDestinationFileName, "FileStorageManager.CopyFile.DestinationFileNotSpecified");
                this.ParseFilePath(p_sSourceFileName, ref sPathOnly, ref sFNOnly);

                switch (m_enmStorageType)
                {
                    case StorageType.S3BucketStorage:
                        IAmazonS3 client;
                        using (client = new AmazonS3Client(RegionEndpoint.GetBySystemName(sRegion)))
                        {
                            try
                            {
                                CopyObjectRequest copyrequest = new CopyObjectRequest
                                {
                                    SourceBucket = m_sDestinationStoragePath,
                                    SourceKey = "Attachments/" + p_sSourceFileName,
                                    DestinationBucket = m_sDestinationStoragePath,
                                    DestinationKey = "Attachments/" + p_sDestinationFileName
                                };
                                await client.CopyObjectAsync(copyrequest);
                            }
                            catch (AmazonS3Exception)
                            {
                                throw new FileInputOutputException(Globalization.GetString("FileStorageManager.CopyFile.SourceFileNotFound", m_iClientId));
                            }
                        }
                        break;
                    case StorageType.FileSystemStorage:
                        sSourceFile = this.MaterializeFilename(sPathOnly, sFNOnly);
                        ValidateFileExistence(sSourceFile, "FileStorageManager.CopyFile.SourceFileNotFound");
                        sPathOnly = "";
                        sFNOnly = "";
                        this.ParseFilePath(p_sDestinationFileName, ref sPathOnly, ref sFNOnly);
                        sDestFile = this.MaterializeFilename(sPathOnly, sFNOnly);
                        try
                        {
                            File.Copy(sSourceFile, sDestFile, true);
                        }
                        catch (System.IO.DirectoryNotFoundException p_objException)
                        {
                            throw new FileInputOutputException
                                (Globalization.GetString("FileStorageManager.CopyFile.DestinationPathNotExist", m_iClientId), p_objException);
                        }
                        break;
                    case StorageType.DatabaseStorage:
                        ValidateDestinationStoragePath();

                        iFileId = this.GetNextUID("DOCUMENT_STORAGE");
                        sbSql = new StringBuilder();
                        sbSql.Remove(0, sbSql.Length);
                        sbSql.Append("SELECT STORAGE_ID, FILENAME, DIR_PATH, STORE_TYPE, DOC_BLOB ");
                        sbSql.Append(" FROM DOCUMENT_STORAGE WHERE UPPER(FILENAME) = UPPER('"
                                        + sFNOnly.Replace("'", "''") + "')");
                        sbSql.Append(" AND DIR_PATH = '" + sPathOnly.Replace("'", "''") + "'");

                        using (objReader = DbFactory.GetDbReader(m_sDestinationStoragePath, sbSql.ToString()))
                        {
                            if (objReader.Read())
                            {
                                using (objWriter = DbFactory.GetDbWriter(m_sDestinationStoragePath))
                                {
                                    objWriter.Tables.Add("DOCUMENT_STORAGE");
                                    objWriter.Fields.Add("STORAGE_ID", iFileId);
                                    this.ParseFilePath(p_sDestinationFileName, ref sPathOnly, ref sFNOnly);
                                    objWriter.Fields.Add("FILENAME", sFNOnly);
                                    objWriter.Fields.Add("DIR_PATH", objReader.GetString("DIR_PATH"));
                                    objWriter.Fields.Add("STORE_TYPE", Conversion.ConvertObjToInt(objReader.GetValue("STORE_TYPE"), m_iClientId));
                                    if (objReader.GetAllBytes("DOC_BLOB") != null)
                                        objWriter.Fields.Add("DOC_BLOB", objReader.GetAllBytes("DOC_BLOB"));

                                    objWriter.Execute();
                                    objWriter.Reset(true);
                                }
                            }
                            else
                            {
                                throw new FileInputOutputException
                                    (Globalization.GetString("FileStorageManager.CopyFile.SourceFileNotFound", m_iClientId));
                            }
                        }
                        break;
                }

                iReturnValue = 1;
            }
            catch (InvalidValueException p_objException)
            {
                throw p_objException;
            }
            catch (FileInputOutputException p_objException)
            {
                throw p_objException;
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.CopyFile.Error", m_iClientId), p_objException);
            }
            return iReturnValue;
        }

        /// <summary>
        ///		This method deletes a file from the document storage.
        /// </summary>
        /// <param name="p_sFileName">Name of the file to be deleted (A document storage relative path + filename) 		 Examples are \README.DOC, \SMNET\README.DOC, \RDMS\LOSSENGINE\README.DOC, etc. </param>
        /// <returns>1 - Success; 0 - Failure</returns>
        public async Task<int> DeleteFile(string p_sFileName)
        {
            int iReturnValue = 0;
            string sPathOnly = "";
            string sFNOnly = "";
            string sDeleteFileName = "";
            StringBuilder sbSql = null;
            DbConnection objConn = null;
            int iRowsAffected = 0;
            try
            {
                if ((p_sFileName == null) || (p_sFileName.Trim() == ""))
                    throw new InvalidValueException
                        (Globalization.GetString("FileStorageManager.DeleteFile.FileNotSpecified", m_iClientId));

                this.ParseFilePath(p_sFileName, ref sPathOnly, ref sFNOnly);
                switch (m_enmStorageType)
                {
                    case StorageType.S3BucketStorage:
                        IAmazonS3 client;
                        using (client = new AmazonS3Client(RegionEndpoint.GetBySystemName(sRegion)))
                        {
                            try
                            {
                                DeleteObjectRequest request = new DeleteObjectRequest()
                                {
                                    BucketName = m_sDestinationStoragePath,
                                    Key = "Attachments/" + p_sFileName
                                };

                                DeleteObjectResponse response = await client.DeleteObjectAsync(request);
                            }
                            catch (AmazonS3Exception)
                            {
                            }
                        }
                        break;
                    case StorageType.FileSystemStorage:
                        sDeleteFileName = this.MaterializeFilename(sPathOnly, sFNOnly);
                        if (!File.Exists(sDeleteFileName))
                        {
                            iReturnValue = 1;
                            return iReturnValue;
                        }

                        File.SetAttributes(sDeleteFileName, FileAttributes.Normal);
                        File.Delete(sDeleteFileName);
                        break;
                    case StorageType.DatabaseStorage:
                        ValidateDestinationStoragePath();

                        sbSql = new StringBuilder();
                        sbSql.Remove(0, sbSql.Length);
                        sbSql.Append("DELETE FROM DOCUMENT_STORAGE WHERE");
                        sbSql.Append(" UPPER(FILENAME) = UPPER('" + sFNOnly.Replace("'", "''") + "')");
                        sbSql.Append(" AND DIR_PATH = '" + sPathOnly.Replace("'", "''") + "'");

                        using (objConn = DbFactory.GetDbConnection(m_sDestinationStoragePath))
                        {
                            objConn.Open();
                            iRowsAffected = objConn.ExecuteNonQuery(sbSql.ToString());
                            if (iRowsAffected == 0)
                                throw new FileInputOutputException
                                    (Globalization.GetString("FileStorageManager.DeleteFile.FileNotFound", m_iClientId));
                        }
                        break;
                }

                iReturnValue = 1;
            }
            catch (FileInputOutputException p_objException)
            {
                throw p_objException;
            }
            catch (InvalidValueException p_objException)
            {
                throw p_objException;
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.DeleteFile.Error", m_iClientId), p_objException);
            }
            return iReturnValue;
        }

        /// <summary>
        ///		This method checks if specified file exists in document storage.
        /// </summary>
        /// <param name="p_sFileName">Name of the file whose existence needs to be checked (A document storage relative path+ filename) Examples are \README.DOC, \SMNET\README.DOC, \RDMS\LOSSENGINE\README.DOC, etc.</param>
        /// <param name="p_bFileExist">True - If file exists; False - If file does not exist </param>
        /// <returns>1 - Success; 0 - Failure</returns>
        public async Task<bool> FileExists(string p_sFileName)
        {
            bool bFileExist = false;
            string sPathOnly = "";
            string sFNOnly = "";
            StringBuilder sbSql = null;
            DbReader objReader = null;
            try
            {
                if (string.IsNullOrEmpty(p_sFileName))
                {
                    bFileExist = false;
                    throw new InvalidValueException
                        (Globalization.GetString("FileStorageManager.FileExists.FileNotSpecified", m_iClientId));
                }
                else
                {
                    this.ParseFilePath(p_sFileName, ref sPathOnly, ref sFNOnly);
                    if (sFNOnly.Trim() == "")
                        throw new InvalidValueException
                            (Globalization.GetString("FileStorageManager.FileExists.FileNotSpecified", m_iClientId));

                    switch (m_enmStorageType)
                    {
                        case StorageType.FileSystemStorage:
                            bFileExist = File.Exists(this.MaterializeFilename(sPathOnly, sFNOnly)) == true ? true : false;
                            break;
                        case StorageType.DatabaseStorage:
                            ValidateDestinationStoragePath();
                            sbSql = new StringBuilder();
                            sbSql.Remove(0, sbSql.Length);
                            sbSql.Append("SELECT FILENAME FROM DOCUMENT_STORAGE WHERE ");
                            sbSql.Append(" UPPER(FILENAME) = UPPER('" + sFNOnly.Replace("'", "''") + "') ");
                            using (objReader = DbFactory.GetDbReader(m_sDestinationStoragePath, sbSql.ToString()))
                            {
                                bFileExist = CheckIfReader(objReader);
                            }
                            break;
                        case StorageType.S3BucketStorage:
                            IAmazonS3 client;
                            using (client = new AmazonS3Client(RegionEndpoint.GetBySystemName(sRegion)))
                            {
                                try
                                {
                                    var findrequest = new ListObjectsRequest
                                    {
                                        BucketName = m_sDestinationStoragePath,
                                        Prefix = "Attachments/" + p_sFileName,
                                        MaxKeys = 1
                                    };
                                    var anyresponse = await client.ListObjectsAsync(findrequest, CancellationToken.None);
                                    bFileExist = anyresponse.S3Objects.Any();
                                }
                                catch (AmazonS3Exception)
                                {
                                }
                            }
                            break;
                    }

                }
                return bFileExist;
            }

            catch (InvalidValueException p_objException)
            {
                throw p_objException;
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.FileExists.Error", m_iClientId), p_objException);
            }
        }

        /// <summary>
        ///		This method returns a unique file name based on template file name passed as parameter.
        /// </summary>

        /// <returns>Unique file name (document storage relative path + filename) it will either be original filename if no conflict or the original filename 	with a sequence number (starting at 1) appended to it before the extension.  Examples are \SMNET\README1.DOC, \SMNET\README2.DOC, etc.</returns>
        public async Task<string> GetSafeFileName(string p_sFileName)
        {
            string sSafeFileName = "";
            string sPathOnly = "";
            string sFNOnly = "";
            int iPos = 0;
            string sExtension = "";
            const string DEF_FILENAME = "RMDoc";
            string sNewFileName = "";
            bool bUniqueFile = true;
            try
            {
                if ((p_sFileName == null) || (p_sFileName.Trim() == ""))
                {
                    sSafeFileName = "";
                    throw new InvalidValueException
                        (Globalization.GetString("FileStorageManager.GetSafeFileName.FileNotSpecified", m_iClientId));
                }
                else
                {
                    if (StorageType.S3BucketStorage == m_enmStorageType)
                    {
                        IAmazonS3 client;
                        using (client = new AmazonS3Client(RegionEndpoint.GetBySystemName(sRegion)))
                        {
                            try
                            {
                                var findrequest = new ListObjectsRequest
                                {
                                    BucketName = m_sDestinationStoragePath,
                                    Prefix = "Attachments/" + p_sFileName,
                                    MaxKeys = 1
                                };
                                var anyresponse = await client.ListObjectsAsync(findrequest, CancellationToken.None);
                                bUniqueFile = anyresponse.S3Objects.Any();
                            }
                            catch (AmazonS3Exception)
                            {
                            }
                        }
                        sSafeFileName = UniqueFileName(bUniqueFile, p_sFileName, DEF_FILENAME);
                    }
                    else
                    {
                        sSafeFileName = UniqueFileName(p_sFileName, DEF_FILENAME);
                    }
                }
                return sSafeFileName;
            }
            catch (InvalidValueException p_objException)
            {
                throw p_objException;
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.GetSafeFileName.Error", m_iClientId), p_objException);
            }

        }

        private string UniqueFileName(string p_sFileName, string DEF_FILENAME)
        {
            string sSafeFileName = "";
            string sNewFileName = "";
            string sPathOnly = "";
            string sFNOnly = "";
            int iPos = 0;
            string sExtension = "";
            bool bUniqueFile = this.FileExists(p_sFileName).Result;
            if (!bUniqueFile)
            {
                sSafeFileName = p_sFileName;
            }
            else
            {
                this.ParseFilePath(p_sFileName, ref sPathOnly, ref sFNOnly);
                iPos = sFNOnly.LastIndexOf(".");
                if (iPos > -1)
                {
                    sExtension = sFNOnly.Substring(iPos + 1);
                    sFNOnly = sFNOnly.Substring(0, iPos);
                }
                if (sFNOnly == "")
                {
                    sFNOnly = DEF_FILENAME;
                }
                sNewFileName = sFNOnly + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ((sExtension == "") ? "" : "." + sExtension);
                if (sPathOnly.EndsWith(@"\"))
                {
                    sSafeFileName = sPathOnly + sNewFileName;
                }
                else
                {
                    sSafeFileName = sPathOnly + @"\" + sNewFileName;
                }
            }
            return sSafeFileName;
        }

        private string UniqueFileName(bool bUniqueFile, string p_sFileName, string DEF_FILENAME)
        {

            string sSafeFileName = "";
            string sPathOnly = "";
            string sFNOnly = "";
            int iPos = 0;
            string sExtension = "";
            string sNewFileName = "";

            if (!bUniqueFile)
                sSafeFileName = p_sFileName;
            else
            {
                this.ParseFilePath(p_sFileName, ref sPathOnly, ref sFNOnly);
                iPos = sFNOnly.LastIndexOf(".");
                if (iPos > -1)
                {
                    sExtension = sFNOnly.Substring(iPos + 1);
                    sFNOnly = sFNOnly.Substring(0, iPos);
                }
                if (sFNOnly == "")
                    sFNOnly = DEF_FILENAME;
                sNewFileName = sFNOnly + Conversion.ToDbDateTime(DateTime.Now) + ((sExtension == "") ? "" : "." + sExtension);
                if (sPathOnly.EndsWith(@"\"))
                    sSafeFileName = sPathOnly + sNewFileName;
                else
                    sSafeFileName = sPathOnly + @"\" + sNewFileName;
            }
            return sSafeFileName;
        }

        /// <summary>
        ///		This method generates a statistically unique file name.
        /// </summary>
        /// <param name="p_sFilePath">A document storage relative path, If blank then root path (\) will be assumed.		Examples are \, \SMNET, \RDMS\LOSSENGINE, etc. </param>
        /// <param name="p_sFileExtension">File extension for which unique file name has to be generated. </param>
        /// <param name="p_sUniqueFileName">Unique file name generated with the specified extension.</param>
        /// <returns>1 - Success; 0 - Failure</returns>
        public int GetUniqueFileName(string p_sFilePath, string p_sFileExtension,
                                                            out string p_sUniqueFileName)
        {
            int iReturnValue = 0;
            string sFileName = "";
            bool bUniqueFile = false;
            int iIteration = 0;
            int iCounter = 0;
            string sTempFileName = "";
            Random objRandom = null;
            int iRandomNumber = 0;
            bool bFileExist = false;
            long lTempRandom = 0;
            const int NO_CHARS_IN_FILENAME = 12;
            const int NO_OF_ITERATION = 50000;

            try
            {
                if ((p_sFileExtension == null) || (p_sFileExtension.Trim() == ""))
                    throw new InvalidValueException
                        (Globalization.GetString("FileStorageManager.GetUniqueFileName.FileExtNotSpecified", m_iClientId));

                if ((p_sFilePath == null) || (p_sFilePath.Trim() == ""))
                    p_sFilePath = @"\";

                objRandom = new Random();
                if (!p_sFilePath.EndsWith(@"\"))
                    p_sFilePath += @"\";
                do
                {
                    sTempFileName = "";
                    for (iCounter = 0; iCounter < NO_CHARS_IN_FILENAME; ++iCounter)
                    {
                        iRandomNumber = objRandom.Next();
                        lTempRandom = (long)iRandomNumber * 10;
                        sTempFileName += lTempRandom.ToString().Substring(0, 1);
                    }
                    sFileName = p_sFilePath + sTempFileName.Trim() + "." + p_sFileExtension;
                    bFileExist = this.FileExists(sFileName).Result;
                    if (!bFileExist)
                        bUniqueFile = true;
                    ++iIteration;
                }
                while ((!bUniqueFile) && (iIteration < NO_OF_ITERATION));
                p_sUniqueFileName = bUniqueFile == true ? sFileName : "";
                iReturnValue = 1;
            }
            catch (InvalidValueException p_objException)
            {
                throw p_objException;
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.GetUniqueFileName.Error", m_iClientId), p_objException);
            }
            return iReturnValue;
        }

        public async Task<List<string>> GetFilesFormBucketInvoiceNotices(string bucketName)
        {
            List<string> resultFiles = new List<string>();
            IAmazonS3 client;
            string sPDFFilePath = String.Empty;

            using (client = new AmazonS3Client(RegionEndpoint.GetBySystemName(sRegion)))
            {
                try
                {
                    RMConfigurator objRMconfig = new RMConfigurator(localConfig);
                    sPDFFilePath = RMConfigurator.CombineFilePath(objRMconfig.UserDataPath, "Billing");
                    ListObjectsRequest request = new ListObjectsRequest()
                    {
                        BucketName = bucketName,
                        Prefix = "Attachments/Billing/",
                        Delimiter = "/"
                    };

                    ListObjectsResponse response = await client.ListObjectsAsync(request);

                    foreach (S3Object s3Object in response.S3Objects)
                    {
                        string s3FilePath = s3Object.Key.ToString();
                        string FileName = s3Object.Key.Substring(s3Object.Key.LastIndexOf('/') + 1);

                        if (FileName != "")
                        {
                            GetObjectRequest request1 = new GetObjectRequest();
                            request1.BucketName = bucketName;
                            request1.Key = s3FilePath;
                            GetObjectResponse response1 = await client.GetObjectAsync(request1);
                            await response1.WriteResponseStreamToFileAsync(sPDFFilePath + "\\" + FileName, false, CancellationToken.None);
                            resultFiles.Add(s3Object.Key);
                        }
                    }
                }
                catch (AmazonS3Exception)
                {
                    throw new FileInputOutputException(Globalization.GetString("FileStorageManager.GetFilesFormBucketInvoiceNotices.Error", m_iClientId));
                }
            }
            return resultFiles;
        }
        public async Task<int> StoreFile(string p_sSourceFileName, string p_sDestinationFileName, string p_sModuleType)
        {
            int iReturnValue = 0;
            string sPathOnly = "";
            string sFNOnly = "";
            int iFileId = 0;
            StringBuilder sbSql = null;
            DbWriter objWriter = null;
            DbReader objReader = null;
            bool bUpdate = false;

            try
            {
                CheckFileSpecified(p_sSourceFileName, "FileStorageManager.StoreFile.SourceFileNotSpecified");
                CheckFileSpecified(p_sDestinationFileName, "FileStorageManager.StoreFile.DestinationFileNotSpecified");
                ValidateFileExistence(p_sSourceFileName);
                this.ParseFilePath(p_sDestinationFileName, ref sPathOnly, ref sFNOnly);

                switch (m_enmStorageType)
                {
                    case StorageType.S3BucketStorage:
                        IAmazonS3 client;
                        using (client = new AmazonS3Client(RegionEndpoint.GetBySystemName(sRegion)))
                        {
                            PutObjectResponse objresponse = null;
                            try
                            {
                                S3Bucket objS3bk = new S3Bucket();
                                objS3bk.BucketName = m_sDestinationStoragePath;
                                ListBucketsResponse response = await client.ListBucketsAsync();
                                if (response.Buckets.Contains(objS3bk))
                                {
                                    PutBucketRequest request = new PutBucketRequest();
                                    request.BucketName = m_sDestinationStoragePath;
                                    await client.PutBucketAsync(request);
                                }
                                string sTempKey = string.Empty;
                                if (string.Compare(p_sModuleType, "Invoices") == 0 || string.Compare(p_sModuleType, "Notices") == 0)
                                {
                                    sTempKey = "Attachments/" + "Billing/" + sFNOnly;
                                }

                                PutObjectRequest objrequest = new PutObjectRequest()
                                {
                                    BucketName = m_sDestinationStoragePath,
                                    Key = sTempKey
                                };
                                MemoryStream ms = new MemoryStream();
                                using (FileStream file = new FileStream(p_sSourceFileName, FileMode.Open, FileAccess.Read))
                                {
                                    byte[] bytes = new byte[file.Length];
                                    file.Read(bytes, 0, (int)file.Length);
                                    ms.Write(bytes, 0, (int)file.Length);
                                }
                                objrequest.InputStream = ms;
                                objresponse = await client.PutObjectAsync(objrequest);
                            }
                            catch (AmazonS3Exception)
                            {
                            }
                        }
                        break;
                    case StorageType.DatabaseStorage:
                        ValidateFileExistence(m_sDestinationStoragePath, "FileStorageManager.StoreFile.DestPathNotSpecified");
                        iFileId = this.GetNextUID("DOCUMENT_STORAGE");
                        sbSql = new StringBuilder();
                        sbSql.Remove(0, sbSql.Length);
                        sbSql.Append("SELECT STORAGE_ID FROM DOCUMENT_STORAGE WHERE ");
                        sbSql.Append(" UPPER(FILENAME) = UPPER('" + sFNOnly.Replace("'", "''") + "') ");
                        sbSql.Append(" AND DIR_PATH = '" + sPathOnly.Replace("'", "''") + "'");

                        bUpdate = false;
                        using (objReader = DbFactory.GetDbReader(m_sDestinationStoragePath, sbSql.ToString()))
                        {
                            bUpdate = CheckIfReader(objReader);
                        }
                        using (objWriter = DbFactory.GetDbWriter(m_sDestinationStoragePath))
                        {
                            objWriter.Tables.Add("DOCUMENT_STORAGE");
                            objWriter.Fields.Add("STORAGE_ID", iFileId);
                            objWriter.Fields.Add("FILENAME", sFNOnly);
                            objWriter.Fields.Add("DIR_PATH", sPathOnly);
                            objWriter.Fields.Add("STORE_TYPE", 0);
                            objWriter.Fields.Add("DOC_BLOB", this.FileAsByteArray(p_sSourceFileName));
                            objWriter.Fields.Add("MODULE_TYPE", p_sModuleType);

                            if (bUpdate)
                                objWriter.Where.Add(" FILENAME='" + sFNOnly.Replace("'", "''")
                                    + "' AND DIR_PATH = '" + sPathOnly.Replace("'", "''") + "'");

                            objWriter.Execute();
                            objWriter.Reset(true);
                        }
                        this.StorageId = iFileId;
                        break;
                }

                iReturnValue = 1;
            }
            catch (FileInputOutputException p_objException)
            {
                throw p_objException;
            }
            catch (InvalidValueException p_objException)
            {
                throw p_objException;
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.StoreFile.Error", m_iClientId), p_objException);
            }
            return iReturnValue;
        }

        /// <summary>
        /// CheckIsUpdate.
        /// </summary>
        /// <param name="objReader">objReader.</param>
        /// <returns></returns>
        private bool CheckIfReader(DbReader objReader, bool isThrowEx = false, string errorMsgContent = null)
        {
            if (isThrowEx)
            {
                throw new RMAppException
                                    (Globalization.GetString(errorMsgContent, m_iClientId));
            }
            else if (objReader.Read())
            {
                return true;
            }
            return false;
        }

        private string RetrieveLargeStream(string sFNOnly, string sPathOnly, string p_sOutputFileName, int iRetry, int NO_OF_RETRY)
        {
            bool bError = false;
            string sRetFileName = "";
            string sTemp = string.Empty;
            try
            {
                if (DbFactory.IsOracleDatabase(this.m_sDestinationStoragePath))
                {
                    this.RetrieveLargeStream_Oracle(sFNOnly, sPathOnly, p_sOutputFileName);
                }
                else
                {
                    this.RetrieveLargeStream_SQLServer(sFNOnly, sPathOnly, p_sOutputFileName);
                }
                sRetFileName = p_sOutputFileName;
            }
            catch (System.IO.IOException)
            {
                bError = true;
            }

            if (bError)
            {
                while ((iRetry < NO_OF_RETRY) && (bError))
                {
                    ++iRetry;
                    sTemp = Retrying(p_sOutputFileName, iRetry);
                    try
                    {
                        bError = false;
                        if (DbFactory.IsOracleDatabase(this.m_sDestinationStoragePath))
                        {
                            this.RetrieveLargeStream_Oracle(sFNOnly, sPathOnly, sTemp);
                        }
                        else
                        {
                            this.RetrieveLargeStream_SQLServer(sFNOnly, sPathOnly, sTemp);
                        }
                        sRetFileName = sTemp;
                    }
                    catch (System.IO.IOException)
                    {
                        bError = true;
                    }
                }
            }
            return sRetFileName;


        }

        private string Retrying(string p_sOutputFileName, int iRetry)
        {
            int iPosition = 0;
            string sTemp = p_sOutputFileName;
            iPosition = p_sOutputFileName.LastIndexOf(".");
            if (iPosition > -1)
            {
                sTemp = string.Format("{0}Retry{1}{2}", p_sOutputFileName.Substring(0, iPosition), iRetry, p_sOutputFileName.Substring(iPosition));
            }
            return sTemp;
        }
        #endregion

        #region Private Methods

        /// <summary>
        ///		This method will parse a file path (filename with complete path information) into 
        ///		filename and path. Returned filename will consist of the filename + extension. 		
        /// </summary>		
        /// <param name="p_sFilePath">
        ///		A document storage relative path + filename, 
        ///		Ex- \README.DOC, \SMNET\README.DOC, \RDMS\LOSSENGINE\README.DOC, etc.
        ///	</param>
        /// <param name="p_sPath">
        ///		A document storage relative path, it will always include a leading \.
        ///		It will never include a trailing \ unless it is the root path (\)
        ///		Root path is represented by \.
        ///		Root path will be returned if no path is specified.
        /// </param>
        /// <param name="p_sFileName">
        ///		The raw file name with no path information attached.
        /// </param>		

        private void ParseFilePath(string p_sFilePath, ref string p_sPath, ref string p_sFileName)
        {
            int iPosition = 0;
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
                    if (!p_sPath.StartsWith(@"\"))
                        p_sPath = @"\" + p_sPath;
                    if (iPosition != 0)
                        if (p_sPath.EndsWith(@"\"))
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
        ///		This method takes in path and filename. It constructs the actual UNC filename 
        ///		based on the document path. The path passed in is always relative to the document 
        ///		path set in Security Management System. This function is used only in case 
        ///		the data storage is File System.
        /// </summary>
        /// <param name="p_sPath">
        ///		This is a fully qualified path within the document system.
        ///		This is not a UNC or DOS path. It is implicitly relative to the document system root.
        ///		Examples are \, \SMNET, \RMDOCS, etc.
        ///		This do not include a trailing \ on the path but do include a leading \.
        ///		Use "\" for document to be stored in the root folder 
        ///		(this is how all RISKMASTER doc sys documents are stored currently)
        /// </param>
        /// <param name="p_sFileName">
        ///		Filename + extension
        /// </param>
        /// <returns>
        ///		Returns a full UNC or DOS path for accessing the file using file system functions.
        ///		All paths start with the RISKMASTER document directory and 
        ///		then contain the relative document system path and then the filename.
        /// </returns>
        private string MaterializeFilename(string p_sPath, string p_sFileName)
        {
            string sRetFileName = "";
            string sDestPath = "";
            try
            {
                if ((m_sDestinationStoragePath == null) || (m_sDestinationStoragePath.Trim() == ""))
                    throw new InvalidValueException
                        (Globalization.GetString("FileStorageManager.MaterializeFilename.DestPathNotSpecified", m_iClientId));

                sDestPath = m_sDestinationStoragePath;
                if (sDestPath.EndsWith(@"\"))
                    sDestPath = sDestPath.Substring(0, sDestPath.Length - 1);

                if (!p_sPath.StartsWith(@"\"))
                    p_sPath = @"\" + p_sPath;

                sDestPath = sDestPath + p_sPath;
                if (!sDestPath.EndsWith(@"\"))
                    sDestPath = sDestPath + @"\";

                sDestPath = sDestPath + p_sFileName;

                sRetFileName = sDestPath;

                return sRetFileName;
            }
            catch (InvalidValueException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.MaterializeFilename.Error", m_iClientId), p_objException);
            }

        }

        /// <summary>
        ///		This method retrieves and increments the current unique ids counter for 
        ///		Document Storage table. 		
        /// </summary>
        /// <param name="p_sTableName">
        ///		Document Storage table name
        /// </param>
        /// <returns>Unique Storage Id</returns>
        public int GetNextUID(string p_sTableName)
        {
            StringBuilder sbSql = null;
            int iNextUID = 0;
            int iOrigUID = 0;
            int iRows = 0;
            int iCollisionRetryCount = 0;
            int iErrRetryCount = 0;
            DbConnection objConn = null;
            DbReader objReader = null;
            const int COLLISION_RETRY_COUNT = 1000;
            const int ERROR_RETRY_COUNT = 5;
            try
            {
                ValidateDestinationStoragePath();
                using (objConn = DbFactory.GetDbConnection(m_sDestinationStoragePath))
                {
                    sbSql = new StringBuilder();
                    do
                    {
                        if (objConn != null && objConn.State != ConnectionState.Open)
                        {
                            objConn.Open();
                        }
                        sbSql.Remove(0, sbSql.Length);
                        sbSql.Append("SELECT NEXT_UNIQUE_ID FROM DOCSTORE_IDS WHERE ");
                        sbSql.Append(" SYSTEM_TABLE_NAME = '" + p_sTableName + "'");
                        using (objReader = objConn.ExecuteReader(sbSql.ToString()))
                        {
                            CheckIfReader(objReader, true, "FileStorageManager.GetNextUID.NoSuchTable");
                            iNextUID = Conversion.ConvertObjToInt(objReader.GetValue("NEXT_UNIQUE_ID"), m_iClientId);
                        }
                        iOrigUID = iNextUID;
                        iNextUID = IncrementNextUID(iOrigUID, iNextUID);


                        sbSql.Remove(0, sbSql.Length);
                        sbSql.Append("UPDATE DOCSTORE_IDS SET NEXT_UNIQUE_ID = " + iNextUID);
                        sbSql.Append(" WHERE SYSTEM_TABLE_NAME = '" + p_sTableName + "'");
                        if (iOrigUID != 0)
                            sbSql.Append(" AND NEXT_UNIQUE_ID = " + iOrigUID);

                        try { iRows = objConn.ExecuteNonQuery(sbSql.ToString()); }
                        catch (Exception p_objException)
                        {
                            iErrRetryCount++;
                            ErrorRetryCount(iErrRetryCount, ERROR_RETRY_COUNT, p_objException);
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
            catch (InvalidValueException p_objException)
            {
                throw p_objException;
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.GetNextUID.Error", m_iClientId), p_objException);
            }
        }

        /// <summary>
        ///		This method would convert the contents of the file to the binary stream. 
        /// </summary>
        /// <param name="p_sFileName">
        ///		File Name
        /// </param>
        /// <returns>Binary stream containing file contents</returns>
        private byte[] FileAsByteArray(string p_sFileName)
        {
            byte[] arrRet = null;
            FileStream objFStream = null;
            BinaryReader objBReader = null;
            try
            {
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

        private void ErrorRetryCount(int errRetryCount, int rtyCount, Exception p_objException)
        {
            if (errRetryCount >= rtyCount)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.GetNextUID.ErrorModifyingDB", m_iClientId), p_objException);
            }
        }
        private int IncrementNextUID(int iOrigUID, int iNextUID)
        {
            if (iOrigUID != 0)
                return iNextUID++;
            else
                return 2;
        }

        private void CollisionTimeout(int collisionRetryCount, int colRetryCnt)
        {
            if (collisionRetryCount >= colRetryCnt)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.GetNextUID.CollisionTimeout", m_iClientId));
            }
        }

        #endregion
    }

    #region Enumeration

    /// <summary>
    /// File Storage Type
    /// </summary>
    public enum StorageType : int
    {
        FileSystemStorage = 0,
        DatabaseStorage = 1,
        S3BucketStorage = 2
    }
    #endregion

    public class FileDetail
    {
        public Stream fileContent;
        public string filePath;
    }

}