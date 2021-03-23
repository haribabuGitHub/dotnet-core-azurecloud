using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using System.Collections; 
using Claims.ExceptionTypes;
using Claims.Common;
using Claims.Db;
using Claims.Settings;
using Claims.Models;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   This class Fetches Occurrence Parms data.
	/// </summary>
	public class OccurrenceParms:UtilityUIFormBase
	{
		/// <summary>
		/// Connection String
		/// </summary>
		private string m_sConnectionString = "";
        /// <summary>
        /// User Login Name
        /// </summary>
        private string m_sUserName = "";
		/// <summary>
		/// String array for Occurrence Parms field mapping
		/// </summary>
        /// 
        private int m_iClientId = 0;
		private string[,] arrFields = {
			//First tab - Client Information
			{"FacilityName", "OC_FAC_NAME"},
			{"FacilityAddress", "OC_FAC_ADDR1"},
			{"Address2", "OC_FAC_ADDR2"},
			{"City", "OC_FAC_ADDR3"},
			{"StateZip", "OC_FAC_ADDR4"},
			{"HCFANumber", "OC_FAC_HCFA_NO"},
			{"ContactPerson", "OC_FAC_CONTACT"},
			{"FacilityPhone", "OC_FAC_PHONE"},
			{"EventCateg", "EVENT_CAT_CODE"},
			{"MediCateg", "EVENT_CAT_CODE"},
			{"SentinelCateg", "EVENT_IND_CODE"},
			{"EquipmentCateg", "EVENT_CAT_CODE"},
									  };

       
        /// <summary>
        /// user's Language Code
        /// </summary>
        private int m_iLangCode = 0;
		/// <summary>
		/// String array for Occurrence Parms child field mapping
		/// </summary>
		private string[,] arrChilds = {
			//{"XMLTag", "Table Name", "Key Field", "Value Field", "Where Clause"}
			{"FallEventCateg", string.Format("SELECT EVENT_CAT_CODE FROM SYS_EVENT_CAT WHERE DISPLAY_ID = {0}", (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Fall)},
			{"Medication", string.Format("SELECT EVENT_CAT_CODE FROM SYS_EVENT_CAT WHERE DISPLAY_ID = {0}", (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Medication)},
			{"Sentinel", "SELECT EVENT_IND_CODE FROM SYS_SENT_EVENT"},
			{"Equipment", string.Format("SELECT EVENT_CAT_CODE FROM SYS_EVENT_CAT WHERE DISPLAY_ID = {0}", (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Equipment)}
									  };

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sConnString">Connection String</param>
        public OccurrenceParms(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
		{
			ConnectString = p_sConnString;
			m_sConnectionString = p_sConnString;
            m_iClientId = p_iClientId; 
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
		}
        #region Properties
       
        public new int LanguageCode
        {
            get
            {
                return m_iLangCode;
            }
            set
            {
                m_iLangCode = value;
            }
        }
        #endregion
        public OccurrenceParms(string p_sConnString, string p_sUserName, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            m_sConnectionString = p_sConnString;
            m_sUserName = p_sUserName;
            m_iClientId = p_iClientId; 
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

		/// <summary>
		/// Initialize the properties
		/// </summary>
		new private void Initialize()
		{
			TableName = "SYS_PARMS";
			KeyField = "";
			InitFields(arrFields);
			base.ChildArray = arrChilds;			
			base.Initialize();
		}

		/// <summary>
		/// Get the data for the Discount List form
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document with data structure</param>
		/// <returns>Xml document with data and the form structure</returns>
		public XmlDocument Get(XmlDocument p_objXmlDocument)
		{
			try
			{
				XMLDoc = p_objXmlDocument;
                base.LanguageCode = this.LanguageCode; 
				base.Get();
				return p_objXmlDocument;
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch(Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("OccurrenceParms.Get.Err", m_iClientId),p_objEx);
			}

		}

        public bool Save(XmlDocument p_objXmlDocument)
        {
            string sSQL = "";
            DbReader objDbReader = null;
            DbConnection objConn = null;
            XmlElement objControlXMLElement = null;
            int iCodeId = 0;
            string sCodeIds = "";
            string[] arrCodes = { "" };

            try
            {
                sSQL = "DELETE FROM SYS_EVENT_CAT";
                objConn = DbFactory.GetDbConnection(m_sConnectionString);
                objConn.Open();
                objConn.ExecuteNonQuery(sSQL);
                objControlXMLElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='FallEventCateg']");
                if (objControlXMLElement != null)
                {
                    sCodeIds = objControlXMLElement.Attributes["codeid"].Value;
                    if (sCodeIds.Trim() != "")
                    {
                        arrCodes = new string[1];
                        if (sCodeIds.IndexOf(" ") > 0)
                            arrCodes = sCodeIds.Split(' ');
                        else
                            arrCodes[0] = sCodeIds;

                        for (int i = 0; i < arrCodes.Length; i++)
                        {
                            iCodeId = Conversion.ConvertStrToInteger(arrCodes[i].Trim().ToString());
                            sSQL = "SELECT * FROM SYS_EVENT_CAT WHERE EVENT_CAT_CODE = " + iCodeId;
                            objDbReader = objConn.ExecuteReader(sSQL);
                            if (objDbReader != null)
                            {
                                if (objDbReader.Read())
                                {
                                    objDbReader.Close();
                                    sSQL = string.Format("UPDATE SYS_EVENT_CAT SET DISPLAY_ID = {0}, UPDATED_BY_USER = '{1}', DTTM_RCD_LAST_UPD = '{2}' WHERE EVENT_CAT_CODE = {3} ", (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Fall, m_sUserName, Conversion.ToDbDateTime(DateTime.Now), iCodeId);
                                    objConn.ExecuteNonQuery(sSQL);
                                }
                                else
                                {
                                    objDbReader.Close();
                                    sSQL = string.Format("INSERT INTO SYS_EVENT_CAT (EVENT_CAT_CODE,DISPLAY_ID, UPDATED_BY_USER, DTTM_RCD_LAST_UPD) VALUES({0},{1},'{2}','{3}')", iCodeId, (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Fall, m_sUserName, Conversion.ToDbDateTime(DateTime.Now));
                                    objConn.ExecuteNonQuery(sSQL);
                                }
                            }
                        }
                    }
                }
                objControlXMLElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Medication']");
                if (objControlXMLElement != null)
                {
                    sCodeIds = objControlXMLElement.Attributes["codeid"].Value;
                    if (sCodeIds.Trim() != "")
                    {
                        arrCodes = new string[1];
                        if (sCodeIds.IndexOf(" ") > 0)
                            arrCodes = sCodeIds.Split(' ');
                        else
                            arrCodes[0] = sCodeIds;

                        for (int i = 0; i < arrCodes.Length; i++)
                        {
                            iCodeId = Conversion.ConvertStrToInteger(arrCodes[i].Trim().ToString());
                            sSQL = "SELECT * FROM SYS_EVENT_CAT WHERE EVENT_CAT_CODE = " + iCodeId;
                            objDbReader = objConn.ExecuteReader(sSQL); ;
                            if (objDbReader != null)
                            {
                                if (objDbReader.Read())
                                {
                                    objDbReader.Close();
                                    sSQL = string.Format("UPDATE SYS_EVENT_CAT SET DISPLAY_ID = {0}, UPDATED_BY_USER = '{1}', DTTM_RCD_LAST_UPD = '{2}' WHERE EVENT_CAT_CODE = {3} ", (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Medication, m_sUserName, Conversion.ToDbDateTime(DateTime.Now), iCodeId);
                                    objConn.ExecuteNonQuery(sSQL);
                                }
                                else
                                {
                                    objDbReader.Close();
                                    sSQL = string.Format("INSERT INTO SYS_EVENT_CAT (EVENT_CAT_CODE,DISPLAY_ID, UPDATED_BY_USER, DTTM_RCD_LAST_UPD) VALUES({0},{1},'{2}','{3}')", iCodeId, (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Medication, m_sUserName, Conversion.ToDbDateTime(DateTime.Now));
                                    objConn.ExecuteNonQuery(sSQL);
                                }
                            }
                        }
                    }
                }

                objControlXMLElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Equipment']");
                if (objControlXMLElement != null)
                {
                    sCodeIds = objControlXMLElement.Attributes["codeid"].Value;
                    if (sCodeIds.Trim() != "")
                    {
                        arrCodes = new string[1];
                        if (sCodeIds.IndexOf(" ") > 0)
                            arrCodes = sCodeIds.Split(' ');
                        else
                            arrCodes[0] = sCodeIds;

                        for (int i = 0; i < arrCodes.Length; i++)
                        {
                            iCodeId = Conversion.ConvertStrToInteger(arrCodes[i].Trim().ToString());
                            sSQL = "SELECT * FROM SYS_EVENT_CAT WHERE EVENT_CAT_CODE = " + iCodeId;
                            objDbReader = objConn.ExecuteReader(sSQL);
                            if (objDbReader != null)
                            {
                                if (objDbReader.Read())
                                {
                                    objDbReader.Close();
                                    sSQL = string.Format("UPDATE SYS_EVENT_CAT SET DISPLAY_ID = {0}, UPDATED_BY_USER = '{1}', DTTM_RCD_LAST_UPD = '{2}' WHERE EVENT_CAT_CODE = {3} ", (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Equipment, m_sUserName, Conversion.ToDbDateTime(DateTime.Now), iCodeId);
                                    objConn.ExecuteNonQuery(sSQL);
                                }
                                else
                                {
                                    objDbReader.Close();
                                    sSQL = string.Format("INSERT INTO SYS_EVENT_CAT (EVENT_CAT_CODE,DISPLAY_ID, UPDATED_BY_USER, DTTM_RCD_LAST_UPD) VALUES({0},{1},'{2}','{3}')", iCodeId, (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Equipment, m_sUserName, Conversion.ToDbDateTime(DateTime.Now));
                                    objConn.ExecuteNonQuery(sSQL);
                                }
                            }
                        }
                    }
                }

                sSQL = "DELETE FROM SYS_SENT_EVENT";
                objConn = DbFactory.GetDbConnection(m_sConnectionString);
                objConn.Open();
                objConn.ExecuteNonQuery(sSQL);


                objControlXMLElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='Sentinel']");
                if (objControlXMLElement != null)
                {
                    sCodeIds = objControlXMLElement.Attributes["codeid"].Value;
                    if (sCodeIds.Trim() != "")
                    {
                        arrCodes = new string[1];
                        if (sCodeIds.IndexOf(" ") > 0)
                            arrCodes = sCodeIds.Split(' ');
                        else
                            arrCodes[0] = sCodeIds;

                        for (int i = 0; i < arrCodes.Length; i++)
                        {
                            iCodeId = Conversion.ConvertStrToInteger(arrCodes[i].Trim().ToString());
                            sSQL = "SELECT * FROM SYS_SENT_EVENT WHERE EVENT_IND_CODE = " + iCodeId;
                            objDbReader = objConn.ExecuteReader(sSQL); ;
                            if (objDbReader != null)
                            {
                                if (!objDbReader.Read())
                                {
                                    objDbReader.Close();
                                    sSQL = "INSERT INTO SYS_SENT_EVENT (EVENT_IND_CODE) VALUES(" + iCodeId + ")";
                                    objConn.ExecuteNonQuery(sSQL);
                                }
                            }
                        }
                    }
                }

                if (objConn != null)
                    objConn.Close();


                SysSettings objSysSettings = new SysSettings(m_sConnectionString, m_iClientId, configKeys, connectionStrings);
          
                objSysSettings.OCFacName = p_objXmlDocument.SelectSingleNode("//control[@name = 'FacilityName']").InnerText;
                objSysSettings.OCFacAddr1 = p_objXmlDocument.SelectSingleNode("//control[@name = 'FacilityAddress']").InnerText;
                objSysSettings.OCFacAddr2 = p_objXmlDocument.SelectSingleNode("//control[@name = 'Address2']").InnerText;
                objSysSettings.OCFacAddr3 = p_objXmlDocument.SelectSingleNode("//control[@name = 'City']").InnerText;
                objSysSettings.OCFacAddr4 = p_objXmlDocument.SelectSingleNode("//control[@name = 'StateZip']").InnerText;
                objSysSettings.OCFacHCFANo = p_objXmlDocument.SelectSingleNode("//control[@name = 'HCFANumber']").InnerText;
                objSysSettings.OCFacContact = p_objXmlDocument.SelectSingleNode("//control[@name = 'ContactPerson']").InnerText;
                objSysSettings.OCFacPhone = p_objXmlDocument.SelectSingleNode("//control[@name = 'FacilityPhone']").InnerText;
                objSysSettings.SaveSettings();

                return true;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("OccurrenceParms.Save.Err", m_iClientId), p_objEx);
            }
            finally
            {
                if (objDbReader != null)
                    objDbReader.Dispose();
                if (objConn != null)
                    objConn.Dispose();
                objControlXMLElement = null;
            }
        }


	}
}
