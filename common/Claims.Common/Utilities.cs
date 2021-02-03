using Claims.Security.Encryption;
using Claims.Db;
using Claims.ExceptionTypes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;

namespace Claims.Common
{
    public class Utilities
    {
		/// <summary>
		/// This variable should be true in case of multilingual
		/// </summary>
		const bool IsNVarChar = false;

		public static string EncryptDocPathCredentials(string p_sDocPath, int p_iDocPathType)
		{
			//If it's not a Document Database Connection String - Just Leave.
			if (p_iDocPathType != 1)
				return p_sDocPath;

			string[] sPairs;
			try
			{
				sPairs = p_sDocPath.Split(';');
				string[] sPair = null;
				for (int i = 0; i < sPairs.Length; i++)
				{
					sPair = sPairs[i].Split('=');
					if (sPair[0].Trim().ToUpper() == "UID" || sPair[0].Trim().ToUpper() == "PWD")
						sPairs[i] = String.Format("{0}={1}", sPair[0], RMCryptography.EncryptString(sPair[1]));
				}
			}
			finally
			{

			} // finally

			return String.Join(";", sPairs);
		}

		public static string ParseDocPathCredentials(string p_sDocPath, int p_iDocPathType)
		{
			//If it's not a Document Database Connection String - Just Leave.
			if (p_iDocPathType != 1)
				return p_sDocPath;

			string[] sPairs = p_sDocPath.Split(';');
			string[] sPair = null;
			for (int i = 0; i < sPairs.Length; i++)
			{
				sPair = sPairs[i].Split('=');
				if (sPair[0].Trim().ToUpper() == "UID" || sPair[0].Trim().ToUpper() == "PWD")
					sPairs[i] = String.Format("{0}={1}", sPair[0], RMCryptography.DecryptString(sPair[1]));
			}
			return string.Join(";", sPairs);
		}

		/// <summary>
		/// Performs a Binary serialization of an object graph
		/// using the BinaryFormatter
		/// </summary>
		/// <param name="objForSerialization">object graph to be serialized</param>
		/// <returns>byte array containing the serialized object graph</returns>
		public static byte[] BinarySerialize(object objForSerialization)
		{
			BinaryFormatter formatter = new BinaryFormatter();
			byte[] arrSerializedObject = null;

			using (MemoryStream memStream = new MemoryStream())
			{
				formatter.Serialize(memStream, objForSerialization);
				arrSerializedObject = memStream.ToArray();
			}

			return arrSerializedObject;
		}

		/// <summary>
		/// Performs a Binary deserialization of a byte array
		/// using the BinaryFormatter
		/// </summary>
		/// <param name="arrForDeserialization">byte array to be deserialized</param>
		/// <returns>object containing the deserialized object graph</returns>
		public static object BinaryDeserialize(byte[] arrForDeserialization)
		{
			BinaryFormatter formatter = new BinaryFormatter();
			object objDeserialized = null;

			using (MemoryStream memStream = new MemoryStream(arrForDeserialization, false))
			{
				objDeserialized = formatter.Deserialize(memStream);
			}

			return objDeserialized;
		}

		/// <summary>
		/// SoundEx is a simple scheme for assigning searchable 
		/// keys to Names based on Sound instead of spelling.
		/// Initially used by the U.S. Census.  See:
		/// www.archives.gov/research_room/geneology/censuse/soundex.html
		/// for implementation specifics.
		/// </summary>
		/// <param name="lastName"></param>
		/// <returns></returns>
		public static string FindSoundexValue(string lastName)
		{
			string sLastLetter, sLetter;
			string sNewLastName;
			string sTotal;

			if (lastName == null || lastName == "")
				return "0000";

			sNewLastName = lastName.Trim().ToUpper();
			//MITS 7052:Raman Bhatia : Soundex Values screen throws error
			if (sNewLastName.Length > 0)
				sTotal = sNewLastName.Substring(0, 1);
			else
				return "0000";
			sLastLetter = sTotal;
			for (int i = 1; i < sNewLastName.Length; i++)
			{
				sLetter = sNewLastName.Substring(i, 1);
				if (sLetter != sLastLetter)
					switch (sLetter)
					{
						case "B":
						case "F":
						case "P":
						case "V":
							sTotal += "1";
							break;
						case "C":
						case "G":
						case "J":
						case "K":
						case "S":
						case "X":
						case "Z":
						case "Q":
							sTotal += "2";
							break;
						case "D":
						case "T":
							sTotal += "3";
							break;
						case "L":
							sTotal += "4";
							break;
						case "M":
						case "N":
							sTotal += "5";
							break;
						case "R":
							sTotal += "6";
							break;
					}
				sLastLetter = sLetter;
			} //end foreach character
			if (sTotal.Length > 4)
				return sTotal.Substring(0, 4);
			else
				return sTotal.PadRight(4, '0');
		}

