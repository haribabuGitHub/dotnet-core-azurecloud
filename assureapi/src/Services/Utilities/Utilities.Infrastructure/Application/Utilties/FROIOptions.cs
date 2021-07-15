
using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using System.Data;
using Claims.Db;
using Claims.Common;
using Claims.ExceptionTypes;
using System.Collections.Generic;
using Claims.Models;
using Claims.Security;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	/// Purpose :   Contains methods to get and set various FROI/Juris Options
	/// </summary>
	public class FroiOptions
	{
		#region Variable Declaration
		/// <summary>
		/// Private variable to store user name
		/// </summary>
		readonly string m_sUserName;
		/// <summary>
		/// Private variable to store password
		/// </summary>
		readonly string m_sPassword;
		/// <summary>
		/// Private variable to store DSN Name
		/// </summary>
		readonly string m_sDsnName;
		/// <summary>
		/// Private variable to store connection string
		/// </summary>
		private string m_sConnectionString = "";
		/// <summary>
		/// Private variable to store the instance of Datamodel factory object
		/// </summary>
		//private DataModelFactory m_objDataModelFactory = null ; //To Do : .Net Core implementation
		/// <summary>
		/// Private variable to store whether FROI or Juris Options is called
		/// </summary>
		private string m_sFormName = "";

		readonly int m_iClientId = 0;

		/// <summary>
		/// IConfiguration Service
		/// </summary>
		readonly IConfiguration localConfig;

		/// <summary>
		/// Connection String List property
		/// </summary>
		readonly ConnectionStrings connectionStrings;
		#endregion

		#region Constructor
		/// <summary>
		///	Constructor, initializes the variables to the default value
		/// </summary>
		/// <param name="p_sUserName">UserName</param>
		/// <param name="p_sPassword">Password</param>
		/// <param name="p_sDsnName">DsnName</param>
		public FroiOptions(string p_sDsnName, string p_sUserName, string p_sPassword, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			m_sUserName = p_sUserName;
			m_sPassword = p_sPassword;
			m_sDsnName = p_sDsnName;
			m_iClientId = p_iClientId;
			localConfig = configJson;
			connectionStrings = ConnectionStringKeys;
			this.Initialize();
		}
		#endregion

		#region Public Method
		/// <summary>
		/// Gets the FROI Options data and generates an XML
		/// </summary>
		/// <param name="p_objXmlDoc">Input xml structure document</param>
		/// <returns>Xml Document with Data</returns>
		public XmlDocument GetFROIOptions(XmlDocument p_objXmlDoc)
		{
			DbReader objReader = null;
			LocalCache objCache = null;
			XmlElement objParentElm = null;
			XmlElement objRowElm;
			XmlElement objChildElm;

			string sSQL;
			int iFilterJurisID;
			int iFilterEntity;

			try
			{
				objParentElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//FROI");

				m_sFormName = objParentElm != null ? "FROI" : "JURIS";

				objChildElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SelOrgHier");
				iFilterEntity = Conversion.ConvertStrToInteger(objChildElm.GetAttribute("codeid"));

				iFilterEntity = iFilterEntity.Equals(0) ? -1 : 0;

				objChildElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//JurisState");
				iFilterJurisID = Conversion.ConvertStrToInteger(objChildElm.GetAttribute("codeid"));

				iFilterJurisID = iFilterJurisID.Equals(0) ? -1 : 0;

				sSQL = GetSqlQuery(iFilterEntity, iFilterJurisID);

				p_objXmlDoc = GetRecordcountElement(p_objXmlDoc, sSQL);
				p_objXmlDoc = PopulateOptions(p_objXmlDoc);

				objParentElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//FROIFormsList");
				if (objParentElm != null)
				{
					objRowElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//FROIFormsList/listrow");
					if (objRowElm == null)
					{
						sSQL = "SELECT JURIS_FORMS.FORM_ID, STATES.STATE_NAME, JURIS_FORMS.FORM_NAME "
							+ "FROM JURIS_FORMS, STATES "
							+ "WHERE JURIS_FORMS.STATE_ROW_ID = STATES.STATE_ROW_ID "
							+ "ORDER BY STATES.STATE_NAME,JURIS_FORMS.FORM_NAME";

						objReader = DbFactory.GetDbReader(m_sConnectionString, sSQL);
						while (objReader.Read())
						{
							objRowElm = p_objXmlDoc.CreateElement("listrow");

							objChildElm = objRowElm.OwnerDocument.CreateElement("FormName");
							objChildElm.InnerText = objReader.GetString("STATE_NAME") + " - " + objReader.GetString("FORM_NAME");
							objRowElm.AppendChild(objChildElm);

							objChildElm = objRowElm.OwnerDocument.CreateElement("FormID");
							objChildElm.InnerText = objReader.GetValue("FORM_ID").ToString();
							objRowElm.AppendChild(objChildElm);


							objParentElm.AppendChild(objRowElm);
						}
					}
				}
			}
			catch (RMAppException p_objEx)
			{
				RMAppException p_objEx1 = p_objEx;
				throw p_objEx1;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("FROIOptions.GetFROIOptions.Error", m_iClientId), p_objEx);
			}
			finally
			{
				if (objCache != null)
				{
					objCache.Dispose();
				}
				if (objReader != null)
				{
					objReader.Close();
				}
			}
			return p_objXmlDoc;
		}

		/// <summary>
		/// Saves the data for FROI Options
		/// </summary>
		/// <param name="p_objXmlDoc">Input xml document with data</param>
		/// <returns>Returns the saved xml data</returns>
		public XmlDocument Save(XmlDocument p_objXmlDoc)
		{
			DbReader objReader = null;
			DbConnection objConn = null;
			DbCommand objCommand;

			XmlElement objParentElm ;
			LocalCache objCache ;
			string sKey = string.Empty;
			string sJurisRowID;
			string sSelectedEID;
			string sSql ;
			Dictionary<string, string> objParams = null;
			try
			{
				objCache = new LocalCache(m_sConnectionString, m_iClientId, localConfig, connectionStrings);     //Rijul 340
				objParentElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//FROI");
				m_sFormName = objParentElm != null ? "FROI" : "JURIS";

				sKey = p_objXmlDoc.SelectSingleNode("//GetValueForKey").InnerText;

				if (sKey != "")
				{
					sKey = sKey.Substring(1);
					sJurisRowID = sKey.Substring(0, sKey.IndexOf(";"));
					sSelectedEID = sKey.Substring(sKey.IndexOf(";") + 1);

					objParams = FetchXMLValue(p_objXmlDoc);

					sSql = "SELECT * FROM " + m_sFormName + "_OPTIONS WHERE SELECTED_EID = "
						+ sSelectedEID
						+ " AND JURIS_ROW_ID = "
						+ sJurisRowID;
					objReader = DbFactory.GetDbReader(m_sConnectionString, sSql);
					if (objReader.Read()) // Record already present
					{
						sSql = "UPDATE " + m_sFormName + "_OPTIONS SET "
							+ " PRINT_OSHA_DESC = '" + objParams["sPrintDesc"] + "'"
							+ ", CLMADMIN_ORG_LEVEL = " + objParams["sClmAdmOrgLvl"]
							+ ", DEF_CLAM_ADMIN_EID = " + objParams["sDefClmAdm"]
							+ ", PRINT_CLAIM_ADMIN = " + objParams["sClaimAdmin"]
							+ ", CLAIMADMIN_TPA_EID = " + objParams["sClmAdmTPA"]
							+ ", CARRIER_ORG_LEVEL = " + objParams["sCarOrgLvl"]
							+ ", DEF_CARRIER_EID = " + objParams["sDefCarr"]
							+ ", USE_DEF_CARRIER = " + objParams["sCarrier"]
							+ ", FROI_PREPARER = " + objParams["sPreparer"]
							+ ", EMPLOYER_LEVEL = " + objParams["sEmployer"]
							+ ", DTTM_RCD_LAST_UPD = '" + objParams["sLastUpdateDateTime"] + "'"
							+ ", UPDATED_BY_USER = '" + objParams["sUpdateUser"] + "'";

						if (m_sFormName == "FROI")
							sSql = sSql + ", CONTACT_OPTION = " + objParams["sConOpt"]
								+ ", USE_TITLE = " + objParams["sUseTitle"]
								+ ", ATTACH_TO_CLAIM = " + objParams["sAttachToClm"]
								+ ", PRINT_CLMNUMB_TOP = " + objParams["sPrintClmTop"]
								+ ", FORCE_PRINT_NCCI = " + objParams["sNCCI"]
								+ ", WORK_LOSS_FIELD = " + objParams["sWorkLoss"]
								+ ", NE_PARENT_OPTION = " + objParams["sNE"]
								+ ", NE_PARENT_ORG_HIER = " + objParams["sNEOrgHier"]
								+ ", NE_PARENT_DEF_ID = " + objParams["sNEDefID"]
								+ ", TN_PARENT_OPTION = " + objParams["sTN"]
								+ ", TN_PARENT_ORG_HIER = " + objParams["sTNOrgHier"]
								+ ", TN_PARENT_DEF_ID = " + objParams["sTNDefID"]
								+ ", VA_PARENT_OPTION = " + objParams["sVA"]
								+ ", VA_PARENT_DEF_ID = " + objParams["sVADefID"]
								+ ", VIRGIN_PARNT_LEVEL = " + objParams["sVAOrgHier"]
								+ ", SUSPRES_DEFLT_TIME = " + objParams["sSuspresDefTime"]
								+ ", TPA_USE_OPT = " + objParams["sTpaUseOpt"]
								+ ", TPA_EID = " + objParams["sFroiTpaEid"]
								+ ", CARR_CLAIM_NUM_OPT = " + objParams["sCarrClmNumOpt"];
						else if (m_sFormName == "JURIS")

						{

							sSql = sSql + ", TPA_EID = " + objParams["sTPA"] + ", CARR_CLAIM_NUM_OPT = " + objParams["sCarrClmNumOpt"] + ", CHECK_STATUS_OPT = " + objParams["sCheckStatusOpt"] + ", ATTACH_TO_CLAIM = " + objParams["sAttachToClm"] + ", TPA_USE_OPT = " + objParams["sTpaUseOpt"];
						}

						sSql = sSql + " WHERE SELECTED_EID = " + sSelectedEID
							+ " AND JURIS_ROW_ID = " + sJurisRowID;

						objConn = DbFactory.GetDbConnection(m_sConnectionString);
						objConn.Open();
						objCommand = objConn.CreateCommand();
						objCommand.CommandType = CommandType.Text;

						objCommand.CommandText = sSql;
						objCommand.ExecuteNonQuery();

					}
				}
			}
			catch (RMAppException p_objEx)
			{
				RMAppException p_objEx1 = p_objEx;
				throw p_objEx1;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("FROIOptions.Save.Error", m_iClientId), p_objEx);
			}
			finally
			{
				if (objReader != null)
				{
					objReader.Dispose();
				}
				if (objConn != null)
				{
					objConn.Dispose();
				}
			}

			return p_objXmlDoc;
		}

		/// <summary>
		/// Deleting a FROI Criteria
		/// </summary>
		/// <param name="p_objXmlDoc">Xml Input Structure</param>
		/// <returns>Xml Output structure</returns>
		public XmlDocument Delete(XmlDocument p_objXmlDoc)
		{
			DbConnection objConn = null;
			DbCommand objCommand ;

			XmlElement objParentElm ;

			string sKey = string.Empty;
			string sSelectedEID = string.Empty;
			string sJurisRowId = string.Empty;

			string sSql;

			try
			{
				objParentElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//FROI");
				if (objParentElm != null)
					m_sFormName = "FROI";
				else
					m_sFormName = "JURIS";
				sKey = p_objXmlDoc.SelectSingleNode("//GetValueForKey").InnerText;
				if (sKey != "")
				{
					sKey = sKey.Substring(1);
					sJurisRowId = sKey.Substring(0, sKey.IndexOf(";"));
					sSelectedEID = sKey.Substring(sKey.IndexOf(";") + 1);

					if (!(sJurisRowId == "-1" && sSelectedEID == "-1"))
					{
						sSql = "DELETE FROM " + m_sFormName + "_OPTIONS WHERE SELECTED_EID = "
							+ sSelectedEID
							+ " AND JURIS_ROW_ID = "
							+ sJurisRowId;

						objConn = DbFactory.GetDbConnection(m_sConnectionString);
						objConn.Open();
						objCommand = objConn.CreateCommand();
						objCommand.CommandType = CommandType.Text;

						objCommand.CommandText = sSql;
						objCommand.ExecuteNonQuery();
					}
				}
			}
			catch (RMAppException p_objEx)
			{
				RMAppException p_objEx1 = p_objEx;
				throw p_objEx1;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("FROIOptions.Delete.Error", m_iClientId), p_objEx);
			}
			finally
			{
				if (objConn != null)
				{
					objConn.Dispose();
				}
			}

			return p_objXmlDoc;
		}

		/// <summary>
		/// Creates and Saves the data for FROI Options for a new record
		/// </summary>
		/// <param name="p_objXmlDoc">Input xml document with data</param>
		/// <returns>Returns the saved xml data</returns>
		public XmlDocument New(XmlDocument p_objXmlDoc)
		{
			DbReader objReader = null;
			DbConnection objConn = null;
			DbCommand objCommand;

			string sSql;
			string sSelectedEID = string.Empty;
			string sJurisRowID = string.Empty;
			string sLastUpdateDateTime;
			string sAddedUser;

			#region Default Values
			string sBaseLevel = "0";
			string sPrintDesc = "1"; // OSHA Description
			string sClmAdmOrgLvl = "0"; // Claim Admin Org Hier - Not selected
			string sCarrClmNumOpt = "1";
			string sDefClmAdm = "0"; // Def Claim Adm - Not selected
			string sClaimAdmin = "1"; // By default 'Nothing' is selected
			string sClmAdmTPA = "0"; // not selected
			string sCarOrgLvl = "0"; // Carrier Org Hier - not selected
			string sDefCarr = "0"; // Def Carrier - not selected
			string sCarrier = "3"; // By default 'Linked by policy numer' is selected
			string sConOpt = "1"; // By default first entry is selected
			string sUseTitle = "0"; // First entry
			string sPreparer = "3"; // First entry
			string sAttachToClm = "0"; // First entry
			string sPrintClmTop = "1"; // First entry
			string sNCCI = "1"; // First entry
			string sEmployer = "1005"; // 'Client' is selected
			string sWorkLoss = "1"; // First entry
			string sNE = "3"; // 'Linked by poilicy' selected by default
			string sNEOrgHier = "0";
			string sNEDefID = "0";
			string sTN = "3"; // 'Linked by poilicy' selected by default
			string sTNOrgHier = "0";
			string sTNDefID = "0";
			string sVA = "1"; // 'Client/Company name' selected by default
			string sVADefID = "0";
			string sVAOrgHier = "1012"; // 'Department' by default
			string sAcordCopies = "0";
			string sPrintAcordForms = "0";
			string sSuspresDefTime = "0";
			string sPerNotOpt = "0";
			string sTPAEID = "0";
			#endregion
			try
			{
				m_sFormName = p_objXmlDoc.SelectSingleNode("//FormName").InnerText;
				if (m_sFormName == "JURIS")
				{
					//Change in the default values
					sBaseLevel = "1005";
					sVAOrgHier = "1005";
				}
				sSelectedEID = p_objXmlDoc.SelectSingleNode("//OrgHierEntity").InnerText;
				if (sSelectedEID != "")
				{
					sSelectedEID = GetSelectedEId(p_objXmlDoc, sSelectedEID, "SelOrgHier");
					sJurisRowID = GetSelectedEId(p_objXmlDoc, sJurisRowID, "JurisState");

					sSql = "SELECT * FROM " + m_sFormName + "_OPTIONS WHERE SELECTED_EID = "
						+ sSelectedEID
						+ " AND JURIS_ROW_ID = "
						+ sJurisRowID;
					objReader = DbFactory.GetDbReader(m_sConnectionString, sSql);

					if (!objReader.Read()) // Check if Record is already present
					{
						sLastUpdateDateTime = Conversion.ToDbDateTime(DateTime.Now);
						sAddedUser = m_sUserName;

						sSql = GetQuery(m_sFormName);

						sSql = sSql + "VALUES (" + sBaseLevel + ", " + sSelectedEID + ", " + sJurisRowID + ", "
							+ sPrintDesc + ", " + sClmAdmOrgLvl + ", " + sDefClmAdm + ", " + sClaimAdmin + ", "
							+ sClmAdmTPA + ", " + sCarOrgLvl + ", " + sDefCarr + ", " + sCarrier + ", "
							+ sPreparer + ", " + sAttachToClm + ", " + sEmployer + ", " + sVAOrgHier + ", '"
							+ sLastUpdateDateTime + "', '" + sAddedUser + "', '" + sLastUpdateDateTime + "', '" + sAddedUser + "', "
							+ sAcordCopies + ", " + sPrintAcordForms + ", " + sCarrClmNumOpt + ", ";
						if (m_sFormName == "FROI")
							sSql = sSql + sConOpt + ", " + sUseTitle + ", " + sPrintClmTop + ", " + sNCCI + ", "
								+ sWorkLoss + ", " + sNE + ", " + sNEOrgHier + ", " + sNEDefID + ", "
								+ sTN + ", " + sTNOrgHier + ", " + sTNDefID + ", "
								+ sVA + ", " + sVADefID + ", " + sSuspresDefTime + ", " + sPerNotOpt + ")";
						else
							sSql = sSql + sTPAEID + ")";

						objConn = DbFactory.GetDbConnection(m_sConnectionString);
						objConn.Open();
						objCommand = objConn.CreateCommand();
						objCommand.CommandType = CommandType.Text;

						objCommand.CommandText = sSql;
						objCommand.ExecuteNonQuery();
					}
				}
			}
			catch (RMAppException p_objEx)
			{
				RMAppException p_objEx1 = p_objEx;
				throw p_objEx1;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("FROIOptions.New.Error", m_iClientId), p_objEx);
			}
			finally
			{
				if (objReader != null)
				{
					objReader.Dispose();
				}
				if (objConn != null)
				{
					objConn.Dispose();
				}
			}
			return p_objXmlDoc;
		}

		/// <summary>
		/// Gets the history for a FROI Form
		/// </summary>
		/// <param name="p_objXmlDoc">Input xml document with data</param>
		/// <returns>Returns the saved xml data</returns>
		public XmlDocument GetFROIHistory(XmlDocument p_objXmlDoc)
		{
			DbReader objReader = null;
			XmlElement objParentElm = null;
			XmlElement objRowElm;
			XmlElement objChildElm;

			string sSql ;
			string sFormID ;

			try
			{
				sFormID = p_objXmlDoc.SelectSingleNode("//FormID").InnerText;
				objParentElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//List");

				sSql = "SELECT JURIS_FORMS_HIST.DATE_PRINTED, JURIS_FORMS_HIST.TIME_PRINTED, CLAIM.CLAIM_NUMBER, JURIS_FORMS_HIST.USER_ID "
					+ "FROM JURIS_FORMS_HIST, CLAIM "
					+ " WHERE JURIS_FORMS_HIST.FORM_ID = "
					+ sFormID
					+ " AND JURIS_FORMS_HIST.CLAIM_ID = CLAIM.CLAIM_ID "
					+ "ORDER BY DATE_PRINTED DESC, TIME_PRINTED DESC";

				objReader = DbFactory.GetDbReader(m_sConnectionString, sSql);
				while (objReader.Read())
				{
					objRowElm = p_objXmlDoc.CreateElement("listrow");

					// Claim Number
					objChildElm = objRowElm.OwnerDocument.CreateElement("ClaimNumber");
					objChildElm.InnerText = objReader.GetValue("CLAIM_NUMBER").ToString();
					objRowElm.AppendChild(objChildElm);

					// Date Printed
					objChildElm = objRowElm.OwnerDocument.CreateElement("DatePrinted");
					objChildElm.InnerText = Conversion.GetDBDateFormat(objReader.GetValue("DATE_PRINTED").ToString(), "d");
					objRowElm.AppendChild(objChildElm);

					// Time Printed
					objChildElm = objRowElm.OwnerDocument.CreateElement("TimePrinted");
					objChildElm.InnerText = Conversion.GetDBTimeFormat(objReader.GetValue("TIME_PRINTED").ToString(), "t");
					objRowElm.AppendChild(objChildElm);

					// User ID
					objChildElm = objRowElm.OwnerDocument.CreateElement("UserID");
					objChildElm.InnerText = objReader.GetValue("USER_ID").ToString();
					objRowElm.AppendChild(objChildElm);

					objParentElm.AppendChild(objRowElm);
				}
			}
			catch (RMAppException p_objEx)
			{
				RMAppException p_objEx1 = p_objEx;
				throw p_objEx1;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("FROIOptions.GetFROIHistory.Error", m_iClientId), p_objEx);
			}
			finally
			{
				if (objReader != null)
				{
					objReader.Dispose();
				}
			}
			return p_objXmlDoc;
		}
		#endregion

		#region Private Methods

		/// <summary>
		/// Populates the XML with data for FROI Options
		/// </summary>
		/// <param name="p_objXmlDoc">Input xml document with data</param>
		/// <returns>Returns the saved xml data</returns>
		private XmlDocument PopulateOptions(XmlDocument p_objXmlDoc)
		{
			XmlElement objElem;
			DbReader objReader = null;
			string sSql ;
			try
			{
				objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//GetValueForKey");
				sSql = GetformQuery(objElem, m_sFormName);

				objReader = DbFactory.GetDbReader(m_sConnectionString, sSql);

				if (objReader != null && objReader.Read())
				{
					
					p_objXmlDoc= PopulateXMLData(p_objXmlDoc, objReader);
				}
			}
			catch (RMAppException p_objEx)
			{
				RMAppException p_objEx1 = p_objEx;
				throw p_objEx1;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("FROIOptions.PopulateOptions.Error", m_iClientId), p_objEx);
			}
			finally
			{
				if (objReader != null)
				{
					objReader.Dispose();
				}
			}
			return p_objXmlDoc;
		}

		private string GetEntityName(int codeId)
		{
			string entityName = string.Empty;
			Dictionary<string, string> dictParams = new Dictionary<string, string>
			{
				{ "entityId", codeId.ToString() }
			};
			string sSQL = "SELECT LAST_NAME, ADDR1 FROM ENTITY WHERE ENTITY_ID = ~entityId~";
			using (DbReader objReader = DbFactory.ExecuteReader(m_sConnectionString, sSQL, dictParams))
				if (objReader.Read())
				{
					entityName = objReader.GetString("LAST_NAME") + "; " + objReader.GetString("ADDR1");
				}
			return entityName;
		}

		/// <summary>
		/// Initialize objects
		/// </summary>
		private void Initialize()
		{
			try
			{
				UserLogin objUserLogin = new UserLogin(m_sUserName, m_sPassword, m_sDsnName, m_iClientId, localConfig, connectionStrings);
				m_sConnectionString = objUserLogin.objRiskmasterDatabase.ConnectionString;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("FROIOptions.Initialize.Error", m_iClientId), p_objEx);
			}
		}

		public string GetSelectedEId(XmlDocument p_objXmlDoc, string sSelectedEID, string nodeName)
		{
			if (sSelectedEID == "0")
			{
				sSelectedEID = "-1";
			}
			if (sSelectedEID != "-1" && nodeName.Equals("SelOrgHier")) // In case sone entity is selected
			{
				sSelectedEID = p_objXmlDoc.SelectSingleNode("//SelOrgHier").Attributes.GetNamedItem("codeid").InnerText;
			}
			if (sSelectedEID != "-1" && nodeName.Equals("JurisState")) // In case sone entity is selected
			{
				sSelectedEID = p_objXmlDoc.SelectSingleNode("//JurisState").Attributes.GetNamedItem("codeid").InnerText;
			}


			return sSelectedEID;
		}

		public string GetQuery(string m_sFormName)
		{
			string sSql;

			sSql = "INSERT INTO " + m_sFormName + "_OPTIONS (BASE_LEVEL, SELECTED_EID, JURIS_ROW_ID, "
								+ "PRINT_OSHA_DESC, CLMADMIN_ORG_LEVEL, DEF_CLAM_ADMIN_EID, PRINT_CLAIM_ADMIN, "
								+ "CLAIMADMIN_TPA_EID, CARRIER_ORG_LEVEL, DEF_CARRIER_EID, USE_DEF_CARRIER, "
								+ "FROI_PREPARER, ATTACH_TO_CLAIM, EMPLOYER_LEVEL, VIRGIN_PARNT_LEVEL, "
								+ "DTTM_RCD_ADDED, ADDED_BY_USER, DTTM_RCD_LAST_UPD, UPDATED_BY_USER, "
								+ "ACORD_COPIES, PRINT_ACORD_FORMS, CARR_CLAIM_NUM_OPT, ";

			if (m_sFormName == "FROI")
				sSql = sSql + "CONTACT_OPTION, USE_TITLE, PRINT_CLMNUMB_TOP, FORCE_PRINT_NCCI, "
					+ "WORK_LOSS_FIELD, NE_PARENT_OPTION, NE_PARENT_ORG_HIER, NE_PARENT_DEF_ID, "
					+ "TN_PARENT_OPTION, TN_PARENT_ORG_HIER, TN_PARENT_DEF_ID, "
					+ "VA_PARENT_OPTION, VA_PARENT_DEF_ID, SUSPRES_DEFLT_TIME, PERSON_NOTFIED_OPT) ";
			else
				sSql += "TPA_EID) ";

			return sSql;
		}

		public string GetSqlQuery(int iFilterEntity, int iFilterJurisID)
		{
			string sSQL;
			int iRecCount = 0;
			if (iFilterEntity == -1 && iFilterJurisID == -1)
			{
				sSQL = "SELECT count(JURIS_ROW_ID) FROM " + m_sFormName + "_OPTIONS";
				using (DbReader dbReader = DbFactory.GetDbReader(m_sConnectionString, sSQL))
				{
					if (dbReader.Read())
						iRecCount = dbReader.GetInt16(0);
				}
				if (iRecCount <= 100)
				{
					sSQL = "SELECT JURIS_ROW_ID,SELECTED_EID,LAST_NAME,ADDR1,ENTITY_TABLE_ID FROM " + m_sFormName + "_OPTIONS LEFT OUTER JOIN ENTITY on " + m_sFormName + "_OPTIONS.SELECTED_EID=ENTITY.ENTITY_ID";
				}
				else
				{
					sSQL = "SELECT JURIS_ROW_ID,SELECTED_EID,LAST_NAME,ADDR1,ENTITY_TABLE_ID FROM " + m_sFormName + "_OPTIONS LEFT OUTER JOIN ENTITY on " + m_sFormName + "_OPTIONS.SELECTED_EID=ENTITY.ENTITY_ID WHERE JURIS_ROW_ID=" + iFilterJurisID + " AND SELECTED_EID=" + iFilterEntity;
				}
			}
			else
			{
				if (iFilterEntity == -1)
				{
					sSQL = "SELECT JURIS_ROW_ID,SELECTED_EID,LAST_NAME,ADDR1,ENTITY_TABLE_ID FROM " + m_sFormName + "_OPTIONS LEFT OUTER JOIN ENTITY on " + m_sFormName + "_OPTIONS.SELECTED_EID=ENTITY.ENTITY_ID WHERE JURIS_ROW_ID=" + iFilterJurisID;
				}
				else if (iFilterJurisID == -1)
				{
					sSQL = "SELECT JURIS_ROW_ID,SELECTED_EID,LAST_NAME,ADDR1,ENTITY_TABLE_ID FROM " + m_sFormName + "_OPTIONS LEFT OUTER JOIN ENTITY on " + m_sFormName + "_OPTIONS.SELECTED_EID=ENTITY.ENTITY_ID WHERE SELECTED_EID=" + iFilterEntity;
				}
				else
				{
					sSQL = "SELECT JURIS_ROW_ID,SELECTED_EID,LAST_NAME,ADDR1,ENTITY_TABLE_ID FROM " + m_sFormName + "_OPTIONS LEFT OUTER JOIN ENTITY on " + m_sFormName + "_OPTIONS.SELECTED_EID=ENTITY.ENTITY_ID WHERE JURIS_ROW_ID=" + iFilterJurisID + " AND SELECTED_EID=" + iFilterEntity;
				}
			}
			return sSQL;
		}
		public XmlDocument GetRecordcountElement(XmlDocument p_objXmlDoc, string sSQL)
		{
			XmlElement objParentElm;
			XmlElement objRowElm;
			int iRecCount = 0;
			int iJurisRowId;
			int iSelectedEID;

			XmlElement objChildElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//RecordCount");
			objChildElm.InnerText = iRecCount.ToString();
			objParentElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//OptionsList");
			LocalCache objCache = new LocalCache(m_sConnectionString, m_iClientId, localConfig, connectionStrings);
			using DbReader objReader = DbFactory.GetDbReader(m_sConnectionString, sSQL);
			while (objReader.Read())
				{
					iJurisRowId = objReader.GetInt32("JURIS_ROW_ID");
					iSelectedEID = objReader.GetInt32("SELECTED_EID");

					objRowElm = p_objXmlDoc.CreateElement("listrow");

					objChildElm = objRowElm.OwnerDocument.CreateElement("Jurisdiction");
					if (iJurisRowId < 1)
						objChildElm.InnerText = "<>Default (Jurisdictions Without Settings)";
					else
					{
						string sAbbreviation = string.Empty;
						string sName = string.Empty;
						objCache.GetStateInfo(iJurisRowId, ref sAbbreviation, ref sName);

						objChildElm.InnerText = !string.IsNullOrEmpty(sName) ? sName.Substring(0, 1).ToUpper() + sName.Substring(1).ToLower() : sName;
					}
					objRowElm.AppendChild(objChildElm);

					// Entity
					objChildElm = objRowElm.OwnerDocument.CreateElement("Entity");

					objChildElm.InnerText = iSelectedEID > 0 ? objReader.GetString("LAST_NAME") + "; " + objReader.GetString("ADDR1") : "<>Default (Entities Without Settings)";
					objRowElm.AppendChild(objChildElm);

					// Organization - Level
					objChildElm = objRowElm.OwnerDocument.CreateElement("Org-Level");
					if (iSelectedEID > 0)
						objChildElm.InnerText = objCache.GetTableName(objReader.GetInt32("ENTITY_TABLE_ID"));
					else
						objChildElm.InnerText = "ALL";
					objRowElm.AppendChild(objChildElm);

					// key
					objChildElm = objRowElm.OwnerDocument.CreateElement("Key");
					objChildElm.InnerText = "k" + iJurisRowId.ToString() + ";" + iSelectedEID.ToString();
					objRowElm.AppendChild(objChildElm);

					objParentElm.AppendChild(objRowElm);

					objChildElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//GetValueForKey");
					if (objChildElm != null && objChildElm.InnerText == "")
					{
						objChildElm.InnerText = "k" + iJurisRowId.ToString() + ";" + iSelectedEID.ToString();
					}
				}
			
			return p_objXmlDoc;
		}

		public string GetformQuery(XmlElement objElem, string m_sFormName)
		{
			string sSql;
			string sKey;
			if (objElem == null) // If first call, then populate data for the default settings' record
			{
				sSql = "SELECT * FROM " + m_sFormName + "_OPTIONS WHERE SELECTED_EID = -1 AND JURIS_ROW_ID = -1";
			}
			else // key is present and data is required for a particular record
			{
				sKey = objElem.InnerText.Trim();
				sKey = sKey.Substring(1);
				sSql = "SELECT * FROM " + m_sFormName + "_OPTIONS WHERE JURIS_ROW_ID = "
					+ sKey.Substring(0, sKey.IndexOf(";"))
					+ " AND SELECTED_EID  = "
					+ sKey.Substring(sKey.IndexOf(";") + 1);
			}
			return sSql;
		}
		public XmlDocument FillFormData(XmlDocument p_objXmlDoc ,string m_sFormName, DbReader objReader)
		{
			XmlElement objElem;

			if (m_sFormName == "FROI")
			{
				objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//TpaUseOpt");
				GetFormElementText(objElem, objReader, "TPA_USE_OPT");


				objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//FROITPAEID");
				GetFormElementText(objElem, objReader, "TPA_EID");

			}
			if (m_sFormName == "JURIS")
			{
				objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//TpaUseOpt");
				GetFormElementText(objElem, objReader, "TPA_USE_OPT");

				// TPA EID
				objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//TPAEID");
				GetFormElementText(objElem, objReader, "TPA_EID");

			}
			return p_objXmlDoc;
		}
		public XmlElement GetFormElementText(XmlElement objElem,DbReader objReader, string columnName)
		{
			if (columnName.Equals("TPA_EID") && objElem !=null)
			{

					string sCodeId = objReader.GetValue("TPA_EID").ToString();

					if (sCodeId != "0" && sCodeId != "")
					{
						objElem.SetAttribute("codeid", sCodeId);
						objElem.InnerText = GetEntityName(Conversion.ConvertStrToInteger(sCodeId));
					}
					else
					{
						objElem.SetAttribute("codeid", "0");
						objElem.InnerText = "";
					}
			}
			else if (objElem != null && objReader.GetValue(columnName).ToString() != "")
			{
				objElem.InnerText = objReader.GetValue(columnName).ToString();
			}
			return objElem;
		}

		public string GetNodevalue(XmlDocument p_objXmlDoc, string key)
		{
			string skey = "";	
			if (p_objXmlDoc.SelectSingleNode(key) != null)
			{
				skey = p_objXmlDoc.SelectSingleNode(key).InnerText;
			}
			return skey;
		}

		public Dictionary<string, string> FetchXMLValue(XmlDocument p_objXmlDoc)
		{
			#region Variable Declaration
			string sPrintDesc;

			string sConOpt;
			string sUseTitle;
			string sPreparer ;
			string sAttachToClm ;
			string sPrintClmTop;
			string sNCCI ;
			string sEmployer;
			string sWorkLoss ;
			string sTPA;
			string sCarrClmNumOpt ;
			string sCheckStatusOpt;
			//start by Shivendu for MITS 11367
			string sTpaUseOpt;
			#endregion
			Dictionary<string, string> objparams = new Dictionary<string, string>();
			sPrintDesc = GetNodevalue(p_objXmlDoc, "//Description");
			objparams.Add("sPrintDesc", sPrintDesc);


			// Claim Administrator
			objparams = GetClaimAdministrator(p_objXmlDoc, objparams);
			

			sCarrClmNumOpt = GetNodevalue(p_objXmlDoc, "//CarrClmNumOpt");
			objparams.Add("sCarrClmNumOpt", sCarrClmNumOpt);

			sCheckStatusOpt = GetNodevalue(p_objXmlDoc, "//CheckStatusOpt");
			objparams.Add("sCheckStatusOpt", sCheckStatusOpt);
			// Carrier
			objparams = GetClaimCarrier(p_objXmlDoc, objparams);

			

			// Contact Information
			sConOpt = GetNodevalue(p_objXmlDoc, "//ContactInfo");
			objparams.Add("sConOpt", sConOpt);
			// Use Title
			sUseTitle = GetNodevalue(p_objXmlDoc, "//UseTitle");
			objparams.Add("sUseTitle", sUseTitle);
			// FROI Preparer
			sPreparer = GetNodevalue(p_objXmlDoc, "//PreparerInfo");
			objparams.Add("sPreparer", sPreparer);
			// Attach To Claim
			sAttachToClm = GetNodevalue(p_objXmlDoc, "//AttachToClaim");
			objparams.Add("sAttachToClm", sAttachToClm);
			// Print Claim Number at top
			sPrintClmTop = GetNodevalue(p_objXmlDoc, "//PrintClaimNum");
			objparams.Add("sPrintClmTop", sPrintClmTop);
			// Print NCCI Nodes
			sNCCI = GetNodevalue(p_objXmlDoc, "//PrintNCCI");
			objparams.Add("sNCCI", sNCCI);
			// Employer Level
			sEmployer = GetNodevalue(p_objXmlDoc, "//EmployerLevel");
			objparams.Add("sEmployer", sEmployer);
			// Workloss
			sWorkLoss = GetNodevalue(p_objXmlDoc, "//WorkLoss");
			objparams.Add("sWorkLoss", sWorkLoss);

			

			objparams = GetParentOptions(p_objXmlDoc, objparams);

			// TPA Entity ID
			sTpaUseOpt = GetNodevalue(p_objXmlDoc, "//TpaUseOpt");
			objparams.Add("sTpaUseOpt", sTpaUseOpt);

			if (sTpaUseOpt != "0" && p_objXmlDoc.SelectSingleNode("//TPAEID") != null)
			{
				sTPA = p_objXmlDoc.SelectSingleNode("//TPAEID").Attributes.GetNamedItem("codeid").InnerText;
			}
			else
			{
				sTPA = "0";
			}
			objparams.Add("sTPA", sTPA);
			return objparams;
		}
		public Dictionary<string, string> GetClaimAdministrator(XmlDocument p_objXmlDoc , Dictionary<string, string>  objparams)
		{
			if (p_objXmlDoc.SelectSingleNode("//ClaimAdministrator") != null)
			{
				string sClaimAdmin = p_objXmlDoc.SelectSingleNode("//ClaimAdministrator").InnerText;
				objparams.Add("sClaimAdmin", sClaimAdmin);

				string sClmAdmOrgLvl = sClaimAdmin.Equals("2") ? GetNodevalue(p_objXmlDoc, "//ClAdmOrgLvl") : "0";
				objparams.Add("sClmAdmOrgLvl", sClmAdmOrgLvl);

				string sDefClmAdm = sClaimAdmin.Equals("4") ? p_objXmlDoc.SelectSingleNode("//ClAdmDefEID").Attributes.GetNamedItem("codeid").InnerText : "0";
				objparams.Add("sDefClmAdm", sDefClmAdm);

				string sClmAdmTPA = sClaimAdmin.Equals("5") ? p_objXmlDoc.SelectSingleNode("//ClAdmTPAEID").Attributes.GetNamedItem("codeid").InnerText : "0";
				objparams.Add("sClmAdmTPA", sClmAdmTPA);

				return objparams;
			}
			return objparams;
		}
		public Dictionary<string, string> GetClaimCarrier(XmlDocument p_objXmlDoc, Dictionary<string, string> objparams)
		{
			if (p_objXmlDoc.SelectSingleNode("//Carrier") != null)
			{
				string sCarrier = p_objXmlDoc.SelectSingleNode("//Carrier").InnerText;
				objparams.Add("sCarrier", sCarrier);

				string sCarOrgLvl = sCarrier.Equals("1") ? GetNodevalue(p_objXmlDoc, "//CarrierOrgLevel") : "0";
				objparams.Add("sCarOrgLvl", sCarOrgLvl);

				string sDefCarr = sCarrier.Equals("2") ? p_objXmlDoc.SelectSingleNode("//CarrierDefEID").Attributes.GetNamedItem("codeid").InnerText : "0";
				objparams.Add("sDefCarr", sDefCarr);
			}
			return objparams;
		}
		public Dictionary<string, string> GetParentOptions(XmlDocument p_objXmlDoc, Dictionary<string, string> objparams)
		{
			// Nebraska
			if (p_objXmlDoc.SelectSingleNode("//NEParentOption") != null)
			{
				string sNE = GetNodevalue(p_objXmlDoc, "//NEParentOption");

				string sNEOrgHier = sNE.Equals("1") ? GetNodevalue(p_objXmlDoc, "//NEOrgHier") : "0";
				objparams.Add("sNEOrgHier", sNEOrgHier);

				string sNEDefID = sNE.Equals("2") ? p_objXmlDoc.SelectSingleNode("//NEDefID").Attributes.GetNamedItem("codeid").InnerText : "0";
				objparams.Add("sNEDefID", sNEDefID);
			}

			// Tennessesse
			if (p_objXmlDoc.SelectSingleNode("//TNParentOption") != null)
			{
				string sTN = GetNodevalue(p_objXmlDoc, "//TNParentOption");

				string sTNOrgHier = sTN.Equals("1") ? GetNodevalue(p_objXmlDoc, "//TNParentOption") : "0";
				objparams.Add("sTNOrgHier", sTNOrgHier);

				string sTNDefID = sTN.Equals("2") ? p_objXmlDoc.SelectSingleNode("//TNDefID").Attributes.GetNamedItem("codeid").InnerText : "0";
				objparams.Add("sTNDefID", sTNDefID);
			}

			// Virginia
			if (p_objXmlDoc.SelectSingleNode("//VAParentOption") != null)
			{
				string sVA = p_objXmlDoc.SelectSingleNode("//VAParentOption").InnerText;

				string sVAOrgHier = sVA.Equals("1") ? GetNodevalue(p_objXmlDoc, "//VAOrgHier") : "0";
				objparams.Add("sVAOrgHier", sVAOrgHier);

				string sVADefID = sVA.Equals("2") ? p_objXmlDoc.SelectSingleNode("//VADefID").Attributes.GetNamedItem("codeid").InnerText : "0";
				objparams.Add("sVADefID", sVADefID);
			}
			return objparams;
		}

		public XmlDocument PopulateXMLData(XmlDocument p_objXmlDoc,DbReader objReader)
		{
			#region Populate data from query to XML
			// Description
			XmlElement objElem ;
			string sCodeId;

			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//Description");
			if (objElem != null)
			{
				objElem.InnerText = objReader.GetValue("PRINT_OSHA_DESC").ToString();

			}

			p_objXmlDoc = FillFormData(p_objXmlDoc, m_sFormName, objReader);

			p_objXmlDoc= GetClaimAdmin(p_objXmlDoc, objReader);

			// Financial Reporting (EDI and Forms)

			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//CheckStatusOpt");
			if (objElem != null)
			{
				sCodeId = objReader.GetValue("CHECK_STATUS_OPT").ToString();
				objElem.InnerText = sCodeId;
				if (Conversion.ConvertStrToInteger(objElem.InnerText) <= 0)
					objElem.InnerText = "0";
			}

			// Claim Admin - TPA entity id
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//ClAdmTPAEID");
			if (objElem != null)
			{
				sCodeId = objReader.GetValue("CLAIMADMIN_TPA_EID").ToString();
				if (sCodeId != "0" && sCodeId != "")
				{
					objElem.SetAttribute("codeid", sCodeId);
					objElem.InnerText = GetEntityName(Conversion.ConvertStrToInteger(sCodeId));
				}
				else
				{
					objElem.SetAttribute("codeid", "0");
					objElem.InnerText = "";
				}
			}

			p_objXmlDoc= GetCarrierData(p_objXmlDoc, objReader);

			p_objXmlDoc = GetFinancialData(p_objXmlDoc, objReader);

			p_objXmlDoc = GetNEData(p_objXmlDoc, objReader);

			p_objXmlDoc = GetTNVAData(p_objXmlDoc, objReader);


			return p_objXmlDoc;
			#endregion
		}
		public XmlDocument GetClaimAdmin(XmlDocument p_objXmlDoc, DbReader objReader)
		{
			XmlElement objElem;
			string sCodeId;
			// Claim Administrator
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//ClaimAdministrator");
			if (objElem != null)
			{
				objElem.InnerText = objReader.GetValue("PRINT_CLAIM_ADMIN").ToString();
				if (Conversion.ConvertStrToInteger(objElem.InnerText) <= 0)
					objElem.InnerText = "1";
			}

			// Claim Admin - org level
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//ClAdmOrgLvl");
			if (objElem != null)
				objElem.InnerText = objReader.GetValue("CLMADMIN_ORG_LEVEL").ToString();

			// Claim Admin - deafult entity id
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//ClAdmDefEID");
			if (objElem != null)
			{
				sCodeId = objReader.GetValue("DEF_CLAM_ADMIN_EID").ToString();
				if (sCodeId != "0" && sCodeId != "")
				{
					objElem.SetAttribute("codeid", sCodeId);
					objElem.InnerText = GetEntityName(Conversion.ConvertStrToInteger(sCodeId));
				}
				else
				{
					objElem.SetAttribute("codeid", "0");
					objElem.InnerText = "";
				}
			}

			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//CarrClmNumOpt");
			if (objElem != null)
			{
				sCodeId = objReader.GetValue("CARR_CLAIM_NUM_OPT").ToString();
				objElem.InnerText = sCodeId;
			}
			return p_objXmlDoc;

		}

		public XmlDocument GetCarrierData(XmlDocument p_objXmlDoc, DbReader objReader)
		{
			XmlElement objElem;
			string sCodeId;
			// Carrier
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//Carrier");
			if (objElem != null)
			{
				objElem.InnerText = objReader.GetValue("USE_DEF_CARRIER").ToString();
				if (Conversion.ConvertStrToInteger(objElem.InnerText) <= 0)
					objElem.InnerText = "3";
			}

			// Carrier - org level
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//CarrierOrgLevel");
			if (objElem != null)
				objElem.InnerText = objReader.GetValue("CARRIER_ORG_LEVEL").ToString();

			// Carrier - default entity id
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//CarrierDefEID");
			if (objElem != null)
			{
				sCodeId = objReader.GetValue("DEF_CARRIER_EID").ToString();
				if (sCodeId != "0" && sCodeId != "")
				{
					objElem.SetAttribute("codeid", sCodeId);
					objElem.InnerText = GetEntityName(Conversion.ConvertStrToInteger(sCodeId));
				}
				else
				{
					objElem.SetAttribute("codeid", "0");
					objElem.InnerText = "";
				}
			}

			return p_objXmlDoc;

		}

		public XmlDocument GetFinancialData(XmlDocument p_objXmlDoc, DbReader objReader)
		{
			XmlElement objElem;

			// Contact Information
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//ContactInfo");
			string sValue= FetchValue(objElem, objReader, "CONTACT_OPTION");

			if (Conversion.ConvertStrToInteger(sValue) <= 0)
			{
				objElem.InnerText = "1";
			}
			

			// Use Title/Position Code
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//UseTitle");
			sValue = FetchValue(objElem, objReader, "USE_TITLE");

			if (Conversion.ConvertStrToInteger(sValue) < 0)
			{
				objElem.InnerText = "0";
			}
			

			// Preparer Info
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//PreparerInfo");
			sValue = FetchValue(objElem, objReader, "FROI_PREPARER");

			if (Conversion.ConvertStrToInteger(sValue) <= 0)
			{
				objElem.InnerText = "3";
			}
			

			// Attach To Claim
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//AttachToClaim");
			sValue = FetchValue(objElem, objReader, "ATTACH_TO_CLAIM");

			if (Conversion.ConvertStrToInteger(sValue) < 0)
			{
				objElem.InnerText = "0";
			}
			

			// Print Claim Number at top
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//PrintClaimNum");
			sValue = FetchValue(objElem, objReader, "PRINT_CLMNUMB_TOP");

			if (Conversion.ConvertStrToInteger(sValue) < 0)
			{
				objElem.InnerText = "1";
			}

			// Force Printing of NCCI
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//PrintNCCI");
			if (objElem != null)
			{
				objElem.InnerText = objReader.GetValue("FORCE_PRINT_NCCI").ToString();
				if (Conversion.ConvertStrToInteger(objElem.InnerText) <= 0)
					objElem.InnerText = "1";
			}

			// Employer Org Level
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//EmployerLevel");
			if (objElem != null)
				objElem.InnerText = objReader.GetValue("EMPLOYER_LEVEL").ToString();

			// Work Loss
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//WorkLoss");
			if (objElem != null)
			{
				objElem.InnerText = objReader.GetValue("WORK_LOSS_FIELD").ToString();
				if (Conversion.ConvertStrToInteger(objElem.InnerText) <= 0)
					objElem.InnerText = "1";
			}

			return p_objXmlDoc;

		}

		public XmlDocument GetTNVAData(XmlDocument p_objXmlDoc, DbReader objReader)
		{
			XmlElement objElem;
			string sCodeId;
			// TN Parent Option
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//TNParentOption");
			string sValue= FetchValue(objElem, objReader, "TN_PARENT_OPTION");

			if (Conversion.ConvertStrToInteger(sValue) <= 0)
			{
				objElem.InnerText = "3";
			}
			

			// TN Org Hier
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//TNOrgHier");
			objElem.InnerText = FetchValue(objElem, objReader, "TN_PARENT_ORG_HIER");
			

			// TN Default Entity ID
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//TNDefID");
			if (objElem != null)
			{
				sCodeId = objReader.GetValue("TN_PARENT_DEF_ID").ToString();
				if (sCodeId != "0" && sCodeId != "")
				{
					objElem.SetAttribute("codeid", sCodeId);
					objElem.InnerText = GetEntityName(Conversion.ConvertStrToInteger(sCodeId));
				}
				else
				{
					objElem.SetAttribute("codeid", "0");
					objElem.InnerText = "";
				}
			}

			// VA Parent Option
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//VAParentOption");
			sValue= FetchValue(objElem, objReader, "VA_PARENT_OPTION");

			if (Conversion.ConvertStrToInteger(sValue) <= 0)
			{
				objElem.InnerText = "1";
			}
			

			// VA Org Hier
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//VAOrgHier");
		   objElem.InnerText = FetchValue(objElem, objReader, "VIRGIN_PARNT_LEVEL");

			// VA Default Entity ID
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//VADefID");
			if (objElem != null)
			{
				sCodeId = objReader.GetValue("VA_PARENT_DEF_ID").ToString();
				if (sCodeId != "0" && sCodeId != "")
				{
					objElem.SetAttribute("codeid", sCodeId);
					objElem.InnerText = GetEntityName(Conversion.ConvertStrToInteger(sCodeId));
				}
				else
				{
					objElem.SetAttribute("codeid", "0");
					objElem.InnerText = "";
				}
			}


			return p_objXmlDoc;

		}

		public XmlDocument GetNEData(XmlDocument p_objXmlDoc, DbReader objReader)
		{
			XmlElement objElem;
			string sCodeId;
			// NE Parent Option
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//NEParentOption");
			if (objElem != null)
			{
				objElem.InnerText = objReader.GetValue("NE_PARENT_OPTION").ToString();
				if (Conversion.ConvertStrToInteger(objElem.InnerText) <= 0)
					objElem.InnerText = "3";
			}

			// NE Org Hier
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//NEOrgHier");
			if (objElem != null)
				objElem.InnerText = objReader.GetValue("NE_PARENT_ORG_HIER").ToString();

			// NE Default Entity ID
			objElem = (XmlElement)p_objXmlDoc.SelectSingleNode("//NEDefID");
			if (objElem != null)
			{
				sCodeId = objReader.GetValue("NE_PARENT_DEF_ID").ToString();
				if (sCodeId != "0" && sCodeId != "")
				{
					objElem.SetAttribute("codeid", sCodeId);
					objElem.InnerText = GetEntityName(Conversion.ConvertStrToInteger(sCodeId));
				}
				else
				{
					objElem.SetAttribute("codeid", "0");
					objElem.InnerText = "";
				}
			}


			return p_objXmlDoc;

		}

		public string FetchValue(XmlElement objElem, DbReader objReader, string column)
		{
			string svalue = string.Empty;
			if (objElem != null)
			{
				svalue = objReader.GetValue(column).ToString();
				
			}
			return svalue;
		}
		#endregion
	}
}
