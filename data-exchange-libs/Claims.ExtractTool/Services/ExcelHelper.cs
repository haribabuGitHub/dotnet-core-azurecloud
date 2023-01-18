using System;
using System.Collections;
using System.Data;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Claims.ExtractTool.Services
{
    public class ExcelHelper
    {
        /// <summary>
        /// Opens the excel document.
        /// </summary>
        /// <param name="dt">The data table.</param>
        /// <param name="xlsxFilePath">The XLSX file path.</param>
        /// <param name="xlsxReportTitle">The XLSX report title.</param>
        /// <param name="dataTypes">The data types.</param>
        public void OpenExcelDocument(DataTable dt, string xlsxFilePath, ArrayList dataTypes)
        {
            UInt32Value currencyStyleId;
            using (SpreadsheetDocument myWorkbook = SpreadsheetDocument.Create(xlsxFilePath, SpreadsheetDocumentType.Workbook))
            {
                WorkbookPart workbookPart = myWorkbook.AddWorkbookPart();
                WorkbookStylesPart workbookStylesPart = workbookPart.AddNewPart<WorkbookStylesPart>("rId3");
                Stylesheet stylesheet = new Stylesheet();
                workbookStylesPart.Stylesheet = stylesheet;                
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
            WorksheetPart worksheetPart;
            UInt32Value headerStyleId;

           
                worksheetPart = workbookPart.AddNewPart<WorksheetPart>(sheetName);
            Worksheet worksheet = new Worksheet();

            if (worksheetPart != null)
            {
                SheetData sheetData = new SheetData();
                Row header = new Row();
                header.RowIndex = (uint)1;
                Stylesheet styleSheet = workbookPart.WorkbookStylesPart.Stylesheet;
                Font font = new Font();
                Nullable<double> fontSize = 12;
                FontSize size = new FontSize()
                {
                    Val = fontSize.Value
                };
                font.AppendChild(size);
                Bold bold = new Bold();
                font.AppendChild(bold);
                styleSheet.Fonts = new Fonts();
                styleSheet.Fonts.AppendChild(font);
                UInt32Value resultFonts = 1U;
                styleSheet.Fonts.Count = 1U;

                System.Drawing.Color fillColor = System.Drawing.Color.LightBlue;
                HexBinaryValue Rgb = new HexBinaryValue()
                {
                    Value =
                                 System.Drawing.ColorTranslator.ToHtml(
                                     System.Drawing.Color.FromArgb(
                                         fillColor.A,
                                         fillColor.R,
                                         fillColor.G,
                                         fillColor.B)).Replace("#", string.Empty)
                };


                Fill fill = new Fill();
                fill.PatternFill = new PatternFill() { PatternType = PatternValues.Solid };
                fill.PatternFill.ForegroundColor = new ForegroundColor() { Rgb = Rgb };                
                styleSheet.Fills = new Fills();
                styleSheet.Fills.AppendChild(fill);

                headerStyleId = this.CreateCellFormat(styleSheet, resultFonts, UInt32Value.FromUInt32(7), UInt32Value.FromUInt32(7));

                foreach (DataColumn column in dt.Columns)
                {
                    Cell headerCell = this.CreateHeaderTextCell(column.ColumnName, headerStyleId);
                    header.AppendChild(headerCell);
                }

                sheetData.AppendChild(header);

                int excelRowIndex = 2;
                for (int rowIndexInTable = 0; rowIndexInTable < dt.Rows.Count; rowIndexInTable++)
                {
                    Row contentRow = this.CreateContentRow(dt.Rows[rowIndexInTable], dt.Columns.Count, currencyStyleId, dataTypes);
                    sheetData.AppendChild(contentRow);
                    excelRowIndex++;
                }
                worksheet.AppendChild(sheetData);
                worksheetPart.Worksheet = worksheet;
                worksheetPart.Worksheet.Save();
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
        /// <returns>Row Cell</returns>
        private Row CreateContentRow(DataRow dr, int headerColumnsCount, UInt32Value currencyFormatId, ArrayList dataTypes)
        {
            Row r = new Row();
            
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
                            c = this.CreateTextCell(string.Empty);
                            break;
                        case "Number":
                            c = this.CreateNumberCell(string.Empty);
                            break;
                        case "Currency":
                            c = this.CreateValueCell(dr[i], currencyFormatId);
                            break;
                        default:
                            c = this.CreateTextCell(string.Empty);
                            break;
                    }
                }

                r.AppendChild(c);
            }

            return r;
        }

        /// <summary>
        /// Creates the number cell.
        /// </summary>
        /// <param name="header">The header.</param>
        /// <param name="text">The text.</param>
        /// <param name="index">The index.</param>
        /// <returns>Number Cell</returns>
        private Cell CreateNumberCell(string text)
        {
            Cell c = new Cell();
            c.DataType = CellValues.Number;
            c.CellValue = new CellValue(text);
            return c;
        }

        /// <summary>
        /// Creates the value cell.
        /// </summary>
        /// <param name="cellValue">The cell value.</param>
        /// <param name="styleIndex">Index of the style.</param>
        /// <returns>Value Cell</returns>
        private Cell CreateValueCell(object cellValue, Nullable<uint> styleIndex)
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
        /// Creates the cell format.
        /// </summary>
        /// <param name="styleSheet">The style sheet.</param>
        /// <param name="fontIndex">Index of the font.</param>
        /// <param name="fillIndex">Index of the fill.</param>
        /// <param name="numberFormatId">The number format identifier.</param>
        /// <returns>Cell Format</returns>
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
            styleSheet.CellFormats = new CellFormats();
            styleSheet.CellFormats.AppendChild(cellFormat);
            UInt32Value result;
            try
            {
                if (styleSheet.CellFormats.Count == null)
                {
                    styleSheet.CellFormats.Count = 1U;
                }

                result = styleSheet.CellFormats.Count;
                styleSheet.CellFormats.Count++;
            }
            catch (Exception)
            {
                result = 1U;
            }

            return result;
        }

        /// <summary>
        /// Creates the text cell.
        /// </summary>
        /// <param name="header">The header.</param>
        /// <param name="text">The text.</param>
        /// <param name="index">The index.</param>
        /// <returns>Text Cell</returns>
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
        /// <param name="header">The header.</param>
        /// <param name="text">The text.</param>
        /// <param name="index">The index.</param>
        /// <param name="styleIndex">Index of the style.</param>
        /// <returns>Header Text Cell</returns>
        private Cell CreateHeaderTextCell(string text, Nullable<uint> styleIndex)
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

    }
}
