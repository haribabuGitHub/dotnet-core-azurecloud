namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System.Collections.Generic;
    using System.Text;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.Security.Encryption;

    /// <summary>
    /// TaskManager class.
    /// </summary>
    public partial class TaskManager
    {
        /// <summary>
        /// Edits down size utility.
        /// </summary>
        /// <param name="xmlDoc">The XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="tempXmlDoc">The temporary XML document.</param>
        /// <returns></returns>
        private XmlElement EditDownSizeUtility(XmlDocument xmlDoc, XmlElement objTmpElement, XmlDocument tempXmlDoc)
        {
            XmlElement objXmlElement;
            objXmlElement = xmlDoc.CreateElement("DownsizeFileLocation");
            objXmlElement.InnerText = tempXmlDoc.SelectNodes("//arg")[4].InnerText.Replace(@"\\", @"\").Trim()[3..];
            objTmpElement.AppendChild(objXmlElement);
            objXmlElement = xmlDoc.CreateElement("SingleFileName");
            objXmlElement.InnerText = tempXmlDoc.SelectNodes("//arg")[5].InnerText.Trim()[3..];
            objTmpElement.AppendChild(objXmlElement);
            return objXmlElement;
        }

        /// <summary>
        /// Edits the automatic check batch.
        /// </summary>
        /// <param name="xmlDoc">The XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="objTmp">The object temporary.</param>
        /// <param name="tempXmlDoc">The temporary XML document.</param>
        /// <returns></returns>
        private void EditAutoCheckBatch(XmlDocument xmlDoc, XmlElement objTmpElement, ref XmlElement objTmp, XmlDocument tempXmlDoc)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            XmlElement tempXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//arg[@type='IncludeCombinedPyasFlag']");
            objTmp = SetTempXmlElement(xmlDoc, objTmpElement, objTmp, tempXmlElement, "IncludeCombinedPyasFlag");
            tempXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//arg[@type='UseAdjusterLimitFlag']");
            objTmp = SetTempXmlElement(xmlDoc, objTmpElement, objTmp, tempXmlElement, "UseAdjusterLimitFlag");

            tempXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//arg[@type='IncludeDistributiontypes']");
            if (tempXmlElement != null && tempXmlElement.InnerXml != string.Empty)
            {
                objTmp = xmlDoc.CreateElement("IncludeDistributiontypes");
                StringBuilder sbSql = new StringBuilder();
                string codeValue = string.Empty;
                string codeIds = tempXmlElement.InnerXml.Replace("\"", string.Empty);
                codeIds = codeIds.Trim().Replace(" ", ",");
                if (!string.IsNullOrWhiteSpace(codeIds))
                {
                    XmlElement objElemParent = xmlDoc.CreateElement("IncludeDistributiontype");
                    objTmp.AppendChild(objElemParent);
                    sbSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
                    sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
                    sbSql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033 ");
                    sbSql.Append(" AND CODES.CODE_ID IN (" + this.SetQueryParams(dictParams, codeIds) + ")");

                    using DbReader dbReader = DbFactory.ExecuteReader(this.dataBaseConnstring, sbSql.ToString(), dictParams);
                    while (dbReader.Read())
                    {
                        XmlElement objElemTemp = xmlDoc.CreateElement("Distributiontype");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(dbReader.GetValue("CODE_ID")));
                        objElemTemp.SetAttribute("label", dbReader.GetString("SHORT_CODE") + " " + dbReader.GetString("CODE_DESC"));
                        objElemParent.AppendChild(objElemTemp);
                        codeValue = $"{codeValue} {Conversion.ConvertObjToStr(dbReader.GetValue("CODE_ID"))}";
                    }
                }

                codeValue = codeValue.TrimStart(' ');
                objTmp.SetAttribute("codeid", codeValue);
                objTmpElement.AppendChild(objTmp);
            }

            tempXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//arg[@type='IncludeAccounts']");
            if (tempXmlElement != null && tempXmlElement.InnerXml != string.Empty)
            {
                objTmp = xmlDoc.CreateElement("IncludeAccounts");
                StringBuilder sbSql = new StringBuilder();
                string codeIds = tempXmlElement.InnerXml.Replace("|^|", " ");
                codeIds = codeIds.Trim().Replace(" ", ",");
                if (!string.IsNullOrWhiteSpace(codeIds))
                {
                    dictParams.Clear();
                    sbSql.Append(" SELECT ACCOUNT_ID,ACCOUNT_NAME FROM ACCOUNT WHERE ACCOUNT_ID IN (" + this.SetQueryParams(dictParams, codeIds) + ")");
                    using DbReader dbReader = DbFactory.ExecuteReader(this.dataBaseConnstring, sbSql.ToString(), dictParams);
                    while (dbReader.Read())
                    {
                        XmlElement objElemTemp = xmlDoc.CreateElement("option");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(dbReader.GetValue("ACCOUNT_ID")));
                        objElemTemp.SetAttribute("label", dbReader.GetString("ACCOUNT_NAME"));
                        objTmp.AppendChild(objElemTemp);
                    }
                }

                objTmpElement.AppendChild(objTmp);
            }
        }

        private static XmlElement SetTempXmlElement(XmlDocument xmlDoc, XmlElement objTmpElement, XmlElement objTmp, XmlElement tempXmlElement, string nodeName)
        {
            if (tempXmlElement != null && tempXmlElement.InnerXml != string.Empty)
            {
                objTmp = xmlDoc.CreateElement(nodeName);
                objTmp.InnerXml = tempXmlElement.InnerXml;
                objTmpElement.AppendChild(objTmp);
            }

            return objTmp;
        }

        private string SetQueryParams(Dictionary<string, object> dictParams, string codeIds)
        {
            string strAppend = string.Empty;
            int index = 1;
            string[] arrayNames = codeIds.Split(',');
            foreach (string item in arrayNames)
            {
                string paramName = "parameter" + index;
                dictParams.Add(paramName, item);
                strAppend = $"{strAppend}~{paramName}~,";
                index += 1;
            }

            strAppend = strAppend.ToString().Remove(strAppend.LastIndexOf(","), 1);
            return strAppend;
        }

        /// <summary>
        /// Edits up size utility.
        /// </summary>
        /// <param name="xmlDoc">The XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="tempXmlDoc">The temporary XML document.</param>
        /// <returns></returns>
        private XmlElement EditUpSizeUtility(XmlDocument xmlDoc, XmlElement objTmpElement, XmlDocument tempXmlDoc)
        {
            XmlElement objXmlElement;
            objXmlElement = xmlDoc.CreateElement("DriversOption");
            objXmlElement.InnerText = tempXmlDoc.SelectNodes("//arg")[4].InnerText.Trim()[3..].Replace("\"", string.Empty);
            objTmpElement.AppendChild(objXmlElement);
            objXmlElement = xmlDoc.CreateElement("TNSService");
            objXmlElement.InnerText = tempXmlDoc.SelectNodes("//arg")[5].InnerText.Trim()[3..];
            objTmpElement.AppendChild(objXmlElement);
            objXmlElement = xmlDoc.CreateElement("Server");
            objXmlElement.InnerText = tempXmlDoc.SelectNodes("//arg")[6].InnerText.Trim()[3..];
            objTmpElement.AppendChild(objXmlElement);
            objXmlElement = xmlDoc.CreateElement("Database");
            objXmlElement.InnerText = tempXmlDoc.SelectNodes("//arg")[7].InnerText.Trim()[3..];
            objTmpElement.AppendChild(objXmlElement);
            objXmlElement = xmlDoc.CreateElement("UserName");
            objXmlElement.InnerText = tempXmlDoc.SelectNodes("//arg")[8].InnerText.Trim()[3..];
            objTmpElement.AppendChild(objXmlElement);
            objXmlElement = xmlDoc.CreateElement("Password");
            objXmlElement.InnerText = RMCryptography.EncryptString(tempXmlDoc.SelectNodes("//arg")[9].InnerText.Trim()[3..]);
            objTmpElement.AppendChild(objXmlElement);
            return objXmlElement;
        }

        /// <summary>
        /// Updates the import package.
        /// </summary>
        /// <param name="xmlDoc">The object XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="tempXmlDoc">The object temporary XML document.</param>
        /// <returns></returns>
        private void UpdateImportPackage(XmlDocument xmlDoc, XmlElement objTmpElement, XmlDocument tempXmlDoc)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            XmlElement tempXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//arg[@type='FuncType']");
            if (tempXmlElement != null && tempXmlElement.InnerXml != string.Empty)
            {
                StringBuilder sbSql = new StringBuilder();
                XmlElement objElemParent = null;
                string funcTypeName = "importpackageFuncType";
                string codeIds = tempXmlElement.InnerXml.Replace("\"", string.Empty);
                codeIds = codeIds.Trim().Replace(" ", ",");
                XmlElement objElemTemp;
                if (!string.IsNullOrWhiteSpace(codeIds))
                {
                    objElemParent = xmlDoc.CreateElement("ImportPackage");
                    dictParams.Add("codeIds", codeIds);
                    sbSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
                    sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
                    sbSql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033 ");
                    sbSql.Append(" AND CODES.CODE_ID IN (~codeIds~)");

                    using DbReader reader = DbFactory.ExecuteReader(this.dataBaseConnstring, sbSql.ToString(), dictParams);
                    if (reader.Read())
                    {
                        objElemTemp = xmlDoc.CreateElement("FuncType");
                        objElemTemp.SetAttribute("codeid", Conversion.ConvertObjToStr(reader.GetValue("CODE_ID")));
                        objElemTemp.SetAttribute("name", funcTypeName);
                        objElemTemp.InnerText = reader.GetString("SHORT_CODE") + " " + reader.GetString("CODE_DESC");
                        objElemParent.AppendChild(objElemTemp);
                    }
                }

                objElemTemp = xmlDoc.CreateElement("FileName");
                objElemTemp.InnerText = tempXmlDoc.SelectSingleNode("//arg[@type='FileName']").InnerText.Trim();
                if (objElemParent != null)
                {
                    objElemParent.AppendChild(objElemTemp);
                    objTmpElement.AppendChild(objElemParent);
                }
            }
        }

        /// <summary>
        /// Edits the FDF to PDF converter.
        /// </summary>
        /// <param name="xmlDoc">The XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="tempXmlDoc">The temporary XML document.</param>
        /// <returns></returns>
        private XmlElement EditFDFToPDFConverter(XmlDocument xmlDoc, XmlElement objTmpElement, XmlDocument tempXmlDoc)
        {
            XmlElement objXmlElement;
            objXmlElement = xmlDoc.CreateElement("NumberofRecords");
            objXmlElement.InnerText = tempXmlDoc.SelectNodes("//arg")[4].InnerText;
            objTmpElement.AppendChild(objXmlElement);
            objXmlElement = xmlDoc.CreateElement("Duration");
            objXmlElement.InnerText = tempXmlDoc.SelectNodes("//arg")[5].InnerText;
            objTmpElement.AppendChild(objXmlElement);
            objXmlElement = xmlDoc.CreateElement("DurationorRecords");
            objXmlElement.InnerText = tempXmlDoc.SelectNodes("//arg")[6].InnerText;
            objTmpElement.AppendChild(objXmlElement);
            return objXmlElement;
        }
    }
}