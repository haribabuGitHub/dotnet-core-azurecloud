namespace Claims.UtilitiesAPI.Helpers.Scripts
{
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading.Tasks;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.UtilitiesAPI.Models.Scripts;
    using Claims.UtilitiesAPI.Scripts.Interfaces;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;

    /// <summary>
    /// Script Ediot.
    /// </summary>
    public class ScriptEditor : IScript
    {
        private readonly IConfiguration configKeys;
        private readonly ConnectionStrings connectionStringKeys;

        private const string DEFAULT_SUB_CODE = @"Sub {0}{1}( obj{1} As Riskmaster.Datamodel.{1} )

	' Write your code here.

End Sub";

        private const string DEFAULT_FUNCTION_CODE = @"Sub {0}{1}( obj{1} As Riskmaster.Datamodel.{1} )

	' Write your code here.
	
	' Good idea is to reset error collection
	g_ValErrors.Clear()

	' Sample code to add the error msg into the collection. 
	' g_ValErrors.add( ""UniqueErrorDescription"" , ""Put your error message here."" ) 

End Sub";

        /// <summary>
        /// Initializes a new instance of the <see cref="ScriptEditor"/> class.
        /// Constructor Call.
        /// </summary>
        /// <param name="configKeys">Configuration Keys.</param>
        public ScriptEditor(IConfiguration configKeys, IConnectionStringProvider connectionStringProvider)
        {
            this.configKeys = configKeys;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
        }

        /// <summary>
        /// Create the Script Record.
        /// </summary>
        /// <param name="script">Script Message.</param>
        /// <param name="userLogin">User Login Object.</param>
        /// <returns>Saved Record.</returns>
        public Script CreateScript(Script script, UserLogin userLogin)
        {
            StringBuilder sqlQuery = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                script.ScriptId = Utilities.GetNextUID(userLogin.objRiskmasterDatabase.ConnectionString, "VBS_SCRIPTS", userLogin.ClientId);

                sqlQuery.Append("INSERT INTO VBS_SCRIPTS(ROW_ID, TYPE, OBJECT_NAME, SCRIPT, DESCRIPTION, UPDATED_BY_USER, DTTM_RCD_LAST_UPD) VALUES" +
                    "(~row_idvar~, ~typevar~, ~namevar~, ~scriptvar~, ~descvar~, ~updatedbyvar~, ~dttmupdatedvar~)");

                string createdOn = Conversion.GetUIDate(script.CreatedOn, "1033", userLogin.ClientId, this.configKeys, this.connectionStringKeys);
                string modifiedOn = Conversion.GetUIDate(script.ModifiedOn, "1033", userLogin.ClientId, this.configKeys, this.connectionStringKeys);
                string description = string.Format("{0}|{1}|{2}|{3}", script.Author, createdOn, script.ModifiedBy, modifiedOn);

                dictParams.Add("row_idvar", script.ScriptId);
                dictParams.Add("typevar", script.Type);
                dictParams.Add("namevar", script.Name);
                dictParams.Add("scriptvar", script.ScriptText);
                dictParams.Add("descvar", description);
                dictParams.Add("updatedbyvar", userLogin.LoginName);
                dictParams.Add("dttmupdatedvar", Conversion.ToDbDateTime(DateTime.Now));

                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sqlQuery.ToString(), dictParams);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return script;
        }

        /// <summary>
        /// Delete the script record.
        /// </summary>
        /// <param name="scriptId">Script Id.</param>
        /// <param name="userLogin">User Login Object.</param>
        public void DeleteScript(int scriptId, UserLogin userLogin)
        {
            StringBuilder deleteSqlQuery = new StringBuilder();
            Dictionary<string, int> dictParams = new Dictionary<string, int>();
            try
            {
                deleteSqlQuery = deleteSqlQuery.Append("DELETE FROM VBS_SCRIPTS WHERE ROW_ID = ~row_id~");
                dictParams.Add("row_id", scriptId);
                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, deleteSqlQuery.ToString(), dictParams);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Get Script Record.
        /// </summary>
        /// <param name="scriptId">Script Id.</param>
        /// <param name="scriptType">Script Type.</param>
        /// <param name="scriptModel">Script Model.</param>
        /// <param name="userLogin">User Login Object.</param>
        /// <returns>Return Script Record.</returns>
        public Script GetScript(int scriptId, int scriptType, string scriptModel, UserLogin userLogin)
        {
            Script script = new Script();
            StringBuilder sql = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string createdOnDate = string.Empty;
            string modifiedOnDate = string.Empty;
            try
            {
                sql.Append("SELECT ROW_ID, TYPE, OBJECT_NAME NAME, SCRIPT, DESCRIPTION FROM VBS_SCRIPTS WHERE ROW_ID = ~row_id~");
                dictParams.Add("row_id", scriptId);
                using (DbReader rd = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql.ToString(), dictParams))
                {
                    if (rd.Read())
                    {
                        script.ScriptId = Conversion.ConvertObjToInt(rd.GetValue("ROW_ID"), userLogin.ClientId);
                        script.Type = Conversion.ConvertObjToInt(rd.GetValue("TYPE"), userLogin.ClientId);
                        script.ScriptText = Conversion.ConvertObjToStr(rd.GetValue("SCRIPT"));
                        script.Name = Conversion.ConvertObjToStr(rd.GetValue("NAME"));
                        string[] description = Conversion.ConvertObjToStr(rd.GetValue("DESCRIPTION")).Split("|");
                        script.Author = description[0];
                        if (!string.IsNullOrEmpty(description[1]))
                        {
                            string createdOn = Conversion.ToDbDateTime(DateTime.ParseExact(description[1], "MM/dd/yyyy", null));
                            createdOn = createdOn.Substring(0, 8);
                            createdOnDate = Conversion.GetUIDate(createdOn, userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, this.configKeys, this.connectionStringKeys);
                        }
                        script.CreatedOn = createdOnDate;

                        script.ModifiedBy = description[2];
                        if (!string.IsNullOrEmpty(description[3]))
                        {
                            string modifiedOn = Conversion.ToDbDateTime(DateTime.ParseExact(description[3], "MM/dd/yyyy", null));
                            modifiedOn = modifiedOn.Substring(0, 8);
                            modifiedOnDate = Conversion.GetUIDate(modifiedOn, userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, this.configKeys, this.connectionStringKeys);
                        }
                        script.ModifiedOn = modifiedOnDate;
                    }
                }

                if (scriptId <= 0)
                {
                    string format = Conversion.GetDateFormatForLanguageCode(userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, this.configKeys, this.connectionStringKeys);
                    script.Type = scriptType;
                    script.Name = scriptModel;
                    script.CreatedOn = DateTime.Now.ToString(format);
                    script.ScriptText = this.DefaultScript(scriptType, scriptModel);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return script;
        }

        /// <summary>
        /// Get Scripts.
        /// </summary>
        /// <param name="userLogin">userLogin</param>
        /// <returns>GetScripts.</returns>
        public List<Script> GetScripts(UserLogin userLogin)
        {
            List<Script> scriptList = null;
            StringBuilder sql = new StringBuilder();
            try
            {
                sql.Append("SELECT ROW_ID, TYPE, OBJECT_NAME NAME, SCRIPT, DESCRIPTION FROM VBS_SCRIPTS");
                using (DbReader rd = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql.ToString()))
                {
                    scriptList = new List<Script>();
                    while (rd.Read())
                    {
                        Script script = new Script();
                        script.ScriptId = rd.GetInt("ROW_ID");
                        script.Type = rd.GetInt("TYPE");
                        script.ScriptText = rd.GetString("SCRIPT");
                        script.Name = rd.GetString("NAME");
                        string[] description = rd.GetString("DESCRIPTION").Split("|");
                        script.Author = description[0];
                        if (description.Length == 2)
                        {
                            script.CreatedOn = description[1];
                        }

                        if (description.Length == 3)
                        {
                            script.ModifiedBy = description[2];
                        }

                        if (description.Length == 3)
                        {
                            script.ModifiedOn = description[3];
                        }

                        ////script.Options.Links = this.CreateAccessLinks(string.Empty);
                        scriptList.Add(script);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return scriptList;
        }

        /// <summary>
        /// Save  Script.
        /// </summary>
        /// <param name="script">Script Message.</param>
        /// <param name="userLogin">User Login Object.</param>
        /// <param name="authenticationToken">Auth Token.</param>
        /// <returns>Saved Script.</returns>
        public async Task<Script> SaveScript(Script script, UserLogin userLogin, string authenticationToken)
        {
            APIMessage apiMessage = new APIMessage();

            apiMessage = await this.CompileScript(script, userLogin, authenticationToken);
            script.Errors = new List<APIMessage>();
            script.Errors.Add(apiMessage);
            if (apiMessage.Type == MessageType.SUCCESS)
            {
                if (script.ScriptId > 0)
                {
                    this.UpdateScript(script, userLogin);
                }
                else
                {
                    Dictionary<string, object> dictParams = new Dictionary<string, object>
                        {
                            { "type", script.Type },
                            { "name", script.Name },
                        };
                    int count = Conversion.ConvertObjToInt(
                        DbFactory.ExecuteScalar(
                         userLogin.objRiskmasterDatabase.ConnectionString,
                         "SELECT COUNT(ROW_ID) FROM VBS_SCRIPTS WHERE TYPE = ~type~ AND OBJECT_NAME = ~name~",
                         dictParams),
                        userLogin.ClientId);

                    if (count == 0)
                    {
                        this.CreateScript(script, userLogin);
                    }
                }
            }

            return script;
        }

        /// <summary>
        /// Update Script Record.
        /// </summary>
        /// <param name="script">Script Message.</param>
        /// <param name="userLogin">User Login Object.</param>
        /// <returns>Saved Script.</returns>
        public Script UpdateScript(Script script, UserLogin userLogin)
        {
            StringBuilder sqlQuery = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();

            sqlQuery.Append("UPDATE VBS_SCRIPTS SET TYPE = ~typevar~, OBJECT_NAME = ~namevar~, SCRIPT = ~scriptvar~, " +
                "DESCRIPTION = ~descvar~, UPDATED_BY_USER = ~updatedbyvar~, DTTM_RCD_LAST_UPD = ~dttmupdatedvar~ WHERE ROW_ID = ~row_idvar~");

            string createdOn = Conversion.GetUIDate(script.CreatedOn, "1033", userLogin.ClientId, this.configKeys, this.connectionStringKeys);
            string modifiedOn = Conversion.GetUIDate(script.ModifiedOn, "1033", userLogin.ClientId, this.configKeys, this.connectionStringKeys);
            string description = string.Format("{0}|{1}|{2}|{3}", script.Author, createdOn, script.ModifiedBy, modifiedOn);

            dictParams.Add("typevar", script.Type);
            dictParams.Add("namevar", script.Name);
            dictParams.Add("scriptvar", script.ScriptText);
            dictParams.Add("descvar", description);
            dictParams.Add("updatedbyvar", userLogin.LoginName);
            dictParams.Add("dttmupdatedvar", Conversion.ToDbDateTime(DateTime.Now));
            dictParams.Add("row_idvar", script.ScriptId);

            DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sqlQuery.ToString(), dictParams);

            return script;
        }

        /// <summary>
        /// Create Script record.
        /// </summary>
        /// <param name="script">Script Message.</param>
        /// <param name="userLogin">User Login Object.</param>
        private void CreateScriptTemplate(Script script, UserLogin userLogin)
        {
            StringBuilder sqlQuery = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                script.ScriptId = Utilities.GetNextUID(userLogin.objRiskmasterDatabase.ConnectionString, "VBS_SCRIPTS", userLogin.ClientId);

                sqlQuery.Append("INSERT INTO VBS_SCRIPTS(ROW_ID, TYPE, OBJECT_NAME, SCRIPT, DESCRIPTION, UPDATED_BY_USER, DTTM_RCD_LAST_UPD) VALUES" +
                    "(~row_id~, ~type~, ~name~, ~script~, ~desc~, ~updatedby~, ~dttmupdated~)");

                string description = string.Format("{0}|{1}|{2}|{3})", script.Author, script.CreatedOn, script.ModifiedBy, script.ModifiedOn);

                dictParams.Add("row_id", script.ScriptId);
                dictParams.Add("type", script.Type);
                dictParams.Add("name", script.Name);
                dictParams.Add("script", script.ScriptText);
                dictParams.Add("desc", description);
                dictParams.Add("updatedby", userLogin.LoginName);
                dictParams.Add("dttmupdated", Conversion.ToDbDateTime(DateTime.Now));

                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sqlQuery.ToString(), dictParams);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Update Script Template.
        /// </summary>
        /// <param name="script">Script Message.</param>
        /// <param name="userLogin">User Login Object.</param>
        private void UpdateScriptTemplate(Script script, UserLogin userLogin)
        {
            StringBuilder sqlQuery = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {

                sqlQuery.Append("UPDATE VBS_SCRIPTS SET TYPE = ~type~, OBJECT_NAME = ~name~, SCRIPT = ~script~, " +
                    "DESCRIPTION = ~desc~, UPDATED_BY_USER = ~updatedby~, DTTM_RCD_LAST_UPD = ~dttmupdated~ WHERE ROW_ID = ~row_id~");

                string description = string.Format("{0}|{1}|{2}|{3})", script.Author, script.CreatedOn, script.ModifiedBy, script.ModifiedOn);

                dictParams.Add("row_id", script.ScriptId);
                dictParams.Add("type", script.Type);
                dictParams.Add("name", script.Name);
                dictParams.Add("script", script.ScriptText);
                dictParams.Add("desc", description);
                dictParams.Add("updatedby", userLogin.LoginName);
                dictParams.Add("dttmupdated", Conversion.ToDbDateTime(DateTime.Now));

                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sqlQuery.ToString(), dictParams);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Compile Script.
        /// </summary>
        /// <param name="script">Script Message.</param>
        /// <param name="userLogin">User Login Object.</param>
        /// <param name="authenticationToken">Auth Token.</param>
        /// <returns>Message.</returns>
        private async Task<APIMessage> CompileScript(Script script, UserLogin userLogin, string authenticationToken)
        {
            APIMessage apiMessage = new APIMessage();

            using (var httpClient = new HttpClient())
            {
                httpClient.BaseAddress = new Uri(this.configKeys.GetValue<string>("BaseUrl"));
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", authenticationToken.Replace("bearer", string.Empty));
                if (this.configKeys.GetValue<bool>("CloudDeployed"))
                {
                    httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(userLogin.ClientId.ToString()));
                }

                var content = new FormUrlEncodedContent(new[]
                {
                        new KeyValuePair<string, string>("ScriptId", script.ScriptId.ToString()),
                        new KeyValuePair<string, string>("Type", script.Type.ToString()),
                        new KeyValuePair<string, string>("Name", script.Type.ToString()),
                        new KeyValuePair<string, string>("ScriptText", script.ScriptText),
                        new KeyValuePair<string, string>("Author", script.Author),
                        new KeyValuePair<string, string>("CreatedOn", script.CreatedOn),
                        new KeyValuePair<string, string>("ModifiedBy", script.ModifiedBy),
                        new KeyValuePair<string, string>("ModifiedOn", script.ModifiedOn),
                });

                var response = httpClient.PostAsync("riskmasterapi/scripteditor/execute", content);
                {
                    if (response.Result.IsSuccessStatusCode)
                    {
                        apiMessage = JsonConvert.DeserializeObject<APIMessage>(response.Result.Content.ReadAsStringAsync().Result);
                    }
                    else
                    {
                        string errorMsg = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ?
                            Globalization.GetString("ResourceAPI.Get", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()) + " - " +
                            response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result;
                        throw new RMAppException(errorMsg);
                    }
                }
            }

            return apiMessage;
        }

        /// <summary>
        /// Default Script.
        /// </summary>
        /// <param name="iScriptType">iScriptType.</param>
        /// <param name="model">model.</param>
        /// <returns>Gets Default Script.</returns>
        private string DefaultScript(int iScriptType, string model)
        {
            string sInitial = string.Empty;
            string sDefaultCode = string.Empty;
            switch (iScriptType)
            {
                case 1:
                    sInitial = "ValC";
                    break;
                case 2:
                    sInitial = "CalcC";
                    break;
                case 3:
                    sInitial = "InitC";
                    break;
                case 4:
                    sInitial = "PSC";
                    break;
                case 5:
                    sInitial = "ASC";
                    break;
                case 6:
                    sInitial = "PDC";
                    break;
            }
            if (iScriptType != 1)
                sDefaultCode = string.Format(DEFAULT_SUB_CODE, sInitial, model);
            else
                sDefaultCode = string.Format(DEFAULT_FUNCTION_CODE, sInitial, model);

            return sDefaultCode;
        }
    }
}
