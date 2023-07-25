using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using Claims.Db;
using Claims.Common;
using System.Security.Cryptography;
using Claims.ExceptionTypes;

namespace Claims.JwtAuthenticator
{
    /// <summary>
    /// Author : vbisht7
    /// Date : 29 June, 2016
    /// Implements helper methods for JWT
    /// </summary>
    public class JwtAuthHelper
    {
        #region "Variables"     
        //pass this dynamically through Layer 1
        private readonly string _connectionString;

        StringBuilder sSQL = null;
        #endregion
        readonly Func<int, DateTime, string> ExpirationUTC = (lifeTimeMinutes, now) => lifeTimeMinutes.Equals(-1) ? DateTime.MaxValue.ToString("yyyyMMddHHmmss") : now.AddMinutes(lifeTimeMinutes).ToString("yyyyMMddHHmmss");

        /// <summary>
        /// Author : vbisht7
        /// Date : 29 June, 2016
        /// Initializes a new instance of the JwtAuthHelper class.
        /// Set ConnectionString
        /// </summary>
        /// <param name="connectionString"></param>
        public JwtAuthHelper(string sessionConnectionString)
        {
            _connectionString = sessionConnectionString;
        }

        #region "Set Update by minutes option"

        /// <summary>
        /// Author : vbisht7
        /// Date : 29 June, 2016
        /// Get LifeTime for Audience saved in DB
        /// </summary>
        /// <param name="audience"></param>
        /// <returns></returns>
        public async Task<double> GetAudienceLifeTime(string audience)
        {
            sSQL = new StringBuilder();

            try
            {
                Dictionary<string, object> dictParams = new Dictionary<string, object>();
                sSQL.AppendFormat("SELECT LIFETIME FROM JWT_AUDIENCE_CONFIG WHERE NAME = {0}", "~audience~");
                dictParams.Add("audience", audience);
                double.TryParse(DbFactory.ExecuteScalar(_connectionString, Convert.ToString(sSQL), dictParams).ToString(), out double lifeTimeInMinutes);
                sSQL.Clear();

                if (lifeTimeInMinutes > 0)
                {
                    return await Task.FromResult<double>(lifeTimeInMinutes);
                }
                else
                {
                    return await Task.FromResult<double>(0);
                }
            }
            finally
            {
                sSQL = null;
            }
        }

        /// <summary>
        /// Author : vbisht7
        /// Date : 29 June, 2016
        /// Find Audience from Audience Config table
        /// </summary>
        /// <param name="audienceId"></param>
        /// <returns></returns>
        public Audience FindAudience(string audienceId)
        {
            sSQL = new StringBuilder();
            try
            {
                Dictionary<string, object> dictParams = new Dictionary<string, object>();
                sSQL.AppendFormat("SELECT ID, SECRET, LIFETIME, ALLOWED_ORIGIN, IS_DATA_COLLECTION FROM JWT_AUDIENCE_CONFIG WHERE ACTIVE = 1 AND NAME = {0}", "~audienceId~");
                dictParams.Add("audienceId", audienceId);
                List<Audience> lstAudience = new List<Audience>();
                using (DbReader objRdr = DbFactory.ExecuteReader(_connectionString, Convert.ToString(sSQL), dictParams))
                {
                    while (objRdr.Read())
                    {
                        Audience objAudience = new Audience
                        {
                            AudienceId = Convert.ToString(objRdr["ID"]),
                            EncryptedSecret = Convert.ToString(objRdr["SECRET"]),
                            LifeTime = Convert.ToDouble(objRdr["LIFETIME"]),
                            AllowedOrigin = Convert.ToString(objRdr["ALLOWED_ORIGIN"]),
                            Name = audienceId,
                            IsRMDataCollection = objRdr.GetBoolean("IS_DATA_COLLECTION")
                        };
                        if (!string.IsNullOrEmpty(objAudience.AudienceId) && !string.IsNullOrEmpty(objAudience.EncryptedSecret)
                        && !string.IsNullOrEmpty(objAudience.Name))
                            lstAudience.Add(objAudience);
                    }
                }

                //Find respective clientId in Audience List
                if (lstAudience.Count > 0)
                {
                    //if clientId exists then return audience object
                    var item = lstAudience.FirstOrDefault(m => m.Name == audienceId);
                    return item;
                }
                return null;
            }
            finally
            {
                sSQL = null;
            }
        }

