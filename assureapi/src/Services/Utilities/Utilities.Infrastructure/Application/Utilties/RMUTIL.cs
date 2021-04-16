using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using System;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;
using Claims.Settings;
using Claims.Security.Encryption;
using Claims.Models;
using System.Security.Cryptography;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    /// Encapsulates standard functions used by the library
    /// </summary>
    public class RMUTIL
	{
        private static int m_iClientId = 0; 

		/// <summary>
		/// Default Constructor
		/// </summary>
		public RMUTIL(){}

		/// <summary>
		/// Fixes Soundex Values
		/// </summary>
		/// <param name="p_sConnString">Connection String</param>
        public static void FixSoundexValues(string p_sConnString, int p_iClientId)   
		{
			DbConnection objConn = null;
			DataSet objDs = null;
            m_iClientId = p_iClientId; 



			try
			{
				objConn = DbFactory.GetDbConnection(p_sConnString);
				objConn.Open();
                objDs = DbFactory.GetDataSet(p_sConnString, "SELECT ENTITY_ID, LAST_NAME, LAST_NAME_SOUNDEX FROM ENTITY", m_iClientId);
				foreach(DataRow objRow in objDs.Tables[0].Rows)
				{
					string sSoundex = Claims.Common.Utilities.FindSoundexValue(DbRow.GetStringField(objRow,"LAST_NAME"));  
					if(DbRow.GetStringField(objRow , "LAST_NAME_SOUNDEX")!=sSoundex)
					{
						objConn.ExecuteNonQuery("UPDATE ENTITY SET LAST_NAME_SOUNDEX = " + UTILITY.QuoteString(sSoundex) + " WHERE ENTITY_ID = " + DbRow.GetIntField(objRow, "ENTITY_ID"));						
					}
				}
			}
			catch(Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("RMUTIL.FixSoundexValues.DataErr", m_iClientId), p_objEx); 
			}
			finally
			{
				if(objDs!=null)objDs.Dispose();
				if(objConn!=null)objConn.Dispose();
			}
		}

		/// <summary>
		/// Rebuild Org Hierarchy
		/// </summary>
		/// <param name="p_sConnString">Connection String</param>
        public static void RebuildOrgHierarchy(string p_sConnString, int p_iClientId)
		{
			DbConnection objConn = null;
			StringBuilder sbSQL = null;
            m_iClientId = p_iClientId;
			try
			{
				objConn = DbFactory.GetDbConnection(p_sConnString);
				objConn.Open(); 
				objConn.ExecuteNonQuery("DELETE FROM ORG_HIERARCHY");
				sbSQL = new StringBuilder();
				sbSQL.Append("INSERT INTO ORG_HIERARCHY(DEPARTMENT_EID, FACILITY_EID,LOCATION_EID,DIVISION_EID,REGION_EID,OPERATION_EID,COMPANY_EID,CLIENT_EID)");
				sbSQL.Append(" SELECT DISTINCT DEPARTMENT.ENTITY_ID  DEPARTMENT_EID,");
				sbSQL.Append(" FACILITY.ENTITY_ID  FACILITY_EID, LOCATION.ENTITY_ID  LOCATION_EID,");
				sbSQL.Append(" DIVISION.ENTITY_ID  DIVISION_EID, REGION.ENTITY_ID  REGION_EID,");
				sbSQL.Append(" OPERATION.ENTITY_ID  OPERATION_EID, COMPANY.ENTITY_ID  COMPANY_EID, CLIENTENT.ENTITY_ID  CLIENT_EID");
				
				if (objConn.DatabaseType!= eDatabaseType.DBMS_IS_SQLSRVR && objConn.DatabaseType!= eDatabaseType.DBMS_IS_SYBASE)
					sbSQL.Append(" FROM ENTITY CLIENTENT, ENTITY COMPANY, ENTITY DEPARTMENT, ENTITY DIVISION, ENTITY FACILITY, ENTITY LOCATION, ENTITY OPERATION, ENTITY REGION");
				else
                    sbSQL.Append(" FROM dbo.ENTITY CLIENTENT, dbo.ENTITY COMPANY, dbo.ENTITY DEPARTMENT, dbo.ENTITY DIVISION, dbo.ENTITY FACILITY, dbo.ENTITY LOCATION, dbo.ENTITY OPERATION, dbo.ENTITY REGION");
				sbSQL.Append(" WHERE ");
				sbSQL.Append(" (DEPARTMENT.ENTITY_TABLE_ID = 1012) AND");
				sbSQL.Append(" (DEPARTMENT.PARENT_EID = FACILITY.ENTITY_ID) AND");
				sbSQL.Append(" (FACILITY.PARENT_EID = LOCATION.ENTITY_ID) AND");
				sbSQL.Append(" (LOCATION.PARENT_EID = DIVISION.ENTITY_ID) AND");
				sbSQL.Append(" (DIVISION.PARENT_EID = REGION.ENTITY_ID) AND");
				sbSQL.Append(" (REGION.PARENT_EID = OPERATION.ENTITY_ID) AND");
				sbSQL.Append(" (OPERATION.PARENT_EID = COMPANY.ENTITY_ID) AND");
				sbSQL.Append(" (COMPANY.PARENT_EID = CLIENTENT.ENTITY_ID)");
				
				objConn.ExecuteNonQuery(sbSQL.ToString());
			}
			catch(Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("RMUTIL.RebuildOrgHierarchy.DataErr", m_iClientId), p_objEx);
			}
			finally
			{
				if(objConn!=null)
				{
					objConn.Dispose();
					objConn=null;
				}
				sbSQL = null;
			}
		}

		/// <summary>
		/// Rebuild Glossary Values
		/// </summary>
		/// <param name="p_sConnString">Connection String</param>
		/// <param name="p_sFileName">File Name</param>
        public static void RebuildGlossValues(string p_sConnString, int p_iClientId)  //psharma206 jira 93
		{
			long lMaxId = 0;
			long lNextUid = 0;
			string sTableName = "";
			string sFieldName = "";
			char[] arrDelimit = ",".ToCharArray();
			DbConnection objConn = null;
			DbReader objDbRdr = null;
            int count = 0; 
            m_iClientId = p_iClientId;

			try
			{
				objConn = DbFactory.GetDbConnection(p_sConnString);
				objConn.Open();
                string sSQL = "SELECT SYSTEM_TABLE_NAME,PRIMARY_KEY_COLUMN FROM GLOSSARY ORDER BY SYSTEM_TABLE_NAME ASC";
                using (objDbRdr = DbFactory.GetDbReader(p_sConnString, sSQL)) 
				{
					while (objDbRdr.Read())
						{
						   
                            sTableName = objDbRdr.GetValue("SYSTEM_TABLE_NAME").ToString().Trim();
						    sFieldName = objDbRdr.GetValue("PRIMARY_KEY_COLUMN").ToString().Trim();
							if (sTableName != "" && sFieldName != "")
							{
                            count = Convert.ToInt32(objConn.ExecuteScalar(
                                string.Format("SELECT Count(NEXT_UNIQUE_ID) FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = '{0}'",sTableName)));
                            if (count > 0)
                            {
                                try
                                {
                                    lMaxId = Conversion.ConvertObjToInt64(objConn.ExecuteScalar(
                                            String.Format("SELECT MAX({0}) FROM {1}", sFieldName, sTableName)), m_iClientId) + 1;
                                }catch(Exception ex)
                                {
                                    new RMAppException(sTableName + " table not found while rebuilding glossary", ex);
                                    continue;
                                }
                                if (lMaxId > 0)
                                {
                                    lNextUid = Conversion.ConvertObjToInt64(objConn.ExecuteScalar(
                                        String.Format("SELECT NEXT_UNIQUE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = '{0}'", sTableName)), m_iClientId);
                                    if (lNextUid < lMaxId)
                                    {
                                        objConn.ExecuteNonQuery("UPDATE GLOSSARY SET NEXT_UNIQUE_ID = " +
                                            lMaxId + " WHERE SYSTEM_TABLE_NAME = '" + sTableName + "'");
                                    }
                                }
                            } 
						}
					}
				}
			}
			catch(Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("RMUTIL.RebuildGlossValues.DataErr", m_iClientId), p_objEx); 
			}
			finally
			{
				if(objDbRdr!=null)objDbRdr.Dispose();
				if(objConn!=null)objConn.Dispose();
				arrDelimit = null;
			}            
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="dsn"></param>
		/// <param name="settingName"></param>
		/// <param name="connectString"></param>
		/// <param name="m_iClientId"></param>
		/// <returns></returns>
		public static string GetSettingPass(string dsn, string settingName, string connectString, int m_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			SysSettings objSysSetting = null;
			string licenseKey = string.Empty;
			try
			{
				objSysSetting = new SysSettings(connectString, m_iClientId, configJson, ConnectionStringKeys);
				string clientName = objSysSetting.ClientName;
				string license = settingName + ":" + clientName + ":" + dsn;  
				licenseKey = RMCryptography.EncryptString(license);

				if (licenseKey.Length >= 16 && licenseKey.Length < 20)
				{
					licenseKey = GetExactKey(GetLastKey(licenseKey, 15));
					licenseKey = licenseKey + "-RMAKY-SYSDX";
				}
				else if (licenseKey.Length >= 20 && licenseKey.Length < 25)
				{
					licenseKey = GetExactKey(GetLastKey(licenseKey, 20));
					licenseKey = licenseKey + "-RMAKY";
				}
				else if (licenseKey.Length >= 25)
					licenseKey = GetExactKey(GetLastKey(licenseKey, 25));

				return licenseKey;
			}

			catch
			{
				return string.Empty;
			}
		}

		/// <summary>
		/// GetLastKey
		/// </summary>
		/// <param name="source"></param>
		/// <param name="tail_length"></param>
		/// <returns></returns>
		private static string GetLastKey(string source, int tail_length)
		{
			if (tail_length >= source.Length)
				return source;
			return source.Substring(source.Length - tail_length);
		}

		/// <summary>
		/// Generating Random Key
		/// </summary>
		/// <param name="encryptedLicense"></param>
		/// <returns>key</returns>
		public static string GenerateRandomKey(int length)
		{
			using (RNGCryptoServiceProvider cryptRNG = new RNGCryptoServiceProvider())
			{
				byte[] tokenBuffer = new byte[length];
				cryptRNG.GetBytes(tokenBuffer);
				return Convert.ToBase64String(tokenBuffer);
			}
		}

		/// <summary>
		/// Get Encrypted Evaluation mode Key
		/// </summary>
		/// <param name="dsn"></param>
		/// <param name="settingName"></param>
		/// <param name="connectString"></param>
		/// <param name="m_iClientId"></param>
		/// <param name="evalDays"></param>
		/// <returns></returns>
		public static string GetEncryptedEvaluationModeLicense(string dsn, string settingName, string connectString, int m_iClientId, string evalDays, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			SysSettings objSysSetting = null;
			string licenseKey = string.Empty;
			string license = string.Empty;
			try
			{
				objSysSetting = new SysSettings(connectString, m_iClientId, configJson, ConnectionStringKeys);
				string clientName = objSysSetting.ClientName;
				license = settingName + ":" + clientName + ":" + dsn + ":" + evalDays;

				return RMCryptography.EncryptString(license);
			}

			catch
			{
				return Globalization.GetString("RMUTIL.IncorrectKey.DataErr", m_iClientId);
			}

			finally
			{
				objSysSetting = null;
			}
		}

		/// <summary>
		/// //
		/// </summary>
		/// <param name="dsn"></param>
		/// <param name="settingName"></param>
		/// <param name="connectString"></param>
		/// <param name="m_iClientId"></param>
		/// <param name="count"></param>
		/// <param name="licenseDate"></param>
		/// <returns></returns>
		public static string GetSettingPasswdEncrypted(IConfiguration configJson, ConnectionStrings ConnectionStringKeys, string dsn, string settingName, string connectString, int m_iClientId, long count, string licenseDate = null)
		{
			SysSettings objSysSetting = null;
			string licenseKey = string.Empty;
			string license = string.Empty;
			try
			{
				objSysSetting = new SysSettings(connectString, m_iClientId, configJson, ConnectionStringKeys);
				string clientName = objSysSetting.ClientName;
				switch (settingName)
				{
					case "SYSToken":
						license = settingName + ":" + licenseDate + ":" + clientName + ":" + dsn + ":" + count;
						break;
				}

				return RMCryptography.EncryptString(license);
			}
			catch
			{
				return string.Empty;
			}
			finally
			{
				objSysSetting = null;
			}
		}

		/// <summary>
		/// Get Encrypted Key
		/// </summary>
		/// <param name="dsn"></param>
		/// <param name="settingName"></param>
		/// <param name="connectString"></param>
		/// <param name="m_iClientId"></param>
		/// <param name="count"></param>
		/// <param name="licensedate"></param>
		/// <returns></returns>
		public static string GetEncryptedKey(string dsn, string settingName, string connectString, int m_iClientId, long count, string licensedate, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			SysSettings objSysSetting = null;
			string licenseKey = string.Empty;
			string license = string.Empty;
			try
			{
				objSysSetting = new SysSettings(connectString, m_iClientId, configJson, ConnectionStringKeys);
				string clientName = objSysSetting.ClientName;
				license = settingName + ":" + licensedate + ":" + clientName + ":" + dsn + ":" + count;

				return RMCryptography.EncryptString(license);
			}

			catch
			{
				return Globalization.GetString("RMUTIL.IncorrectKey.DataErr", m_iClientId);
			}

			finally
			{
				objSysSetting = null;
			}
		}
		
		/// <summary>
		/// 
		/// </summary>
		/// <param name="encryptedLicense"></param>
		/// <returns></returns>
		private static string GetExactKey(string encryptedLicense)
		{
			string key = string.Empty;
			for (int i = 1; i <= encryptedLicense.Length; i++)
			{
				key = key + encryptedLicense[i - 1];
				if (i % 5 == 0 && i != encryptedLicense.Length)
					key = key + "-";

			}
			return key.ToUpper();

		}
	}
}