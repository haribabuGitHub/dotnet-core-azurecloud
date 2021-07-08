using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Common;
using Claims.Models;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   BRS CPT Extended Code Details Form 
	/// </summary>
	public class BrscptExtendedCodeDetails:UtilitiesUIBase 
	{
		/// <summary>
		/// String array for database fields mapping
		/// </summary>
		readonly string[,] arrFields = {
			{"RowId", "CPT"},
			{"CPTCode", "CPT"},
			{"CodeDesc", "CPT_DESC"},
			{"Amount", "AMOUNT"},
			{"ProfComp", "PROF_COMPONENT"},
			{"FollowUp", "FOLLUP"},
			{"Strrd", "STARRED"},
			{"AsstAtSurgery", "ASSISTSURG"},
			{"AnsthValUnit", "ANESTHESIA_VU"},
			{"AnsthByRep", "ANES_BR"},
			{"ByRep", "BYREPORT"},
			{"AnsthNotAppl", "ANES_NA"},
			{"TableId", "TABLE_ID"}
			};

        readonly int m_iClientId = 0;

		/// <summary>
		/// Default constructor
		/// </summary>
		/// <param name="p_sConnString">Connection string parameter</param>
		public BrscptExtendedCodeDetails(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
		{
            m_iClientId = p_iClientId;
			ConnectString = p_sConnString;
			this.Initialize(); 
		}
		
		/// <summary>
		/// Initialize variables and properties
		/// </summary>
		new private void Initialize()
		{
			TableName = "WRCMP_CPT";
			KeyField = "CPT";
			base.InitFields(arrFields);
			base.Initialize();
		}		

		/// <summary>
		/// Gets the CPT Codes details
		/// </summary>
		/// <param name="p_objXmlDocument">Input Xml document for structure</param>
		/// <returns>Xml document with data</returns>
		public XmlDocument Get(XmlDocument p_objXmlDocument)
		{
			XmlNode objNode;
			XMLDoc = p_objXmlDocument;
			objNode = p_objXmlDocument.SelectSingleNode("//control[@name='TableId']");
			if(objNode!=null)
                base.WhereClause = "TABLE_ID=" + objNode.InnerText; 
			base.Get();
			return XMLDoc; 
		}

		/// <summary>
		/// Saves the data for the form
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document with data and structure</param>
		/// <returns>xml document with saved data</returns>
		public XmlDocument Save(XmlDocument p_objXmlDocument)
		{
			int iTableId;
			string sCPT;
			string sSQL="";
			XmlNode objNode;
			DbReader objRdr=null;
			string sCodeDesc;
			double dAmount;
			double dProfComp;
			int iFollowUp;
			string sStrrd;
			string sAsstAtSurgery;
			double dAnsthValUnit;
			string sAnsthByRep;
			string sByRep;
			string sAnsthNotAppl;
			DbConnection objCn=null;
			try
			{
				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='TableId']");
				iTableId = Conversion.ConvertStrToInteger(GetNodetext(objNode));   
				
				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='CPTCode']");
				sCPT = GetNodetext(objNode);

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='CodeDesc']");
				sCodeDesc = GetNodetext(objNode);

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='Amount']");
				dAmount = Conversion.ConvertStrToDouble(GetNodetext(objNode));

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='ProfComp']");
				dProfComp = Conversion.ConvertStrToDouble(GetNodetext(objNode));

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='FollowUp']");
				iFollowUp  = Conversion.ConvertStrToInteger(GetNodetext(objNode));

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='Strrd']");
				sStrrd = GetNodetext(objNode);

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='AsstAtSurgery']");
				sAsstAtSurgery = GetNodetext(objNode);

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='AnsthValUnit']");
				dAnsthValUnit  = Conversion.ConvertStrToDouble(GetNodetext(objNode));

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='AnsthByRep']");
				sAnsthByRep = GetNodetext(objNode);

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='ByRep']");
				sByRep = GetNodetext(objNode);

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='AnsthNotAppl']");
				sAnsthNotAppl = GetNodetext(objNode);


				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
				if(objNode!=null)
				{
					if(GetNodetext(objNode) == "")
					{
						objRdr=DbFactory.GetDbReader(ConnectString,"SELECT * FROM WRCMP_CPT WHERE TABLE_ID=" +
								iTableId + " AND CPT='" + sCPT + "'");
						if(objRdr.Read())
						{
                            throw new RMAppException(Globalization.GetString("BRSCPTExtendedCodeDetails.Save.DupErr", m_iClientId));  
						}  
						sSQL = "INSERT INTO WRCMP_CPT(TABLE_ID,CPT,CPT_DESC,AMOUNT,PROF_COMPONENT,FOLLUP,STARRED,ASSISTSURG,ANESTHESIA_VU,ANES_BR,BYREPORT,ANES_NA) " + 
							"VALUES( " + iTableId + ",'" + sCPT + "','" + sCodeDesc + "'," + dAmount  + "," + dProfComp + "," + iFollowUp  + ",'" + sStrrd + "','" + sAsstAtSurgery + "'," + 
							dAnsthValUnit  + ",'" + sAnsthByRep + "','" + sByRep + "','" + sAnsthNotAppl + "')" ;
					}
					else
						sSQL = "UPDATE WRCMP_CPT SET CPT_DESC='" + sCodeDesc + "', AMOUNT=" + dAmount + ", PROF_COMPONENT=" + dProfComp +
								", FOLLUP= " + iFollowUp  + ",STARRED='" + sStrrd +  "',ASSISTSURG='" + sAsstAtSurgery + "',ANESTHESIA_VU='" +
							dAnsthValUnit + "',ANES_BR='" + sAnsthByRep + "',BYREPORT='" + sByRep + "',ANES_NA='" + sAnsthNotAppl + "' WHERE" +
							" TABLE_ID=" + iTableId + " AND CPT='" + sCPT + "'" ;
				}
				
				objCn= DbFactory.GetDbConnection(ConnectString);
				objCn.Open();
				objCn.ExecuteNonQuery(sSQL); 
				return p_objXmlDocument;
			}
			catch(RMAppException p_objEx)
			{
				RMAppException p_objEx1 = p_objEx;
				throw p_objEx1;
			}
			catch(Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("BRSCPTExtendedCodeDetails.Save.Err", m_iClientId), p_objEx);
			}
			finally
			{
                if (objRdr != null)
                {
                    objRdr.Dispose();
                }
				if(objCn!=null)
				{
					objCn.Dispose();
				}
			}
		}
		/// <summary>
		/// Get the structure for a new record.
		/// </summary>
		/// <param name="p_objXMLDocument">XML Doc</param>
		/// <returns>Xmldocument with structure</returns>
		public XmlDocument New(XmlDocument p_objXMLDocument)
		{
			try
			{
				return p_objXMLDocument;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("BRSCPTExtendedCodeDetails.New.Err", m_iClientId), p_objEx);
			}
		}

		public string GetNodetext(XmlNode xmlNode)
		{
			string innerText = string.Empty;
			if (xmlNode != null)
			{
				innerText = xmlNode.InnerText;
			}
			return innerText;
		}
	}
}