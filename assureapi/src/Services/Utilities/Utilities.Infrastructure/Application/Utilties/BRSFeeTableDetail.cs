namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections.Generic; 
    using System.Data;
    using System.Text;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;
    using Conversion = Claims.Common.Conversion;
    using Utilities = Claims.Common.Utilities;

	/// <summary>
	///Purpose :   Shows the BRS Fee Table Detail form
	/// </summary>
	public class BRSFeeTableDetail : UtilitiesUIBase
	{
		/// <summary>
		/// ingenix/Medicode Table Type (CALC_TYPE)
		/// </summary>
		private const int idbUCR94 = 0;

		/// <summary>
		/// idbUCR95
		/// </summary>
		private const int idbUCR95 = 1;

		/// <summary>
		/// idbWC99
		/// </summary>
		private const int idbWC99 = 2;

		/// <summary>
		/// idbOPt
		/// </summary>
		private const int idbOPt = 3;

		/// <summary>
		/// idbHCPCS
		/// </summary>
		private const int idbHCPCS = 4;

		/// <summary>
		/// idbAnes
		/// </summary>
		private const int idbAnes = 7;

		/// <summary>
		/// idbDent
		/// </summary>
		private const int idbDent = 8;

		/// <summary>
		/// Caredata/Medirisk Table Type (CALC_TYPE)
		/// </summary>
		private const int idbOhio96 = 9;	

		/// <summary>
		/// 98,99 Caredata/Medirisk
		/// </summary>
		private const int idbOhio97 = 10;	

		/// <summary>
		/// Mirage custom
		/// </summary>
		private const int idbStAnth = 11;	

		/// <summary>
		/// Basic User Entered Schedule"
		/// </summary>
		private const int idbBasic = 12;	

		/// <summary>
		/// Workers' Compensation 2000" ingenix/Medicode Table Type
		/// </summary>
		private const int idbWC00 = 13;		

		/// <summary>
		/// Extended BRS Schedule
		/// </summary>
		private const int idbExtended = 14; 

		/// <summary>
		/// Free Entry Pharmacy" To allow Pharmacy Fee Entry without a Table
		/// </summary>
		private const int idbFreePharm = 15;

		/// <summary>
		/// Free Entry Hospital" To allow Hospital Fee Entry without a Table
		/// </summary>
		private const int idbFreeHosp = 16; 

		/// <summary>
		/// Generic Free Entry" To allow Fee Entry without a Table
		/// </summary>
		private const int idbFreeGeneric = 17;

		/// <summary>
		/// OWCP Fee schedule
		/// </summary>
        private const int idbOWCP = 19;   //Geeta MITS 17664

        int m_iClientId = 0;
		/// <summary>
		/// String Array database field mapping
		/// </summary>
		private string[,] arrFields = {
			{"RowId", "TABLE_ID"},
			{"UserTableName", "USER_TABLE_NAME"},
			{"TableType", "TABLE_TYPE"},
			{"DbType", "CALC_TYPE"},
			{"FeeSchedule", "ODBC_NAME"},
			{"StartDt", "START_DATE"},
			{"EndDt", "END_DATE"},
			{"state", "STATE"},
			{"priority", "PRIORITY"},
			{"UCRPerc", "UCR_PERCENTILES"},
			{"DefPerc", "DEFAULT_PERCENTILE"},
			{"EobFormName", "EOB_FORM"},
			{"EobCode", "EOB_CODE_FILE"},
			{"CalculationType","CALCULATION_TYPE"},
			{"TableId","TABLE_ID"},
			{"hdnTableType","TABLE_TYPE"}
			};

		/// <summary>
		/// String array for UCR
		/// </summary>
		private string[] arrUCR = 
			{
			"Standard(50,60,70,75,80,85,90,95)",
			"Expanded(25,30,40,50,60,70,80,90)",
			"Combined(25,30,40,50,60,70,75,80,85,90,95)"
			};

		/// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration localConfig;

		/// <summary>
		/// Connection String List property
		/// </summary>
		private ConnectionStrings connectionStrings;

		/// <summary>
		/// Default Constructor with Connection String
		/// </summary>
		/// <param name="p_sConnString">Connection String</param>
		public BRSFeeTableDetail(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
		{
			ConnectString = p_sConnString;
			localConfig = configJson;
			connectionStrings = ConnectionStringKeys;
			m_iClientId = p_iClientId;
			this.Initialize(); 
		}

		/// <summary>
		/// Initialize the properties
		/// </summary>
		new private void Initialize()
		{
			base.TableName = "FEE_TABLES";
			base.KeyField = "TABLE_ID";
			base.InitFields(arrFields);
			base.Initialize();
		}

		/// <summary>
		/// Get the data along with xml structure for the BRS Fee Table Detail form
		/// </summary>
		/// <param name="p_objXmlDocument">Input xmldocument with xml structure</param>
		/// <returns>Xml document with data and the UI structure</returns>
		public XmlDocument Get(XmlDocument p_objXmlDocument)
		{
			int iFeeTableId=0;
			int iEOBCodeId=0;
			string sValue="";

            StringBuilder strSQL = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
			XmlNode  objNode = null;
			XmlElement objNewElm = null;			
			DbReader objRdr=null;
			LocalCache objCache=null;
			int j = 0;
			try
			{
				XMLDoc = p_objXmlDocument;
				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='RowId']"); 
				if(objNode!=null)
					iFeeTableId = Conversion.ConvertStrToInteger(objNode.InnerText);  

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DbType']"); 
				if(objNode!=null)
				{
					if((((XmlElement)objNode).GetAttribute("value")!="") ||
						(((XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='FeeSchedule']")).GetAttribute("value")!=""))
					{
						FillODBCNames(p_objXmlDocument); 
						FeeScheduleChange(p_objXmlDocument);
						return p_objXmlDocument;
					}
				}
				if(iFeeTableId>0)
					base.Get();

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DbType']"); 
				objNewElm = p_objXmlDocument.CreateElement("option");
				objNewElm.SetAttribute("value", "-1");
				objNewElm.InnerText = " ";
				objNode.AppendChild(objNewElm);
                foreach (KeyValuePair<int, string> kvp in UTILITY.BRSDatabaseType)
                {
                    objNewElm = p_objXmlDocument.CreateElement("option");
                    objNewElm.SetAttribute("value", kvp.Key.ToString());
                    objNewElm.InnerText = kvp.Value;
                    objNode.AppendChild(objNewElm);
                }
                objCache = new LocalCache(ConnectString, m_iClientId, localConfig, connectionStrings);  
				iEOBCodeId = objCache.GetTableId("EOB_CODES");

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='EobCode']");
                strSQL.Append("SELECT SYSTEM_TABLE_NAME,TABLE_ID FROM GLOSSARY  ");
                strSQL.Append(string.Format(" WHERE RELATED_TABLE_ID = {0}", "~RELATED_TABLE_ID~"));

                dictParams.Add("RELATED_TABLE_ID", iEOBCodeId);

                objRdr = DbFactory.ExecuteReader(base.ConnectString, strSQL.ToString(), dictParams);
				while(objRdr.Read())
				{
					objNewElm = XMLDoc.CreateElement("option");
					objNewElm.SetAttribute("value", objRdr.GetInt32("TABLE_ID").ToString());
					objNewElm.InnerText = objRdr.GetString("SYSTEM_TABLE_NAME");
					objNode.AppendChild(objNewElm);
				}
				objRdr.Dispose();

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='UCRPerc']");
				sValue = objNode.InnerText;  

				objNewElm = XMLDoc.CreateElement("option");
				objNewElm.SetAttribute("value", "0");
				objNewElm.InnerText = "";
				objNode.AppendChild(objNewElm);

				for(int i = 0;i< arrUCR.GetLength(0);i++)
				{
					j = i + 1;
					objNewElm = XMLDoc.CreateElement("option");
					objNewElm.SetAttribute("value", j.ToString());
					objNewElm.InnerText = arrUCR[i];
					objNode.AppendChild(objNewElm);
				}
 
				FillODBCNames(p_objXmlDocument);
				return p_objXmlDocument;
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch(Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("BRSFeeTableDetail.Get.Err", m_iClientId), p_objEx); 
			}
			finally
			{
               	objNode = null;
				objNewElm = null;			
				if(objRdr!=null)
				{
					objRdr.Dispose();
				}
				if(objCache!=null)
				{
					objCache.Dispose();
				}
			}
		}

		/// <summary>
		/// Saves the data for Fee table detail
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document with data</param>
		/// <returns>Saved xml document</returns>
		public XmlDocument Save(XmlDocument p_objXmlDocument)
		{
			int iFeeTableId = 0;
			int iState=0;
			int iPriority=0;
			int iUCRPerc=0;
			int iDefPerc=0;			
			int iTableType=0;
			int iDbType=0;
			int iCalculationType=0;
			string sFeeSchedule="";
			string sStartDt="";
			string sEndDt="";
			string sUserTableName ="";
			string sEobFormName="";
			string sEobCode="";
			DbConnection objCon=null;
			DbTransaction objTran=null;
			DbCommand objCommand=null;
			XmlElement objElm=null;
			XmlNode objNode=null;
			DbReader objRdr=null;

            StringBuilder strSQL = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
			try
			{
				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='RowId']"); 
				if(objNode!=null)
					iFeeTableId = Conversion.ConvertStrToInteger(objNode.InnerText);

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='UserTableName']"); 
				if(objNode!=null)
					sUserTableName  = objNode.InnerText;

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='TableType']"); 
				if(objNode!=null)
					iTableType = Conversion.ConvertStrToInteger(((XmlElement)objNode).GetAttribute("value"));

				objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DbType']"); 
				if(objNode!=null)
					iDbType = Conversion.ConvertStrToInteger(objElm.GetAttribute("value"));

				objElm =  (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='FeeSchedule']"); 
				if(objNode!=null)
					sFeeSchedule = objElm.GetAttribute("value"); 

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='StartDt']"); 
				if(objNode!=null)
                {
                    XmlNode objNodeDTFormat = p_objXmlDocument.SelectSingleNode("//control[@name='hdLanguageCode']");
                    if(objNodeDTFormat != null)
                    {
                        sStartDt = Conversion.GetDate(Conversion.GetDateInServerFormat(objNode.InnerText, objNodeDTFormat.InnerText, m_iClientId, localConfig, connectionStrings));
                    }
                    else
                    {
                        sStartDt = Conversion.GetDate(objNode.InnerText);
                    }
                }
					

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='EndDt']"); 
				if(objNode!=null)
					sEndDt = Conversion.GetDate (objNode.InnerText);

				objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UCRPerc']"); 
				if(objElm!=null)
					iUCRPerc= Conversion.ConvertStrToInteger(objElm.GetAttribute("value"));

				objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DefPerc']"); 
				if(objElm!=null)
					iDefPerc = Conversion.ConvertStrToInteger(objElm.InnerText);   

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='EobFormName']"); 
				if(objNode!=null)
					sEobFormName = objNode.InnerText;

				objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='EobCode']"); 
				if(objNode!=null)
					sEobCode = objElm.GetAttribute("value");

				objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='state']"); 
				if(objNode!=null)
					iState = Conversion.ConvertStrToInteger(objElm.GetAttribute("codeid"));

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='iCalculationType']"); 
				if(objNode!=null)
					iCalculationType =  Conversion.ConvertStrToInteger(objNode.InnerText);

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='priority']"); 
				if(objNode!=null)
					iPriority =  Conversion.ConvertStrToInteger(objNode.InnerText);

				switch(iCalculationType)
				{
					case 0:
						break;
					case 4:
					switch(iUCRPerc)
					{
						case 15:
							iDefPerc= 98;
							break;
						case 16:
							iDefPerc=99;
							break;
						default:
							iDefPerc= (iUCRPerc * 5) + 25;
							break;
					}
						break;
					default:
						iDefPerc=0;
						break;
				}

				objCon = DbFactory.GetDbConnection(ConnectString);
				objCon.Open();	
				if(iFeeTableId==0)
				{
                    strSQL.Append("SELECT USER_TABLE_NAME FROM FEE_TABLES ");
                    strSQL.Append(string.Format(" WHERE USER_TABLE_NAME = {0}", "~USER_TABLE_NAME~"));

                    dictParams.Add("USER_TABLE_NAME", sUserTableName);

                    objRdr = DbFactory.ExecuteReader(base.ConnectString, strSQL.ToString(), dictParams);
					if(objRdr.Read())
					{
						throw new RMAppException(Globalization.GetString("BRSFeeTableDetail.Save.DupErr",m_iClientId));  
					}
					objRdr.Dispose();
				}
				if( sEndDt.Trim() == "" )
				{
					sEndDt = "00000000" ;
				}
				if(iFeeTableId==0)
                    iFeeTableId = Claims.Common.Utilities.GetNextUID(objCon, "FEE_TABLES", m_iClientId);

				objCommand=objCon.CreateCommand();
				objTran=objCon.BeginTransaction();
				objCommand.Transaction=objTran;
				objCommand.CommandType=CommandType.Text;
                strSQL = new StringBuilder();
                strSQL.Append(string.Format(" DELETE FROM FEE_TABLES WHERE TABLE_ID= {0} ", "~TABLE_ID~"));

                dictParams.Clear();
                dictParams.Add("TABLE_ID", iFeeTableId);

                objCommand.CommandText = strSQL.ToString();
                DbFactory.ExecuteNonQuery(objCommand, dictParams);
                strSQL = new StringBuilder();
                strSQL.Append("INSERT INTO FEE_TABLES (TABLE_ID,USER_TABLE_NAME,TABLE_TYPE,CALC_TYPE,");
                strSQL.Append(" ODBC_NAME,START_DATE,END_DATE,STATE,PRIORITY,UCR_PERCENTILES,DEFAULT_PERCENTILE,");
                strSQL.Append(" EOB_FORM,EOB_CODE_FILE) ");
                strSQL.Append(string.Format(" VALUES({0}, {1}, {2}, {3},", "~TABLE_ID~", "~USER_TABLE_NAME~", "~TABLE_TYPE~", "~CALC_TYPE~"));
                strSQL.Append(string.Format(" {0}, {1}, {2}, {3}, {4},", "~ODBC_NAME~", "~START_DATE~", "~END_DATE~", "~STATE~","~PRIORITY~"));
                strSQL.Append(string.Format(" {0}, {1}, {2}, {3})", "~UCR_PERCENTILES~", "~DEFAULT_PERCENTILE~", "~EOB_FORM~", "~EOB_CODE_FILE~"));

                dictParams.Clear();
                
                dictParams.Add("USER_TABLE_NAME", sUserTableName);
                dictParams.Add("TABLE_TYPE", iTableType);
                dictParams.Add("CALC_TYPE", iDbType);
                dictParams.Add("ODBC_NAME", sFeeSchedule);
                dictParams.Add("START_DATE", sStartDt);
                dictParams.Add("END_DATE", sEndDt);
                dictParams.Add("STATE", iState);
                dictParams.Add("PRIORITY", iPriority);
                dictParams.Add("UCR_PERCENTILES", iUCRPerc);
                dictParams.Add("DEFAULT_PERCENTILE", iDefPerc);
                dictParams.Add("EOB_FORM", sEobFormName);
                dictParams.Add("EOB_CODE_FILE", sEobCode);

                objCommand.CommandText = strSQL.ToString();
                DbFactory.ExecuteNonQuery(objCommand, dictParams);

				objTran.Commit();
				objCon.Dispose(); 
				return XMLDoc;
			}
			catch(Exception p_objEx)
			{
				if(objTran!=null)
					objTran.Rollback();
                throw new RMAppException(Globalization.GetString("BRSFeeTableDetail.Save.Err", m_iClientId), p_objEx); 
			}
			finally
			{
				if(objTran!=null)
				{
					objTran.Dispose(); 
				}
				if(objCon!=null)
				{
					objCon.Dispose(); 
				}
				objCommand =null;
				objNode = null;
				if(objRdr!=null)
				{
					objRdr.Dispose();
				}
                objElm = null;
                
			}
		}

		/// <summary>
		/// Fills the ODBC list
		/// </summary>
		/// <returns>filled in combo list</returns>
		public void FillODBCNames(XmlDocument p_objXmlDoc)
		{
			XmlNode objNode=null;
			DbReader objRdr=null;
			string sValue="";
			string sSQL="";
			XmlElement objNewElm=null;
			Dictionary<string, object> dictParams = new Dictionary<string, object>();

			try
			{
				objNode = p_objXmlDoc.SelectSingleNode("//control[@name='DbType']");  
				sValue = ((XmlElement)objNode).GetAttribute("value");

                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='FeeSchedule']"); 
				objNode.InnerText ="";

                if (sValue == "12")
                {
                    sSQL = "SELECT FEESCHD_NAME FROM BRS_FEESCHD ORDER BY FEESCHD_NAME";
                    objRdr = DbFactory.GetDbReader(base.ConnectString, sSQL);
                }
                else
                {
                    sSQL = string.Format("SELECT FEESCHD_NAME FROM BRS_FEESCHD WHERE CALC_TYPE = {0} ORDER BY FEESCHD_NAME", "~CALC_TYPE~");
                    dictParams.Add("CALC_TYPE", sValue);
                    objRdr = DbFactory.ExecuteReader(base.ConnectString, sSQL, dictParams);
                }

				while(objRdr.Read())
				{
					objNewElm = XMLDoc.CreateElement("option");
					objNewElm.SetAttribute("value", objRdr.GetString(0));
					objNewElm.InnerText = objRdr.GetString(0);
					objNode.AppendChild(objNewElm);
				}
			}
			catch(Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("BRSFeeTableDetail.FillODBCNames.Err", m_iClientId), p_objEx); 
			}
			finally
			{
				objNode=null;
				if(objRdr!=null)
				{
					objRdr.Dispose();
				}
			}
		}

		/// <summary>
			/// </summary>
		/// <returns>Changes Label</returns>
		private void FeeScheduleChange(XmlDocument p_objXmlDoc)
		{
			string sSQL="";
			XmlNode objNod=null;
			string sFeeSched="";
			DbReader objRdr=null;
			XmlElement objFile=null;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();

			try
			{
				sFeeSched = ((XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='FeeSchedule']")).GetAttribute("value") ; 
				objNod = p_objXmlDoc.SelectSingleNode("//control//option[@value='" + sFeeSched + "']");
				objFile = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='FileName']");
				if(objNod!=null)
				{
                    sSQL = string.Format("SELECT DB_PATH FROM BRS_FEESCHD WHERE FEESCHD_NAME = {0}","~FEESCHD_NAME~");

                    dictParams.Add("FEESCHD_NAME", objNod.InnerText);
                    objRdr = DbFactory.ExecuteReader(ConnectString, sSQL, dictParams);

					if(objRdr.Read())
					{
						objFile.InnerText=objRdr.GetString("DB_PATH");
						objFile.SetAttribute("title",objRdr.GetString("DB_PATH"));
					}
				}
			}
			catch(Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("BRSFeeTableDetail.FeeScheduleChange.Err", m_iClientId), p_objEx); 
			}
			finally
			{
				if(objRdr!=null)
				{
					objRdr.Dispose();
				}
				objNod=null;
				objFile=null;
			}
		}
	}
}