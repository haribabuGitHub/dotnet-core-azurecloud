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

    /// <summary>
    ///Purpose :   Shows the Per Diem's Value form
    /// </summary>
    public class BRSHospitalPerDiemValue : UtilitiesUIBase
    {
        /// <summary>
        /// Private string array variable for database field mapping
        /// </summary>
        private string[,] arrFields = {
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

        private int m_iClientId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        /// <summary>
        /// Default constructor with connection string
        /// </summary>
        /// <param name="p_sConnString">Connection String</param>
        public BRSHospitalPerDiemValue(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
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
            
            XmlNode objNode = null;
            XmlElement objNewElm = null;
            DbReader objRdr = null;
            string sSQL = "";
            LocalCache objCache = null;
            try
            {
                XMLDoc = p_objXmlDocument;
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='TableId']");
                string sTableId = objNode.InnerText;
                base.WhereClause = "TABLE_ID =" + sTableId;
                base.Get();

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='CalcTypeCode']");
                int iCalcType = Conversion.ConvertStrToInteger(objNode.InnerText);
                objCache = new LocalCache(base.ConnectString, m_iClientId, localConfig, connectionStrings);
                int iStateRowId = objCache.GetStateRowID("FL");

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='FeeSche']");
                sSQL = "SELECT USER_TABLE_NAME,TABLE_ID FROM FEE_TABLES WHERE CALC_TYPE = 13  AND STATE= " + iStateRowId + " ORDER BY USER_TABLE_NAME";
                objRdr = DbFactory.GetDbReader(base.ConnectString, sSQL);
                while (objRdr.Read())
                {
                    objNewElm = XMLDoc.CreateElement("option");
                    objNewElm.SetAttribute("value", objRdr.GetInt("TABLE_ID").ToString());
                    objNewElm.InnerText = objRdr.GetString("USER_TABLE_NAME");
                    objNode.AppendChild(objNewElm);
                }
                objRdr.Dispose();

                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSHospitalPerDiemValue.Get.Err", m_iClientId), p_objEx);
            }
            finally
            {
                if (objRdr != null)
                {
                    objRdr.Close();
                    objRdr.Dispose();
                }

                if (objCache != null)
                {
                    objCache.Dispose();
                    objCache = null;
                }
            }
        }

        public void ExtractExcelSheetValuesToDataTable(string xlsxFilePath, int flag)
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            int iCount = 0;
            using (SpreadsheetDocument spreadSheetDocument = SpreadsheetDocument.Open(xlsxFilePath, false))
            {
                WorkbookPart workbookPart = spreadSheetDocument.WorkbookPart;
                IEnumerable<Sheet> sheets = spreadSheetDocument.WorkbookPart.Workbook.GetFirstChild<Sheets>().Elements<Sheet>();
                string relationshipId = sheets.First().Id.Value;
                WorksheetPart worksheetPart = (WorksheetPart)spreadSheetDocument.WorkbookPart.GetPartById(relationshipId);
                DocumentFormat.OpenXml.Spreadsheet.Worksheet workSheet = worksheetPart.Worksheet;
                SheetData sheetData = workSheet.GetFirstChild<SheetData>();
                IEnumerable<Row> rows = sheetData.Descendants<Row>();
                foreach (Cell cell in rows.ElementAt(0))
                {
                    dt.Columns.Add(GetCellValue(spreadSheetDocument, cell));
                }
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
            }
            if ((dt != null))
            {
                DbWriter dbWriter = null;
                LocalCache objCache = null;
                try
                {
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
                finally
                {
                    if (dbWriter != null)
                    {
                        dbWriter = null;
                    }
                    if (objCache != null)
                    {
                        objCache.Dispose();
                        objCache = null;
                    }
                }
            }
        }

        public string GetCellValue(SpreadsheetDocument document, Cell cell)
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
            int iTableId = 0;
            int iFeeSche = 0;
            double dACPSurgicalStay = 0;
            double dACPNonSurgicalStay = 0;
            double dTCSurgicalStay = 0;
            double dTCNonSurgicalStay = 0;
            double dStopLossAmt = 0;
            double dStopLossPer = 0;
            double dRehab = 0;
            double dHospCarePer = 0;
            double dSchedSurgPer = 0;
            double dBillFeeSch = 0;
            double dBilledlessFeeSch = 0;
            double dNotInFeeSch = 0;
         
            DbConnection objCon = null;
            DbTransaction objTran = null;
            DbCommand objCommand = null;
            XmlNode objNode = null;
            DbReader objRdr = null;
            try
            {
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='TableId']");
                if (objNode != null)
                    iTableId = Conversion.ConvertStrToInteger(objNode.InnerText);

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='ACPSurgicalStay']");
                if (objNode != null)
                    dACPSurgicalStay = Conversion.ConvertStrToDouble(objNode.InnerText);

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='ACPNonSurgicalStay']");
                if (objNode != null)
                    dACPNonSurgicalStay = Conversion.ConvertStrToDouble(objNode.InnerText);

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='TCSurgicalStay']");
                if (objNode != null)
                    dTCSurgicalStay = Conversion.ConvertStrToDouble(objNode.InnerText);

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='TCNonSurgicalStay']");
                if (objNode != null)
                    dTCNonSurgicalStay = Conversion.ConvertStrToDouble(objNode.InnerText);

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='StopLossAmt']");
                if (objNode != null)
                    dStopLossAmt = Conversion.ConvertStrToDouble(objNode.InnerText);

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='StopLossPer']");
                if (objNode != null)
                    dStopLossPer = Conversion.ConvertStrToDouble(objNode.InnerText);

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='Rehab']");
                if (objNode != null)
                    dRehab = Conversion.ConvertStrToDouble(objNode.InnerText);

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='HospCarePer']");
                if (objNode != null)
                    dHospCarePer = Conversion.ConvertStrToDouble(objNode.InnerText);

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='SchedSurgPer']");
                if (objNode != null)
                    dSchedSurgPer = Conversion.ConvertStrToDouble(objNode.InnerText);

                objNode = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='BillFeeSch']");
                if (objNode != null)
                    dBillFeeSch = Conversion.ConvertStrToDouble(objNode.InnerText);

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='BilledlessFeeSch']");
                if (objNode != null)
                    dBilledlessFeeSch = Conversion.ConvertStrToDouble(objNode.InnerText);

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='NotInFeeSch']");
                if (objNode != null)
                    dNotInFeeSch = Conversion.ConvertStrToDouble(objNode.InnerText);

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='FeeSche']");
                if (objNode != null)
                    iFeeSche = Conversion.ConvertStrToInteger(((XmlElement)objNode).GetAttribute("value"));
                RMConfigurator objRMConfig = new RMConfigurator(localConfig);
                string userDataPath = RMConfigurator.CombineFilePath(objRMConfig.UserDataPath, "BRSSourceFolder");
                string pathCounty =  "County.xlsx";
                string pathCPT = "Cpt.xlsx";
                string CountyFile = userDataPath + "\\" + pathCounty;
                string CPTFile = userDataPath + "\\" + pathCPT;
                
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
                   ExtractExcelSheetValuesToDataTable(CountyFile,1);                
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
                objCommand.CommandText = "INSERT INTO WRCMP_PERDIEM_OPT(TABLE_ID,AC_SUR_STAY,AC_NONSUR_STAY,TC_SUR_STAY,"+
                                         "TC_NONSUR_STAY,STOP_LOSS_AMT,STOP_LOSS_PER,REHAB_PHYCH_PER,OP_HOSP_PER,OP_SCH_SURG_PER,"+
                                         "AS_GREATER_PER,AS_LESSEQUAL_PER,AS_NOTINSCHED_PER,FL_FEE_SCHED)"+
                                         "VALUES(" + iTableId +"," + dACPSurgicalStay + "," + dACPNonSurgicalStay + "," +
                                         dTCSurgicalStay + "," + dTCNonSurgicalStay + "," + dStopLossAmt + "," + dStopLossPer + "," +
                                         dRehab + "," + dHospCarePer + "," + dSchedSurgPer + "," + dBillFeeSch + "," + dBilledlessFeeSch +
                                         "," + dNotInFeeSch + "," + iFeeSche + ")";
                objCommand.ExecuteNonQuery();
                objTran.Commit();               
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                if (objTran != null)
                    objTran.Rollback();
                throw new RMAppException(Globalization.GetString("BRSHospitalPerDiemValue.Save.Err", m_iClientId), p_objEx);
            }
            finally
            {
                if (objTran != null)
                {
                    objTran.Dispose();
                    objTran = null;
                }                
                if (objRdr != null)
                {
                    objRdr.Close();
                    objRdr.Dispose();
                    objRdr = null;
                }
                objCommand = null;
                objNode = null;
                if (objCon != null)
                {
                    objCon.Dispose();
                    objCon = null;
                }
               
                
            }
        }
    }
}