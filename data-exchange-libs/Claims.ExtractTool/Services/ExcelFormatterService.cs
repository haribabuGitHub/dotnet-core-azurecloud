using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Claims.ExtractTool.Services
{
    public class ExcelFormatterService : JsonFormatterService
    {
        private const string openXMLRelationships = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        private const string openXMLMarkUp = "http://schemas.openxmlformats.org/markup-compatibility/2006";
        private const string openXMLAC = "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac";
        private readonly Globals _globals;
        public ExcelFormatterService(Mapping mapping, IHelperService helper, IOptions<ModificationProfile> profile, IFileService fileService, Globals globals) : base(helper, mapping, profile, fileService, globals)
        {
            _globals = globals;
        }

        public override void WriteDocument(ExportDetails exportDetails)
        {
            string filepath = _fileService.GetTmpFileLocaltion(exportDetails);
            using (SpreadsheetDocument package = SpreadsheetDocument.Create(filepath, SpreadsheetDocumentType.Workbook))
            {
                CreatePartsForExcel(package);
            }
            if (!_globals.ExtractFileDetails.Any(x => x.FileName.Contains(exportDetails.ExportFileName)))
            {
                _globals.ExtractFileDetails.Add(new FileDetails() { FolderName = exportDetails.ExportFolder, FileName = exportDetails.ExportFileName, FileTypeEnum = Enums.FileType.EXTRACT, FullFilePath = filepath });
            }
            _fileService.WriteFile("", exportDetails);
        }

        private void CreatePartsForExcel(SpreadsheetDocument document)
        {
            SheetData partSheetData = GenerateSheetdataForDetails();

            WorkbookPart workbookPart1 = document.AddWorkbookPart();
            GenerateWorkbookPartContent(workbookPart1);

            WorksheetPart worksheetPart1 = workbookPart1.AddNewPart<WorksheetPart>("rId1");
            GenerateWorksheetPartContent(worksheetPart1, partSheetData);
        }

        private static void GenerateWorksheetPartContent(WorksheetPart worksheetPart1, SheetData sheetData1)
        {
            Worksheet worksheet = new Worksheet() { MCAttributes = new MarkupCompatibilityAttributes() { Ignorable = "x14ac" } };
            worksheet.AddNamespaceDeclaration("r", openXMLRelationships);
            worksheet.AddNamespaceDeclaration("mc", openXMLMarkUp);
            worksheet.AddNamespaceDeclaration("x14ac", openXMLAC);
            SheetDimension sheetDimension1 = new SheetDimension() { Reference = "A1" };

            SheetViews sheetViews1 = new SheetViews();

            SheetView sheetView1 = new SheetView() { TabSelected = true, WorkbookViewId = (UInt32Value)0U };
            Selection selection1 = new Selection() { ActiveCell = "A1", SequenceOfReferences = new ListValue<StringValue>() { InnerText = "A1" } };

            sheetView1.AppendChild(selection1);

            sheetViews1.AppendChild(sheetView1);
            SheetFormatProperties sheetFormatProperties1 = new SheetFormatProperties() { DefaultRowHeight = 15D, DyDescent = 0.25D };

            PageMargins pageMargins1 = new PageMargins() { Left = 0.7D, Right = 0.7D, Top = 0.75D, Bottom = 0.75D, Header = 0.3D, Footer = 0.3D };
            worksheet.AppendChild(sheetDimension1);
            worksheet.AppendChild(sheetViews1);
            worksheet.AppendChild(sheetFormatProperties1);
            worksheet.AppendChild(sheetData1);
            worksheet.AppendChild(pageMargins1);
            worksheetPart1.Worksheet = worksheet;
        }
        private SheetData GenerateSheetdataForDetails()
        {
            SheetData sheetData1 = new SheetData();
            string content = JsonConvert.SerializeObject(jFinalList);
            DataTable table = (DataTable)JsonConvert.DeserializeObject(content, (typeof(DataTable)));
            
            Row HeaderRow = CreateExcelHeaderRow(table.Columns, out List<String> columns);
            
            sheetData1.AppendChild(HeaderRow);
            
            foreach (DataRow dsRow in table.Rows)
            {
                Row partsRows = CreateExcelRow(dsRow, columns);                
                sheetData1.AppendChild(partsRows);
            }
            return sheetData1;
        }
        private static void GenerateWorkbookPartContent(WorkbookPart workbookPart1)
        {
            Workbook workbook1 = new Workbook();
            Sheets sheets1 = new Sheets();
            Sheet sheet1 = new Sheet() { Name = "Sheet1", SheetId = (UInt32Value)1U, Id = "rId1" };
            sheets1.AppendChild(sheet1);
            workbook1.AppendChild(sheets1);
            workbookPart1.Workbook = workbook1;
        }
        private Row CreateExcelHeaderRow(DataColumnCollection colCollection, out List<String> columns)
        {
            Row headerRow = new Row();
            columns = new List<string>();
            foreach (System.Data.DataColumn column in colCollection)
            {                
                headerRow.AppendChild(CreateHeaderTextCell(column.ColumnName));
                columns.Add(column.ColumnName);
            }
            return headerRow;
        }

        private Row CreateExcelRow(DataRow dsrow, List<string> columns)
        {
            Row newRow = new Row();
            foreach (string col in columns)
            {                
                newRow.AppendChild(CreateCell(dsrow[col].ToString()));
            }
            return newRow;
        }

        private Cell CreateCell(string text)
        {
            Cell cell = new Cell();            
            cell = AddValueToCell(cell, text);
            return cell;
        }

        /// <summary>
        /// Adds the value to cell.
        /// </summary>
        /// <param name="cell">The cell.</param>
        /// <param name="text">The text.</param>
        /// <returns>Cell value</returns>
        private static Cell AddValueToCell(Cell cell, string text)
        {
            cell.DataType = CellValues.InlineString;
            cell.RemoveAllChildren();
            InlineString inlineString = new InlineString();
            DocumentFormat.OpenXml.Spreadsheet.Text t = new DocumentFormat.OpenXml.Spreadsheet.Text();
            t.Text = text;
            inlineString.AppendChild(t);
            cell.AppendChild(inlineString);
            return cell;
        }

        /// <summary>
        /// Creates the header text cell.
        /// </summary>        
        /// <param name="text">The text.</param>        
        /// <returns>Cell Header Text</returns>
        private static Cell CreateHeaderTextCell(string text)
        {
            Cell c = new Cell();
            c.DataType = CellValues.InlineString;

            InlineString inlineString = new InlineString();
            DocumentFormat.OpenXml.Spreadsheet.Text t = new DocumentFormat.OpenXml.Spreadsheet.Text();

            t.Text = text;
            inlineString.AppendChild(t);
            c.AppendChild(inlineString);
            return c;
        }
    }
}
