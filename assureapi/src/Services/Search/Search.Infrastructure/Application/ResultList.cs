// <copyright file="ResultList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System;

namespace Search.Infrastructure.Helpers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using DocumentFormat.OpenXml;
    using DocumentFormat.OpenXml.Packaging;
    using DocumentFormat.OpenXml.Spreadsheet;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Search.API.Helpers;
    using Search.Application.Models;
    using Field = Search.Application.Models.Field;

    /// <summary>
    /// Class for creating result list of search.
    /// </summary>
    public partial class ResultList
    {
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;
        private readonly UserLogin objUserLogin = null;
        private readonly long pageCount = 0;
        private readonly Hashtable messageSettings = null;
        private string attachedRecord = string.Empty;
        private string databaseType = string.Empty;
        private int caseSen = 0;

        /// <summary>
        /// Initializes a new instance of the <see cref="ResultList"/> class.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configuration">The client ids.</param>
        /// <param name="connectionStrings">The connection strings.</param>
        /// <param name="authToken">The authentication token.</param>
        public ResultList(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            this.objUserLogin = userLogin;
            this.connectionStrings = connectionStrings;
            this.configuration = configuration;
            this.messageSettings = RMConfigurationSettings.GetRMMessages(userLogin.objRiskmasterDatabase.ConnectionString, this.objUserLogin.ClientId, this.objUserLogin.Configuration, this.objUserLogin.objUser.NlsCode, this.objUserLogin.AuthToken);
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is Hierarchy section.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is org sec; otherwise, <c>false</c>.
        /// </value>
        public bool IsOrgSec { get; set; } = false;

        /// <summary>
        /// Gets or sets cntcriteria.
        /// </summary>
        internal int Cntcriteria { get; set; }

        /// <summary>
        /// Gets or sets dictParamsQuery.
        /// </summary>
        internal Dictionary<string, object> DictParamsQuery { get; set; }

        /// <summary>
        /// Searches the run.
        /// </summary>
        /// <param name="objSearchRun">The object search run.</param>
        /// <param name="isPayAdvanceSearch">isPayAdvanceSearch.</param>
        /// <param name="httpContextAccessor">HttpContextAccessor.</param>
        /// <param name="pageSize">pageSize.</param>
        /// <param name="sortOrder">sortOrder.</param>
        /// <returns>Search Results.</returns>
        public Application.Models.Results SearchRun(SearchRun objSearchRun, bool isPayAdvanceSearch, IHttpContextAccessor httpContextAccessor, int pageSize, string sortOrder)
        {
            Application.Models.Results objSearchResultList = null;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);
            objSearchRun.PageSize = pageSize.ToString();
            bool ret = this.DoSearch(string.Empty, objSearchRun, ref objSearchResultList, isPayAdvanceSearch, httpContextAccessor, sortOrder);

            if (ret && this.pageCount > 0)
            {
                objResultListHelper.GetResultPage(Convert.ToInt64(objSearchRun.RowStart), objSearchResultList);
            }

            return objSearchResultList;
        }

        /// <summary>
        /// Gets the records per page.
        /// </summary>
        /// <returns>Records per Page.</returns>
        public int GetRecordsPerPage()
        {
            int returnValue = 0;
            StringBuilder sqlQuery = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            sqlQuery.AppendFormat("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = {0}", "~sSearchUserLimit~");
            dictParams.Add("sSearchUserLimit", "SRCH_USER_LIMIT");
            using (DbReader objReader = DbFactory.ExecuteReader(this.objUserLogin.objRiskmasterDatabase.ConnectionString, sqlQuery.ToString(), dictParams))
            {
                if (objReader.Read())
                {
                    returnValue = Conversion.ConvertObjToInt(objReader.GetValue("STR_PARM_VALUE"), this.objUserLogin.ClientId);
                    if (returnValue < 10)
                    {
                        returnValue = 10;
                    }
                }
                else
                {
                    returnValue = 10;
                }
            }

            return returnValue;
        }

        /// <summary>
        /// Creates the search report.
        /// </summary>
        /// <param name="listData">The PDF document path.</param>
        /// <param name="claimsGridState">The grid state.</param>
        /// <returns>Search Report.</returns>
        /// <exception cref="RMAppException">An error has occurred generating Report.</exception>
        public MemoryStream PrintSearchList(dynamic listData, ClaimsGridState claimsGridState)
        {
            MemoryStream objMemoryStream;
            Dictionary<string, float> headerList = new Dictionary<string, float>();
            Dictionary<string, float> footerList = new Dictionary<string, float>();
            List<List<PrinterEntity>> bodyList = new List<List<PrinterEntity>>();
            List<PrinterEntity> rowList;
            List<string> columnName = new List<string>();
            try
            {
                SysParms objSysSetting = new SysParms(this.objUserLogin.objRiskmasterDatabase.ConnectionString, this.objUserLogin.ClientId, this.objUserLogin.Configuration, this.connectionStrings);
                string sCompanyName = objSysSetting.SysSettings.ClientName;
                PrinterUtility printUtility = new PrinterUtility("Search", sCompanyName, this.objUserLogin.objUser.NlsCode, this.objUserLogin.Configuration, this.messageSettings, this.objUserLogin.ClientId, "Arial");
                RMConfigurator objRMConfig = new RMConfigurator(this.objUserLogin.Configuration);
                string sPath = RMConfigurator.CombineFilePath(objRMConfig.TempPath, "Search");
                int headerPosition = 5;

                foreach (var column in claimsGridState.Columns)
                {
                    headerList.Add(column.HeaderName, headerPosition);
                    columnName.Add(column.Field);
                    headerPosition += 5;
                }

                foreach (var row in listData)
                {
                    rowList = new List<PrinterEntity>();
                    IDictionary<string, object> keyValuePairs = row as IDictionary<string, object>;
                    foreach (var column in columnName)
                    {
                        rowList.Add(new PrinterEntity(7, Conversion.ConvertObjToStr(keyValuePairs[column])));
                    }

                    bodyList.Add(rowList);
                }

                footerList.Add(this.messageSettings["DEF_NOTE"].ToString(), 7.5f);
                footerList.Add(this.messageSettings["DEF_RMPROPRIETARY"].ToString(), 7.5f);
                footerList.Add(this.messageSettings["DEF_NAME"].ToString(), 7.5f);
                footerList.Add(this.messageSettings["DEF_RMCOPYRIGHT"].ToString(), 7.5f);
                footerList.Add(this.messageSettings["DEF_RMRIGHTSRESERVED"].ToString(), 7.5f);

                Tuple<string, string, bool, bool, float, float, bool> tuple = new Tuple<string, string, bool, bool, float, float, bool>(sPath, objRMConfig.UserDataPath, true, true, 10, 20, false);
                objMemoryStream = printUtility.CreatePDFList(tuple, headerList, bodyList, footerList, true);
                return objMemoryStream;
            }
            catch (RMAppException p_objExp)
            {
                throw new RMAppException(Globalization.GetString("ResultList.SearchRun.Search", this.objUserLogin.ClientId), p_objExp);
            }
        }

        /// <summary>
        /// Creates the search excel report.
        /// </summary>
        /// <param name="listData">The object for listdata.</param>
        /// <param name="objSearchResultList">The object search result list.</param>
        /// <param name="pdfDocPath">The PDF document path.</param>
        /// <param name="strSearchFor">The string search for.</param>
        /// <param name="claimsGridState">The claims grid state.</param>
        /// <returns>search excel report.</returns>
        public MemoryStream CreateSearchExcelReport(dynamic listData, ref Application.Models.Results objSearchResultList, ref string pdfDocPath, string strSearchFor, ClaimsGridState claimsGridState)
        {
            DataTable dataSearch = new DataTable();
            MemoryStream objMemoryStream = new MemoryStream();
            List<ClaimsGridColumns> lstcolnames = claimsGridState.Columns;
            var objRows2 = objSearchResultList.List;
            int i = 0;
            string[] arrCol;
            string[] arrColName;
            arrCol = new string[lstcolnames.Count];
            arrColName = new string[lstcolnames.Count];
            string reportFilePath = string.Empty;
            ArrayList dataTypes = null;

            foreach (ClaimsGridColumns lstColumnHeader in lstcolnames)
            {
                if (lstColumnHeader.Visible)
                {
                    arrCol[i] = lstColumnHeader.HeaderName;
                    arrColName[i] = lstColumnHeader.Field;
                    dataSearch.Columns.Add(lstColumnHeader.HeaderName);
                    i++;
                }
            }

            foreach (var objRow in objRows2)
            {
                this.ObjectRowsForExcelReport(dataSearch, objRow, arrCol);
            }

            if (dataSearch.Rows.Count > 0)
            {
                RMConfigurator objRMConfigurator = new RMConfigurator(this.objUserLogin.Configuration);
                reportFilePath = RMConfigurator.CombineFilePath(objRMConfigurator.BasePath, "temp\\SearchResultReport\\SearchResultReport" + "_" + Conversion.GetOverRideDate(this.objUserLogin.ClientId, this.configuration, this.objUserLogin.ConnectionStrings).ToString("yyyyMMddHHmmss") + "_temp" + ".xlsx");
                if (File.Exists(reportFilePath))
                {
                    File.Delete(reportFilePath);
                }

                File.Copy(RMConfigurator.CombineFilePath(objRMConfigurator.BasePath, "temp\\SearchResultReport\\SearchResultReportTemplate.xlsx"), reportFilePath, true);
                this.OpenExcelDocument(dataSearch, reportFilePath, dataTypes);
                pdfDocPath = reportFilePath;
            }

            using (FileStream objFileStream = new FileStream(reportFilePath, FileMode.Open))
            {
                objMemoryStream.SetLength(objFileStream.Length);
                objFileStream.Read(objMemoryStream.GetBuffer(), 0, (int)objFileStream.Length);
            }

            return objMemoryStream;
        }

        /// <summary>
        /// Creates the search excel report.
        /// </summary>
        /// <param name="dataSearch">The object for listdata.</param>
        /// <param name="objRow">The object search result list.</param>
        /// <param name="arrCol">The PDF document path.</param>
        public void ObjectRowsForExcelReport(DataTable dataSearch, dynamic objRow, string[] arrCol)
        {
            DataRow row = dataSearch.NewRow();
            var objRows = (IDictionary<string, object>)objRow;
            foreach (var keyValue in objRows)
            {
                foreach (string arr in arrCol)
                {
                    if (arr != null && ConstGlobals.ReplaceSpecialCharacterToWords(arr) == keyValue.Key)
                    {
                        row[arr] = keyValue.Value;
                    }
                }
            }

            dataSearch.Rows.Add(row);
        }

        /// <summary>
        /// Exports the search.
        /// </summary>
        /// <param name="listData">The user identifier.</param>
        /// <param name="objSearchResultList">The object search result list.</param>
        /// <param name="objSearchRun">The object search run.</param>
        /// <param name="claimsGridState">The claims grid state.</param>
        /// <param name="pdfDocPath">The PDF document path.</param>
        /// <param name="httpContextAccessor"> Http Context Accessor.</param>
        /// <param name="paramTuple"> Param Tuple.</param>
        /// <returns>Export Search Results.</returns>
        public MemoryStream ExportSearch(dynamic listData, ref Application.Models.Results objSearchResultList, SearchRun objSearchRun, ClaimsGridState claimsGridState, ref string pdfDocPath, IHttpContextAccessor httpContextAccessor, Tuple<int, string> paramTuple)
        {
            MemoryStream objMemoryStream;
            DbConnection objConn = null;
            string strFormName = string.Empty;
            string strTmp;
            bool isPayAdvanceSearch = false;
            int pageSize = paramTuple.Item1;
            string sortOrder = paramTuple.Item2;
            try
            {
                if (objSearchRun.FormName != string.Empty)
                {
                    strTmp = objSearchRun.FormName;
                    strTmp = string.Concat(strTmp.Substring(0, 1).ToUpper(), strTmp.AsSpan(1));
                    strFormName = strTmp + " Search";
                }

                if (pageSize < 1)
                {
                    this.GetRecordsPerPage();
                }

                this.DoSearch(string.Empty, objSearchRun, ref objSearchResultList, isPayAdvanceSearch, httpContextAccessor, sortOrder);
                objMemoryStream = this.CreateSearchExcelReport(listData, ref objSearchResultList, ref pdfDocPath, strFormName, claimsGridState);
                return objMemoryStream;
            }
            catch (RMAppException p_objException)
            {
                throw new RMAppException(Globalization.GetString("ResultList.SearchRun.Search", this.objUserLogin.ClientId), p_objException);
            }
            finally
            {
                if (objConn != null)
                {
                    objConn.Close();
                    objConn.Dispose();
                }
            }
        }

        private static void AddNullCriteriaForLookUp(Field objField, ref string criteria, string codelistSearchValue, string searchOperator)
        {
            string[] arr = codelistSearchValue.Split(",");
            if (arr != null && arr.Any(x => x == null || x.ToLower() == "null" || x == string.Empty))
            {
                GetNullOperator(searchOperator, out string nullOperator, out string nullCondition);
                criteria = criteria + " " + nullCondition + " " + objField.Table + "." + objField.Name + " " + nullOperator + " NULL";
            }
        }

        private static string GetSearchOperatorForSearchInputArray(string searchOperator, out string nullOperator, out string nullCondition)
        {
            // For operators other than = and <>, the default operator for null will be IS and condition will be OR
            nullOperator = "IS";
            nullCondition = "OR";
            if (searchOperator == "=" || searchOperator.ToUpper() == "IN")
            {
                searchOperator = "IN";
                nullOperator = "IS";
                nullCondition = "OR";
            }
            else if (searchOperator == "<>" || searchOperator.ToUpper() == "NOT IN")
            {
                searchOperator = "NOT IN";
                nullOperator = "IS NOT";
                nullCondition = "AND";
            }

            return searchOperator;
        }

        [GeneratedRegex(@"^-?\d+$")]

        private static partial Regex positiveNegativeNumeric();

        private static void UpdateSearchInputValueIfNull(Field objField)
        {
            if (objField.SearchInputValue == null)
            {
                objField.SearchInputValue = string.Empty;
            }
        }

        private static string GetSearchValueForLookUp(Field objField, string searchValue)
        {
            string temp = string.Empty;
            if (objField.Table == "WPA_DIARY_ENTRY" && (objField.Name == "NON_ROUTE_FLAG" || objField.Name == "NON_ROLL_FLAG"))
            {
                if (objField.SearchInputValue.Contains("Yes"))
                {
                    temp = "-1";
                }
                else if (objField.SearchInputValue.Contains("No"))
                {
                    temp = "0";
                }
            }
            else
            {
                temp = searchValue;
            }

            return temp;
        }

        private static void UpdateCriteriaWithAndCondition(ref string criteria)
        {
            if (criteria != string.Empty)
            {
                criteria += " AND ";
            }
        }

        private static string GetCodeListSearchValue(Field objField)
        {
            string searchValue = string.Empty;
            if (objField.CodeList != null)
            {
                searchValue = objField.CodeList;
            }

            return searchValue;
        }

        private static void GetNullOperator(string searchOperator, out string nullOperator, out string nullCondition)
        {
            // For operators other than = and <>, the default operator for null will be IS and condition will be OR
            nullOperator = "IS";
            nullCondition = "OR";
            if (searchOperator == "=" || searchOperator.ToUpper() == "IN")
            {
                nullOperator = "IS";
                nullCondition = "OR";
            }
            else if (searchOperator == "<>" || searchOperator.ToUpper() == "NOT IN")
            {
                nullOperator = "IS NOT";
                nullCondition = "AND";
            }
        }

        private bool CheckForNumeric(string searchValue, string objFieldText)
        {
            Regex regex = positiveNegativeNumeric();
            if (searchValue.ToLower() == "null")
            {
                return false;
            }
            else if (regex.IsMatch(searchValue))
            {
                return true;
            }
            else
            {
                string message = string.Format(Globalization.GetString("ResultList.PrepareParameterizedInClauseForNumeric.ParseError", this.objUserLogin.ClientId), objFieldText);
                throw new RMAppException(message);
            }
        }

        /// <summary>
        /// Opens the excel document.
        /// </summary>
        /// <param name="dt">The data table.</param>
        /// <param name="xlsxFilePath">The XLSX file path.</param>
        /// <param name="dataTypes">The data types.</param>
        private void OpenExcelDocument(DataTable dt, string xlsxFilePath, ArrayList dataTypes)
        {
            UInt32Value currencyStyleId;
            using (SpreadsheetDocument myWorkbook = SpreadsheetDocument.Open(xlsxFilePath, true))
            {
                WorkbookPart workbookPart = myWorkbook.WorkbookPart;
                Stylesheet styleSheet = workbookPart.WorkbookStylesPart.Stylesheet;
                currencyStyleId = this.CreateCellFormat(styleSheet, null, null, UInt32Value.FromUInt32(7));
                this.InsertValuesInSheets("SearchResultReport", workbookPart, dt, currencyStyleId, dataTypes);
                workbookPart.Workbook.Save();
            }
        }

        /// <summary>
        /// Inserts the values in sheets.
        /// </summary>
        /// <param name="sheetName">Name of the sheet.</param>
        /// <param name="workbookPart">The workbook part.</param>
        /// <param name="dt">The data table.</param>
        /// <param name="currencyStyleId">The currency style identifier.</param>
        /// <param name="dataTypes">The data types.</param>
        private void InsertValuesInSheets(string sheetName, WorkbookPart workbookPart, DataTable dt, UInt32Value currencyStyleId, ArrayList dataTypes)
        {
            WorksheetPart worksheetPart = null;
            UInt32Value headerStyleId;

            Sheet ss = workbookPart.Workbook.Descendants<Sheet>().SingleOrDefault(s => s.Name == sheetName);
            if (ss != null)
            {
                worksheetPart = !string.IsNullOrEmpty(sheetName) ? (WorksheetPart)workbookPart.GetPartById(ss.Id) : workbookPart.WorksheetParts.FirstOrDefault();
            }

            if (worksheetPart != null)
            {
                SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();
                Row header = new Row();
                header.RowIndex = 1U;
                Stylesheet styleSheet = workbookPart.WorkbookStylesPart.Stylesheet;
                DocumentFormat.OpenXml.Spreadsheet.Font font = new DocumentFormat.OpenXml.Spreadsheet.Font();
                double? fontSize = 12;
                FontSize size = new FontSize()
                {
                    Val = fontSize.Value,
                };
                font.Append(new List<OpenXmlElement>() { size });
                Bold bold = new Bold();
                font.Append(new List<OpenXmlElement>() { bold });
                styleSheet.Fonts.Append(new List<OpenXmlElement>() { font });
                UInt32Value resultFonts = styleSheet.Fonts.Count;
                styleSheet.Fonts.Count++;

                System.Drawing.Color fillColor = System.Drawing.Color.LightBlue;
                Fill fill = new Fill(new List<OpenXmlElement>()
                {
                    new PatternFill(new List<OpenXmlElement>()
                    {
                         new ForegroundColor()
                         {
                             Rgb = new HexBinaryValue()
                             {
                                 Value =
                                 System.Drawing.ColorTranslator.ToHtml(
                                     System.Drawing.Color.FromArgb(
                                         fillColor.A,
                                         fillColor.R,
                                         fillColor.G,
                                         fillColor.B)).Replace("#", string.Empty),
                             },
                         },
                    })
                    {
                        PatternType = PatternValues.Solid,
                    },
                });

                styleSheet.Fills.Append(new List<OpenXmlElement>() { fill });
                UInt32Value resultFill = styleSheet.Fills.Count;
                styleSheet.Fills.Count++;

                headerStyleId = this.CreateCellFormat(styleSheet, resultFonts, resultFill, UInt32Value.FromUInt32(7));

                foreach (DataColumn column in dt.Columns)
                {
                    Cell headerCell = this.CreateHeaderTextCell(column.ColumnName, headerStyleId);
                    header.AppendChild(headerCell);
                }

                sheetData.AppendChild(header);

                var excelRows = sheetData.Descendants<Row>().ToList();
                int excelRowIndex = 2;
                for (int rowIndexInTable = 0; rowIndexInTable < dt.Rows.Count; rowIndexInTable++)
                {
                    if (excelRowIndex >= excelRows.Count)
                    {
                        Row contentRow = this.CreateContentRow(excelRowIndex, dt.Rows[rowIndexInTable], dt.Columns.Count, currencyStyleId, dataTypes);
                        sheetData.AppendChild(contentRow);
                    }
                    else
                    {
                        this.InsertValuesInSheetSubMethod(excelRows, excelRowIndex, dt, rowIndexInTable);
                    }

                    excelRowIndex++;
                }

                worksheetPart.Worksheet.Save();
            }
        }

        private void InsertValuesInSheetSubMethod(List<Row> excelRows, int excelRowIndex, DataTable dt, int rowIndexInTable)
        {
            var cells = excelRows[excelRowIndex].Descendants<Cell>().ToList();
            for (int colIndexInTable = 0; colIndexInTable < dt.Columns.Count; colIndexInTable++)
            {
                Cell cell;
                if (colIndexInTable >= cells.Count)
                {
                    cell = new Cell();
                    excelRows[excelRowIndex].AppendChild(this.AddValueToCell(cell, dt.Rows[rowIndexInTable][colIndexInTable].ToString()));
                }
                else
                {
                    if (cells.Count == 1)
                    {
                        cell = new Cell();
                        excelRows[excelRowIndex].InsertAt(this.AddValueToCell(cell, dt.Rows[rowIndexInTable][colIndexInTable].ToString()), 0);
                    }
                    else
                    {
                        cell = cells[colIndexInTable];
                        this.AddValueToCell(cell, dt.Rows[rowIndexInTable][colIndexInTable].ToString());
                    }
                }
            }
        }

        /// <summary>
        /// Creates the content row.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="dr">The data row.</param>
        /// <param name="headerColumnsCount">The header columns count.</param>
        /// <param name="currencyFormatId">The currency format identifier.</param>
        /// <param name="dataTypes">The data types.</param>
        /// <returns>Row Cell.</returns>
        private Row CreateContentRow(int index, DataRow dr, int headerColumnsCount, UInt32Value currencyFormatId, ArrayList dataTypes)
        {
            Row r = new Row();
            r.RowIndex = (uint)index;
            for (int i = 0; i < headerColumnsCount; i++)
            {
                Cell c;
                if (dataTypes == null)
                {
                    c = this.CreateTextCell(dr[i].ToString());
                }
                else
                {
                    switch (dataTypes[i].ToString())
                    {
                        case "string":
                            c = this.CreateTextCell(dr[i].ToString());
                            break;
                        case "Number":
                            c = this.CreateNumberCell(dr[i].ToString());
                            break;
                        case "Currency":
                            c = this.CreateValueCell(dr[i], currencyFormatId);
                            break;
                        default:
                            c = this.CreateTextCell(dr[i].ToString());
                            break;
                    }
                }

                r.AppendChild(c);
            }

            return r;
        }

        /// <summary>
        /// Creates the value cell.
        /// </summary>
        /// <param name="cellValue">The cell value.</param>
        /// <param name="styleIndex">Index of the style.</param>
        /// <returns>Value Cell.</returns>
        private Cell CreateValueCell(object cellValue, uint? styleIndex)
        {
            Cell cell = new Cell();
            CellValue value = new CellValue();
            value.Text = cellValue.ToString();
            if (styleIndex.HasValue)
            {
                cell.StyleIndex = styleIndex.Value;
            }

            cell.AppendChild(value);

            return cell;
        }

        /// <summary>
        /// Creates the number cell.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>Number Cell.</returns>
        private Cell CreateNumberCell(string text)
        {
            Cell c = new Cell();
            c.DataType = CellValues.Number;
            c.CellValue = new CellValue(text);
            return c;
        }

        /// <summary>
        /// Creates the text cell.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>Text Cell.</returns>
        private Cell CreateTextCell(string text)
        {
            Cell c = new Cell();
            c.DataType = CellValues.InlineString;
            InlineString inlineString = new InlineString();
            Text t = new Text();
            t.Text = text;
            inlineString.AppendChild(t);
            c.AppendChild(inlineString);

            return c;
        }

        /// <summary>
        /// Creates the header text cell.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="styleIndex">Index of the style.</param>
        /// <returns>Header Text Cell.</returns>
        private Cell CreateHeaderTextCell(string text, uint? styleIndex)
        {
            Cell c = new Cell();
            c.DataType = CellValues.InlineString;
            if (styleIndex.HasValue)
            {
                c.StyleIndex = styleIndex.Value;
            }

            InlineString inlineString = new InlineString();
            Text t = new Text();

            t.Text = text;
            inlineString.AppendChild(t);
            c.AppendChild(inlineString);

            return c;
        }

        /// <summary>
        /// Adds the value to cell.
        /// </summary>
        /// <param name="cell">The cell.</param>
        /// <param name="text">The text.</param>
        /// <returns>Value Cell.</returns>
        private Cell AddValueToCell(Cell cell, string text)
        {
            cell.DataType = CellValues.InlineString;
            cell.RemoveAllChildren();
            InlineString inlineString = new InlineString();
            Text t = new Text();
            t.Text = text;
            inlineString.AppendChild(t);
            cell.AppendChild(inlineString);

            return cell;
        }

        /// <summary>
        /// Creates the cell format.
        /// </summary>
        /// <param name="styleSheet">The style sheet.</param>
        /// <param name="fontIndex">Index of the font.</param>
        /// <param name="fillIndex">Index of the fill.</param>
        /// <param name="numberFormatId">The number format identifier.</param>
        /// <returns>Cell Format.</returns>
        private UInt32Value CreateCellFormat(Stylesheet styleSheet, UInt32Value fontIndex, UInt32Value fillIndex, UInt32Value numberFormatId)
        {
            CellFormat cellFormat = new CellFormat();
            if (fontIndex != null)
            {
                cellFormat.FontId = fontIndex;
            }

            if (fillIndex != null)
            {
                cellFormat.FillId = fillIndex;
            }

            if (numberFormatId != null)
            {
                cellFormat.NumberFormatId = numberFormatId;
                cellFormat.ApplyNumberFormat = BooleanValue.FromBoolean(true);
            }

            styleSheet.CellFormats.Append(new List<OpenXmlElement>() { cellFormat });

            UInt32Value result = styleSheet.CellFormats.Count;
            styleSheet.CellFormats.Count++;

            return result;
        }

        /// <summary>
        /// Does the search.
        /// </summary>
        /// <param name="resultsPath">The results path.</param>
        /// <param name="objSearchRun">The object search run.</param>
        /// <param name="objSearchResultList">The object search result list.</param>
        /// <param name="isPayAdvanceSearch">isPayAdvanceSearch.</param>
        /// <param name="httpContextAccessor">HttpContextAccessor.</param>
        /// <param name="sortOrder">sortOrder.</param>
        /// <returns>Search Results.</returns>
        private bool DoSearch(string resultsPath, SearchRun objSearchRun, ref Application.Models.Results objSearchResultList, bool isPayAdvanceSearch, IHttpContextAccessor httpContextAccessor, string sortOrder)
        {
            LocalCache objCache = null;
            SysSettings objSysSettings = null;
            try
            {
                SearchXml objSearch = new SearchXml(this.objUserLogin, this.configuration, this.connectionStrings);
                SearchResults objSearchResults = new SearchResults(this.configuration, this.connectionStrings, this.objUserLogin);
                ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);
                List<string> arrlstDisplayTables = new List<string>();
                List<string> arrlstQueryTables = new List<string>();
                List<string> arrlstDisplayFields = new List<string>();
                List<string> arrlstTextSuppFields = new List<string>();
                Dictionary<string, string> dTempTables = new Dictionary<string, string>();
                SearchRender objGetSearchJSON = new SearchRender();
                objCache = new LocalCache(this.objUserLogin.objRiskmasterDatabase.ConnectionString, this.objUserLogin.ClientId, this.configuration, this.connectionStrings);

                int viewId = objResultListHelper.SetViewID(objSearchRun);
                objSysSettings = new SysSettings(this.objUserLogin.objRiskmasterDatabase.ConnectionString, this.objUserLogin.ClientId, this.configuration, this.connectionStrings);

                this.SetDatabasetype(objSysSettings);
                if (!string.IsNullOrEmpty(objSearchRun.CodeFieldRestrict))
                {
                    objResultListHelper.GetCodeFieldRestricted(objSearchRun);
                }

                objGetSearchJSON.ViewID = viewId;
                objGetSearchJSON.CatId = objSearchRun.CatId.ToString();
                objSearch.GetSearchJson(objGetSearchJSON, objSearchRun, this.caseSen, isPayAdvanceSearch);
                string searchJustFieldNames = string.Empty;
                string criteriaAddendum = string.Empty;
                objSearchRun.TableRestrict = string.IsNullOrEmpty(objSearchRun.TableRestrict) ? string.Empty : objSearchRun.TableRestrict;
                switch (Convert.ToInt32(objGetSearchJSON.CatId))
                {
                    case ConstGlobals.CLAIMSEARCH:
                        objResultListHelper.AddUnique(arrlstQueryTables, "CLAIM");
                        criteriaAddendum = "CLAIM.CLAIM_ID";
                        searchJustFieldNames = "CLAIM.EVENT_ID,CLAIM.LINE_OF_BUS_CODE,CLAIM.CLAIM_ID";
                        objResultListHelper.SetSearchQueryTable(objGetSearchJSON, arrlstQueryTables);

                        break;
                    case ConstGlobals.ENTITYSEARCH:
                        objResultListHelper.AddUnique(arrlstQueryTables, "ENTITY");
                        criteriaAddendum = "ENTITY.ENTITY_ID";
                        searchJustFieldNames = "ENTITY.ENTITY_ID";
                        this.SetEntityTableRestrict(objSearchRun, objSysSettings, objCache);

                        break;
                    case ConstGlobals.PAYMENTSEARCH:
                        objResultListHelper.AddUnique(arrlstQueryTables, "FUNDS");
                        criteriaAddendum = "FUNDS.TRANS_ID";
                        searchJustFieldNames = "FUNDS.TRANS_ID";

                        break;
                }

                Field objField;
                string criteria = string.Empty;
                bool settingOn = true;
                this.Cntcriteria = 0;

                this.DictParamsQuery = new Dictionary<string, object>();

                if (!Convert.ToBoolean(Convert.ToInt32(objSearchRun.LookUpId)) && objGetSearchJSON.SearchFields != null)
                {
                    objField = new Field();
                    objGetSearchJSON.SearchFields.ForEach(searchproperty =>
                    {
                        this.Cntcriteria += 1;
                        objField = searchproperty;
                        settingOn = objResultListHelper.CheckUtilSettings(objField, objSysSettings);
                        if (!settingOn)
                        {
                            return;
                        }

                        this.ICDCriteriaFlag(objField, objResultListHelper, ref criteria, objSearchRun, arrlstQueryTables, ref criteriaAddendum);
                    });
                    this.SetQuickLookupCriteria(ref criteria, objSearchRun, objField, arrlstQueryTables);
                }

                var displayproperties = objGetSearchJSON.DisplayFields;
                int numDisplay = displayproperties.Count;
                bool multiValues = false;
                ArrayList arrlstColumnHeaders = new ArrayList(numDisplay);
                ArrayList arrlstFieldTypes = new ArrayList(numDisplay);
                int cnt = 0;
                objField = new Field();
                string searchQueryFields = string.Empty;
                List<Tuple<string, string>> orderbylist = null;
                orderbylist = new List<Tuple<string, string>>();
                objSearchRun.MultiCurrencyCodeFields = new List<string>();
                objGetSearchJSON.DisplayFields.ForEach(displayproperty =>
                {
                    objField = displayproperty;
                    cnt += 1;
                    settingOn = objResultListHelper.CheckUtilSettings(objField, objSysSettings);
                    if (!settingOn)
                    {
                        return;
                    }

                    searchJustFieldNames = objResultListHelper.SetsearchJustFieldNames(searchJustFieldNames, objField, arrlstTextSuppFields, cnt, ref multiValues, dTempTables, objSearchRun);
                    arrlstColumnHeaders.Add(objField.Text);
                    objResultListHelper.SetArrlstFieldTypes(arrlstFieldTypes, objField);
                    searchQueryFields = this.SetSearchQueryAndDisplayField(arrlstQueryTables, searchQueryFields, objField, cnt, arrlstDisplayTables, arrlstDisplayFields, multiValues);
                    objResultListHelper.SetOrderByList(objField, objSearchRun, cnt, arrlstFieldTypes, sortOrder, ref orderbylist);
                });

                objSearchRun.SearchQueryFields = searchQueryFields;
                objSearchRun.SearchJustFieldNames = searchJustFieldNames;
                objSearchRun.Criteria = criteria;
                if (!objSysSettings.StatusActive && objSearchRun.CatId == ConstGlobals.ENTITYSEARCH)
                {
                    arrlstColumnHeaders.Add(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ResultList.DoSearch.lblStatus", this.objUserLogin.ClientId), this.objUserLogin.objUser.NlsCode.ToString(), this.configuration));
                    arrlstFieldTypes.Add("textml");
                }

                string completeData = string.Empty;
                completeData = this.CallSearches(orderbylist, objSearchRun, arrlstTextSuppFields, arrlstQueryTables, arrlstDisplayTables, dTempTables);
                long results = objSearchResults.GenJsonResults(resultsPath, objSearchRun, ref objSearchResultList, arrlstFieldTypes, arrlstColumnHeaders, completeData, httpContextAccessor);
                return results != 0;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(p_objException.Message, p_objException);
            }
            finally
            {
                if (objCache != null)
                {
                    objCache.Dispose();
                }
            }
        }

        private void ICDCriteriaFlag(Field objField, ResultListHelper objResultListHelper, ref string criteria, SearchRun objSearchRun, List<string> arrlstQueryTables, ref string criteriaAddendum)
        {
            bool bIsTempTable = false;
            bool bIgnoreCriteria = false;
            bool includeSecondaryCritria = false;
            int adminSearchCount = 0;
            if (objField.Table == "CT_MMS_X_DIAGNOSIS_ICD10" || objField.Table == "CT_MMS_X_DIAGNOSIS")
            {
                bIgnoreCriteria = true;
            }
            else
            {
                bIgnoreCriteria = false;
            }

            objField.Table = objResultListHelper.CheckForTempTable(objField.Table, ref bIsTempTable);
            if (!bIgnoreCriteria)
            {
                this.SetCriteria(objSearchRun, objField, ref criteria, arrlstQueryTables, ref includeSecondaryCritria, criteriaAddendum, ref adminSearchCount);
            }
        }

        private void SetEntityTableRestrict(SearchRun objSearchRun, SysSettings objSysSettings, LocalCache objCache)
        {
            if (Conversion.CastToType<int>(objSearchRun.TableRestrict, out _) > 0 || Conversion.CastToType<int>(objSearchRun.TableRestrict, out _) == ConstGlobals.OrgheiSearchParm)
            {
                objSearchRun.EntityTableRestrict = Conversion.CastToType<int>(objSearchRun.TableRestrict, out _);
            }
            else if (objSearchRun.TableRestrict == "-1")
            {
                objSearchRun.EntityTableRestrict = Conversion.CastToType<int>(objSearchRun.TableRestrict, out _);
            }
            else
            {
                this.SetTableRestrict(objSearchRun, objSysSettings, objCache);
            }
        }

        private void SetTableRestrict(SearchRun objSearchRun, SysSettings objSysSettings, LocalCache objCache)
        {
            if (!objSysSettings.UseEntityRole)
            {
                switch (objSearchRun.FormName.ToLower())
                {
                    case "":
                        objSearchRun.TableRestrict = string.Empty;
                        break;
                    case "entity":
                    case "orghierarchy":
                    case "entitymaint":
                        objSearchRun.TableRestrict = string.Empty;
                        break;
                    case "employee":
                        objSearchRun.TableRestrict = "EMPLOYEES";
                        break;
                    default:
                        objSearchRun.TableRestrict = objSearchRun.FormName;
                        break;
                }

                if (!objSysSettings.PhysicianSearchFlag && objSearchRun.TableRestrict == "PHYSICIANS,MEDICAL_STAFF,EMPLOYEES")
                {
                    objSearchRun.TableRestrict = "PHYSICIANS";
                }
            }

            objSearchRun.EntityTableRestrict = objCache.GetTableId(objSearchRun.TableRestrict);
        }

        private void SetDatabasetype(SysSettings objSysSettings)
        {
            using (DbConnection objConn = DbFactory.GetDbConnection(this.objUserLogin.objRiskmasterDatabase.ConnectionString))
            {
                objConn.Open();
                this.databaseType = objConn.DatabaseType.ToString();
            }

            this.caseSen = objSysSettings.OracleCaseIns;
            this.caseSen = ((this.databaseType == Constants.DB_ORACLE) && (this.caseSen == 1 || this.caseSen == -1)) ? 1 : 0;
        }

        private string CallSearches(List<Tuple<string, string>> orderbylist, SearchRun objSearchRun, List<string> arrlstTextSuppFields, List<string> arrlstQueryTables, List<string> arrlstDisplayTables, Dictionary<string, string> dTempTables)
        {
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);
            string completeData = string.Empty;
            using (DbConnection dbConnection = DbFactory.GetDbConnection(this.objUserLogin.objRiskmasterDatabase.ConnectionString))
            {
                dbConnection.Open();
                SearchResults objSearchResults = new SearchResults(this.configuration, this.connectionStrings, this.objUserLogin, dbConnection)
                {
                    TotalRecords = Convert.ToInt64(objSearchRun.TotalRecords),
                    IsOrgSec = this.IsOrgSec,
                };
                switch (objSearchRun.CatId)
                {
                    case ConstGlobals.CLAIMSEARCH: //// Claim search
                        if (objResultListHelper.EvaluateDistinct(objSearchRun.SearchJustFieldNames, arrlstTextSuppFields) == " DISTINCT ")
                        {
                            objSearchRun.SearchJustFieldNames = " DISTINCT " + objSearchRun.SearchJustFieldNames;
                        }

                        ClaimSearchResults objClaimSearchResults = new ClaimSearchResults(this.configuration, this.connectionStrings, this.objUserLogin, dbConnection);

                        objClaimSearchResults.DoClaimSearch(orderbylist, arrlstQueryTables, arrlstDisplayTables, ref completeData, objSearchRun, dTempTables, this.DictParamsQuery);  ////Mits 18356
                        break;
                    case ConstGlobals.ENTITYSEARCH: ////Entity search
                        EntitySearchResults objEntitySearchResults = new EntitySearchResults(this.configuration, this.connectionStrings, this.objUserLogin, dbConnection);

                        if (objSearchRun.TableRestrict != null)
                        {
                            objSearchResults.TableName = objSearchRun.TableRestrict.Trim();
                        }

                        if (objSearchRun.PiParentComp != null)
                        {
                            objEntitySearchResults.PiParentComp = objSearchRun.PiParentComp;
                        }

                        if (objSearchResults.TableName == "INSURERS" || objSearchResults.TableName == "BROKER")
                        {
                            objEntitySearchResults.SelOrgLevels = this.GetOHUmbrella(objSearchRun, objSearchRun.TableRestrict.Trim());
                        }

                        objEntitySearchResults.DoEntitySearch(orderbylist, arrlstQueryTables, arrlstDisplayTables, ref completeData, objSearchRun, this.DictParamsQuery);
                        break;
                    case ConstGlobals.PAYMENTSEARCH: ////Funds search
                        PaymentSearchResults objPaymentSearchResults = new PaymentSearchResults(this.configuration, this.connectionStrings, this.objUserLogin, dbConnection);
                        objPaymentSearchResults.DoPaymentSearch(orderbylist, arrlstQueryTables, arrlstDisplayTables, ref completeData, objSearchRun, this.DictParamsQuery);

                        break;
                }
            }

            return completeData;
        }

        private string GetOHUmbrella(SearchRun objSearch, string tableName)
        {
            string listText = string.Empty;
            string[] arrFields;
            int num;
            ArrayList arrDeptList;
            string all = string.Empty;
            StringBuilder inClause = new StringBuilder();
            XmlDocument objXmlAutoCheck = new XmlDocument();
            string strContent = RMSessionManager.GetCustomContent(this.objUserLogin.ClientId, this.configuration, this.connectionStrings);
            if (!string.IsNullOrEmpty(strContent))
            {
                objXmlAutoCheck.LoadXml(strContent);
                switch (tableName)
                {
                    case "INSURERS":
                        all = objXmlAutoCheck.SelectSingleNode("//RMAdminSettings/SpecialSettings/AllInsurers").InnerText;
                        break;
                    case "BROKER":
                        all = objXmlAutoCheck.SelectSingleNode("//RMAdminSettings/SpecialSettings/AllBrokers").InnerText;
                        break;
                }
            }

            if (all != "-1")
            {
                arrDeptList = new ArrayList();
                if (objSearch.SelOrgLevels != null)
                {
                    listText = objSearch.SelOrgLevels;
                }

                LocalCache objCache = new LocalCache(this.objUserLogin.objRiskmasterDatabase.ConnectionString, this.objUserLogin.ClientId, this.configuration, this.connectionStrings);
                if (listText.Trim() != string.Empty)
                {
                    arrFields = listText.Split(',');
                    if (arrFields.Length > 0)
                    {
                        for (int i = 0; i < arrFields.Length; i++)
                        {
                            num = Convert.ToInt32(arrFields[i].ToString());
                            this.EnumDepts(num, arrDeptList, objCache);
                        }
                    }
                }

                this.SetInCause(ref inClause, arrDeptList, objCache);
            }

            return inClause.ToString();
        }

        private void SetInCause(ref StringBuilder inClause, ArrayList arrDeptList, LocalCache objCache)
        {
            long totalCount = 0;
            for (int i = 0; i < arrDeptList.Count; i++)
            {
                if (Convert.ToInt32(arrDeptList[i]) != 0 && objCache.GetOrgTableId(Convert.ToInt32(arrDeptList[i])) <= 1008)
                {
                    if (totalCount > 500)
                    {
                        totalCount = 0;
                        inClause.Append(',');
                    }
                    else
                    {
                        if (inClause.Length != 0)
                        {
                            inClause.Append(',');
                        }
                    }

                    inClause.Append(arrDeptList[i]);

                    totalCount = totalCount + 1;
                }
            }
        }

        private void EnumDepts(int entityId, ArrayList arrDeptList, LocalCache objLocalCache)
        {
            int deptId;
            int enumEntityId;
            int parentId = 0;
            string abbr = string.Empty;
            string searchName = string.Empty;

            int tableId = objLocalCache.GetOrgTableId(entityId);
            if (arrDeptList.IndexOf(entityId) < 0)
            {
                arrDeptList.Add(entityId);
            }

            string orgTableName = Conversion.EntityTableIdToOrgTableName(tableId);
            Dictionary<string, string> dicparms = new Dictionary<string, string>
                    {
                        { "OrgTableName", orgTableName },
                        { "EntityId", entityId.ToString() },
                    };

            int clientIds = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.objUserLogin.objRiskmasterDatabase.ConnectionString, string.Format("SELECT CLIENT_EID FROM ORG_HIERARCHY WHERE {0}_EID={1}", "~OrgTableName~", "~EntityId~"), dicparms), this.objUserLogin.ClientId);

            using (DbReader objDBReader = DbFactory.ExecuteReader(this.objUserLogin.objRiskmasterDatabase.ConnectionString, string.Format("SELECT DEPARTMENT_EID FROM ORG_HIERARCHY WHERE {0}_EID={1}", "~OrgTableName~", "~EntityId~"), dicparms))
            {
                while (objDBReader.Read())
                {
                    deptId = Convert.ToInt32(objDBReader["DEPARTMENT_EID"]);
                    if (arrDeptList.IndexOf(deptId) < 0)
                    {
                        arrDeptList.Add(deptId);
                    }

                    enumEntityId = deptId;
                    while (enumEntityId != clientIds && enumEntityId != 0)
                    {
                        tableId = objLocalCache.GetOrgTableId(enumEntityId);
                        objLocalCache.GetParentOrgInfo(deptId, tableId - 1, ref abbr, ref searchName, ref parentId);
                        if (arrDeptList.IndexOf(parentId) < 0)
                        {
                            arrDeptList.Add(parentId);
                        }

                        enumEntityId = parentId;
                    }
                }
            }
        }

        private void SetQuickLookupCriteria(ref string criteria, SearchRun objSearchRun, Field objField, List<string> arrlstQueryTables)
        {
            string searchValue;
            string searchOperator = string.Empty;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (!string.Equals(objSearchRun.QuickLookupValue, null))
            {
                objField.Name = "LAST_NAME";
                string x = "'";
                string y = objSearchRun.QuickLookupValue;
                object[] array = new string[3];
                array[0] = x;
                array[1] = y;
                array[2] = x;
                searchValue = string.Concat(array);
                objField.Table = "ENTITY";

                if (objSearchRun.CatId == ConstGlobals.CLIENTPROGRAMSEARCH
                    && string.Equals(objSearchRun.FormName.ToLower(), "clientprog"))
                {
                    objField.Name = "CLIENT_PROG_NUMBER";
                    objField.Table = "CLIENT_PROGRAM";
                }

                if (objSearchRun.CatId == ConstGlobals.BANKACCOUNTSEARCH
                    && string.Equals(objSearchRun.FormName.ToLower(), "bankaccount"))
                {
                    objField.Name = "ACCOUNT_NAME";
                    objField.Table = "ACCOUNT";
                }

                if (searchValue.IndexOf("*", 0) > -1)
                {
                    searchOperator = "LIKE";
                    searchValue = searchValue.Replace("*", "%");
                }

                if (this.caseSen == 1)
                {
                    criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " " + searchOperator + " " + searchValue.ToUpper();
                }
                else
                {
                    criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + " " + searchValue;
                }

                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private void SetCriteria(SearchRun objSearchRun, Field objField, ref string criteria, List<string> arrlstQueryTables, ref bool includeSecondaryCritria, string criteriaAddendum, ref int adminSearchCount)
        {
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.Id != null)
            {
                switch (objField.Type)
                {
                    case GlobalConstants.TEXT: ////field type "Text"
                        this.GetCriteriaOnTextType(objField, ref criteria, arrlstQueryTables, objSearchRun);
                        break;
                    case GlobalConstants.SSN: ////field type "SSN"
                        string searchValue = objField.SearchInputValue ?? objField.Operation;
                        string searchOperator = objField.Operation;
                        this.GetCriteriaOnSSnType(objField, ref criteria, arrlstQueryTables, searchValue, searchOperator);
                        break;
                    case GlobalConstants.NUMERIC: ////field type "Currency" and "Numeric"
                        this.GetCriteriaOnNumericType(objField, ref criteria, arrlstQueryTables);

                        break;
                    case GlobalConstants.CURRENCY:
                        this.GetCaseOnCurrencyType(objField, ref criteria, arrlstQueryTables);
                        break;
                    case GlobalConstants.ORGH_LOOKUP: ////field type "orgh"
                        this.GetCaseOnOrgLookUpType(objField, ref criteria, arrlstQueryTables, objSearchRun, ref adminSearchCount);
                        break;

                    case GlobalConstants.CHECK_BOX:
                        this.GetCriteriaOnCheckboxType(objField, ref criteria, arrlstQueryTables, objSearchRun);
                        break;
                    case GlobalConstants.DATE: ////field type "date"
                        this.GetCaseCriteriaOnDate(objField, ref criteria, arrlstQueryTables);
                        break;
                    case GlobalConstants.TIME: ////field type "time"
                        this.GetCriteriaOntime(objField, ref criteria, arrlstQueryTables);
                        break;
                    case GlobalConstants.TABLE_LIST: ////field type "tablelist"
                        this.GetCaseTABLELIST(objField, ref criteria, arrlstQueryTables, objSearchRun);
                        break;
                    case GlobalConstants.TEXTML:
                    case GlobalConstants.FREECODE:
                        this.GetCriteriaOnTextMLOrFreeCode(objField, ref criteria, arrlstQueryTables);
                        break;
                    case GlobalConstants.CODE_MULTILOOKUP:
                    case GlobalConstants.CODE_LOOKUP:
                        this.CheckCodeTypeValues(objField, ref criteria, arrlstQueryTables, criteriaAddendum);
                        break;
                    case GlobalConstants.ENTITY_LIST:
                        objResultListHelper.SuppleFieldCheck(objField);
                        this.GetCriteriaOnEntityListType(objField, ref criteria, arrlstQueryTables, criteriaAddendum);
                        break;
                    case GlobalConstants.ATTACHEDRECORD: ////field type "attachedrecord"
                        this.GetCriteriaATTACHEDRECORD(objField, ref criteria, arrlstQueryTables, ref includeSecondaryCritria);
                        break;
                    ////Handle the User lookup foe Query Tables
                    case GlobalConstants.USER_LOOKUP:
                    case GlobalConstants.USER_MULTILOOKUP:
                        this.GetCriteriaOnUserMultiLookUpType(objField, ref criteria, arrlstQueryTables, criteriaAddendum);
                        break;
                    case GlobalConstants.ENTITY:
                        this.GetCriteriaOnEntityType(objField, ref criteria, arrlstQueryTables, objSearchRun, ref adminSearchCount);
                        break;
                }
            }
        }

        private void GetCaseCriteriaOnDate(Field objField, ref string criteria, List<string> arrlstQueryTables)
        {
            string searchOperator;
            string searchValue = string.Empty;
            string searchValueEnd = string.Empty;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            searchOperator = !string.IsNullOrEmpty(objField.Operation) ? objField.Operation.ToUpper() : objField.Operation;
            if (objField.StartDate != null)
            {
                searchValue = objField.StartDate.Trim();
            }

            if (objField.EndDate != null)
            {
                searchValueEnd = objField.EndDate.Trim();
            }

            if (searchValue != string.Empty)
            {
                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                if (searchOperator != "BETWEEN")
                {
                    objResultListHelper.GetCriteriaOnOperater(objField, ref criteria, searchOperator, searchValue, this.caseSen, this.DictParamsQuery, this.Cntcriteria);
                }
                else
                {
                    objResultListHelper.GetCriteriaOnOperaterBetween(objField, ref criteria, searchValueEnd, searchValue, this.caseSen, this.DictParamsQuery, this.Cntcriteria);
                }

                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private void GetCriteriaOnLookUpType(Field objField, ref string criteria, List<string> arrlstQueryTables)
        {
            string searchName = objField.Name + this.Cntcriteria;
            string searchValue;
            string searchOperator;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);
            SearchXml objSearch = new SearchXml(this.objUserLogin, this.configuration, this.connectionStrings);
            searchValue = string.IsNullOrEmpty(objField.CodeId) ? objSearch.GetCodeIdFromShortCode(objField.ShortCode, objField.CodeTable, objField.Text) : objField.CodeId;

            searchOperator = objField.Operation;
            UpdateSearchInputValueIfNull(objField);

            if (searchValue != searchOperator)
            {
                string temp = GetSearchValueForLookUp(objField, searchValue);
                if (temp == "null")
                {
                    UpdateCriteriaWithAndCondition(ref criteria);
                    GetNullOperator(searchOperator, out string nullOperator, out string nullCondition);
                    criteria = criteria + objField.Table + "." + objField.Name + " " + nullOperator + " NULL";
                }
                else if (Conversion.ConvertStrToDouble(temp) != 0)
                {
                    UpdateCriteriaWithAndCondition(ref criteria);
                    this.DictParamsQuery.Add(searchName, Convert.ToInt32(temp));
                    criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + " " + "~" + searchName + "~";
                }

                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private void CheckCodeTypeValues(Field objField, ref string criteria, List<string> arrlstQueryTables, string criteriaAddendum)
        {
            if (objField.CodeValues != null && objField.CodeValues.Count > 0)
            {
                if (objField.CodeValues.Count == 1 && objField.Type == GlobalConstants.CODE_LOOKUP)
                {
                    this.GetCriteriaOnLookUpType(objField, ref criteria, arrlstQueryTables);
                }
                else
                {
                    this.GetCriteriaOnMultiCodeType(objField, ref criteria, arrlstQueryTables, criteriaAddendum);
                }
            }
            else if (objField.CodeIDValues != null && objField.CodeIDValues.Count > 0)
            {
                if (objField.CodeIDValues.Count == 1 && objField.Type == GlobalConstants.CODE_LOOKUP)
                {
                    this.GetCriteriaOnLookUpType(objField, ref criteria, arrlstQueryTables);
                }
                else
                {
                    this.GetCriteriaOnMultiCodeType(objField, ref criteria, arrlstQueryTables, criteriaAddendum);
                }
            }
        }

        private void GetCriteriaOnMultiCodeType(Field objField, ref string criteria, List<string> arrlstQueryTables, string criteriaAddendum)
        {
            string searchValue = string.Empty;
            string searchOperator;
            string alias;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            objResultListHelper.SuppleFieldCheck(objField);
            searchValue = GetCodeListSearchValue(objField);

            searchOperator = objField.Operation;

            if (objField.IsSupp)
            {
                if (Conversion.ConvertStrToDouble(searchValue) != 0)
                {
                    searchOperator = objResultListHelper.SetSearchOperator(searchOperator);
                    alias = "SMV" + Conversion.ConvertStrToDouble(objField.Id.Substring(5));
                    UpdateCriteriaWithAndCondition(ref criteria);

                    string paramClause = this.PrepareParameterizedInClause(searchValue, objField);
                    criteria = criteria + "(" + alias + ".CODE_ID " + searchOperator + " (" + paramClause + " AND " + alias + ".FIELD_ID = " + Conversion.ConvertStrToDouble(objField.Id.Substring(5));
                    criteria = criteria + " AND " + alias + ".RECORD_ID = " + criteriaAddendum + ")";
                    ////Add table to table list (if not already there)
                    objResultListHelper.AddUnique(arrlstQueryTables, "SUPP_MULTI_VALUE " + alias);
                }
            }
            else
            {
                searchOperator = objResultListHelper.SetSearchOperator(searchOperator);
                string inCaluse = this.PrepareParameterizedInClause(searchValue, objField);
                if (!string.IsNullOrEmpty(inCaluse.ToString()))
                {
                    UpdateCriteriaWithAndCondition(ref criteria);
                    criteria = criteria + " (" + objField.Table + "." + objField.Name + " " + searchOperator + " (";
                    criteria = criteria + inCaluse;
                    AddNullCriteriaForLookUp(objField, ref criteria, searchValue, searchOperator);
                    criteria = criteria + ")";
                }
                else
                {
                    string[] arr = searchValue.Split(",");
                    if (arr != null && arr.Any(x => x.ToLower() == "null"))
                    {
                        UpdateCriteriaWithAndCondition(ref criteria);
                        GetNullOperator(searchOperator, out string nullOperator, out string nullCondition);
                        criteria = criteria + objField.Table + "." + objField.Name + " " + nullOperator + " NULL";
                    }
                }

                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private void GetCriteriaATTACHEDRECORD(Field objField, ref string criteria, List<string> arrlstQueryTables, ref bool includeSecondaryCritria)
        {
            string searchValue = string.Empty;
            string searchOperator;
            string secondaryValue;
            string secondaryField = string.Empty;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.SearchInputValue != null)
            {
                searchValue = objField.SearchInputValue;
            }

            searchOperator = objField.Operation;
            if (!string.IsNullOrEmpty(searchOperator))
            {
                secondaryValue = this.SetFieldName(objField, searchOperator, ref includeSecondaryCritria, arrlstQueryTables, ref secondaryField);
                this.attachedRecord = objField.Name;
                if (includeSecondaryCritria)
                {
                    this.attachedRecord = objField.Name + ",|~@^ " + secondaryField;
                }

                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
                if (searchValue != string.Empty || (includeSecondaryCritria && secondaryValue != string.Empty))
                {
                    searchValue = this.RemoveSingleQuotes(searchValue);
                    secondaryValue = this.RemoveSingleQuotes(secondaryValue);
                    searchOperator = "LIKE";
                    objResultListHelper.GetCriteriaOnsearchValue(searchValue, ref criteria, searchOperator, objField, this.caseSen, this.DictParamsQuery, this.Cntcriteria);
                    objResultListHelper.GetCriteriaOnsecondaryValue(secondaryValue, ref criteria, secondaryField, searchOperator, objField, includeSecondaryCritria, this.caseSen);
                }
            }
        }

        private string RemoveSingleQuotes(string value)
        {
            if (value.Contains('\''))
            {
                value = value.Replace("'", string.Empty);
            }

            return value;
        }

        private string SetFieldName(Field objField, string searchOperator, ref bool includeSecondaryCritria, List<string> arrlstQueryTables, ref string secondaryField)
        {
            string secondaryValue = string.Empty;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            switch (searchOperator.ToLower())
            {
                case "claim":
                    objField.Name = "CLAIM_NUMBER";
                    break;
                case "entity":
                    objField.Name = "LAST_NAME";
                    secondaryField = "FIRST_NAME";
                    if (!string.IsNullOrEmpty(objField.FirstName))
                    {
                        secondaryValue = objField.FirstName;
                    }

                    objResultListHelper.AddUnique(arrlstQueryTables, "ENTITY");
                    includeSecondaryCritria = true;
                    break;
                case "claimant":
                    objField.Name = "LAST_NAME";
                    secondaryField = "FIRST_NAME";
                    if (!string.IsNullOrEmpty(objField.FirstName))
                    {
                        secondaryValue = objField.FirstName;
                    }

                    objResultListHelper.AddUnique(arrlstQueryTables, "CLAIMANT");
                    includeSecondaryCritria = true;
                    break;
                case "event":
                    objField.Name = "EVENT_NUMBER";
                    break;
                case "funds":
                    objField.Name = "CTL_NUMBER";
                    break;
                case "pi":
                    objField.Name = "LAST_NAME";
                    secondaryField = "FIRST_NAME";
                    if (!string.IsNullOrEmpty(objField.FirstName))
                    {
                        secondaryValue = objField.FirstName;
                    }

                    objResultListHelper.AddUnique(arrlstQueryTables, "PERSON_INVOLVED");
                    includeSecondaryCritria = true;
                    break;
                case "policy":
                    objField.Name = "POLICY_NUMBER";
                    break;
                case "policyenh":
                    objField.Name = "POLICY_NAME";
                    break;
            }

            return secondaryValue;
        }

        private void GetCriteriaOnEntityListType(Field objField, ref string criteria, List<string> arrlstQueryTables, string criteriaAddendum)
        {
            string searchName = objField.Name + this.Cntcriteria;
            string searchValue = string.Empty;
            string searchOperator;
            string alias;
            string searchTmp;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.CodeList != null)
            {
                searchValue = objField.CodeList;
            }

            searchOperator = objField.Operation;
            if (objField.IsSupp && Conversion.ConvertStrToDouble(searchValue) != 0)
            {
                if (searchOperator == "=")
                {
                    searchOperator = "IN";
                }
                else if (searchOperator == "<>")
                {
                    searchOperator = "NOT IN";
                }

                alias = "SMV" + Conversion.ConvertStrToDouble(objField.Id.Substring(5));
                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                string paramClause = this.PrepareParameterizedInClause(searchValue, objField);
                criteria = criteria + "(" + alias + ".CODE_ID " + searchOperator + " (" + paramClause + " AND " + alias + ".FIELD_ID = " + Conversion.ConvertStrToDouble(objField.Id.Substring(5));
                criteria = criteria + " AND " + alias + ".RECORD_ID = " + criteriaAddendum + ")";
                objResultListHelper.AddUnique(arrlstQueryTables, "SUPP_MULTI_VALUE " + alias);
            }
            else
            {
                if (Conversion.ConvertStrToDouble(searchValue) != 0)
                {
                    searchOperator = objResultListHelper.SetSearchOperator(searchOperator);
                    if (criteria != string.Empty)
                    {
                        criteria += " AND ";
                    }

                    this.DictParamsQuery.Add(searchName, searchValue);
                    searchTmp = "(" + "~" + searchName + "~" + ")";
                    criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + " " + searchTmp;
                    objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
                }
            }
        }

        private void GetCaseTABLELIST(Field objField, ref string criteria, List<string> arrlstQueryTables, SearchRun objSearchRun)
        {
            string searchValue = string.Empty;
            string searchOperator;
            string searchEntityTableId;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.CodeList != null)
            {
                searchValue = objField.CodeList;
            }

            searchOperator = objField.Operation;
            if (searchValue == string.Empty || searchValue == "=")
            {
                searchEntityTableId = objSearchRun.TableId;
                if (searchEntityTableId == null)
                {
                    searchEntityTableId = string.Empty;
                }

                if (searchEntityTableId != string.Empty)
                {
                    searchValue = objResultListHelper.SetSearchValue(ref searchOperator, objField, searchEntityTableId);
                }
                else
                {
                    if (objSearchRun.TableRestrict != null)
                    {
                        searchEntityTableId = objSearchRun.TableRestrict;
                    }

                    if (searchEntityTableId == "PHYSICIANS,MEDICAL_STAFF,EMPLOYEES")
                    {
                        StringBuilder values = new StringBuilder();
                        string opt = string.Empty;
                        objResultListHelper.SetValues(objField, ref values, ref opt, ref criteria);
                    }
                }
            }
            else if (objField.CodeTable == "4|5|7")
            {
                StringBuilder values = new StringBuilder();
                string opt = string.Empty;
                objResultListHelper.SetMultiValuesForEntityTableId(objField, ref values, ref opt, ref criteria);
            }

            objResultListHelper.SetCriteriaTABLELIST(objSearchRun, ref criteria, searchValue, searchOperator, objField, arrlstQueryTables, this.DictParamsQuery);
        }

        private void GetCriteriaOnTextMLOrFreeCode(Field objField, ref string criteria, List<string> arrlstQueryTables)
        {
            string searchValue = string.Empty;
            string searchName1 = "value1" + this.Cntcriteria;
            string searchName2 = "value2" + this.Cntcriteria;
            string searchOperator;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.SearchInputValue != null)
            {
                searchValue = objField.SearchInputValue.Replace("|^|", Environment.NewLine);
            }

            searchOperator = objField.Operation;
            if (searchValue != string.Empty && searchValue != searchOperator)
            {
                searchOperator = "LIKE";
                if (searchValue.IndexOf("*", 0) > -1)
                {
                    searchValue = searchValue.Replace("*", "%");
                }

                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                if (objField.SubTable != null)
                {
                    objField.Table += objField.SubTable;
                }

                if (this.caseSen == 1)
                {
                    this.DictParamsQuery.Add(searchName1, searchValue.Insert(searchValue.Length, "%").ToUpper());
                    this.DictParamsQuery.Add(searchName2, searchValue.Insert(searchValue.Length, "\r\n").ToUpper());

                    criteria = criteria + "(UPPER(" + objField.Table + "." + objField.Name + ")" + " " + searchOperator + " " + "~" + searchName1 + "~" + " OR " + "UPPER(" + objField.Table + "." + objField.Name + ")" + " " + searchOperator + " " + "~" + searchName2 + "~" + ")";
                }
                else
                {
                    this.DictParamsQuery.Add(searchName1, searchValue.Insert(searchValue.Length, "%"));
                    this.DictParamsQuery.Add(searchName2, searchValue.Insert(searchValue.Length, "\r\n"));
                    criteria = criteria + "(" + objField.Table + "." + objField.Name + " " + searchOperator + " " + "~" + searchName1 + "~" + " OR " + objField.Table + "." + objField.Name + " " + searchOperator + " " + "~" + searchName2 + "~" + ")";
                }

                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private void GetCriteriaOntime(Field objField, ref string criteria, List<string> arrlstQueryTables)
        {
            string searchOperator;
            string searchName = objField.Name + this.Cntcriteria;
            string searchValue = string.Empty;
            searchOperator = objField.Operation.ToUpper();
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.StartTime != null)
            {
                searchValue = objField.StartTime.Trim();
            }

            if (searchValue != string.Empty)
            {
                // if (Utilities.IsDate(searchValue))
                if (objResultListHelper.IsDate(searchValue, Conversion.GetDateFormatForLanguageCode(this.objUserLogin.objUser.NlsCode.ToString(), this.objUserLogin.ClientId, this.configuration, this.connectionStrings)))
                {
                    if (criteria != string.Empty)
                    {
                        criteria += " AND ";
                    }

                    if (searchOperator != "BETWEEN")
                    {
                        this.DictParamsQuery.Add(searchName, Conversion.GetTime(searchValue));

                        criteria = this.caseSen == 1 ? criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " " + searchOperator + "~" + searchName + "~" : criteria + objField.Table + "." + objField.Name + " " + searchOperator + "~" + searchName + "~";
                    }
                    else
                    {
                        objResultListHelper.CriteriaonsearchValueTime(searchValue, ref criteria, objField, this.caseSen, this.DictParamsQuery, this.Cntcriteria);
                    }
                }

                ////Add table to table list (if not already there)
                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private void GetCriteriaOnCheckboxType(Field objField, ref string criteria, List<string> arrlstQueryTables, SearchRun objSearchRun)
        {
            string searchName = objField.Name + this.Cntcriteria;
            string searchOperator;
            string searchValue = string.Empty;
            long searchPolicyRestrict = 0;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.SearchInputValue != null && objField.SearchInputValue.ToLower() == "true")
            {
                searchValue = "-1";
            }

            searchOperator = objField.Operation;
            if (((objSearchRun.CatId != ConstGlobals.POLICYSEARCH) || (searchPolicyRestrict == 0) || (objField.Name != "PRIMARY_POLICY_FLG")) && (searchValue != string.Empty && searchValue != searchOperator))
            {
                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                this.DictParamsQuery.Add(searchName, searchValue);
                criteria = criteria + objField.Table + "." + objField.Name;
                if (Conversion.ConvertStrToDouble(searchValue) != 0)
                {
                    if (searchOperator == "=")
                    {
                        criteria += " <> 0";
                    }
                    else
                    {
                        criteria += " = 0";
                    }
                }
                else
                {
                    criteria += " = 0";
                }

                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private string SetSearchQueryAndDisplayField(List<string> arrlstQueryTables, string searchQueryFields, Field objField, int cnt, List<string> arrlstDisplayTables, List<string> arrlstDisplayFields, bool multiValues)
        {
            string[] searchFieldNames;
            string searchFieldHolder;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            searchFieldHolder = (!multiValues) ? objField.Table : "SUPP_MULTI_VALUE " + objField.Table;

            if (arrlstQueryTables.Contains(searchFieldHolder))
            {
                if (searchFieldHolder.CompareTo("ATTACH_RECORDTABLE") == 0)
                {
                    objField.Name = this.attachedRecord;
                }

                if (searchQueryFields != string.Empty)
                {
                    searchQueryFields += ",";
                }

                searchFieldNames = objField.Name.Split(new string[] { ",|~@^ " }, StringSplitOptions.None);
                searchQueryFields = (searchFieldNames.Length == 1) ? searchQueryFields + objField.Table + "." + objField.Name + "  FLD" + cnt.ToString().Trim() : string.Format("{0}{1}.{2} + CASE WHEN {1}.{3} IS NULL THEN '' ELSE ', ' + {1}.{3}  END  FLD{4}", searchQueryFields, objField.Table, searchFieldNames[0], searchFieldNames[1], cnt.ToString());
                if (this.databaseType == Constants.DB_ORACLE)
                {
                    searchQueryFields = searchQueryFields.Replace("+", "||");
                }
            }
            else
            {
                objResultListHelper.SetSearchArrayDisplayField(arrlstDisplayFields, objField, arrlstDisplayTables, cnt, multiValues);
            }

            return searchQueryFields;
        }

        private void GetCaseOnOrgLookUpType(Field objField, ref string criteria, List<string> arrlstQueryTables, SearchRun objSearchRun, ref int adminSearchCount)
        {
            string searchOperator;
            string searchValue = string.Empty;
            string orgChilren = string.Empty;
            if (objField.CodeList != null)
            {
                searchValue = objField.CodeList;
            }

            searchOperator = objField.Operation;
            if (objSearchRun.CatId == ConstGlobals.ATSEARCH)
            {
                this.SetCriteriaForCatAT_SEARCH(searchValue, searchOperator, ref criteria, objField, arrlstQueryTables, ref adminSearchCount);
            }
            else
            {
                orgChilren = this.SetOrgChildern(searchValue);
            }

            this.GetcriteriaOrgLookUpType(ref criteria, searchValue, searchOperator, objField, arrlstQueryTables, orgChilren);
        }

        private string SetOrgChildern(string searchValue)
        {
            int orgTableId;
            StringBuilder orgChilren = new StringBuilder();
            LocalCache objCache = new LocalCache(this.objUserLogin.objRiskmasterDatabase.ConnectionString, this.objUserLogin.ClientId, this.configuration, this.connectionStrings);
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (!string.IsNullOrEmpty(searchValue))
            {
                string[] arrCodeIds = searchValue.Split(',');
                if (arrCodeIds.Length > 0)
                {
                    for (int i = 0; i < arrCodeIds.Length; i++)
                    {
                        orgTableId = objCache.GetOrgTableId(Convert.ToInt32(arrCodeIds[i]));
                        if (string.IsNullOrEmpty(orgChilren.ToString()))
                        {
                            orgChilren.Append(objResultListHelper.GetOrgHierarchyChilden(arrCodeIds[i], orgTableId));
                        }
                        else
                        {
                            orgChilren.Append("," + objResultListHelper.GetOrgHierarchyChilden(arrCodeIds[i], orgTableId));
                        }
                    }
                }
            }

            return orgChilren.ToString();
        }

        private void GetcriteriaOrgLookUpType(ref string criteria, string searchValue, string searchOperator, Field objField, List<string> arrlstQueryTables, string orgChilren)
        {
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);
            searchOperator = searchOperator != "<>" ? "IN" : "NOT IN";
            if (Conversion.ConvertStrToDouble(searchValue) != 0 && searchValue != searchOperator)
            {
                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                if (!objField.IsSupp)
                {
                    if (objField.Name == "INSURED_EID")
                    {
                        criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + "(";
                        criteria = criteria + this.PrepareParameterizedInClause(searchValue, objField);
                    }
                    else
                    {
                        criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + "(";
                        criteria = criteria + this.PrepareParameterizedInClause(orgChilren, objField);
                    }
                }
                else
                {
                    criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + "(";
                    criteria = criteria + this.PrepareParameterizedInClause(searchValue, objField);
                }

                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private void SetCriteriaForCatAT_SEARCH(string searchValue, string searchOperator, ref string criteria, Field objField, List<string> arrlstQueryTables, ref int adminSearchCount)
        {
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (Conversion.ConvertStrToDouble(searchValue) != 0 && searchValue != searchOperator)
            {
                adminSearchCount += 1;
                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                criteria = criteria + "." + objField.Name + searchOperator + searchValue;
                criteria = criteria + " AND" + " ENTITY" + adminSearchCount + ".ENTITY_ID " + searchOperator + "." + objField.Name;
                objResultListHelper.AddUnique(arrlstQueryTables, "ENTITY");
                objResultListHelper.AddUnique(arrlstQueryTables, "ENTITY" + adminSearchCount);
                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private void GetCriteriaOnTextType(Field objField, ref string criteria, List<string> arrlstQueryTables, SearchRun objSearchRun)
        {
            string searchTempValue = string.Empty;
            string searchOperator;
            string searchValue = objField.SearchInputValue ?? objField.Operation;
            if (!string.IsNullOrEmpty(searchValue))
            {
                searchTempValue = searchValue;
                searchTempValue = searchTempValue.Replace("'", string.Empty);
                searchTempValue = searchTempValue.Replace("/[^0-9]/g", string.Empty);
                searchTempValue = Regex.Replace(searchTempValue, "[a-zA-Z(^+)|:(+$%)-. \f\n\r\t]", string.Empty);
            }

            searchOperator = objField.Operation;
            if ((searchValue != string.Empty) && (searchOperator != string.Empty) && (searchValue != searchOperator))
            {
                this.GetSearchValueOnTextType(ref criteria, objField, searchValue, searchOperator, objSearchRun, searchTempValue, arrlstQueryTables);
            }
        }

        private void GetSearchValueOnTextType(ref string criteria, Field objField, string searchValue, string searchOperator, SearchRun objSearchRun, string searchTempValue, List<string> arrlstQueryTables)
        {
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (!objField.IsSupp && Convert.ToBoolean(objSearchRun.IsSoundexEnabled) && (objField.Name == "LAST_NAME" || objField.Name == "LAST_NAME_CI") && objField.Table != "FUNDS")
            {
                ////Process last name soundex lookup
                bool wildCard = false;
                if (!string.IsNullOrEmpty(searchValue) && searchValue.Substring(searchValue.Length - 1, 1) == "*")
                {
                    wildCard = true;
                }

                if (!string.IsNullOrEmpty(searchValue))
                {
                    searchValue = searchValue.Replace("*", string.Empty);
                }

                searchValue = Utilities.FindSoundexValue(searchValue);
                if (wildCard)
                {
                    searchValue = searchValue.Replace("0", string.Empty);
                    searchValue += "%";
                    searchOperator = "LIKE";
                }

                objField.Name = "LAST_NAME_SOUNDEX";
            }
            else
            {
                this.SetSearchValueTextType(ref searchValue, ref searchOperator, ref criteria, objField, searchTempValue);
            }

            this.CriteriaTextType(ref criteria, objField, searchValue, searchOperator);
            ////Add table to table list (if not already there)
            objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
        }

        private void CriteriaTextType(ref string criteria, Field objField, string searchValue, string searchOperator)
        {
            string searchName = objField.Name + this.Cntcriteria;
            if (criteria != string.Empty && !criteria.ToString().EndsWith("OR"))
            {
                criteria += " AND ";
            }

            if (this.caseSen == 1)
            {
                this.DictParamsQuery.Add(searchName, searchValue.ToUpper());

                criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " " + searchOperator + " " + "~" + searchName + "~";
            }
            else
            {
                this.DictParamsQuery.Add(searchName, searchValue);

                criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + " " + "~" + searchName + "~";
            }
        }

        private void SetSearchValueTextType(ref string searchValue, ref string searchOperator, ref string criteria, Field objField, string searchTempValue)
        {
            if (objField.Name.Substring(objField.Name.Length - 3, 3) == "_CI")
            {
                searchValue = searchValue.ToUpper();
            }

            if (searchValue.IndexOf("*", 0) > -1 && searchOperator != "<>" && searchOperator != "=")
            {
                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                criteria = criteria + objField.Table + "." + objField.Name + " like " + searchValue.Replace("*", "%") + " OR ";
                searchValue = searchValue.Replace("*", string.Empty);
            }

            if (searchValue.IndexOf("*", 0) > -1 && searchOperator == "<>")
            {
                searchOperator = "NOT LIKE";
                searchValue = searchValue.Replace("*", "%");
            }

            if (searchValue.IndexOf("*", 0) > -1)
            {
                searchOperator = "LIKE";
                searchValue = searchValue.Replace("*", "%");
            }
            else if (objField.Name.IndexOf("TAX_ID", 0) > -1)
            {
                this.SetSearchValueofFieldTaxID(ref searchOperator, ref searchValue);
            }
            else if (((objField.Name.IndexOf("PHONE1", 0) > -1) || (objField.Name.IndexOf("PHONE2", 0) > -1) || (objField.Name.IndexOf("FAX_NUMBER", 0) > -1) || (string.Compare(objField.Name, "phone_no", true) == 0)) && (searchTempValue.Length >= 10))
            {
                this.SetsearchValueOfFields(ref searchValue, ref searchOperator, searchTempValue);
            }
        }

        private void SetsearchValueOfFields(ref string searchValue, ref string searchOperator, string searchTempValue)
        {
            searchValue = searchValue.Replace("'", string.Empty);
            bool bEx = false;
            if ((searchValue.IndexOf("ext", 0) > 1) || (searchValue.IndexOf("Ext", 0) > 1) || (searchValue.IndexOf("EXT", 0) > 1))
            {
                bEx = true;
            }

            searchValue = searchTempValue;
            string ext = searchValue.Substring(10);

            ext = ((ext != string.Empty) || bEx) ? " Ext:" + ext : string.Empty;
            if (searchOperator == "=" || searchOperator == "<>")
            {
                this.SetSearchValueOnOperator(ref searchOperator, ref searchValue, ext);
            }
            else
            {
                searchValue = "(" + searchValue.Substring(0, 3) + ")" + " " + searchValue.Substring(3, 3) + "-" + searchValue.Substring(6, 4) + ext;
            }
        }

        private void SetSearchValueofFieldTaxID(ref string searchOperator, ref string searchValue)
        {
            searchOperator = (searchOperator == "=") ? "IN" : "NOT IN";
            if (searchValue.IndexOf("-", 0) > -1)
            {
                searchValue = searchValue.Replace("'", string.Empty);
                searchValue = "(" + searchValue + "," + searchValue.Replace("-", string.Empty) + ")";
            }
            else
            {
                searchValue = searchValue.Replace("'", string.Empty);
                if (searchValue.StartsWith("0") && searchValue.Length >= 5)
                {
                    searchValue = "(" + searchValue.Substring(0, 2) + "-" + searchValue.Substring(2) + "," + searchValue.Substring(0, 3) + "-" + searchValue.Substring(3, 2) + "-" + searchValue.Substring(5) + "," + searchValue + ")";
                }
                else
                {
                    searchValue = "(" + string.Format("{0:###-##-####}", Conversion.ConvertStrToDouble(searchValue)) + "," + string.Format("{0:##-#######}", Conversion.ConvertStrToDouble(searchValue)) + "," + searchValue + ")";
                }
            }
        }

        private void SetSearchValueOnOperator(ref string searchOperator, ref string searchValue, string ext)
        {
            switch (searchOperator)
            {
                case "=":
                    if (searchValue.Length > 10)
                    {
                        searchOperator = "IN";
                        searchValue = this.ConstructWhereInOrNoInCluase(searchValue, ext);
                    }
                    else
                    {
                        searchOperator = "LIKE";
                        searchValue = this.ConstructLikeOrNotLikeCluase(searchValue);
                    }

                    break;
                case "<>":
                    if (searchValue.Length > 10)
                    {
                        searchOperator = "NOT IN";
                        searchValue = this.ConstructWhereInOrNoInCluase(searchValue, ext);
                    }
                    else
                    {
                        searchOperator = "NOT LIKE";
                        searchValue = this.ConstructLikeOrNotLikeCluase(searchValue);
                    }

                    break;
            }
        }

        private string ConstructWhereInOrNoInCluase(string searchValue, string ext)
        {
            searchValue = "(" + "(" + searchValue.Substring(0, 3) + ")" + " " + searchValue.Substring(3, 3) + "-" + searchValue.Substring(6, 4) + ext + "," + "(" + searchValue.Substring(0, 3) + ")" + " " + searchValue.Substring(3, 3) + "-" + searchValue.Substring(6, 4) + " " + ext + ")";
            return searchValue;
        }

        private string ConstructLikeOrNotLikeCluase(string searchValue)
        {
            searchValue = "%(" + searchValue.Substring(0, 3) + ")" + " " + searchValue.Substring(3, 3) + "-" + searchValue.Substring(6, 4) + "%";
            return searchValue;
        }

        private void GetCriteriaOnSSnType(Field objField, ref string criteria, List<string> arrlstQueryTables, string searchValue, string searchOperator)
        {
            string searchName1 = "value1" + this.Cntcriteria;
            string searchName2 = "value2" + this.Cntcriteria;
            string searchName3 = "value3" + this.Cntcriteria;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (searchValue != string.Empty && searchValue != searchOperator)
            {
                this.SetSearchValueONSSnType(ref searchValue, ref searchOperator);

                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                if (string.Equals(searchOperator, "LIKE"))
                {
                    searchValue = this.SQLTextArg(searchValue);
                    this.DictParamsQuery.Add(searchName1, searchValue);
                    this.DictParamsQuery.Add(searchName2, searchValue.Replace("-", string.Empty));

                    criteria = criteria + "(" + objField.Table + "." + objField.Name + " " + searchOperator + " " + "~" + searchName1 + "~" + " OR " + objField.Table + "." + objField.Name + " " + searchOperator + " " + "~" + searchName2 + "~" + ") ";
                }
                else
                {
                    string isTmpValue = searchValue.Replace("-", string.Empty).Replace("'", string.Empty);
                    if (isTmpValue.Length == 9)
                    {
                        string value1 = isTmpValue.Substring(0, 3) + "-" + isTmpValue.Substring(3, 2) + "-" + isTmpValue.Substring(5);
                        string value2 = string.Concat(isTmpValue.AsSpan(0, 2), "-", isTmpValue.AsSpan(2));
                        string value3 = isTmpValue.Substring(0, 3) + "-" + isTmpValue.Substring(3, 3) + "-" + isTmpValue.Substring(6);
                        this.DictParamsQuery.Add(searchName1, value1);
                        this.DictParamsQuery.Add(searchName2, value2);
                        this.DictParamsQuery.Add(searchName3, value3);
                        criteria = criteria + "(" + objField.Table + "." + objField.Name + " IN (" + "~" + searchName1 + "~" + "," + "~" + searchName2 + "~" + "," + "~" + searchName3 + "~" + "))";
                    }
                    else
                    {
                        this.DictParamsQuery.Add(searchName1, searchValue);
                        this.DictParamsQuery.Add(searchName2, searchValue.Replace("-", string.Empty));
                        criteria = criteria + "(" + objField.Table + "." + objField.Name + " " + searchOperator + " " + "~" + searchName1 + "~" + " OR " + objField.Table + "." + objField.Name + " " + searchOperator + " " + "~" + searchName2 + "~" + ") ";
                    }
                }

                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private void SetSearchValueONSSnType(ref string searchValue, ref string searchOperator)
        {
            if (searchValue.IndexOf("*", 0) > -1 && searchOperator != "<>" && searchOperator != "=")
            {
                searchValue = searchValue.Replace("*", string.Empty);
            }

            if (searchValue.IndexOf("*", 0) > -1 && searchOperator == "<>")
            {
                searchOperator = "NOT LIKE";
                searchValue = searchValue.Replace("*", "%");
            }

            if (searchValue.IndexOf("*", 0) > -1)
            {
                searchOperator = "LIKE";
                searchValue = searchValue.Replace("*", "%");
            }
        }

        private void GetCriteriaOnNumericType(Field objField, ref string criteria, List<string> arrlstQueryTables)
        {
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);
            string searchName = objField.Name + this.Cntcriteria;
            string searchOperator = objField.Operation;
            if (objField.SearchInputArray != null && objField.SearchInputArray.Count > 0)
            {
                this.GetSearchInputArray(objField, ref criteria, arrlstQueryTables, objResultListHelper, searchOperator);
            }
            else
            {
                string searchValue = (objField.SearchInputValue != null) ? objField.SearchInputValue.Replace(",", string.Empty).Trim().Replace("$", string.Empty) : objField.Operation;

                if (searchValue != string.Empty && searchValue != searchOperator)
                {
                    if (criteria != string.Empty)
                    {
                        criteria += " AND ";
                    }

                    searchValue = string.Format("{0:G}", searchValue);
                    ////for oracle case sense.
                    if (this.caseSen == 1)
                    {
                        this.DictParamsQuery.Add(searchName, searchValue.ToUpper());
                        criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " " + searchOperator + " " + "~" + searchName + "~";
                    }
                    else
                    {
                        this.DictParamsQuery.Add(searchName, searchValue);
                        criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + " " + "~" + searchName + "~";
                    }

                    objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
                }
            }
        }

        private void GetCaseOnCurrencyType(Field objField, ref string criteria, List<string> arrlstQueryTables)
        {
            string searchValueEnd = string.Empty;
            string searchValue = string.Empty;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);
            string searchOperator = (!string.IsNullOrEmpty(objField.Operation)) ? objField.Operation.ToUpper() : objField.Operation;
            if (objField.StartCurrency != null)
            {
                searchValue = objField.StartCurrency.Trim().Replace("$", string.Empty);
                searchValue = searchValue.Replace(",", string.Empty);
            }

            if (objField.EndCurrency != null)
            {
                searchValueEnd = objField.EndCurrency.Trim().Replace("$", string.Empty);
                searchValueEnd = searchValueEnd.Replace(",", string.Empty);
            }

            if (searchValue != string.Empty)
            {
                this.SetCriteriaCurrencyType(objField, ref criteria, searchOperator, searchValue, searchValueEnd);
                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private void SetCriteriaCurrencyType(Field objField, ref string criteria, string searchOperator, string searchValue, string searchValueEnd)
        {
            string searchName1 = "value1" + this.Cntcriteria;
            string searchName2 = "value2" + this.Cntcriteria;
            if (criteria != string.Empty)
            {
                criteria += " AND ";
            }

            searchValue = string.Format("{0:G}", searchValue);
            searchValueEnd = string.Format("{0:G}", searchValueEnd);
            if (searchOperator != "BETWEEN")
            {
                if (this.caseSen == 1)
                {
                    this.DictParamsQuery.Add(searchName1, searchValue.ToUpper());
                    criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " " + searchOperator + " " + "~" + searchName1 + "~" + string.Empty;
                }
                else
                {
                    this.DictParamsQuery.Add(searchName1, searchValue);
                    criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + " " + "~" + searchName1 + "~" + string.Empty;
                }
            }
            else
            {
                if (searchValueEnd != string.Empty)
                {
                    this.DictParamsQuery.Add(searchName1, searchValue);
                    this.DictParamsQuery.Add(searchName2, searchValueEnd);
                    criteria = this.caseSen == 1 ? criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " BETWEEN " + "~" + searchName1 + "~" + " AND " + "~" + searchName2 + "~" + string.Empty : criteria + objField.Table + "." + objField.Name + " BETWEEN " + "~" + searchName1 + "~" + " AND " + "~" + searchName2 + "~" + string.Empty;
                }
                else
                {
                    this.DictParamsQuery.Add(searchName1, searchValue);
                    criteria = this.caseSen == 1 ? criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " >= " + "~" + searchName1 + "~" + string.Empty : criteria + objField.Table + "." + objField.Name + " >= " + "~" + searchName1 + "~" + string.Empty;
                }
            }
        }

        private void GetCriteriaOnEntityType(Field objField, ref string criteria, List<string> arrlstQueryTables, SearchRun objSearchRun, ref int adminSearchCount)
        {
            string searchValue = string.Empty;
            string searchName = objField.Name + this.Cntcriteria;
            string searchOperator;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.CodeId != null)
            {
                searchValue = objField.CodeId;
            }

            searchOperator = objField.Operation;
            if (Conversion.ConvertStrToDouble(searchValue) != 0 && searchValue != searchOperator)
            {
                if (objSearchRun.CatId == ConstGlobals.ATSEARCH)
                {
                    adminSearchCount++;
                    if (!string.IsNullOrWhiteSpace(criteria))
                    {
                        criteria = string.Format("{0} AND ", criteria);
                    }

                    this.DictParamsQuery.Add(searchName, searchValue);
                    criteria = string.Format("{0}{1}{2} {3} ", criteria, objField.Name, searchOperator, "~" + searchName + "~");
                    criteria = string.Format("{0} AND ENTITY{1}.ENTITY_ID = {2}", criteria, adminSearchCount, objField.Name);
                    objResultListHelper.AddUnique(arrlstQueryTables, "ENTITY");
                    objResultListHelper.AddUnique(arrlstQueryTables, "ENTITY" + adminSearchCount);
                    objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(criteria))
                    {
                        criteria = string.Format("{0} AND ", criteria);
                    }

                    this.DictParamsQuery.Add(searchName, searchValue);
                    criteria = string.Format("{0}{1}.{2} {3} {4}", criteria, objField.Table, objField.Name, searchOperator, "~" + searchName + "~");
                    objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
                }
            }
        }

        private void GetCriteriaOnUserMultiLookUpType(Field objField, ref string criteria, List<string> arrlstQueryTables, string criteriaAddendum)
        {
            string alias;
            string searchValue = string.Empty;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.CodeList != null)
            {
                searchValue = objField.CodeList;
            }

            string searchOperator = objField.Operation;
            if (Conversion.ConvertStrToDouble(searchValue) != 0)
            {
                if (searchOperator == "=")
                {
                    searchOperator = "IN";
                }
                else if (searchOperator == "<>")
                {
                    searchOperator = "NOT IN";
                }

                alias = "SMV" + Conversion.ConvertStrToDouble(objField.Id.Substring(5));
                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                string paramClause = this.PrepareParameterizedInClause(searchValue, objField);
                criteria = criteria + "(" + alias + ".CODE_ID " + searchOperator + " (" + paramClause + " AND " + alias + ".FIELD_ID = " + Conversion.ConvertStrToDouble(objField.Id.Substring(5));
                criteria = criteria + " AND " + alias + ".RECORD_ID = " + criteriaAddendum + ")";
                ////Add table to table list (if not already there)
                objResultListHelper.AddUnique(arrlstQueryTables, "SUPP_MULTI_VALUE " + alias);
            }
        }

        private string SQLTextArg(string arg)
        {
            string searchTmp;
            bool bIsMultiLangEnable;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (arg == string.Empty)
            {
                searchTmp = "null";
            }
            else
            {
                bIsMultiLangEnable = objResultListHelper.GetMultiLanguageSetting();
                if (bIsMultiLangEnable)
                {
                    searchTmp = "N'" + arg.Replace("'", "''") + "'";
                }
                else
                {
                    searchTmp = "'" + arg.Replace("'", "''") + "'";
                }
            }

            return searchTmp;
        }

        private string PrepareParameterizedInClause(string commaSeparatedString, Field objField)
        {
            string[] arr = commaSeparatedString.Split(",");
            StringBuilder inClause = new StringBuilder();
            for (int i = 0; i < arr.Length; i++)
            {
                string paramName = objField.Name + this.Cntcriteria + i;
                string value = arr[i];
                if (string.IsNullOrEmpty(value) || value.ToLower() == "null")
                {
                    continue;
                }

                this.DictParamsQuery.Add(paramName, value);
                if (inClause.Length == 0)
                {
                    inClause.Append("~" + paramName + "~");
                }
                else
                {
                    inClause.Append(",~" + paramName + "~");
                }
            }

            if (!string.IsNullOrEmpty(inClause.ToString()))
            {
                inClause.Append(" )");
            }

            return inClause.ToString();
        }

        private void GetSearchInputArray(Field objField, ref string criteria, List<string> arrlstQueryTables, ResultListHelper objResultListHelper, string searchOperator)
        {
            var searchInputArray = objField.SearchInputArray.Select(x => x.Value).Distinct().ToList();
            if (criteria != string.Empty)
            {
                criteria += " AND ";
            }

            if (searchInputArray.Count == 1 && searchInputArray[0].ToLower() == "null")
            {
                GetSearchOperatorForSearchInputArray(searchOperator, out string nullOperator, out string nullCondition);
                if (this.caseSen == 1)
                {
                    criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " " + nullOperator + " NULL";
                }
                else
                {
                    criteria = criteria + objField.Table + "." + objField.Name + " " + nullOperator + " NULL";
                }
            }
            else if (searchInputArray.Count > 1 && searchInputArray.Any(x => x.ToLower() == "null"))
            {
                string paramClause = this.PrepareParameterizedInClauseForNumeric(objField, searchOperator);
                searchOperator = GetSearchOperatorForSearchInputArray(searchOperator, out string nullOperator, out string nullCondition);
                criteria = criteria + " (" + objField.Table + "." + objField.Name + " " + searchOperator + " " + " (" + paramClause;
                criteria = criteria + " " + nullCondition + " " + objField.Table + "." + objField.Name + " " + nullOperator + " NULL" + " )";
            }
            else
            {
                searchOperator = GetSearchOperatorForSearchInputArray(searchOperator, out string nullOperator, out string nullCondition);
                string paramClause = this.PrepareParameterizedInClauseForNumeric(objField, searchOperator);
                criteria = criteria + " (" + objField.Table + "." + objField.Name + " " + searchOperator + " " + " (" + paramClause + " )";
            }

            objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
        }

        private string PrepareParameterizedInClauseForNumeric(Field objField, string searchOperator)
        {
            int i = 0;
            StringBuilder inClause = new StringBuilder();
            foreach (var searchValue in objField.SearchInputArray.Select(x => x.Value))
            {
                string searchTemp = (searchValue != null) ? searchValue.Replace(",", string.Empty).Trim().Replace("$", string.Empty) : objField.Operation;
                if (searchTemp != string.Empty && searchTemp != searchOperator && this.CheckForNumeric(searchTemp, objField.Text))
                {
                    string paramName = objField.Name + this.Cntcriteria + i;
                    this.DictParamsQuery.Add(paramName, searchTemp);
                    if (i == 0)
                    {
                        inClause.Append("~" + paramName + "~");
                    }
                    else
                    {
                        inClause.Append(",~" + paramName + "~");
                    }

                    i++;
                }
            }

            if (!string.IsNullOrEmpty(inClause.ToString()))
            {
                inClause.Append(" )");
            }

            return inClause.ToString();
        }
    }
}