        #endregion

        #region "Validate Methods"

        /// <summary>
        /// Renew JWT if Session Exists
        /// </summary>
        /// <param name="strSessionID"></param>
        /// <returns></returns>
        public bool RenewJWT(string strSessionID, int clientId, ref string dataCollection)
        {
            dataCollection = string.Empty;
            bool isSessionExists = SessionExists(_connectionString, strSessionID, clientId);
            if (!isSessionExists)
            {
                return false;
            }

            Dictionary<string, object> dictParams = new Dictionary<string, object>();

            var jwtLifeTime = DbFactory.ExecuteScalar(_connectionString, String.Format("SELECT JWT_AUDIENCE_CONFIG.LIFETIME FROM JWT JOIN JWT_AUDIENCE_CONFIG ON JWT.AUDIENCE = JWT_AUDIENCE_CONFIG.NAME WHERE  AUDIENCE='rmAUX' AND JWT.CLIENT_ID = '{0}'", strSessionID));
            if (jwtLifeTime != null && int.TryParse(jwtLifeTime.ToString(), out int lifeTimeMinutes))
            {
                string sqlQuery = "UPDATE JWT SET EXPIRES_UTC = ~EXPIRES_UTC~ WHERE CLIENT_ID = ~result~";
                DateTime now = DateTime.UtcNow;
                dictParams.Add("EXPIRES_UTC", ExpirationUTC(lifeTimeMinutes, now));
                dictParams.Add("result", strSessionID);
                return DbFactory.ExecuteNonQuery(_connectionString, Convert.ToString(sqlQuery), dictParams) > 0;
            }
            else
            {
                bool IsDataCollection = false;
                DateTime nowDate = DateTime.UtcNow;
                Dictionary<string, object> dicParams = new Dictionary<string, object>();
                string checkquery = "SELECT JWT_AUDIENCE_CONFIG.IS_DATA_COLLECTION FROM JWT JOIN JWT_AUDIENCE_CONFIG ON JWT.AUDIENCE = JWT_AUDIENCE_CONFIG.NAME AND JWT.CLIENT_ID = ~CLIENTID~";
                dicParams.Add("CLIENTID", strSessionID);
                using (DbReader queryDbrdr = DbFactory.ExecuteReader(_connectionString, checkquery, dicParams))
                {
                    if (queryDbrdr.Read())
                    {
                        IsDataCollection = queryDbrdr.GetBoolean("IS_DATA_COLLECTION");
                    }
                }
                if (IsDataCollection)
                {
                    string query = "SELECT 1 FROM JWT WHERE JWT.EXPIRES_UTC < ~PRESENTDATE~ AND JWT.CLIENT_ID = ~SESSIONID~";
                    dicParams.Add("PRESENTDATE", nowDate.ToString("yyyyMMddHHmmss"));
                    dicParams.Add("SESSIONID", strSessionID);
                    using DbReader dBrdr = DbFactory.ExecuteReader(_connectionString, query, dicParams);
                    if (!dBrdr.Read())
                    {
                        return true;
                    }
                    
                    dataCollection = "RMDataCollection";
                    return false;
                }
                else
                {
                    string checkQry = String.Format(" SELECT 1 FROM JWT WHERE AUDIENCE <> 'rmAUX' AND CLIENT_ID = '{0}'", strSessionID);
                    using DbReader rdr = DbFactory.ExecuteReader(_connectionString, checkQry);
                    if (rdr.Read())
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        private static bool SessionExists(string strConnString, string strSessionID, int p_iClientId)
        {
            bool blnSessionExists = false;

            int intSessionRowID = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(strConnString, string.Format("SELECT SESSION_ROW_ID FROM SESSIONS JOIN JWT ON SID = CLIENT_ID WHERE SID = '{0}' AND EXPIRES_UTC >= '{1}'", strSessionID, DateTime.UtcNow.ToString("yyyyMMddHHmmss"))), p_iClientId);

            if (intSessionRowID != 0)
            {
                blnSessionExists = true;
            } // if

            return blnSessionExists;
        }

        /// <summary>
        /// Author : vbisht7
        /// Date : 29 June, 2016
        /// Validate JWT through DB
        /// Now RenewJWT() is used
        /// </summary>
        /// <param name="objJWTModel"></param>
        /// <returns></returns>
        public async Task<bool> ValidateJWT(JwtModel objJWTModel)
        {
            sSQL = new StringBuilder();
            //Get from Config , once merged with RMA          

            try
            {
                Dictionary<string, object> dictParams = new Dictionary<string, object>();
                //Check for Oracle
                if (DbFactory.GetDatabaseType(_connectionString) == eDatabaseType.DBMS_IS_ORACLE)
                {
                    sSQL.AppendFormat("SELECT ID FROM JWT WHERE PROTECTED_TICKET = '{0}' AND To_TimeStamp(EXPIRES_UTC,'YYYY-MM-DD HH24:MI:SS')  > To_TimeStamp('{1}','YYYY-MM-DD HH24:MI:SS') ", objJWTModel.PROTECTED_TOKEN, objJWTModel.ISSUED_UTC);
                }
                else
                {
                    //If Subject exists then check Exp time
                    sSQL.AppendFormat("SELECT ID FROM JWT WHERE PROTECTED_TICKET = '{0}' AND CONVERT(DATETIME,STUFF(STUFF(STUFF(EXPIRES_UTC, 9, 0, ' '), 12, 0, ':'), 15, 0, ':'))  > CONVERT(DATETIME,STUFF(STUFF(STUFF('{1}', 9, 0, ' '), 12, 0, ':'), 15, 0, ':')) ", objJWTModel.PROTECTED_TOKEN, objJWTModel.ISSUED_UTC);
                }

                bool tokenIdExists = int.TryParse(Convert.ToString(DbFactory.ExecuteScalar(_connectionString, Convert.ToString(sSQL), dictParams)), out int result);

                if (!tokenIdExists && result.Equals(default))
                {
                    return await Task.FromResult<bool>(false);
                }
                else
                {
                    DateTime newExpiredUtc = DateTime.ParseExact(objJWTModel.ISSUED_UTC, "yyyyMMddHHmmss", null);
                    double lifeTimeForAudience = await GetAudienceLifeTime(objJWTModel.AUDIENCE);
                    dictParams = new Dictionary<string, object>();
                    sSQL = new StringBuilder();
                    sSQL.AppendFormat("UPDATE JWT SET EXPIRES_UTC = {0} WHERE ID = {1}", "~EXPIRES_UTC~", "~result~");
                    dictParams.Add("EXPIRES_UTC", newExpiredUtc.AddMinutes(lifeTimeForAudience).ToString("yyyyMMddHHmmss"));
                    dictParams.Add("result", result);
                    return await Task.FromResult<bool>(DbFactory.ExecuteNonQuery(_connectionString, Convert.ToString(sSQL), dictParams) > 0);
                }
            }
            finally
            {
                sSQL = null;
            }
        }

        /// <summary>
        /// Author : vbisht7
        /// Date : 29 June, 2016
        /// Get object to save in DB table
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public static JwtModel GetJWTModelInstance(string sessionId, string token, string audience, double lifeTime)
        {
            JwtModel objJWTModel = new JwtModel();
            DateTime now = DateTime.UtcNow;
            objJWTModel.AUDIENCE = audience;
            objJWTModel.CLIENT_ID = sessionId;
            objJWTModel.ISSUED_UTC = now.ToString("yyyyMMddHHmmss");
            objJWTModel.EXPIRES_UTC = lifeTime.Equals(-1) ? DateTime.MaxValue.ToString("yyyyMMddHHmmss") : now.AddMinutes(lifeTime).ToString("yyyyMMddHHmmss");
            objJWTModel.PROTECTED_TOKEN = token;
            return objJWTModel;
        }

        /// <summary>
        /// Author : vbisht7
        /// Date : 29 June, 2016
        /// Save JWT in DB
        /// </summary>
        /// <param name="objJWTModel"></param>
        /// <returns></returns>
        public async Task<bool> SaveJWT(JwtModel objJWTModel)
        {
            sSQL = new StringBuilder();

            try
            {
                Dictionary<string, object> dictParams = new Dictionary<string, object>();

                //final check if objJWTModel.CLIENT_ID is not null
                if (string.IsNullOrEmpty(objJWTModel.CLIENT_ID))
                {
                    throw new RMAppException("Session ID found null");
                }

                //IF CLIENT_ID exists then UPDATE, else INSERT
                sSQL.Append("SELECT COUNT(ID) FROM JWT WHERE PROTECTED_TICKET = ~PROTECTED_TICKET~ AND AUDIENCE = ~AUDIENCE~");
                dictParams.Add("PROTECTED_TICKET", objJWTModel.PROTECTED_TOKEN);
                dictParams.Add("AUDIENCE", objJWTModel.AUDIENCE);
                int.TryParse(Convert.ToString(DbFactory.ExecuteScalar(_connectionString, Convert.ToString(sSQL), dictParams)), out int result);
                sSQL.Clear();
                dictParams = new Dictionary<string, object>();

                if (result.Equals(default))
                {
                    if (DbFactory.GetDatabaseType(_connectionString) == eDatabaseType.DBMS_IS_ORACLE)
                    {
                        //oracle 
                        bool bRowId = int.TryParse(DbFactory.ExecuteScalar(_connectionString, "SELECT SEQ_JWT_ID.NEXTVAL FROM DUAL").ToString(), out int intRowID);
                        if (bRowId)
                        {
                            sSQL = sSQL.Append("INSERT INTO JWT ( ID, CLIENT_ID, AUDIENCE, ISSUED_UTC, EXPIRES_UTC, PROTECTED_TICKET)");
                            sSQL = sSQL.AppendFormat(" VALUES ({0},{1},{2},{3},{4},{5})", "~ID~", "~CLIENT_ID~",
                                "~AUDIENCE~", "~ISSUED_UTC~", "~EXPIRES_UTC~", "~PROTECTED_TOKEN~");
                            dictParams.Add("ID", intRowID);
                        }
                        else
                        {
                            throw new InvalidCastException("Cast from Object to Int failed for JWT Id");
                        }
                    }
                    else
                    {
                        //sql
                        sSQL = sSQL.Append("INSERT INTO JWT ( CLIENT_ID, AUDIENCE, ISSUED_UTC, EXPIRES_UTC, PROTECTED_TICKET)");
                        sSQL = sSQL.AppendFormat(" VALUES ({0},{1},{2},{3},{4})", "~CLIENT_ID~",
                            "~AUDIENCE~", "~ISSUED_UTC~", "~EXPIRES_UTC~", "~PROTECTED_TOKEN~");
                    }

                    dictParams.Add("CLIENT_ID", objJWTModel.CLIENT_ID);
                    dictParams.Add("AUDIENCE", objJWTModel.AUDIENCE);
                    dictParams.Add("ISSUED_UTC", objJWTModel.ISSUED_UTC);
                    dictParams.Add("EXPIRES_UTC", objJWTModel.EXPIRES_UTC);
                    dictParams.Add("PROTECTED_TOKEN", objJWTModel.PROTECTED_TOKEN);
                }
                else
                {
                    //do nothing // or keep it for creation of new jwt code
                    return await Task.FromResult<bool>(true);
                }

                return await Task.FromResult<bool>(DbFactory.ExecuteNonQuery(_connectionString, Convert.ToString(sSQL), dictParams) > 0);
            }
            finally
            {
                sSQL = null;
            }
        }

        /// <summary>
        /// Creates the audience.
        /// </summary>
        /// <param name="audience">The audience.</param>
        /// <returns></returns>
        public bool CreateAudience(Audience audience, out string errorMessage)
        {
            errorMessage = string.Empty;
            sSQL = new StringBuilder();
            try
            {
                Dictionary<string, object> dictParams = new Dictionary<string, object>();
                sSQL.Append("SELECT COUNT(ID) FROM JWT_AUDIENCE_CONFIG WHERE NAME = ~NAME~");
                dictParams.Add("NAME", audience.Name);
                int.TryParse(Convert.ToString(DbFactory.ExecuteScalar(_connectionString, Convert.ToString(sSQL), dictParams)), out int result);
                sSQL.Clear();
                dictParams = new Dictionary<string, object>();

                if (result.Equals(default))
                {
                    int.TryParse(DbFactory.ExecuteScalar(_connectionString, "SELECT MAX(ID) FROM JWT_AUDIENCE_CONFIG").ToString(), out int intRowID);
                    sSQL.Append("INSERT INTO JWT_AUDIENCE_CONFIG ( ID, NAME, SECRET, LIFETIME, ALLOWED_ORIGIN, ACTIVE, IS_DATA_COLLECTION)")
                    .Append(" VALUES (~ID~, ~NAME~, ~SECRET~, ~LIFETIME~, ~ALLOWED_ORIGIN~, ~ACTIVE~, ~DATACOLLECTION~)");

                    dictParams.Add("ID", intRowID + 1);
                    dictParams.Add("NAME", audience.Name);
                    dictParams.Add("SECRET", audience.EncryptedSecret);
                    dictParams.Add("LIFETIME", audience.LifeTime);
                    dictParams.Add("ALLOWED_ORIGIN", audience.AllowedOrigin);
                    dictParams.Add("ACTIVE", 1);
                    dictParams.Add("DATACOLLECTION", audience.IsRMDataCollection);

                    return DbFactory.ExecuteNonQuery(_connectionString, sSQL.ToString(), dictParams) > 0;
                }
                else
                {
                    errorMessage = "AudienceAllreadyExists";
                    return false;
                }
            }
            catch
            {
                errorMessage = "ErrorCreatingAudience";
                return false;
            }
        }

        /// <summary>
        /// Updates the audience.
        /// </summary>
        /// <param name="audience">The audience.</param>
        /// <returns></returns>
        public bool UpdateAudience(Audience audience)
        {
            sSQL = new StringBuilder();
            try
            {
                Dictionary<string, object> dictParams = new Dictionary<string, object>();

                sSQL.Append("SELECT COUNT(ID) FROM JWT_AUDIENCE_CONFIG WHERE NAME = ~NAME~");
                dictParams.Add("NAME", audience.Name);
                int.TryParse(Convert.ToString(DbFactory.ExecuteScalar(_connectionString, Convert.ToString(sSQL), dictParams)), out int result);
                sSQL.Clear();
                dictParams = new Dictionary<string, object>();

                if (!result.Equals(default))
                {
                    string ISSUED_UTC = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
                    string sqlQuery = "UPDATE JWT SET ISSUED_UTC =~ISSUED_UTC~ , EXPIRES_UTC = ~EXPIRES_UTC~ WHERE AUDIENCE = ~AUDIENCENAME~";
                    dictParams.Add("ISSUED_UTC", ISSUED_UTC);
                    DateTime now = DateTime.UtcNow;
                    dictParams.Add("EXPIRES_UTC", audience.LifeTime.Equals(-1) ? DateTime.MaxValue.ToString("yyyyMMddHHmmss") : now.AddMinutes(audience.LifeTime).ToString("yyyyMMddHHmmss"));
                    dictParams.Add("AUDIENCENAME", audience.Name);
                    DbFactory.ExecuteNonQuery(_connectionString, Convert.ToString(sqlQuery), dictParams);
                    dictParams.Clear();
                    sSQL.Append("UPDATE JWT_AUDIENCE_CONFIG SET LIFETIME= ~LIFETIME~ , ALLOWED_ORIGIN = ~ALLOWED_ORIGIN~ , ACTIVE= ~ACTIVE~, IS_DATA_COLLECTION = ~DATACOLLECTION~ WHERE ID = ~TOKENID~");
                    dictParams.Add("LIFETIME", audience.LifeTime);
                    dictParams.Add("ALLOWED_ORIGIN", audience.AllowedOrigin);
                    dictParams.Add("ACTIVE", audience.IsActive ? 1 : 0);
                    dictParams.Add("DATACOLLECTION", audience.IsRMDataCollection);
                    dictParams.Add("TOKENID", audience.AudienceId);


                    return DbFactory.ExecuteNonQuery(_connectionString, sSQL.ToString(), dictParams) > 0;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets the token list.
        /// </summary>
        /// <returns>The token list.</returns>
        public List<Tuple<int, string, int, string, bool, string, string, Tuple<int>>> GetTokenList()
        {
            sSQL = new StringBuilder();
            List<Tuple<int, string, int, string, bool, string, string, Tuple<int>>> tokens = new List<Tuple<int, string, int, string, bool, string, string, Tuple<int>>>();
            sSQL.Append("SELECT JWT_AUDIENCE_CONFIG.ID, NAME, LIFETIME, ALLOWED_ORIGIN, ACTIVE, PROTECTED_TICKET , EXPIRES_UTC, JWT.ID AS JWTID, EXPIRES_UTC")
                .Append(" FROM JWT_AUDIENCE_CONFIG ");
            sSQL.Append(" INNER JOIN JWT ON JWT_AUDIENCE_CONFIG.NAME = JWT.AUDIENCE LEFT JOIN SESSIONS ON JWT.CLIENT_ID = SESSIONS.SID")
                .Append(" WHERE SESSIONS.SID IS NOT NULL AND NAME <> 'rmAUX'");

            using (DbReader reader = DbFactory.GetDbReader(this._connectionString, sSQL.ToString()))
            {
                while (reader.Read())
                {
                    bool isActive = Conversion.ConvertObjToBool(reader.GetValue("ACTIVE"), default);
                    Tuple<int, string, int, string, bool, string, string, Tuple<int>> token = Tuple.Create(reader.GetInt("ID"), reader.GetString("NAME"), reader.GetInt("LIFETIME"), reader.GetString("ALLOWED_ORIGIN"), isActive, reader.GetString("PROTECTED_TICKET"), reader.GetString("EXPIRES_UTC"), reader.GetInt("JWTID"));
                    tokens.Add(token);
                }
            }

            return tokens;
        }

        public List<Tuple<int, string, int, string, bool, bool>> GetAudienceList()
        {
            List<Tuple<int, string, int, string, bool, bool>> tokens = new List<Tuple<int, string, int, string, bool, bool>>();
            string sqlQuery = "SELECT JWT_AUDIENCE_CONFIG.ID, NAME, LIFETIME, ALLOWED_ORIGIN, ACTIVE, IS_DATA_COLLECTION FROM JWT_AUDIENCE_CONFIG WHERE NAME <> 'rmAUX'";

            using (DbReader reader = DbFactory.GetDbReader(this._connectionString, sqlQuery))
            {
                while (reader.Read())
                {
                    bool isActive = Conversion.ConvertObjToBool(reader.GetValue("ACTIVE"), default);
                    Tuple<int, string, int, string, bool, bool> token = Tuple.Create(reader.GetInt("ID"), reader.GetString("NAME"), reader.GetInt("LIFETIME"), reader.GetString("ALLOWED_ORIGIN"), isActive, reader.GetBoolean("IS_DATA_COLLECTION"));
                    tokens.Add(token);
                }
            }

            return tokens;
        }

        /// <summary>
        /// Gets the token list.
        /// </summary>
        /// <returns>The token list.</returns>
        public Tuple<int, string, int, string, bool, string, string> GetToken(int tokenId)
        {
            sSQL = new StringBuilder();
            Tuple<int, string, int, string, bool, string, string> token = null;
            sSQL.Append("SELECT JWT_AUDIENCE_CONFIG.ID, NAME, LIFETIME, ALLOWED_ORIGIN, ACTIVE, PROTECTED_TICKET , CLIENT_ID")
                .Append(" FROM JWT_AUDIENCE_CONFIG ")
                .Append(" JOIN JWT ON JWT_AUDIENCE_CONFIG.NAME = JWT.AUDIENCE WHERE NAME <> 'rmAUX' AND JWT_AUDIENCE_CONFIG.ID = ~TOKENID~");

            Dictionary<string, object> dictParams = new Dictionary<string, object>
                {
                    { "TOKENID", tokenId }
                };

            using (DbReader reader = DbFactory.ExecuteReader(this._connectionString, sSQL.ToString(), dictParams))
            {
                if (reader.Read())
                {
                    bool isActive = Conversion.ConvertObjToBool(reader.GetValue("ACTIVE"), default);
                    token = Tuple.Create(reader.GetInt("ID"), reader.GetString("NAME"), reader.GetInt("LIFETIME"), reader.GetString("ALLOWED_ORIGIN"), isActive, reader.GetString("PROTECTED_TICKET"), reader.GetString("CLIENT_ID"));
                }
            }

            return token;
        }

        /// <summary>
        /// Gets the token list.
        /// </summary>
        /// <returns>The token list.</returns>
        public bool DeleteAudience(int tokenId)
        {
            sSQL = new StringBuilder();
            Tuple<string, int> token = null;
            List<Tuple<string, int>> tokens = new List<Tuple<string, int>>();
            DbTransaction transaction = default;
            sSQL.Append("SELECT JWT_AUDIENCE_CONFIG.NAME, SESSIONS.SESSION_ROW_ID")
                .Append(" FROM JWT_AUDIENCE_CONFIG LEFT JOIN JWT ON JWT_AUDIENCE_CONFIG.NAME= JWT.AUDIENCE")
                .Append(" LEFT JOIN SESSIONS ON SESSIONS.SID = JWT.CLIENT_ID WHERE JWT_AUDIENCE_CONFIG.NAME <> 'rmAUX' AND JWT_AUDIENCE_CONFIG.ID = ~TOKENID~");

            Dictionary<string, object> dictParams = new Dictionary<string, object>
                {
                    { "TOKENID", tokenId }
                };

            using (DbReader reader = DbFactory.ExecuteReader(this._connectionString, sSQL.ToString(), dictParams))
            {
                while (reader.Read())
                {
                    token = Tuple.Create(reader.GetString("NAME"), reader.GetInt("SESSION_ROW_ID"));
                    tokens.Add(token);
                }
            }

            using DbConnection connection = DbFactory.GetDbConnection(this._connectionString);
            try
            {
                connection.Open();
                DbCommand command = connection.CreateCommand();
                transaction = connection.BeginTransaction();
                command.Transaction = transaction;
                command.CommandText = string.Format("DELETE FROM SESSIONS_X_BINARY WHERE SESSION_ROW_ID IN ({0})", string.Join(",", tokens.Select(x => x.Item2)));
                command.ExecuteNonQuery();
                command.CommandText = string.Format("DELETE FROM SESSIONS WHERE SESSION_ROW_ID IN ({0})", string.Join(",", tokens.Select(x => x.Item2)));
                command.ExecuteNonQuery();
                command.CommandText = string.Format("DELETE FROM JWT WHERE AUDIENCE IN ({0})", string.Join(",", tokens.Select(x => string.Format("'{0}'", x.Item1))));
                command.ExecuteNonQuery();
                command.CommandText = string.Format("DELETE FROM JWT_AUDIENCE_CONFIG WHERE NAME IN ({0})", string.Join(",", tokens.Select(x => string.Format("'{0}'", x.Item1))));
                command.ExecuteNonQuery();
                transaction.Commit();
                return true;
            }
            catch (Exception)
            {
                if (transaction is object)
                {
                    transaction.Rollback();
                }

                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tokenId"></param>
        /// <returns></returns>
        public bool DeleteTicket(List<Tuple<int, int>> tokens)
        {
            sSQL = new StringBuilder();
            DbTransaction transaction = default;
            using DbConnection connection = DbFactory.GetDbConnection(this._connectionString);
            try
            {
                connection.Open();
                DbCommand command = connection.CreateCommand();
                transaction = connection.BeginTransaction();
                command.Transaction = transaction;
                command.CommandText = string.Format("DELETE FROM SESSIONS_X_BINARY WHERE SESSION_ROW_ID IN ({0})", string.Join(",", tokens.Select(x => x.Item2)));
                command.ExecuteNonQuery();
                command.CommandText = string.Format("DELETE FROM SESSIONS WHERE SESSION_ROW_ID IN ({0})", string.Join(",", tokens.Select(x => x.Item2)));
                command.ExecuteNonQuery();
                command.CommandText = string.Format("DELETE FROM JWT WHERE ID IN ({0})", string.Join(",", tokens.Select(x => string.Format("'{0}'", x.Item1))));
                command.ExecuteNonQuery();
                transaction.Commit();
                return true;
            }
            catch (Exception)
            {
                if (transaction is object)
                {
                    transaction.Rollback();
                }

                return false;
            }
        }

        /// <summary>
        /// Author : vbisht7
        /// Date : 29 June, 2016
        /// Get bytes from string
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static byte[] GetBytes(string str)
        {
            byte[] bytes = new byte[str.Length * sizeof(char)];
            System.Buffer.BlockCopy(str.ToCharArray(), 0, bytes, 0, bytes.Length);
            return bytes;
        }

        public static string GenerateSecret(string toEncrypt)
        {
            byte[] keyArray;
            if (string.IsNullOrEmpty(toEncrypt) || toEncrypt.Length < 8)
            {
                toEncrypt = Guid.NewGuid().ToString();
            }

            byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(toEncrypt);

            string key = "RiskmasterSecret";
            keyArray = UTF8Encoding.UTF8.GetBytes(key);

#pragma warning disable S5547 // Cipher algorithms should be robust
            TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider
#pragma warning restore S5547 // Cipher algorithms should be robust
            {
                Key = keyArray,
                Mode = CipherMode.ECB,
                Padding = PaddingMode.PKCS7
            };

            ICryptoTransform cTransform = tdes.CreateEncryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            tdes.Clear();
            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }
        #endregion       

    }
}