		/// <summary>
		/// Returns a where clause to see if any of items can be found in a multi code field. It can also determine if a field(e.g. "CLAIM_ID"; as searchItems) can be found in another field(e.g. "CLAIM_NUMBER"; as fieldToSearch).
		/// </summary>
		/// <param name="fieldToSearch">The table field to search</param>
		/// <param name="searchItems">Item(s) to search for</param>
		/// <param name="isOracle">To see if the where clause is for Oracle or not</param>
		/// <returns>Returns a where clause to see if any of items can be found in a multi code field</returns>
		public static string GetMultiCodeFieldWhereClauseSearchForAnyItem(string fieldToSearch, string searchItems, bool isOracle)
		{
			StringBuilder strClause = new StringBuilder();
			string[] splitItems = null;
			if (!string.IsNullOrEmpty(fieldToSearch) && searchItems != null)
			{
				if (searchItems == string.Empty)
				{
					splitItems = new string[] { "''" };
				}
				else
				{
					splitItems = searchItems.Split((char)32);
				}
				for (int i = 0; i < splitItems.Length; i++)
				{
					if (i > 0)
					{
						strClause.Append(" OR ");
					}
					if (isOracle)
					{
						strClause.Append(string.Format("INSTR({0}, {1}) > 0", fieldToSearch, "' " + splitItems[i] + " '"));
					}
					else
					{
						strClause.Append(string.Format("CHARINDEX(CONVERT(varchar,{0}), {1}) > 0", "' " + splitItems[i] + " '", fieldToSearch));
					}

				}

				if (isOracle)
				{
					strClause.Append(" OR Trim(" + fieldToSearch + ") is NULL");

				}
				else
				{
					strClause.Append(" OR " + fieldToSearch + " = ''  OR " + fieldToSearch + " is null ");

				}

				if (strClause.Length > 0)
				{
					strClause.Insert(0, "(");
					strClause.Append(")");
				}
			}
			return strClause.ToString();
		}

		/// <summary>
		///GetOrgTableName returns the Table Name.
		/// </summary>
		/// <param name="p_iTableId">Table ID for which the Table Name is required</param>
		public static string GetOrgTableName(int p_iTableId)
		{
			switch (p_iTableId)
			{
				case 1005:
					return "CLIENT";
				case 1006:
					return "COMPANY";
				case 1007:
					return "OPERATION";
				case 1008:
					return "REGION";
				case 1009:
					return "DIVISION";
				case 1010:
					return "LOCATION";
				case 1011:
					return "FACILITY";
				case 1012:
					return "DEPARTMENT";
				default:
					return "";
			}
		}

		public static string GenerateGuid()
		{
			return Guid.NewGuid().ToString();
		}

		public static int GetNextUID(DbConnection p_oDBConnection, string p_sTableName, int p_iClientId)
		{
			return GetNextUID(p_oDBConnection, p_sTableName, null, p_iClientId);
		}

		/// <summary>
		/// Returns a string value to be used for insertion/updation into database
		/// Quotes the string if not empty. Double quotes any single quotes so they will work.
		/// </summary>
		/// <param name="p_sArg">SQL query to be formatted</param>
		/// <returns>Formatted SQL query</returns>
		public static string FormatSqlFieldValue(string p_sArg)
		{
			string sTmp = "";
			try
			{
				if (p_sArg == "")
				{
					sTmp = "null";
				}
				else
				{
					if (IsNVarChar == false)
					{
						sTmp = "'" + p_sArg.Replace("'", "''") + "'";
					}
					else
					{
						sTmp = "N'" + p_sArg.Replace("'", "''") + "'";
					}
				}
			}
			catch { }
			return (sTmp);
		}

