using Claims.Cache;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.FileStorage;
using Claims.Models;
using Claims.Security;
using DbfDataReader;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Office.Interop.Access.Dao;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using Field = Microsoft.Office.Interop.Access.Dao.Field;

namespace Claims.Scheduler.ImportFeeSchedule
{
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
        private readonly bool bCloudDeployed;
        public readonly string m_sConnStr;
        private readonly string m_sUserName;
        private readonly string m_sDataSource;
        private readonly bool isLinux;
        public string StrBRSTargetPath => m_strBRSTargetPath;
        public UserLogin UserLogin { get; set; }
        private readonly ILogger m_logger;

        /// <summary>
        /// Dao Workspace variable
        /// </summary>
        readonly Workspace m_objWs;

        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="p_sConnStr">Connection String</param>
        /// <param name="p_objXmlDoc">xml document</param>
        /// <param name="p_userLogin">p_userLogin</param>
        public BrsImportSchedule(UserLogin p_userLogin, string folderName, ILogger logger)
        {
            this.m_logger = logger;
            this.UserLogin = p_userLogin;
            m_logger.LogInformation("start constructor BrsImportSchedule");
            localConfig = p_userLogin.Configuration;
            connectionStrings = p_userLogin.ConnectionStrings;
            m_logger.LogInformation("middle constructor BrsImportSchedule");
            bCloudDeployed = p_userLogin.Configuration.GetValue<bool>("CloudDeployed");
            m_sConnStr = p_userLogin.objRiskmasterDatabase.ConnectionString;
            isLinux = Conversion.ConvertStrToBool(RMConfigurationManager.GetAppkeys("UseFeeScheduleLinux", m_sConnStr, this.UserLogin.ClientId, this.UserLogin.Configuration));

            if (!isLinux)
            {
                m_logger.LogError("windows constructor BrsImportSchedule");
                _DBEngine m_objdbEng = new DBEngineClass();
                m_logger.LogError("DBEngineClass");
                m_objWs = m_objdbEng.CreateWorkspace("", "admin", "", WorkspaceTypeEnum.dbUseJet);
                m_logger.LogError("windows end constructor BrsImportSchedule");
            }
            RMConfigurator objRMConfig = new(p_userLogin.Configuration);
            m_logger.LogError("BasePath constructor BrsImportSchedule {BasePath} ", objRMConfig.BasePath);
            m_strBRSSourcePath = Path.Combine(Path.Combine(objRMConfig.BasePath, "userdata"), "BRSClaimScheduleFolder");
            m_strBRSTargetPath = Path.Combine(Path.Combine(objRMConfig.BasePath, "userdata"), "BRSTargetFolder");
            m_strBRSSourcePath = RMConfigurator.CombineFilePath(m_strBRSSourcePath, folderName);
            m_iClientId = p_userLogin.ClientId;
            m_sUserName = p_userLogin.LoginName;
            m_sDataSource = p_userLogin.objRiskmasterDatabase.DataSourceName;
            this.m_logger = logger;
            m_logger.LogError("end constructor BrsImportSchedule");
        }

        public ImportFeeScheduleModel ImportSchedule(ImportFeeScheduleModel importFeeScheduleModel)
        {
            string sSQL;

            try
            {
                if (!String.IsNullOrEmpty(importFeeScheduleModel.UploadStatus) && importFeeScheduleModel.UploadStatus.Equals("1"))
                {
                    //Uploading
                    sSQL = "SELECT USER_TABLE_NAME,TABLE_ID FROM FEE_TABLES WHERE USER_TABLE_NAME='" + importFeeScheduleModel.FeeScheduleName + "'";
                    using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL))
                    {
                        if (objRdr.Read())
                        {
                            if (objRdr.GetInt32("TABLE_ID") > 0)
                            {
                                //Import Sccessful
                                importFeeScheduleModel.StatusMessage = "-1";
                            }
                        }
                        else
                        {
                            //Import failed
                            importFeeScheduleModel.StatusMessage = "0";
                        }
                    }//using
                    return importFeeScheduleModel;
                }

                m_logger.LogError("constructor BrsImportSchedule {m_strBRSSourcePath}", m_strBRSSourcePath);

                if (isLinux)
                {
                    m_logger.LogInformation("Operating System Linux: {isLinux}", isLinux);
                    ImportScheduleThread(importFeeScheduleModel);

                }
                else
                {
                    m_logger.LogInformation("Operating System: {OSPlatform.Windows}", OSPlatform.Windows);
                    ImportScheduleThreadForMDB(importFeeScheduleModel);
                }

