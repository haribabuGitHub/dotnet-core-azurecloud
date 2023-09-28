namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using CronExpressionDescriptor;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Xml;
    using Utilities.Application.Models.ImportFeeSchedule;


    /// <summary>    
    //Import Schedule Form Implementation
    /// </summary>
    public class BrsImportSchedule
	{

		/// <summary>
		/// File output path
		/// </summary>
		private readonly string m_strBRSSourcePath;

		private readonly string m_strBRSTargetPath;
		public readonly int m_iClientId;

		/// <summary>
		/// Xml document input
		/// </summary>
		private readonly XmlDocument m_objXmlDoc = null;
		private readonly NameValueCollection m_RMUtilSettings = null;

		/// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration localConfig;

		/// <summary>
		/// Connection String List property
		/// </summary>
		private readonly ConnectionStrings connectionStrings;

		///<summary>
		///Static Variable to handle exception in fee import thread.
		///</summary>


		private readonly bool bCloudDeployed = false;
		public readonly string m_sConnStr;
		private readonly bool bIsSucess = false;
		private readonly string m_sUserName;
		private readonly string m_sDataSource;
		public string InpPath { get; set; }
		public string StrBRSSourcePath => m_strBRSSourcePath;
		public string StrBRSTargetPath => m_strBRSTargetPath;
		public XmlDocument ObjXmlDoc => m_objXmlDoc;
		public NameValueCollection RMUtilSettings => m_RMUtilSettings;
		public IConfiguration LocalConfig => localConfig;
		public ConnectionStrings ConnectionStrings => connectionStrings;
		public bool BCloudDeployed => bCloudDeployed;
		public bool BIsSucess => bIsSucess;
		public string SUserName => m_sUserName;

		public string SDataSource => m_sDataSource;

        public UserLogin UserLogin { get; set; }


        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="p_sConnStr">Connection String</param>
        /// <param name="p_objXmlDoc">xml document</param>
        /// <param name="p_userLogin">p_userLogin</param>
        public BrsImportSchedule(string p_sConnStr, XmlDocument p_objXmlDoc, UserLogin p_userLogin)
        {
            localConfig = p_userLogin.Configuration;
            connectionStrings = p_userLogin.ConnectionStrings;
            bCloudDeployed = p_userLogin.Configuration.GetValue<bool>("CloudDeployed");
            m_sConnStr = p_sConnStr;
            m_objXmlDoc = p_objXmlDoc;
            RMConfigurator objRMConfig = new RMConfigurator(p_userLogin.Configuration);
            m_strBRSSourcePath = RMConfigurator.CombineFilePath(objRMConfig.UserDataPath, "BRSSourceFolder");
            m_strBRSTargetPath = RMConfigurator.CombineFilePath(objRMConfig.UserDataPath, "BRSTargetFolder");
            m_iClientId = p_userLogin.ClientId;
            m_RMUtilSettings = RMConfigurationManager.GetNameValueSectionSettings("RMUtilities", m_sConnStr, m_iClientId, p_userLogin.Configuration, p_userLogin.objUser.NlsCode, p_userLogin.AuthToken);
            NameValueCollection m_BRSSettings = RMConfigurationManager.GetNameValueSectionSettings("BillingReviewSystem", m_sConnStr, m_iClientId, p_userLogin.Configuration, p_userLogin.objUser.NlsCode, p_userLogin.AuthToken);
            InpPath = m_BRSSettings["ImportFeeSchedulePath"];
            m_sUserName = p_userLogin.LoginName;
            m_sDataSource = p_userLogin.objRiskmasterDatabase.DataSourceName;
            UserLogin = p_userLogin;
        }

        public XmlDocument UploadFeeScheduleFile()
        {

            bool isXlsxFile;
            string fileName = string.Empty;
            string filePath = string.Empty;
            int feeScheduleTableId = 0;
            ITempFileInterface objFile;
            ImportFeeScheduleModel importFeeScheduleModel = new ImportFeeScheduleModel();
            XmlElement objElm = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='filename']");
            if (objElm != null)
            {
                fileName = objElm.InnerText;
                filePath = Path.Combine(m_strBRSSourcePath, fileName);
            }

            objElm = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='Provider']");
            if (objElm != null)
                importFeeScheduleModel.Provider = objElm.GetAttribute("value");

            objElm = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='FeeScheduleName']");
            if (objElm != null)
                importFeeScheduleModel.FeeScheduleName = objElm.InnerText;

            objElm = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='FeeScheduleType']");
            if (objElm != null)
                importFeeScheduleModel.FeeScheduleType = objElm.GetAttribute("value");

            objElm = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='CptRvu']");
            if (objElm != null)
                importFeeScheduleModel.CptRvu = objElm.InnerText;

            objElm = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='Gpci']");
            if (objElm != null)
                importFeeScheduleModel.Gpci = objElm.InnerText;

            objElm = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='Mods']");
            if (objElm != null)
                importFeeScheduleModel.Mods = objElm.InnerText;

            objElm = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='UploadStatus']");
            if (objElm != null)
                importFeeScheduleModel.UploadStatus = objElm.InnerText;

            objFile = TempFileStorageFactory.CreateInstance(StorageTypeEnumeration.TempStorageType.Database);

            if (File.Exists(filePath))
            {
                byte[] bytes = File.ReadAllBytes(filePath);
                using MemoryStream stream = new MemoryStream(bytes);
                using ZipArchive archive = new ZipArchive(stream);
                isXlsxFile = ExtractFiles(archive);
               
                feeScheduleTableId = CheckDuplicateRecord(importFeeScheduleModel, isXlsxFile);

                Dictionary<string, string> parms = new()
                {
                    { "filename", fileName },
                    { "ConnString", m_sConnStr },
                    { "ModuleName", "" }
                };

                FileStorageOutPut fileStorageOutPut = objFile.Add(parms, bytes);

                if (fileStorageOutPut.RowId > 0)
                {
                    ScheduleTask(fileStorageOutPut.RowId, importFeeScheduleModel, feeScheduleTableId);
                }
            }

            return m_objXmlDoc;
        }

        private int CheckDuplicateRecord(ImportFeeScheduleModel importFeeScheduleModel, bool isxlsxFile)
        {
            int feeScheduleTableId = 0;
            using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, "SELECT TABLE_ID, USER_TABLE_NAME FROM FEE_TABLES WHERE USER_TABLE_NAME='" + importFeeScheduleModel.FeeScheduleName + "'"))
            {
                if (objRdr.Read())
                {
                    feeScheduleTableId = objRdr.GetInt("TABLE_ID");

                    if (!isxlsxFile)
                    {
                        throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportSchedule.DupSched", m_iClientId));   //csingh7 : BRSIssue
                    }
                }
            }
            return feeScheduleTableId;
        }

        /// <summary>
        /// ExtractFiles.
        /// </summary>
        /// <param name="archive">archive.</param>
        /// <param name="subDir">subDir.</param>
        private bool ExtractFiles(ZipArchive archive)
        {
            bool isxlsxFile = false;
            for (int i = 0; i < archive.Entries.Count; i++)
            {
                ZipArchiveEntry entry = archive.Entries[i];
                if (archive.Entries.Count == 1 && entry.Name != null && entry.Name.Contains(".xlsx"))
                {
                    isxlsxFile = true;
                    break;
                }
            }

            return isxlsxFile;
        }

        /// <summary>
        /// SaveFeeSchedule.
        /// </summary>
        /// <param name="importFeeScheduleModel">The importFeeScheduleModel.</param>
        /// <returns>integer</returns>
        private int SaveFeeSchedule(ImportFeeScheduleModel importFeeScheduleModel)
        {
           int iNextUid = Utilities.GetNextUID(m_sConnStr, "FEE_TABLES", m_iClientId);

           string sSQL = "INSERT INTO FEE_TABLES (USER_TABLE_NAME, TABLE_ID,TABLE_TYPE, CALC_TYPE, ODBC_NAME, END_DATE, PRIORITY, UPLOAD_STATUS) VALUES ('" +
                importFeeScheduleModel.FeeScheduleName + "'," + iNextUid + ",1," + importFeeScheduleModel.FeeScheduleType + ",'" + importFeeScheduleModel.FeeScheduleName + "','00000000',1,1)";
            DbFactory.ExecuteNonQuery(m_sConnStr, sSQL);

            return iNextUid;
        }

        private void ScheduleTask(int tempFileRowId, ImportFeeScheduleModel importFeeScheduleModel, int feeScheduleTableId)
        {
            TaskManager objTaskManager;
            string sTMConnectionString;
            string sSql;
            string mdbToXlsxUrl = string.Empty;
            bool isValidToken = false;

            try
            {
                if (feeScheduleTableId <= 0)
                {
                    feeScheduleTableId = SaveFeeSchedule(importFeeScheduleModel);
                }
              
                objTaskManager = new TaskManager(this.UserLogin, m_iClientId, localConfig, connectionStrings);
                ScheduleDetails objSchedule;
                int iTypeId = 0;
                objSchedule = new ScheduleDetails
                {
                    ScheduleState = 1,
                    ScheduleTypeId = 1
                };

                sTMConnectionString = connectionStrings.TaskManagerDataSource;
                sSql = "SELECT TASK_TYPE_ID  FROM TM_TASK_TYPE  WHERE NAME  = 'Import Fee Schedule' ";

                using (DbReader objRdr = DbFactory.ExecuteReader(sTMConnectionString, sSql))
                {
                    if (objRdr.Read())
                    {
                        iTypeId = Conversion.ConvertObjToInt(objRdr[0], m_iClientId);
                    }
                    else
                    {
                        throw new RMAppException(Globalization.GetString("LossCodeMapping.NotFound.Task", m_iClientId));
                    }
                }
                objSchedule.TaskTypeId = iTypeId;
                objSchedule.IntervalTypeId = 0;
                objSchedule.Interval = 0;
                objSchedule.TrigDirectory = "";
                objSchedule.FinalRunDTTM = "";
                objSchedule.TaskName = "Import Fee Schedule";
                objSchedule.Mon = 0;
                objSchedule.Tue = 0;
                objSchedule.Wed = 0;
                objSchedule.Thu = 0;
                objSchedule.Fri = 0;
                objSchedule.Sat = 0;
                objSchedule.Sun = 0;
                objSchedule.Jan = 0;
                objSchedule.Feb = 0;
                objSchedule.Mar = 0;
                objSchedule.Apr = 0;
                objSchedule.May = 0;
                objSchedule.Jun = 0;
                objSchedule.Jul = 0;
                objSchedule.Aug = 0;
                objSchedule.Sep = 0;
                objSchedule.Oct = 0;
                objSchedule.Nov = 0;
                objSchedule.Dec = 0;
                objSchedule.Config = "<Task Name=\"ImportFeeSchedule\" cmdline=\"yes\"><Path>ImportFeeSchedule.exe</Path><Args><arg type=\"datasource\" key=\"datasource\">"
                            + UserLogin.objRiskmasterDatabase.DataSourceName
                            + "</arg><arg type=\"loginname\" key=\"loginname\">"
                            + UserLogin.LoginName
                            + "</arg><arg type=\"tempfilerowid\" key=\"tempfilerowid\">"
                            + Conversion.ConvertObjToStr(tempFileRowId)
                            + "</arg><arg type=\"importfeeSchedule\"  key=\"jobid\">0</arg>"
                            + "<arg type =\"clientid\" key=\"clientid\">"
                            + Conversion.ConvertObjToStr(UserLogin.ClientId)
                            + "</arg>"
                            + "<arg type =\"provider\" key=\"provider\">"
                            + importFeeScheduleModel.Provider
                            + "</arg>"
                            + "<arg type =\"feeschedulename\" key=\"feeschedulename\">"
                            + importFeeScheduleModel.FeeScheduleName
                            + "</arg>"
                            + "<arg type =\"feescheduletype\" key=\"feescheduletype\">"
                            + importFeeScheduleModel.FeeScheduleType
                            + "</arg>"
                            + "<arg type =\"uploadstatus\" key=\"uploadstatus\">"
                            + importFeeScheduleModel.UploadStatus
                            + "</arg>"
                            + "<arg type =\"cptrvu\" key=\"cptrvu\">"
                            + importFeeScheduleModel.CptRvu
                            + "</arg>"
                            + "<arg type =\"gpci\" key=\"gpci\">"
                            + importFeeScheduleModel.Gpci
                            + "</arg>"
                            + "<arg type =\"mods\" key=\"mods\">"
                            + importFeeScheduleModel.Mods
                            + "</arg>"
                            + "<arg type =\"isvalidtoken\" key=\"isvalidtoken\">"
                            + Conversion.ConvertObjToStr(isValidToken)
                            + "</arg>"
                            + "<arg type =\"targetdir\" key=\"targetdir\">"
                            + importFeeScheduleModel.TargetDir
                            + "</arg>"
                            + "<arg type =\"mdbtoxlsxurl\" key=\"mdbtoxlsxurl\">"
                            + mdbToXlsxUrl
                            + "</arg>"
                            + "<arg type =\"feeschtableid\" key=\"feeschtableid\">"
                            + Conversion.ConvertObjToStr(feeScheduleTableId)
                            + "</arg>"
                            + "</Args></Task>";

                #region Duplicacy check

                int iAlreadyScheduledCount = 0;
                Regex regex = new Regex(@"^(?<start>.*){(?<driver>Oracle.*)}(?<end>.*)$", RegexOptions.IgnoreCase);
                sSql = regex.Match(sTMConnectionString).Success
                    ? $"SELECT COUNT(*) FROM TM_SCHEDULE WHERE TO_CHAR(LOWER(CONFIG)) = TO_CHAR(LOWER('{objSchedule.Config}'))" //for Oracle db
                    : $"SELECT COUNT(*) FROM TM_SCHEDULE WHERE LOWER(CONFIG) = LOWER('{objSchedule.Config}')"; //for sql serevr db

                iAlreadyScheduledCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(sTMConnectionString, sSql), m_iClientId);
                
                #endregion

                if (iAlreadyScheduledCount <= 0)
                {
                    DateTime date;
                    string dateTime = $"{Conversion.GetOverRideDate(this.m_iClientId, this.localConfig, this.connectionStrings).ToShortDateString()} {Conversion.GetOverRideDate(this.m_iClientId, this.localConfig, this.connectionStrings).ToShortTimeString()}";
                    date = Convert.ToDateTime(dateTime);
                    objSchedule.NextRunDTTM = date.ToString("yyyyMMddHHmmss");
                    objSchedule.DayOfMonth = 0;
                    string cronExpression = $"0 {date.Minute} {date.Hour} {date.Day} {date.Month} ? {date.Year}";
                    objSchedule.CronExpression = cronExpression;
                    objSchedule.CronDescription = ExpressionDescriptor.GetDescription(cronExpression);

                    objTaskManager.SaveSettings(objSchedule);
                    foreach (var fileReturned in Directory.GetFiles(m_strBRSSourcePath).Where(fileReturned => File.Exists(fileReturned)))
                    {
                        File.Delete(fileReturned);
                    }
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new RMAppException(Globalization.GetString("LossCodeMapping.TaskScheduler.Exception", m_iClientId), e);
            }
        }

        /// <summary>
        /// DeleteFiles
        /// Function to delete files that are present in the BRSSourceFolderPath.
        /// </summary>
        public void DeleteFiles()
        {
            //Start by mbegum6 for RMA-48909
            string sSQL;
            if (bCloudDeployed)
            {
                sSQL = "DELETE FROM  TEMP_DOCUMENT_STORAGE WHERE FILENAME LIKE '%.DBF'";
                DbFactory.ExecuteNonQuery(m_sConnStr, sSQL);
            }

            foreach (var fileReturned in Directory.GetFiles(m_strBRSSourcePath).Where(fileReturned => File.Exists(fileReturned)))
            {
                File.Delete(fileReturned);
            }
        }

    }
}