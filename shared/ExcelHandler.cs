using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Claims.Shared.SharedFunctions
{
    public static class ExcelHandler
    {
        #region ExcelWrite

        private static WorksheetPart GetWorksheet(string sheetName, WorkbookPart workbookPart)
        {
            WorksheetPart worksheetPart = null;
            if (!string.IsNullOrEmpty(sheetName))
            {
                Sheet ss = workbookPart.Workbook.Descendants<Sheet>().FirstOrDefault<Sheet>(s => s.Name == sheetName);
                worksheetPart = (WorksheetPart)workbookPart.GetPartById(ss.Id);
            }
            else
            {
                worksheetPart = workbookPart.WorksheetParts.FirstOrDefault();
            }

            return worksheetPart;
        }
        private static void ParseCell(Row excelrow, DataRow dataRow, DataColumnCollection dataColumn)
        {
            Cell cell;
            var cells = excelrow.Descendants<Cell>().ToList();
            for (int colIndexInTable = 0; colIndexInTable < dataColumn.Count; colIndexInTable++)
            {
                cell = new Cell();
                if (colIndexInTable >= cells.Count)
                {
                    excelrow.AppendChild(AddValueToCell(cell, dataRow[colIndexInTable].ToString()));
                }
                else if (cells.Count == 1)
                {
                    excelrow.InsertAt(AddValueToCell(cell, dataRow[colIndexInTable].ToString()), 0);
                }
                else
                {
                    cell = cells[colIndexInTable];
                    AddValueToCell(cell, dataRow[colIndexInTable].ToString());
                }
            }
        }

        private static void InsertValuesInSheets(string sheetName, WorkbookPart workbookPart, DataTable dt, UInt32Value iCurrencyStyleId, ArrayList alDataTypes)
        {
            WorksheetPart worksheetPart = GetWorksheet(sheetName, workbookPart);
            int excelRowIndex = 2;
            if (worksheetPart != null)
            {
                SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();
                var excelRows = sheetData.Descendants<Row>().ToList();
                for (int rowIndexInTable = 0; rowIndexInTable < dt.Rows.Count; rowIndexInTable++)
                {
                    if (excelRowIndex >= excelRows.Count)
                    {
                        Row contentRow = CreateContentRow(excelRowIndex, dt.Rows[rowIndexInTable], dt.Columns.Count, iCurrencyStyleId, alDataTypes);
                        sheetData.AppendChild(contentRow);
                    }
                    else
                    {
                        ParseCell(excelRows[excelRowIndex], dt.Rows[rowIndexInTable], dt.Columns);
                    }

                    excelRowIndex++;
                }
                worksheetPart.Worksheet.Save();
            }
        }
        private static Row CreateContentRow(int index, DataRow dr, int headerColumnsCount, UInt32Value iCurrencyFormatId, ArrayList alDataTypes)
        {
            //Create new row
            Row r = new Row
            {
                RowIndex = (UInt32)index
            };

            for (int i = 0; i < headerColumnsCount; i++)
            {
                Cell c;

                if (alDataTypes == null)
                {

                    c = CreateTextCell(dr[i].ToString());

                }
                else
                {
                    c = alDataTypes[i].ToString() switch
                    {
                        "String" => CreateTextCell(dr[i].ToString()),
                        "Number" => CreateNumberCell(dr[i].ToString()),
                        "Currency" => CreateValueCell(dr[i], iCurrencyFormatId),
                        _ => CreateTextCell(dr[i].ToString()),
                    };
                }

                r.AppendChild(c);
            }
            return r;
        }
        /// <summary>
        /// if needed in future.
        /// </summary>
        /// <param name="header"></param>
        /// <param name="text"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        private static Cell CreateNumberCell(string text)
        {
            //Create new inline Number cell
            Cell c = new Cell
            {
                DataType = CellValues.Number,
                CellValue = new CellValue(text)
            };

            return c;
        }

        private static Cell CreateValueCell(object cellValue, Nullable<uint> styleIndex)
        {
            Cell cell = new Cell();
            CellValue value = new CellValue
            {
                Text = cellValue.ToString()
            };

            //apply the cell style if supplied
            if (styleIndex.HasValue)
            { 
                cell.StyleIndex = styleIndex.Value; 
            }

            cell.AppendChild(value);

            return cell;
        }

        private static UInt32Value CreateCellFormat(Stylesheet styleSheet, UInt32Value fontIndex, UInt32Value fillIndex, UInt32Value numberFormatId)
        {
            CellFormat cellFormat = new CellFormat();

            if (fontIndex != null)
                cellFormat.FontId = fontIndex;

            if (fillIndex != null)
                cellFormat.FillId = fillIndex;

            if (numberFormatId != null)
            {
                cellFormat.NumberFormatId = numberFormatId;
                cellFormat.ApplyNumberFormat = BooleanValue.FromBoolean(true);
            }

            List<CellFormat> cellFormats = new List<CellFormat>();
            cellFormats.Add(cellFormat);
            styleSheet.CellFormats.Append(cellFormats);
            UInt32Value result = styleSheet.CellFormats.Count;
            styleSheet.CellFormats.Count++;
            return result;
        }
        private static Cell CreateTextCell(string text)
        {
            //Create new inline string cell
            Cell c = new Cell
            {
                DataType = CellValues.InlineString
            };

            //Add text to text cell
            InlineString inlineString = new InlineString();
            Text t = new Text
            {
                Text = text
            };

            inlineString.AppendChild(t);
            c.AppendChild(inlineString);
            return c;
        }

        private static Cell AddValueToCell(Cell cell, string text)
        {
            cell.DataType = CellValues.InlineString;
            cell.RemoveAllChildren();
            InlineString inlineString = new InlineString();
            Text t = new Text
            {
                Text = text
            };

            inlineString.AppendChild(t);
            cell.AppendChild(inlineString);

            return cell;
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

        public static void OpenExcelDocument(DataTable dt, string xlsxFilePath, ArrayList alDataTypes)
        {
            UInt32Value iCurrencyStyleId;
            using SpreadsheetDocument myWorkbook = SpreadsheetDocument.Open(xlsxFilePath, true);
            WorkbookPart workbookPart = myWorkbook.WorkbookPart;
            Stylesheet styleSheet = workbookPart.WorkbookStylesPart.Stylesheet;
            iCurrencyStyleId = CreateCellFormat(styleSheet, null, null, UInt32Value.FromUInt32(7));
            InsertValuesInSheets("rmALossCodeMapping", workbookPart, dt, iCurrencyStyleId, alDataTypes);
            workbookPart.Workbook.Save();
        }

        public static DataTable ExtractExcelSheetValuesToDataTable(string xlsxFilePath)
        {
            DataTable dt = new DataTable();
            int iCount = 0;

            using (SpreadsheetDocument spreadSheetDocument = SpreadsheetDocument.Open(xlsxFilePath, false))
            {
                IEnumerable<Sheet> sheets = spreadSheetDocument.WorkbookPart.Workbook.GetFirstChild<Sheets>().Elements<Sheet>();
                string relationshipId = sheets.First().Id.Value;
                WorksheetPart worksheetPart = (WorksheetPart)spreadSheetDocument.WorkbookPart.GetPartById(relationshipId);
                Worksheet workSheet = worksheetPart.Worksheet;
                SheetData sheetData = workSheet.GetFirstChild<SheetData>();
                IEnumerable<Row> rows = sheetData.Descendants<Row>();

                foreach (var cell in rows.ElementAt(0))
                {
                    dt.Columns.Add(GetCellValue(spreadSheetDocument, (cell as Cell)));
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
            return dt;
        }
        #endregion
    }
}
