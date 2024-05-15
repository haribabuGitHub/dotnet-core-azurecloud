using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Db; 
using Claims.ExceptionTypes;
using Claims.Common;
using Claims.Models;
using Claims.Security;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   CPT Codes Listing Form 
	/// </summary>
	public class BrscptCodesListing:UtilitiesUIListBase  
	{
		/// <summary>
		/// String array for database field mapping
		/// </summary>
		private readonly string[,] arrFields = {
			{"RowId", "CPT"},
			{"Cpt","CPT"},
			{"Desc","CPT_DESC"},
			{"Amount","AMOUNT"},
			{"SpecialityCodeId","SPECIALTY"},
            {"ProfComp", "PROF_COMPONENT"},
            {"FollowUp", "FOLLUP"},
            {"Strrd", "STARRED"},
            {"AsstAtSurgery", "ASSISTSURG"},
            {"AnsthValUnit", "ANESTHESIA_VU"},
            {"AnsthByRep", "ANES_BR"},
            {"ByRep", "BYREPORT"},
            {"AnsthNotAppl", "ANES_NA"},
            };


private readonly int m_iClientId = 0;

		
		/// <summary>
		/// Default constructor
		/// </summary>
		/// <param name="p_sConnString">Connection String Parameter</param>
		public BrscptCodesListing(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
		{
			ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
			this.Initialize(); 
		}

		
		/// <summary>
		/// Initialize private variables and properties
		/// </summary>
		new private void Initialize()
		{
			base.TableName = "WRCMP_CPT";
			base.KeyField = "CPT";
			base.RadioName = "BRSCPTCodesListingList";			
			base.WhereClause = "1=1";
			base.OrderByClause = "";
			base.InitFields(arrFields);
			base.Initialize();
		}

		
		/// <summary>
		/// Gets the CPT Codes List
		/// </summary>
		/// <param name="p_objXmlDocument">Input Xml document for structure</param>
		/// <returns>Xml document with data</returns>
		public XmlDocument Get(XmlDocument p_objXmlDocument)
		{	
			XmlNode objNode;
			XmlNodeList objNodLst;
			try
			{
				XMLDoc = p_objXmlDocument;			
				objNode = p_objXmlDocument.SelectSingleNode("//tableid");
				string sTableId = objNode.InnerText; 
				base.WhereClause  = "TABLE_ID =" + sTableId;
				base.Get();
				objNodLst = p_objXmlDocument.SelectNodes("//listrow//RowId");
				p_objXmlDocument.SelectSingleNode("//RecordCount").InnerText=objNodLst.Count.ToString() ;
				return p_objXmlDocument;
			}
			catch(Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("BRSCPTCodesListing.Get.Err", m_iClientId), p_objEx); 
			}
		}
		
		/// <summary>
		/// Deletes a particular record for CPT Codes Listing
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document with xml structure</param>
		/// <returns>Returns the next record if any</returns>
		public XmlDocument Delete(XmlDocument p_objXmlDocument)
		{	
			string sSQL;
			string sCPT="";
			DbConnection objCon = null;
			XmlNode objNode;        
			try
			{
				XMLDoc = p_objXmlDocument;			
				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='CPTCode']");
				if(objNode!=null)
					sCPT = objNode.InnerText ;
				sSQL = "DELETE FROM WRCMP_CPT WHERE CPT = '" + sCPT + "'";			
				objCon = DbFactory.GetDbConnection(ConnectString);
				objCon.Open(); 
				objCon.ExecuteNonQuery(sSQL);
				return p_objXmlDocument;
			}
			catch(Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("BRSCPTCodesListing.Delete.Err", m_iClientId), p_objEx); 
			}
			finally
			{
				objCon?.Dispose();
			}
		}
	}
}