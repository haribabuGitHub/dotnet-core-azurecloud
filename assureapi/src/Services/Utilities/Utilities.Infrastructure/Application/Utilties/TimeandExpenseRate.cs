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

namespace Utilities.Infrastructure.Application.Utilties
{
	public class TimeandExpenseRate : UtilitiesUIListBase
	{
		private readonly string m_sUserName;

		private readonly int m_iClientId = 0;

		private XmlDocument m_objXmlDocument = null;

		public TimeandExpenseRate(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
		{
			m_sUserName = p_UserLogin.LoginName;
			ConnectString = p_sConnString;
			m_iClientId = p_iClientId;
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
				throw new RMAppException(Globalization.GetString("TimeExpenseAdaptor.Get.Error", m_iClientId), p_objException);
			}
		}

		private XmlDocument GetXML()
		{
			string sSQL;
			DbConnection objConn;
			XmlDocument objXMLDoc;
			XmlElement objXMLElement;
			XmlNode objXMLNode;
			DbReader objReader;

			try
			{
				objConn = DbFactory.GetDbConnection(ConnectString);
				objConn.Open();
				sSQL = "SELECT RATE_TABLE_ID,TABLE_NAME,CUSTOMER_EID,CUST_RATE.EFFECTIVE_DATE,CUST_RATE.EXPIRATION_DATE,FIRST_NAME," +
						   "LAST_NAME FROM CUST_RATE,ENTITY WHERE CUSTOMER_EID=ENTITY_ID ORDER BY TABLE_NAME";
				objReader = objConn.ExecuteReader(sSQL);
				objXMLDoc = m_objXmlDocument;
				objXMLNode = objXMLDoc.SelectSingleNode("TandE");

				if (objReader != null)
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
						objXMLElement.SetAttribute("custname", objReader["LAST_NAME"].ToString() + (objReader["FIRST_NAME"].ToString() == "" ? "" : ("," + objReader["FIRST_NAME"].ToString())));
						objXMLNode.AppendChild(objXMLElement);
					}
					objReader.Close();
				}
				objConn.Close();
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
			finally
			{
				objXDoc = null;
				objXMLElement = null;
			}
		}

		public XmlDocument GetRateXml(XmlDocument p_objXmlIn, UserLogin userLogin)
		{
			DbConnection objconn;
			DbConnection Constr;
			string sSQL;
			XmlNode objXMLNode;
			DbReader objReader;
			XmlElement objXMLElement;

			XMLDoc = p_objXmlIn;
			string clientid = (XMLDoc.SelectSingleNode("//rateTable/@id")).InnerText;
			objconn = DbFactory.GetDbConnection(ConnectString);
			objconn.Open();
			sSQL = "SELECT CUST_RATE_DETAIL_ROW_ID,RATE_TABLE_ID,TRANS_TYPE_CODE,UNIT,RATE FROM CUST_RATE_DETAIL WHERE RATE_TABLE_ID = " + clientid;
			objReader = objconn.ExecuteReader(sSQL);
			objXMLNode = XMLDoc.SelectSingleNode("//rateTable");

			if (objReader != null)
			{
				while (objReader.Read())
				{
					objXMLElement = (XmlElement)XMLDoc.ImportNode(GetNewElement("option"), false);
					objXMLElement.SetAttribute("id", objReader["CUST_RATE_DETAIL_ROW_ID"].ToString());
					string code = objReader["TRANS_TYPE_CODE"].ToString();
					objXMLElement.SetAttribute("transcode", code);
					Constr = DbFactory.GetDbConnection(ConnectString);
					Constr.Open();
					string sql = "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID = " + code;
					string sSql = "SELECT SHORT_CODE FROM CODES_TEXT WHERE CODE_ID = " + code;
					string codedesc = Convert.ToString(Constr.ExecuteScalar(sql));
					string shortcode = Convert.ToString(Constr.ExecuteScalar(sSql));
					Constr.Close();
					objXMLElement.SetAttribute("transType", shortcode + " " + codedesc);
					objXMLElement.SetAttribute("rate", objReader["RATE"].ToString());
					objXMLElement.SetAttribute("unit", objReader["UNIT"].ToString());
					objXMLNode.AppendChild(objXMLElement);
				}
			}
			objconn.Close();
			return XMLDoc;
		}

