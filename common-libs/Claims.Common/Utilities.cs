namespace Claims.Common
{
	using Claims.Security.Encryption;
	using Claims.Db;
	using Claims.ExceptionTypes;
	using System;
	using System.IO;
	using System.Runtime.Serialization.Formatters.Binary;
	using System.Text;
    using System.Xml;

    public static class Utilities
    {
		public static string EncryptDocPathCredentials(string p_sDocPath, int p_iDocPathType)
		{
			//If it's not a Document Database Connection String - Just Leave.
			if (p_iDocPathType != 1)
				return p_sDocPath;

			string[] sPairs;
			sPairs = p_sDocPath.Split(';');
			for (int i = 0; i < sPairs.Length; i++)
			{
				string[] sPair = sPairs[i].Split('=');
				if (sPair[0].Trim().ToUpper() == "UID" || sPair[0].Trim().ToUpper() == "PWD")
					sPairs[i] = String.Format("{0}={1}", sPair[0], RMCryptography.EncryptString(sPair[1]));
			}
			
			return String.Join(";", sPairs);
		}

		public static string ParseDocPathCredentials(string p_sDocPath, int p_iDocPathType)
		{
			//If it's not a Document Database Connection String - Just Leave.
			if (p_iDocPathType != 1)
				return p_sDocPath;

			string[] sPairs = p_sDocPath.Split(';');
            for (int i = 0; i < sPairs.Length; i++)
			{
                string[] sPair = sPairs[i].Split('=');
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
#pragma warning disable S5773 // Types allowed to be deserialized should be restricted
                objDeserialized = formatter.Deserialize(memStream);
#pragma warning restore S5773 // Types allowed to be deserialized should be restricted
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
							sTotal = $"{sTotal}1";
							break;
						case "C":
						case "G":
						case "J":
						case "K":
						case "S":
						case "X":
						case "Z":
						case "Q":
							sTotal = $"{sTotal}2";
							break;
						case "D":
						case "T":
							sTotal = $"{sTotal}3";
							break;
						case "L":
							sTotal = $"{sTotal}4";
							break;
						case "M":
						case "N":
							sTotal = $"{sTotal}5";
							break;
						case "R":
							sTotal = $"{sTotal}6";
							break;
					}
				sLastLetter = sLetter;
			} //end foreach character
			
			return sTotal.Length > 4 ? sTotal.Substring(0, 4) : sTotal.PadRight(4, '0');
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
            if (!string.IsNullOrEmpty(fieldToSearch) && searchItems != null)
			{
                string[] splitItems = searchItems == string.Empty ? new string[] { "''" } : searchItems.Split((char)32);
                for (int i = 0; i < splitItems.Length; i++)
                {
                    AppendQuery(fieldToSearch, isOracle, strClause, splitItems, i);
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

        private static void AppendQuery(string fieldToSearch, bool isOracle, StringBuilder strClause, string[] splitItems, int i)
        {
            if (i > 0)
            {
                strClause.Append(" OR ");
            }

            if (isOracle)
            {
                strClause.AppendFormat("INSTR({0}, {1}) > 0", fieldToSearch, "' " + splitItems[i] + " '");
            }
            else
            {
                strClause.AppendFormat("CHARINDEX(CONVERT(varchar,{0}), {1}) > 0", "' " + splitItems[i] + " '", fieldToSearch);
            }
        }

        /// <summary>
        ///GetOrgTableName returns the Table Name.
        /// </summary>
        /// <param name="p_iTableId">Table ID for which the Table Name is required</param>
        public static string GetOrgTableName(int p_iTableId)
		{
            return p_iTableId switch
            {
                1005 => "CLIENT",
                1006 => "COMPANY",
                1007 => "OPERATION",
                1008 => "REGION",
                1009 => "DIVISION",
                1010 => "LOCATION",
                1011 => "FACILITY",
                1012 => "DEPARTMENT",
                _ => "",
            };
        }

		public static string GenerateGuid()
		{
			return Guid.NewGuid().ToString();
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
					sTmp = "'" + p_sArg.Replace("'", "''") + "'";
				}
			}
			catch
			{
				// Don't throw exception in case of failure.
			}
			return (sTmp);
		}

		private static void GetNextUIDFromDB(string strConnString, string tableName, ref int nextUID, ref int tableID)
		{
            using DbReader objReader = DbFactory.ExecuteReader(strConnString, String.Format("SELECT TABLE_ID,NEXT_UNIQUE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = '{0}'", tableName));
            while (objReader.Read())
            {
                tableID = objReader.GetInt("TABLE_ID");
                nextUID = objReader.GetInt("NEXT_UNIQUE_ID");
            }
        }

		private static int GetNextUIDFromDB(DbConnection p_oDBConnection, string p_sTableName, DbTransaction p_objTrans, int p_iClientId, out int iTableID, out int iOrigUID)
		{
			using DbReader objDbReader = p_oDBConnection.ExecuteReader("SELECT TABLE_ID, NEXT_UNIQUE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = '" + p_sTableName + "'", p_objTrans);
			if (!objDbReader.Read())
			{
				throw new RMAppException(Globalization.GetString("Utilities.GetNextUID.Exception.NoSuchTable", p_iClientId));
			}
			iTableID = objDbReader.GetInt("TABLE_ID");
			int iNextUID = objDbReader.GetInt("NEXT_UNIQUE_ID");
			iOrigUID = iNextUID;
			if (iOrigUID != 0)
				iNextUID++;
			else
				iNextUID = 2;
			return iNextUID;
		}

        public static int GetNextUID(DbConnection p_oDBConnection, string p_sTableName, int p_iClientId)
		{
			return GetNextUID(p_oDBConnection, p_sTableName, null, p_iClientId);
		}

		/// <summary>
		/// Retrieves and increments the current unique id counter for "tableName" from the Riskmaster Glossary.</summary>
		/// <param name="strConnString">string containing the database connection string</param>
		/// <param name="tableName">The name of the table who's next unique row id should be retrieved and incremented.</param>
		/// <returns>Integer containing the requested unique id value.</returns>
		public static int GetNextUID(string strConnString, string tableName, int p_iClientId)
		{
            int nextUID = 0, collisionRetryCount = 0, errRetryCount = 0;
			int tableID = -1;
            const int COLLISION_RETRY_COUNT = 10;
			const int ERROR_RETRY_COUNT = 5;
			do
            {
                GetNextUIDFromDB(strConnString, tableName, ref nextUID, ref tableID);

                if (tableID == -1)
                {
                    throw new RMAppException(Globalization.GetString("Utilities.GetNextUID.Exception.NoSuchTable", p_iClientId));
                }

                int origUID = nextUID;
                if (origUID != 0)
                    nextUID++;
                else
                    nextUID = 2;
                int rows = UpdateGlossary(strConnString, p_iClientId, nextUID, ref errRetryCount, tableID, ERROR_RETRY_COUNT, origUID);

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

		public static int GetNextUID(DbConnection p_oDBConnection, string p_sTableName, DbTransaction p_objTrans, int p_iClientId)
		{
			int iCollisionRetryCount = 0;
			int iErrRetryCount = 0;
			try
			{
				do
				{
					if (p_oDBConnection.State != System.Data.ConnectionState.Open)
						p_oDBConnection.Open();
					int iNextUID = GetNextUIDFromDB(p_oDBConnection, p_sTableName, p_objTrans, p_iClientId, out int iTableID, out int iOrigUID);
					int iRows = UpdateGlossary(p_oDBConnection, p_objTrans, p_iClientId, ref iErrRetryCount, iNextUID, iTableID, iOrigUID);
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

		private static int UpdateGlossary(DbConnection p_oDBConnection, DbTransaction p_objTrans, int p_iClientId, ref int iErrRetryCount, int iNextUID, int iTableID, int iOrigUID)
		{
			int iRows = 0;

			string sSQL = "UPDATE GLOSSARY SET NEXT_UNIQUE_ID = " + iNextUID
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

			return iRows;
		}

		private static int UpdateGlossary(string strConnString, int p_iClientId, int nextUID, ref int errRetryCount, int tableID, int ERROR_RETRY_COUNT, int origUID)
		{
			int rows = 0;

			string SQL = String.Format("UPDATE GLOSSARY SET NEXT_UNIQUE_ID = {0} WHERE TABLE_ID = {1}", nextUID, tableID);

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
			return rows;
		}
		public static XmlDocument XmlElement2XmlDoc(XmlElement elt)
		{
			XmlDocument ret = null;
			if (elt != null)
			{
				ret = new XmlDocument();
				ret.LoadXml(elt.OuterXml);
			}
			return ret;
		}
		
		public static XmlDocument XPointerDoc(string sXPath, XmlDocument srcDom)
		{
			XmlDocument ret = null;
			XmlNode nd = srcDom.SelectSingleNode(sXPath);
			if (nd != null)
			{
				ret = new XmlDocument();
				ret.LoadXml(nd.OuterXml);
			}
			return ret;
		}

		/// <summary>
		/// creates string by concatanating a given string i.e. A and another string i.e B seperated by given seperator string
		/// </summary>
		/// <param name="p_sOriginal">string value passed i.e. A</param>
		/// <param name="p_sToAppend">string value to append i.e. B</param>
		/// <param name="p_sSep">seperator string value</param>
		public static void AddDelimited(ref string p_sOriginal, string p_sToAppend, string p_sSep, int p_iClientId)
		{
			try
			{
				if (p_sSep == null)
				{
					p_sSep = ",";
				}
				p_sOriginal = AddSep(p_sOriginal, p_sSep, p_iClientId) + p_sToAppend;

			}
			catch (Exception p_objException)
			{
				throw new RMAppException(Globalization.GetString("Utilities.AddDelimited.GeneralError", p_iClientId), p_objException);
			}
		}

		/// <summary>
		/// Creates a string concatanating a given string value A and a seperator string B
		/// </summary>
		/// <param name="p_sStr">string value passed i.e A</param>
		/// <param name="p_sSep">seperator i.e. B</param>
		/// <returns></returns>
		public static string AddSep(string p_sStr, string p_sSep, int p_iClientId)
		{
			string sRetVal = "";
			try
			{
				if (p_sSep == null)
				{
					p_sSep = ",";
				}
				sRetVal = p_sStr != "" ? p_sStr + p_sSep : p_sStr;
			}
			catch (Exception p_objException)
			{
				throw new RMAppException(Globalization.GetString("Utilities.AddSep.GeneralError", p_iClientId), p_objException);
			}
			return sRetVal;
		}
	}
}