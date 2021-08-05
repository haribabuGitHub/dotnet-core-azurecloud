// <copyright file="OccurrenceParms.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using Microsoft.Extensions.Configuration;
    using System.Xml;
    using Claims.ExceptionTypes;
    using Claims.Common;
    using Claims.Db;
    using Claims.Settings;
    using Claims.Models;
    using System.Text;
    using System.Collections.Generic;

    /// <summary>
    ///Purpose :   This class Fetches Occurrence Parms data.
    /// </summary>
    public class OccurrenceParms:UtilityUIFormBase
	{
		/// <summary>
		/// Connection String
		/// </summary>
		private readonly string sConnectionString;
        /// <summary>
        /// User Login Name
        /// </summary>
        private readonly string sUserName;
		/// <summary>
		/// String array for Occurrence Parms field mapping
		/// </summary>
        /// 
        private readonly int m_iClientId = 0;
		private readonly string[,] arrFields = {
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

		/// String array for Occurrence Parms child field mapping
		/// </summary>
		private readonly string[,] arrChilds = {
			{"FallEventCateg", string.Format("SELECT EVENT_CAT_CODE FROM SYS_EVENT_CAT WHERE DISPLAY_ID = {0}", (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Fall)},
			{"Medication", string.Format("SELECT EVENT_CAT_CODE FROM SYS_EVENT_CAT WHERE DISPLAY_ID = {0}", (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Medication)},
			{"Sentinel", "SELECT EVENT_IND_CODE FROM SYS_SENT_EVENT"},
			{"Equipment", string.Format("SELECT EVENT_CAT_CODE FROM SYS_EVENT_CAT WHERE DISPLAY_ID = {0}", (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Equipment)}
									  };

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sConnString">Connection String</param>
        public OccurrenceParms(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
		{
			ConnectString = p_sConnString;
            sConnectionString = p_sConnString;
            m_iClientId = p_iClientId; 
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
		}

        public OccurrenceParms(string p_sConnString, string p_sUserName, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            sConnectionString = p_sConnString;
            sUserName = p_sUserName;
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
                StringBuilder sbSql = null;
                XmlNode objNode = null;
                DbReader objRead = null;
                List<string> strArray = new List<string>();
                    sbSql = new StringBuilder();
                    sbSql.Append(" SELECT EVENT_CAT_CODE FROM SYS_EVENT_CAT WHERE DISPLAY_ID=1 ");
                    string strFallEventCodes = string.Empty;
                    using (objRead = DbFactory.GetDbReader(base.ConnectString, sbSql.ToString()))
                    {
                        while (objRead.Read())
                        {
                           strFallEventCodes = Conversion.ConvertObjToStr(objRead.GetValue("EVENT_CAT_CODE"));
                           string value = strFallEventCodes != "0" ? strFallEventCodes : string.Empty;
                           strArray.Add(value);
                        }
                    }

                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='FallEventCategId']");
                    objNode.InnerText = string.Join(" ", strArray);
                    strArray.Clear();
                    sbSql = new StringBuilder();
                    sbSql.Append(" SELECT EVENT_CAT_CODE FROM SYS_EVENT_CAT WHERE DISPLAY_ID=2 ");
                    string strMedicationtCodes = string.Empty;
                    using (objRead = DbFactory.GetDbReader(base.ConnectString, sbSql.ToString()))
                    {
                        while (objRead.Read())
                        {
                           strMedicationtCodes = Conversion.ConvertObjToStr(objRead.GetValue("EVENT_CAT_CODE"));
                           string value = strMedicationtCodes != "0" ? strMedicationtCodes : string.Empty;
                           strArray.Add(value);
                        }
                    }

                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='MedicationId']");
                    objNode.InnerText = string.Join(" ", strArray);
                    strArray.Clear();

                    sbSql = new StringBuilder();
                    sbSql.Append(" SELECT EVENT_IND_CODE FROM SYS_SENT_EVENT ");
                    string strSentinelCodes = string.Empty;
                    StringBuilder str = new StringBuilder();
                    using (objRead = DbFactory.GetDbReader(base.ConnectString, sbSql.ToString()))
                    {
                        while (objRead.Read())
                        {
                            str.Append(strSentinelCodes);
                            str.Append(" ");
                            str.Append(Conversion.ConvertObjToStr(objRead.GetValue("EVENT_IND_CODE")));
                            strSentinelCodes = str.Equals(" 0") ? string.Empty : str.ToString();   
                            str.Clear();
                        }
                    }

                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='SentinelId']");
                    objNode.InnerText = strSentinelCodes;

                    sbSql = new StringBuilder();
                    sbSql.Append(" SELECT EVENT_CAT_CODE FROM SYS_EVENT_CAT WHERE DISPLAY_ID=3 ");
                    string strEquipmentCodes = string.Empty;
                    using (objRead = DbFactory.GetDbReader(base.ConnectString, sbSql.ToString()))
                    {
                        while (objRead.Read())
                        {
                            strEquipmentCodes = Conversion.ConvertObjToStr(objRead.GetValue("EVENT_CAT_CODE"));
                            string value = strEquipmentCodes != "0" ? strEquipmentCodes : string.Empty;
                            strArray.Add(value);
                        }
                    }
                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='EquipmentId']");
                    objNode.InnerText = string.Join(" ", strArray);
                    strArray.Clear();
                return p_objXmlDocument;
			}
			catch(RMAppException)
			{
				throw;
			}
			catch(Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("OccurrenceParms.Get.Err", m_iClientId),p_objEx);
			}

		}

        public bool Save(XmlDocument p_objXmlDocument)
        {
            string sSQL;
            DbReader objDbReader = null;
            DbConnection objConn = null;
            XmlNode objNode;
            int iCodeId = 0;
            string[] arrValues;
            
            try
            {
                if (!this.ValidateInputData(p_objXmlDocument))
                {
                    throw new RMAppException(Globalization.GetString("OccurrenceParms.Save.MaxLengthErr", m_iClientId));
                }

                sSQL = "DELETE FROM SYS_EVENT_CAT";
                objConn = DbFactory.GetDbConnection(sConnectionString);
                objConn.Open();
                objConn.ExecuteNonQuery(sSQL);
                objNode = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='FallEventCategId']");
                if (objNode != null && objNode.InnerText != null)
                {
                    arrValues = objNode.InnerText.Trim().Split(new char[] { ' ' });
                    UpdateFallEvent(ref sSQL, ref objDbReader, objConn, ref iCodeId, arrValues);
                }
                objNode = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='MedicationId']");
                if (objNode != null && objNode.InnerText != null)
                {
                    arrValues = objNode.InnerText.Trim().Split(new char[] { ' ' });
                    UpdateMedication(ref sSQL, ref objDbReader, objConn, ref iCodeId, arrValues);
                }

                objNode = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='EquipmentId']");
                if (objNode != null && objNode.InnerText != null)
                {
                    arrValues = objNode.InnerText.Trim().Split(new char[] { ' ' });
                    UpdateEquipment(ref sSQL, ref objDbReader, objConn, ref iCodeId, arrValues);
                }

                sSQL = "DELETE FROM SYS_SENT_EVENT";
                objConn = DbFactory.GetDbConnection(sConnectionString);
                objConn.Open();
                objConn.ExecuteNonQuery(sSQL);


                objNode = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SentinelId']");
                if (objNode != null && objNode.InnerText != null)
                {
                    arrValues = objNode.InnerText.Trim().Split(new char[] { ' ' });
                    UpdateSentinel(ref sSQL, ref objDbReader, objConn, ref iCodeId, arrValues);
                }

                if (objConn != null)
                    objConn.Close();

                SysSettings objSysSettings = new SysSettings(sConnectionString, m_iClientId, configKeys, connectionStrings)
                {
                    OCFacName = p_objXmlDocument.SelectSingleNode("//control[@name = 'FacilityName']").InnerText,
                    OCFacAddr1 = p_objXmlDocument.SelectSingleNode("//control[@name = 'FacilityAddress']").InnerText,
                    OCFacAddr2 = p_objXmlDocument.SelectSingleNode("//control[@name = 'Address2']").InnerText,
                    OCFacAddr3 = p_objXmlDocument.SelectSingleNode("//control[@name = 'City']").InnerText,
                    OCFacAddr4 = p_objXmlDocument.SelectSingleNode("//control[@name = 'StateZip']").InnerText,
                    OCFacHCFANo = p_objXmlDocument.SelectSingleNode("//control[@name = 'HCFANumber']").InnerText,
                    OCFacContact = p_objXmlDocument.SelectSingleNode("//control[@name = 'ContactPerson']").InnerText,
                    OCFacPhone = p_objXmlDocument.SelectSingleNode("//control[@name = 'FacilityPhone']").InnerText
                };
                objSysSettings.SaveSettings();
                return true;
            }
            catch (RMAppException)
            {
                throw;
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
            }
        }

        private bool ValidateInputData(XmlDocument p_objXmlDocument)
        {
            bool isSuccess = true;
            if(p_objXmlDocument.SelectSingleNode("//control[@name = 'FacilityName']").InnerText.Length > 50)
            {
                isSuccess = false;
            }
            else if (p_objXmlDocument.SelectSingleNode("//control[@name = 'FacilityAddress']").InnerText.Length > 50)
            {
                isSuccess = false;
            }
            else if (p_objXmlDocument.SelectSingleNode("//control[@name = 'Address2']").InnerText.Length > 50)
            {
                isSuccess = false;
            }
            else if (p_objXmlDocument.SelectSingleNode("//control[@name = 'City']").InnerText.Length > 50)
            {
                isSuccess = false;
            }
            else if (p_objXmlDocument.SelectSingleNode("//control[@name = 'StateZip']").InnerText.Length > 50)
            {
                isSuccess = false;
            }
            else if (p_objXmlDocument.SelectSingleNode("//control[@name = 'HCFANumber']").InnerText.Length > 50)
            {
                isSuccess = false;
            }
            else if (p_objXmlDocument.SelectSingleNode("//control[@name = 'ContactPerson']").InnerText.Length > 50)
            {
                isSuccess = false;
            }
            else if (p_objXmlDocument.SelectSingleNode("//control[@name = 'FacilityPhone']").InnerText.Length > 50)
            {
                isSuccess = false;
            }

            return isSuccess;
        }

        private static void UpdateSentinel(ref string sSQL, ref DbReader objDbReader, DbConnection objConn, ref int iCodeId, string[] arrCodes)
        {
            for (int i = 0; i < arrCodes.Length; i++)
            {
                iCodeId = Conversion.ConvertStrToInteger(arrCodes[i].Trim().ToString());
                sSQL = "SELECT * FROM SYS_SENT_EVENT WHERE EVENT_IND_CODE = " + iCodeId;
                objDbReader = objConn.ExecuteReader(sSQL);
                if (objDbReader != null && !objDbReader.Read())
                {

                    objDbReader.Close();
                    sSQL = "INSERT INTO SYS_SENT_EVENT (EVENT_IND_CODE) VALUES(" + iCodeId + ")";
                    objConn.ExecuteNonQuery(sSQL);
                }
            }
        }

        private void UpdateEquipment(ref string sSQL, ref DbReader objDbReader, DbConnection objConn, ref int iCodeId, string[] arrCodes)
        {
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
                        sSQL = string.Format("UPDATE SYS_EVENT_CAT SET DISPLAY_ID = {0}, UPDATED_BY_USER = '{1}', DTTM_RCD_LAST_UPD = '{2}' WHERE EVENT_CAT_CODE = {3} ", (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Equipment, sUserName, Conversion.ToDbDateTime(DateTime.Now), iCodeId);
                        objConn.ExecuteNonQuery(sSQL);
                    }
                    else
                    {
                        objDbReader.Close();
                        sSQL = string.Format("INSERT INTO SYS_EVENT_CAT (EVENT_CAT_CODE,DISPLAY_ID, UPDATED_BY_USER, DTTM_RCD_LAST_UPD) VALUES({0},{1},'{2}','{3}')", iCodeId, (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Equipment, sUserName, Conversion.ToDbDateTime(DateTime.Now));
                        objConn.ExecuteNonQuery(sSQL);
                    }
                }
            }
        }

        private void UpdateMedication(ref string sSQL, ref DbReader objDbReader, DbConnection objConn, ref int iCodeId, string[] arrCodes)
        {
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
                        sSQL = string.Format("UPDATE SYS_EVENT_CAT SET DISPLAY_ID = {0}, UPDATED_BY_USER = '{1}', DTTM_RCD_LAST_UPD = '{2}' WHERE EVENT_CAT_CODE = {3} ", (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Medication, sUserName, Conversion.ToDbDateTime(DateTime.Now), iCodeId);
                        objConn.ExecuteNonQuery(sSQL);
                    }
                    else
                    {
                        objDbReader.Close();
                        sSQL = string.Format("INSERT INTO SYS_EVENT_CAT (EVENT_CAT_CODE,DISPLAY_ID, UPDATED_BY_USER, DTTM_RCD_LAST_UPD) VALUES({0},{1},'{2}','{3}')", iCodeId, (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Medication, sUserName, Conversion.ToDbDateTime(DateTime.Now));
                        objConn.ExecuteNonQuery(sSQL);
                    }
                }
            }
        }

        private void UpdateFallEvent(ref string sSQL, ref DbReader objDbReader, DbConnection objConn, ref int iCodeId, string[] arrCodes)
        {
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
                        sSQL = string.Format("UPDATE SYS_EVENT_CAT SET DISPLAY_ID = {0}, UPDATED_BY_USER = '{1}', DTTM_RCD_LAST_UPD = '{2}' WHERE EVENT_CAT_CODE = {3} ", (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Fall, sUserName, Conversion.ToDbDateTime(DateTime.Now), iCodeId);
                        objConn.ExecuteNonQuery(sSQL);
                    }
                    else
                    {
                        objDbReader.Close();
                        sSQL = string.Format("INSERT INTO SYS_EVENT_CAT (EVENT_CAT_CODE,DISPLAY_ID, UPDATED_BY_USER, DTTM_RCD_LAST_UPD) VALUES({0},{1},'{2}','{3}')", iCodeId, (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Fall, sUserName, Conversion.ToDbDateTime(DateTime.Now));
                        objConn.ExecuteNonQuery(sSQL);
                    }
                }
            }
        }
    }
}
