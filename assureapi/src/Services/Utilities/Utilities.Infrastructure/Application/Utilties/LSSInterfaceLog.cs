
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using System;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;
using System.Xml;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    /// Summary description for ActivityLogAdaptor.
    /// </summary>

    public class LSSInterfaceLog
	{
		private string m_sConnectionString = string.Empty;
        private int m_iLangCode=0;
        private int m_iClientId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        public LSSInterfaceLog(string p_sConnectionString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			m_sConnectionString = p_sConnectionString;
            m_iClientId = p_iClientId;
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
			string sCode = string.Empty;
			string sDesc = string.Empty;
			string sSQL = string.Empty;
			objType = new XmlDocument();
            try
            {
                objTmpElement = objType.CreateElement(p_sDataType);
                objType.AppendChild(objTmpElement);

                objCache = new LocalCache(m_sConnectionString, m_iClientId, configKeys, connectionStrings);
                switch (p_sDataType)
                {
                    case "PacketType":
                        sSQL = "SELECT CODE_ID FROM CODES WHERE TABLE_ID = " + objCache.GetTableId("LSS_PACKETTYPE");
                        break;
                    case "RequestType":
                        sSQL = "SELECT CODE_ID FROM CODES WHERE TABLE_ID = " + objCache.GetTableId("LSS_REQUESTTYPE");
                        break;
                    case "Status":
                        sSQL = "SELECT CODE_ID FROM CODES WHERE TABLE_ID = " + objCache.GetTableId("LSS_STATUS");
                        break;
                }
                objCache.Dispose();

                objTmpElement = objType.CreateElement("option");
                objTmpElement.InnerText = string.Empty;
                objTmpElement.SetAttribute("value", string.Empty);
                objType.FirstChild.AppendChild(objTmpElement);
                if (sSQL != string.Empty)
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
                if (objReader!= null)
                    objReader.Dispose();
                if(objCache != null)
                    objCache.Dispose();
            }
		}

		public XmlDocument Search(XmlDocument p_objSearchParam)
		{
			XmlElement objElement = null;
			XmlDocument objXmlDocument = null;
			XmlElement objTmpElement = null;

			DataSet objDS = null;
			DbReader objReader=null;
			StringBuilder sSQL = null;
            string sTmpParam = String.Empty;

			string sCode = string.Empty;
			string sCodeDesc = string.Empty;
			string sTmp = string.Empty;
			bool bLSSSupported = true;

			try
			{
				objXmlDocument=new XmlDocument();

				objElement=objXmlDocument.CreateElement("SearchResults");


				//check if LSS Interface DBUpgrade has been run on database or not. if not then it will return blank result.
				try
				{
					objDS = DbFactory.GetDataSet(m_sConnectionString,"SELECT COUNT(*) FROM DX_REQUEST", m_iClientId);
				}
				catch(Exception)
				{
					bLSSSupported = false;
				}
				finally
				{
					if (objDS != null)
						objDS.Dispose();
					
				}

				if(bLSSSupported == true)
				{
					if (p_objSearchParam.SelectSingleNode("//FirstTime").InnerText!="1")
					{
                        sSQL = new StringBuilder();

                        sSQL.Append(@"SELECT REQ.REQUEST_ID, REQ.PACKET_TYPE, REQ.REQUEST_TYPE, REQ.REQUEST_STATUS, REQ.DTTM_RCD_ADDED, REQ.PACKET, 
                        EVE.EVENT_ID, EVE.RESULT_XML, C.SHORT_CODE ");
                        sSQL.Append(@" FROM DX_REQUEST REQ, DX_REQUEST_EVENT EVE, CODES C WHERE REQ.REQUEST_ID = EVE.REQUEST_ID 
                        AND C.CODE_ID = REQ.PACKET_TYPE ");

                        sTmpParam = p_objSearchParam.SelectSingleNode("//RequestId").InnerText;
						if (sTmpParam != string.Empty)
						{
							sSQL.Append(" AND REQ.REQUEST_ID like '").Append(sTmpParam.Replace("'", "''").Replace("*", "%")).Append("'");
						}

                        sTmpParam = p_objSearchParam.SelectSingleNode("//PacketType").InnerText;
						if (sTmpParam != string.Empty)
						{
							sSQL.Append(" AND REQ.PACKET_TYPE = '").Append(sTmpParam.Replace("'", "''")).Append("'");
						}

                        sTmpParam = p_objSearchParam.SelectSingleNode("//RequestType").InnerText;
						if (sTmpParam != string.Empty)
						{
							sSQL.Append(" AND REQ.REQUEST_TYPE = '").Append(sTmpParam.Replace("'","''")).Append("'");
						}

                        sTmpParam = p_objSearchParam.SelectSingleNode("//Status").InnerText;
						if (sTmpParam != string.Empty)
						{
							sSQL.Append(" AND REQ.REQUEST_STATUS = '").Append(sTmpParam.Replace("'","''")).Append("'");
						}

                        sTmpParam = p_objSearchParam.SelectSingleNode("//FromDate").InnerText;
						if (sTmpParam != string.Empty)
						{
							sSQL.Append(" AND REQ.DTTM_RCD_ADDED >= '").Append(Conversion.GetDate(sTmpParam.Replace("'","''"))).Append("000000'");
						}

                        sTmpParam = p_objSearchParam.SelectSingleNode("//ToDate").InnerText;
						if (sTmpParam !=string.Empty)
						{
							sSQL.Append(" AND REQ.DTTM_RCD_ADDED <= '").Append(Conversion.GetDate(sTmpParam.Replace("'","''"))).Append("999999'");
						}

						sSQL.Append(" ORDER BY REQ.REQUEST_ID DESC");

                        LocalCache objCache = new LocalCache(m_sConnectionString, m_iClientId, configKeys, connectionStrings);
						objDS = DbFactory.GetDataSet(m_sConnectionString,sSQL.ToString(), m_iClientId);
						foreach(DataRow dr in objDS.Tables[0].Rows)
						{
							sCode = string.Empty;
							sCodeDesc = string.Empty;
							sTmp = string.Empty;
							objTmpElement=objXmlDocument.CreateElement("row");
							objTmpElement.SetAttribute("RequestId", Conversion.ConvertObjToStr(dr["REQUEST_ID"]));

                            objTmpElement.SetAttribute("ShortCode", Conversion.ConvertObjToStr(dr["SHORT_CODE"]));

							objTmpElement.SetAttribute("EventId", Conversion.ConvertObjToStr(dr["EVENT_ID"]));

							objCache.GetCodeInfo(Conversion.ConvertObjToInt(dr["PACKET_TYPE"], m_iClientId), ref sCode, ref sCodeDesc, this.LanguageCode);
							objTmpElement.SetAttribute("PacketType", sCodeDesc);

							objCache.GetCodeInfo(Conversion.ConvertObjToInt(dr["REQUEST_TYPE"], m_iClientId), ref sCode, ref sCodeDesc,this.LanguageCode);
							objTmpElement.SetAttribute("RequestType", sCodeDesc);

							objCache.GetCodeInfo(Conversion.ConvertObjToInt(dr["REQUEST_STATUS"], m_iClientId), ref sCode, ref sCodeDesc,this.LanguageCode);
							objTmpElement.SetAttribute("Status", sCodeDesc);

							if (Conversion.ConvertObjToStr(dr["DTTM_RCD_ADDED"]).Length == 14)
							{

                        string tmpDate = Conversion.GetUIDate(Conversion.ConvertObjToStr(dr["DTTM_RCD_ADDED"]), LanguageCode.ToString(), m_iClientId, configKeys, connectionStrings); // rgulati9
                        string tmpTime = Conversion.GetUITime(Conversion.ConvertObjToStr(dr["DTTM_RCD_ADDED"]).Substring(8, 6), LanguageCode.ToString(), m_iClientId, configKeys, connectionStrings); // rgulati9                                                           

                        objTmpElement.SetAttribute("Date", tmpDate); 
                        objTmpElement.SetAttribute("Time", tmpTime); 
              }
							else
							{
								objTmpElement.SetAttribute("Date", string.Empty);
								objTmpElement.SetAttribute("Time", string.Empty);
							}

							objTmpElement.SetAttribute("RequestPacket", Conversion.ConvertObjToStr(dr["PACKET"]).Trim().Replace("'", "#?#%?%#?#"));

                            objTmpElement.SetAttribute("ResponsePacket", Conversion.ConvertObjToStr(dr["RESULT_XML"]).Trim().Replace("'", "#?#%?%#?#"));

							sTmp = string.Empty;
							objReader = DbFactory.GetDbReader(m_sConnectionString, "SELECT EVENT_STATUS FROM DX_EVENTHISTORY WHERE EVENT_ID = " + Conversion.ConvertObjToStr(dr["EVENT_ID"]) + " ORDER BY HISTORY_ID");
							while (objReader.Read())
							{
								objCache.GetCodeInfo(Conversion.ConvertObjToInt(objReader.GetValue(0), m_iClientId), ref sCode, ref sCodeDesc,this.LanguageCode);
								if(sTmp.Equals(string.Empty))
									sTmp = sCodeDesc;
								else
									sTmp = sTmp + "\\n" + sCodeDesc;
							}
							objReader.Close();
							objReader = null;
							objTmpElement.SetAttribute("Events", sTmp.Trim().Replace("'", "&apos;"));


							sTmp = string.Empty;
							objReader = DbFactory.GetDbReader(m_sConnectionString, "SELECT EXCEPTION_MSG FROM DX_EVENTEXCEPTIONS WHERE EVENT_ID = " + Conversion.ConvertObjToStr(dr["EVENT_ID"]));
							if (objReader.Read())
							{
								sTmp = Conversion.ConvertObjToStr(objReader.GetValue(0));
							}
							objReader.Close();
							
							objTmpElement.SetAttribute("IsException", sTmp.Trim().Equals(string.Empty)?"No":"Yes");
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
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("LSSInterfaceLog.Get.Error", m_iClientId), p_objEx);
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

        /// <summary>
        /// Resends failed request (Pushed from RMX for now)
        /// </summary>
        /// <param name="p_objSearchParam"></param>
        /// <returns></returns>
        public XmlDocument Resend(XmlDocument p_objSearchParam)
        {
            StringBuilder sSQL = null;
            LocalCache objCache = null;
            string sTmpParam = string.Empty;
            string sTableName = string.Empty;
            string sRqUIDsParam = string.Empty;
                        
            #region For resend transaction

            try
            {
                sRqUIDsParam = p_objSearchParam.SelectSingleNode("//RqUIds").InnerText;
                if (!String.IsNullOrEmpty(sRqUIDsParam))
                {
                    //remove first RqUID as it is not used in RM_LSS_<tables>
                    sRqUIDsParam = sRqUIDsParam.Remove(0, sRqUIDsParam.IndexOf(",") + 1);
                    sRqUIDsParam = "'" + sRqUIDsParam.Replace(",", "','") + "'";
                }

                sTmpParam = p_objSearchParam.SelectSingleNode("//ShortCode").InnerText;

                //check ShortCode for finding respective table to update
                switch (sTmpParam)
                {
                    case "INCD":
                        sTableName = "RM_LSS_CODE_EXP";
                        break;
                    case "ADMN":
                        sTableName = "RM_LSS_ADMIN_EXP";
                        break;
                    case "CLAM":
                        sTableName = "RM_LSS_CLAIM_EXP";
                        break;
                    case "PAYM":
                        sTableName = "RM_LSS_PAYMNT_EXP";
                        break;
                    case "PDEX":
                        sTableName = "RM_LSS_PAYEE_EXP";
                        break;
                    case "CKEX":
                        sTableName = "RM_LSS_CHECK_EXP";
                        break;
                    case "RESV":
                        sTableName = "RM_LSS_RESERVE_EXP";
                        break;
                    default:
                        break;
                }

                if (!String.IsNullOrEmpty(sRqUIDsParam) && !String.IsNullOrEmpty(sTmpParam))
                {
                    sSQL = new StringBuilder();
                    sSQL.Append("UPDATE ").Append(sTableName).Append(" SET SENT_FLAG = 0 WHERE SENT_FLAG = -2 AND REQ_ID IN (").Append(sRqUIDsParam).Append(")");
                    int rowsAffected = DbFactory.ExecuteNonQuery(m_sConnectionString, sSQL.ToString());

                    sTmpParam = p_objSearchParam.SelectSingleNode("//DXRequestId").InnerText;                    
                    objCache = new LocalCache(m_sConnectionString, m_iClientId, configKeys, connectionStrings);                    
                    //Update DX_REQUEST for RESEND request
                    if (!String.IsNullOrEmpty(sTmpParam) && (rowsAffected > 0))
                    {
                        sSQL = new StringBuilder();
                        //used LocalCache class to Get CodeId
                        sSQL.Append("UPDATE DX_REQUEST SET REQUEST_STATUS =").Append(objCache.GetCodeId("RESND", "LSS_STATUS")).Append(" WHERE REQUEST_ID =").Append(sTmpParam);
                        rowsAffected = DbFactory.ExecuteNonQuery(m_sConnectionString, sSQL.ToString());
                    }                    
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LSSInterfaceLog.Resend.Error", m_iClientId), p_objEx);
            }
            finally
            {
                sSQL = null;
            }

            #endregion

            return Search(p_objSearchParam);
            
        }
	}
    
}
