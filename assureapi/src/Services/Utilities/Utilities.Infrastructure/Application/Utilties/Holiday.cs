using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Common; 
using Claims.ExceptionTypes; 
using Claims.Db;
using Claims.Security;
using Claims.Models;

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
        readonly UserLogin m_oUserlogin = null;

		/// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration localConfig;

		/// <summary>
		/// Connection String List property
		/// </summary>
		private readonly ConnectionStrings connectionStrings;

		
		/// <summary>
		/// Default constructor with connection string
		/// </summary>
		/// <param name="p_sConnString">Connection String</param>
		public Holiday(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
		{
			ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
			localConfig = configJson;
			connectionStrings = ConnectionStringKeys;
			this.Initialize(); 
		}

        public Holiday(UserLogin p_oUserLogin, string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_oUserLogin, p_sConnString, p_iClientId, configJson, ConnectionStringKeys) 
        {
            m_oUserlogin = p_oUserLogin; 
            ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
			localConfig = configJson;
			connectionStrings = ConnectionStringKeys;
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
			finally
			{
				objElm=null;
			}

		}

		
		/// <summary>
		/// Deletes a particular record
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document</param>
		/// <returns>next record if any</returns>
		public XmlDocument Delete(XmlDocument p_objXmlDocument)
		{		
			XmlElement objElm =null;
				try
				{
					XMLDoc = p_objXmlDocument;
					objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Org']");
					if(objElm!=null)
					{
						base.WhereClause = "ORG_EID=" + objElm.InnerText; 
					}
					base.Delete();
					return XMLDoc;
				}
				catch(Exception p_objEx)
				{
					throw new RMAppException(Globalization.GetString("Holiday.Delete.Err",m_iClientId),p_objEx);
				}
				finally
				{
					objElm=null;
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
			string sOrgId="";
			string sDesc="";
			string sDate="";		         
			string sCurrentId="";
			XmlElement objElm=null;			
            
			try
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                if (objElm != null)
                    sRowId = Conversion.GetDate(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Date']");
                if (objElm != null)

                    sDate = Conversion.GetDate(Conversion.GetDateInServerFormat((objElm.InnerText), m_oUserlogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings));

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Desc']");
                if (objElm != null)
                {
                    sDesc = objElm.InnerText;
                    sDesc = sDesc.Replace("'", "''");

                }
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Org']");
                if (objElm != null)
                    sOrgId = objElm.GetAttribute("codeid");

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Org']");
                if (objElm != null)
                    sCurrentId = objElm.GetAttribute("currentid");

                arrId = p_objXmlDocument.SelectSingleNode("//control[@name='Org_orglist']").InnerText.Split('|');
                
                SaveHoliday(arrId, sRowId, sDesc, sDate, sCurrentId);
                return XMLDoc;
            }
            catch (Exception p_objEx)
            {                
				throw new RMAppException(Globalization.GetString("Holiday.Save.Err",m_iClientId), p_objEx);
            }
		}

        private void SaveHoliday(string[] arrId, string sRowId, string sDesc, string sDate, string sCurrentId)
        {
			string sSQL = "";
			int iCounter = 0;
			DbConnection objConn = null;
			Claims.Db.DbReader objReader;
			try
            {
				objConn = DbFactory.GetDbConnection(ConnectString);
				objConn.Open();
				if (string.IsNullOrEmpty(sRowId))
				{
					sSQL = "SELECT * FROM SYS_HOLIDAYS WHERE HOL_DATE='" + sDate + "'";
					objReader = objConn.ExecuteReader(sSQL);
					while (objReader.Read())
					{
						iCounter = 1;
					}
					objReader.Close();
					sSQL = "DELETE FROM SYS_HOLIDAYS WHERE HOL_DATE='" + sRowId + "' AND ORG_EID=" + sCurrentId;
					objConn.ExecuteNonQuery(sSQL);
				}

				for (int iCtr = 0; iCtr < arrId.Length; iCtr++)
				{
					if (arrId[iCtr] != "")
					{
						sSQL = "INSERT INTO SYS_HOLIDAYS VALUES('" + sDate + "','" + sDesc + "'," + arrId[iCtr] + ")";
						objConn.ExecuteNonQuery(sSQL);
					}
				}
			}
			catch (Exception p_objEx)
			{
				if (iCounter != 0)
				{
					throw new RMAppException(Globalization.GetString("Holiday.Record.Exist", m_iClientId), p_objEx);
				}
				else
				{
					throw new RMAppException(Globalization.GetString("Holiday.Save.Err", m_iClientId), p_objEx);
				}
			}
			finally
			{
				if (objConn != null)
				{
					objConn.Dispose();
					objConn = null;
				}
			}
        }
    }
}