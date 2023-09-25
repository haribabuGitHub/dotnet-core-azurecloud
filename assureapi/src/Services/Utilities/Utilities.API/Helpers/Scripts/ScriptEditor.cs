// <copyright file="ScriptEditor.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.Scripts
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Globalization;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using DocumentFormat.OpenXml.Wordprocessing;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Utilities.Application;
    using Utilities.Application.Models.Scripts;

    /// <summary>
    /// Script Ediot.
    /// </summary>
    public class ScriptEditor : IScript
    {
        private const string DEFAULTSUBCODE = @"Sub {0}{1}( obj{1} As Riskmaster.Datamodel.{1} )

	' Write your code here.

End Sub";

        private const string DEFAULTFUNCTIONCODE = @"Sub {0}{1}( obj{1} As Riskmaster.Datamodel.{1} )

	' Write your code here.
	
	' Good idea is to reset error collection
	g_ValErrors.Clear()

	' Sample code to add the error msg into the collection. 
	' g_ValErrors.add( ""UniqueErrorDescription"" , ""Put your error message here."" ) 

End Sub";

        private readonly IConfiguration configKeys;

        /// <summary>
        /// Initializes a new instance of the <see cref="ScriptEditor"/> class.
        /// Constructor Call.
        /// </summary>
        /// <param name="configKeys">Configuration Keys.</param>
        public ScriptEditor(IConfiguration configKeys)
        {
            this.configKeys = configKeys;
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
            script.ScriptId = Utilities.GetNextUID(userLogin.objRiskmasterDatabase.ConnectionString, "VBS_SCRIPTS", userLogin.ClientId);
            sqlQuery.Append("INSERT INTO VBS_SCRIPTS(ROW_ID, TYPE, OBJECT_NAME, SCRIPT, DESCRIPTION, UPDATED_BY_USER, DTTM_RCD_LAST_UPD, DATE_CREATED, ADDED_BY_USER, DATE_MODIFIED, MODIFIED_BY_USER) ")
                .Append("VALUES ")
                .Append("(~row_idvar~, ~typevar~, ~namevar~, ~scriptvar~, ~descvar~, ~updatedbyvar~, ~dttmupdatedvar~, ~datecreatedvar~, ~addedbyuservar~, ~datemodifiedvar~, ~modifiedbyuservar~)");
            string createdOn = script.CreatedOn;
            string modifiedOn = script.ModifiedOn;
            string description = string.Format("{0}|{1}|{2}|{3}", script.Author, this.ToStanderdUiDateString(createdOn), script.ModifiedBy, this.ToStanderdUiDateString(modifiedOn));
            dictParams.Add("row_idvar", script.ScriptId);
            dictParams.Add("typevar", script.Type);
            dictParams.Add("namevar", script.Name);
            dictParams.Add("scriptvar", script.ScriptText);
            dictParams.Add("descvar", description);
            dictParams.Add("updatedbyvar", userLogin.LoginName);
            dictParams.Add("dttmupdatedvar", Conversion.ToDbDateTime(DateTime.Now));
            dictParams.Add("datecreatedvar", createdOn);
            dictParams.Add("addedbyuservar", script.Author);
            dictParams.Add("datemodifiedvar", modifiedOn);
            dictParams.Add("modifiedbyuservar", script.ModifiedBy);
            DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sqlQuery.ToString(), dictParams);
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
            deleteSqlQuery = deleteSqlQuery.Append("DELETE FROM VBS_SCRIPTS WHERE ROW_ID = ~row_id~");
            dictParams.Add("row_id", scriptId);
            DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, deleteSqlQuery.ToString(), dictParams);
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
            sql.Append("SELECT ROW_ID, TYPE, OBJECT_NAME NAME, SCRIPT, DESCRIPTION, MODIFIED_BY_USER, DATE_CREATED, ADDED_BY_USER, DATE_MODIFIED FROM VBS_SCRIPTS WHERE ROW_ID = ~row_id~");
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
                    script.Author = !string.IsNullOrEmpty(rd.GetString("ADDED_BY_USER")) ? rd.GetString("ADDED_BY_USER") : description[0];
                    script.CreatedOn = this.GetDateString(rd.GetString("DATE_CREATED"), description[1]);
                    script.ModifiedBy = !string.IsNullOrEmpty(rd.GetString("MODIFIED_BY_USER")) ? rd.GetString("MODIFIED_BY_USER") : description[2];
                    script.ModifiedOn = this.GetDateString(rd.GetString("DATE_MODIFIED"), description[3]);
                }
            }

            if (scriptId <= 0)
            {
                script.Type = scriptType;
                script.Name = scriptModel;
                script.CreatedOn = Conversion.ToDbDate(DateTime.Now);
                script.ScriptText = this.DefaultScript(scriptType, scriptModel);
            }

            return script;
        }

        /// <summary>
        /// Get Scripts.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="type">Script type Id.</param>
        /// <param name="pageSize">Records Per Page.</param>
        /// <param name="start">Start Page.</param>
        /// <returns>GetScripts.</returns>
        public EditorList GetScripts(UserLogin userLogin, int type = 0, int pageSize = 0, int start = 0)
        {
            string sql;
            sql = this.GetScriptEditorListQuery(type);
            EditorList editorList;
            if (type > 0)
            {
                editorList = this.GetListViewData(userLogin, sql, pageSize, start);
            }
            else
            {
                editorList = this.GetCardViewList(userLogin, sql);
            }

            return editorList;
        }

        /// <summary>
        /// Gets the card View Data.
        /// </summary>
        /// <param name="userLogin">User Object.</param>
        /// <param name="sql">SQL Query.</param>
        /// <returns>Return the data list.</returns>
        public EditorList GetCardViewList(UserLogin userLogin, string sql)
        {
            List<Script> scriptList = new List<Script>();
            EditorList editorList = new EditorList();
            using (DbReader rd = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql))
            {
                while (rd.Read())
                {
                    Script script = new Script
                    {
                        ScriptId = rd.GetInt("ROW_ID"),
                        Type = rd.GetInt("TYPE"),
                        ScriptText = rd.GetString("SCRIPT"),
                        Name = rd.GetString("NAME"),
                    };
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

                    scriptList.Add(script);
                }

                editorList.List = scriptList;
            }

            return editorList;
        }

        /// <summary>
        /// Gets the List View Data.
        /// </summary>
        /// <param name="userLogin">User Object.</param>
        /// <param name="sql">SQL Query.</param>
        /// <param name="pageSize">Page Size.</param>
        /// <param name="start">start.</param>
        /// <returns>Return the List View Data.</returns>
        public EditorList GetListViewData(UserLogin userLogin, string sql, int pageSize, int start)
        {
            List<Script> scriptList = new List<Script>();
            EditorList editorList = new EditorList();
            using (DataSet objDs = DbFactory.GetDataSet(userLogin.objRiskmasterDatabase.ConnectionString, sql, userLogin.ClientId))
            {
                int totalRecords = objDs.Tables[0].Rows.Count;
                int iTotalPages = ((totalRecords - 1) / pageSize) + 1;
                int iRowStart = (start - 1) * pageSize;
                int iRowEnd = iRowStart + pageSize;
                if (iRowEnd > (totalRecords - 1))
                {
                    iRowEnd = totalRecords;
                }

                for (int r = iRowStart; r < iRowEnd; r++)
                {
                    Script script = new Script
                    {
                        ScriptId = Conversion.ConvertObjToInt(objDs.Tables[0].Rows[r]["ROW_ID"], userLogin.ClientId),
                        Type = Conversion.ConvertObjToInt(objDs.Tables[0].Rows[r]["TYPE"],userLogin.ClientId),
                        ScriptText = Conversion.ConvertObjToStr(objDs.Tables[0].Rows[r]["SCRIPT"]),
                        Name = Conversion.ConvertObjToStr(objDs.Tables[0].Rows[r]["NAME"]),
                    };
                    string[] description = Conversion.ConvertObjToStr(objDs.Tables[0].Rows[r]["DESCRIPTION"]).Split("|");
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

                    scriptList.Add(script);
                }

                editorList.List = scriptList;
                editorList.RowStart = iRowStart;
                editorList.RowEnd = iRowEnd;
                editorList.TotalRecords = totalRecords;
                editorList.PageSize = pageSize;
                editorList.PageNumber = start;
                editorList.TotalPages = iTotalPages;
            }

            return editorList;
        }

        /// <summary>
        /// Gets the Script Editor Query.
        /// </summary>
        /// <param name="scriptId">Type Id.</param>
        /// <returns>return query.</returns>
        public string GetScriptEditorListQuery(int scriptId)
        {
            string sql;
            if (scriptId > 0)
            {
                sql = $"SELECT ROW_ID, TYPE, OBJECT_NAME NAME, SCRIPT, DESCRIPTION FROM VBS_SCRIPTS WHERE TYPE ={scriptId}";
            }
            else
            {
                sql = $"SELECT ROW_ID, TYPE, OBJECT_NAME NAME, SCRIPT, DESCRIPTION FROM VBS_SCRIPTS";
            }

            return sql;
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
            ApiMessage apiMessage = await this.CompileScript(script, userLogin, authenticationToken);
            script.Errors = new List<ApiMessage>
            {
                apiMessage,
            };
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
            sqlQuery.Append("UPDATE VBS_SCRIPTS SET TYPE = ~typevar~, OBJECT_NAME = ~namevar~, SCRIPT = ~scriptvar~, ")
                .Append("DESCRIPTION = ~descvar~, UPDATED_BY_USER = ~updatedbyvar~, DTTM_RCD_LAST_UPD = ~dttmupdatedvar~, ")
                .Append("ADDED_BY_USER = ~addedbyuservar~, DATE_CREATED = ~dtrcdaddedvar~, DATE_MODIFIED = ~dtrcdlastupdvar~, MODIFIED_BY_USER = ~modifiedbyuservar~ ")
                .Append("WHERE ROW_ID = ~row_idvar~");
            string createdOn = script.CreatedOn;
            string modifiedOn = script.ModifiedOn;
            string description = string.Format("{0}|{1}|{2}|{3}", script.Author, this.ToStanderdUiDateString(createdOn), script.ModifiedBy, this.ToStanderdUiDateString(modifiedOn));
            dictParams.Add("typevar", script.Type);
            dictParams.Add("namevar", script.Name);
            dictParams.Add("scriptvar", script.ScriptText);
            dictParams.Add("descvar", description);
            dictParams.Add("updatedbyvar", userLogin.LoginName);
            dictParams.Add("dttmupdatedvar", Conversion.ToDbDateTime(DateTime.Now));
            dictParams.Add("addedbyuservar", script.Author);
            dictParams.Add("dtrcdaddedvar", createdOn);
            dictParams.Add("dtrcdlastupdvar", modifiedOn);
            dictParams.Add("modifiedbyuservar", script.ModifiedBy);
            dictParams.Add("row_idvar", script.ScriptId);
            DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sqlQuery.ToString(), dictParams);
            return script;
        }

        /// <summary>
        /// Compile Script.
        /// </summary>
        /// <param name="script">Script Message.</param>
        /// <param name="userLogin">User Login Object.</param>
        /// <param name="authenticationToken">Auth Token.</param>
        /// <returns>Message.</returns>
        private Task<ApiMessage> CompileScript(Script script, UserLogin userLogin, string authenticationToken)
        {
            ApiMessage apiMessage;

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
                if (response.Result.IsSuccessStatusCode)
                {
                    apiMessage = JsonConvert.DeserializeObject<ApiMessage>(response.Result.Content.ReadAsStringAsync().Result);
                }
                else
                {
                    string errorMsg = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ?
                        Globalization.GetString("ResourceAPI.Get", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()) + " - " +
                        response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result;
                    throw new RMAppException(errorMsg);
                }
            }

            return Task.FromResult(apiMessage);
        }

        /// <summary>
        /// Default Script.
        /// </summary>
        /// <param name="iScriptType">iScriptType.</param>
        /// <param name="model">model.</param>
        /// <returns>Gets Default Script.</returns>
        private string DefaultScript(int iScriptType, string model)
        {
            string sInitial = iScriptType switch
            {
                1 => "ValC",
                2 => "CalcC",
                3 => "InitC",
                4 => "PSC",
                5 => "ASC",
                6 => "PDC",
                _ => string.Empty,
            };
            string sDefaultCode = iScriptType != 1
                ? string.Format(DEFAULTSUBCODE, sInitial, model)
                : string.Format(DEFAULTFUNCTIONCODE, sInitial, model);

            return sDefaultCode;
        }

        private string GetDateString(string newDate, string existingDate)
        {
            if (!string.IsNullOrEmpty(newDate))
            {
                return newDate.Substring(0, 8);
            }

            if (!string.IsNullOrEmpty(existingDate))
            {
                return Conversion.ToDbDate(Conversion.ToDate(existingDate));
            }

            return string.Empty;
        }

        private string ToStanderdUiDateString(string dateString)
        {
            if (string.IsNullOrEmpty(dateString))
            {
                return string.Empty;
            }

            DateTime dateTime = DateTime.ParseExact(dateString, "yyyyMMdd", CultureInfo.InvariantCulture);
            return dateTime.ToString("MM/dd/yyyy");
        }
    }
}