		public bool SaveTimeandExpenseXml(XmlDocument p_objXmlIn, UserLogin userLogin)
		{
			XmlNode objXMLNode;
			DbConnection objConn;
			string SQL;

			try
			{
				if (p_objXmlIn != null)
				{
					objXMLNode = p_objXmlIn.SelectSingleNode("//TableId");
					int rateid = Conversion.ConvertStrToInteger(objXMLNode.InnerText);
					objXMLNode = p_objXmlIn.SelectSingleNode("//control[@name='rtname']/@value");
					string ratetable = objXMLNode.InnerText;
					objXMLNode = p_objXmlIn.SelectSingleNode("//control[@name='customer']/@value");
					int clientid = Conversion.ConvertStrToInteger(objXMLNode.InnerText);
					objXMLNode = p_objXmlIn.SelectSingleNode("//control[@name='efdate']/@value");
					int effdate = Conversion.ConvertStrToInteger(objXMLNode.InnerText);
					objXMLNode = p_objXmlIn.SelectSingleNode("//control[@name='exdate']/@value");
					int expdate = Conversion.ConvertStrToInteger(objXMLNode.InnerText);

					SQL = "SELECT COUNT(*) FROM CUST_RATE WHERE TABLE_NAME ='" + ratetable + "' AND CUSTOMER_EID = " + clientid + " AND EFFECTIVE_DATE = " + effdate + " AND EXPIRATION_DATE = " + expdate;
					objConn = DbFactory.GetDbConnection(ConnectString);
					objConn.Open();
					int Count = Convert.ToInt32(objConn.ExecuteScalar(SQL));
					if (Count == 0 && rateid == 0)
					{
						rateid = Claims.Common.Utilities.GetNextUID(ConnectString, "CUST_RATE", m_iClientId);
						SQL = "INSERT INTO CUST_RATE(RATE_TABLE_ID,TABLE_NAME,CUSTOMER_EID,EFFECTIVE_DATE,EXPIRATION_DATE,ADDED_BY_USER,UPDATED_BY_USER,DTTM_RCD_ADDED,DTTM_RCD_LAST_UPD) VALUES" +
							"(" + rateid + ",'" + ratetable + "'," + clientid + "," + effdate + "," + expdate + ",'" + m_sUserName + "','" + m_sUserName + "','" + Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")) + "','" + Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")) + "')";
						objConn.ExecuteNonQuery(SQL);
					}
					else if (rateid != 0)
					{
						SQL = "UPDATE CUST_RATE SET TABLE_NAME = '" + ratetable + "', CUSTOMER_EID = " + clientid + ", EFFECTIVE_DATE = " + effdate + ", EXPIRATION_DATE = " + expdate + ", UPDATED_BY_USER = '" + m_sUserName + "', DTTM_RCD_LAST_UPD = '" + Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")) + "' WHERE RATE_TABLE_ID = " + rateid;
						objConn.ExecuteNonQuery(SQL);
					}
					else
					{
						throw new RMAppException(Globalization.GetString("InvoiceDriver.SaveRateTableXml.ErrorSave", m_iClientId));
					}
					objConn.Close();
				}
				return true;
			}
			catch (Exception p_objException)
			{
				throw new RMAppException(Globalization.GetString("InvoiceDriver.SaveRateTableXml.ErrorSave", m_iClientId), p_objException);
			}
		}

		public bool SaveRatedetailXml(XmlDocument p_objXmlIn, UserLogin userLogin)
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

		public bool UpdateRateXml(XmlDocument p_objXmlIn, UserLogin userLogin)
		{
			XmlNode objXMLNode;
			DbConnection objConn;
			string SQL;

			try
			{
				if (p_objXmlIn != null)
				{
					objXMLNode = p_objXmlIn.SelectSingleNode("//TableId");
					int rateid = Conversion.ConvertStrToInteger(objXMLNode.InnerText);
					objConn = DbFactory.GetDbConnection(ConnectString);
					objConn.Open();

					if (p_objXmlIn.SelectSingleNode("//option") != null)
					{
						foreach (XmlNode objListHead in p_objXmlIn.SelectNodes("//option"))
						{
							XmlNode xmlrate = objListHead.SelectSingleNode("@rate");
							int rate = Conversion.ConvertStrToInteger(xmlrate.InnerText);
							XmlNode xmlunit = objListHead.SelectSingleNode("@unit");
							string unit = xmlunit.InnerText;
							XmlNode xmltranscode = objListHead.SelectSingleNode("@transcode");
							int transcode = Conversion.ConvertStrToInteger(xmltranscode.InnerText);
							SQL = "UPDATE CUST_RATE_DETAIL SET TRANS_TYPE_CODE=" + transcode + ",UNIT=" + unit + ",RATE=" + rate + ", UPDATED_BY_USER = '" + m_sUserName + "', DTTM_RCD_LAST_UPD = '" + Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")) + "' WHERE CUST_RATE_DETAIL_ROW_ID=" + rateid;
							objConn.ExecuteNonQuery(SQL);
						}
					}
					objConn.Close();
				}
			}
			catch (Exception p_objException)
			{
				throw new RMAppException(Globalization.GetString("InvoiceDriver.SaveRateTableXml.ErrorSave", m_iClientId), p_objException);
			}

			return true;
		}

		public void OptionsXML(XmlDocument p_objXmlIn, int rateid)
		{
			DbConnection objConn;
			string SQL;

			if (p_objXmlIn.SelectSingleNode("//option") != null)
			{
				foreach (XmlNode objListHead in p_objXmlIn.SelectNodes("//option"))
				{
					XmlNode xmlrate = objListHead.SelectSingleNode("@rate");
					int rate = Conversion.ConvertStrToInteger(xmlrate.InnerText);
					XmlNode xmlunit = objListHead.SelectSingleNode("@unit");
					string unit = xmlunit.InnerText;
					XmlNode xmltranscode = objListHead.SelectSingleNode("@transcode");
					int transcode = Conversion.ConvertStrToInteger(xmltranscode.InnerText);
					XmlNode xmlId = objListHead.SelectSingleNode("@id");
					string id = xmlId.InnerText;
					SQL = "SELECT COUNT(*) FROM CUST_RATE_DETAIL WHERE RATE_TABLE_ID = " + rateid + " AND TRANS_TYPE_CODE = " + transcode + " AND UNIT = '" + unit + "' AND RATE = " + rate;
					objConn = DbFactory.GetDbConnection(ConnectString);
					objConn.Open();
					int count = Convert.ToInt32(objConn.ExecuteScalar(SQL));
					if (count == 0 && id == "")
					{
						int iNextId = Claims.Common.Utilities.GetNextUID(ConnectString, "CUST_RATE_DETAIL", m_iClientId);
						SQL = "INSERT INTO CUST_RATE_DETAIL(RATE_TABLE_ID,TRANS_TYPE_CODE,UNIT,RATE,ADDED_BY_USER,UPDATED_BY_USER,DTTM_RCD_ADDED,DTTM_RCD_LAST_UPD,CUST_RATE_DETAIL_ROW_ID) VALUES" +
							"(" + rateid + "," + transcode + ",'" + unit + "'," + rate + ",'" + m_sUserName + "','" + m_sUserName + "','" + Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")) + "','" + Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")) + "'," + iNextId + ")";
						objConn.ExecuteNonQuery(SQL);
					}
					else if (id != "")
					{
						string sql = "UPDATE CUST_RATE_DETAIL SET TRANS_TYPE_CODE = " + transcode + ", UNIT = '" + unit + "', RATE = " + rate + ", UPDATED_BY_USER = '" + m_sUserName + "', DTTM_RCD_LAST_UPD = '" + Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")) + "' WHERE RATE_TABLE_ID = " + rateid + " AND CUST_RATE_DETAIL_ROW_ID = " + id;
						objConn.ExecuteNonQuery(sql);
					}
					else
					{
						throw new RMAppException(Globalization.GetString("InvoiceDriver.SaveRateTableXml.ErrorSave", m_iClientId));
					}
					objConn.Close();
				}
			}
		}

		public bool DeleteTimeandExpense(XmlDocument p_objXmlIn, UserLogin userLogin)
		{
			XmlNode objXMLNode;
			DbConnection objConn;
			string SQL;

			try
			{
				if (p_objXmlIn != null)
				{
					objXMLNode = p_objXmlIn.SelectSingleNode("//TimeExpense/TableId");
					int clientid = Conversion.ConvertStrToInteger(objXMLNode.InnerText);
					if (clientid != 0)
					{
						objConn = DbFactory.GetDbConnection(ConnectString);
						objConn.Open();
						SQL = "DELETE FROM CUST_RATE WHERE RATE_TABLE_ID = " + clientid;
						objConn.ExecuteNonQuery(SQL);
						SQL = "DELETE FROM CUST_RATE_DETAIL WHERE RATE_TABLE_ID = " + clientid;
						objConn.ExecuteNonQuery(SQL);
						objConn.Close();
					}
				}
				return true;
			}
			catch (Exception p_objException)
			{
				throw new RMAppException(Globalization.GetString("InvoiceDriver.SaveRateTableXml.ErrorSave", m_iClientId), p_objException);
			}
		}

		public bool DeleteRate(XmlDocument p_objXmlIn, UserLogin userLogin)
		{
			XmlNode objXMLNode;
			DbConnection objConn;
			string SQL;

			try
			{
				if (p_objXmlIn != null)
				{
					objXMLNode = p_objXmlIn.SelectSingleNode("//TimeExpense/RateId");
					int id = Conversion.ConvertStrToInteger(objXMLNode.InnerText);
					if (id != 0)
					{
						objConn = DbFactory.GetDbConnection(ConnectString);
						objConn.Open();
						SQL = "DELETE FROM CUST_RATE_DETAIL WHERE CUST_RATE_DETAIL_ROW_ID = " + id;
						objConn.ExecuteNonQuery(SQL);
						objConn.Close();
					}
				}
				return true;
			}
			catch (Exception p_objException)
			{
				throw new RMAppException(Globalization.GetString("InvoiceDriver.SaveRateTableXml.ErrorSave", m_iClientId), p_objException);
			}
		}
	}
}