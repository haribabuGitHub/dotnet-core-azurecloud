// <copyright file="MultiLanguage.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.Application.RMUtilities
{
    using System;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// ML Implementation.
    /// </summary>
    public class MultiLanguage
    {
        /// <summary>
        /// UserName.
        /// </summary>
        private readonly string userName = string.Empty;

        /// <summary>
        /// Connection String.
        /// </summary>
        private readonly string connectString = string.Empty;

        /// <summary>
        /// Private variable for Client Id.
        /// </summary>
        private readonly int clientId = 0;

        /// <summary>
        /// IConfiguration Service.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property.
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Initializes a new instance of the <see cref="MultiLanguage"/> class.
        /// Constructor.
        /// </summary>
        /// <param name="loginName">loginName.</param>
        /// <param name="connectString">connectString.</param>
        /// <param name="clientId">clientId.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        public MultiLanguage(string loginName, string connectString, int clientId, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            this.userName = loginName;
            this.connectString = connectString;
            this.clientId = clientId;
            this.configKeys = configJson;
            this.connectionStrings = connectionStringKeys;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MultiLanguage"/> class.
        /// </summary>
        /// <param name="connectString">p_sConnectString.</param>
        /// <param name="clientId">clientId.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        public MultiLanguage(string connectString, int clientId, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            this.connectString = connectString;
            this.clientId = clientId;
            this.configKeys = configJson;
            this.connectionStrings = connectionStringKeys;
        }

        /// <summary>
        /// Get the languages that are supported.
        /// </summary>
        /// <param name="p_objXmlDocument">p_objXmlDocument.</param>
        /// <returns>XmlDocument.</returns>
        public XmlDocument GetLanguages(XmlDocument p_objXmlDocument)
        {
            string pageID = string.Empty;
            string langId = string.Empty;
            try
            {
                XmlElement objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//PageId");
                if (objElement != null)
                {
                    pageID = objElement.InnerText;
                }

                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//LangId");
                if (objElement != null)
                {
                    langId = objElement.InnerText;
                }

                string sSQL = "SELECT * FROM SYS_LANGUAGES ORDER BY LANGUAGE_NAME";
                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//MultiLanguageSetup/listhead");

                XmlElement objRowHeader = p_objXmlDocument.CreateElement("RowId");
                objRowHeader.InnerText = "Row Id";
                objElement.AppendChild(objRowHeader);

                objRowHeader = p_objXmlDocument.CreateElement("LanguageName");
                objRowHeader.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrLangName", 0, pageID, this.clientId), langId, this.configKeys);
                objElement.AppendChild(objRowHeader);

                objRowHeader = p_objXmlDocument.CreateElement("Suppported");
                objRowHeader.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrSupported", 0, pageID, this.clientId), langId, this.configKeys);
                objElement.AppendChild(objRowHeader);

                objRowHeader = p_objXmlDocument.CreateElement("FormatDate");
                objRowHeader.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrDateFormat", 0, pageID, this.clientId), langId, this.configKeys);
                objElement.AppendChild(objRowHeader);

                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//MultiLanguageSetup");
                using (DbReader objRead = DbFactory.GetDbReader(this.connectionStrings.RMXSecurity, sSQL))
                {
                    while (objRead.Read())
                    {
                        XmlElement objLstRow = p_objXmlDocument.CreateElement("listrow");

                        XmlElement objRowTxt = p_objXmlDocument.CreateElement("RowId");
                        objRowTxt.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("LANG_ID"));
                        objLstRow.AppendChild(objRowTxt);

                        objRowTxt = p_objXmlDocument.CreateElement("LanguageName");
                        objRowTxt.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("LANGUAGE_NAME"));
                        objLstRow.AppendChild(objRowTxt);

                        objRowTxt = p_objXmlDocument.CreateElement("Suppported");
                        objRowTxt.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("SUPPORTED_FLAG"));
                        if (objRowTxt.InnerText == "-1")
                        {
                            objRowTxt.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("lblYes", 0, pageID, this.clientId), langId, configKeys);
                        }
                        else
                        {
                            objRowTxt.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("lblNo", 0, pageID, this.clientId), langId, configKeys);
                        }

                        objLstRow.AppendChild(objRowTxt);

                        objRowTxt = p_objXmlDocument.CreateElement("FormatDate");
                        objRowTxt.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("DATEFORMAT"));
                        objLstRow.AppendChild(objRowTxt);
                        objElement.AppendChild(objLstRow);
                    }
                }

                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new Exception(Globalization.GetString("MultiLanguage.GetLanguage.Error", this.clientId, langId), p_objEx);
            }
        }

        /// <summary>
        /// GetLanguageFormats.
        /// </summary>
        /// <param name="objXmlDocument">objXmlDocument.</param>
        /// <returns>XmlDocument.</returns>
        public XmlDocument GetLanguageFormats(XmlDocument objXmlDocument)
        {
            try
            {
                string sql = "select CODE_ID,SHORT_CODE,CODE_DESC from CODES_TEXT where CODE_ID in (select CODE_ID from CODES where TABLE_ID=(select TABLE_ID from GLOSSARY where SYSTEM_TABLE_NAME='COUNTRY') and deleted_flag='0')";
                int defaultCountry = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.connectString, " SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = 'DEFAULT_COUNTRY'"), this.clientId);
                XmlElement objElement = (XmlElement)objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead");
                XmlElement objElem = (XmlElement)objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/RowId");
                XmlElement objRowHeader;
                if (objElem == null)
                {
                    objRowHeader = objXmlDocument.CreateElement("RowId");
                    objRowHeader.InnerText = "Row Id";
                    objElement.AppendChild(objRowHeader);
                }

                objElem = (XmlElement)objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/CountryName");
                if (objElem == null)
                {
                    objRowHeader = objXmlDocument.CreateElement("CountryName");
                    objRowHeader.InnerText = "Country Name";
                    objElement.AppendChild(objRowHeader);
                }

                objElem = (XmlElement)objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/ZipCodeFormat");
                if (objElem == null)
                {
                    objRowHeader = objXmlDocument.CreateElement("ZipCodeFormat");
                    objRowHeader.InnerText = "ZipCode Format";
                    objElement.AppendChild(objRowHeader);
                }

                objElem = (XmlElement)objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/PhoneFormat");
                if (objElem == null)
                {
                    objRowHeader = objXmlDocument.CreateElement("PhoneFormat");
                    objRowHeader.InnerText = "Phone Format";
                    objElement.AppendChild(objRowHeader);
                }

                objElem = (XmlElement)objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/SSNFormat");
                if (objElem == null)
                {
                    objRowHeader = objXmlDocument.CreateElement("SSNFormat");
                    objRowHeader.InnerText = "SSN Format";
                    objElement.AppendChild(objRowHeader);
                }

                objElem = (XmlElement)objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/MaskDirection");
                if (objElem == null)
                {
                    objRowHeader = objXmlDocument.CreateElement("MaskDirection");
                    objRowHeader.InnerText = "Mask Direction";
                    objElement.AppendChild(objRowHeader);
                }

                objElem = (XmlElement)objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/MaskLength");
                if (objElem == null)
                {
                    objRowHeader = objXmlDocument.CreateElement("MaskLength");
                    objRowHeader.InnerText = "Mask Length";
                    objElement.AppendChild(objRowHeader);
                }

                objElem = (XmlElement)objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/UseGST");
                if (objElem == null)
                {
                    objRowHeader = objXmlDocument.CreateElement("UseGST");
                    objRowHeader.InnerText = "Use GST";
                    objElement.AppendChild(objRowHeader);
                }

                objElem = (XmlElement)objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/GSTRate");
                if (objElem == null)
                {
                    objRowHeader = objXmlDocument.CreateElement("GSTRate");
                    objRowHeader.InnerText = "GST Rate";
                    objElement.AppendChild(objRowHeader);
                }

                objElem = (XmlElement)objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/AutoCalcDescAdj");
                if (objElem == null)
                {
                    objRowHeader = objXmlDocument.CreateElement("AutoCalcDescAdj");
                    objRowHeader.InnerText = "Auto Calculate Decreasing adjustment";
                    objElement.AppendChild(objRowHeader);
                }

                objElem = (XmlElement)objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/GSTNLength");
                if (objElem == null)
                {
                    objRowHeader = objXmlDocument.CreateElement("GSTNLength");
                    objRowHeader.InnerText = "GSTN Length";
                    objElement.AppendChild(objRowHeader);
                }

                objElem = (XmlElement)objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/DefaultCountry");
                if (objElem == null)
                {
                    objRowHeader = objXmlDocument.CreateElement("DefaultCountry");
                    objRowHeader.InnerText = "Default Country";
                    objElement.AppendChild(objRowHeader);
                }

                objElement = (XmlElement)objXmlDocument.SelectSingleNode("//RegionalLanguageSetup");
                XmlElement objElemListRow = (XmlElement)objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listrow");
                if (objElemListRow == null)
                {
                    DbReader objRead;
                    using (objRead = DbFactory.GetDbReader(this.connectString, sql))
                    {
                        while (objRead.Read())
                        {
                            string sCountryRowId = Conversion.ConvertObjToStr(objRead.GetValue("CODE_ID"));
                            XmlElement objLstRow = objXmlDocument.CreateElement("listrow");

                            XmlElement objRowTxt = objXmlDocument.CreateElement("RowId");
                            objRowTxt.InnerText = sCountryRowId;
                            objLstRow.AppendChild(objRowTxt);

                            objRowTxt = objXmlDocument.CreateElement("CountryName");
                            objRowTxt.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("SHORT_CODE")) + " " + Conversion.ConvertObjToStr(objRead.GetValue("CODE_DESC"));
                            objLstRow.AppendChild(objRowTxt);

                            objRowTxt = objXmlDocument.CreateElement("ZipCodeFormat");
                            objRowTxt.InnerText = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.connectString, "SELECT ZIPCODE_FORMATDESC FROM ZIPCODE_FORMAT WHERE COUNTRY_ID=" + sCountryRowId));
                            if (objRowTxt.InnerText == "0")
                            {
                                objRowTxt.InnerText = " ";
                            }

                            objLstRow.AppendChild(objRowTxt);

                            objRowTxt = objXmlDocument.CreateElement("PhoneFormat");
                            objRowTxt.InnerText = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.connectString, "SELECT PHONE_FORMATDESC FROM PHONE_FORMAT WHERE COUNTRY_ID=" + sCountryRowId));
                            if (objRowTxt.InnerText == "0")
                            {
                                objRowTxt.InnerText = " ";
                            }

                            objLstRow.AppendChild(objRowTxt);
                            objRowTxt = objXmlDocument.CreateElement("SSNFormat");
                            XmlElement objRowTxt1 = objXmlDocument.CreateElement("MaskDirection");
                            XmlElement objRowTxt2 = objXmlDocument.CreateElement("MaskLength");
                            string sSql = string.Format("SELECT SSN_FORMATDESC, MASK_LENGTH, MASK_DIRECTION FROM SSN_FORMAT WHERE COUNTRY_ID='{0}'", sCountryRowId);
                            string sSSNDesc = string.Empty;
                            string sMaskDirection = string.Empty;
                            int iMaskLength = 0;
                            using (DbReader dbr = DbFactory.ExecuteReader(this.connectString, sSql))
                            {
                                while (dbr.Read())
                                {
                                    if (sSSNDesc == string.Empty)
                                    {
                                        sSSNDesc = dbr.GetString("SSN_FORMATDESC");
                                    }
                                    else
                                    {
                                        sSSNDesc = sSSNDesc + " , " + dbr.GetString("SSN_FORMATDESC");
                                    }

                                    iMaskLength = dbr.GetInt16("MASK_LENGTH");
                                    sMaskDirection = dbr.GetString("MASK_DIRECTION");
                                }

                                objRowTxt.InnerText = sSSNDesc;
                                objLstRow.AppendChild(objRowTxt);
                            }

                            if (objRowTxt.InnerText == "0")
                            {
                                objRowTxt.InnerText = " ";
                            }

                            if (!string.IsNullOrEmpty(sMaskDirection))
                            {
                                objRowTxt1.InnerText = sMaskDirection == "L" ? "Left" : "Right";
                            }
                            else
                            {
                                objRowTxt1.InnerText = "Left";
                            }

                            if (iMaskLength == 0)
                            {
                                iMaskLength = 5;
                            }

                            objRowTxt2.InnerText = iMaskLength.ToString();
                            objLstRow.AppendChild(objRowTxt1);
                            objLstRow.AppendChild(objRowTxt2);

                            bool bUseGST = false;
                            bool bAutoCalcDescAdj = false;
                            int iGSTLenght = 0;
                            double dblGSTRate = 0;
                            using (DbReader objGSTRdr = DbFactory.GetDbReader(this.connectString, "SELECT * FROM GST_SETTING WHERE COUNTRY_ID=" + sCountryRowId))
                            {
                                if (objGSTRdr.Read())
                                {
                                    bAutoCalcDescAdj = Conversion.ConvertObjToBool(objGSTRdr.GetValue("AUTO_DESC_ADJ"), this.clientId);
                                    bUseGST = Conversion.ConvertObjToBool(objGSTRdr.GetValue("USE_GST"), this.clientId);
                                    dblGSTRate = Conversion.ConvertObjToDouble(objGSTRdr.GetValue("GST_RATE"), this.clientId);
                                    iGSTLenght = Conversion.ConvertObjToInt(objGSTRdr.GetValue("GSTN_LENGTH"), this.clientId);
                                }
                            }

                            objRowTxt = objXmlDocument.CreateElement("UseGST");
                            objRowTxt.InnerText = bUseGST.ToString();
                            objLstRow.AppendChild(objRowTxt);

                            objRowTxt = objXmlDocument.CreateElement("AutoCalcDescAdj");
                            objRowTxt.InnerText = bAutoCalcDescAdj.ToString();
                            objLstRow.AppendChild(objRowTxt);

                            objRowTxt = objXmlDocument.CreateElement("GSTNLength");
                            objRowTxt.InnerText = iGSTLenght.ToString();
                            objLstRow.AppendChild(objRowTxt);

                            objRowTxt = objXmlDocument.CreateElement("GSTRate");
                            objRowTxt.InnerText = dblGSTRate.ToString() + "%";
                            objLstRow.AppendChild(objRowTxt);

                            if (defaultCountry == Conversion.ConvertStrToInteger(sCountryRowId))
                            {
                                objRowTxt = objXmlDocument.CreateElement("DefaultCountry");
                                objRowTxt.InnerText = "True";
                                objLstRow.AppendChild(objRowTxt);
                            }
                            else
                            {
                                objRowTxt = objXmlDocument.CreateElement("DefaultCountry");
                                objRowTxt.InnerText = "False";
                                objLstRow.AppendChild(objRowTxt);
                            }

                            objElement.AppendChild(objLstRow);
                        }
                    }
                }
            }
            catch (Exception)
            {
            }

            return objXmlDocument;
        }

        /// <summary>
        /// GetFormatLists.
        /// </summary>
        /// <param name="p_objXmlDocument">p_objXmlDocument.</param>
        /// <returns>XmlDocument.</returns>
        public XmlDocument GetFormatLists(XmlDocument p_objXmlDocument)
        {
            string sql = string.Empty;
            DbReader objRdr = null;
            XmlElement objElm = null;
            XmlElement objNewElm = null;
            XmlElement objElement = null;
            XmlElement objMaskLength = null;
            XmlElement objElmMaskDirection = null;
            int isSSNNumeric;
            string countryId = string.Empty;
            string value = string.Empty;
            string maskDirection = string.Empty;
            double dblGSTRate = 0;
            bool useGST = false;
            bool autoCalcDescAdj = false;
            int maskLength = 0;
            int iGSTNLength = 0;
            XmlElement objGST = null;
            XmlElement xmlElement = null;
            objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
            if (objElement != null)
            {
                if (objElement.InnerText != null)
                {
                    if (objElement.InnerText.Trim() != string.Empty)
                    {
                        countryId = objElement.InnerText;
                        sql = "select CODE_ID,SHORT_CODE,CODE_DESC from CODES_TEXT where CODE_ID=" + countryId;
                        using (objRdr = DbFactory.GetDbReader(this.connectString, sql))
                        {
                            while (objRdr.Read())
                            {
                                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Country']");
                                objElement.InnerText = Conversion.ConvertObjToStr(objRdr.GetValue("SHORT_CODE")) + " " + Conversion.ConvertObjToStr(objRdr.GetValue("CODE_DESC"));
                                objElement.SetAttribute("shortcode", Convert.ToString(objRdr.GetValue("SHORT_CODE")));
                            }
                        }

                        sql = "SELECT ZIPCODE_FORMAT_DESC FROM ZIPCODE_FORMAT_LIST";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ZipCodeFormats']");
                        objElm.InnerText = string.Empty;
                        if (objElm != null)
                        {
                            objNewElm = p_objXmlDocument.CreateElement("option");
                            objElm.AppendChild(objNewElm);
                            objNewElm = null;
                            using (objRdr = DbFactory.GetDbReader(this.connectString, sql))
                            {
                                while (objRdr.Read())
                                {
                                    objNewElm = p_objXmlDocument.CreateElement("option");
                                    objNewElm.SetAttribute("value", objRdr.GetString(0));
                                    objNewElm.InnerText = objRdr.GetString(0);
                                    objElm.AppendChild(objNewElm);
                                    objNewElm = null;
                                }
                            }
                        }

                        objElm.Attributes["value"].Value = Convert.ToString(DbFactory.ExecuteScalar(this.connectString, "SELECT ZIPCODE_FORMATDESC FROM ZIPCODE_FORMAT WHERE COUNTRY_ID=" + countryId));
                        sql = "SELECT PHONE_FORMAT_DESC FROM PHONE_FORMAT_LIST";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='PhoneFormats']");
                        objElm.InnerText = string.Empty;
                        if (objElm != null)
                        {
                            objNewElm = p_objXmlDocument.CreateElement("option");
                            objElm.AppendChild(objNewElm);
                            objNewElm = null;
                            using (objRdr = DbFactory.GetDbReader(this.connectString, sql))
                            {
                                while (objRdr.Read())
                                {
                                    objNewElm = p_objXmlDocument.CreateElement("option");
                                    objNewElm.SetAttribute("value", objRdr.GetString(0));
                                    objNewElm.InnerText = objRdr.GetString(0);
                                    objElm.AppendChild(objNewElm);
                                    objNewElm = null;
                                }
                            }
                        }

                        objElm.Attributes["value"].Value = Convert.ToString(DbFactory.ExecuteScalar(this.connectString, "SELECT PHONE_FORMATDESC FROM PHONE_FORMAT WHERE COUNTRY_ID=" + countryId));
                        sql = "SELECT SSN_FORMAT_DESC  FROM SSN_FORMAT_LIST";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SSNFormats']");
                        objElm.InnerText = string.Empty;
                        if (objElm != null)
                        {
                            objNewElm = p_objXmlDocument.CreateElement("option");
                            objElm.AppendChild(objNewElm);
                            objNewElm = null;
                            using (objRdr = DbFactory.GetDbReader(this.connectString, sql))
                            {
                                while (objRdr.Read())
                                {
                                    objNewElm = p_objXmlDocument.CreateElement("option");
                                    objNewElm.SetAttribute("value", objRdr.GetString(0));
                                    objNewElm.InnerText = objRdr.GetString(0);
                                    objElm.AppendChild(objNewElm);
                                    objNewElm = null;
                                }
                            }
                        }

                        objRdr = null;
                        using (objRdr = DbFactory.GetDbReader(this.connectString, "SELECT SSN_FORMATDESC,SSN_ISNUMERIC, MASK_LENGTH, MASK_DIRECTION FROM SSN_FORMAT WHERE COUNTRY_ID=" + countryId))
                        {
                            while (objRdr.Read())
                            {
                                if (string.IsNullOrEmpty(value))
                                {
                                    value = objRdr.GetString("SSN_FORMATDESC");
                                }
                                else
                                {
                                    value = value + "," + objRdr.GetString("SSN_FORMATDESC");
                                }

                                isSSNNumeric = Convert.ToInt16(objRdr.GetValue("SSN_ISNUMERIC"));
                                if (isSSNNumeric == 0)
                                {
                                    objElm.Attributes["isnumeric"].Value = "false";
                                }
                                else
                                {
                                    objElm.Attributes["isnumeric"].Value = "true";
                                }

                                maskLength = objRdr.GetInt16("MASK_LENGTH");
                                maskDirection = objRdr.GetString("MASK_DIRECTION");
                            }
                        }

                        objElm.Attributes["value"].Value = value;
                        objMaskLength = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='MaskLength']");
                        objMaskLength.InnerText = string.Empty;
                        if (maskLength == 0)
                        {
                            maskLength = 5;
                        }

                        objMaskLength.SetAttribute("value", maskLength.ToString());

                        objElmMaskDirection = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='MaskDirection']");
                        objElmMaskDirection.InnerText = string.Empty;
                        if (string.IsNullOrEmpty(maskDirection))
                        {
                            maskDirection = "L";
                        }

                        objElmMaskDirection.SetAttribute("value", maskDirection);

                        objRdr = DbFactory.ExecuteReader(this.connectString, "SELECT * FROM GST_SETTING WHERE COUNTRY_ID=" + countryId);
                        while (objRdr.Read())
                        {
                            autoCalcDescAdj = Conversion.ConvertObjToBool(objRdr.GetValue("AUTO_DESC_ADJ"), this.clientId);
                            useGST = Conversion.ConvertObjToBool(objRdr.GetValue("USE_GST"), this.clientId);

                            dblGSTRate = Conversion.ConvertObjToDouble(objRdr.GetValue("GST_RATE"), this.clientId);

                            iGSTNLength = Conversion.ConvertObjToInt(objRdr.GetValue("GSTN_LENGTH"), this.clientId);
                        }

                        objGST = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='AutoCalcDescAdj']");
                        if (objGST != null)
                        {
                            objGST.InnerText = autoCalcDescAdj.ToString();
                        }

                        objGST = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='GSTNLength']");
                        if (objGST != null)
                        {
                            objGST.InnerText = iGSTNLength.ToString();
                        }

                        objGST = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='GSTRate']");
                        if (objGST != null)
                        {
                            objGST.InnerText = dblGSTRate.ToString();
                        }

                        objGST = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseGST']");
                        if (objGST != null)
                        {
                            objGST.InnerText = useGST.ToString();
                        }

                        xmlElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DefaultCountry']");
                        if (xmlElement != null)
                        {
                            if (Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.connectString, " SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = 'DEFAULT_COUNTRY'"), this.clientId) == Conversion.ConvertStrToInteger(countryId))
                            {
                                xmlElement.InnerText = "True";
                            }
                            else
                            {
                                xmlElement.InnerText = "False";
                            }
                        }
                    }
                }
            }

            return p_objXmlDocument;
        }

        /// <summary>
        /// Get Multi langage selected.
        /// </summary>
        /// <param name="p_objXmlDocument">p_objXmlDocument.</param>
        /// <returns>XmlDocument.</returns>
        public XmlDocument GetSelectedMultiLanguageInfo(XmlDocument p_objXmlDocument)
        {
            XmlElement objElement = null;
            string sql = string.Empty;
            DbReader objRead = null;
            XmlElement objElm = null;
            XmlElement objNewElm = null;
            string langId = string.Empty;
            string dateFormat = string.Empty;
            string pageID = string.Empty;

            try
            {
                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//PageId");
                if (objElement != null)
                {
                    pageID = objElement.InnerText;
                }

                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//LangId");
                if (objElement != null)
                {
                    langId = objElement.InnerText;
                }

                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                if (objElement != null)
                {
                    if (objElement.InnerText != null)
                    {
                        if (objElement.InnerText.Trim() != string.Empty)
                        {
                            langId = objElement.InnerText;
                            sql = "SELECT LANGUAGE_NAME,SUPPORTED_FLAG,DATEFORMAT FROM SYS_LANGUAGES WHERE LANG_ID=" + objElement.InnerText;

                            using (objRead = DbFactory.GetDbReader(this.connectionStrings.RMXSecurity, sql))
                            {
                                while (objRead.Read())
                                {
                                    objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='LanguageName']");
                                    objElement.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("LANGUAGE_NAME"));

                                    objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Supported']");
                                    objElement.Attributes["value"].Value = Conversion.ConvertObjToStr(objRead.GetValue("SUPPORTED_FLAG"));
                                    objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='FormatDate']");
                                    dateFormat = Conversion.ConvertObjToStr(objRead.GetValue("DATEFORMAT")); 
                                }
                            }

                            sql = "SELECT DATE_FORMAT_DESC FROM DATE_FORMAT_LIST";
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='FormatDate']");
                            objElm.InnerText = string.Empty;
                            if (objElm != null)
                            {
                                objNewElm = p_objXmlDocument.CreateElement("option");
                                objElm.AppendChild(objNewElm);
                                objNewElm = null;
                                using (objRead = DbFactory.GetDbReader(this.connectionStrings.RMXSecurity, sql))
                                {
                                    while (objRead.Read())
                                    {
                                        objNewElm = p_objXmlDocument.CreateElement("option");
                                        objNewElm.SetAttribute("value", objRead.GetString(0));
                                        objNewElm.InnerText = objRead.GetString(0);
                                        objElm.AppendChild(objNewElm);
                                        objNewElm = null;
                                    }
                                }
                            }

                            objElm.Attributes["value"].Value = dateFormat;
                        }
                    }
                }

                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new Exception(Globalization.GetString("MultiLanguage.GetSelectedMultiLanguageInfo.Error", this.clientId, langId), p_objEx);
            }
        }

        /// <summary>
        /// Update the Language.
        /// </summary>
        /// <param name="p_objXmlDocument">p_objXmlDocument.</param>
        /// <returns>XmlDocument.</returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument)
        {
            int isNumeric;
            string sRowId = string.Empty;
            string sSuppFlag = string.Empty;
            string sDateFormat = string.Empty;
            string[] sDataSeparator = { "," };
            string sql = string.Empty;
            XmlElement objElm = null;
            DbWriter dbr = null;
            DbReader objRead = null;
            string splitValue = string.Empty;
            string[] sValue = { };
            string sTemp = string.Empty;
            string sLangId = string.Empty;
            string pageID = string.Empty;
            int maskLength = 0;
            string maskDirection = string.Empty;
            bool useGST = false;
            bool autocalcDescAdj = false;
            double dblGSTRate = 0;
            int iGSTNLength = 0;
            bool isDefaultCountry = false;
            DbWriter objWriter = null;
            try
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//form");
                if (objElm != null)
                {
                    if (objElm.Attributes["name"] != null && objElm.Attributes["name"].Value != "RegionalLanguageSetup")
                    {
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                        if (objElm != null)
                        {
                            sRowId = objElm.InnerText;
                        }

                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Supported']");
                        if (objElm != null)
                        {
                            sSuppFlag = objElm.GetAttribute("value");
                        }

                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='FormatDate']");
                        if (objElm != null)
                        {
                            sDateFormat = objElm.GetAttribute("value");
                        }

                        if (!string.IsNullOrEmpty(sRowId))
                        {
                            dbr = DbFactory.GetDbWriter(this.connectionStrings.RMXSecurity);
                            dbr.Tables.Add("SYS_LANGUAGES");
                            dbr.Where.Add(string.Format("LANG_ID={0}", sRowId));
                            dbr.Fields.Add("SUPPORTED_FLAG", sSuppFlag);
                            dbr.Fields.Add("DATEFORMAT", sDateFormat); 
                            dbr.Execute();
                        }
                    }
                    else
                    {
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//PageId");
                        if (objElm != null)
                        {
                            pageID = objElm.InnerText;
                        }

                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//LangId");
                        if (objElm != null)
                        {
                            sLangId = objElm.InnerText;
                        }

                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                        if (objElm != null)
                        {
                            sRowId = objElm.InnerText;
                        }

                        if (!string.IsNullOrEmpty(sRowId) && sRowId != "0")
                        {
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DefaultCountry']");
                            if (objElm != null)
                            {
                                if (Conversion.ConvertStrToBool(objElm.InnerText))
                                {
                                    objWriter = DbFactory.GetDbWriter(this.connectString);
                                    objWriter.Tables.Add("PARMS_NAME_VALUE");
                                    objWriter.Fields.Add("STR_PARM_VALUE", sRowId);
                                    objWriter.Where.Add(" PARM_NAME='DEFAULT_COUNTRY'");
                                    objWriter.Execute();
                                    objWriter = null;
                                    isDefaultCountry = true;
                                }
                                else
                                {
                                    if (Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.connectString, " SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = 'DEFAULT_COUNTRY'"), this.clientId) == Conversion.ConvertStrToInteger(sRowId))
                                    {
                                        throw new RMAppException(Globalization.GetString("MultiLanguage.Save.Defaultcountry", this.clientId, sLangId));
                                    }
                                }
                            }

                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='PhoneFormats']");
                            if (objElm != null)
                            {
                                sTemp = objElm.InnerText == "0" ? "0" : Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.connectString, "SELECT PHONE_FORMAT_DESC FROM PHONE_FORMAT_LIST WHERE PH_ROWID = " + objElm.InnerText));
                                if (sTemp != "0")
                                {
                                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='PhoneFormatsValue']");
                                    objElm.InnerText = sTemp;
                                }
                            }

                            sql = "SELECT * FROM PHONE_FORMAT WHERE COUNTRY_ID=" + sRowId;
                            objRead = DbFactory.GetDbReader(this.connectString, sql);
                            dbr = DbFactory.GetDbWriter(this.connectString);
                            dbr.Tables.Add("PHONE_FORMAT");

                            if (objRead.Read())
                            {
                                dbr.Where.Add(string.Format("COUNTRY_ID={0}", sRowId));
                            }
                            else
                            {
                                dbr.Fields.Add("COUNTRY_ID", sRowId);
                            }

                            dbr.Fields.Add("PHONE_FORMATDESC", sTemp);
                            dbr.Execute();
                            dbr.Reset(true);
                            if (isDefaultCountry)
                            {
                                sql = "SELECT * FROM PHONE_FORMAT WHERE COUNTRY_ID=-1";
                                objRead = DbFactory.GetDbReader(this.connectString, sql);

                                dbr = DbFactory.GetDbWriter(this.connectString);
                                dbr.Tables.Add("PHONE_FORMAT");

                                if (objRead.Read())
                                {
                                    dbr.Where.Add("COUNTRY_ID=-1");
                                }
                                else
                                {
                                    dbr.Fields.Add("COUNTRY_ID", "-1");
                                }

                                dbr.Fields.Add("PHONE_FORMATDESC", sTemp);
                                dbr.Execute();
                                dbr.Reset(true);
                            }

                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SSNFormats']");
                            if (objElm != null)
                            {
                                splitValue = objElm.InnerText;
                                sValue = splitValue.Split(sDataSeparator, StringSplitOptions.None);
                            }

                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='isNumeric']");
                            isNumeric = Conversion.ConvertStrToInteger(objElm.InnerText);

                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='MaskLength']");
                            if (objElm != null)
                            {
                                maskLength = Conversion.ConvertStrToInteger(objElm.InnerText);
                            }

                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='MaskDirection']");
                            if (objElm != null && !string.IsNullOrEmpty(objElm.InnerText))
                            {
                                maskDirection = objElm.InnerText;
                            }

                            DbFactory.ExecuteNonQuery(this.connectString, string.Format("DELETE FROM SSN_FORMAT WHERE COUNTRY_ID='{0}'", sRowId));
                            dbr = DbFactory.GetDbWriter(this.connectString);
                            if (isDefaultCountry)
                            {
                                DbFactory.ExecuteNonQuery(this.connectString, "DELETE FROM SSN_FORMAT WHERE COUNTRY_ID=-1");
                                dbr = DbFactory.GetDbWriter(this.connectString);
                            }

                            foreach (string str in sValue)
                            {
                                dbr.Tables.Add("SSN_FORMAT");
                                if (!string.IsNullOrEmpty(str))
                                {
                                    dbr.Fields.Add("COUNTRY_ID", sRowId);
                                    dbr.Fields.Add("SSN_FORMATDESC", str);
                                    dbr.Fields.Add("SSN_ISNUMERIC", isNumeric);
                                    dbr.Fields.Add("MASK_LENGTH", maskLength);
                                    dbr.Fields.Add("MASK_DIRECTION", maskDirection);
                                    dbr.Execute();
                                    dbr.Reset(true);
                                }
                            }

                            dbr.Reset(true);

                            if (isDefaultCountry)
                            {
                                foreach (string str in sValue)
                                {
                                    dbr.Tables.Add("SSN_FORMAT");
                                    if (!string.IsNullOrEmpty(str))
                                    {
                                        dbr.Fields.Add("COUNTRY_ID", "-1");
                                        dbr.Fields.Add("SSN_FORMATDESC", str);
                                        dbr.Fields.Add("SSN_ISNUMERIC", isNumeric);
                                        dbr.Fields.Add("MASK_LENGTH", maskLength);
                                        dbr.Fields.Add("MASK_DIRECTION", maskDirection);
                                        dbr.Execute();
                                        dbr.Reset(true);
                                    }
                                }

                                dbr.Reset(true);
                            }

                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ZipCodeFormats']");
                            if (objElm != null)
                            {
                                sTemp = objElm.InnerText == "0" ? "0" : Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.connectString, "select ZIPCODE_FORMAT_DESC FROM ZIPCODE_FORMAT_LIST where ZIPCODE_ROWID = " + objElm.InnerText));

                                if (sTemp != "0")
                                {
                                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ZipCodeFormatsValue']");
                                    objElm.InnerText = sTemp;
                                }
                            }

                            sql = "SELECT * FROM ZIPCODE_FORMAT WHERE COUNTRY_ID=" + sRowId;
                            objRead = DbFactory.GetDbReader(this.connectString, sql);

                            dbr.Tables.Add("ZIPCODE_FORMAT");
                            if (objRead.Read())
                            {
                                dbr.Where.Add(string.Format("COUNTRY_ID={0}", sRowId));
                            }
                            else
                            {
                                dbr.Fields.Add("COUNTRY_ID", sRowId);
                            }

                            dbr.Fields.Add("ZIPCODE_FORMATDESC", sTemp);
                            dbr.Execute();
                            dbr.Reset(true);

                            if (isDefaultCountry)
                            {
                                sql = "SELECT * FROM ZIPCODE_FORMAT WHERE COUNTRY_ID=-1";
                                objRead = DbFactory.GetDbReader(this.connectString, sql);

                                dbr.Tables.Add("ZIPCODE_FORMAT");
                                if (objRead.Read())
                                {
                                    dbr.Where.Add("COUNTRY_ID=-1");
                                }
                                else
                                {
                                    dbr.Fields.Add("COUNTRY_ID", "-1");
                                }

                                dbr.Fields.Add("ZIPCODE_FORMATDESC", sTemp);
                                dbr.Execute();
                                dbr.Reset(true);
                            }

                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseGST']");
                            if (objElm != null)
                            {
                                useGST = Conversion.ConvertStrToBool(objElm.InnerText);
                            }

                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='AutoCalcDescAdj']");
                            if (objElm != null)
                            {
                                autocalcDescAdj = Conversion.ConvertStrToBool(objElm.InnerText);
                            }

                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='GSTNLength']");
                            if (objElm != null)
                            {
                                iGSTNLength = Conversion.ConvertStrToInteger(objElm.InnerText);
                            }

                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='GSTRate']");
                            if (objElm != null)
                            {
                                dblGSTRate = Conversion.ConvertStrToDouble(objElm.InnerText);
                            }

                            DbFactory.ExecuteNonQuery(this.connectString, string.Format("DELETE FROM GST_SETTING WHERE COUNTRY_ID='{0}'", sRowId));
                            dbr = DbFactory.GetDbWriter(this.connectString);
                            if (isDefaultCountry)
                            {
                                DbFactory.ExecuteNonQuery(this.connectString, "DELETE FROM GST_SETTING WHERE COUNTRY_ID='-1'");
                                dbr = DbFactory.GetDbWriter(this.connectString);
                            }

                            dbr.Tables.Add("GST_SETTING");
                            dbr.Fields.Add("COUNTRY_ID", sRowId);
                            dbr.Fields.Add("GST_RATE", dblGSTRate);
                            dbr.Fields.Add("GSTN_LENGTH",iGSTNLength);
                            if (useGST)
                            {
                                dbr.Fields.Add("USE_GST", -1);
                                if (autocalcDescAdj)
                                {
                                    dbr.Fields.Add("AUTO_DESC_ADJ", -1);
                                }
                                else
                                {
                                    dbr.Fields.Add("AUTO_DESC_ADJ", 0);
                                }
                            }
                            else
                            {
                                dbr.Fields.Add("USE_GST", 0);
                                dbr.Fields.Add("AUTO_DESC_ADJ", 0);
                            }

                            dbr.Execute();
                            dbr.Reset(true);
                            if (isDefaultCountry)
                            {
                                dbr.Tables.Add("GST_SETTING");
                                dbr.Fields.Add("COUNTRY_ID", "-1");
                                dbr.Fields.Add("GST_RATE", dblGSTRate);
                                dbr.Fields.Add("GSTN_LENGTH", iGSTNLength);
                                if (useGST)
                                {
                                    dbr.Fields.Add("USE_GST", -1);
                                    if (autocalcDescAdj)
                                    {
                                        dbr.Fields.Add("AUTO_DESC_ADJ", -1);
                                    }
                                    else
                                    {
                                        dbr.Fields.Add("AUTO_DESC_ADJ", 0);
                                    }
                                }
                                else
                                {
                                    dbr.Fields.Add("USE_GST", 0);
                                    dbr.Fields.Add("AUTO_DESC_ADJ", 0);
                                }

                                dbr.Execute();
                                dbr.Reset(true);
                            }
                        }
                    }
                }

                return p_objXmlDocument;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new Exception(Globalization.GetString("MultiLanguage.Save.Error", this.clientId, sLangId), p_objEx);
            }
            finally
            {
                objElm = null;
                if (dbr != null)
                {
                    dbr = null;
                }

                if (objRead != null)
                {
                    objRead = null;
                }
            }
        }
    }
}
