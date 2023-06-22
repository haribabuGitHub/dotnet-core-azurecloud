// <copyright file="SearchAdditionalParameters.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.Common
{
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    public class PrinterUtility
    {
        #region variable region
        private PrintWrapper objPrintWrapper;
        private readonly string sCompanyName;
        private readonly string createHeaderErrorString;
        private readonly string createBodyErrorString;
        private readonly string createFooterErrorString;
        private readonly int iLangCode;
        private readonly IConfiguration localConfig;
        private readonly Hashtable m_MessageSettings = null;
        private readonly int m_iClientId;
        private readonly string font = "Arial";
        private float dClientWidth;
        private float dMarginWidth;
        private readonly ArrayList columnsPosition;
        private bool showHeader;
        private bool showFooterNotes;
        private bool printLineAfterRow;
        private string fontPath;
        private int maxColumnCount = 8;
        #endregion

        #region Constructor
        public PrinterUtility(string utilityName, string sCompanyName, int iLangCode, IConfiguration localConfig, Hashtable m_MessageSettings, int m_iClientId, string font = null)
        {
            this.sCompanyName = sCompanyName;
            objPrintWrapper = null;
            createHeaderErrorString = utilityName + ".CreateHeader.Error";
            createFooterErrorString = utilityName + ".CreateFooter.Error";
            createBodyErrorString = utilityName + ".PrintFiscalYearList.Error";
            this.iLangCode = iLangCode;
            this.localConfig = localConfig;
            this.m_MessageSettings = m_MessageSettings;
            this.m_iClientId = m_iClientId;
            this.columnsPosition = new ArrayList();
            if (!string.IsNullOrEmpty(font))
            {
                this.font = font;
            }
        }
        #endregion

        #region Public Methods
        public MemoryStream CreatePDFList(Tuple<string, string, bool, bool, float, float, bool> printParameters, Dictionary<string, float> columnHeaders = null, List<List<PrinterEntity>> columns = null, Dictionary<string, float> footerNotes = null, bool isLandScape = false)
        {
            string sPath = printParameters.Item1;
            this.fontPath = printParameters.Item2;
            this.showHeader = printParameters.Item3;
            this.showFooterNotes = printParameters.Item4;
            this.printLineAfterRow = printParameters.Item7;
            MemoryStream objMemoryStream = new MemoryStream();
            if (!Directory.Exists(printParameters.Item1))
            {
                Directory.CreateDirectory(printParameters.Item1);
            }
            sPath = sPath + @"\" + Path.GetFileName(string.Format("{0}.pdf", Path.GetRandomFileName().Substring(0, 8)));

            CreateBody(sPath, columnHeaders, columns, footerNotes, isLandScape);
            using (FileStream objFileStream = new FileStream(sPath, FileMode.Open))
            {
                objMemoryStream.SetLength(objFileStream.Length);
                objFileStream.Read(objMemoryStream.GetBuffer(), 0, (int)objFileStream.Length);
            }
            File.Delete(sPath);
            return objMemoryStream;
        }


        #endregion

        #region Private Methods
        private void CreateBody(string sPath, Dictionary<string, float> columnHeaders = null, List<List<PrinterEntity>> columns = null, Dictionary<string, float> footerNotes = null, bool isLandScape = false)
        {
            int counter;
            int currentColumnCount;
            try
            {
                using (FileStream objFileStream = new FileStream(sPath, FileMode.Create))
                {
                    objPrintWrapper = new PrintWrapper(this.m_iClientId, this.fontPath);
                    objPrintWrapper.StartDoc(isLandScape);
                    CreateHeader();
                    CreateColumnHeader(columnHeaders);
                    if (columns != null && columns.Count > 0)
                    {
                        objPrintWrapper.CurrentY += objPrintWrapper.GetBodyTextHeight();
                        foreach (var item in columns)
                        {
                            counter = 0;
                            currentColumnCount = 0;
                            if (objPrintWrapper.CurrentY > objPrintWrapper.PageHeight - 80)
                            {
                                objPrintWrapper.NewPage();
                                CreateHeader();
                                CreateColumnHeader(columnHeaders);
                                objPrintWrapper.CurrentY += objPrintWrapper.GetBodyTextHeight();
                            }

                            ColumnCountForBody(item, ref currentColumnCount, ref counter);

                            if (this.printLineAfterRow)
                            {
                                objPrintWrapper.CurrentY += objPrintWrapper.GetBodyTextHeight();
                                objPrintWrapper.PrintLine(dMarginWidth, objPrintWrapper.CurrentY, objPrintWrapper.PageWidth - 2 * dMarginWidth, objPrintWrapper.CurrentY);
                            }
                        }
                        CreateFooter(15, objPrintWrapper.GetBodyTextHeight(), footerNotes);

                    }
                    objPrintWrapper.EndDoc();
                    objPrintWrapper.Save(objFileStream);
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString(createBodyErrorString, m_iClientId), p_objEx);
            }
        }

        private void ColumnCountForBody(List<PrinterEntity> item, ref int currentColumnCount, ref int counter)
        {
            if (objPrintWrapper.GetBodyTextHeight() < objPrintWrapper.GetTextHeight())
            {
                objPrintWrapper.CurrentY += objPrintWrapper.GetBodyTextHeight() + objPrintWrapper.GetTextHeight();
            }
            else
            {
                objPrintWrapper.CurrentY += objPrintWrapper.GetBodyTextHeight();
            }

            objPrintWrapper.MaxTextHeight = 11;
            foreach (PrinterEntity row in item)
            {
                CurrentColumnCountForBody(ref currentColumnCount, row, ref counter);
            }
        }

        private void CurrentColumnCountForBody(ref int currentColumnCount, PrinterEntity row, ref int counter)
        {
            if (currentColumnCount < this.maxColumnCount)
            {
                objPrintWrapper.SetFont(row.FontSize);
                objPrintWrapper.SetFontBold(row.IsBold);
                objPrintWrapper.CurrentX = (columnsPosition.Count > counter) ? (float)columnsPosition[counter++] : row.Size;
                float? maxWidth = (columnsPosition.Count > counter) ? (float)columnsPosition[counter] - (float)columnsPosition[counter - 1] : null;
                if (!string.IsNullOrEmpty(row.ColumnValue))
                {
                    objPrintWrapper.PrintTextNew(row.ColumnValue, row.IsContinueLine, maxWidth);
                }
                currentColumnCount++;
            }

        }

        private void CreateHeader()
        {
            float dBorderWidth;
            float dPageWidth;
            float dPageHeight;
            float dClientHeight;
            float dBodyHeight;

            try
            {
                string sDate = DateTime.Now.ToShortDateString();
                if (this.showHeader)
                {
                    dBorderWidth = 0;
                    dMarginWidth = 4;
                    dPageWidth = objPrintWrapper.PageWidth - 2 * (dBorderWidth + dMarginWidth);
                    dPageHeight = objPrintWrapper.PageHeight - 2 * (dBorderWidth + dMarginWidth);
                    dClientWidth = objPrintWrapper.PageWidth - 2 * dMarginWidth;
                    dClientHeight = objPrintWrapper.PageHeight - 2 * (dMarginWidth + 50);

                    objPrintWrapper.SetFont(this.font, 10);
                    objPrintWrapper.SetFontBold(true);
                    objPrintWrapper.DrawRectangle(dMarginWidth, dMarginWidth, dPageWidth, dPageHeight);

                    objPrintWrapper.PrintLine(dMarginWidth, dMarginWidth + 25, dPageWidth + dMarginWidth, dMarginWidth + 25);
                    objPrintWrapper.FillRect(dMarginWidth + 0.5, dMarginWidth + 0.5, dPageWidth - 1, 25 - 1);

                    if (sCompanyName.Length < 50)
                    {
                        objPrintWrapper.CurrentX = dMarginWidth + objPrintWrapper.GetTextWidth(" ");
                        objPrintWrapper.CurrentY = (25 - objPrintWrapper.GetTextHeight()) / 2 + dMarginWidth;
                        objPrintWrapper.PrintTextNew(sCompanyName, true);

                        objPrintWrapper.CurrentX = dClientWidth - objPrintWrapper.GetTextWidth(sDate + "W");
                        objPrintWrapper.CurrentY = (25 - objPrintWrapper.GetTextHeight()) / 2 + dMarginWidth;
                        objPrintWrapper.PrintTextNew(sDate, true);
                    }
                    else
                    {
                        objPrintWrapper.CurrentX = (dClientWidth - objPrintWrapper.GetTextWidth(sCompanyName + " " + sDate + " ")) / 2;
                        objPrintWrapper.CurrentY = (25 - objPrintWrapper.GetTextHeight()) / 2 + dMarginWidth;
                        objPrintWrapper.PrintTextNew(sCompanyName + " " + sDate, true);
                    }

                    //print footer
                    objPrintWrapper.PrintLine(dMarginWidth, dPageHeight - dMarginWidth - 25, dPageWidth + dMarginWidth, dPageHeight - dMarginWidth - 25);
                    objPrintWrapper.FillRect(dMarginWidth + 0.5, dPageHeight - dMarginWidth - 25 + 0.5, dPageWidth - 1, 25 + (dMarginWidth * 2) - 2);
                    string sFooterText = String.Format("{0} - {1}  ", CommonFunctions.FilterBusinessMessage(Globalization.GetString("ORGSEC.PrintOrgSec.ConfidentialData", m_iClientId), this.iLangCode.ToString(), localConfig), m_MessageSettings["DEF_RMCAPTION"]);
                    objPrintWrapper.CurrentX = dClientWidth - objPrintWrapper.GetTextWidth(sFooterText) - 1;
                    objPrintWrapper.CurrentY = (dPageHeight - 25) + objPrintWrapper.GetTextWidth("W");
                    objPrintWrapper.SetFontItalic(true);
                    objPrintWrapper.PrintTextNew(sFooterText, true);
                    objPrintWrapper.SetFontItalic(false);
                    sFooterText = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ORGSEC.PrintOrgSec.PageX", m_iClientId), this.iLangCode.ToString(), localConfig) + " " + objPrintWrapper.PageNumber;
                    objPrintWrapper.CurrentX = (dPageWidth - objPrintWrapper.GetTextWidth(sFooterText)) / 2;
                    objPrintWrapper.CurrentY = (dPageHeight - 25) + objPrintWrapper.GetTextWidth("W");
                    objPrintWrapper.SetFontBold(true);
                    objPrintWrapper.PrintTextNew(sFooterText, true);
                    objPrintWrapper.SetFontBold(false);

                    dBodyHeight = dClientHeight - 2 * 25;
                    objPrintWrapper.PageLimit = dBodyHeight;
                    objPrintWrapper.CurrentY = 40;
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString(createHeaderErrorString, m_iClientId), p_objExp);
            }
        }

        private void CreateFooter(float p_dCurrentX, float p_dHeight, Dictionary<string, float> footerNotes = null)
        {
            try
            {
                if (((objPrintWrapper.CurrentY) + (objPrintWrapper.GetTextHeight() * 8)) > objPrintWrapper.PageHeight - 80)
                {
                    objPrintWrapper.NewPage();
                    CreateHeader();
                }
                if (this.showFooterNotes && footerNotes != null)
                {
                    foreach (KeyValuePair<string, float> footerNote in footerNotes)
                    {
                        if (Array.IndexOf(footerNotes.Keys.ToArray(), footerNote.Key) == 0)
                        {
                            objPrintWrapper.CurrentY += (objPrintWrapper.GetBodyTextHeight() * 3);
                        }
                        else
                        {
                            objPrintWrapper.CurrentY += p_dHeight;
                        }
                        objPrintWrapper.CurrentX = p_dCurrentX;
                        objPrintWrapper.SetFont(this.font, footerNote.Value);

                        objPrintWrapper.SetFontBold(true);
                        objPrintWrapper.PrintTextNew(footerNote.Key, true);
                    }
                }
            }
            catch (RMAppException p_objEx)
            {
                throw new RMAppException(Globalization.GetString(createFooterErrorString, m_iClientId), p_objEx);
            }
        }

        private void CreateColumnHeader(Dictionary<string, float> columnHeaders = null)
        {
            float remainingWidth = this.dClientWidth;
            float textWidth = 0;
            float previousValue = 10;
            int columnCount = 0;
            try
            {
                if (columnHeaders != null && columnHeaders.Count > 0)
                {
                    objPrintWrapper.CurrentX = previousValue;
                    objPrintWrapper.SetFontBold(true);
                    if (columnHeaders.Count < this.maxColumnCount)
                    {
                        this.maxColumnCount = columnHeaders.Count;
                    }
                    
                    objPrintWrapper.CurrentY += objPrintWrapper.GetTextHeight();
                    foreach (KeyValuePair<string, float> header in columnHeaders)
                    {
                        this.SetColumnWidth(columnCount, ref textWidth, header, ref remainingWidth, ref previousValue);
                        columnCount++;
                    }

                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString(createFooterErrorString, m_iClientId), p_objEx);
            }
        }

        private void SetColumnWidth(int columnCount, ref float textWidth, KeyValuePair<string, float> header, ref float remainingWidth, ref float previousValue)
        {
            if (columnCount < this.maxColumnCount)
            {
                textWidth = ((this.dClientWidth - 2) * ((header.Value / 1000) * 2));
                if (remainingWidth > textWidth)
                {
                    if (columnsPosition.Count != this.maxColumnCount)
                    {
                        columnsPosition.Add(objPrintWrapper.CurrentX);
                    }

                    objPrintWrapper.PrintTextNew(header.Key, true);

                    if (objPrintWrapper.CurrentX < textWidth + previousValue)
                    {
                        objPrintWrapper.CurrentX = textWidth + previousValue;
                        previousValue += textWidth;
                    }
                    else
                    {
                        objPrintWrapper.CurrentX += 20;
                        previousValue = objPrintWrapper.CurrentX;
                    }
                    remainingWidth = this.dClientWidth - previousValue;
                }
                else
                {
                    throw new RMAppException("Column width greater than the page width");
                }

            }

        }

        #endregion
    }
}