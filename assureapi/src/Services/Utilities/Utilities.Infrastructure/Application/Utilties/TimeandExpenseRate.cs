using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Common;
using Claims.Db;
using Claims.Security;
using Claims.ExceptionTypes;
using Claims.Models;
using Conversion = Claims.Common.Conversion;
using Utilities.Infrastructure.UtilitiesAdaptor;
using System.Collections.Generic;

namespace Utilities.Infrastructure.Application.Utilties
{
	public class TimeandExpenseRate : UtilitiesUIListBase
	{
		private readonly string m_sUserName;

		private readonly int m_iClientId = 0;

		private readonly IConfiguration localConfig;

		private readonly ConnectionStrings connectionstringkeys;

		private XmlDocument m_objXmlDocument = null;

		public TimeandExpenseRate(UserLogin userlogin) : base(userlogin, userlogin.ClientId)
		{
			m_sUserName = userlogin.LoginName;
			ConnectString = userlogin.objRiskmasterDatabase.ConnectionString;
			localConfig = userlogin.Configuration;
			connectionstringkeys = userlogin.ConnectionStrings;
			m_iClientId = userlogin.ClientId;
			this.Initialize();
		}

		public XmlDocument GetTimeandExpenseXmlData(XmlDocument p_objXmlIn)
		{
			string sInputXml;
			XmlDocument objReturnXMLDoc;
			XmlElement objElement;

			try
			{
				XMLDoc = p_objXmlIn;
				objReturnXMLDoc = new XmlDocument();

				objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//InputXml");
				sInputXml = objElement.InnerXml;
				objReturnXMLDoc.LoadXml(sInputXml);
				m_objXmlDocument = objReturnXMLDoc;
				XMLDoc = GetXML();
				return XMLDoc;
			}
			catch (RMAppException p_objException)
			{
				throw new RMAppException(Globalization.GetString("InvoiceDriver.GetRateTable.ErrorGet", m_iClientId), p_objException);
			}
		}

		private XmlDocument GetXML()
		{
			string sSQL;
			XmlDocument objXMLDoc;
			XmlElement objXMLElement;
			XmlNode objXMLNode;
			DbReader objReader;

			try
			{
				using (DbConnection objConn = DbFactory.GetDbConnection(ConnectString))
				{
					objConn.Open();
					sSQL = "SELECT RATE_TABLE_ID,TABLE_NAME,CUSTOMER_EID,CUST_RATE.EFFECTIVE_DATE,CUST_RATE.EXPIRATION_DATE,FIRST_NAME," +
							   "LAST_NAME FROM CUST_RATE,ENTITY WHERE CUSTOMER_EID=ENTITY_ID ORDER BY TABLE_NAME";
					objXMLDoc = m_objXmlDocument;
					objXMLNode = objXMLDoc.SelectSingleNode("TandE");
					using (objReader = objConn.ExecuteReader(sSQL))
					{
						while (objReader.Read())
						{
							objXMLElement = (XmlElement)objXMLDoc.ImportNode(GetNewElement("rateTableData"), false);
							string id1 = objReader["RATE_TABLE_ID"].ToString();
							objXMLElement.SetAttribute("id", id1);
							objXMLElement.SetAttribute("name", objReader["TABLE_NAME"].ToString());
							objXMLElement.SetAttribute("custid", objReader["CUSTOMER_EID"].ToString());
							objXMLElement.SetAttribute("efdate", Conversion.GetDate(objReader["EFFECTIVE_DATE"].ToString()));
							objXMLElement.SetAttribute("exdate", Conversion.GetDate(objReader["EXPIRATION_DATE"].ToString()));
							objXMLElement.SetAttribute("custname", UTILITY.GetOrg(objReader["CUSTOMER_EID"].ToString(), base.ConnectString, m_iClientId, localConfig, connectionstringkeys));
							objXMLNode.AppendChild(objXMLElement);
						}
					}
					objConn.Close();
				}
			}
			catch (Exception p_objException)
			{
				throw new RMAppException(p_objException.Message);
			}

			return objXMLDoc;
		}

		private XmlElement GetNewElement(string p_sNodeName)
		{
			XmlDocument objXDoc;
			XmlElement objXMLElement;

			try
			{
				objXDoc = new XmlDocument();
				objXMLElement = objXDoc.CreateElement(p_sNodeName);
				return objXMLElement;
			}
			catch (Exception p_objException)
			{
				throw new RMAppException(Globalization.GetString("InvoiceDriver.GetNewElement.XMLError", m_iClientId), p_objException);
			}
			
		}

