using Claims.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace Utilities.Infrastructure.Security
{
	public class RMWinSecurity
    {       
        private readonly ConnectionStrings connectionStrings;
        private readonly int clientId = 0;      

		/// <summary>
		/// The flag is true when the driver is for Policy system connection string.
		/// </summary>
		public static bool IsPolicyDrivers
		{
			get;
			set;
		}
				
		public RMWinSecurity(int p_iClientId, ConnectionStrings ConnectionStringKeys)
        {
            clientId = p_iClientId;          
            connectionStrings = ConnectionStringKeys;            
        }
		/// <summary>
		/// Loads the ODBC Drivers for DB Connection Wizard.
		/// </summary>
		/// <returns>generic string List collection containing all supported ODBC Drivers</returns>		
		public List<string> LoadODBCDrivers()
		{			
			List<string> arrODBCDrivers = new List<string>();

			//Get the list of supported as well as available ODBC Drivers
			var arrSupportedODBCDrivers = GetODBCDrivers().ToList<string>();			

			//Iterate through the intersection results to obtain additional driver information/details
			foreach (var supportedODBCDriver in arrSupportedODBCDrivers)
			{			
				if (!string.IsNullOrEmpty(supportedODBCDriver))
				{				
					arrODBCDrivers.Add(string.Format("{0}", supportedODBCDriver));
				}
			}
			return arrODBCDrivers;
		}

		/// <summary>
		/// Gets a list of the ODBC Drivers on the system
		/// for SQL Server and Oracle
		/// </summary>
		/// <returns>string array containing all of the currently installed SQL Server and Oracle drivers</returns>
		private string[] GetODBCDrivers()
		{

			List<string> arrFilteredDrivers = new List<string>();			
			const string SQL_SERVER_FILTER = "SQL Server";			
			const string ORACLE_FILTER = "Oracle";
			const string Db2_FILTER = "iSeries Access ODBC Driver";
			List<string> arrODBCDrivers = new List<string>(){ SQL_SERVER_FILTER, ORACLE_FILTER};

			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				arrODBCDrivers.Add(Db2_FILTER);
			}

			foreach (string strODBCDriver in arrODBCDrivers)
			{				
				if (strODBCDriver.Contains(SQL_SERVER_FILTER) || strODBCDriver.Contains(ORACLE_FILTER) || strODBCDriver.Contains(Db2_FILTER))
				{
					arrFilteredDrivers.Add(strODBCDriver);
				}
			}

			return arrFilteredDrivers.ToArray();
		}

			/// <summary>
			/// Used to retrieve various information related to a datasource.
			/// </summary>
			/// <param name="p_iDSNID">DSN ID.</param>
			/// <param name="p_sServer">Server name.</param>
			/// <param name="p_sDatabase">Database name.</param>
			/// <param name="p_sDriver">Driver name.</param>
			/// <returns>A boolean values that represents the success/failure.</returns>		
		 public bool SetupData(int p_iDSNID, ref string p_sServer, ref string p_sDatabase, ref string p_sDriver, ref string p_sAddtionalParams, out DataSources p_objDS)
		 {
			bool bReturn = false;
			int iPos, iCount, iLastPos;
			string sDbq = "", s, sKey;
			string sConnectionStr, sValue;
			const string DRIVER_KEY = "driver";
			const string DATABASE_KEY = "database";
			const string DATABASESYBASE_KEY = "db";   //--  Sybase
			const string SERVER_KEY = "server";
			const string SERVERSYBASE_KEY = "srvr";   //--  Sybase
			const string SERVERDB2_KEY = "dbalias";   //--  DB2
			const string DBQ_KEY = "dbq";
			const string UID = "uid";
			const string PWD = "pwd";
			StringBuilder str = new StringBuilder();


			DataSources objDataSources = new DataSources(p_iDSNID, false, this.clientId, this.connectionStrings);
			p_objDS = objDataSources;

				//--  We can edit only DSN-Less type of the connections
				if (objDataSources.ConnectionString == "")
					return bReturn;

				sConnectionStr = objDataSources.ConnectionString;

				iLastPos = 0;
				do
			{
				iPos = sConnectionStr.IndexOf(";", iLastPos);
				s = GetKeyValue(ref iPos, iLastPos, sConnectionStr);

				if (s != "")
				{
					iCount = s.IndexOf("=");
					if (iCount > 0)
					{
						sKey = s.Substring(0, iCount);
						sValue = s.Substring(iCount + 1);
						switch (sKey.ToLower())
						{
							case DRIVER_KEY:
								p_sDriver = sValue[1..^1];
								break;
							case DATABASE_KEY:
								p_sDatabase = sValue;
								break;
							case DATABASESYBASE_KEY:
								p_sDatabase = sValue;
								break;
							case SERVER_KEY:
								p_sServer = sValue;
								break;
							case SERVERSYBASE_KEY:
								p_sServer = sValue;
								break;
							case SERVERDB2_KEY:
								p_sServer = sValue;
								break;
							case DBQ_KEY:
								sDbq = sValue;
								break;
							case UID:								
								break;
							case PWD:								
								break;
							default:
								str.Append(p_sAddtionalParams + s + ";");
								p_sAddtionalParams = str.ToString();
								break;
						}
					}
				}
				iLastPos = iPos;
			} while (iLastPos > 0);
			
				if (sDbq == "" && p_sDriver == "")
					return bReturn;
				if (sDbq == "" && p_sServer == "")
					return bReturn;
			
				p_objDS = objDataSources;
				bReturn = true;
			
				
			return bReturn;
		}

		private  string GetKeyValue(ref int iPos, int iLastPos, string sConnectionStr)
		{
			string s;
			if (iPos == -1)
				s = sConnectionStr.Substring(iLastPos, sConnectionStr.Length);
			else
			{
				s = sConnectionStr[iLastPos..iPos];
				iPos += 1;
				if (iPos >= sConnectionStr.Length)
					iPos = 0;  
			}

			return s;
		}
	}
}