                importFeeScheduleModel.StatusMessage = "1";
                return importFeeScheduleModel;
            }
            catch (Exception ex)
            {
                UpdateUploadStatus(importFeeScheduleModel.FeeScheduleTableId, 4);
                m_logger.LogError("Exception Details {Message}", ex.Message);
                throw;
            }

        }

        private void ImportScheduleThread(ImportFeeScheduleModel importFeeScheduleModel)
        {
            bool isxlsxFile = false;

            try
            {
                string sourceDb = m_strBRSSourcePath;
                string targetDir = m_strBRSTargetPath;

                if (!Directory.Exists(targetDir))
                    Directory.CreateDirectory(targetDir);
                if (!Directory.Exists(sourceDb))
                    Directory.CreateDirectory(sourceDb);

                int provider = importFeeScheduleModel.Provider;
                int feeSchedType = importFeeScheduleModel.FeeScheduleType;
                string feeSchedName = importFeeScheduleModel.FeeScheduleName;

                DirectoryInfo objDI = new(sourceDb);

                int iNoOfFiles = GetFileCount(objDI, provider, ref isxlsxFile);

                m_logger.LogInformation("Total Number of files: {iNoOfFiles}", iNoOfFiles);

                if (iNoOfFiles == 0)
                {
                    m_logger.LogError("Import fee schedule file missing");
                    throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportSchedule.MissingDbf", m_iClientId));
                }

                StateModel stateModel = new();

                switch (provider)
                {
                    case 1:
                        stateModel = ImportProviderOne(feeSchedType, sourceDb, feeSchedName, isxlsxFile);
                        break;
                    case 2:
                        if (feeSchedType == 19)
                        {
                            ImportOWCP(importFeeScheduleModel, sourceDb, isxlsxFile);
                        }
                        break;
                }

                UpdateDatabaseAndCleanup(feeSchedName, isxlsxFile, stateModel, feeSchedType, importFeeScheduleModel.FeeScheduleTableId);
            }
            catch (RMAppException p_objEx)
            {
                m_logger.LogError("Exception Details: {Message}", p_objEx.Message);
                throw new RMAppException(p_objEx.Message);
            }
            catch (Exception p_objEx)
            {
                m_logger.LogError("Exception Details: {Message}", p_objEx.Message);
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportSchedule.Err", m_iClientId), p_objEx);
            }
        }

        private static int GetFileCount(DirectoryInfo directoryInfo, int provider, ref bool isxlsxFile)
        {
            int noOfFiles = 0;

            switch (provider)
            {
                case 1: // ingenix/Medicode
                    noOfFiles = directoryInfo.GetFiles("*.DBF").Length;
                    int excelFiles = directoryInfo.GetFiles("*.XLSX").Length;

                    if (excelFiles > 0)
                    {
                        noOfFiles = excelFiles;
                        isxlsxFile = true;
                    }
                    break;

                case 2: // OWCP fee sched enhancement
                    noOfFiles = directoryInfo.GetFiles("*.XLSX").Length;
                    if (noOfFiles == 1)
                    {
                        isxlsxFile = true;
                    }
                    break;
            }

            return noOfFiles;
        }

        private StateModel ImportProviderOne(int feeSchedType, string sourceDb, string feeSchedName, bool isxlsxFile)
        {
            StateModel stateModel = new();

            switch (feeSchedType)
            {
                case 0:
                    ImportUCR94(sourceDb, feeSchedName, isxlsxFile);
                    break;
                case 1:
                    ImportUCR95(sourceDb, feeSchedName, isxlsxFile);
                    break;
                case 2:
                    stateModel = ImportWorkersComp(sourceDb, feeSchedName, isxlsxFile);
                    break;
                case 3:
                    ImportOutpatient(sourceDb, feeSchedName, isxlsxFile);
                    break;
                case 4:
                    ImportHCPCS(sourceDb, feeSchedName, isxlsxFile);
                    break;
                case 7:
                    ImportAnesthesia(sourceDb, feeSchedName, isxlsxFile);
                    break;
                case 8:
                    ImportDental(sourceDb, feeSchedName, isxlsxFile);
                    break;
                case 13:
                    stateModel = ImportWC2000(sourceDb, feeSchedName, isxlsxFile);
                    break;
            }

            return stateModel;
        }

        private void UpdateDatabaseAndCleanup(string feeSchedName, bool isxlsxFile, StateModel stateModel, int feeSchedType, int feeScheduleTableId)
        {
            if (isxlsxFile)
            {
                string sSQL = "UPDATE BRS_FEESCHD SET IS_FEESCH_CONVERT = 1  WHERE FEESCHD_NAME = '" + feeSchedName + "'";
                DbFactory.ExecuteNonQuery(m_sConnStr, sSQL);
            }
            else
            {
                UpdateFeeScheduleTable(feeSchedName, feeSchedType, stateModel, feeScheduleTableId);
            }

            if (Directory.Exists(m_strBRSSourcePath))
            {
                try
                {
                    Directory.Delete(m_strBRSSourcePath, true);
                }
                catch (Exception ex)
                {
                    m_logger.LogError("Exception Details: {Message}", ex.Message);
                    throw;
                }
            }
        }

        private static void SetStateID(string feeSchedName, StateModel stateModel, int iCalcType, LocalCache objCache)
        {
            if (string.IsNullOrEmpty(stateModel.StartDate))
            {
                stateModel.StartDate = DateTime.Now.Year + "0101";
            }

            if (stateModel.StateId == 0 && iCalcType == 3)
            {
                stateModel.StateId = objCache.GetCodeId(feeSchedName[..2].ToUpper(), objCache.GetTableName(46));
            }
        }

        private void UpdateFeeScheduleTable(string feeSchedName, int feeSchedType, StateModel stateModel, int feeScheduleTableId)
        {
            int iCalcType = 0;
            int iUcrPerc = 0;
            int iDefPerc = 0;

            string sSQL = "INSERT INTO BRS_FEESCHD (CALC_TYPE, DB_PATH, FEESCHD_NAME) VALUES" +
                              " (" + feeSchedType + ",'','" + feeSchedName + "')";
            DbFactory.ExecuteNonQuery(m_sConnStr, sSQL);


            sSQL = "SELECT COUNT(*) FROM FEE_TABLES WHERE ODBC_NAME = '" + feeSchedName + "'";
            int iFeeTblCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);

            if (iFeeTblCount == 0)
            {
                if (feeSchedType < 5)
                {
                    iCalcType = feeSchedType != 2 ? 1 : 3;
                }
                else if (feeSchedType > 8)
                {
                    iCalcType = 3;
                }
                else if (feeSchedType == 7)
                {
                    iCalcType = 4;
                }
                else
                {
                    iCalcType = 7;
                }

                LocalCache objCache = new(m_sConnStr, m_iClientId, localConfig, connectionStrings);

                SetStateID(feeSchedName, stateModel, iCalcType, objCache);

                iUcrPerc = (iCalcType == 1) ? 1 : 0;
                iDefPerc = (iCalcType == 1) ? 60 : 0;
            }

            sSQL = "DELETE FROM FEE_TABLES WHERE TABLE_ID=0 AND USER_TABLE_NAME='" + feeSchedName + "'";
            DbFactory.ExecuteNonQuery(m_sConnStr, sSQL);
            sSQL = "UPDATE FEE_TABLES SET " +
                       "START_DATE = '" + stateModel.StartDate + "' " +
            ",CALCULATION_TYPE = '" + iCalcType + "' " +
                       ",STATE = '" + stateModel.StateId + "' " +
                       ",UCR_PERCENTILES = '" + iUcrPerc + "' " +
                       ",DEFAULT_PERCENTILE = '" + iDefPerc + "' " +
                        ",ODBC_NAME = '" + feeSchedName + "' " +
                       "WHERE TABLE_ID =" + feeScheduleTableId;
            DbFactory.ExecuteNonQuery(m_sConnStr, sSQL);
        }

        public StateModel ImportWC2000(string p_sSourceDb, string m_sFeeSchedName, bool isxlsxFile)
        {
            string sStateCode;
            StateModel stateModel = new();
            try
            {
                m_logger.LogInformation("Import WC 2000");
                string sODBCConnectionString = m_sConnStr;
                string feeScheduleName = m_sFeeSchedName.ToUpper()?.Trim()?.Replace(" ", "");
                string fileName = m_sFeeSchedName.ToUpper();

                if (DbFactory.GetDatabaseType(sODBCConnectionString) == eDatabaseType.DBMS_IS_ORACLE)
                {
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKMAS_" + feeScheduleName + " (STATE VARCHAR2(2), STUDYID VARCHAR2(4),EFFDATE VARCHAR2(10), FEEFLAG VARCHAR2(1), PRODCODE VARCHAR2(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKZIP_" + feeScheduleName + " (STUDYID VARCHAR2(4), STATEID VARCHAR2(4),BEGZIP VARCHAR2(5), ENDZIP VARCHAR2(5), GEOZIP VARCHAR2(3), " + "\"DESC\"" + " VARCHAR2(40), PRODCODE VARCHAR2(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKUVA_" + feeScheduleName + " (STUDYID VARCHAR2(4), STATEID VARCHAR2(4), PROC VARCHAR2(7), MODIFIER VARCHAR2(3), TOS VARCHAR2(2), POS VARCHAR2(2), SPECIALTY VARCHAR2(2), UNIQUESUB VARCHAR2(2)," + "\"DESC\"" + " VARCHAR2(255), RVUFEE VARCHAR2(20), FOLLUP VARCHAR2(3), SUBCODE VARCHAR2(3), BYREPORT VARCHAR2(2), STARRED VARCHAR2(1), QUESTION VARCHAR2(1), ASSISTSURG VARCHAR2(1), NOTCOVERED VARCHAR2(2),  " + "\"INDICATOR\"" + " VARCHAR2(2), FREQUENCY VARCHAR2(10), PRODCODE VARCHAR2(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKFCT_" + feeScheduleName + " (STUDYID VARCHAR2(4), STATEID VARCHAR2(4), MODIFIER VARCHAR2(3), TOS VARCHAR2(2), POS VARCHAR2(2), SPECIALTY VARCHAR2(2), UNIQUESUB VARCHAR2(2), BEGPROC VARCHAR2(7), ENDPROC VARCHAR2(7), FACTOR VARCHAR2(8), PRODCODE VARCHAR2(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKMOD_" + feeScheduleName + " (STUDYID VARCHAR2(4), STATEID VARCHAR2(4), BEGPROC VARCHAR2(7), ENDPROC VARCHAR2(7), MODIFIER VARCHAR2(3), " + "\"PERCENT\"" + " VARCHAR2(6), UNIT VARCHAR2(5), PRODCODE VARCHAR2(2))");
                }
                else if (DbFactory.GetDatabaseType(sODBCConnectionString) == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKMAS_" + feeScheduleName + " (STATE VARCHAR(2), STUDYID VARCHAR(4),EFFDATE VARCHAR(10), FEEFLAG VARCHAR(1), PRODCODE VARCHAR(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKZIP_" + feeScheduleName + " (STUDYID VARCHAR(4), STATEID VARCHAR(4),BEGZIP VARCHAR(5), ENDZIP VARCHAR(5), GEOZIP VARCHAR(3),[DESC] VARCHAR(40), PRODCODE VARCHAR(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKUVA_" + feeScheduleName + " (STUDYID VARCHAR(4), STATEID VARCHAR(4), [PROC] VARCHAR(7), MODIFIER VARCHAR(3), TOS VARCHAR(2), POS VARCHAR(2), SPECIALTY VARCHAR(2), UNIQUESUB VARCHAR(2), [DESC] VARCHAR(255), RVUFEE VARCHAR(20), FOLLUP VARCHAR(3), SUBCODE VARCHAR(3), BYREPORT VARCHAR(2), STARRED VARCHAR(1), QUESTION VARCHAR(1), ASSISTSURG VARCHAR(1), NOTCOVERED VARCHAR(2), INDICATOR VARCHAR(2), FREQUENCY VARCHAR(10), PRODCODE VARCHAR(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKFCT_" + feeScheduleName + " (STUDYID VARCHAR(4), STATEID VARCHAR(4), MODIFIER VARCHAR(3), TOS VARCHAR(2), POS VARCHAR(2), SPECIALTY VARCHAR(2),UNIQUESUB VARCHAR(2), BEGPROC VARCHAR(7), ENDPROC VARCHAR(7), FACTOR VARCHAR(8), PRODCODE VARCHAR(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKMOD_" + feeScheduleName + " (STUDYID VARCHAR(4), STATEID VARCHAR(4), BEGPROC VARCHAR(7), ENDPROC VARCHAR(7), MODIFIER VARCHAR(3), [PERCENT] VARCHAR(6), UNIT VARCHAR(5), PRODCODE VARCHAR(2))");
                }

                m_logger.LogInformation("database Table Created");

                List<string> oTableList = new()
                {
                    "WRKMAS",
                    "WRKFCT",
                    "WRKUVA",
                    "WRKZIP",
                    "WRKMOD"
                };
                if (isxlsxFile)
                {
                    ExtractExcelSheetValues(Path.Combine(p_sSourceDb, fileName + ".XLSX"), m_sConnStr, feeScheduleName);
                }
                else
                {
                    CopyFoxproRecords(p_sSourceDb, sODBCConnectionString, oTableList, feeScheduleName, true);
                }

                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_ONE_" + feeScheduleName + " ON WRKUVA_" + feeScheduleName + " (STUDYID, STATEID, " + "\"PROC\"" + ")");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_TWO_" + feeScheduleName + " ON WRKUVA_" + feeScheduleName + " (" + "\"PROC\"" + ")");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_THREE_" + feeScheduleName + " ON WRKZIP_" + feeScheduleName + " (STUDYID, BEGZIP, ENDZIP)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_FOUR_" + feeScheduleName + " ON WRKFCT_" + feeScheduleName + " (STUDYID, STATEID, BEGPROC, ENDPROC, SPECIALTY)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_FIVE_" + feeScheduleName + " ON WRKMOD_" + feeScheduleName + " (STUDYID, STATEID, BEGPROC, ENDPROC, MODIFIER)");

                sStateCode = string.Empty;
                using (DbReader oReader = DbFactory.GetDbReader(sODBCConnectionString, "SELECT * FROM WRKMAS_" + feeScheduleName))
                {
                    if (oReader.Read())
                    {
                        sStateCode = Conversion.ConvertObjToStr(oReader["STATE"])[..2];
                    }
                }
                if (sStateCode.ToUpper() == "NV")
                {
                    GetNVGroupCPTAndAmount(feeScheduleName);
                }

                sStateCode = string.Empty;
                using (DbReader oReader = DbFactory.GetDbReader(sODBCConnectionString, "SELECT * FROM WRKFCT_" + feeScheduleName))
                {
                    if (oReader.Read())
                    {
                        sStateCode = Conversion.ConvertObjToStr(oReader["STATEID"])[..2];
                    }
                }
                if (!string.IsNullOrEmpty(sStateCode))
                {
                    using DbReader oReader = DbFactory.GetDbReader(sODBCConnectionString, string.Format("SELECT * FROM WRKMAS_" + feeScheduleName + " WHERE STATE='{0}'", sStateCode));
                    LocalCache objCache = new(m_sConnStr, this.UserLogin.ClientId, this.UserLogin.Configuration, this.UserLogin.ConnectionStrings);
                    if (oReader.Read())
                    {
                        stateModel.StartDate = Conversion.GetDate(oReader["EFFDATE"].ToString());
                        stateModel.StateId = objCache.GetStateRowID(oReader["STATE"].ToString());
                    }
                }
            }
            catch (Exception p_objEx)
            {
                m_logger.LogError("Exception Details {Message}", p_objEx.Message);
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportWC2000.Err", m_iClientId), p_objEx);
            }


            return stateModel;
        }

        public void ExtractExcelSheetValues(string xlsxFilePath, string m_sConnStr, string feeScheduleName)
        {
            using SpreadsheetDocument spreadSheetDocument = SpreadsheetDocument.Open(xlsxFilePath, false);
            IEnumerable<Sheet> sheets = spreadSheetDocument.WorkbookPart.Workbook.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.Sheets>().Elements<Sheet>();

            foreach (Sheet sheet in sheets)
            {
                System.Data.DataTable dt = new();

                using DbConnection dbConnection = DbFactory.GetDbConnection(m_sConnStr);
                dbConnection.Open();
                DbCommand command = dbConnection.CreateCommand();

                string relationshipId = sheet?.Id?.Value;

                string sheetNameTem = sheet?.Name;
                m_logger.LogInformation("ExtractExcelSheetValues  Sheet Name: {sheetNameTem}", sheetNameTem);

                if (!string.IsNullOrEmpty(relationshipId))
                {
                    WorksheetPart worksheetPart = (WorksheetPart)spreadSheetDocument.WorkbookPart.GetPartById(relationshipId);
                    DocumentFormat.OpenXml.Spreadsheet.Worksheet workSheet = worksheetPart.Worksheet;
                    SheetData sheetData = workSheet.GetFirstChild<SheetData>();
                    AddHeaderAndRows(spreadSheetDocument, dt, sheetData);

                    List<string> columsList = dt.Columns.Cast<DataColumn>().Select(x => x.ColumnName).ToList();
                    EsacapReserveKeyForSQL(m_sConnStr, columsList);

                    string commaSeparatedColumnNames = string.Join(",", columsList);

                    for (int iRow = 0; iRow < dt.Rows.Count; iRow++)
                    {
                        string sSQL = "INSERT INTO " + sheet.Name + "_" + feeScheduleName + " (" + commaSeparatedColumnNames + ") VALUES (";
                        List<string> values = dt.Rows[iRow].ItemArray
                            .Select(value => $"'{Conversion.ConvertObjToStr(value).Replace("'", "''")}'")
                            .ToList();

                        command.CommandText = sSQL + string.Join(',', values) + ")";
                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        private static void EsacapReserveKeyForSQL(string m_sConnStr, List<string> columsList)
        {
            for (int i = 0; i < columsList.Count; i++)
            {
                string columnName = columsList[i];

                if (DbFactory.GetDatabaseType(m_sConnStr) == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    switch (columnName)
                    {
                        case "DESC":
                            columsList[i] = "[DESC]";
                            break;
                        case "STATUS":
                            columsList[i] = "[STATUS]";
                            break;
                        case "STATE":
                            columsList[i] = "[STATE]";
                            break;
                        case "PROC":
                            columsList[i] = "[PROC]";
                            break;
                        case "PERCENT":
                            columsList[i] = "[PERCENT]";
                            break;
                    }
                }
                else if (DbFactory.GetDatabaseType(m_sConnStr) == eDatabaseType.DBMS_IS_ORACLE)
                {
                    switch (columnName)
                    {
                        case "DESC":
                            columsList[i] = "\"DESC\"";
                            break;
                        case "STATUS":
                            columsList[i] = "\"STATUS\"";
                            break;
                        case "STATE":
                            columsList[i] = "\"STATE\"";
                            break;
                        case "PERCENT":
                            columsList[i] = "\"PERCENT\"";
                            break;
                        case "MOD":
                            columsList[i] = "\"MOD\"";
                            break;
                        case "COUNT":
                            columsList[i] = "\"COUNT\"";
                            break;
                    }

                }
            }
        }

        private static void AddHeaderAndRows(SpreadsheetDocument spreadSheetDocument, System.Data.DataTable dt, SheetData sheetData)
        {
            if (sheetData != null)
            {
                IEnumerable<Row> rows = sheetData.Descendants<Row>();

                foreach (var cell in rows.ElementAt(0))
                {
                    if (cell != null)
                    {
                        dt.Columns.Add(GetCellValue(spreadSheetDocument, cell as Cell));
                    }
                }

                foreach (Row row in rows.Skip(1)) // Skip the header row...
                {
                    DataRow tempRow = dt.NewRow();
                    for (int i = 0; i < row.Descendants<Cell>().Count(); i++)
                    {
                        tempRow[i] = GetCellValue(spreadSheetDocument, row.Descendants<Cell>().ElementAt(i));
                    }

                    dt.Rows.Add(tempRow);
                }
            }
        }

        private void ImportUCR94(string p_sSourceDb, string m_sFeeSchedName, bool isxlsxFile)
        {
            try
            {
                string sODBCConnectionString = m_sConnStr;
                string feeScheduleName = m_sFeeSchedName.ToUpper()?.Trim()?.Replace(" ","");
                string fileName = m_sFeeSchedName.ToUpper();

                if (DbFactory.GetDatabaseType(sODBCConnectionString) == eDatabaseType.DBMS_IS_ORACLE)
                {
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRCPT_" + feeScheduleName + " (PROC_ VARCHAR2(5)," + "\"DESC\"" + " VARCHAR2(250))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRFCT_" + feeScheduleName + " (GEOZIP VARCHAR2(3),SPEC VARCHAR2(2),BEGPROC VARCHAR2(5),ENDPROC VARCHAR2(5),PER50 VARCHAR2(7),PER60 VARCHAR2(7),PER70 VARCHAR2(7),PER75 VARCHAR2(7),PER80 VARCHAR2(7),PER85 VARCHAR2(7),PER90 VARCHAR2(7),PER95 VARCHAR2(7))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRRVS_" + feeScheduleName + " (RVSID VARCHAR2(3),PROC_ VARCHAR2(5),RV VARCHAR2(7),RVSUB VARCHAR2(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRZIP_" + feeScheduleName + " (BEGZIP VARCHAR2(3),ENDZIP VARCHAR2(3),GEOZIP VARCHAR2(3),RVSID VARCHAR2(3))");
                }
                else if (DbFactory.GetDatabaseType(sODBCConnectionString) == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRCPT_" + feeScheduleName + " (PROC_ VARCHAR(5),[DESC] VARCHAR(250))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRFCT_" + feeScheduleName + " (GEOZIP VARCHAR(3),SPEC VARCHAR(2),BEGPROC VARCHAR(5)," +
                        "ENDPROC VARCHAR(5),PER50 VARCHAR(7),PER60 VARCHAR(7),PER70 VARCHAR(7),PER75 VARCHAR(7),PER80 VARCHAR(7)," +
                        "PER85 VARCHAR(7),PER90 VARCHAR(7),PER95 VARCHAR(7))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRRVS_" + feeScheduleName + " (RVSID VARCHAR(3),PROC_ VARCHAR(5),RV VARCHAR(7),RVSUB VARCHAR(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRZIP_" + feeScheduleName + " (BEGZIP VARCHAR(3),ENDZIP VARCHAR(3),GEOZIP VARCHAR(3)," +
                        "RVSID VARCHAR(3))");
                }


                List<string> oTableList = new()
               {
                    "UCRCPT",
                    "UCRFCT",
                    "UCRRVS",
                    "UCRZIP"
               };

                if (isxlsxFile)
                {
                    ExtractExcelSheetValues(Path.Combine(p_sSourceDb, fileName + ".XLSX"), m_sConnStr, feeScheduleName);
                }
                else
                {
                    CopyFoxproRecords(p_sSourceDb, sODBCConnectionString, oTableList, feeScheduleName, true);
                }

                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_ONE_" + feeScheduleName + " ON UCRFCT_" + feeScheduleName + " (GEOZIP,SPEC,BEGPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_TWO_" + feeScheduleName + " ON UCRFCT_" + feeScheduleName + " (BEGPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_THREE_" + feeScheduleName + " ON UCRFCT_" + feeScheduleName + " (GEOZIP)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_FOUR_" + feeScheduleName + " ON UCRFCT_" + feeScheduleName + " (ENDPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_FIVE_" + feeScheduleName + " ON UCRCPT_" + feeScheduleName + " (PROC_)");
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportUCR94.Err", m_iClientId), p_objEx);
            }
        }

        private void ImportUCR95(string p_sSourceDb, string m_sFeeSchedName, bool isxlsxFile)
        {
            try
            {
                string sODBCConnectionString = m_sConnStr;
                string feeScheduleName = m_sFeeSchedName.ToUpper()?.Trim()?.Replace(" ", "");
                string fileName = m_sFeeSchedName.ToUpper();

                if (DbFactory.GetDatabaseType(sODBCConnectionString) == eDatabaseType.DBMS_IS_ORACLE)
                {
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRCPTCE_" + feeScheduleName + " (PROC_ VARCHAR2(5)," + "\"DESC\"" + " VARCHAR2(250),SUBCODE VARCHAR2(3))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRFCT_" + feeScheduleName + "  (GEOZIP VARCHAR2(3),SPEC VARCHAR2(2),BEGPROC VARCHAR2(5),ENDPROC VARCHAR2(5),PER25 VARCHAR2(7),PER30 VARCHAR2(7),PER40 VARCHAR2(7),PER50 VARCHAR2(7),PER60 VARCHAR2(7),PER70 VARCHAR2(7),PER75 VARCHAR2(7),PER80 VARCHAR2(7),PER85 VARCHAR2(7),PER90 VARCHAR2(7),PER95 VARCHAR2(7))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRRVSCE_" + feeScheduleName + " (RVSID VARCHAR2(3),PROC_ VARCHAR2(5),RV VARCHAR2(7),RVSUB VARCHAR2(2), " + "\"MOD\"" + " VARCHAR2(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRZIP_" + feeScheduleName + " (BEGZIP VARCHAR2(3),ENDZIP VARCHAR2(3),GEOZIP VARCHAR2(3), " + "\"DESC\"" + " VARCHAR2(250),ZIPAREA VARCHAR2(40),RVSID VARCHAR2(3))");
                }
                else if (DbFactory.GetDatabaseType(sODBCConnectionString) == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRCPTCE_" + feeScheduleName + " (PROC_ VARCHAR(5),[DESC] VARCHAR(250),SUBCODE VARCHAR(3))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRFCT_" + feeScheduleName + " (GEOZIP VARCHAR(3),SPEC VARCHAR(2),BEGPROC VARCHAR(5)," +
                        "ENDPROC VARCHAR(5),PER25 VARCHAR(7),PER30 VARCHAR(7),PER40 VARCHAR(7),PER50 VARCHAR(7),PER60 VARCHAR(7),PER70 VARCHAR(7),PER75 VARCHAR(7),PER80 VARCHAR(7),PER85 VARCHAR(7),PER90 VARCHAR(7),PER95 VARCHAR(7))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRRVSCE_" + feeScheduleName + " (RVSID VARCHAR(3),PROC_ VARCHAR(5),RV VARCHAR(7)," +
                        "RVSUB VARCHAR(2),MOD VARCHAR(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRZIP_" + feeScheduleName + " (BEGZIP VARCHAR(3),ENDZIP VARCHAR(3),GEOZIP VARCHAR(3)," +
                        "[DESC] VARCHAR(250),ZIPAREA VARCHAR(40),RVSID VARCHAR(3))");
                }


                List<string> oTableList = new()
                {
                    "UCRCPTCE",
                    "UCRFCT",
                    "UCRRVSCE",
                    "UCRZIP"
                };

                if (isxlsxFile)
                {
                    ExtractExcelSheetValues(Path.Combine(p_sSourceDb, fileName + ".XLSX"), m_sConnStr, feeScheduleName);
                }
                else
                {
                    CopyFoxproRecords(p_sSourceDb, sODBCConnectionString, oTableList, feeScheduleName, true);
                }

                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_ONE_" + feeScheduleName + " ON UCRFCT_" + feeScheduleName + " (GEOZIP,SPEC,BEGPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_TWO_" + feeScheduleName + " ON UCRFCT_" + feeScheduleName + " (BEGPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_THREE_" + feeScheduleName + " ON UCRFCT_" + feeScheduleName + " (GEOZIP)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_FOUR_" + feeScheduleName + " ON UCRFCT_" + feeScheduleName + " (ENDPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_FIVE_" + feeScheduleName + " ON UCRCPTCE_" + feeScheduleName + " (PROC_)");
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportUCR95.Err", m_iClientId), p_objEx);
            }
        }

        private StateModel ImportWorkersComp(string p_sSourceDb, string m_sFeeSchedName, bool isxlsxFile)
        {
            string sStateCode = "";
            string sStartYr;
            string feeScheduleName = m_sFeeSchedName.ToUpper()?.Trim()?.Replace(" ", "");
            string fileName = m_sFeeSchedName.ToUpper();
            StateModel stateModel = new();
            try
            {
                string sODBCConnectionString = m_sConnStr;

                if (DbFactory.GetDatabaseType(sODBCConnectionString) == eDatabaseType.DBMS_IS_ORACLE)
                {
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKFCT_" + feeScheduleName + " (STUDYID VARCHAR2(3), STATEID VARCHAR2(4), MODIFIER VARCHAR2(3), TOS VARCHAR2(2), POS VARCHAR2(2), SPEC VARCHAR2(2), BEGCPT VARCHAR2(6), ENDCPT VARCHAR2(6), FACTOR VARCHAR2(7))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKMAS_" + feeScheduleName + " (STATE VARCHAR2(2), EFFDATE VARCHAR2(6), FEEFLAG VARCHAR2(1), STUDY VARCHAR2(3))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKMOD_" + feeScheduleName + " (STUDYID VARCHAR2(3), STATEID VARCHAR2(4), BEGCPT VARCHAR2(6), ENDCPT VARCHAR2(6), MODIFIER VARCHAR2(3), " + "\"PERCENT\"" + "  VARCHAR2(3))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKUVA_" + feeScheduleName + " (STUDYID VARCHAR2(3), STATEID VARCHAR2(4),CPT VARCHAR2(6), MODIFIER VARCHAR2(3), TOS VARCHAR2(2), POS VARCHAR2(2),SPEC VARCHAR2(2), " + "\"DESC\"" + " VARCHAR2(250), RLV VARCHAR2(7), FOLLUP VARCHAR2(3), SUBCODE VARCHAR2(1))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKZIP_" + feeScheduleName + " (STUDY VARCHAR2(3), BEGZIP VARCHAR2(5),ENDZIP VARCHAR2(5), STATEID VARCHAR2(4),  " + "\"DESC\"" + " VARCHAR2(250), AREAS VARCHAR2(100))");
                }
                else if (DbFactory.GetDatabaseType(sODBCConnectionString) == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKFCT_" + feeScheduleName + " (STUDYID VARCHAR(3), STATEID VARCHAR(4), MODIFIER VARCHAR(3), " +
                    "TOS VARCHAR(2), POS VARCHAR(2), SPEC VARCHAR(2), BEGCPT VARCHAR(6), ENDCPT VARCHAR(6), FACTOR VARCHAR(7))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKMAS_" + feeScheduleName + " (STATE VARCHAR(2), EFFDATE VARCHAR(6), FEEFLAG VARCHAR(1), " +
                        "STUDY VARCHAR(3))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKMOD_" + feeScheduleName + " (STUDYID VARCHAR(3), STATEID VARCHAR(4), BEGCPT VARCHAR(6), " +
                        "ENDCPT VARCHAR(6), MODIFIER VARCHAR(3), [PERCENT] VARCHAR(3))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKUVA_" + feeScheduleName + " (STUDYID VARCHAR(3), STATEID VARCHAR(4),CPT VARCHAR(6), " +
                        "MODIFIER VARCHAR(3), TOS VARCHAR(2), POS VARCHAR(2),SPEC VARCHAR(2), [DESC] VARCHAR(250), " +
                        "RLV VARCHAR(7), FOLLUP VARCHAR(3), SUBCODE VARCHAR(1))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKZIP_" + feeScheduleName + " (STUDY VARCHAR(3), BEGZIP VARCHAR(5),ENDZIP VARCHAR(5), " +
                        "STATEID VARCHAR(4), [DESC] VARCHAR(250), AREAS VARCHAR(100))");
                }

                List<string> oTableList = new()
                {
                    "WRKMAS",
                    "WRKZIP",
                    "WRKUVA",
                    "WRKFCT",
                    "WRKMOD"
                };

                if (isxlsxFile)
                {
                    ExtractExcelSheetValues(Path.Combine(p_sSourceDb, fileName + ".XLSX"), m_sConnStr, feeScheduleName);
                }
                else
                {
                    CopyFoxproRecords(p_sSourceDb, sODBCConnectionString, oTableList, feeScheduleName, true);
                }

                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_ONE_" + feeScheduleName + " ON WRKUVA_" + feeScheduleName + " (STUDYID, STATEID, CPT)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_TWO_" + feeScheduleName + " ON WRKUVA_" + feeScheduleName + " (CPT)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_THREE_" + feeScheduleName + " ON WRKZIP_" + feeScheduleName + " (STUDY, BEGZIP, ENDZIP)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_FOUR_" + feeScheduleName + " ON WRKFCT_" + feeScheduleName + " (STUDYID, STATEID, BEGCPT, ENDCPT, SPEC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_FIVE_" + feeScheduleName + " ON WRKMOD_" + feeScheduleName + " (STUDYID, STATEID, BEGCPT, ENDCPT, MODIFIER)");

                using (DbReader oReader = DbFactory.GetDbReader(sODBCConnectionString, "SELECT * FROM WRKMAS_" + feeScheduleName))
                {
                    if (oReader.Read())
                    {
                        sStateCode = Conversion.ConvertObjToStr(oReader["STATE"]);
                        if (sStateCode.ToUpper() == "NV")
                            GetNVGroupCPTAndAmount(feeScheduleName);
                    }
                }

                using (DbReader oReader = DbFactory.GetDbReader(sODBCConnectionString, "SELECT STATEID FROM WRKFCT_" + feeScheduleName))
                {
                    if (oReader.Read())
                    {
                        sStateCode = Conversion.ConvertObjToStr(oReader["STATEID"])[..2];
                    }
                    oReader.Close();
                    if (!string.IsNullOrEmpty(sStateCode))
                    {
                        using DbReader oDateReader = DbFactory.GetDbReader(sODBCConnectionString, string.Format("SELECT EFFDATE,STATE FROM WRKMAS_" + feeScheduleName + " WHERE STATE = '{0}'", sStateCode));
                        if (oDateReader.Read())
                        {
                            LocalCache objCache = new(m_sConnStr, m_iClientId, localConfig, connectionStrings);
                            string sVal = Conversion.ConvertObjToStr(oDateReader["EFFDATE"]);
                            sStartYr = sVal.Substring(sVal.Length - 2, 2);
                            sStartYr = Conversion.ConvertStrToInteger(sStartYr) > 50 ? "19" + sStartYr : "20" + sStartYr;
                            stateModel.StartDate = string.Concat(sStartYr, sVal.AsSpan(0, 4));
                            stateModel.StateId = objCache.GetCodeId(m_sFeeSchedName[..2].ToUpper(), objCache.GetTableName(46));
                        }
                    }
                }
            }
            catch (Exception p_objEx)
            {
                string tableList = "WRKMAS_" + feeScheduleName + ", WRKZIP_" + feeScheduleName + ", WRKUVA_" + feeScheduleName + ", WRKFCT_" + feeScheduleName + ", WRKMOD_" + feeScheduleName;
                DropFeeScheduleTable(tableList);
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportWorkersComp.Err", m_iClientId), p_objEx);
            }

            return stateModel;
        }

        private void ImportOutpatient(string p_sSourceDb, string m_sFeeSchedName, bool isxlsxFile)
        {
            try
            {
                string sODBCConnectionString = m_sConnStr;
                string feeScheduleName = m_sFeeSchedName.ToUpper()?.Trim()?.Replace(" ", "");
                string fileName = m_sFeeSchedName.ToUpper();

                if (DbFactory.GetDatabaseType(sODBCConnectionString) == eDatabaseType.DBMS_IS_ORACLE)
                {
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE OPUCPTCE_" + feeScheduleName + " (PROC_ VARCHAR2(5), " + "\"DESC\"" + " VARCHAR2(250),SUBCODE VARCHAR2(3))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE OPUFCT_" + feeScheduleName + " (GEOZIP VARCHAR2(3),SPEC VARCHAR2(2),BEGPROC VARCHAR2(5),ENDPROC VARCHAR2(5),PER25 VARCHAR2(7),PER30 VARCHAR2(7),PER40 VARCHAR2(7),PER50 VARCHAR2(7),PER60 VARCHAR2(7),PER70 VARCHAR2(7),PER75 VARCHAR2(7),PER80 VARCHAR2(7),PER85 VARCHAR2(7),PER90 VARCHAR2(7),PER95 VARCHAR2(7))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE OPURVSCE_" + feeScheduleName + " (RVSID VARCHAR2(3),PROC_ VARCHAR2(5),RV VARCHAR2(7),RVSUB VARCHAR2(2)," + "\"MOD\"" + " VARCHAR2(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE OPUSPC_" + feeScheduleName + " (SPEC VARCHAR2(2), " + "\"DESC\"" + " VARCHAR2(250))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE OPUWRD_" + feeScheduleName + " (WORD VARCHAR2(15),CODE VARCHAR2(5), " + "\"COUNT\"" + " NUMBER(10,2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE OPUZIP_" + feeScheduleName + " (BEGZIP VARCHAR2(3),ENDZIP VARCHAR2(3),GEOZIP VARCHAR2(3), " + "\"DESC\"" + " VARCHAR2(250),ZIPAREA VARCHAR2(100),RVSID VARCHAR2(3))");
                }
                else if (DbFactory.GetDatabaseType(sODBCConnectionString) == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE OPUCPTCE_" + feeScheduleName + " (PROC_ VARCHAR(5),[DESC] VARCHAR(250),SUBCODE VARCHAR(3))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE OPUFCT_" + feeScheduleName + " (GEOZIP VARCHAR(3),SPEC VARCHAR(2),BEGPROC VARCHAR(5)," +
                        "ENDPROC VARCHAR(5),PER25 VARCHAR(7),PER30 VARCHAR(7),PER40 VARCHAR(7),PER50 VARCHAR(7),PER60 VARCHAR(7)," +
                        "PER70 VARCHAR(7),PER75 VARCHAR(7),PER80 VARCHAR(7),PER85 VARCHAR(7),PER90 VARCHAR(7),PER95 VARCHAR(7))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE OPURVSCE_" + feeScheduleName + " (RVSID VARCHAR(3),PROC_ VARCHAR(5),RV VARCHAR(7)," +
                        "RVSUB VARCHAR(2),MOD VARCHAR(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE OPUSPC_" + feeScheduleName + " (SPEC VARCHAR(2),[DESC] VARCHAR(250))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE OPUWRD_" + feeScheduleName + " (WORD VARCHAR(15),CODE VARCHAR(5),COUNT FLOAT)");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE OPUZIP_" + feeScheduleName + " (BEGZIP VARCHAR(3),ENDZIP VARCHAR(3),GEOZIP VARCHAR(3)," +
                        "[DESC] VARCHAR(250),ZIPAREA VARCHAR(100),RVSID VARCHAR(3))");

                }

                List<string> oTableList = new()
                {
                    "OPUCPTCE",
                    "OPUFCT",
                    "OPURVSCE",
                    "OPUWRD",
                    "OPUZIP",
                    "OPUSPC"
                };

                if (isxlsxFile)
                {
                    ExtractExcelSheetValues(Path.Combine(p_sSourceDb, fileName + ".XLSX"), m_sConnStr, feeScheduleName);
                }
                else
                {
                    CopyFoxproRecords(p_sSourceDb, sODBCConnectionString, oTableList, feeScheduleName, false);
                }


                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_ONE_" + feeScheduleName + " ON OPUFCT_" + feeScheduleName + " (GEOZIP,SPEC,BEGPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_TWO_" + feeScheduleName + " ON OPUFCT_" + feeScheduleName + " (BEGPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_THREE_" + feeScheduleName + " ON OPUFCT_" + feeScheduleName + " (GEOZIP)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_FOUR_" + feeScheduleName + " ON OPUFCT_" + feeScheduleName + " (ENDPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_FIVE_" + feeScheduleName + " ON OPUCPTCE_" + feeScheduleName + " (PROC_)");
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportOutpatient.Err", m_iClientId), p_objEx);
            }
        }

        private void ImportHCPCS(string p_sSourceDb, string m_sFeeSchedName, bool isxlsxFile)
        {
            try
            {
                string sODBCConnectionString = m_sConnStr;
                string feeScheduleName = m_sFeeSchedName.ToUpper()?.Trim()?.Replace(" ", "");
                string fileName = m_sFeeSchedName.ToUpper();

                if (DbFactory.GetDatabaseType(sODBCConnectionString) == eDatabaseType.DBMS_IS_ORACLE)
                {
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE HCPCPTCE_" + feeScheduleName + " (PROC_ VARCHAR2(5), " + "\"DESC\"" + " VARCHAR2(250),SUBCODE VARCHAR2(3))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE HCPFCT_" + feeScheduleName + " (GEOZIP VARCHAR2(3),SPEC VARCHAR2(2),BEGPROC VARCHAR2(5),ENDPROC VARCHAR2(5),PER25 VARCHAR2(7),PER30 VARCHAR2(7),PER40 VARCHAR2(7),PER50 VARCHAR2(7),PER60 VARCHAR2(7),PER70 VARCHAR2(7),PER75 VARCHAR2(7),PER80 VARCHAR2(7),PER85 VARCHAR2(7),PER90 VARCHAR2(7),PER95 VARCHAR2(7))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE HCPRVSCE_" + feeScheduleName + " (RVSID VARCHAR2(3),PROC_ VARCHAR2(5),RV VARCHAR2(7),RVSUB VARCHAR2(2)," + "\"MOD\"" + " VARCHAR2(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE HCPSPC_" + feeScheduleName + " (SPEC VARCHAR2(2), " + "\"DESC\"" + " VARCHAR2(250))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE HCPWRD_" + feeScheduleName + " (WORD VARCHAR2(15),CODE VARCHAR2(5)," + "\"COUNT\"" + " NUMBER(10,2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE HCPZIP_" + feeScheduleName + " (BEGZIP VARCHAR2(3),ENDZIP VARCHAR2(3),GEOZIP VARCHAR2(3)," + "\"DESC\"" + " VARCHAR2(250),ZIPAREA VARCHAR2(100),RVSID VARCHAR2(3))");
                }
                else if (DbFactory.GetDatabaseType(sODBCConnectionString) == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE HCPCPTCE_" + feeScheduleName + " (PROC_ VARCHAR(5),[DESC] VARCHAR(250),SUBCODE VARCHAR(3))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE HCPFCT_" + feeScheduleName + " (GEOZIP VARCHAR(3),SPEC VARCHAR(2),BEGPROC VARCHAR(5)," +
                        "ENDPROC VARCHAR(5),PER25 VARCHAR(7),PER30 VARCHAR(7),PER40 VARCHAR(7),PER50 VARCHAR(7),PER60 VARCHAR(7),PER70 VARCHAR(7),PER75 VARCHAR(7),PER80 VARCHAR(7),PER85 VARCHAR(7),PER90 VARCHAR(7),PER95 VARCHAR(7))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE HCPRVSCE_" + feeScheduleName + " (RVSID VARCHAR(3),PROC_ VARCHAR(5),RV VARCHAR(7)," +
                        "RVSUB VARCHAR(2),MOD VARCHAR(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE HCPSPC_" + feeScheduleName + " (SPEC VARCHAR(2),[DESC] VARCHAR(250))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE HCPWRD_" + feeScheduleName + " (WORD VARCHAR(15),CODE VARCHAR(5),COUNT FLOAT)");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE HCPZIP_" + feeScheduleName + " (BEGZIP VARCHAR(3),ENDZIP VARCHAR(3),GEOZIP VARCHAR(3)," +
                        "[DESC] VARCHAR(250),ZIPAREA VARCHAR(100),RVSID VARCHAR(3))");
                }

                List<string> oTableList = new()
                {
                    "HCPCPTCE",
                    "HCPFCT",
                    "HCPRVSCE",
                    "HCPSPC",
                    "HCPWRD",
                    "HCPZIP"
                };

                if (isxlsxFile)
                {
                    ExtractExcelSheetValues(Path.Combine(p_sSourceDb, fileName + ".XLSX"), m_sConnStr, feeScheduleName);
                }
                else
                {
                    CopyFoxproRecords(p_sSourceDb, sODBCConnectionString, oTableList, feeScheduleName, false);
                }

                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_ONE_" + feeScheduleName + " ON HCPFCT_" + feeScheduleName + " (GEOZIP,SPEC,BEGPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_TWO_" + feeScheduleName + " ON HCPFCT_" + feeScheduleName + " (BEGPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_THREE_" + feeScheduleName + " ON HCPFCT_" + feeScheduleName + " (GEOZIP)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_FOUR_" + feeScheduleName + " ON HCPFCT_" + feeScheduleName + " (ENDPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_FIVE_" + feeScheduleName + " ON HCPCPTCE_" + feeScheduleName + " (PROC_)");
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportHCPCS.Err", m_iClientId), p_objEx);
            }
        }

        private void ImportAnesthesia(string p_sSourceDb, string m_sFeeSchedName, bool isxlsxFile)
        {
            try
            {
                string sODBCConnectionString = m_sConnStr;
                string feeScheduleName = m_sFeeSchedName.ToUpper()?.Trim()?.Replace(" ", "");
                string fileName = m_sFeeSchedName.ToUpper();

                if (DbFactory.GetDatabaseType(sODBCConnectionString) == eDatabaseType.DBMS_IS_ORACLE)
                {
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE ANECPT_" + feeScheduleName + " (CPT VARCHAR2(5),SUBCODE VARCHAR2(3)," + "\"DESC\"" + " VARCHAR2(250))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE ANECRX_" + feeScheduleName + " (CPT VARCHAR2(5),ANE VARCHAR2(5),ANESUB VARCHAR2(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE ANEFCT_" + feeScheduleName + " (GEOZIP VARCHAR2(3),SPEC VARCHAR2(2),BEGPROC VARCHAR2(5),ENDPROC VARCHAR2(5),LOBASE VARCHAR2(7),HIBASE VARCHAR2(7),LOMIN VARCHAR2(7),HIMIN VARCHAR2(7))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE ANERVS_" + feeScheduleName + " (RVSID VARCHAR2(3),CPT VARCHAR2(5),RV VARCHAR2(7),RVSUB VARCHAR2(2)," + "\"MOD\"" + " VARCHAR2(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE ANEZIP_" + feeScheduleName + " (BEGZIP VARCHAR2(3),ENDZIP VARCHAR2(3),GEOZIP VARCHAR2(3)," + "\"DESC\"" + " VARCHAR2(250),ZIPAREA VARCHAR2(100),RVSID VARCHAR2(3))");
                }
                else if (DbFactory.GetDatabaseType(sODBCConnectionString) == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE ANECPT_" + feeScheduleName + " (CPT VARCHAR(5),SUBCODE VARCHAR(3),[DESC] VARCHAR(250))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE ANECRX_" + feeScheduleName + " (CPT VARCHAR(5),ANE VARCHAR(5),ANESUB VARCHAR(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE ANEFCT_" + feeScheduleName + " (GEOZIP VARCHAR(3),SPEC VARCHAR(2),BEGPROC VARCHAR(5)," +
                        "ENDPROC VARCHAR(5),LOBASE VARCHAR(7),HIBASE VARCHAR(7),LOMIN VARCHAR(7),HIMIN VARCHAR(7))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE ANERVS_" + feeScheduleName + " (RVSID VARCHAR(3),CPT VARCHAR(5),RV VARCHAR(7)," +
                        "RVSUB VARCHAR(2),MOD VARCHAR(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE ANEZIP_" + feeScheduleName + " (BEGZIP VARCHAR(3),ENDZIP VARCHAR(3),GEOZIP VARCHAR(3)," +
                        "[DESC] VARCHAR(250),ZIPAREA VARCHAR(100),RVSID VARCHAR(3))");
                }

                List<string> oTableList = new()
                {
                    "ANECPT",
                    "ANECRX",
                    "ANEFCT",
                    "ANERVS",
                    "ANEZIP"
                };

                if (isxlsxFile)
                {
                    ExtractExcelSheetValues(Path.Combine(p_sSourceDb, fileName + ".XLSX"), m_sConnStr, feeScheduleName);
                }
                else
                {
                    CopyFoxproRecords(p_sSourceDb, sODBCConnectionString, oTableList, feeScheduleName, false);
                }

                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_ONE_" + feeScheduleName + " ON ANEFCT_" + feeScheduleName + " (GEOZIP,SPEC,BEGPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_TWO_" + feeScheduleName + " ON ANEFCT_" + feeScheduleName + " (BEGPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_THREE_" + feeScheduleName + " ON ANEFCT_" + feeScheduleName + " (GEOZIP)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_FOUR_" + feeScheduleName + " ON ANEFCT_" + feeScheduleName + " (ENDPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_FIVE_" + feeScheduleName + " ON ANECPT_" + feeScheduleName + " (CPT)");
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportAnesthesia.Err", m_iClientId), p_objEx);
            }
        }

        private void ImportDental(string p_sSourceDb, string m_sFeeSchedName, bool isxlsxFile)
        {
            try
            {
                string sODBCConnectionString = m_sConnStr;
                string feeScheduleName = m_sFeeSchedName.ToUpper()?.Trim()?.Replace(" ", "");
                string fileName = m_sFeeSchedName.ToUpper();

                if (DbFactory.GetDatabaseType(sODBCConnectionString) == eDatabaseType.DBMS_IS_SQLSRVR)
                {

                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE DENADACE_" + feeScheduleName + " (PROC_ VARCHAR(5),[DESC] VARCHAR(250),SUBCODE VARCHAR(3))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE DENFCT_" + feeScheduleName + " (GEOZIP VARCHAR(3),SPEC VARCHAR(2),BEGPROC VARCHAR(5)," +
                        "ENDPROC VARCHAR(5),PER25 VARCHAR(7),PER30 VARCHAR(7),PER40 VARCHAR(7),PER50 VARCHAR(7),PER60 VARCHAR(7)," +
                        "PER70 VARCHAR(7),PER75 VARCHAR(7),PER80 VARCHAR(7),PER85 VARCHAR(7),PER90 VARCHAR(7),PER95 VARCHAR(7))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE DENRVSCE_" + feeScheduleName + " (RVSID VARCHAR(3),PROC_ VARCHAR(5),RV VARCHAR(7)," +
                        "RVSUB VARCHAR(2),MOD VARCHAR(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE DENSPC_" + feeScheduleName + " (SPEC VARCHAR(2),[DESC] VARCHAR(250))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE DENWRD_" + feeScheduleName + " (WORD VARCHAR(15),CODE VARCHAR(5),COUNT FLOAT)");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE DENZIP_" + feeScheduleName + " (BEGZIP VARCHAR(3),ENDZIP VARCHAR(3),GEOZIP VARCHAR(3)," +
                        "[DESC] VARCHAR(250),ZIPAREA VARCHAR(100),RVSID VARCHAR(3))");
                }
                else if (DbFactory.GetDatabaseType(sODBCConnectionString) == eDatabaseType.DBMS_IS_ORACLE)
                {

                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE DENADACE_" + feeScheduleName + " (PROC_ VARCHAR2(5)," + "\"DESC\"" + " VARCHAR2(250),SUBCODE VARCHAR2(3))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE DENFCT_" + feeScheduleName + "  (GEOZIP VARCHAR2(3),SPEC VARCHAR2(2),BEGPROC VARCHAR2(5),ENDPROC VARCHAR2(5),PER25 VARCHAR2(7),PER30 VARCHAR2(7),PER40 VARCHAR2(7),PER50 VARCHAR2(7),PER60 VARCHAR2(7),PER70 VARCHAR2(7),PER75 VARCHAR2(7),PER80 VARCHAR2(7),PER85 VARCHAR2(7),PER90 VARCHAR2(7),PER95 VARCHAR2(7))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE DENRVSCE_" + feeScheduleName + " (RVSID VARCHAR2(3),PROC_ VARCHAR2(5),RV VARCHAR2(7),RVSUB VARCHAR2(2)," + "\"MOD\"" + " VARCHAR2(2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE DENSPC_" + feeScheduleName + " (SPEC VARCHAR2(2)," + "\"DESC\"" + " VARCHAR2(250))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE DENWRD_" + feeScheduleName + " (WORD VARCHAR2(15),CODE VARCHAR2(5)," + "\"COUNT\"" + " NUMBER(10,2))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE DENZIP_" + feeScheduleName + " (BEGZIP VARCHAR2(3),ENDZIP VARCHAR2(3),GEOZIP VARCHAR2(3)," + "\"DESC\"" + " VARCHAR2(250),ZIPAREA VARCHAR2(100),RVSID VARCHAR2(3))");
                }

                List<string> oTableList = new()
                {
                    "DENADACE",
                    "DENFCT",
                    "DENRVSCE",
                    "DENSPC",
                    "DENWRD",
                    "DENZIP"
                };

                if (isxlsxFile)
                {
                    ExtractExcelSheetValues(Path.Combine(p_sSourceDb, fileName + ".XLSX"), m_sConnStr, feeScheduleName);
                }
                else
                {
                    CopyFoxproRecords(p_sSourceDb, sODBCConnectionString, oTableList, feeScheduleName, false);
                }

                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_ONE_" + feeScheduleName + " ON DENFCT_" + feeScheduleName + " (GEOZIP,SPEC,BEGPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_TWO_" + feeScheduleName + " ON DENFCT_" + feeScheduleName + " (BEGPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_THREE_" + feeScheduleName + " ON DENFCT_" + feeScheduleName + " (GEOZIP)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_FOUR_" + feeScheduleName + " ON DENFCT_" + feeScheduleName + " (ENDPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_FIVE_" + feeScheduleName + " ON DENADACE_" + feeScheduleName + " (PROC_)");
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportDental.Err", m_iClientId), p_objEx);
            }
        }

        private void ImportOWCP(ImportFeeScheduleModel importFeeScheduleModel, string p_sSourceDb, bool isxlsxFile)
        {
            string sRVUname = "";
            string sGPCIname = "";
            string sModsname = "";
            string columnsName = string.Empty;

            try
            {
                if (!String.IsNullOrEmpty(importFeeScheduleModel.CptRvu))
                {
                    sRVUname = importFeeScheduleModel.CptRvu;
                }

                if (!String.IsNullOrEmpty(importFeeScheduleModel.Gpci))
                {
                    sGPCIname = importFeeScheduleModel.Gpci;
                }

                if (!String.IsNullOrEmpty(importFeeScheduleModel.Mods))
                {
                    sModsname = importFeeScheduleModel.Mods;
                }

                string sODBCConnectionString = m_sConnStr;

                string feeScheduleName = importFeeScheduleModel.FeeScheduleName.ToUpper()?.Trim()?.Replace(" ", "");
                string fileName = importFeeScheduleModel.FeeScheduleName.ToUpper();

                if (DbFactory.GetDatabaseType(sODBCConnectionString) == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE CODE_RVU_CF_" + feeScheduleName + " (CPT VARCHAR(5),STATUS VARCHAR(1),MODIFIER VARCHAR(2)," +
                   "MOD_LEVEL VARCHAR(10), WORK_RVU VARCHAR(50), NF_PE_RVU VARCHAR(50), PE_RVU VARCHAR(50), MPE_RVU VARCHAR(50), " +
                   "CF VARCHAR(50), END_DATE VARCHAR(10) ,[DESC] VARCHAR(250))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE GPCI_BY_ZIP_" + feeScheduleName + " (ZIP VARCHAR(5),STATE VARCHAR(2),MSA VARCHAR(5)," +
                        "WORK_GPCI VARCHAR(50),PE_GPCI VARCHAR(50),ME_GPCI VARCHAR(50),MSA_NAME VARCHAR(100))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE MODS_" + feeScheduleName + " (MOD_LEVEL VARCHAR(2),MODIFIER VARCHAR(2),MULTIPLIER BIGINT)");

                    columnsName = "CPT,STATUS,MODIFIER,MOD_LEVEL,WORK_RVU,NF_PE_RVU,PE_RVU,MPE_RVU,CF,END_DATE,[DESC]";

                }
                else if (DbFactory.GetDatabaseType(sODBCConnectionString) == eDatabaseType.DBMS_IS_ORACLE)
                {
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE CODE_RVU_CF_" + feeScheduleName + " (CPT VARCHAR2(5),STATUS VARCHAR2(1),MODIFIER VARCHAR2(2)," +
                  "MOD_LEVEL VARCHAR2(10), WORK_RVU VARCHAR2(50), NF_PE_RVU VARCHAR2(50), PE_RVU VARCHAR2(50), MPE_RVU VARCHAR2(50), " +
                  "CF VARCHAR2(50), END_DATE VARCHAR2(10) ," + "\"DESC\"" + " VARCHAR2(250))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE GPCI_BY_ZIP_" + feeScheduleName + " (ZIP VARCHAR2(5),STATE VARCHAR2(2),MSA VARCHAR2(5)," +
                        "WORK_GPCI VARCHAR2(50),PE_GPCI VARCHAR2(50),ME_GPCI VARCHAR2(50),MSA_NAME VARCHAR2(100))");
                    DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE MODS_" + feeScheduleName + " (MOD_LEVEL VARCHAR2(2),MODIFIER VARCHAR2(2),MULTIPLIER NUMBER(38))");

                    columnsName = "CPT,STATUS,MODIFIER,MOD_LEVEL,WORK_RVU,NF_PE_RVU,PE_RVU,MPE_RVU,CF,END_DATE," + "\"DESC\"";

                }

                if (isxlsxFile)
                {
                    ExtractExcelSheetValues(Path.Combine(p_sSourceDb, fileName + ".XLSX"), m_sConnStr, feeScheduleName);
                }
                else
                {
                    ImportExcelFile(p_sSourceDb, sRVUname, "CODE_RVU_CF_" + feeScheduleName + "", columnsName, 1, 13, 11);
                    ImportExcelFile(p_sSourceDb, sGPCIname, "GPCI_BY_ZIP_" + feeScheduleName + "", "ZIP,STATE,MSA,WORK_GPCI,PE_GPCI,ME_GPCI,MSA_NAME", 1, 8, 7);
                    ImportExcelFile(p_sSourceDb, sModsname, "MODS_" + feeScheduleName + "", "MOD_LEVEL,MODIFIER,MULTIPLIER", 1, 9, 3);
                }

                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_ONE_" + feeScheduleName + " ON CODE_RVU_CF_" + feeScheduleName + " (CPT)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_TWO_" + feeScheduleName + " ON GPCI_BY_ZIP_" + feeScheduleName + " (ZIP)");
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportOWCP.Err", m_iClientId), p_objEx);
            }
        }

        private void ImportExcelFile(string p_sSourcePath, string p_sSourceFile, string p_sTargetTable, string p_sFieldLst, int p_iStartCol, int p_iStartRow, int p_iEndCol)
        {
            try
            {
                StringBuilder sSQL = new();
                StringBuilder sValues = new();
                DataTable dataTable = new();

                using DbConnection dbConnection = DbFactory.GetDbConnection(m_sConnStr);
                dbConnection.Open();
                DbCommand command = dbConnection.CreateCommand();

                string filePath = Path.Combine(p_sSourcePath, p_sSourceFile.ToUpper());
                using SpreadsheetDocument spreadSheetDocument = SpreadsheetDocument.Open(filePath, false);
                IEnumerable<Sheet> sheets = spreadSheetDocument.WorkbookPart.Workbook.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.Sheets>().Elements<Sheet>();
                string relationshipId = sheets.Last().Id.Value;
                WorksheetPart worksheetPart = (WorksheetPart)spreadSheetDocument.WorkbookPart.GetPartById(relationshipId);
                DocumentFormat.OpenXml.Spreadsheet.Worksheet workSheet = worksheetPart.Worksheet;
                SheetData sheetData = workSheet.GetFirstChild<SheetData>();
                IEnumerable<Row> rows = sheetData.Descendants<Row>();


                for (int iCol = 0; iCol < p_iEndCol; iCol++)
                {
                    dataTable.Columns.Add("Col" + iCol);
                }

                foreach (Row row in rows.Skip(p_iStartRow - 1))
                {
                    DataRow dataRow = dataTable.NewRow();

                    int columnIndex = 0;

                    foreach (Cell cell in row.Descendants<Cell>())
                    {
                        if (columnIndex < p_iEndCol)
                        {
                            int cellColumnIndex = (int)GetColumnIndexFromName(GetColumnName(cell.CellReference));
                            columnIndex = SetEmptyCell(dataRow, columnIndex, cellColumnIndex);
                            string strVal = GetCellValue(spreadSheetDocument, cell);
                            dataRow[columnIndex] = ParseString(strVal);
                            columnIndex++;
                        }
                    }
                    dataTable.Rows.Add(dataRow);
                }

                SaveDatatableToDataBase(command, p_sTargetTable, p_sFieldLst, p_iStartCol, sSQL, sValues, dataTable);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportExcelFile.ImportErr", m_iClientId), p_objEx);
            }
        }

        private void CopyFoxproRecords(string p_sSourceDb, string p_sTargetDb, List<string> p_TableList, string feeScheduleName, bool isFoxProRecords = false)
        {
            string sFileMissing = string.Empty;

            try
            {
                string sFilePath = string.Empty;

                p_TableList.ForEach(sTableName =>
                {
                    sFilePath = $@"{p_sSourceDb}/{sTableName}.DBF";
                    if (!File.Exists(sFilePath))
                    {
                        if (!string.IsNullOrEmpty(sFileMissing))
                            sFileMissing += ",";
                        sFileMissing += string.Format("{0}.DBF", sTableName);
                    }
                });

                if (!string.IsNullOrEmpty(sFileMissing))
                {
                    string sFileMissingExp = "The fee tables " + sFileMissing + " is missing. Please upload all the files and try again. Please make sure you have uploaded all files needed for importing the fee schedule before clicking on the finish button.";
                    sFileMissing = string.Empty;
                    throw new RMAppException(sFileMissingExp);
                }

                //Copy data from Foxpro to Access database

                foreach (var tableName in p_TableList)
                {
                    m_logger.LogInformation("CopyFoxproRecords Table {tableName}", tableName);
                    InsertIntoDataBase(p_sSourceDb, p_sTargetDb, tableName, feeScheduleName, isFoxProRecords);
                }

            }
            catch (Exception p_objEx)
            {
                throw new RMAppException("Exception in CopyFoxporRecords function", p_objEx);
            }
        }

        private static void InsertIntoDataBase(string p_sSourceDb, string p_sTargetDb, string tableName, string feeScheduleName, bool isFoxProRecords = false)
        {
            using DbfTable dbfTable = new(Path.Combine(p_sSourceDb, tableName + ".DBF"), Encoding.UTF8);
            using DbConnection dbConnection = DbFactory.GetDbConnection(p_sTargetDb);
            dbConnection.Open();
            DbCommand command = dbConnection.CreateCommand();
            List<string> columns = new();

            if (dbfTable.Columns != null)
            {
                for (int i = 0; i < dbfTable.Columns.Count; i++)
                {
                    DbfColumn dbfColumn = dbfTable.Columns[i];

                    if (isFoxProRecords)
                    {
                        columns.Add(EscapeReservedWords(dbfColumn.ColumnName, p_sTargetDb));
                    }
                    else
                        columns.Add(EscapeWords(dbfColumn.ColumnName, tableName, p_sTargetDb));
                }
                string sSQL = $"INSERT INTO {tableName + "_" + feeScheduleName} ( {string.Join(',', columns)} ) VALUES(";
                var dbfRecord = new DbfRecord(dbfTable);

                while (dbfTable.Read(dbfRecord))
                {
                    List<string> values = new();
                    foreach (var dbfValue in dbfRecord.Values)
                    {
                        var stringValue = Conversion.ConvertObjToStr(dbfValue).Replace("'", "''");
                        values.Add($"'{stringValue}'");
                    }
                    command.CommandText = sSQL + string.Join(',', values) + ")";
                    command.ExecuteNonQuery();
                }
            }
        }

        private static string EscapeReservedWords(string sFieldName, string p_sTargetDb)
        {
            string sReturnFieldName = sFieldName;

            if (DbFactory.GetDatabaseType(p_sTargetDb) == eDatabaseType.DBMS_IS_SQLSRVR)
            {
                switch (sFieldName)
                {
                    case "RVU/FEE":
                        sReturnFieldName = "[RVUFEE]";
                        break;
                    case "DESC":
                    case "INDICATOR":
                    case "PROC":
                    case "PERCENT":
                    case "STATE":
                        sReturnFieldName = string.Format("[{0}]", sFieldName);
                        break;
                }
            }
            else if (DbFactory.GetDatabaseType(p_sTargetDb) == eDatabaseType.DBMS_IS_ORACLE)
            {
                switch (sFieldName)
                {
                    case "RVU/FEE":
                        sReturnFieldName = "RVUFEE";
                        break;
                    case "DESC":
                        sReturnFieldName = "\"DESC\"";
                        break;
                    case "PERCENT":
                        sReturnFieldName = "\"PERCENT\"";
                        break;
                    case "INDICATOR":
                        sReturnFieldName = "\"INDICATOR\"";
                        break;
                    case "STATE":
                        sReturnFieldName = "\"STATE\"";
                        break;
                    case "MOD":
                        sReturnFieldName = "\"MOD\"";
                        break;
                    case "COUNT":
                        sReturnFieldName = "\"COUNT\"";
                        break;
                }
            }

            return sReturnFieldName;
        }

        private static string EscapeReservedWordsForMDB(string sFieldName)
        {
            string sReturnFieldName = sFieldName;

            switch (sFieldName)
            {
                case "RVU/FEE":
                    sReturnFieldName = "[RVUFEE]";
                    break;
                case "DESC":
                case "INDICATOR":
                case "PROC":
                case "PERCENT":
                case "STATE":
                    sReturnFieldName = string.Format("[{0}]", sFieldName);
                    break;
            }

            return sReturnFieldName;
        }

        private static string EscapeWords(string sFieldName, string tableName, string p_sTargetDb)
        {
            string sStudy;
            string sReturnFieldName = sFieldName;

            if (tableName.ToUpper() == "WRKFCT" && sFieldName.ToUpper() == "STUDY")
            {
                sStudy = "STUDY";
            }
            else
            {
                sStudy = sFieldName;
            }

            if (DbFactory.GetDatabaseType(p_sTargetDb) == eDatabaseType.DBMS_IS_SQLSRVR)
            {
                switch (sFieldName)
                {
                    case "RVUFEE":
                        sReturnFieldName = "[RVU/FEE]";
                        break;
                    case "DESC":
                        sReturnFieldName = "[DESC]";
                        break;
                    case "STUDYID":
                        sReturnFieldName = sStudy;
                        break;
                }
            }
            else if (DbFactory.GetDatabaseType(p_sTargetDb) == eDatabaseType.DBMS_IS_ORACLE)
            {
                switch (sFieldName)
                {
                    case "RVUFEE":
                        sReturnFieldName = "\"RVU/FEE\"";
                        break;
                    case "DESC":
                        sReturnFieldName = "\"DESC\"";
                        break;
                    case "STUDYID":
                        sReturnFieldName = sStudy;
                        break;
                    case "PERCENT":
                        sReturnFieldName = "\"PERCENT\"";
                        break;
                    case "INDICATOR":
                        sReturnFieldName = "\"INDICATOR\"";
                        break;
                    case "STATE":
                        sReturnFieldName = "\"STATE\"";
                        break;
                    case "MOD":
                        sReturnFieldName = "\"MOD\"";
                        break;
                    case "COUNT":
                        sReturnFieldName = "\"COUNT\"";
                        break;
                }
            }

            return sReturnFieldName;
        }

        private void GetNVGroupCPTAndAmount(string feeScheduleName)
        {
            string sFile, sSQL;
            StreamReader objSRdr;

            try
            {
                sFile = Path.Combine(RMConfigurationManager.GetNameValueSectionSettings("BillingReviewSystem", m_sConnStr, m_iClientId, this.UserLogin.Configuration)["ImportFeeSchedulePath"], "NVGRPAMT.TXT");//rkaur27

                DbFactory.ExecuteNonQuery(m_sConnStr, "CREATE TABLE GROUP_AMOUNT_" + feeScheduleName + " (GROUP_ID LONG,AMOUNT DOUBLE)");

                if (File.Exists(sFile))
                {
                    sSQL = "INSERT INTO GROUP_AMOUNT_" + feeScheduleName + " (GROUP_ID,AMOUNT) VALUES (";
                    using (objSRdr = new StreamReader(sFile))
                    {
                        string sLine = objSRdr.ReadLine();
                        while (sLine != null)
                        {
                            if (sLine.IndexOf(",") == 0)
                                throw new RMAppException(Globalization.GetString("BRSImportSchedule.GetNVGroupCPTAndAmount.Err", m_iClientId));

                            sLine = $"{sSQL}{sLine}";
                            DbFactory.ExecuteNonQuery(m_sConnStr, sLine);
                        }
                    }
                }
                DbFactory.ExecuteNonQuery(m_sConnStr, "CREATE UNIQUE INDEX IDX_PK ON GROUP_AMOUNT_" + feeScheduleName + " (GROUP_ID)");
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportUCR94.Err", m_iClientId), p_objEx);
            }
        }

        private static string GetCellValue(SpreadsheetDocument document, Cell cell)
        {
            SharedStringTablePart stringTablePart = document.WorkbookPart.SharedStringTablePart;

            if (cell.CellValue == null)
            {
                return string.IsNullOrEmpty(cell.InnerText) ? string.Empty : cell.InnerText;
            }

            string value = cell.CellValue.InnerXml;
            return cell.DataType != null && cell.DataType.Value == CellValues.SharedString
                ? stringTablePart.SharedStringTable.ChildElements[Int32.Parse(value)].InnerText
                : value;
        }

        private void DropFeeScheduleTable(string tableList)
        {
            string sSQL = "DROP TABLE " + tableList;
            using DbConnection objCon = DbFactory.GetDbConnection(m_sConnStr);
            objCon.Open();
            objCon.ExecuteNonQuery(sSQL);
        }
        private void UpdateUploadStatus(int feeSchtableId, int uploadStatus)
        {
            string sSQL = "UPDATE FEE_TABLES SET UPLOAD_STATUS = " + uploadStatus + " WHERE TABLE_ID = " + feeSchtableId;
            DbFactory.ExecuteNonQuery(m_sConnStr, sSQL);
        }

        #region  Implementation Using MDB Database file

        private void ImportScheduleThreadForMDB(ImportFeeScheduleModel importFeeScheduleModel)
        {
            #region local variables
            int iFeeSchedType;
            int iStateId = 0;
            string sSQL;
            string m_sFeeSchedName;
            string sTargetDb;
            string sSourceDb;
            string sStartDt = "";
            string sTargetDir;
            string sOldFileName;// Changed by pdhall4 for RMA Cloud Assignment(RMA - 35685) on 10 Mar 2017
            string m_filename;
            string sExt;
            string m_source;
            #endregion

            try
            {
                sSourceDb = m_strBRSSourcePath;
                sTargetDir = m_strBRSTargetPath;
                if (!Directory.Exists(sTargetDir))
                    Directory.CreateDirectory(sTargetDir);

                iFeeSchedType = importFeeScheduleModel.FeeScheduleType;
                m_sFeeSchedName = importFeeScheduleModel.FeeScheduleName;

                sTargetDb = String.Format("{0}\\{1}.mdb", sTargetDir, m_sFeeSchedName);
                // Changed by pdhall4 for RMA Cloud Assignment(RMA - 35685) on 10 Mar 2017
                //start
                if (bCloudDeployed)
                {
                    sOldFileName = m_sFeeSchedName;
                    m_filename = sTargetDb[(sTargetDb.LastIndexOf("\\") + 1)..];
                    sExt = m_filename[m_filename.LastIndexOf(".")..];
                    m_filename = m_filename[..m_filename.LastIndexOf(".")];
                    m_sFeeSchedName = m_filename + "_" + m_iClientId;
                    m_filename = m_filename + "_" + m_iClientId + sExt;
                    sTargetDb = string.Concat(sTargetDb.AsSpan(0, sTargetDb.LastIndexOf("\\") + 1), m_filename);
                    m_source = sTargetDb;
                }
                else
                {
                    sOldFileName = m_sFeeSchedName;
                    m_source = sTargetDb;
                }
                //end
                //Check for duplicate fee scheduleimportFeeScheduleModel.FeeScheduleName
                CheckDuplicateAndMissingFile(importFeeScheduleModel, sSourceDb);

                m_logger.LogInformation("CheckDuplicateAndMissingFile");


                ImportFeeScheduleTypes(importFeeScheduleModel, iFeeSchedType, ref iStateId, m_sFeeSchedName, sTargetDb, sSourceDb, ref sStartDt);

                m_logger.LogInformation("ImportFeeScheduleTypes");

                sSQL = "INSERT INTO BRS_FEESCHD (CALC_TYPE, DB_PATH, FEESCHD_NAME) VALUES" +
                        " (" + iFeeSchedType + ",'" + sTargetDb + "','" + sOldFileName + "')";
                DbFactory.ExecuteNonQuery(m_sConnStr, sSQL);


                UpdateFeeScheduleForMDB(importFeeScheduleModel, iFeeSchedType, ref iStateId, m_sFeeSchedName, ref sStartDt, sOldFileName, sTargetDb);
                //Changed by pdhall4 for RMA Cloud Assignment (RMA-35685) on 10 Mar 2017
                //start
                FileStoreOnCloud(sOldFileName, m_source);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportSchedule.Err", m_iClientId), p_objEx);
            }
        }

        private void UpdateFeeScheduleForMDB(ImportFeeScheduleModel importFeeScheduleModel, int iFeeSchedType, ref int iStateId, string m_sFeeSchedName, ref string sStartDt, string sOldFileName, string sTargetDb)
        {
            int iUcrPerc = 0;
            int iDefPerc = 0;
            int iCalcType = 0;
            string sSQL;

            sSQL = "SELECT COUNT(*) FROM FEE_TABLES WHERE ODBC_NAME = '" + sOldFileName + "'";
            int iFeeTblCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);

            if (iFeeTblCount == 0)
            {
                if (iFeeSchedType < 5)
                {
                    iCalcType = iFeeSchedType != 2 ? 1 : 3;
                }
                else if (iFeeSchedType > 8)
                {
                    iCalcType = 3;
                }
                else if (iFeeSchedType == 7)
                {
                    iCalcType = 4;
                }
                else
                {
                    iCalcType = 7;
                }

                LocalCache objCache = new(m_sConnStr, m_iClientId, localConfig, connectionStrings);

                StateModel stateModel = new()
                {
                    StateId = iStateId,
                    StartDate = sStartDt
                };

                SetStateID(m_sFeeSchedName, stateModel, iCalcType, objCache);

                if (iCalcType == 1)
                {
                    iUcrPerc = 1;
                    iDefPerc = 60;
                }
                else
                {
                    iUcrPerc = 0;
                    iDefPerc = 0;
                }
            }
            m_logger.LogInformation("delete fee schedule)");
            sSQL = "DELETE FROM FEE_TABLES WHERE TABLE_ID=0 AND USER_TABLE_NAME='" + sOldFileName + "'";
            DbFactory.ExecuteNonQuery(m_sConnStr, sSQL);

            string fileNameZip = "MDB_" + sOldFileName + ".zip";

            string feeScheduleZipFile = Path.Combine(StrBRSTargetPath, fileNameZip);

            string mdbFileName = Path.GetFileName(sTargetDb);

            using (ZipArchive zip = ZipFile.Open(feeScheduleZipFile, ZipArchiveMode.Create))
            {
                zip.CreateEntryFromFile(sTargetDb, mdbFileName, CompressionLevel.Optimal);
            }
            m_logger.LogInformation("SaveFileOnTempTable");
            ITempFileInterface objFile = TempFileStorageFactory.CreateInstance(StorageTypeEnumeration.TempStorageType.Database);
            SaveFileOnTempTable(m_sFeeSchedName, fileNameZip, feeScheduleZipFile, objFile);

            sSQL = "UPDATE FEE_TABLES SET " +
                      "START_DATE = '" + sStartDt + "' " +
            ",CALCULATION_TYPE = '" + iCalcType + "' " +
                      ",STATE = '" + iStateId + "' " +
                      ",UCR_PERCENTILES = '" + iUcrPerc + "' " +
                       ",ODBC_NAME = '" + sOldFileName + "' " +
                      ",DEFAULT_PERCENTILE = '" + iDefPerc + "' " +
                      "WHERE TABLE_ID =" + importFeeScheduleModel.FeeScheduleTableId;
            DbFactory.ExecuteNonQuery(m_sConnStr, sSQL);
        }

        private void SaveFileOnTempTable(string m_sFeeSchedName, string fileNameZip, string feeScheduleZipFile, ITempFileInterface objFile)
        {
            if (File.Exists(feeScheduleZipFile))
            {
                byte[] bytes = File.ReadAllBytes(feeScheduleZipFile);

                Dictionary<string, string> parms = new()
                    {
                        { "filename", fileNameZip },
                        { "ConnString", m_sConnStr },
                        { "ModuleName", "" }
                    };
                objFile.Add(parms, bytes);
                DeleteTempDirectoryFolder(feeScheduleZipFile);
                DeleteTempDirectoryFolder(Path.Combine(StrBRSTargetPath, m_sFeeSchedName + ".mdb"));
            }
        }

        private void FileStoreOnCloud(string sOldFileName, string m_source)
        {
            UserLogin objUserLogin = new(m_sUserName, m_sDataSource, m_iClientId, localConfig, connectionStrings);
            string sOutputPath = objUserLogin.objRiskmasterDatabase.GlobalDocPath.Trim();
            FileStorageType m_DocPathType;
            if (sOutputPath != "" && bCloudDeployed)
            {
                if (sOutputPath.Contains("rmas3bucket"))
                {
                    m_DocPathType = FileStorageType.S3BucketStorage;
                }
                else
                {
                    m_DocPathType = FileStorageType.DatabaseStorage;
                }
                FileStorageManager objCSCFileStorage = new(m_DocPathType, sOutputPath, m_iClientId, objUserLogin);
                _ = objCSCFileStorage.StoreFile(m_source, sOldFileName);
            }
        }

        private void ImportFeeScheduleTypes(ImportFeeScheduleModel importFeeScheduleModel, int iFeeSchedType, ref int iStateId, string m_sFeeSchedName, string sTargetDb, string sSourceDb, ref string sStartDt)
        {
            switch (importFeeScheduleModel.Provider)
            {
                case 1:
                    switch (iFeeSchedType)
                    {
                        case 0:
                            ImportUCR94ForMDB(sSourceDb, sTargetDb);
                            break;
                        case 1:
                            ImportUCR95ForMDB(sSourceDb, sTargetDb);
                            break;
                        case 2:
                            ImportWorkersCompForMDB(sSourceDb, sTargetDb, m_sFeeSchedName, ref sStartDt, ref iStateId);
                            break;
                        case 3:
                            ImportOutpatientForMDB(sSourceDb, sTargetDb);
                            break;
                        case 4:
                            ImportHCPCSForMDB(sSourceDb, sTargetDb);
                            break;
                        case 7:
                            ImportAnesthesiaForMDB(sSourceDb, sTargetDb);
                            break;
                        case 8:
                            ImportDentalForMDB(sSourceDb, sTargetDb);
                            break;
                        case 13:
                            ImportWC2000ForMDB(sSourceDb, sTargetDb, ref sStartDt, ref iStateId);
                            break;
                    }
                    break;
                case 2:
                    switch (iFeeSchedType)
                    {
                        case 19:
                            ImportOWCPForMDB(importFeeScheduleModel, sSourceDb, sTargetDb);
                            break;
                    }
                    break;
            }
        }

        private void CheckDuplicateAndMissingFile(ImportFeeScheduleModel importFeeScheduleModel, string sSourceDb)
        {
            int iNoOfFiles = 0;
            string sSQL = "SELECT FEESCHD_NAME FROM BRS_FEESCHD WHERE FEESCHD_NAME = '" + importFeeScheduleModel.FeeScheduleName + "'";
            using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL))
            {
                if (objRdr.Read())
                    throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportSchedule.DupSched", m_iClientId));

            }

            DirectoryInfo objDI = new(sSourceDb);

            switch (importFeeScheduleModel.Provider)
            {
                case 1://ingenix/Medicode
                    iNoOfFiles = objDI.GetFiles("*.dbf").Length;
                    break;
                case 2://OWCP fee sched enhancement
                    iNoOfFiles = objDI.GetFiles("*.xlsx").Length;
                    break;
            }

            if (iNoOfFiles == 0)
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportSchedule.MissingDbf", m_iClientId));
        }

        private void ImportWC2000ForMDB(string p_sSourceDb, string p_sTargetDb, ref string p_sStartDt, ref int p_iStateId)
        {
            string sStateCode;
            LocalCache objCache;

            try
            {
                m_logger.LogInformation("ImportWC2000ForMDB start");
                if (File.Exists(p_sTargetDb))
                    File.Delete(p_sTargetDb);
                m_logger.LogInformation("CreateDatabase");
                m_objWs.CreateDatabase(p_sTargetDb, LanguageConstants.dbLangGeneral,
                    DatabaseTypeEnum.dbDecrypt);
                m_objWs.Close();
                m_logger.LogInformation("sODBCConnectionString");
                string sODBCConnectionString = String.Format(@"Driver={{Microsoft Access Driver (*.mdb, *.accdb)}};Dbq={0};Uid=;Pwd=;", p_sTargetDb);
                m_logger.LogInformation("connectionstring : {conn}", sODBCConnectionString);
                m_logger.LogInformation("DbFactory.ExecuteNonQuery");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKMAS (STATE TEXT(2), STUDYID TEXT(4),EFFDATE TEXT(10), " +
                    "FEEFLAG TEXT(1), PRODCODE TEXT(2))");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKZIP (STUDYID TEXT(4), STATEID TEXT(4),BEGZIP TEXT(5), " +
                    "ENDZIP TEXT(5), GEOZIP TEXT(3),[DESC] TEXT(40), PRODCODE TEXT(2))");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKUVA (STUDYID TEXT(4), STATEID TEXT(4), " +
                    "[PROC] TEXT(7), MODIFIER TEXT(3), TOS TEXT(2), POS TEXT(2), " +
                    "SPECIALTY TEXT(2), UNIQUESUB TEXT(2), [DESC] TEXT(255), RVUFEE TEXT(20), " +
                    "FOLLUP TEXT(3), SUBCODE TEXT(3), BYREPORT TEXT(2), " +
                    "STARRED TEXT(1), QUESTION TEXT(1), ASSISTSURG TEXT(1), " +
                    "NOTCOVERED TEXT(2), INDICATOR TEXT(2), FREQUENCY TEXT(10), " +
                    "PRODCODE TEXT(2))");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKFCT (STUDYID TEXT(4), STATEID TEXT(4), " +
                    "MODIFIER TEXT(3), TOS TEXT(2), POS TEXT(2), SPECIALTY TEXT(2), " +
                    "UNIQUESUB TEXT(2), BEGPROC TEXT(7), ENDPROC TEXT(7), " +
                    "FACTOR TEXT(8), PRODCODE TEXT(2))");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKMOD (STUDYID TEXT(4), STATEID TEXT(4), " +
                    "BEGPROC TEXT(7), ENDPROC TEXT(7), MODIFIER TEXT(3), " +
                    "PERCENT TEXT(6), UNIT TEXT(5), PRODCODE TEXT(2))");

                m_logger.LogInformation("table created");


                List<string> oTableList = new()
                {
                    "WRKMAS",
                    "WRKZIP",
                    "WRKUVA",
                    "WRKFCT",
                    "WRKMOD"
                };

                m_logger.LogInformation("CopyFoxproRecordsForMDB");
                CopyFoxproRecordsForMDB(p_sSourceDb, p_sTargetDb, oTableList);

                m_logger.LogInformation("create index");
                m_logger.LogInformation("conneciton string :{sODBCConnectionString}", sODBCConnectionString);
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_ONE ON " +
                    "WRKUVA (STUDYID, STATEID, PROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_TWO ON WRKUVA (PROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_THREE ON " +
                    "WRKZIP (STUDYID, BEGZIP, ENDZIP)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_FOUR ON " +
                    "WRKFCT (STUDYID, STATEID, BEGPROC, ENDPROC, SPECIALTY)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_FIVE ON " +
                    "WRKMOD (STUDYID, STATEID, BEGPROC, ENDPROC, MODIFIER)");

                m_logger.LogInformation("done index");
                sStateCode = string.Empty;
                using (DbReader oReader = DbFactory.GetDbReader(sODBCConnectionString, "SELECT * FROM WRKMAS"))
                {
                    if (oReader.Read())
                    {
                        sStateCode = Conversion.ConvertObjToStr(oReader["STATE"])[..2];
                    }
                }
                if (sStateCode.ToUpper() == "NV")
                {
                    GetNVGroupCPTAndAmount(p_sTargetDb);
                }

                sStateCode = string.Empty;
                using (DbReader oReader = DbFactory.GetDbReader(sODBCConnectionString, "SELECT * FROM WRKFCT"))
                {
                    if (oReader.Read())
                    {
                        sStateCode = Conversion.ConvertObjToStr(oReader["STATEID"])[..2];
                    }
                }
                if (!string.IsNullOrEmpty(sStateCode))
                {
                    using DbReader oReader = DbFactory.GetDbReader(sODBCConnectionString, string.Format("SELECT * FROM WRKMAS WHERE STATE='{0}'", sStateCode));
                    objCache = new LocalCache(m_sConnStr, m_iClientId, localConfig, connectionStrings);
                    if (oReader.Read())
                    {
                        p_sStartDt = Conversion.GetDate(oReader["EFFDATE"].ToString());
                        p_iStateId = objCache.GetStateRowID(oReader["STATE"].ToString());
                    }
                }
            }
            catch (Exception p_objEx)
            {
                m_logger.LogError("ImportWC2000ForMDB Error  {message}", p_objEx.Message);
                m_logger.LogError("ImportWC2000ForMDB Error  {message}", p_objEx.StackTrace);
                m_logger.LogError("ImportWC2000ForMDB Error  {message}", p_objEx.InnerException);
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportWC2000.Err", m_iClientId), p_objEx);
            }
        }

        private void ImportUCR94ForMDB(string p_sSourceDb, string p_sTargetDb)
        {
            try
            {
                if (File.Exists(p_sTargetDb))
                    File.Delete(p_sTargetDb);
                m_objWs.CreateDatabase(p_sTargetDb, LanguageConstants.dbLangGeneral, DatabaseTypeEnum.dbDecrypt);
                m_objWs.Close();

                string sODBCConnectionString = String.Format(@"Driver={{Microsoft Access Driver (*.mdb, *.accdb)}};Dbq={0};Uid=;Pwd=;", p_sTargetDb);

                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRCPT (PROC_ TEXT(5),[DESC] TEXT(48))");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRFCT (GEOZIP TEXT(3),SPEC TEXT(2),BEGPROC TEXT(5)," +
                    "ENDPROC TEXT(5),PER50 TEXT(7),PER60 TEXT(7),PER70 TEXT(7),PER75 TEXT(7),PER80 TEXT(7)," +
                    "PER85 TEXT(7),PER90 TEXT(7),PER95 TEXT(7))");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRRVS (RVSID TEXT(3),PROC_ TEXT(5),RV TEXT(7),RVSUB TEXT(2))");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRZIP (BEGZIP TEXT(3),ENDZIP TEXT(3),GEOZIP TEXT(3)," +
                    "RVSID TEXT(3))");

                List<string> oTableList = new()
                {
                    "UCRCPT",
                    "UCRFCT",
                    "UCRRVS",
                    "UCRZIP"
                };

                CopyFoxproRecordsForMDB(p_sSourceDb, p_sTargetDb, oTableList);

                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_ONE ON UCRFCT (GEOZIP,SPEC,BEGPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_TWO ON UCRFCT (BEGPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_THREE ON UCRFCT(GEOZIP)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_FOUR ON UCRFCT(ENDPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_FIVE ON UCRCPT(PROC_)");
            }
            catch (Exception p_objEx)
            {
                m_logger.LogError("ImportUCR94ForMDB Error:  {message}", p_objEx.Message);
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportUCR94.Err", m_iClientId), p_objEx);
            }
        }

        private void ImportUCR95ForMDB(string p_sSourceDb, string p_sTargetDb)
        {
            try
            {
                if (File.Exists(p_sTargetDb))
                    File.Delete(p_sTargetDb);
                m_objWs.CreateDatabase(p_sTargetDb, LanguageConstants.dbLangGeneral, DatabaseTypeEnum.dbDecrypt);
                m_objWs.Close();

                string sODBCConnectionString = String.Format(@"Driver={{Microsoft Access Driver (*.mdb, *.accdb)}};Dbq={0};Uid=;Pwd=;", p_sTargetDb);
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRCPTCE (PROC_ TEXT(5),[DESC] TEXT(48),SUBCODE TEXT(3))");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRFCT (GEOZIP TEXT(3),SPEC TEXT(2),BEGPROC TEXT(5)," +
                    "ENDPROC TEXT(5),PER25 TEXT(7),PER30 TEXT(7),PER40 TEXT(7),PER50 TEXT(7),PER60 TEXT(7),PER70 TEXT(7),PER75 TEXT(7),PER80 TEXT(7),PER85 TEXT(7),PER90 TEXT(7),PER95 TEXT(7))");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRRVSCE (RVSID TEXT(3),PROC_ TEXT(5),RV TEXT(7)," +
                    "RVSUB TEXT(2),MOD TEXT(2))");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE UCRZIP (BEGZIP TEXT(3),ENDZIP TEXT(3),GEOZIP TEXT(3)," +
                    "[DESC] TEXT(40),ZIPAREA TEXT(40),RVSID TEXT(3))");

                List<string> oTableList = new()
                {
                    "UCRCPTCE",
                    "UCRFCT",
                    "UCRRVSCE",
                    "UCRZIP"
                };

                CopyFoxproRecordsForMDB(p_sSourceDb, p_sTargetDb, oTableList);

                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_ONE ON UCRFCT (GEOZIP,SPEC,BEGPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_TWO ON UCRFCT (BEGPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_THREE ON UCRFCT (GEOZIP)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_FOUR ON UCRFCT (ENDPROC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_FIVE ON UCRCPTCE (PROC_)");
            }
            catch (Exception p_objEx)
            {
                m_logger.LogError("ImportUCR95ForMDB Error:  {message}", p_objEx.Message);
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportUCR95.Err", m_iClientId), p_objEx);
            }
        }

        private void ImportWorkersCompForMDB(string p_sSourceDb, string p_sTargetDb, string m_sFeeSchedName, ref string p_sStartDate, ref int p_iStateId)
        {
            string sStateCode = "";
            string sStartYr;
            LocalCache objCache;

            try
            {
                if (File.Exists(p_sTargetDb))
                    File.Delete(p_sTargetDb);

                m_objWs.CreateDatabase(p_sTargetDb, LanguageConstants.dbLangGeneral, DatabaseTypeEnum.dbDecrypt);
                m_objWs.Close();

                string sODBCConnectionString = String.Format(@"Driver={{Microsoft Access Driver (*.mdb, *.accdb)}};Dbq={0};Uid=;Pwd=;", p_sTargetDb);

                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKFCT (STUDYID TEXT(3), STATEID TEXT(4), MODIFIER TEXT(3), " +
                    "TOS TEXT(2), POS TEXT(2), SPEC TEXT(2), BEGCPT TEXT(6), ENDCPT TEXT(6), FACTOR TEXT(7))");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKMAS (STATE TEXT(2), EFFDATE TEXT(6), FEEFLAG TEXT(1), " +
                    "STUDY TEXT(3))");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKMOD (STUDYID TEXT(3), STATEID TEXT(4), BEGCPT TEXT(6), " +
                    "ENDCPT TEXT(6), MODIFIER TEXT(3), PERCENT TEXT(3))");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKUVA (STUDYID TEXT(3), STATEID TEXT(4),CPT TEXT(6), " +
                    "MODIFIER TEXT(3), TOS TEXT(2), POS TEXT(2),SPEC TEXT(2), [DESC] TEXT(48), " +
                    "RLV TEXT(7), FOLLUP TEXT(3), SUBCODE TEXT(1))");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE TABLE WRKZIP (STUDY TEXT(3), BEGZIP TEXT(5),ENDZIP TEXT(5), " +
                    "STATEID TEXT(4), [DESC] TEXT(40), AREAS TEXT(40))");

                List<string> oTableList = new()
                {
                    "WRKMAS",
                    "WRKZIP",
                    "WRKUVA",
                    "WRKFCT",
                    "WRKMOD"
                };

                CopyFoxproRecordsForMDB(p_sSourceDb, p_sTargetDb, oTableList);

                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_ONE ON WRKUVA (STUDYID, STATEID, CPT)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_TWO ON WRKUVA (CPT)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE UNIQUE INDEX INDEX_THREE ON WRKZIP (STUDY, BEGZIP, ENDZIP)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_FOUR ON WRKFCT (STUDYID, STATEID, BEGCPT, ENDCPT, SPEC)");
                DbFactory.ExecuteNonQuery(sODBCConnectionString, "CREATE INDEX INDEX_FIVE ON WRKMOD (STUDYID, STATEID, BEGCPT, ENDCPT, MODIFIER)");

                using (DbReader oReader = DbFactory.GetDbReader(sODBCConnectionString, "SELECT * FROM WRKMAS"))
                {
                    if (oReader.Read())
                    {
                        sStateCode = Conversion.ConvertObjToStr(oReader["STATE"]);
                        if (sStateCode.ToUpper() == "NV")
                            GetNVGroupCPTAndAmount(p_sTargetDb);
                    }
                }

                using (DbReader oReader = DbFactory.GetDbReader(sODBCConnectionString, "SELECT STATEID FROM WRKFCT"))
                {
                    if (oReader.Read())
                    {
                        sStateCode = Conversion.ConvertObjToStr(oReader["STATEID"])[..2];
                    }
                    oReader.Close();
                    if (!string.IsNullOrEmpty(sStateCode))
                    {
                        using DbReader oDateReader = DbFactory.GetDbReader(sODBCConnectionString, string.Format("SELECT EFFDATE,STATE FROM WRKMAS WHERE STATE = '{0}'", sStateCode));
                        if (oDateReader.Read())
                        {
                            objCache = new LocalCache(m_sConnStr, m_iClientId, localConfig, connectionStrings);
                            string sVal = Conversion.ConvertObjToStr(oDateReader["EFFDATE"]);
                            sStartYr = sVal.Substring(sVal.Length - 2, 2);
                            if (Conversion.ConvertStrToInteger(sStartYr) > 50)
                                sStartYr = "19" + sStartYr;
                            else
                                sStartYr = "20" + sStartYr;
                            p_sStartDate = string.Concat(sStartYr, sVal.AsSpan(0, 4));
                            p_iStateId = objCache.GetCodeId(m_sFeeSchedName[..2].ToUpper(), objCache.GetTableName(46));
                        }
                    }
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportWorkersComp.Err", m_iClientId), p_objEx);
            }
        }

        private void ImportOutpatientForMDB(string p_sSourceDb, string p_sTargetDb)
        {
            Database objSrcDb;
            Database objDesDb;

            try
            {
                if (File.Exists(p_sTargetDb))
                    File.Delete(p_sTargetDb);

                m_objWs.CreateDatabase(p_sTargetDb, LanguageConstants.dbLangGeneral, DatabaseTypeEnum.dbDecrypt);
                objDesDb = m_objWs.OpenDatabase(p_sTargetDb, false, false, "");
                objSrcDb = m_objWs.OpenDatabase(p_sSourceDb, 0, true, "dBASE IV;");
                objDesDb.Execute("CREATE TABLE OPUCPTCE (PROC_ TEXT(5),[DESC] TEXT(48),SUBCODE TEXT(3))",
                    DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE OPUFCT (GEOZIP TEXT(3),SPEC TEXT(2),BEGPROC TEXT(5)," +
                    "ENDPROC TEXT(5),PER25 TEXT(7),PER30 TEXT(7),PER40 TEXT(7),PER50 TEXT(7),PER60 TEXT(7)," +
                    "PER70 TEXT(7),PER75 TEXT(7),PER80 TEXT(7),PER85 TEXT(7),PER90 TEXT(7),PER95 TEXT(7))",
                    DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE OPURVSCE (RVSID TEXT(3),PROC_ TEXT(5),RV TEXT(7)," +
                    "RVSUB TEXT(2),MOD TEXT(2))", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE OPUSPC (SPEC TEXT(2),[DESC] TEXT(30))",
                    DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE OPUWRD (WORD TEXT(15),CODE TEXT(5),COUNT DOUBLE)",
                    DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE OPUZIP (BEGZIP TEXT(3),ENDZIP TEXT(3),GEOZIP TEXT(3)," +
                    "[DESC] TEXT(40),ZIPAREA TEXT(40),RVSID TEXT(3))", DatabaseTypeEnum.dbDecrypt);
                CopyRecordsForMDB(objSrcDb, objDesDb);
                objDesDb.Execute("CREATE UNIQUE INDEX INDEX_ONE ON OPUFCT (GEOZIP,SPEC,BEGPROC)",
                    DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE INDEX INDEX_TWO ON OPUFCT (BEGPROC)", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE INDEX INDEX_THREE ON OPUFCT (GEOZIP)", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE INDEX INDEX_FOUR ON OPUFCT (ENDPROC)", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE UNIQUE INDEX INDEX_FIVE ON OPUCPTCE (PROC_)", DatabaseTypeEnum.dbDecrypt);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportOutpatient.Err", m_iClientId), p_objEx);
            }
        }

        private void ImportHCPCSForMDB(string p_sSourceDb, string p_sTargetDb)
        {
            Database objSrcDb;
            Database objDesDb;

            try
            {
                if (File.Exists(p_sTargetDb))
                    File.Delete(p_sTargetDb);

                m_objWs.CreateDatabase(p_sTargetDb, LanguageConstants.dbLangGeneral, DatabaseTypeEnum.dbDecrypt);
                objDesDb = m_objWs.OpenDatabase(p_sTargetDb, false, false, "");
                objSrcDb = m_objWs.OpenDatabase(p_sSourceDb, 0, true, "dBASE IV;");
                objDesDb.Execute("CREATE TABLE HCPCPTCE (PROC_ TEXT(5),[DESC] TEXT(48),SUBCODE TEXT(3))",
                    DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE HCPFCT (GEOZIP TEXT(3),SPEC TEXT(2),BEGPROC TEXT(5)," +
                    "ENDPROC TEXT(5),PER25 TEXT(7),PER30 TEXT(7),PER40 TEXT(7),PER50 TEXT(7),PER60 TEXT(7),PER70 TEXT(7),PER75 TEXT(7),PER80 TEXT(7),PER85 TEXT(7),PER90 TEXT(7),PER95 TEXT(7))", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE HCPRVSCE (RVSID TEXT(3),PROC_ TEXT(5),RV TEXT(7)," +
                    "RVSUB TEXT(2),MOD TEXT(2))", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE HCPSPC (SPEC TEXT(2),[DESC] TEXT(30))",
                    DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE HCPWRD (WORD TEXT(15),CODE TEXT(5),COUNT DOUBLE)",
                    DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE HCPZIP (BEGZIP TEXT(3),ENDZIP TEXT(3),GEOZIP TEXT(3)," +
                    "[DESC] TEXT(40),ZIPAREA TEXT(40),RVSID TEXT(3))", DatabaseTypeEnum.dbDecrypt);
                CopyRecordsForMDB(objSrcDb, objDesDb);
                objDesDb.Execute("CREATE UNIQUE INDEX INDEX_ONE ON HCPFCT (GEOZIP,SPEC,BEGPROC)",
                    DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE INDEX INDEX_TWO ON HCPFCT (BEGPROC)", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE INDEX INDEX_THREE ON HCPFCT (GEOZIP)", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE INDEX INDEX_FOUR ON HCPFCT (ENDPROC)", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE UNIQUE INDEX INDEX_FIVE ON HCPCPTCE (PROC_)", DatabaseTypeEnum.dbDecrypt);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportHCPCS.Err", m_iClientId), p_objEx);
            }
        }

        private void ImportAnesthesiaForMDB(string p_sSourceDb, string p_sTargetDb)
        {
            Database objSrcDb;
            Database objDesDb;

            try
            {
                if (File.Exists(p_sTargetDb))
                    File.Delete(p_sTargetDb);

                m_objWs.CreateDatabase(p_sTargetDb, LanguageConstants.dbLangGeneral, DatabaseTypeEnum.dbDecrypt);
                objDesDb = m_objWs.OpenDatabase(p_sTargetDb, false, false, "");
                objSrcDb = m_objWs.OpenDatabase(p_sSourceDb, 0, true, "dBASE IV;");
                objDesDb.Execute("CREATE TABLE ANECPT (CPT TEXT(5),SUBCODE TEXT(3),[DESC] TEXT(48))",
                    DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE ANECRX (CPT TEXT(5),ANE TEXT(5),ANESUB TEXT(2))",
                    DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE ANEFCT (GEOZIP TEXT(3),SPEC TEXT(2),BEGPROC TEXT(5)," +
                    "ENDPROC TEXT(5),LOBASE TEXT(7),HIBASE TEXT(7),LOMIN TEXT(7),HIMIN TEXT(7))",
                    DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE ANERVS (RVSID TEXT(3),CPT TEXT(5),RV TEXT(7)," +
                    "RVSUB TEXT(2),MOD TEXT(2))", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE ANEZIP (BEGZIP TEXT(3),ENDZIP TEXT(3),GEOZIP TEXT(3)," +
                    "[DESC] TEXT(40),ZIPAREA TEXT(40),RVSID TEXT(3))", DatabaseTypeEnum.dbDecrypt);
                CopyRecordsForMDB(objSrcDb, objDesDb);
                objDesDb.Execute("CREATE UNIQUE INDEX INDEX_ONE ON ANEFCT (GEOZIP,SPEC,BEGPROC)",
                    DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE INDEX INDEX_TWO ON ANEFCT (BEGPROC)", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE INDEX INDEX_THREE ON ANEFCT (GEOZIP)", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE INDEX INDEX_FOUR ON ANEFCT (ENDPROC)", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE UNIQUE INDEX INDEX_FIVE ON ANECPT(CPT)", DatabaseTypeEnum.dbDecrypt);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportAnesthesia.Err", m_iClientId), p_objEx);
            }
        }

        private void ImportDentalForMDB(string p_sSourceDb, string p_sTargetDb)
        {
            Database objSrcDb;
            Database objDesDb;

            try
            {
                if (File.Exists(p_sTargetDb))
                    File.Delete(p_sTargetDb);

                m_objWs.CreateDatabase(p_sTargetDb, LanguageConstants.dbLangGeneral, DatabaseTypeEnum.dbDecrypt);
                objDesDb = m_objWs.OpenDatabase(p_sTargetDb, false, false, "");
                objSrcDb = m_objWs.OpenDatabase(p_sSourceDb, 0, true, "dBASE IV;");
                objDesDb.Execute("CREATE TABLE DENADACE (PROC_ TEXT(5),[DESC] TEXT(48),SUBCODE TEXT(3))",
                    DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE DENFCT (GEOZIP TEXT(3),SPEC TEXT(2),BEGPROC TEXT(5)," +
                    "ENDPROC TEXT(5),PER25 TEXT(7),PER30 TEXT(7),PER40 TEXT(7),PER50 TEXT(7),PER60 TEXT(7)," +
                    "PER70 TEXT(7),PER75 TEXT(7),PER80 TEXT(7),PER85 TEXT(7),PER90 TEXT(7),PER95 TEXT(7))",
                    DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE DENRVSCE (RVSID TEXT(3),PROC_ TEXT(5),RV TEXT(7)," +
                    "RVSUB TEXT(2),MOD TEXT(2))", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE DENSPC (SPEC TEXT(2),[DESC] TEXT(30))",
                    DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE DENWRD (WORD TEXT(15),CODE TEXT(5),COUNT DOUBLE)",
                    DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE DENZIP (BEGZIP TEXT(3),ENDZIP TEXT(3),GEOZIP TEXT(3)," +
                    "[DESC] TEXT(40),ZIPAREA TEXT(40),RVSID TEXT(3))", DatabaseTypeEnum.dbDecrypt);
                CopyRecordsForMDB(objSrcDb, objDesDb);
                objDesDb.Execute("CREATE UNIQUE INDEX INDEX_ONE ON DENFCT(GEOZIP,SPEC,BEGPROC)", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE INDEX INDEX_TWO ON DENFCT(BEGPROC)", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE INDEX INDEX_THREE ON DENFCT (GEOZIP)", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE INDEX INDEX_FOUR ON DENFCT (ENDPROC)", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE UNIQUE INDEX INDEX_FIVE ON DENADACE (PROC_)", DatabaseTypeEnum.dbDecrypt);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportDental.Err", m_iClientId), p_objEx);
            }
        }

        private void ImportOWCPForMDB(ImportFeeScheduleModel importFeeScheduleModel, string p_sSourceDb, string p_sTargetDb)
        {
            ImportOwcpModel importOwcpModel;
            try
            {
                string sRVUname = importFeeScheduleModel.CptRvu;
                string sGPCIname = importFeeScheduleModel.Gpci;
                string sModsname = importFeeScheduleModel.Mods;

                if (File.Exists(p_sTargetDb))
                    File.Delete(p_sTargetDb);

                m_logger.LogInformation("ImportOWCPForMDB");
                m_objWs.CreateDatabase(p_sTargetDb, LanguageConstants.dbLangGeneral, DatabaseTypeEnum.dbDecrypt);
                Database objDesDb = m_objWs.OpenDatabase(p_sTargetDb, false, false, "");
                m_objWs.OpenDatabase(p_sSourceDb, 0, true, "dBASE IV;");
                objDesDb.Execute("CREATE TABLE CODE_RVU_CF (CPT TEXT(5),STATUS TEXT(1),MODIFIER TEXT(2)," +
                    "MOD_LEVEL TEXT(10),WORK_RVU TEXT(50), NF_PE_RVU TEXT(50), PE_RVU TEXT(50), MPE_RVU TEXT(50)," +
                    "CF TEXT(50), END_DATE TEXT(10) ,[DESC] TEXT(250))", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE GPCI_BY_ZIP (ZIP TEXT(5),STATE TEXT(2),MSA TEXT(5)," +
                    "WORK_GPCI TEXT(50),PE_GPCI TEXT(50),ME_GPCI TEXT(50),MSA_NAME TEXT(100))",
                    DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE TABLE MODS (MOD_LEVEL TEXT(2),MODIFIER TEXT(2),MULTIPLIER LONG)",
                    DatabaseTypeEnum.dbDecrypt);
                importOwcpModel = new ImportOwcpModel
                {
                    SourceDb = p_sSourceDb,
                    SourceFile = sRVUname,
                    TableName = "CODE_RVU_CF"
                };

                ImportExcelFileForMDB(objDesDb, importOwcpModel, "CPT,STATUS,MODIFIER,MOD_LEVEL,WORK_RVU,NF_PE_RVU,PE_RVU,MPE_RVU,CF,END_DATE,[DESC]", 1, 13, 11);

                importOwcpModel = new ImportOwcpModel
                {
                    SourceDb = p_sSourceDb,
                    SourceFile = sGPCIname,
                    TableName = "GPCI_BY_ZIP"
                };

                ImportExcelFileForMDB(objDesDb, importOwcpModel, "ZIP,STATE,MSA,WORK_GPCI,PE_GPCI,ME_GPCI,MSA_NAME", 1, 8, 7);

                importOwcpModel = new ImportOwcpModel
                {
                    SourceDb = p_sSourceDb,
                    SourceFile = sModsname,
                    TableName = "MODS"
                };

                ImportExcelFileForMDB(objDesDb, importOwcpModel, "MOD_LEVEL,MODIFIER,MULTIPLIER", 1, 9, 3);

                objDesDb.Execute("CREATE INDEX INDEX_ONE ON CODE_RVU_CF(CPT)", DatabaseTypeEnum.dbDecrypt);
                objDesDb.Execute("CREATE INDEX INDEX_TWO ON GPCI_BY_ZIP(ZIP)", DatabaseTypeEnum.dbDecrypt);

                objDesDb.Close();
                m_objWs.Close();
            }
            catch (Exception p_objEx)
            {
                m_logger.LogError("ImportOWCPForMDB Error {message}", p_objEx.Message);
                m_logger.LogError("ImportOWCPForMDB Error InnerException: {message}", p_objEx.InnerException);
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportOWCP.Err", m_iClientId), p_objEx);
            }
        }

        private void CopyFoxproRecordsForMDB(string p_sSourceDb, string p_sTargetDb, List<string> p_TableList)
        {
            string sSQL = "";
            string sSQLStudy = "";
            string strFoxProConnString = string.Format("Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=dBASE IV;User ID=Admin;Password=;", p_sSourceDb);
            string sMDBConnectionString = String.Format(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0}", p_sTargetDb);

            OleDbCommand oledbFoxproCmd;
            OleDbCommand oledbAccessCmd;
            Dictionary<string, string> dicMDBTableFieldList = new();
            Dictionary<string, List<string>> dicFoxTableFieldList = new();

            try
            {

                CheckMissingFiles(p_TableList, p_sSourceDb);

                using OleDbConnection oMDBConnection = new(sMDBConnectionString);
                oMDBConnection.Open();
                oledbAccessCmd = oMDBConnection.CreateCommand();

                using OleDbConnection oledbFoxProConn = new(strFoxProConnString);
                oledbFoxProConn.Open();
                oledbFoxproCmd = oledbFoxProConn.CreateCommand();

                //Special handling for STUDY column in WC fee schedule import
                if (p_TableList.Contains("WRKFCT"))
                {
                    oledbFoxproCmd.CommandText = "SELECT * FROM WRKFCT.dbf";

                    using OleDbDataReader oleReader = oledbFoxproCmd.ExecuteReader();
                    int iFieldCount = oleReader.FieldCount;
                    string sFieldName = string.Empty;
                    sSQLStudy = "STUDYID";
                    for (int i = 0; i < iFieldCount; i++)
                    {
                        sFieldName = oleReader.GetName(i);
                        if (sFieldName.ToUpper() == "STUDY")
                            sSQLStudy = "STUDY";
                    }
                }

                //Retrieve all the field names
                RetrievingFieldNames(p_TableList, sSQLStudy, oledbAccessCmd, dicMDBTableFieldList, dicFoxTableFieldList);

                //Copy data from Foxpro to Access database
                CopyFoxproToAccessDB(p_TableList, ref sSQL, oledbFoxproCmd, oledbAccessCmd, dicMDBTableFieldList, dicFoxTableFieldList);
            }
            catch (Exception p_objEx)
            {
                m_logger.LogError("CopyFoxproRecordsForMDB Error  {message}", p_objEx.Message);
                throw new RMAppException("Exception in CopyFoxporRecords function", p_objEx);
            }
        }

        private static void CopyFoxproToAccessDB(List<string> p_TableList, ref string sSQL, OleDbCommand oledbFoxproCmd, OleDbCommand oledbAccessCmd, Dictionary<string, string> dicMDBTableFieldList, Dictionary<string, List<string>> dicFoxTableFieldList)
        {
            foreach (string sTableName in p_TableList)
            {
                oledbFoxproCmd.CommandText = string.Format("SELECT * FROM {0}.dbf", sTableName);

                using OleDbDataReader oleReader = oledbFoxproCmd.ExecuteReader();
                sSQL = string.Format("INSERT INTO {0} ( {1} ) VALUES(", sTableName, dicMDBTableFieldList[sTableName]);
                string sColumnValue = string.Empty;

                //Insert into the fee database
                while (oleReader.Read())
                {
                    StringBuilder sValues = new();
                    foreach (string sFoxFieldName in dicFoxTableFieldList[sTableName])
                    {
                        sColumnValue = Conversion.ConvertObjToStr(oleReader[sFoxFieldName]);
                        sColumnValue = sColumnValue.Replace("'", "''");
                        if (!string.IsNullOrEmpty(Conversion.ConvertObjToStr(sValues)))
                            sValues.Append(" ,");
                        sValues.Append("'" + sColumnValue + "'");
                    }

                    oledbAccessCmd.CommandText = sSQL + Conversion.ConvertObjToStr(sValues) + ")";
                    oledbAccessCmd.ExecuteNonQuery();
                }
            }
        }

        private static void RetrievingFieldNames(List<string> p_TableList, string sSQLStudy, OleDbCommand oledbAccessCmd, Dictionary<string, string> dicMDBTableFieldList, Dictionary<string, List<string>> dicFoxTableFieldList)
        {
            foreach (string sTableName in p_TableList)
            {
                oledbAccessCmd.CommandText = string.Format("SELECT * FROM {0}", sTableName);
                using OleDbDataReader oleReader = oledbAccessCmd.ExecuteReader();
                int iFieldCount = oleReader.FieldCount;
                string sMDBFieldName = string.Empty;
                string sFoxFieldName = string.Empty;

                List<string> oFieldNameList = new();
                StringBuilder sColumns = new();
                for (int i = 0; i < iFieldCount; i++)
                {
                    sMDBFieldName = oleReader.GetName(i);
                    if (!string.IsNullOrEmpty(Conversion.ConvertObjToStr(sColumns)))
                        sColumns.Append(" ,");
                    sColumns.Append(EscapeReservedWordsForMDB(sMDBFieldName));

                    sFoxFieldName = sMDBFieldName;
                    if (sTableName.ToUpper() == "WRKFCT" && sFoxFieldName.ToUpper() == "STUDYID")
                    {
                        sFoxFieldName = sSQLStudy;
                    }
                    sFoxFieldName = MapFieldName(sFoxFieldName);

                    oFieldNameList.Add(sFoxFieldName);
                }
                dicMDBTableFieldList.Add(sTableName, Conversion.ConvertObjToStr(sColumns));
                dicFoxTableFieldList.Add(sTableName, oFieldNameList);
            }
        }

        private static void CheckMissingFiles(List<string> p_TableList, string p_sSourceDb)
        {
            StringBuilder sFileMissing = new();

            foreach (string sTableName in p_TableList)
            {
                string sFilePath = GetFoxproFilePath(p_sSourceDb, sTableName);
                if (!File.Exists(sFilePath))
                {
                    AppendToMissingFilesList(sFileMissing, sTableName);
                }
            }

            if (sFileMissing.Length > 0)
            {
                string sFileMissingExp = $"The fee tables {sFileMissing} is missing. Please upload all the files and try again. Please make sure you have uploaded all files needed for importing the fee schedule before clicking on the finish button.";
                sFileMissing.Clear();
                throw new RMAppException(sFileMissingExp);
            }
        }

        private static string GetFoxproFilePath(string p_sSourceDb, string sTableName)
        {
            return Path.Combine(p_sSourceDb, $"{sTableName}.dbf");
        }

        private static void AppendToMissingFilesList(StringBuilder sFileMissing, string sTableName)
        {
            if (sFileMissing.Length > 0)
            {
                sFileMissing.Append(" ,");
            }
            sFileMissing.Append($"{sTableName}.dbf");
        }

        private void CopyRecordsForMDB(Database p_objSourceDb, Database p_objTargetDb)
        {
            string sSQLStudy = "";
            string sFileMissing = string.Empty; //abisht MITS 10623

            try
            {
                sSQLStudy = SetStudySql(p_objSourceDb, sSQLStudy);


                //abisht MITS 10623
                foreach (TableDef objTarget in p_objTargetDb.TableDefs)
                {

                    if (objTarget.Attributes == 0 && !File.Exists(Path.Combine(p_objSourceDb.Name, objTarget.Name + ".dbf")))
                    {
                        sFileMissing = string.IsNullOrEmpty(sFileMissing) ? objTarget.Name + ".dbf" : $"{sFileMissing}, {objTarget.Name}.dbf";
                    }
                }
                foreach (TableDef objTarget in p_objTargetDb.TableDefs)
                {
                    if (objTarget.Attributes == 0)
                    {
                        if (sFileMissing != string.Empty)
                        {
                            string sFileMissingExp = "The fee tables " + sFileMissing + " is missing. Please upload all the files and try again. Please make sure you have uploaded all files needed for importing the fee schedule before clicking on the finish button.";
                            throw new RMAppException(sFileMissingExp);
                        }
                        //abisht MITS 10623 END OF CHANGES

                        CopyDataSrcToDes(p_objSourceDb, p_objTargetDb, sSQLStudy, objTarget);
                    }
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportUCR94.Err", m_iClientId), p_objEx);
            }
        }

        private static string SetStudySql(Database p_objSourceDb, string sSQLStudy)
        {
            foreach (TableDef objSrc in p_objSourceDb.TableDefs)
            {
                if (objSrc.Name.ToUpper() == "WRKFCT")
                {
                    sSQLStudy = "STUDYID";
                    foreach (Field objFld in objSrc.Fields)
                    {
                        if (objFld.Name.ToUpper() == "STUDY")
                            sSQLStudy = "STUDY";
                    }
                }
            }

            return sSQLStudy;
        }

        private void CopyDataSrcToDes(Database p_objSourceDb, Database p_objTargetDb, string sSQLStudy, TableDef objTarget)
        {
            Recordset objSrcRs = p_objSourceDb.OpenRecordset(objTarget.Name, RecordsetTypeEnum.dbOpenForwardOnly,
                                        RecordsetOptionEnum.dbForwardOnly, LockTypeEnum.dbOptimistic);
            Recordset objDestRs = p_objTargetDb.OpenRecordset(objTarget.Name, RecordsetTypeEnum.dbOpenTable,
                RecordsetOptionEnum.dbAppendOnly, LockTypeEnum.dbOptimistic);

            m_objWs.BeginTrans();
            while (!objSrcRs.EOF)
            {
                objDestRs.AddNew();
                foreach (Field objFld in objDestRs.Fields)
                {
                    string sCol;
                    if (objFld.Name.ToUpper() == "STUDYID")
                        sCol = sSQLStudy;
                    else
                    {
                        if (objFld.Name.ToUpper() == "RVUFEE")
                            sCol = "RVU/FEE";
                        else
                            sCol = objFld.Name;
                    }
                    objFld.Value = objSrcRs.Fields[sCol];
                }
                objDestRs.Update(1, false);
                objSrcRs.MoveNext();
            }
            m_objWs.CommitTrans(0);
            objDestRs.Close();
            objSrcRs.Close();
        }

        private void ImportExcelFileForMDB(Database p_objTargetDb, ImportOwcpModel importOwcpModel, string p_sFieldLst, int p_iStartCol, int p_iStartRow, int p_iEndCol)
        {
            try
            {
                StringBuilder sSQL = new();
                StringBuilder sValues = new();
                DataTable dataTable = new();
                string fileName = Path.Combine(importOwcpModel.SourceDb, importOwcpModel.SourceFile);

                using SpreadsheetDocument spreadSheetDocument = SpreadsheetDocument.Open(fileName, false);
                IEnumerable<Sheet> sheets = spreadSheetDocument.WorkbookPart.Workbook.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.Sheets>().Elements<Sheet>();
                string relationshipId = sheets.Last().Id.Value;
                WorksheetPart worksheetPart = (WorksheetPart)spreadSheetDocument.WorkbookPart.GetPartById(relationshipId);
                DocumentFormat.OpenXml.Spreadsheet.Worksheet workSheet = worksheetPart.Worksheet;
                SheetData sheetData = workSheet.GetFirstChild<SheetData>();
                IEnumerable<Row> rows = sheetData.Descendants<Row>();


                for (int iCol = 0; iCol < p_iEndCol; iCol++)
                {
                    dataTable.Columns.Add("Col" + iCol);
                }

                foreach (Row row in rows.Skip(p_iStartRow - 1))
                {
                    DataRow dataRow = dataTable.NewRow();

                    int columnIndex = 0;

                    foreach (Cell cell in row.Descendants<Cell>())
                    {
                        if (columnIndex < p_iEndCol)
                        {
                            int cellColumnIndex = (int)GetColumnIndexFromName(GetColumnName(cell.CellReference));
                            columnIndex = SetEmptyCell(dataRow, columnIndex, cellColumnIndex);
                            string strVal = GetCellValue(spreadSheetDocument, cell);
                            dataRow[columnIndex] = ParseString(strVal);
                            columnIndex++;
                        }
                    }
                    dataTable.Rows.Add(dataRow);
                }

                SaveDatatableToAccessDB(p_objTargetDb, importOwcpModel, p_sFieldLst, p_iStartCol, sSQL, sValues, dataTable);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSImportSchedule.ImportExcelFile.ImportErr", m_iClientId), p_objEx);
            }
        }


        private static string ParseString(string str)
        {
            if (int.TryParse(str, out int intValue))
                return Convert.ToString(intValue);
            else if (double.TryParse(str, out double doubleValue))
                return Convert.ToString(doubleValue);
            else return str;
        }

        private static int SetEmptyCell(DataRow dataRow, int columnIndex, int cellColumnIndex)
        {
            if (columnIndex < cellColumnIndex)
            {
                do
                {
                    dataRow[columnIndex] = "";
                    columnIndex++;
                }
                while (columnIndex < cellColumnIndex);
            }

            return columnIndex;
        }

        private static void SaveDatatableToAccessDB(Database p_objTargetDb, ImportOwcpModel importOwcpModel, string p_sFieldLst, int p_iStartCol, StringBuilder sSQL, StringBuilder sValues, DataTable dataTable)
        {
            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    sSQL.Remove(0, sSQL.Length);
                    sValues.Remove(0, sValues.Length);
                    sSQL.Append("INSERT INTO " + importOwcpModel.TableName + " (" + p_sFieldLst + ")" + " VALUES (");
                    for (int col = 0; col < row.ItemArray.Length; col++)
                    {
                        string cellValue = Conversion.ConvertObjToStr(row[col]);

                        if (col != (p_iStartCol - 1))
                            sValues.Append(" ,");

                        cellValue = cellValue.Replace("'", "''");

                        sValues.Append("'" + cellValue + "'");
                    }

                    sSQL.Append(sValues + ")");
                    p_objTargetDb.Execute(sSQL.ToString(), DatabaseTypeEnum.dbDecrypt);
                }
            }
        }

        private static void SaveDatatableToDataBase(DbCommand command, string p_sTargetTable, string p_sFieldLst, int p_iStartCol, StringBuilder sSQL, StringBuilder sValues, DataTable dataTable)
        {
            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    sSQL.Remove(0, sSQL.Length);
                    sValues.Remove(0, sValues.Length);
                    sSQL.Append("INSERT INTO " + p_sTargetTable + " (" + p_sFieldLst + ")" + " VALUES (");
                    for (int col = 0; col < row.ItemArray.Length; col++)
                    {
                        string cellValue = Conversion.ConvertObjToStr(row[col]);

                        if (col != (p_iStartCol - 1))
                            sValues.Append(" ,");

                        cellValue = cellValue.Replace("'", "''");

                        sValues.Append("'" + cellValue + "'");
                    }

                    sSQL.Append(sValues + ")");
                    command.CommandText = sSQL.ToString();
                    command.ExecuteNonQuery();
                }
            }
        }

        private static string MapFieldName(string sFieldName)
        {
            string sReturnFieldName = sFieldName;

            if (sFieldName.ToUpper() == "RVUFEE")
                sReturnFieldName = "RVU/FEE";

            return sReturnFieldName;
        }

        private static void DeleteTempDirectoryFolder(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        #endregion

        #region OpenXml Read Blank cell Data

        private static readonly List<char> letters = new() { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z', ' ' };

        public static string GetColumnName(string cellReference)
        {
            Match match = RegexCollection.CellReference().Match(cellReference);
            return match.Value;
        }

        public static int? GetColumnIndexFromName(string columnName)
        {
            int? columnIndex = null;

            string[] colLetters = RegexCollection.SplitColumn().Split(columnName);
            colLetters = colLetters.Where(s => !string.IsNullOrEmpty(s)).ToArray();

            if (colLetters.Length <= 2)
            {
                int index = 0;
                foreach (string col in colLetters)
                {
                    List<char> col1 = colLetters[index].ToCharArray()?.ToList();
                    int? indexValue = letters?.IndexOf(col1.ElementAtOrDefault(index));
                    columnIndex = GetColumnIndex(columnIndex, colLetters, index, indexValue);

                    index++;
                }
            }

            return columnIndex;
        }

        private static int? GetColumnIndex(int? columnIndex, string[] colLetters, int index, int? indexValue)
        {
            if (indexValue != -1)
            {
                if (index == 0 && colLetters.Length == 2)
                {
                    columnIndex = columnIndex == null ? (indexValue + 1) * 26 : columnIndex + ((indexValue + 1) * 26);
                }
                else
                {
                    columnIndex = columnIndex == null ? indexValue : columnIndex + indexValue;
                }
            }

            return columnIndex;
        }

        #endregion

    }
}