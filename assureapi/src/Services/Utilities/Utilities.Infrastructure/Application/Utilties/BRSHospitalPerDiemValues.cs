namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.IO;
    using System.Linq;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Conversion = Claims.Common.Conversion;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using DocumentFormat.OpenXml.Packaging;
    using DocumentFormat.OpenXml.Spreadsheet;
    using Microsoft.Extensions.Configuration;
    using RMConfigurator = Claims.Common.RMConfigurator;
    using System.IO.Compression;
    using Claims.TempFileStorage;
    using static Claims.Models.Enums;

    /// <summary>
    ///Purpose :   Shows the Per Diem's Value form
    /// </summary>
    public class BrsHospitalPerDiemValue : UtilitiesUIBase
    {


        /// <summary>
        /// Private string array variable for database field mapping
        /// </summary>
        private readonly string[,] arrFields = {
            {"TableId","TABLE_ID"},
            {"ACPSurgicalStay","AC_SUR_STAY"},
            {"ACPNonSurgicalStay","AC_NONSUR_STAY"},
            {"TCSurgicalStay","TC_SUR_STAY"},
            {"TCNonSurgicalStay","TC_NONSUR_STAY"},
            {"StopLossAmt","STOP_LOSS_AMT"},
            {"StopLossPer", "STOP_LOSS_PER"},
            {"Rehab", "REHAB_PHYCH_PER"},
            {"HospCarePer", "OP_HOSP_PER"},
            {"SchedSurgPer", "OP_SCH_SURG_PER"},
            {"BillFeeSch", "AS_GREATER_PER"},
            {"BilledlessFeeSch", "AS_LESSEQUAL_PER"},
            {"NotInFeeSch", "AS_NOTINSCHED_PER"},
            {"FeeSche", "FL_FEE_SCHED"}
                                        };

        private readonly int m_iClientId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
	private	readonly IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Default constructor with connection string
        /// </summary>
        /// <param name="p_sConnString">Connection String</param>
        public BrsHospitalPerDiemValue(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
        {
            localConfig = configJson;
            m_iClientId = p_iClientId;
            ConnectString = p_sConnString;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }


        /// <summary>
        /// Initialize the variables and properties
        /// </summary>
        new private void Initialize()
        {
            TableName = "WRCMP_PERDIEM_OPT";
            KeyField = "TABLE_ID";
            base.InitFields(arrFields);
            base.Initialize();
        }

        /// <summary>
        /// Get the data for a particular id
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document</param>
        /// <returns>xml data and structure</returns>
        public XmlDocument Get(XmlDocument p_objXmlDocument)
        {

            XmlNode objNode;
            XmlElement objNewElm;
            string sSQL;
            LocalCache objCache;
            try
            {

                XmlElement secondSave = p_objXmlDocument.SelectNodes("//control[@name='FeeSche']").Cast<XmlElement>().LastOrDefault();
                secondSave?.SetAttribute("type", "combobox");

                XMLDoc = p_objXmlDocument;
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='TableId']");
                string sTableId = objNode.InnerText;
                base.WhereClause = "TABLE_ID =" + sTableId;
                base.Get();

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='CalcTypeCode']");
                objCache = new LocalCache(base.ConnectString, m_iClientId, localConfig, connectionStrings);
                int iStateRowId = objCache.GetStateRowID("FL");

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='FeeSche']");
                sSQL = "SELECT USER_TABLE_NAME,TABLE_ID FROM FEE_TABLES WHERE CALC_TYPE = 13  AND STATE= " + iStateRowId + " ORDER BY USER_TABLE_NAME";
                using (DbReader objRdr = DbFactory.GetDbReader(base.ConnectString, sSQL))
                {
                    while (objRdr.Read())
                    {
                        objNewElm = XMLDoc.CreateElement("option");
                        objNewElm.SetAttribute("value", objRdr.GetInt("TABLE_ID").ToString());
                        objNewElm.InnerText = objRdr.GetString("USER_TABLE_NAME");
                        objNode.AppendChild(objNewElm);
                    }
                }

                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSHospitalPerDiemValue.Get.Err", m_iClientId), p_objEx);
            }
        }

        public void ExtractExcelSheetValuesToDataTable(string xlsxFilePath, int flag)
        {
            System.Data.DataTable dt = new ();

            using (SpreadsheetDocument spreadSheetDocument = SpreadsheetDocument.Open(xlsxFilePath, false))
            {
                IEnumerable<Sheet> sheets = spreadSheetDocument.WorkbookPart.Workbook.GetFirstChild<Sheets>().Elements<Sheet>();
                string relationshipId = sheets.First().Id.Value;
                WorksheetPart worksheetPart = (WorksheetPart)spreadSheetDocument.WorkbookPart.GetPartById(relationshipId);
                DocumentFormat.OpenXml.Spreadsheet.Worksheet workSheet = worksheetPart.Worksheet;
                SheetData sheetData = workSheet.GetFirstChild<SheetData>();
                IEnumerable<Row> rows = sheetData.Descendants<Row>();
                foreach (Cell cell in rows.ElementAt(0).OfType<Cell>())
                {
                    dt.Columns.Add(GetCellValue(spreadSheetDocument, cell));
                }

                dt = FillDataTable(dt,rows, spreadSheetDocument);
            }
            if ((dt != null))
            {
                DbWriter dbWriter;

                    if (flag == 1)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            dbWriter = DbFactory.GetDbWriter(ConnectString);
                            dbWriter.Tables.Add("OUTPATIENT_COUNTY");
                            dbWriter.Fields.Add("COUNTY", dr[0].ToString());
                            dbWriter.Fields.Add("MODIFIER", dr[1].ToString());
                            dbWriter.Execute();
                        }
                    }
                    else if (flag == -1)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            dbWriter = DbFactory.GetDbWriter(ConnectString);
                            dbWriter.Tables.Add("OUTPATIENT_CPT");
                            dbWriter.Fields.Add("CPT_CODE", dr[0].ToString());
                            dbWriter.Fields.Add("BASE_RATE", dr[1].ToString());
                            dbWriter.Fields.Add("SCHEDULED", dr[2].ToString());
                            dbWriter.Execute();
                        }
                    }
            }
        }

        public static string GetCellValue(SpreadsheetDocument document, Cell cell)
        {
            SharedStringTablePart stringTablePart = document.WorkbookPart.SharedStringTablePart;
            if (cell.CellValue == null)
            {
                if (string.IsNullOrEmpty(cell.InnerText))
                    return "";
                else
                    return cell.InnerText;
            }
            string value = cell.CellValue.InnerXml;
            if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
            {
                return stringTablePart.SharedStringTable.ChildElements[Int32.Parse(value)].InnerText;
            }
            else
            {
                return value;
            }
        }

        /// <summary>
        /// Save the data for a particular id
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document</param>
        /// <returns>xml data and structure</returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument)
        {
            int iTableId;
            int iFeeSche = 0;
            double dACPSurgicalStay;
            double dACPNonSurgicalStay;
            double dTCSurgicalStay;
            double dTCNonSurgicalStay;
            double dStopLossAmt;
            double dStopLossPer;
            double dRehab;
            double dHospCarePer;
            double dSchedSurgPer;
            double dBillFeeSch;
            double dBilledlessFeeSch;
            double dNotInFeeSch;
            string uploadIdCounty;
            string uploadIdCpt;
            string fileNameCounty;
            string fileNameCpt;

            DbConnection objCon;
            DbTransaction objTran = null;
            DbCommand objCommand ;
            XmlNode objNode ;
            try
            {
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='TableId']");
                iTableId = Conversion.ConvertStrToInteger(CommonFunctions.GetNodetext(objNode));

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='ACPSurgicalStay']");
                dACPSurgicalStay = Conversion.ConvertStrToDouble(CommonFunctions.GetNodetext(objNode));

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='ACPNonSurgicalStay']");
                dACPNonSurgicalStay = Conversion.ConvertStrToDouble(CommonFunctions.GetNodetext(objNode));

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='TCSurgicalStay']");
                dTCSurgicalStay = Conversion.ConvertStrToDouble(CommonFunctions.GetNodetext(objNode));

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='TCNonSurgicalStay']");
                dTCNonSurgicalStay = Conversion.ConvertStrToDouble(CommonFunctions.GetNodetext(objNode));

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='StopLossAmt']");
                dStopLossAmt = Conversion.ConvertStrToDouble(CommonFunctions.GetNodetext(objNode));

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='StopLossPer']");
                dStopLossPer = Conversion.ConvertStrToDouble(CommonFunctions.GetNodetext(objNode));

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='Rehab']");
                dRehab = Conversion.ConvertStrToDouble(CommonFunctions.GetNodetext(objNode));

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='HospCarePer']");
                dHospCarePer = Conversion.ConvertStrToDouble(CommonFunctions.GetNodetext(objNode));

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='SchedSurgPer']");
                dSchedSurgPer = Conversion.ConvertStrToDouble(CommonFunctions.GetNodetext(objNode));

                objNode = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='BillFeeSch']");
                dBillFeeSch = Conversion.ConvertStrToDouble(CommonFunctions.GetNodetext(objNode));

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='BilledlessFeeSch']");
                dBilledlessFeeSch = Conversion.ConvertStrToDouble(CommonFunctions.GetNodetext(objNode));

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='NotInFeeSch']");
                dNotInFeeSch = Conversion.ConvertStrToDouble(CommonFunctions.GetNodetext(objNode));

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='UploadIdCounty']");
                uploadIdCounty = CommonFunctions.GetNodetext(objNode);

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='UploadIdCpt']");
                uploadIdCpt = CommonFunctions.GetNodetext(objNode);

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='FileNameCounty']");
                fileNameCounty = CommonFunctions.GetNodetext(objNode);

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='FileNameCpt']");
                fileNameCpt = CommonFunctions.GetNodetext(objNode);

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='FeeSche']");
                if (objNode != null)
                    iFeeSche = Conversion.ConvertStrToInteger(((XmlElement)objNode).GetAttribute("value"));

                RMConfigurator objRMConfig = new(localConfig);
                string userDataPath = RMConfigurator.CombineFilePath(objRMConfig.UserDataPath, "BRSSourceFolder");
                if (!string.IsNullOrEmpty(uploadIdCounty) && !string.IsNullOrEmpty(fileNameCounty))
                {
                    UploadFileSystemToTempTable(fileNameCounty, uploadIdCounty);
                    ExtractExcelFileFromTempTable(uploadIdCounty, userDataPath);
                }

                if (!string.IsNullOrEmpty(uploadIdCpt) && !string.IsNullOrEmpty(fileNameCpt))
                {
                    UploadFileSystemToTempTable(fileNameCpt, uploadIdCpt);
                    ExtractExcelFileFromTempTable(uploadIdCpt, userDataPath);
                }
              
                string pathCounty = "County.xlsx";
                string pathCPT = "Cpt.xlsx";
                string CountyFile = Path.Combine(userDataPath, pathCounty);
                string CPTFile = Path.Combine(userDataPath, pathCPT);

                if (File.Exists(CountyFile))
                {
                    objCon = DbFactory.GetDbConnection(ConnectString);
                    objCon.Open();
                    objCommand = objCon.CreateCommand();
                    objTran = objCon.BeginTransaction();
                    objCommand.Transaction = objTran;
                    objCommand.CommandType = CommandType.Text;
                    objCommand.CommandText = "DELETE FROM OUTPATIENT_COUNTY";
                    objCommand.ExecuteNonQuery();
                    objTran.Commit();
                    objCon.Dispose();
                    ExtractExcelSheetValuesToDataTable(CountyFile, 1);
                    File.Delete(CountyFile);
                }
                if (File.Exists(CPTFile))
                {
                    objCon = DbFactory.GetDbConnection(ConnectString);
                    objCon.Open();
                    objCommand = objCon.CreateCommand();
                    objTran = objCon.BeginTransaction();
                    objCommand.Transaction = objTran;
                    objCommand.CommandType = CommandType.Text;
                    objCommand.CommandText = "DELETE FROM OUTPATIENT_CPT";
                    objCommand.ExecuteNonQuery();
                    objTran.Commit();
                    objCon.Dispose();
                    ExtractExcelSheetValuesToDataTable(CPTFile, -1);
                    File.Delete(CPTFile);
                }

                objCon = DbFactory.GetDbConnection(ConnectString);
                objCon.Open();
                objCommand = objCon.CreateCommand();
                objTran = objCon.BeginTransaction();
                objCommand.Transaction = objTran;
                objCommand.CommandType = CommandType.Text;
                objCommand.CommandText = "DELETE FROM WRCMP_PERDIEM_OPT WHERE TABLE_ID=" + iTableId;
                objCommand.ExecuteNonQuery();
                objCommand.CommandText = "INSERT INTO WRCMP_PERDIEM_OPT(TABLE_ID,AC_SUR_STAY,AC_NONSUR_STAY,TC_SUR_STAY," +
                                         "TC_NONSUR_STAY,STOP_LOSS_AMT,STOP_LOSS_PER,REHAB_PHYCH_PER,OP_HOSP_PER,OP_SCH_SURG_PER," +
                                         "AS_GREATER_PER,AS_LESSEQUAL_PER,AS_NOTINSCHED_PER,FL_FEE_SCHED)" +
                                         "VALUES(" + iTableId + "," + dACPSurgicalStay + "," + dACPNonSurgicalStay + "," +
                                         dTCSurgicalStay + "," + dTCNonSurgicalStay + "," + dStopLossAmt + "," + dStopLossPer + "," +
                                         dRehab + "," + dHospCarePer + "," + dSchedSurgPer + "," + dBillFeeSch + "," + dBilledlessFeeSch +
                                         "," + dNotInFeeSch + "," + iFeeSche + ")";
                objCommand.ExecuteNonQuery();
                objTran.Commit();
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                objTran?.Rollback();
                throw new RMAppException(Globalization.GetString("BRSHospitalPerDiemValue.Save.Err", m_iClientId), p_objEx);
            }
        }

        public static DataTable FillDataTable(DataTable dt , IEnumerable<Row> rows , SpreadsheetDocument spreadSheetDocument)
        {
            int iCount = 0;

            foreach (Row row in rows) //this will also include your header row...
            {
                if (iCount > 0)
                {
                    DataRow tempRow = dt.NewRow();
                    for (int i = 0; i < row.Descendants<Cell>().Count(); i++)
                    {
                        tempRow[i] = GetCellValue(spreadSheetDocument, row.Descendants<Cell>().ElementAt(i));
                    }
                    dt.Rows.Add(tempRow);
                }
                iCount++;
            }
            return dt;
        }

        private void ExtractExcelFileFromTempTable(string uploadId, string sorucePath)
        {
            TempFileUploadConfig tempFileConfig = new()
            {
                ConnectionString = ConnectString,
                ClientId = m_iClientId
            };
            FileDetail fileDetail = GetFileByUploadId(uploadId, tempFileConfig);
            using DbReader objDbReader = DbFactory.GetDbReader(ConnectString, "SELECT ROW_ID, FILE_CONTENT, FILENAME FROM TEMP_DOCUMENT_STORAGE WHERE UPLOAD_ID= '" + uploadId + "'");

            if (objDbReader != null && fileDetail.FileContent != null)
            {
                while (objDbReader.Read())
                {
                    string dbFileName = objDbReader.GetString("FILENAME");
                    string fileName = $"{dbFileName.Split("$^$").FirstOrDefault()}{Path.GetExtension(dbFileName)}";
                    bool isXlsx = CheckXlsxFile(fileName);
                    if (!Directory.Exists(sorucePath))
                        Directory.CreateDirectory(sorucePath);
                    if (Directory.Exists(sorucePath))
                    {
                        ExtactFile(sorucePath, fileName, isXlsx, fileDetail);
                        FileStorageCommon.RemoveFileFromDB("TEMP_DOCUMENT_STORAGE", "TEMP_CHUNK_STORAGE", null, uploadId, ConnectString);
                    }
                }
            }
        }

        private static FileDetail GetFileByUploadId(string uploadId, TempFileUploadConfig tempFileConfig)
        {
            string TableName = "TEMP_DOCUMENT_STORAGE";
            string FileConentFieldName = "FILE_CONTENT";
            FileDetail fileDetail = new()
            {
                FileContent = new MemoryStream()
            };
            List<StreamedUploadDocumentType> FileContentList = new();
            StreamedUploadDocumentType fileContent = FileStorageCommon.GetFilesFromDbByUploadId(TableName, FileConentFieldName, uploadId, tempFileConfig.ConnectionString);

            if (fileContent != null && fileContent.IsChunk)
            {
                TableName = "TEMP_CHUNK_STORAGE";
                FileContentList = FileStorageCommon.GetChunksFromDb(TableName, fileContent.UploadId, tempFileConfig.ConnectionString, tempFileConfig.ClientId);
            }
            else if (fileContent != null)
            {
                FileContentList.Add(fileContent);
            }
            foreach (var strm in FileContentList)
            {
                using MemoryStream ms = new(strm.FileContents);
                ms.CopyTo(fileDetail.FileContent);
                ms.Close();
            }

            fileDetail.FileContent.Position = 0;
            return fileDetail;
        }

        private static bool CheckXlsxFile(string fileName)
        {
            bool isXlsx = false;
            if (!String.IsNullOrEmpty(fileName))
            {
                string extension = fileName.Split('.').LastOrDefault();
                if (extension != null && extension.Equals("xlsx"))
                {
                    isXlsx = true;
                }
            }
            return isXlsx;
        }

        private static void ExtactFile(string sourcePath, string fileName, bool isXlsx, FileDetail fileDetail)
        {
            if (isXlsx)
            {
                File.WriteAllBytes(Path.Combine(sourcePath, fileName), fileDetail.FileContent.ToArray());
            }
            else
            {
                using ZipArchive archive = new(fileDetail.FileContent);
                ExtractZipFiles(archive, sourcePath);
            }
        }

        private static void ExtractZipFiles(ZipArchive archive, string subDir)
        {
            foreach (ZipArchiveEntry entry in archive.Entries)
            {
                if (entry.Name != null)
                {
                    entry.ExtractToFile(Path.Combine(subDir, entry.Name));
                }
            }
        }

        private void UploadFileSystemToTempTable(string fileName,string uploadId)
        {
            string sFileStorageLocation = this.localConfig.GetValue<string>("TempFileStorageMode");
            EFileStorageType enumFileStorageType = (EFileStorageType)Enum.Parse(typeof(EFileStorageType), sFileStorageLocation);

            if (EFileStorageType.FileSystem == enumFileStorageType)
            {
                TempFileUploadConfig tempFileConfig = new()
                {
                    ClientId = m_iClientId,
                    ConnectionString = ConnectString,
                    UserLocalPath = Path.Combine(this.localConfig.GetValue<string>("BasePath"), "temp", "uploads")
                };

                if (!Directory.Exists(tempFileConfig.UserLocalPath))
                    Directory.CreateDirectory("uploads");

                List<string> files = Directory.GetFiles(Path.Combine(tempFileConfig.UserLocalPath), $"*{uploadId}*").ToList();
                if (files.Count > 1)
                {
                    TempFileSystemStorage.UploadChunksFromFileSystem(fileName, uploadId, tempFileConfig, ConnectString);
                }
                else
                {
                    using FileStream fs = File.OpenRead(Path.Combine(tempFileConfig.UserLocalPath, fileName));
                    using MemoryStream ms = new();
                    fs.CopyTo(ms);
                    ms.Position = 0;
                    TempFileSystemStorage.UploadWholeFromFileSystem(fileName, uploadId, ms, false, tempFileConfig);
                }
            }
        }
    }
}