		public XmlDocument GetRateXml(XmlDocument p_objXmlIn)
		{
			string sSQL;
			XmlNode objXMLNode;
			DbReader objReader;
			XmlElement objXMLElement;
			Dictionary<string, object> dictParams = new Dictionary<string, object>();
			XMLDoc = p_objXmlIn;
            string clientid = (XMLDoc.SelectSingleNode("//rateTable/@id")).InnerText;
            sSQL = "SELECT CUST_RATE_DETAIL_ROW_ID,RATE_TABLE_ID,TRANS_TYPE_CODE,UNIT,RATE FROM CUST_RATE_DETAIL WHERE RATE_TABLE_ID = ~clientid~";
            dictParams.Add("clientid", clientid);
            objXMLNode = XMLDoc.SelectSingleNode("//rateTable");
            using (objReader = DbFactory.ExecuteReader(ConnectString, sSQL.ToString(), dictParams))
            {
                while (objReader.Read())
                {
                    objXMLElement = (XmlElement)XMLDoc.ImportNode(GetNewElement("option"), false);
                    objXMLElement.SetAttribute("id", objReader["CUST_RATE_DETAIL_ROW_ID"].ToString());
                    string code = objReader["TRANS_TYPE_CODE"].ToString();
                    objXMLElement.SetAttribute("transcode", code);
                    string sql = "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID = ~CODE~";
                    string sSql = "SELECT SHORT_CODE FROM CODES_TEXT WHERE CODE_ID = ~CODE~";
                    dictParams.Clear();
                    dictParams.Add("CODE", code);
                    string codedesc = Convert.ToString(DbFactory.ExecuteScalar(ConnectString, sql, dictParams));
                    string shortcode = Convert.ToString(DbFactory.ExecuteScalar(ConnectString, sSql, dictParams));
                    objXMLElement.SetAttribute("transType", shortcode + " " + codedesc);
                    objXMLElement.SetAttribute("rate", objReader["RATE"].ToString());
                    objXMLElement.SetAttribute("unit", objReader["UNIT"].ToString());
                    objXMLNode.AppendChild(objXMLElement);
                }
            }

            return XMLDoc;
        }

