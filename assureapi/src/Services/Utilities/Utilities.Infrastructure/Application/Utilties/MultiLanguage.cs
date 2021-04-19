using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Models;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    /// ML Implementation
    /// </summary>
    public class MultiLanguage
    {
        #region Private Functions
        private string m_sUserName = string.Empty;

        /// <summary>
        /// Connection String
        /// </summary>
        private string m_sConnectString = string.Empty;

        /// <summary>
        /// Private variable for Client Id
        /// </summary>
        private int m_iClientId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;
        #endregion Private Functions
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sLoginName"></param>
        /// <param name="p_sConnectString"></param>
        public MultiLanguage(string p_sLoginName, string p_sConnectString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_sUserName = p_sLoginName;
            m_sConnectString = p_sConnectString;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_sConnectString"></param>
        public MultiLanguage(string p_sConnectString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_sConnectString = p_sConnectString;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }
        /// <summary>
        /// Get the languages that are supported
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <returns></returns>
        public XmlDocument GetLanguages(XmlDocument p_objXmlDocument)
        {
            XmlElement objElement = null;
            string sSQL = string.Empty;
            DbReader objRead = null;
            XmlElement objLstRow = null;
            XmlElement objRowTxt = null;
            XmlElement objRowHeader = null;
            string sPageID = string.Empty;
            string sLangId = string.Empty;
            try
            {
                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//PageId");
                if (objElement != null)
                    sPageID = objElement.InnerText;

                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//LangId");
                if (objElement != null)
                    sLangId = objElement.InnerText;

                sSQL = "SELECT * FROM SYS_LANGUAGES ORDER BY LANGUAGE_NAME";
                objRead = DbFactory.GetDbReader(connectionStrings.RMXSecurity, sSQL);
                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//MultiLanguageSetup/listhead");

                objRowHeader = p_objXmlDocument.CreateElement("RowId");
                objRowHeader.InnerText = "Row Id";
                objElement.AppendChild(objRowHeader);

                objRowHeader = p_objXmlDocument.CreateElement("LanguageName");
                objRowHeader.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrLangName", 0, sPageID, m_iClientId), sLangId, configKeys);
                objElement.AppendChild(objRowHeader);

                objRowHeader = p_objXmlDocument.CreateElement("Suppported");
                objRowHeader.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrSupported", 0, sPageID, m_iClientId), sLangId, configKeys);
                objElement.AppendChild(objRowHeader);

                objRowHeader = p_objXmlDocument.CreateElement("FormatDate");
                objRowHeader.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrDateFormat", 0, sPageID, m_iClientId), sLangId, configKeys);
                objElement.AppendChild(objRowHeader);

                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//MultiLanguageSetup");

                while (objRead.Read())
                {
                    objLstRow = p_objXmlDocument.CreateElement("listrow");

                    objRowTxt = p_objXmlDocument.CreateElement("RowId");
                    objRowTxt.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("LANG_ID"));
                    objLstRow.AppendChild(objRowTxt);

                    objRowTxt = p_objXmlDocument.CreateElement("LanguageName");
                    objRowTxt.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("LANGUAGE_NAME"));
                    objLstRow.AppendChild(objRowTxt);

                    objRowTxt = p_objXmlDocument.CreateElement("Suppported");
                    objRowTxt.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("SUPPORTED_FLAG"));
                    if (objRowTxt.InnerText == "-1")
                        objRowTxt.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("lblYes", 0, sPageID, m_iClientId), sLangId, configKeys);
                    else
                        objRowTxt.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("lblNo", 0, sPageID, m_iClientId), sLangId, configKeys);
                    objLstRow.AppendChild(objRowTxt);

                    objRowTxt = p_objXmlDocument.CreateElement("FormatDate");
                    objRowTxt.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("DATEFORMAT"));
                    objLstRow.AppendChild(objRowTxt);

                    objElement.AppendChild(objLstRow);
                }
                if (!objRead.IsClosed)
                {
                    objRead.Close();
                }
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new Exception(Globalization.GetString("MultiLanguage.GetLanguage.Error", m_iClientId, sLangId), p_objEx); 

            }
            finally
            {
                if (!objRead.IsClosed)
                {
                    objRead.Close();
                }
                objRead = null;
            }
        }
        /// <summary>
        /// GetLanguageFormats
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <returns></returns>
        public XmlDocument GetLanguageFormats(XmlDocument p_objXmlDocument)
        {
            XmlElement objElement = null;
            string sSQL = string.Empty;
            DbReader objRead = null;
            XmlElement objLstRow = null;
            XmlElement objRowTxt = null;
            XmlElement objRowTxt1 = null;

            XmlElement objRowTxt2 = null;
            XmlElement objRowHeader = null;
            string sCountryRowId = string.Empty;
            XmlElement objElem = null; 
            XmlElement objElemListRow = null;
            bool bUseGST = false;
            bool bAutoCalcDescAdj = false;
            double dblGSTRate = 0;
            int iGSTLenght = 0;
            int iDefaultCountry = 0;
            try
            {

                sSQL = "select CODE_ID,SHORT_CODE,CODE_DESC from CODES_TEXT where CODE_ID in (select CODE_ID from CODES where TABLE_ID=(select TABLE_ID from GLOSSARY where SYSTEM_TABLE_NAME='COUNTRY') and deleted_flag='0')";

                iDefaultCountry =Conversion.ConvertObjToInt( DbFactory.ExecuteScalar(m_sConnectString, " SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = 'DEFAULT_COUNTRY'"),m_iClientId);
                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead");
                objElem= (XmlElement)p_objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/RowId");
                if (objElem == null)
                {
                objRowHeader = p_objXmlDocument.CreateElement("RowId");
                objRowHeader.InnerText = "Row Id";
                objElement.AppendChild(objRowHeader);
                }

                    objElem = (XmlElement)p_objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/CountryName");
                    if (objElem == null)
                    {
                objRowHeader = p_objXmlDocument.CreateElement("CountryName");
                objRowHeader.InnerText = "Country Name";
                objElement.AppendChild(objRowHeader);
                         }

                objElem = (XmlElement)p_objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/ZipCodeFormat");
                if (objElem == null)
                {
                objRowHeader = p_objXmlDocument.CreateElement("ZipCodeFormat");
                objRowHeader.InnerText = "ZipCode Format";
                objElement.AppendChild(objRowHeader);
                }

                objElem = (XmlElement)p_objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/PhoneFormat");
                if (objElem == null)
                {
                objRowHeader = p_objXmlDocument.CreateElement("PhoneFormat");
                objRowHeader.InnerText = "Phone Format";
                objElement.AppendChild(objRowHeader);
                }
                objElem = (XmlElement)p_objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/SSNFormat");
                if (objElem == null)
                {
                objRowHeader = p_objXmlDocument.CreateElement("SSNFormat");
                objRowHeader.InnerText = "SSN Format";
                objElement.AppendChild(objRowHeader);
                }

                objElem = (XmlElement)p_objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/MaskDirection");
                if (objElem == null)
                {
                objRowHeader = p_objXmlDocument.CreateElement("MaskDirection");
                objRowHeader.InnerText = "Mask Direction";
                objElement.AppendChild(objRowHeader);
                }
                objElem = (XmlElement)p_objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/MaskLength");

                if (objElem == null)
                {
                objRowHeader = p_objXmlDocument.CreateElement("MaskLength");
                objRowHeader.InnerText = "Mask Length";
                objElement.AppendChild(objRowHeader);
                }       
                objElem = (XmlElement)p_objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/UseGST");

                if (objElem == null)
                {
                    objRowHeader = p_objXmlDocument.CreateElement("UseGST");
                    objRowHeader.InnerText = "Use GST";
                    objElement.AppendChild(objRowHeader);
                }

                objElem = (XmlElement)p_objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/GSTRate");

                if (objElem == null)
                {
                    objRowHeader = p_objXmlDocument.CreateElement("GSTRate");
                    objRowHeader.InnerText = "GST Rate";
                    objElement.AppendChild(objRowHeader);
                }

                objElem = (XmlElement)p_objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/AutoCalcDescAdj");

                if (objElem == null)
                {
                    objRowHeader = p_objXmlDocument.CreateElement("AutoCalcDescAdj");
                    objRowHeader.InnerText = "Auto Calculate Decreasing adjustment";
                    objElement.AppendChild(objRowHeader);
                }

                objElem = (XmlElement)p_objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/GSTNLength");

                if (objElem == null)
                {
                    objRowHeader = p_objXmlDocument.CreateElement("GSTNLength");
                    objRowHeader.InnerText = "GSTN Length";
                    objElement.AppendChild(objRowHeader);
                }

                objElem = (XmlElement)p_objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listhead/DefaultCountry");

                if (objElem == null)
                {
                    objRowHeader = p_objXmlDocument.CreateElement("DefaultCountry");
                    objRowHeader.InnerText = "Default Country";
                    objElement.AppendChild(objRowHeader);
                }

                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//RegionalLanguageSetup");
                objElemListRow = (XmlElement)p_objXmlDocument.SelectSingleNode("//RegionalLanguageSetup/listrow");

                if (objElemListRow == null)
                {
                    using (objRead = DbFactory.GetDbReader(m_sConnectString, sSQL))
                    {
                        while (objRead.Read())
                        {
                            sCountryRowId = Conversion.ConvertObjToStr(objRead.GetValue("CODE_ID"));
                            objLstRow = p_objXmlDocument.CreateElement("listrow");

                        objRowTxt = p_objXmlDocument.CreateElement("RowId");
                        objRowTxt.InnerText = sCountryRowId;
                        objLstRow.AppendChild(objRowTxt);

                        objRowTxt = p_objXmlDocument.CreateElement("CountryName");
                        objRowTxt.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("SHORT_CODE")) + " " + Conversion.ConvertObjToStr(objRead.GetValue("CODE_DESC"));
                        objLstRow.AppendChild(objRowTxt);

                        objRowTxt = p_objXmlDocument.CreateElement("ZipCodeFormat");
                        objRowTxt.InnerText = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(m_sConnectString, "SELECT ZIPCODE_FORMATDESC FROM ZIPCODE_FORMAT WHERE COUNTRY_ID=" + sCountryRowId));
                        if (objRowTxt.InnerText == "0") 
                        {
                            objRowTxt.InnerText = " ";
                        }
                        objLstRow.AppendChild(objRowTxt);

                        objRowTxt = p_objXmlDocument.CreateElement("PhoneFormat");
                        objRowTxt.InnerText = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(m_sConnectString, "SELECT PHONE_FORMATDESC FROM PHONE_FORMAT WHERE COUNTRY_ID=" + sCountryRowId));
                        if (objRowTxt.InnerText == "0") 
                        {
                            objRowTxt.InnerText = " ";
                        }
                        objLstRow.AppendChild(objRowTxt);
                        objRowTxt = p_objXmlDocument.CreateElement("SSNFormat");
                        objRowTxt1 = p_objXmlDocument.CreateElement("MaskDirection");
                        objRowTxt2 = p_objXmlDocument.CreateElement("MaskLength");
                        string sSql = string.Format("SELECT SSN_FORMATDESC, MASK_LENGTH, MASK_DIRECTION FROM SSN_FORMAT WHERE COUNTRY_ID='{0}'", sCountryRowId);
                        string sSSNDesc = string.Empty;
                        string sMaskDirection = "";
                        int iMaskLength = 0;
                        using (DbReader dbr = DbFactory.ExecuteReader(m_sConnectString, sSql))
                        {
                            while (dbr.Read())
                            {
                                if (sSSNDesc == string.Empty)
                                    sSSNDesc = dbr.GetString("SSN_FORMATDESC");
                                else
                                    sSSNDesc = sSSNDesc + " , " + dbr.GetString("SSN_FORMATDESC");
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
                            iMaskLength = 5;
                        objRowTxt2.InnerText = iMaskLength.ToString();
                        objLstRow.AppendChild(objRowTxt1);
                        objLstRow.AppendChild(objRowTxt2);

                         bUseGST = false;
                         bAutoCalcDescAdj = false;
                        iGSTLenght = 0;
                        dblGSTRate = 0;

                        using (DbReader objGSTRdr = DbFactory.GetDbReader(m_sConnectString, "SELECT * FROM GST_SETTING WHERE COUNTRY_ID=" + sCountryRowId))
                        {
                            if(objGSTRdr.Read())
                            {
                                bAutoCalcDescAdj = Conversion.ConvertObjToBool(objGSTRdr.GetValue("AUTO_DESC_ADJ"), m_iClientId);
                                bUseGST = Conversion.ConvertObjToBool(objGSTRdr.GetValue("USE_GST"), m_iClientId);
                                dblGSTRate = Conversion.ConvertObjToDouble(objGSTRdr.GetValue("GST_RATE"), m_iClientId);
                                iGSTLenght = Conversion.ConvertObjToInt(objGSTRdr.GetValue("GSTN_LENGTH"), m_iClientId);
                            }
                        }

                        objRowTxt = p_objXmlDocument.CreateElement("UseGST");
                        objRowTxt.InnerText = bUseGST.ToString();
                        objLstRow.AppendChild(objRowTxt);


                        objRowTxt = p_objXmlDocument.CreateElement("AutoCalcDescAdj");
                        objRowTxt.InnerText = bAutoCalcDescAdj.ToString();
                        objLstRow.AppendChild(objRowTxt);

                        objRowTxt = p_objXmlDocument.CreateElement("GSTNLength");
                        objRowTxt.InnerText = iGSTLenght.ToString();
                        objLstRow.AppendChild(objRowTxt);

                        objRowTxt = p_objXmlDocument.CreateElement("GSTRate");
                        objRowTxt.InnerText = dblGSTRate.ToString()+"%";
                        objLstRow.AppendChild(objRowTxt);

                        if(iDefaultCountry==Conversion.ConvertStrToInteger( sCountryRowId))
                        {
                            objRowTxt = p_objXmlDocument.CreateElement("DefaultCountry");
                            objRowTxt.InnerText = "True";
                            objLstRow.AppendChild(objRowTxt);
                        }
                        else
                        {
                            objRowTxt = p_objXmlDocument.CreateElement("DefaultCountry");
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
            return p_objXmlDocument;
        }
        /// <summary>
        /// GetFormatLists
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <returns></returns>
        public XmlDocument GetFormatLists(XmlDocument p_objXmlDocument)
        {
            string sSQL = string.Empty;
            DbReader objRdr = null;
            XmlElement objElm = null;
            XmlElement objNewElm = null;
            XmlElement objElement = null;
            XmlElement objMaskLength = null;
            XmlElement objElmMaskDirection = null;
            int isSSNNumeric;
            string sCountryId = string.Empty;
            string sValue = string.Empty;
            string sMaskDirection = "";
            double dblGSTRate = 0;
            bool bUseGST = false;
            bool bAutoCalcDescAdj = false;
            int iMaskLength = 0;
            int iGSTNLength = 0;
            XmlElement objGST = null;
            XmlElement xmlElement = null;
            objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
            if (objElement != null)
            {
                if (objElement.InnerText != null)
                {
                    if (objElement.InnerText.Trim() != "")
                    {
                        sCountryId = objElement.InnerText;
                        sSQL = "select CODE_ID,SHORT_CODE,CODE_DESC from CODES_TEXT where CODE_ID=" + sCountryId;
                        using (objRdr = DbFactory.GetDbReader(m_sConnectString, sSQL))
                        {
                            while (objRdr.Read())
                            {
                                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Country']");                               
                                objElement.InnerText = Conversion.ConvertObjToStr(objRdr.GetValue("SHORT_CODE")) + " " + Conversion.ConvertObjToStr(objRdr.GetValue("CODE_DESC"));                             
                                objElement.SetAttribute("shortcode", Convert.ToString(objRdr.GetValue("SHORT_CODE")));
                            }
                        }
                        sSQL = "SELECT ZIPCODE_FORMAT_DESC FROM ZIPCODE_FORMAT_LIST";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ZipCodeFormats']");
                        objElm.InnerText = string.Empty;
                        if (objElm != null)
                        {
                            objNewElm = p_objXmlDocument.CreateElement("option");
                            objElm.AppendChild(objNewElm);
                            objNewElm = null;
                            objRdr = DbFactory.GetDbReader(m_sConnectString, sSQL);
                            while (objRdr.Read())
                            {
                                objNewElm = p_objXmlDocument.CreateElement("option");
                                objNewElm.SetAttribute("value", objRdr.GetString(0));
                                objNewElm.InnerText = objRdr.GetString(0);
                                objElm.AppendChild(objNewElm);
                                objNewElm = null;
                            }
                        }
                        objElm.Attributes["value"].Value =Convert.ToString(DbFactory.ExecuteScalar(m_sConnectString, "SELECT ZIPCODE_FORMATDESC FROM ZIPCODE_FORMAT WHERE COUNTRY_ID=" + sCountryId));
                        sSQL = "SELECT PHONE_FORMAT_DESC FROM PHONE_FORMAT_LIST";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='PhoneFormats']");
                        objElm.InnerText = string.Empty;
                        if (objElm != null)
                        {
                            objNewElm = p_objXmlDocument.CreateElement("option");
                            objElm.AppendChild(objNewElm);
                            objNewElm = null;
                            objRdr = DbFactory.GetDbReader(m_sConnectString, sSQL);
                            while (objRdr.Read())
                            {
                                objNewElm = p_objXmlDocument.CreateElement("option");
                                objNewElm.SetAttribute("value", objRdr.GetString(0));
                                objNewElm.InnerText = objRdr.GetString(0);
                                objElm.AppendChild(objNewElm);
                                objNewElm = null;
                            }
                        }
                        objElm.Attributes["value"].Value = Convert.ToString(DbFactory.ExecuteScalar(m_sConnectString, "SELECT PHONE_FORMATDESC FROM PHONE_FORMAT WHERE COUNTRY_ID=" + sCountryId));
                        sSQL = "SELECT SSN_FORMAT_DESC  FROM SSN_FORMAT_LIST";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SSNFormats']");
                        objElm.InnerText = string.Empty;
                        if (objElm != null)
                        {
                            objNewElm = p_objXmlDocument.CreateElement("option");
                            objElm.AppendChild(objNewElm);
                            objNewElm = null;
                            objRdr = DbFactory.GetDbReader(m_sConnectString, sSQL);
                            while (objRdr.Read())
                            {
                                objNewElm = p_objXmlDocument.CreateElement("option");
                                objNewElm.SetAttribute("value", objRdr.GetString(0));
                                objNewElm.InnerText = objRdr.GetString(0);
                                objElm.AppendChild(objNewElm);
                                objNewElm = null;
                            }
                        }
                        objRdr = null;
                        objRdr = DbFactory.ExecuteReader(m_sConnectString, "SELECT SSN_FORMATDESC,SSN_ISNUMERIC, MASK_LENGTH, MASK_DIRECTION FROM SSN_FORMAT WHERE COUNTRY_ID=" + sCountryId);
                        while (objRdr.Read())
                        {
                            if (string.IsNullOrEmpty(sValue))
                            {
                                sValue = objRdr.GetString("SSN_FORMATDESC");
                            }
                            else
                            {
                                sValue = sValue + "," + objRdr.GetString("SSN_FORMATDESC");
                            }
                            isSSNNumeric = Convert.ToInt16(objRdr.GetValue("SSN_ISNUMERIC"));
                            if (isSSNNumeric == 0)
                            {
                                objElm.Attributes["isnumeric"].Value = "false";
                            }
                            else
                                objElm.Attributes["isnumeric"].Value = "true";
                            iMaskLength = objRdr.GetInt16("MASK_LENGTH");
                            sMaskDirection = objRdr.GetString("MASK_DIRECTION");
                        }
                        objElm.Attributes["value"].Value = sValue;
                        objMaskLength = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='MaskLength']");
                        objMaskLength.InnerText = "";
                        if (iMaskLength == 0)
                            iMaskLength = 5;
                        objMaskLength.SetAttribute("value", iMaskLength.ToString());

                        objElmMaskDirection = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='MaskDirection']");
                        objElmMaskDirection.InnerText = "";
                        if (string.IsNullOrEmpty(sMaskDirection))
                            sMaskDirection = "L";
                        objElmMaskDirection.SetAttribute("value", sMaskDirection);

                        objRdr = DbFactory.ExecuteReader(m_sConnectString, "SELECT * FROM GST_SETTING WHERE COUNTRY_ID=" + sCountryId);
                        while (objRdr.Read())
                        {
                            bAutoCalcDescAdj = Conversion.ConvertObjToBool(objRdr.GetValue("AUTO_DESC_ADJ"), m_iClientId);
                            bUseGST = Conversion.ConvertObjToBool(objRdr.GetValue("USE_GST"), m_iClientId);

                            dblGSTRate = Conversion.ConvertObjToDouble(objRdr.GetValue("GST_RATE"), m_iClientId);

                            iGSTNLength = Conversion.ConvertObjToInt(objRdr.GetValue("GSTN_LENGTH"), m_iClientId);
                        }
                        objGST = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='AutoCalcDescAdj']");
                        if (objGST != null)
                        {
                            objGST.InnerText = bAutoCalcDescAdj.ToString();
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
                            objGST.InnerText = bUseGST.ToString();
                        }

                        xmlElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DefaultCountry']");
                        if (xmlElement != null)
                        {
                            if (Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnectString, " SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = 'DEFAULT_COUNTRY'"), m_iClientId) == Conversion.ConvertStrToInteger(sCountryId))
                                xmlElement.InnerText = "True";
                            else
                            xmlElement.InnerText = "False";
                        }
                    }
                }
            }
            return p_objXmlDocument;
        }
        /// <summary>
        /// Get Multi langage selected
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <returns></returns>
        public XmlDocument GetSelectedMultiLanguageInfo(XmlDocument p_objXmlDocument)
        {
            XmlElement objElement = null;
            string sSQL = string.Empty;
            DbReader objRead = null;
            XmlElement objElm = null; 
            XmlElement objNewElm = null; 
            string sLangId = string.Empty;
            string DateFormat = string.Empty; 
            string sPageID = string.Empty;



            try
            {
                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//PageId");
                if (objElement != null)
                    sPageID = objElement.InnerText;

                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//LangId");
                if (objElement != null)
                    sLangId = objElement.InnerText;

                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                if (objElement != null)
                {
                    if (objElement.InnerText != null)
                    {
                        if (objElement.InnerText.Trim() != "")
                        {
                            sLangId = objElement.InnerText;

                            sSQL = "SELECT LANGUAGE_NAME,SUPPORTED_FLAG,DATEFORMAT FROM SYS_LANGUAGES WHERE LANG_ID=" + objElement.InnerText;

                            using (objRead = DbFactory.GetDbReader(connectionStrings.RMXSecurity, sSQL))
                            {
                                while (objRead.Read())
                                {
                                    objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='LanguageName']");
                                    objElement.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("LANGUAGE_NAME"));


                                    objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Supported']");
                                    objElement.Attributes["value"].Value = Conversion.ConvertObjToStr(objRead.GetValue("SUPPORTED_FLAG"));
                                    objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='FormatDate']");
                                   
                                    DateFormat = Conversion.ConvertObjToStr(objRead.GetValue("DATEFORMAT")); 
                                    
                                }
                            }
                            
                            sSQL = "SELECT DATE_FORMAT_DESC FROM DATE_FORMAT_LIST";
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='FormatDate']");
                            objElm.InnerText = string.Empty;
                            if (objElm != null)
                            {
                                objNewElm = p_objXmlDocument.CreateElement("option");
                                objElm.AppendChild(objNewElm);
                                objNewElm = null;
                                objRead = DbFactory.GetDbReader(connectionStrings.RMXSecurity, sSQL);
                                while (objRead.Read())
                                {
                                    objNewElm = p_objXmlDocument.CreateElement("option");
                                    objNewElm.SetAttribute("value", objRead.GetString(0));
                                    objNewElm.InnerText = objRead.GetString(0);
                                    objElm.AppendChild(objNewElm);
                                    objNewElm = null;
                                }
                            }
                            objElm.Attributes["value"].Value = DateFormat;
                            
                        }
                    }
                }
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new Exception(Globalization.GetString("MultiLanguage.GetSelectedMultiLanguageInfo.Error", m_iClientId, sLangId), p_objEx); 

            }
            finally
            {
                if (objRead != null)
                {
                    objRead = null;
                }
            }
        }
        /// <summary>
        /// Update the Language
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <returns></returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument)
        {
            int isNumeric;
            string sRowId = string.Empty;
            string sSuppFlag = string.Empty;
            string sDateFormat = string.Empty; 
            string[] sDataSeparator = { "|^|" };
            string sSQL = string.Empty;
            XmlElement objElm = null;
            DbWriter dbr = null;
            DbReader objRead = null;
            string splitValue = string.Empty;
            string[] sValue = { };
            string sTemp = string.Empty;
            string sLangId = string.Empty;
            string sPageID = string.Empty;
            int iMaskLength = 0;
            string sMaskDirection = "";
            bool bUseGST = false;
            bool bAutocalcDescAdj = false;
            double dblGSTRate = 0;
            int iGSTNLength = 0;
            bool bIsDefaultCountry = false;
            DbWriter objWriter = null;
            try
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//form");
                if (objElm != null)
                {
                    if (objElm.Attributes["name"].Value != "RegionalLanguageSetup")
                    {
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                        if (objElm != null)
                            sRowId = objElm.InnerText;

                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Supported']");
                        if (objElm != null)
                            sSuppFlag = objElm.GetAttribute("value");

                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='FormatDate']");
                        if (objElm != null) 
                        {
                            sDateFormat = objElm.GetAttribute("value");
                        }

                        if (!string.IsNullOrEmpty(sRowId))
                        {
                            dbr = DbFactory.GetDbWriter(connectionStrings.RMXSecurity);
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
                            sPageID = objElm.InnerText;
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//LangId");
                        if (objElm != null)
                            sLangId = objElm.InnerText;
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                        if (objElm != null)
                            sRowId = objElm.InnerText;
                        if (!string.IsNullOrEmpty(sRowId))
                        {

                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DefaultCountry']");
                            if (objElm != null)
                            {
                                if (Conversion.ConvertStrToBool(objElm.InnerText))
                                {
                                    objWriter = DbFactory.GetDbWriter(m_sConnectString);
                                    objWriter.Tables.Add("PARMS_NAME_VALUE");
                                    objWriter.Fields.Add("STR_PARM_VALUE", sRowId);
                                    objWriter.Where.Add(" PARM_NAME='DEFAULT_COUNTRY'");
                                    objWriter.Execute();
                                    objWriter = null;

                                    bIsDefaultCountry = true;
                                }
                                else
                                {
                                    if (Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnectString, " SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = 'DEFAULT_COUNTRY'"), m_iClientId) == Conversion.ConvertStrToInteger(sRowId))
                                    {
                                        throw new RMAppException(Globalization.GetString("MultiLanguage.Save.Defaultcountry", m_iClientId, sLangId));
                                    }
                                }
                            }

                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='PhoneFormats']");
                            if (objElm != null)
                            {
                                sTemp = objElm.GetAttribute("value");
                            }
                            sSQL = "SELECT * FROM PHONE_FORMAT WHERE COUNTRY_ID=" + sRowId;
                            objRead = DbFactory.GetDbReader(m_sConnectString, sSQL);

                            dbr = DbFactory.GetDbWriter(m_sConnectString);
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
                            if(bIsDefaultCountry)
                            {
                                sSQL = "SELECT * FROM PHONE_FORMAT WHERE COUNTRY_ID=-1";
                                objRead = DbFactory.GetDbReader(m_sConnectString, sSQL);

                                dbr = DbFactory.GetDbWriter(m_sConnectString);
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
                                splitValue = objElm.GetAttribute("value");
                                sValue = splitValue.Split(sDataSeparator, StringSplitOptions.None);
                            }
                            string isNum = objElm.GetAttribute("isnumeric");
                            if (isNum == "False")
                                isNumeric = 0;
                            else
                                isNumeric = -1;
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='MaskLength']");
                            if (objElm != null)
                            {
                                iMaskLength = Conversion.ConvertStrToInteger(objElm.GetAttribute("value"));
                            }
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='MaskDirection']");
                            if (objElm != null)
                            {
                                sMaskDirection = objElm.GetAttribute("value");
                            }
                            DbFactory.ExecuteNonQuery(m_sConnectString, String.Format("DELETE FROM SSN_FORMAT WHERE COUNTRY_ID='{0}'", sRowId));
                            dbr = DbFactory.GetDbWriter(m_sConnectString);

                            if (bIsDefaultCountry)
                            {
                                DbFactory.ExecuteNonQuery(m_sConnectString, String.Format("DELETE FROM SSN_FORMAT WHERE COUNTRY_ID=-1"));
                                dbr = DbFactory.GetDbWriter(m_sConnectString);
                            }

                            foreach (string str in sValue)
                            {
                                dbr.Tables.Add("SSN_FORMAT");
                                if (!string.IsNullOrEmpty(str))
                                {
                                    dbr.Fields.Add("COUNTRY_ID", sRowId);
                                    dbr.Fields.Add("SSN_FORMATDESC", str);
                                    dbr.Fields.Add("SSN_ISNUMERIC", isNumeric);
                                    dbr.Fields.Add("MASK_LENGTH", iMaskLength);
                                    dbr.Fields.Add("MASK_DIRECTION", sMaskDirection);
                                    dbr.Execute();
                                    dbr.Reset(true);
                                }
                            }
                            dbr.Reset(true);

                            if(bIsDefaultCountry)
                            {
                                foreach (string str in sValue)
                                {
                                    dbr.Tables.Add("SSN_FORMAT");
                                    if (!string.IsNullOrEmpty(str))
                                    {
                                        dbr.Fields.Add("COUNTRY_ID", "-1");
                                        dbr.Fields.Add("SSN_FORMATDESC", str);
                                        dbr.Fields.Add("SSN_ISNUMERIC", isNumeric);
                                        dbr.Fields.Add("MASK_LENGTH", iMaskLength);
                                        dbr.Fields.Add("MASK_DIRECTION", sMaskDirection);
                                        dbr.Execute();
                                        dbr.Reset(true);
                                    }
                                }
                                dbr.Reset(true);
                            }
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ZipCodeFormats']");
                            if (objElm != null)
                            {
                                sTemp = objElm.GetAttribute("value");
                            }
                            sSQL = "SELECT * FROM ZIPCODE_FORMAT WHERE COUNTRY_ID=" + sRowId;
                            objRead = DbFactory.GetDbReader(m_sConnectString, sSQL);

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

                            if(bIsDefaultCountry)
                            {
                                sSQL = "SELECT * FROM ZIPCODE_FORMAT WHERE COUNTRY_ID=-1";
                                objRead = DbFactory.GetDbReader(m_sConnectString, sSQL);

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
                                bUseGST = Conversion.ConvertStrToBool(objElm.InnerText);
                            }


                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='AutoCalcDescAdj']");
                            if (objElm != null)
                            {
                                bAutocalcDescAdj = Conversion.ConvertStrToBool(objElm.InnerText);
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
                            DbFactory.ExecuteNonQuery(m_sConnectString, String.Format("DELETE FROM GST_SETTING WHERE COUNTRY_ID='{0}'", sRowId));
                            dbr = DbFactory.GetDbWriter(m_sConnectString);


                            if(bIsDefaultCountry)
                            {
                                DbFactory.ExecuteNonQuery(m_sConnectString, "DELETE FROM GST_SETTING WHERE COUNTRY_ID='-1'");
                                dbr = DbFactory.GetDbWriter(m_sConnectString);

                            }
                            dbr.Tables.Add("GST_SETTING");
                            dbr.Fields.Add("COUNTRY_ID", sRowId);
                            dbr.Fields.Add("GST_RATE", dblGSTRate);
                            dbr.Fields.Add("GSTN_LENGTH",iGSTNLength);
                            if (bUseGST)
                            {
                                dbr.Fields.Add("USE_GST", -1);
                                if (bAutocalcDescAdj)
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

                            if(bIsDefaultCountry)
                            {
                                dbr.Tables.Add("GST_SETTING");
                                dbr.Fields.Add("COUNTRY_ID", "-1");
                                dbr.Fields.Add("GST_RATE", dblGSTRate);
                                dbr.Fields.Add("GSTN_LENGTH", iGSTNLength);
                                if (bUseGST)
                                {
                                    dbr.Fields.Add("USE_GST", -1);
                                    if (bAutocalcDescAdj)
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
                throw new Exception(Globalization.GetString("MultiLanguage.Save.Error", m_iClientId, sLangId), p_objEx); 


            }
            finally
            {
                objElm = null;
                if (dbr != null)
                    dbr = null;
                if (objRead != null)
                {
                    objRead = null;
                }
            }
        }

    }
}
