using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Security;
using System;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Xml;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   Client Information Details form
    /// </summary>
    public class ClientInformation:UtilitiesUIBase 
	{
        
		/// <summary>
		/// String array for database fields mapping
		/// </summary>
		private string[,] arrFields = {
			{"RowId", "ROW_ID"},
			{"ClientName", "CLIENT_NAME"},
			{"Essp", "ESSP"},
			{"Address1", "ADDR1"},
			{"Address2", "ADDR2"},
			{"City", "CITY"},
			{"State", "STATE"},
			{"Zip", "ZIP_CODE"},
			{"Product", "DTG_PRODUCT"},
			{"Printer", "PRINTER"},
            {"taxid","TAX_ID"},
			{"Hardware", "HARDWARE"},
			{"InstallationDate", "DATE_INSTALLED"},
			{"Phone", "PHONE_NUMBER"},
			{"Fax", "FAX_NUMBER"},
			{"ClientStatus", "CLIENT_STATUS_CODE"},
			{"Version", "DTG_VERSION"},
			{"Support", "DTG_SUPPORT_PHONE"},
			{"DistributionMedia","DISTRIBUTION_MEDIA"},
						
			{"PrimaryContact","PRIMARY_CONTACT"},
			{"PrimaryTitle","PRIMARY_TITLE"},
			{"SecondaryContact","SECONDARY_CONTACT"},
			{"SecondaryTitle","SECONDARY_TITLE"},
			{"DataEntryContact","DATA_ENTRY_CONTACT"},
			{"DataEntryTitle","DATA_ENTRY_TITLE"},
			{"ReportingContact","REPORTING_CONTACT"},
			{"ReportingTitle","REPORTING_TITLE"},
			{"DeptMgrContact","DEPT_MGR_CONTACT"},
			{"DeptMgrTitle","DEPT_MGR_TITLE"},
			{"AccountingContact","ACCOUNTING_CONTACT"},
			{"AccountingTitle","ACCOUNTING_TITLE"},

            {"DoingBusinessAs","DOING_BUS_AS"},
            {"LegalName","LEGAL_NAME"}            
								  };
              
		/// <summary>
		/// Default Constructor with Connection String
		/// </summary>
		/// <param name="p_sConnString">Connection String</param>
        /// 
        int m_iClientId = 0;
        private UserLogin m_UserLogin = null;

		/// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration localConfig;

		/// <summary>
		/// Connection String List property
		/// </summary>
		private ConnectionStrings connectionStrings;

		public ClientInformation(string p_sConnString, int p_iClientID, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientID, configJson, ConnectionStringKeys)
		{
			localConfig = configJson;
			ConnectString = p_sConnString;
            m_iClientId = p_iClientID;
			connectionStrings = ConnectionStringKeys;
			this.Initialize(); 
		}
        public ClientInformation(UserLogin oUserLogin, string p_sConnString, int p_iClientID, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(oUserLogin, p_sConnString, p_iClientID, configJson, ConnectionStringKeys)
        {
			localConfig = configJson;
			m_UserLogin = oUserLogin;
            ConnectString = p_sConnString;
            m_iClientId = p_iClientID;
			connectionStrings = ConnectionStringKeys;
			this.Initialize(); 

        }
		
		/// <summary>
		/// Initialize Private variables and properties
		/// </summary>
		new private void Initialize()
		{
			base.TableName = "SYS_PARMS";
			base.KeyField = "ROW_ID";
			base.InitFields(arrFields);
			base.Initialize();
		}
	
		/// <summary>
		/// Gets the xml structure for a new record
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
				throw new RMAppException(Globalization.GetString("ClientInformation.New.Err", m_iClientId),p_objEx);
			}
		}

		/// <summary>
		/// Gets the data along with the XML Structure
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document with xml structure</param>
		/// <returns>xml document with data and the xml layout structure</returns>
        public XmlDocument Get(XmlDocument p_objXmlDocument, string p_userlgin, string p_dbname, string p_password)
		{
            XmlDocument XMLClientInfoMMSEADataDoc = null;
            XmlDocument XMLRef = new XmlDocument(); 
			try
			{
				XMLDoc = p_objXmlDocument;
                base.Get();
                XMLRef = XMLDoc;
                XMLClientInfoMMSEADataDoc=GetClientInfoMMSEAData(p_userlgin, p_dbname, p_password, ref XMLRef);
                return XMLRef; 
			}
			catch(Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("ClientInformation.Get.Err", m_iClientId),p_objEx);
			}
		}

		/// <summary>
		/// Deletes a particular record
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document</param>
		/// <returns>Next record after the deleted record</returns>
		public XmlDocument Delete(XmlDocument p_objXmlDocument)
		{
			try
			{
				XMLDoc = p_objXmlDocument;
				base.Delete();
				return XMLDoc;
			}
			catch(Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("ClientInformation.Delete.Err", m_iClientId),p_objEx);
			}
		}

		/// <summary>
		/// Saves the xml data to the database
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document with data to be saved</param>
		/// <returns>Saved data with xml structure</returns>
		public XmlDocument Save(XmlDocument p_objXmlDocument)
		{
			try
			{
				XMLDoc = p_objXmlDocument;
				base.Save();
				return XMLDoc;
			}
			catch(Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("ClientInformation.Save.Err", m_iClientId),p_objEx);
			}
		}

		/// <summary>
		/// Move to the first record
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document</param>
		/// <returns>Xml document with the data</returns>
		public XmlDocument MoveFirst(XmlDocument p_objXmlDocument)
		{
			try
			{
				XMLDoc = p_objXmlDocument;
				base.MoveFirst();
				return XMLDoc;
			}
			catch(Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("ClientInformation.MoveFirst.Err", m_iClientId),p_objEx);
			}
		}

		/// <summary>
		/// Move to the Last Record
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document</param>
		/// <returns>Xml document with the data</returns>
		public XmlDocument MoveLast(XmlDocument p_objXmlDocument)
		{
			try
			{
				XMLDoc = p_objXmlDocument;
				base.MoveLast();
				return XMLDoc;
			}
			catch(Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("ClientInformation.MoveLast.Err", m_iClientId),p_objEx);
			}
		}

		/// <summary>
		/// Move to the Previous Record
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document</param>
		/// <returns>Xml document with the data</returns>
		public XmlDocument MovePrevious(XmlDocument p_objXmlDocument)
		{
			try
			{
				XMLDoc = p_objXmlDocument;
				base.MovePrevious();
				return XMLDoc;
			}
			catch(Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("ClientInformation.MovePrevious.Err", m_iClientId),p_objEx);
			}
		}

		/// <summary>
		/// Move to the Next Record
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document</param>
		/// <returns>Xml document with the data</returns>
		public XmlDocument MoveNext(XmlDocument p_objXmlDocument)
		{
			try
			{
				XMLDoc = p_objXmlDocument;
				base.MoveNext();
				return XMLDoc;
			}
			catch(Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("ClientInformation.MoveNext.Err", m_iClientId),p_objEx);
			}
		}
        public XmlDocument GetClientInfoMMSEAData(string p_userlgin,string p_dbname,string p_password, ref XmlDocument XMLDoc)
        {
            XmlElement objRoot = null;            
            DbReader drEntXMMSEA = null;
            string sSQL = string.Empty;            
            string sScheduleCode = string.Empty;
            string sState = string.Empty;
            string sCodeType = "";
            string sCodeDesc = "";
            string iCarrierSetting = string.Empty;
            try
            {
                objRoot = XMLDoc.CreateElement("CMMSEAXData");
                XMLDoc.DocumentElement.AppendChild(objRoot);

                XmlElement objListHead = null;
                XmlElement objListOption = null;

                objListHead = XMLDoc.CreateElement("listhead");
                StringBuilder sNode = new StringBuilder("<LobCode>Line of Business</LobCode>");
                sNode.Append("<SecondLobCode>Second Line Of Business</SecondLobCode>");
                sNode.Append("<ReporterId>Reporter ID</ReporterId>");
                sNode.Append("<SiteId>Office Code/Site ID</SiteId>");
                sNode.Append("<ScheduleCode>Medicare Filing Schedule</ScheduleCode>");
                sNode.Append("<RecoveryAgentName>Recovery Agent Name</RecoveryAgentName>");
                sNode.Append("<Address1>Recovery Agent Addr1</Address1>");
                sNode.Append("<Address2>Recovery Agent Addr2</Address2>");
                sNode.Append("<City>Recovery Agent City</City>");
                sNode.Append("<State>Recovery Agent State</State>");
                sNode.Append("<Zip>Recovery Agent Zip</Zip>");
            

                objListHead.InnerXml = sNode.ToString();
                objRoot.AppendChild(objListHead);

                sSQL = "SELECT * FROM ENTITY_X_MMSEA WHERE ENTITY_ID=-2";
                
                drEntXMMSEA = DbFactory.ExecuteReader(base.ConnectString, sSQL);

                
                while (drEntXMMSEA.Read())
                {
					LocalCache objCache = new LocalCache(base.ConnectString, m_iClientId, localConfig, connectionStrings);
					objCache.GetCodeInfo(Conversion.ConvertObjToInt(drEntXMMSEA["REPORT_SCHED_CODE"], m_iClientId), ref sCodeType, ref sCodeDesc);
                    sScheduleCode = sCodeType + " " + sCodeDesc;
					objCache.GetStateInfo((Conversion.ConvertObjToInt(drEntXMMSEA["RECOVERY_AGENT_STATE_ID"], m_iClientId)), ref sCodeType, ref sCodeDesc);
                    sState = sCodeType + " " + sCodeDesc;
                    objListOption = XMLDoc.CreateElement("option");
                    sNode.Length = 0;
                    sNode.Append("<LobCode>");
                    sNode.Append(GetCodeInfo(Conversion.ConvertObjToInt(drEntXMMSEA["LINE_OF_BUS_CODE"], m_iClientId)));
                    sNode.Append("</LobCode>");
                    sNode.AppendFormat("<SecondLobCode>{0}</SecondLobCode>", GetCodeInfo(Conversion.ConvertObjToInt(drEntXMMSEA["SECOND_LOB_CODE"], m_iClientId)));
                    sNode.AppendFormat("<ReporterId>{0}</ReporterId>",Conversion.ConvertObjToStr(drEntXMMSEA["MMSEA_REPRTER_TEXT"]));
                    sNode.AppendFormat("<SiteId>{0}</SiteId>",Conversion.ConvertObjToStr(drEntXMMSEA["MMSEA_OFE_STE_TEXT"]));
                    sNode.AppendFormat("<ScheduleCode>{0}</ScheduleCode>",sScheduleCode);
                    sNode.AppendFormat("<EntMMSEARowID>{0}</EntMMSEARowID>",Conversion.ConvertObjToStr(drEntXMMSEA["ENT_MMSEA_ROW_ID"]));
                    sNode.AppendFormat("<EntityEID>{0}</EntityEID>",Conversion.ConvertObjToStr(drEntXMMSEA["ENTITY_ID"]));
                    sNode.AppendFormat("<AddedByUser>{0}</AddedByUser>",Conversion.ConvertObjToStr(drEntXMMSEA["ADDED_BY_USER"]));
                    sNode.AppendFormat("<DttmRcdLastUpd>{0}</DttmRcdLastUpd>", Conversion.ConvertObjToStr(drEntXMMSEA["DTTM_RCD_LAST_UPD"]));
                    sNode.AppendFormat("<DttmRcdAdded>{0}</DttmRcdAdded>", Conversion.ConvertObjToStr(drEntXMMSEA["DTTM_RCD_ADDED"]));
                    sNode.AppendFormat("<RecoveryAgentName>{0}</RecoveryAgentName>", Conversion.ConvertObjToStr(drEntXMMSEA["RECOVERY_AGENT_NAME"]));
                    sNode.AppendFormat("<Address1>{0}</Address1>", Conversion.ConvertObjToStr(drEntXMMSEA["RECOVERY_AGENT_ADDR1"]));
                    sNode.AppendFormat("<Address2>{0}</Address2>", Conversion.ConvertObjToStr(drEntXMMSEA["RECOVERY_AGENT_ADDR2"]));
                    sNode.AppendFormat("<City>{0}</City>", Conversion.ConvertObjToStr(drEntXMMSEA["RECOVERY_AGENT_CITY"]));
                    sNode.AppendFormat("<State>{0}</State>", sState);
                    sNode.AppendFormat("<Zip>{0}</Zip>", Conversion.ConvertObjToStr(drEntXMMSEA["RECOVERY_AGENT_ZIP_CODE"]));
                    sNode.AppendFormat("<DttmRcdLastUpd>{0}</DttmRcdLastUpd>",Claims.Common.Conversion.GetUIDate(drEntXMMSEA["DTTM_RCD_LAST_UPD"].ToString(),m_UserLogin.objUser.NlsCode.ToString(),m_iClientId, localConfig, connectionStrings));
                    sNode.AppendFormat("<DttmRcdAdded>{0}</DttmRcdAdded>", Claims.Common.Conversion.GetUIDate(drEntXMMSEA["DTTM_RCD_ADDED"].ToString(),m_UserLogin.objUser.NlsCode.ToString(),m_iClientId, localConfig, connectionStrings));
                    sNode.AppendFormat("<UpdatedByUser>{0}</UpdatedByUser>", Conversion.ConvertObjToStr(drEntXMMSEA["UPDATED_BY_USER"]));

                    objListOption.InnerXml = sNode.ToString();
                    objRoot.AppendChild(objListOption);
                   
                }
                if (drEntXMMSEA != null)
                {
                    drEntXMMSEA.Dispose();
                    drEntXMMSEA.Close();
                }

                objListOption = XMLDoc.CreateElement("option");
                XmlAttribute objXmlAttribute = XMLDoc.CreateAttribute("type");
                objXmlAttribute.InnerText = "new";
                objListOption.Attributes.Append(objXmlAttribute);

                sNode.Length = 0;
                sNode.Append("<LobCode></LobCode>");
                sNode.Append("<SecondLobCode></SecondLobCode>");
                sNode.Append("<ReporterId></ReporterId>");
                sNode.Append("<SiteId></SiteId>");
                sNode.Append("<ScheduleCode></ScheduleCode>");
                sNode.Append("<EntMMSEARowID></EntMMSEARowID>");
                sNode.Append("<EntityEID></EntityEID>");
                sNode.Append("<AddedByUser></AddedByUser>");
                sNode.Append("<DttmRcdLastUpd></DttmRcdLastUpd>");
                sNode.Append("<DttmRcdAdded></DttmRcdAdded>");
                sNode.Append("<UpdatedByUser></UpdatedByUser>");
                sNode.Append("<RecoveryAgentName></RecoveryAgentName>");
                sNode.Append("<Address1></Address1>");
                sNode.Append("<Address2></Address2>");
                sNode.Append("<City></City>");
                sNode.Append("<State></State>");
                sNode.Append("<Zip></Zip>");
                objListOption.InnerXml = sNode.ToString();
                objRoot.AppendChild(objListOption);

                XMLDoc.DocumentElement.AppendChild(objRoot);
            }
            catch (RecordNotFoundException p_objException)
            {
                throw new InvalidValueException("CMMSEAXData.GetClientInfoMMSEAData.EntityMMSEARowIdNotFound", p_objException);
            }
            return XMLDoc;
        }
        private string GetCodeInfo(int sLobCode)
        {
            switch (sLobCode)
            {
                case 0: 
                    return "";
                case 241:
                    return "GC  General Claims";
                case 242:
                    return "VA  Vehicle Accident Claims";
                case 243:
                    return "WC  Workers' Compensation";
                case 847:
                    return "HC  Health Claims";
                default:
                    return "All";

            }
        }
	}
}