		public bool SaveTimeandExpenseXml(XmlDocument p_objXmlIn)
		{
			XmlNode objXMLNode;
			string SQL;
			Dictionary<string, object> dictParams = new Dictionary<string, object>();

			try
			{
				if (p_objXmlIn != null)
				{
					objXMLNode = p_objXmlIn.SelectSingleNode("//TableId");
					int rateid = Conversion.ConvertStrToInteger(objXMLNode.InnerText);
					objXMLNode = p_objXmlIn.SelectSingleNode("//control[@name='rtname']/@value");
					string ratetable = objXMLNode.InnerText;
					objXMLNode = p_objXmlIn.SelectSingleNode("//control[@name='customer']/@value");
					string clientid = objXMLNode.InnerText;
					objXMLNode = p_objXmlIn.SelectSingleNode("//control[@name='efdate']/@value");
					string effdate = objXMLNode.InnerText;
					objXMLNode = p_objXmlIn.SelectSingleNode("//control[@name='exdate']/@value");
					string expdate = objXMLNode.InnerText;

					SQL = "SELECT COUNT(*) FROM CUST_RATE WHERE TABLE_NAME = ~ratetable~ AND CUSTOMER_EID = ~clientid~ AND EFFECTIVE_DATE = ~effdate~ AND EXPIRATION_DATE = ~expdate~";
					dictParams.Add("ratetable", ratetable);
					dictParams.Add("clientid", clientid);
					dictParams.Add("effdate", effdate);
					dictParams.Add("expdate", expdate);					
					int Count = Convert.ToInt32(DbFactory.ExecuteScalar(ConnectString, SQL.ToString(), dictParams));
					dictParams.Clear();
					if (Count == 0 && rateid == 0)
					{
						rateid = Claims.Common.Utilities.GetNextUID(ConnectString, "CUST_RATE", m_iClientId);
						SQL = "INSERT INTO CUST_RATE(RATE_TABLE_ID,TABLE_NAME,CUSTOMER_EID,EFFECTIVE_DATE,EXPIRATION_DATE,ADDED_BY_USER,UPDATED_BY_USER,DTTM_RCD_ADDED,DTTM_RCD_LAST_UPD)" +
							" VALUES (~rateid~ , ~ratetable~, ~clientid~, ~effdate~, ~expdate~, ~addUserName~, ~updateUserName~, ~adddatetime~, ~updatedatetime~)";
						dictParams.Add("rateid", rateid.ToString());
						dictParams.Add("ratetable", ratetable);
						dictParams.Add("clientid", clientid);
						dictParams.Add("effdate", effdate);
						dictParams.Add("expdate", expdate);
						dictParams.Add("addUserName", m_sUserName);
						dictParams.Add("updateUserName", m_sUserName);
						dictParams.Add("adddatetime", Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")));
						dictParams.Add("updatedatetime", Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")));
					}
					else if (rateid != 0)
					{
						SQL = "UPDATE CUST_RATE SET TABLE_NAME = ~ratetable~, CUSTOMER_EID = ~clientid~, EFFECTIVE_DATE = ~effdate~, EXPIRATION_DATE = ~expdate~, UPDATED_BY_USER = ~m_sUserName~, DTTM_RCD_LAST_UPD = ~datetime~ WHERE RATE_TABLE_ID = ~rateid~";
						dictParams.Add("ratetable", ratetable);
						dictParams.Add("clientid", clientid);
						dictParams.Add("effdate", effdate);
						dictParams.Add("expdate", expdate);
						dictParams.Add("m_sUserName", m_sUserName);
						dictParams.Add("datetime", Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")));
						dictParams.Add("rateid", rateid.ToString());
					}
					else
					{
						throw new RMAppException(Globalization.GetString("InvoiceDriver.DuplicateRateTableXml.ErrorSave", m_iClientId));
					}					
					DbFactory.ExecuteNonQuery(ConnectString, SQL, dictParams);
				}
				return true;
			}
			catch (Exception p_objException)
			{
				throw new RMAppException(Globalization.GetString("InvoiceDriver.SaveRateTableXml.ErrorSave", m_iClientId), p_objException);
			}
		}

		public bool SaveRatedetailXml(XmlDocument p_objXmlIn)
		{
			XmlNode objXMLNode;

			try
			{
				if (p_objXmlIn != null)
				{
					objXMLNode = p_objXmlIn.SelectSingleNode("//TableId");
					int rateid = Conversion.ConvertStrToInteger(objXMLNode.InnerText);
					OptionsXML(p_objXmlIn, rateid);
				}
				return true;
			}
			catch (Exception p_objException)
			{
				throw new RMAppException(Globalization.GetString("InvoiceDriver.SaveRateTableXml.ErrorSave", m_iClientId), p_objException);
			}
		}

		public void OptionsXML(XmlDocument p_objXmlIn, int rateid)
		{
			string SQL;
			Dictionary<string, object> dictParams = new Dictionary<string, object>();

			if (p_objXmlIn.SelectSingleNode("//option") != null)
			{
				foreach (XmlNode objListHead in p_objXmlIn.SelectNodes("//option"))
				{
					XmlNode xmlrate = objListHead.SelectSingleNode("@rate");
					string rate = xmlrate.InnerText;
					XmlNode xmlunit = objListHead.SelectSingleNode("@unit");
					string unit = xmlunit.InnerText;
					XmlNode xmltranscode = objListHead.SelectSingleNode("@transcode");
					string transcode = xmltranscode.InnerText;
					XmlNode xmlId = objListHead.SelectSingleNode("@id");
					string id = xmlId.InnerText;
					SQL = "SELECT COUNT(*) FROM CUST_RATE_DETAIL WHERE RATE_TABLE_ID = ~rateid~ AND TRANS_TYPE_CODE = ~transcode~ AND UNIT = ~unit~ AND RATE = ~rate~";
					dictParams.Clear();
					dictParams.Add("rateid", rateid.ToString());
					dictParams.Add("transcode", transcode);
					dictParams.Add("unit", unit);
					dictParams.Add("rate", rate);
					int count = Convert.ToInt32(DbFactory.ExecuteScalar(ConnectString, SQL.ToString(), dictParams));
					dictParams.Clear();
					if (count == 0 && id == "")
					{
						int iNextId = Claims.Common.Utilities.GetNextUID(ConnectString, "CUST_RATE_DETAIL", m_iClientId);
						SQL = "INSERT INTO CUST_RATE_DETAIL(RATE_TABLE_ID,TRANS_TYPE_CODE,UNIT,RATE,ADDED_BY_USER,UPDATED_BY_USER,DTTM_RCD_ADDED,DTTM_RCD_LAST_UPD,CUST_RATE_DETAIL_ROW_ID) VALUES" +
							"(~rateid~,~transcode~,~unit~,~rate~,~addUserName~,~updateUserName~,~adddatetime~,~updatedatetime~,~iNextId~)";
						dictParams.Add("rateid", rateid.ToString());
						dictParams.Add("transcode", transcode);
						dictParams.Add("unit", unit);
						dictParams.Add("rate", rate);
						dictParams.Add("addUserName", m_sUserName);
						dictParams.Add("updateUserName", m_sUserName);
						dictParams.Add("adddatetime", Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")));
						dictParams.Add("updatedatetime", Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")));
						dictParams.Add("iNextId", iNextId.ToString());
					}
					else if (id != "")
					{
						SQL = "UPDATE CUST_RATE_DETAIL SET TRANS_TYPE_CODE = ~transcode~, UNIT = ~unit~, RATE = ~rate~, UPDATED_BY_USER = ~updateUserName~, DTTM_RCD_LAST_UPD = ~updatedatetime~ WHERE RATE_TABLE_ID = ~rateid~ AND CUST_RATE_DETAIL_ROW_ID = ~id~";
						dictParams.Add("transcode", transcode);
						dictParams.Add("unit", unit);
						dictParams.Add("rate", rate);
						dictParams.Add("updateUserName", m_sUserName);
						dictParams.Add("updatedatetime", Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")));
						dictParams.Add("rateid", rateid.ToString());
						dictParams.Add("id", id);
					}
					else
					{
						throw new RMAppException(Globalization.GetString("InvoiceDriver.DuplicateRateTableXml.ErrorSave", m_iClientId));
					}
										
					DbFactory.ExecuteScalar(ConnectString, SQL.ToString(), dictParams);
				}
			}
		}

		public bool DeleteTimeandExpense(XmlDocument p_objXmlIn)
		{
			XmlNode objXMLNode;
			string SQL;
			Dictionary<string, object> dictParams = new Dictionary<string, object>();

			try
			{
				if (p_objXmlIn != null)
				{
					objXMLNode = p_objXmlIn.SelectSingleNode("//TimeExpense/TableId");
					int clientid = Conversion.ConvertStrToInteger(objXMLNode.InnerText);
					if (clientid != 0)
					{						
						SQL = "DELETE FROM CUST_RATE WHERE RATE_TABLE_ID = ~clientid~";
						dictParams.Add("clientid", clientid.ToString());
						DbFactory.ExecuteScalar(ConnectString, SQL.ToString(), dictParams);
						SQL = "DELETE FROM CUST_RATE_DETAIL WHERE RATE_TABLE_ID = ~clientid~";
						DbFactory.ExecuteScalar(ConnectString, SQL.ToString(), dictParams);
					}
				}
				return true;
			}
			catch (Exception p_objException)
			{
				throw new RMAppException(Globalization.GetString("InvoiceDriver.DelRateTable.ErrorDelete", m_iClientId), p_objException);
			}
		}

		public bool DeleteRate(XmlDocument p_objXmlIn)
		{
			XmlNode objXMLNode;
			string SQL;
			Dictionary<string, object> dictParams = new Dictionary<string, object>();

			try
			{
				if (p_objXmlIn != null)
				{
					objXMLNode = p_objXmlIn.SelectSingleNode("//TimeExpense/RateId");
					int id = Conversion.ConvertStrToInteger(objXMLNode.InnerText);
					if (id != 0)
					{						
						SQL = "DELETE FROM CUST_RATE_DETAIL WHERE CUST_RATE_DETAIL_ROW_ID = ~id~";
						dictParams.Add("id", id.ToString());
						DbFactory.ExecuteScalar(ConnectString, SQL.ToString(), dictParams);
					}
				}
				return true;
			}
			catch (Exception p_objException)
			{
				throw new RMAppException(Globalization.GetString("InvoiceDriver.DelRateTable.ErrorDelete", m_iClientId), p_objException);
			}
		}
	}
}