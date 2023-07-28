// <copyright file="CommonHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.Common
{
    using Claims.Security.Encryption;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net.Http.Headers;
    using System.Net.Http;
    using System.Reflection;
    using System.Threading.Tasks;
    using System.Xml.Serialization;
    using Microsoft.Extensions.Configuration;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using System.Xml;

    /// <summary>
    /// CommonHelper.
    /// </summary>
    public static class CommonHelper
    {
        /// <summary>
        /// DeserializeXML.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="xmlString"></param>
        /// <returns></returns>
        public static T DeserializeXML<T>(this string xmlString)
        {
            T returnValue = default;
            XmlSerializer serial = new XmlSerializer(typeof(T));
            using (StringReader reader = new StringReader(xmlString))
            {
                object result = serial.Deserialize(reader);

                if (result is T t)
                {
                    returnValue = t;
                }
            }
            return returnValue;
        }

        /// <summary>
        /// DictionaryToObject.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dict"></param>
        /// <returns></returns>
        public static T DictionaryToObject<T>(IDictionary<string, string> dict)
            where T : new()
        {
            var t = new T();
            PropertyInfo[] properties = t.GetType().GetProperties();

#pragma warning disable S3267 // Loops should be simplified with "LINQ" expressions
            foreach (PropertyInfo property in properties)
            {
                if (!dict.Any(x => x.Key.Equals(property.Name, StringComparison.InvariantCultureIgnoreCase)))
                {
                    continue;
                }

                KeyValuePair<string, string> item = dict.First(x => x.Key.Equals(property.Name, StringComparison.InvariantCultureIgnoreCase));
                Type tPropertyType = t.GetType().GetProperty(property.Name).PropertyType;
                Type newT = Nullable.GetUnderlyingType(tPropertyType) ?? tPropertyType;
                object newA = Convert.ChangeType(item.Value, newT);
                t.GetType().GetProperty(property.Name).SetValue(t, newA, null);
            }
#pragma warning restore S3267 // Loops should be simplified with "LINQ" expressions

            return t;
        }

        public static async Task<HttpResponseMessage> GetResourceRequestResponse(IConfiguration configKeys, int clientId, string authToken, string baseAddressKey, string url)
        {
            HttpResponseMessage httpResponseMessage = null;
            using (var httpClient = new HttpClient())
            {
                httpClient.BaseAddress = new Uri(configKeys.GetValue<string>(baseAddressKey));
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", authToken.Replace("bearer", string.Empty, StringComparison.InvariantCultureIgnoreCase));
                if (configKeys.GetValue<bool>("CloudDeployed"))
                {
                    httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(clientId.ToString()));
                }

                httpResponseMessage = await httpClient.GetAsync(url);
            }

            return httpResponseMessage;
        }

        /// <summary>Gets the security identifier.</summary>
        /// <param name="formname">The formname.</param>
        /// <returns>The security identifier.</returns>
        public static int GetSecurityId(string formname)
        {
            return formname.ToUpper() switch
            {
                "CLAIMGC" => 150,
                "CLAIMWC" => 3000,
                "CLAIMLC" => 4800000,
                "CLAIMDI" => 60000,
                "CLAIMHC" => 4700000,
                "CLAIMPC" => 40000,
                "CLAIMVA" => 6000,
                "EVENT" => 11000,
                _ => 0,
            };
        }

        public static string GetUserPrefXml(string p_connString, string p_userId)
        {
            string xml = string.Empty;
            string query = $"SELECT PREF_XML FROM USER_PREF_XML WHERE USER_ID={p_userId}";
            using (DbReader objReader = DbFactory.GetDbReader(p_connString, query))
            {
                if (objReader.Read())
                {
                    xml = objReader.GetValue("PREF_XML") is DBNull ? "<setting/>" : objReader.GetValue("PREF_XML").ToString();
                }
            }

            return xml;
        }

        public static XmlDocument LoadUserPrefXml(string p_connString, string p_userId)
        {
            XmlDocument prefXml = default;
            string xml = GetUserPrefXml(p_connString, p_userId);
            using DbConnection objConn = DbFactory.GetDbConnection(p_connString);
            objConn.Open();
            using DbCommand objCommand = objConn.CreateCommand();
            if (xml != string.Empty)
            {
                try
                {
                    prefXml = new XmlDocument();
                    prefXml.LoadXml(xml);
                }
                catch (Exception)
                {
                    string query = $"DELETE FROM USER_PREF_XML WHERE USER_ID={p_userId}";
                    objCommand.Parameters.Clear();
                    objCommand.CommandText = query;
                    objCommand.ExecuteNonQuery();
                }
            }

            return prefXml;
        }

        /// <summary>
        /// user to update the list of recent records when either a claim child is updated or the associated comment/enhc note is edited
        /// </summary>
        /// <param name="connectionString">conn string to RMX db</param>
        /// <param name="userId"></param>
        /// <param name="recordType">claim or event</param>
        /// <param name="recordId">claim id or event id</param>
        /// <param name="recordNumber"></param>
        public static void UpdateRecentRecords(string connectionString, string userId, string recordType, int recordId, string recordNumber, int clientId)
        {
            try
            {
                XmlDocument objPrefXml = LoadUserPrefXml(connectionString, userId);
                if (objPrefXml is not null)
                {
                    UpdateRecentRecords(userId, recordType, recordId, recordNumber, objPrefXml, connectionString);
                }
                else
                {
                    InsertRecentRecords(userId, recordType, recordId, recordNumber, connectionString);
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.RecentRecord", clientId),
                    p_objExp);
            }
        }

        /// <summary>
        /// user to update the list of recent records when either a claim child is updated or the associated comment/enhc note is edited
        /// </summary>
        /// <param name="p_connString">conn string to RMX db</param>
        /// <param name="p_userId"></param>
        /// <param name="p_recordType">claim or event</param>
        /// <param name="p_recordId">claim id or event id</param>
        public static void UpdateRecentRecords(string connectionString, string userId, string recordType, int recordId, int clientId)
        {
            string query = string.Empty;
            try
            {
                switch (recordType)
                {
                    case "claim":
                        query = $"SELECT CLAIM_NUMBER FROM CLAIM WHERE CLAIM_ID = {recordId}";
                        break;

                    case "event":
                        query = $"SELECT EVENT_NUMBER FROM EVENT WHERE EVENT_ID = {recordId}";
                        break;
                }

                string recordNumber;
                using DbReader objReader = DbFactory.GetDbReader(connectionString, query);
                if (objReader.Read())
                {
                    recordNumber = objReader.GetString(0);
                }
                else
                {
                    throw new RMAppException("Invalid record id");
                }

                UpdateRecentRecords(connectionString, userId, recordType, recordId, recordNumber, clientId);
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.RecentRecord", clientId),
                    p_objExp);
            }
        }

        private static void InsertRecentRecords(string p_userId, string p_recordType, int p_recordId, string recordNumber, string connectionString)
        {
            string xml = $"<setting><RecentRecords><record recordtype='{p_recordType}' recordid='{p_recordId}' recordnumber='{recordNumber}'/></RecentRecords></setting>";
            string query = $"INSERT INTO USER_PREF_XML(USER_ID,PREF_XML) VALUES({p_userId}, ~PXML~)";
            using DbConnection objConn = DbFactory.GetDbConnection(connectionString);
            objConn.Open();
            using DbCommand objCommand = objConn.CreateCommand();
            objCommand.Parameters.Clear();
            DbParameter objParam = objCommand.CreateParameter();
            objParam.Direction = System.Data.ParameterDirection.Input;
            objParam.Value = xml;
            objParam.ParameterName = "PXML";
            objParam.SourceColumn = "PREF_XML";
            objCommand.Parameters.Add(objParam);
            objCommand.CommandText = query;
            objCommand.ExecuteNonQuery();
        }

        /// <summary>
        /// Updates the recent records.
        /// </summary>
        /// <param name="p_userId">The p user identifier.</param>
        /// <param name="p_recordType">Type of the p record.</param>
        /// <param name="p_recordId">The p record identifier.</param>
        /// <param name="recordNumber">The record number.</param>
        /// <param name="objPrefXml">The object preference XML.</param>
        /// <param name="p_connString">The p connection string.</param>
        private static void UpdateRecentRecords(string p_userId, string p_recordType, int p_recordId, string recordNumber, XmlDocument objPrefXml, string p_connString)
        {
            XmlNode recentRecordNode = objPrefXml.SelectSingleNode("setting/RecentRecords");

            if (recentRecordNode != null)
            {
                XmlNode node = recentRecordNode.SelectSingleNode($"record[(@recordid='{p_recordId}') and (@recordtype='{p_recordType}')]");
                if (node != null)
                {
                    recentRecordNode.RemoveChild(node);
                }

                XmlNodeList recentRecordList = recentRecordNode.SelectNodes(string.Concat("record[@recordtype='", p_recordType, "']"));
                int recentRecordCount = recentRecordList.Count;

                if (recentRecordCount == 50)
                {
                    XmlNode tempNode = recentRecordList.Item(0);
                    recentRecordNode.RemoveChild(tempNode);
                }
            }
            else
            {
                recentRecordNode = objPrefXml.CreateNode(XmlNodeType.Element, "RecentRecords", null);
                objPrefXml.SelectSingleNode("setting").AppendChild(recentRecordNode);
            }

            XmlElement newRecentNode = objPrefXml.CreateElement("record");

            XmlAttribute recordType = objPrefXml.CreateAttribute("recordtype");
            recordType.Value = p_recordType;
            newRecentNode.Attributes.Append(recordType);

            XmlAttribute atbp_recordId = objPrefXml.CreateAttribute("recordid");
            atbp_recordId.Value = p_recordId.ToString();
            newRecentNode.Attributes.Append(atbp_recordId);

            XmlAttribute atbRecordNumber = objPrefXml.CreateAttribute("recordnumber");
            atbRecordNumber.Value = recordNumber;
            newRecentNode.Attributes.Append(atbRecordNumber);

            recentRecordNode.AppendChild(newRecentNode);

            string xml = objPrefXml.InnerXml;

            string query = "UPDATE USER_PREF_XML SET PREF_XML=~PXML~ WHERE USER_ID=" + p_userId;
            using DbConnection objConn = DbFactory.GetDbConnection(p_connString);
            objConn.Open();
            using DbCommand objCommand = objConn.CreateCommand();
            objCommand.Parameters.Clear();
            DbParameter objParam = objCommand.CreateParameter();
            objParam.Direction = System.Data.ParameterDirection.Input;
            objParam.Value = xml;
            objParam.ParameterName = "PXML";
            objParam.SourceColumn = "PREF_XML";
            objCommand.Parameters.Add(objParam);
            objCommand.CommandText = query;
            objCommand.ExecuteNonQuery();
        }

        /// <summary>
        /// Gets the lob code.
        /// </summary>
        /// <param name="module">The module.</param>
        /// <param name="lobCode">The lob code.</param>
        /// <returns></returns>
        public static string GetLobCode(int lobCode)
        {
            string module = string.Empty;
            switch (lobCode)
            {
                case 241:
                    module = "gc";
                    break;
                case 242:
                    module = "va";
                    break;
                case 243:
                    module = "wc";
                    break;
                case 844:
                    module = "di";
                    break;
                case 845:
                    module = "pc";
                    break;
                case 846:
                    module = "lc";
                    break;
                case 847:
                    module = "hc";
                    break;
            }

            return module;
        }
    }
}
