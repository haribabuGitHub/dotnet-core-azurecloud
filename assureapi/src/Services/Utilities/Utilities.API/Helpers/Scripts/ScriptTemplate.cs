// <copyright file="ScriptTemplate.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.Scripts
{
    using System.Collections.Generic;
    using System.Text;
    using Claims.Db;
    using Claims.Security;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using NetCore.AutoRegisterDi;
    using Utilities.Application;
    using Utilities.Application.Models.Scripts;

    /// <summary>
    /// Script Template.
    /// </summary>
    [RegisterAsTransient]
    public class ScriptTemplate : IScriptTemplate
    {
        /// <summary>
        /// configKeys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// hostingEnv.
        /// </summary>

        /// <summary>
        /// httpcontextaccessor.
        /// </summary>
        private readonly IHttpContextAccessor httpcontextaccessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="ScriptTemplate"/> class.
        /// </summary>
        /// <param name="configKeys">Config Keys.</param>
        /// <param name="httpcontextaccessor">Context accessor.</param>
        public ScriptTemplate(IConfiguration configKeys, IHttpContextAccessor httpcontextaccessor)
        {
            this.configKeys = configKeys;
            this.httpcontextaccessor = httpcontextaccessor;
        }

        /// <summary>
        /// Get Script Template.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>GetScriptTemplates.</returns>
        public ScriptTemplateList GetScriptTemplates(UserLogin userLogin)
        {
            StringBuilder sql = new StringBuilder();
            ScriptTemplateList templateList;

            templateList = new ScriptTemplateList
            {
                Embedded = new ScriptTemplateEditorList(),
            };
            templateList.Embedded.List = new List<Utilities.Application.Models.Scripts.ScriptTemplate>();
            sql.Append("SELECT TEMPLATE_ID, NAME, DESCRIPTION, BODY, SCRIPT_TYPE, FORM_TYPE, SCRIPT_NAME FROM SCRIPT_TEMPLATE");
            DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql.ToString());
            using (DbReader reader = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql.ToString()))
            {
                while (reader.Read())
                {
                    Utilities.Application.Models.Scripts.ScriptTemplate template = new Utilities.Application.Models.Scripts.ScriptTemplate
                    {
                        TemplateId = reader.GetInt32("TEMPLATE_ID"),
                        TemplateName = reader.GetString("NAME"),
                        TemplateDescription = reader.GetString("DESCRIPTION"),
                        Template = reader.GetString("BODY"),
                        ScriptType = reader.GetInt32("SCRIPT_TYPE"),
                        ScriptTitle = reader.GetString("SCRIPT_NAME"),
                        FormName = reader.GetString("FORM_TYPE"),
                    };
                    template.IconName = this.GetIconName(template.ScriptType);
                    templateList.Embedded.List.Add(template);
                }
            }

            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            templateList.Links = Utility.GetNavigationLinks(requestParams, 0, templateList.Embedded.List.Count, this.httpcontextaccessor, templateList.Embedded.List.Count, this.configKeys);

            return templateList;
        }

        private string GetIconName(int scriptType)
        {
            string iconName = "integration_instructions";

            switch (scriptType)
            {
                case 1:
                    iconName = "integration_instructions";
                    break;
                case 2:
                    iconName = "calculate";
                    break;
                case 3:
                    iconName = "settings_input_svideo";
                    break;
                case 4:
                    iconName = "turned_in";
                    break;
            }

            return iconName;
        }
    }
}
