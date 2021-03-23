using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Security;
using System;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Xml;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    /// Summary description for ActivityLogAdaptor.
    /// </summary>
    public class VSSInterfaceLog
    {
      private string m_sConnectionString = "";
      private int m_iClientId = 0;
      private int m_iLangCode=0;
      UserLogin m_objUserLogin = null;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        public VSSInterfaceLog(string p_sConnectionString, UserLogin p_objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			m_sConnectionString = p_sConnectionString;
            m_objUserLogin = p_objUserLogin;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }
        
        public int LanguageCode 
        {
            get
            {
                return m_iLangCode;
            }
            set
            {
                m_iLangCode = value;
            }
        }

        private XmlDocument GetData(string p_sDataType)
        {
            XmlDocument objType = null;
            XmlElement objTmpElement = null;
            DbReader objReader = null;
            LocalCache objCache = null;
            string sCode = "";
            string sDesc = "";
            string sSQL = "";
            objType = new XmlDocument();
            try
            {
                objTmpElement = objType.CreateElement(p_sDataType);
                objType.AppendChild(objTmpElement);

                objCache = new LocalCache(m_sConnectionString,m_iClientId, configKeys, connectionStrings);
                switch (p_sDataType)
                {
                    case "PacketType":
                        sSQL = "SELECT CODE_ID FROM CODES WHERE DELETED_FLAG=0 AND TABLE_ID = " + objCache.GetTableId("VSS_PACKETTYPE");
                        break;
                    case "RequestType":
                        sSQL = "SELECT CODE_ID FROM CODES WHERE DELETED_FLAG=0 AND TABLE_ID = " + objCache.GetTableId("VSS_REQUESTTYPE");
                        break;
                    case "Status":
                        sSQL = "SELECT CODE_ID FROM CODES WHERE DELETED_FLAG=0 AND TABLE_ID = " + objCache.GetTableId("VSS_STATUS");
                        break;
                }
                objCache.Dispose();

                objTmpElement = objType.CreateElement("option");
                objTmpElement.InnerText = "";
                objTmpElement.SetAttribute("value", "");
                objType.FirstChild.AppendChild(objTmpElement);
                if (sSQL != "")
                {
                    objCache = new LocalCache(m_sConnectionString, m_iClientId, configKeys, connectionStrings);
                    objReader = DbFactory.GetDbReader(m_sConnectionString, sSQL);
                    while (objReader.Read())
                    {
                        objTmpElement = objType.CreateElement("option");

                        objCache.GetCodeInfo(Conversion.ConvertObjToInt(objReader.GetValue(0), m_iClientId), ref sCode, ref sDesc, this.LanguageCode);
                        
                        objTmpElement.InnerText = sDesc;
                        objTmpElement.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue(0)));

                        objType.FirstChild.AppendChild(objTmpElement);
                    }

                }
                return objType;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                objType = null;
                objTmpElement = null;
                if (objReader != null)
                    objReader.Dispose();
                if (objCache != null)
                    objCache.Dispose();
            }
        }

        public XmlDocument Search(XmlDocument p_objSearchParam)
        {
            XmlElement objElement = null;
            XmlDocument objXmlDocument = null;
            XmlElement objTmpElement = null;

            DataSet objDS = null;
            DbReader objReader = null;
            string sSQL = "";
            string sTmpParam = "";

            string sCode = "";
            string sCodeDesc = "";
            string sTmp = "";
            bool bVSSSupported = true;

            try
            {
                objXmlDocument = new XmlDocument();

                objElement = objXmlDocument.CreateElement("SearchResults");


                //check if VSS Interface DBUpgrade has been run on database or not. if not then it will return blank result.
                try
                {
                    objDS = DbFactory.GetDataSet(m_sConnectionString, "SELECT COUNT(*) FROM VSS_DX_REQUEST", m_iClientId);
                }
                catch (Exception)
                {
                    bVSSSupported = false;
                }
                finally
                {
                    if (objDS != null)
                        objDS.Dispose();

                }

                if (bVSSSupported == true)
                {
                    if (p_objSearchParam.SelectSingleNode("//FirstTime").InnerText != "1")
                    {
                        sSQL = "SELECT REQ.REQUEST_ID, REQ.PACKET_TYPE, REQ.REQUEST_TYPE, REQ.REQUEST_STATUS, REQ.DTTM_RCD_ADDED, REQ.PACKET, EVE.EVENT_ID, EVE.RESULT_XML ";
                        sSQL = sSQL + " FROM VSS_DX_REQUEST REQ, VSS_DX_REQUEST_EVENT EVE WHERE REQ.REQUEST_ID = EVE.REQUEST_ID";

                        sTmpParam = p_objSearchParam.SelectSingleNode("//RequestId").InnerText;
                        if (sTmpParam != "")
                        {
                            sSQL = sSQL + " AND REQ.REQUEST_ID like '" + sTmpParam.Replace("'", "''").Replace("*", "%") + "'";
                        }

                        sTmpParam = p_objSearchParam.SelectSingleNode("//PacketType").InnerText;
                        if (sTmpParam != "")
                        {
                            sSQL = sSQL + " AND REQ.PACKET_TYPE = '" + sTmpParam.Replace("'", "''") + "'";
                        }

                        sTmpParam = p_objSearchParam.SelectSingleNode("//RequestType").InnerText;
                        if (sTmpParam != "")
                        {
                            sSQL = sSQL + " AND REQ.REQUEST_TYPE = '" + sTmpParam.Replace("'", "''") + "'";
                        }

                        sTmpParam = p_objSearchParam.SelectSingleNode("//Status").InnerText;
                        if (sTmpParam != "")
                        {
                            sSQL = sSQL + " AND REQ.REQUEST_STATUS = '" + sTmpParam.Replace("'", "''") + "'";
                        }

                        sTmpParam = p_objSearchParam.SelectSingleNode("//FromDate").InnerText;
                        if (sTmpParam != "")
                        {
                            sSQL = sSQL + " AND REQ.DTTM_RCD_ADDED >= '" + Conversion.GetDate(sTmpParam.Replace("'", "''")) + "000000'";
                        }

                        sTmpParam = p_objSearchParam.SelectSingleNode("//ToDate").InnerText;
                        if (sTmpParam != "")
                        {
                            sSQL = sSQL + " AND REQ.DTTM_RCD_ADDED <= '" + Conversion.GetDate(sTmpParam.Replace("'", "''")) + "999999'";
                        }

                        sSQL = sSQL + " ORDER BY REQ.REQUEST_ID DESC";

                        LocalCache objCache = new LocalCache(m_sConnectionString, m_iClientId, configKeys, connectionStrings);
                        objDS = DbFactory.GetDataSet(m_sConnectionString,sSQL,m_iClientId);
                        foreach (DataRow dr in objDS.Tables[0].Rows)
                        {
                            sCode = "";
                            sCodeDesc = "";
                            sTmp = "";
                            objTmpElement = objXmlDocument.CreateElement("row");
                            objTmpElement.SetAttribute("RequestId", Conversion.ConvertObjToStr(dr["REQUEST_ID"]));

                            objTmpElement.SetAttribute("EventId", Conversion.ConvertObjToStr(dr["EVENT_ID"]));

                            objCache.GetCodeInfo(Conversion.ConvertObjToInt(dr["PACKET_TYPE"], m_iClientId), ref sCode, ref sCodeDesc, this.LanguageCode);
                            objTmpElement.SetAttribute("PacketType", sCodeDesc);

                            objCache.GetCodeInfo(Conversion.ConvertObjToInt(dr["REQUEST_TYPE"], m_iClientId), ref sCode, ref sCodeDesc, this.LanguageCode);
                            objTmpElement.SetAttribute("RequestType", sCodeDesc);

                            objCache.GetCodeInfo(Conversion.ConvertObjToInt(dr["REQUEST_STATUS"], m_iClientId), ref sCode, ref sCodeDesc, this.LanguageCode);
                            objTmpElement.SetAttribute("Status", sCodeDesc);

                            if (Conversion.ConvertObjToStr(dr["DTTM_RCD_ADDED"]).Length == 14)
                            {
                                string dateshort = Conversion.GetDBDateFormat(Conversion.ConvertObjToStr(dr["DTTM_RCD_ADDED"]), "d");
                                objTmpElement.SetAttribute("Date", Conversion.GetUIDate(dateshort, m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, configKeys, connectionStrings));
                                objTmpElement.SetAttribute("Time", Conversion.GetDBTimeFormat(Conversion.ConvertObjToStr(dr["DTTM_RCD_ADDED"]).Substring(8, 6), "t"));
                            }
                            else
                            {
                                objTmpElement.SetAttribute("Date", "");
                                objTmpElement.SetAttribute("Time", "");
                            }

                            objTmpElement.SetAttribute("RequestPacket", Conversion.ConvertObjToStr(dr["PACKET"]).Trim().Replace("'", "#?#%?%#?#"));

                            objTmpElement.SetAttribute("ResponsePacket", Conversion.ConvertObjToStr(dr["RESULT_XML"]).Trim().Replace("'", "#?#%?%#?#"));

                            sTmp = "";
                            objReader = DbFactory.GetDbReader(m_sConnectionString, "SELECT EVENT_STATUS FROM VSS_DX_EVENTHISTORY WHERE EVENT_ID = " + Conversion.ConvertObjToStr(dr["EVENT_ID"]) + " ORDER BY HISTORY_ID");
                            while (objReader.Read())
                            {
                                objCache.GetCodeInfo(Conversion.ConvertObjToInt(objReader.GetValue(0), m_iClientId), ref sCode, ref sCodeDesc, this.LanguageCode);
                                if (sTmp.Equals(""))
                                    sTmp = sCodeDesc;
                                else
                                    sTmp = sTmp + "\\n" + sCodeDesc;
                            }
                            objReader.Close();
                            objReader = null;
                            objTmpElement.SetAttribute("Events", sTmp.Trim().Replace("'", "&apos;"));


                            sTmp = "";
                            objReader = DbFactory.GetDbReader(m_sConnectionString, "SELECT EXCEPTION_MSG FROM VSS_DX_EVENTEXCEPTIONS WHERE EVENT_ID = " + Conversion.ConvertObjToStr(dr["EVENT_ID"]));
                            if (objReader.Read())
                            {
                                sTmp = Conversion.ConvertObjToStr(objReader.GetValue(0));
                            }
                            objReader.Close();

                            objTmpElement.SetAttribute("IsException", sTmp.Trim().Equals("") ? "No" : "Yes");
                            objTmpElement.SetAttribute("ExceptionsMsg", sTmp.Trim().Replace("'", "&apos;"));

                            objElement.AppendChild(objTmpElement);
                        }

                    }
                }

                objXmlDocument.AppendChild(objElement);
                XmlNode objNode = objXmlDocument.ImportNode((XmlNode)GetData("PacketType").SelectSingleNode("//PacketType"), true);
                objXmlDocument.FirstChild.AppendChild(objNode);
                objNode = objXmlDocument.ImportNode((XmlNode)GetData("RequestType").SelectSingleNode("//RequestType"), true);
                objXmlDocument.FirstChild.AppendChild(objNode);
                objNode = objXmlDocument.ImportNode((XmlNode)GetData("Status").SelectSingleNode("//Status"), true);
                objXmlDocument.FirstChild.AppendChild(objNode);
                return objXmlDocument;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("VSSInterfaceLog.Get.Error",m_iClientId),p_objEx);
            }
            finally
            {
                objXmlDocument = null;
                objElement = null;
                objTmpElement = null;
                if (objDS != null)
                    objDS.Dispose();
                if (objReader != null)
                    objReader.Dispose();
            }
        }

    }
}
