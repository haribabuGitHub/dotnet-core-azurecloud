
using System;
using System.Data;
using System.Xml;
using Claims.Common;
using Claims.Db;
using Claims.Security;
using Claims.ExceptionTypes;
using Microsoft.Extensions.Configuration;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    /// Summary description for ActivityLogAdaptor.
    /// </summary>
    public class ActivityLog
    {
        private readonly string m_sConnectionString;
        private readonly int m_iClientID = 0;//sonali
        private readonly UserLogin m_objUserLogin = null;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        public ActivityLog(string p_sConnectionString, int p_iClientId, UserLogin p_objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_sConnectionString = p_sConnectionString;
            m_iClientID = p_iClientId;
            m_objUserLogin = p_objUserLogin;
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;
        }
        private XmlDocument GetData(string p_sDataType)
        {
            XmlDocument objType;
            XmlElement objTmpElement;
            DbReader objReader;
            LocalCache objCache;
            string sCode = string.Empty;
            string sDesc = string.Empty;
            string sSQL = string.Empty;
            string defaultText = string.Empty;
            objType = new XmlDocument();
            objTmpElement = objType.CreateElement(p_sDataType);
            objType.AppendChild(objTmpElement);
            switch (p_sDataType)
            {
                case "operation":
                    sSQL = "SELECT DISTINCT OPERATION FROM ACTIVITY_LOG";
                    defaultText = Globalization.GetString("HippaLog.DefaultOperations", m_iClientID);

                    break;
                case "userlogin":
                    sSQL = "SELECT DISTINCT USER_LOGIN FROM ACTIVITY_LOG";
                    defaultText = Globalization.GetString("HippaLog.DefaultUsers", m_iClientID);
                    break;
                case "accesstype":
                    using (objCache = new LocalCache(m_sConnectionString, m_iClientID, localConfig, connectionStrings))
                    {
                        sSQL = "SELECT CODE_ID FROM CODES WHERE TABLE_ID =" + objCache.GetTableId("ACCESS_TYPE_CODE");
                    }

                    defaultText = Globalization.GetString("HippaLog.DefaultAccessTypes", m_iClientID);
                    break;
            }
            objTmpElement = objType.CreateElement("option");
            objTmpElement.InnerText = defaultText;
            objTmpElement.SetAttribute("value", "0");
            objType.FirstChild.AppendChild(objTmpElement);
            if (sSQL != "")
            {
                using (objReader = DbFactory.GetDbReader(m_sConnectionString, sSQL))
                {
                    while (objReader.Read())
                    {
                        objTmpElement = objType.CreateElement("option");
                        if (p_sDataType != "accesstype")
                        {
                            objTmpElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue(0));
                            objTmpElement.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue(0)));
                        }
                        else
                        {
                            using (objCache = new LocalCache(m_sConnectionString, m_iClientID, localConfig, connectionStrings))
                                objCache.GetCodeInfo(Conversion.ConvertObjToInt(objReader.GetValue(0), m_iClientID), ref sCode, ref sDesc);
                            objTmpElement.InnerText = sCode + " " + sDesc;
                            objTmpElement.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue(0)));
                        }
                        objType.FirstChild.AppendChild(objTmpElement);
                    }
                }
            }
            return objType;
        }

        private string FormatLogTime(string dateTimeLog)
        {
            return dateTimeLog.Length == 14 ? Conversion.GetDBTimeFormat(dateTimeLog.Substring(8, 6), "t") : string.Empty;
        }

        private string FormatFullName(string lastName, string firstName)
        {
            return !string.IsNullOrEmpty(firstName) ? $"{lastName}, {firstName}" : lastName;
        }

        private XmlDocument FormatActivityLogData(XmlDocument p_objSearchParam, string sSQL, int pageSize)
        {
            string sCode = "";
            string sCodeDesc = "";
            int lRecords = 0;
            XmlDocument objXmlDocument = new XmlDocument();
            XmlElement objElement = objXmlDocument.CreateElement("SearchResults");
            using LocalCache objCache = new LocalCache(m_sConnectionString, m_iClientID, localConfig, connectionStrings);
            using DataSet objDS = DbFactory.GetDataSet(m_sConnectionString, sSQL, m_iClientID);
            int iRowEnd = GetPageNumberRowEnd(p_objSearchParam, objDS.Tables[0].Rows.Count, pageSize, out int iPageNo, out int iTotalPages, out int iTotalRecords, out int iRowStart);
            XmlElement objTmpElement = objXmlDocument.CreateElement("search");
            objTmpElement.SetAttribute("TotalRows", iTotalRecords.ToString());
            objTmpElement.SetAttribute("PageSize", pageSize.ToString());
            objTmpElement.SetAttribute("PageNumber", iPageNo.ToString());
            objTmpElement.SetAttribute("TotalPages", iTotalPages.ToString());

            objElement.AppendChild(objTmpElement);
            foreach (DataRow dr in objDS.Tables[0].Rows)
            {
                if ((lRecords >= iRowStart) && (lRecords < iRowEnd))
                {
                    objTmpElement = objXmlDocument.CreateElement("row");
                    objTmpElement.SetAttribute("name", FormatFullName(Conversion.ConvertObjToStr(dr["LAST_NAME"]), Conversion.ConvertObjToStr(dr["FIRST_NAME"])));
                    objTmpElement.SetAttribute("operation", Conversion.ConvertObjToStr(dr["OPERATION"]));
                    objTmpElement.SetAttribute("login", Conversion.ConvertObjToStr(dr["USER_LOGIN"]));
                    objCache.GetCodeInfo(Conversion.ConvertObjToInt(dr["ACCESS_TYPE_CODE"], m_iClientID), ref sCode, ref sCodeDesc);
                    objTmpElement.SetAttribute("accesstype", sCode + " " + sCodeDesc);
                    string dateshort = Conversion.GetDBDateFormat(Conversion.ConvertObjToStr(dr["DTTM_LOG"]), "d");
                    objTmpElement.SetAttribute("date", Conversion.GetUIDate(dateshort, m_objUserLogin.objUser.NlsCode.ToString(), m_iClientID, localConfig, connectionStrings));
                    objTmpElement.SetAttribute("time", FormatLogTime(Conversion.ConvertObjToStr(dr["DTTM_LOG"])));
                    objElement.AppendChild(objTmpElement);
                }

                lRecords++;
            }

            objXmlDocument.AppendChild(objElement);
            return objXmlDocument;


        }
        public XmlDocument Search(XmlDocument p_objSearchParam)
        {
            string sSQL;
            XmlDocument objXmlDocument;

            try
            {
                if (p_objSearchParam.SelectSingleNode("//FirstTime").InnerText != "1")
                {
                    sSQL = "SELECT LAST_NAME,FIRST_NAME,OPERATION,USER_LOGIN,ACCESS_TYPE_CODE,DTTM_LOG ";
                    sSQL += " FROM ACTIVITY_LOG A,ENTITY E WHERE E.ENTITY_ID=A.PATIENT_EID";
                    sSQL = AppendQueryParam(p_objSearchParam, sSQL);
                    objXmlDocument = this.FormatActivityLogData(p_objSearchParam, sSQL, 100);
                }
                else
                {
                    objXmlDocument = new XmlDocument();
                    XmlElement xmlElement = objXmlDocument.CreateElement("SearchResults");
                    objXmlDocument.AppendChild(xmlElement);
                }

                XmlNode objNode = objXmlDocument.ImportNode(GetData("operation").SelectSingleNode("//operation"), true);
                objXmlDocument.FirstChild.AppendChild(objNode);
                objNode = objXmlDocument.ImportNode(GetData("accesstype").SelectSingleNode("//accesstype"), true);
                objXmlDocument.FirstChild.AppendChild(objNode);
                objNode = objXmlDocument.ImportNode(GetData("userlogin").SelectSingleNode("//userlogin"), true);
                objXmlDocument.FirstChild.AppendChild(objNode);
                return objXmlDocument;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("AdjusterTransfer.GetAvailableClaims.Error", m_iClientID), p_objEx);
            }
        }

        /// <summary>
        /// GetPageNumberRowEnd.
        /// </summary>
        /// <param name="p_objSearchParam"></param>
        /// <param name="rowCount"></param>
        /// <param name="iPageSize"></param>
        /// <param name="iPageNo"></param>
        /// <param name="iTotalPages"></param>
        /// <param name="iTotalRecords"></param>
        /// <param name="iRowStart"></param>
        /// <returns></returns>
        private int GetPageNumberRowEnd(XmlDocument p_objSearchParam, int rowCount, int iPageSize, out int iPageNo, out int iTotalPages, out int iTotalRecords, out int iRowStart)
        {
            if (p_objSearchParam.SelectSingleNode("//PageNumber").InnerText != "0")
                iPageNo = Conversion.ConvertStrToInteger(p_objSearchParam.SelectSingleNode("//PageNumber").InnerText);
            else
                iPageNo = 1;

            iTotalRecords = rowCount;
            iTotalPages = ((iTotalRecords - 1) / iPageSize) + 1;
            iRowStart = (iPageNo - 1) * iPageSize;
            int iRowEnd = iRowStart + iPageSize;
            if (iRowEnd > (iTotalRecords - 1))
            {
                iRowEnd = iTotalRecords;
            }
            return iRowEnd;
        }


        private string AppendQueryParam(XmlDocument p_objSearchParam, string sSQL)
        {
            string sTmpParam;

            sTmpParam = p_objSearchParam.SelectSingleNode("//PatientLastName").InnerText;
            if (!string.IsNullOrEmpty(sTmpParam))
            {

                sSQL += " AND upper(E.LAST_NAME) like upper('" + sTmpParam.Replace("'", "''") + "%')";
            }
            sTmpParam = p_objSearchParam.SelectSingleNode("//PatientFirstName").InnerText;
            if (!string.IsNullOrEmpty(sTmpParam))
            {

                sSQL += " AND upper(E.FIRST_NAME) like upper('" + sTmpParam.Replace("'", "''") + "%')";
            }
            sTmpParam = p_objSearchParam.SelectSingleNode("//Operation").InnerText;
            if (sTmpParam != "0")
            {
                sSQL += " AND A.OPERATION = '" + sTmpParam.Replace("'", "''") + "'";
            }
            sTmpParam = p_objSearchParam.SelectSingleNode("//AccessType").InnerText;
            if (sTmpParam != "0")
            {
                sSQL += " AND A.ACCESS_TYPE_CODE = '" + sTmpParam.Replace("'", "''") + "'";
            }

            DateTime result;
            sTmpParam = p_objSearchParam.SelectSingleNode("//FromDate").InnerText;
            if (sTmpParam.Length == 8)
            {
                sSQL += " AND A.DTTM_LOG >= '" + sTmpParam.Replace("'", "''") + "'";
            }

            sTmpParam = p_objSearchParam.SelectSingleNode("//ToDate").InnerText;
            if (sTmpParam.Length == 8)
            {
                sSQL += "  AND A.DTTM_LOG <='" + sTmpParam.Replace("'", "''") + "235959" + "'";
            }

            sTmpParam = p_objSearchParam.SelectSingleNode("//UserLogin").InnerText;
            if (sTmpParam != "0")
            {
                sSQL = sSQL + " AND A.USER_LOGIN='" + sTmpParam.Replace("'", "''") + "'";
            }
            sSQL += "  ORDER BY A.DTTM_LOG DESC";

            return sSQL;
        }
    }
}