		public static int GetNextUID(DbConnection p_oDBConnection, string p_sTableName, DbTransaction p_objTrans, int p_iClientId)
		{
			string sSQL = string.Empty;
			int iTableID = 0;
			int iNextUID = 0;
			int iOrigUID = 0;
			int iRows = 0;
			int iCollisionRetryCount = 0;
			int iErrRetryCount = 0;
			DbReader objDbReader = null;

			try
			{
				do
				{
					if (p_oDBConnection.State != System.Data.ConnectionState.Open)
						p_oDBConnection.Open();

					objDbReader = p_oDBConnection.ExecuteReader("SELECT TABLE_ID, NEXT_UNIQUE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = '" + p_sTableName + "'", p_objTrans);
					if (!objDbReader.Read())
					{
						objDbReader.Close();
						objDbReader = null;
						throw new RMAppException(Globalization.GetString("Utilities.GetNextUID.Exception.NoSuchTable", p_iClientId));
					}
					iTableID = objDbReader.GetInt("TABLE_ID");
					iNextUID = objDbReader.GetInt("NEXT_UNIQUE_ID");
					objDbReader.Close();
					objDbReader = null;
					iOrigUID = iNextUID;
					if (iOrigUID != 0)
						iNextUID++;
					else
						iNextUID = 2;

					sSQL = "UPDATE GLOSSARY SET NEXT_UNIQUE_ID = " + iNextUID
						+ " WHERE TABLE_ID = " + iTableID;

					if (iOrigUID != 0)
						sSQL += " AND NEXT_UNIQUE_ID = " + iOrigUID;
					
					try
					{
						iRows = p_oDBConnection.ExecuteNonQuery(sSQL, p_objTrans);
					}
					catch (Exception e)
					{
						iErrRetryCount++;
						if (iErrRetryCount >= 5)
						{
							throw new RMAppException(Globalization.GetString("Context.GetNextUID.Exception.ErrorModifyingDB", p_iClientId), e);
						}
					}
					if (iRows == 1)
					{
						return iNextUID - 1;
					}
					else
					{
						iCollisionRetryCount++;
						p_oDBConnection.Close();
					}
				}
				while ((iErrRetryCount < 5) && (iCollisionRetryCount < 1000));

				if (iCollisionRetryCount >= 1000)
				{
					throw new RMAppException(Globalization.GetString("Utilities.GetNextUID.Exception.CollisionTimeout", p_iClientId));
				}
			}
			catch (Exception p_oException)
			{
				throw new RMAppException(Globalization.GetString("Utilities.GetNextUID.Exception", p_iClientId), p_oException);
			}
			return 0;
		}

		/// <summary>
		/// Retrieves and increments the current unique id counter for "tableName" from the Riskmaster Glossary.</summary>
		/// <param name="strConnString">string containing the database connection string</param>
		/// <param name="tableName">The name of the table who's next unique row id should be retrieved and incremented.</param>
		/// <returns>Integer containing the requested unique id value.</returns>
		public static int GetNextUID(string strConnString, string tableName, int p_iClientId)
		{
			int nextUID = 0, origUID = 0, rows = 0, collisionRetryCount = 0, errRetryCount = 0;
			int tableID = -1;
			string SQL = string.Empty;
			const int COLLISION_RETRY_COUNT = 10;
			const int ERROR_RETRY_COUNT = 5;

			do
			{
				using (DbReader objReader = DbFactory.ExecuteReader(strConnString, String.Format("SELECT TABLE_ID,NEXT_UNIQUE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = '{0}'", tableName)))
				{			   
					while (objReader.Read())
					{
						tableID = objReader.GetInt("TABLE_ID");
						nextUID = objReader.GetInt("NEXT_UNIQUE_ID");
					}  
				}

				if (tableID == -1)
				{
					throw new RMAppException(Globalization.GetString("Utilities.GetNextUID.Exception.NoSuchTable", p_iClientId));
				}

				origUID = nextUID;
				if (origUID != 0)
					nextUID++;
				else
					nextUID = 2;
				
				SQL = String.Format("UPDATE GLOSSARY SET NEXT_UNIQUE_ID = {0} WHERE TABLE_ID = {1}", nextUID, tableID);

				if (origUID != 0)
				{
					SQL += String.Format(" AND NEXT_UNIQUE_ID = {0}", origUID);
				}

				try
				{
					rows = DbFactory.ExecuteNonQuery(strConnString, SQL);
				}
				catch (Exception e)
				{
					errRetryCount++;
					if (errRetryCount >= ERROR_RETRY_COUNT)
					{
						throw new RMAppException(Globalization.GetString("Context.GetNextUID.Exception.ErrorModifyingDB", p_iClientId), e);
					}
				}
				
				if (rows == 1)
					return nextUID - 1;
				else
					collisionRetryCount++;

			} while ((errRetryCount < ERROR_RETRY_COUNT) && (collisionRetryCount < COLLISION_RETRY_COUNT));

			if (collisionRetryCount >= COLLISION_RETRY_COUNT)
			{
				throw new RMAppException(Globalization.GetString("Context.GetNextUID.Exception.CollisionTimeout", p_iClientId));
			}
			return 0;
		}
	}
}