using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Common;
using Claims.Models;
using System;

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
		private readonly string[,] arrFields = {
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

        private readonly int m_iClientId = 0;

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
			DbReader objRdr = null;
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
			DbConnection objCn = null;
            try
            {
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='TableId']");
				iTableId = Conversion.ConvertStrToInteger(CommonFunctions.GetNodetext(objNode));   
				
				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='Cpt']");
				sCPT = CommonFunctions.GetNodetext(objNode);

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='Desc']");
				sCodeDesc = CommonFunctions.GetNodetext(objNode);

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='Amount']");
				dAmount = Conversion.ConvertStrToDouble(CommonFunctions.GetNodetext(objNode));

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='ProfComp']");
				dProfComp = Conversion.ConvertStrToDouble(CommonFunctions.GetNodetext(objNode));

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='FollowUp']");
				iFollowUp  = Conversion.ConvertStrToInteger(CommonFunctions.GetNodetext(objNode));

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='Strrd']");
				sStrrd = CommonFunctions.GetNodetext(objNode);

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='AsstAtSurgery']");
				sAsstAtSurgery = CommonFunctions.GetNodetext(objNode);

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='AnsthValUnit']");
				dAnsthValUnit  = Conversion.ConvertStrToDouble(CommonFunctions.GetNodetext(objNode));

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='AnsthByRep']");
				sAnsthByRep = CommonFunctions.GetNodetext(objNode);

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='ByRep']");
				sByRep = CommonFunctions.GetNodetext(objNode);

				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='AnsthNotAppl']");
				sAnsthNotAppl = CommonFunctions.GetNodetext(objNode);


				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
				if(objNode!=null)
				{
					if(CommonFunctions.GetNodetext(objNode) == "")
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
            catch (RMAppException)
            {

                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("BRSCPTExtendedCodeDetails.Save.Err", m_iClientId), p_objEx);
            }
			finally
			{
				objRdr?.Dispose();
				objCn?.Dispose();
			}

        }
	}
}
