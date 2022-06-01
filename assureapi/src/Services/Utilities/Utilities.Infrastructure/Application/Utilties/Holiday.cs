using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Common; 
using Claims.ExceptionTypes; 
using Claims.Db;
using Claims.Security;
using Claims.Models;
using System.Text;
using System.Collections.Generic;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   Holiday form
	/// </summary>
	public class Holiday:UtilitiesUIBase  
	{
		/// <summary>
		/// Database fields mapping string array
		/// </summary>
		private readonly string[,] arrFields = {
			{"RowId", "HOL_DATE"},
			{"Date", "HOL_DATE"},
			{"Desc", "DESCRIPTION"},
			{"Org", "ORG_EID"}
		};
        private readonly int m_iClientId = 0;

		/// <summary>
		/// Default constructor with connection string
		/// </summary>
		/// <param name="p_sConnString">Connection String</param>
		public Holiday(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
		{
			ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
			this.Initialize(); 
		}

        public Holiday(UserLogin p_oUserLogin)
            : base(p_oUserLogin, p_oUserLogin.objRiskmasterDatabase.ConnectionString, p_oUserLogin.ClientId, p_oUserLogin.Configuration, p_oUserLogin.ConnectionStrings) 
        {
            ConnectString = p_oUserLogin.objRiskmasterDatabase.ConnectionString;
            m_iClientId = p_oUserLogin.ClientId;
			this.Initialize();
        }

		
		/// <summary>
		/// Initialize the variables and properties
		/// </summary>
		new private void Initialize()
		{
			TableName = "SYS_HOLIDAYS";
			KeyField = "HOL_DATE";
			base.InitFields(arrFields);
			base.Initialize();
		}
		
		
		/// <summary>
		/// Ge the structure for a new record
		/// </summary>
		/// <param name="p_objXMLDocument">XML Doc</param>
		/// <returns>Xmldocument with structure</returns>
		public XmlDocument New(XmlDocument p_objXMLDocument)
		{
			try
			{
				return p_objXMLDocument; 
			}
			catch(Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("Holiday.New.Err",m_iClientId),p_objEx);
			}
		}

		
		/// <summary>
		/// Get the data for a particular id
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document</param>
		/// <returns>xml data and structure</returns>
		public XmlDocument Get(XmlDocument p_objXmlDocument)
		{
			XmlElement objElm;
			try
			{
				XMLDoc = p_objXmlDocument;
				objElm=(XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Org']");
				if(objElm!=null && objElm.GetAttribute("orgid") != "")
				{
					base.WhereClause = " ORG_EID=" + objElm.GetAttribute("orgid");
				}
				base.Get();
				objElm=(XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Org']");
				if(objElm!=null)
				{
					objElm.SetAttribute("currentid",objElm.GetAttribute("orgid"));  
                    p_objXmlDocument.SelectSingleNode("//control[@name='Org_orglist']").InnerText= objElm.GetAttribute("orgid");
				}
				return p_objXmlDocument;
			}
			catch(Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("Holiday.Get.Err",m_iClientId),p_objEx);
			}
		}

		
		/// <summary>
		/// Deletes a particular record
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document</param>
		/// <returns>next record if any</returns>
		public XmlDocument Delete(XmlDocument p_objXmlDocument)
		{
			XmlElement objElm;
			StringBuilder sql = new StringBuilder();
			string date = string.Empty;
			string orgId = string.Empty;
			try
			{
				XMLDoc = p_objXmlDocument;
				objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Date']");
				if (objElm != null)
				{
					date = objElm.GetAttribute("codeid");
				}

				objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Org']");
				if (objElm != null)
				{
					orgId = objElm.InnerText;
				}
				sql.Append("DELETE FROM SYS_HOLIDAYS WHERE HOL_DATE = ~holdate~ AND ORG_EID = ~orgId~ ");
				this.dictParams.Add("holdate", date);
				this.dictParams.Add("orgId", orgId);
				DbFactory.ExecuteScalar(ConnectString, sql.ToString(), this.dictParams);
				this.dictParams.Clear();
				return XMLDoc;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("Holiday.Delete.Err", m_iClientId), p_objEx);
			}
		}

		
		/// <summary>
		/// Saves the current record
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document with data to save it</param>
		/// <returns>Saved data alogn with its xml structure</returns>
		public XmlDocument Save(XmlDocument p_objXmlDocument)
		{
			string[] arrId;
			string sRowId="";
			string sOrgId;
			string sDesc="";
			string sDate="";
            string initialOrgId = "";
            XmlElement objElm;			
            
			try
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                if (objElm != null)
                    sRowId = Conversion.GetDate(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Date']");
				if (objElm != null)
					sDate = objElm.InnerText;

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Desc']");
                if (objElm != null)
                {
                    sDesc = objElm.InnerText;
                    sDesc = sDesc.Replace("'", "''");

                }
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Org']");
                if (objElm != null)
                    sOrgId = objElm.GetAttribute("codeid");

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Initialorgid']");
				if (objElm != null)
					initialOrgId = objElm.InnerText;

				arrId = p_objXmlDocument.SelectSingleNode("//control[@name='Org_orglist']").InnerText.Split('|');
                
                SaveHoliday(arrId, sRowId, sDesc, sDate, initialOrgId);
                return XMLDoc;
            }
			catch (RMAppException)
			{
				throw;
			}

			catch (Exception p_objEx)
            {                
				throw new RMAppException(Globalization.GetString("Holiday.Save.Err",m_iClientId), p_objEx);
            }
        }

        private void SaveHoliday(string[] arrId, string sRowId, string sDesc, string sDate, string initialOrgId)
        {
            string sSQL;
            Dictionary<string, object> parms = new Dictionary<string, object>();
            DbConnection objConn = null;
            DbReader objReader;
            try
            {
                objConn = DbFactory.GetDbConnection(ConnectString);
                objConn.Open();
                if (string.IsNullOrEmpty(sRowId))
                {
					for (int iCtr = 0; iCtr < arrId.Length; iCtr++)
					{
						sSQL = "SELECT * FROM SYS_HOLIDAYS WHERE HOL_DATE= ~HOL_DATE~ AND ORG_EID =~ARR_ID~";
						parms.Add("HOL_DATE", sDate);
						parms.Add("ARR_ID", arrId[iCtr]);
						using (objReader = DbFactory.ExecuteReader(ConnectString, sSQL, parms))
						{
							if (objReader.Read())
							{
								throw new RMAppException(Globalization.GetString("Holiday.Record.Exist", m_iClientId));
							}
						}
						parms.Clear();
					}
                }
				
				SaveHolidayRecord(arrId, sRowId, sDesc, sDate, initialOrgId);
			}

			catch (RMAppException)
			{
				throw;
			}

			catch (Exception p_objEx)
			{
				
			   throw new RMAppException(Globalization.GetString("Holiday.Save.Err", m_iClientId), p_objEx);
			}
			finally
			{
				if (objConn != null)
				{
					objConn.Dispose();					
				}
			}
        }

		private void SaveHolidayRecord(string[] arrId, string sRowId, string sDesc, string sDate, string initialOrgId)
        {
			string sSQL;
			DbReader objReader;
			try
			{
				if (sRowId != "")
				{
					for (int iCtr = 0; iCtr < arrId.Length; iCtr++)
					{
						if (initialOrgId != arrId[iCtr])
						{
							sSQL = "SELECT * FROM SYS_HOLIDAYS WHERE HOL_DATE = ~HOL_DATE~ AND ORG_EID =~ARR_ID~";
							this.dictParams.Clear();
							this.dictParams.Add("HOL_DATE", sDate);
							this.dictParams.Add("ARR_ID", arrId[iCtr]);
							using (objReader = DbFactory.ExecuteReader(ConnectString, sSQL.ToString(), this.dictParams))
							{
								if (objReader.Read())
								{
									throw new RMAppException(Globalization.GetString("Holiday.Record.Exist", m_iClientId));
								}

							}
						}
					}
					sSQL = "DELETE FROM SYS_HOLIDAYS WHERE HOL_DATE= ~ROW_ID~ AND ORG_EID= ~ORG_EID~";
					this.dictParams.Clear();
					this.dictParams.Add("ROW_ID", sRowId);
					this.dictParams.Add("ORG_EID", initialOrgId);
					DbFactory.ExecuteScalar(ConnectString, sSQL, this.dictParams);
				}
				for (int iCtr = 0; iCtr < arrId.Length; iCtr++)
				{
					if (arrId[iCtr] != "")
					{
						sSQL = "INSERT INTO SYS_HOLIDAYS VALUES(~HOL_DATE~,~DESCRIPTION~,~ARR_ID~)";
						this.dictParams.Clear();
						this.dictParams.Add("HOL_DATE", sDate);
						this.dictParams.Add("DESCRIPTION", sDesc);
						this.dictParams.Add("ARR_ID", arrId[iCtr]);
						DbFactory.ExecuteScalar(ConnectString, sSQL, this.dictParams);
					}
				}
			}
			catch (RMAppException)
			{
				throw;
			}

			catch (Exception p_objEx)
			{

				throw new RMAppException(Globalization.GetString("Holiday.Save.Err", m_iClientId), p_objEx);
			}
		}
    }
}