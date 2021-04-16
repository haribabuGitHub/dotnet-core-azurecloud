
namespace Utilities.API.Helpers.Scripts
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Claims.Db;
    using Claims.Security;
    using Utilities.Application.Models.Scripts;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Interfaces;

    /// <summary>
    /// Script Template.
    /// </summary>
    public class ScriptTemplate : IScriptTemplate
    {
        /// <summary>
        /// configKeys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// hostingEnv.
        /// </summary>
        private readonly IWebHostEnvironment hostingEnv;

        /// <summary>
        /// httpcontextaccessor.
        /// </summary>
        private readonly IHttpContextAccessor httpcontextaccessor;

        public ScriptTemplate(IConfiguration configKeys, IWebHostEnvironment env, IHttpContextAccessor httpcontextaccessor)
        {
            this.configKeys = configKeys;
            this.hostingEnv = env;
            this.httpcontextaccessor = httpcontextaccessor;
        }

        /// <summary>
        /// Get Script Template.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>GetScriptTemplates.</returns>
        public ScriptTemplateList GetScriptTemplates(UserLogin userLogin)
        {
            ScriptTemplateList templateList = null;
            StringBuilder sql = new StringBuilder();
            try
            {
                templateList = new ScriptTemplateList();
                templateList.Embedded = new ScriptTemplateEditorList();
                templateList.Embedded.List = new List<Utilities.Application.Models.Scripts.ScriptTemplate>();
                sql.Append("SELECT TEMPLATE_ID, NAME, DESCRIPTION, BODY, SCRIPT_TYPE, FORM_TYPE, SCRIPT_NAME FROM SCRIPT_TEMPLATE");
                DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql.ToString());
                using (DbReader reader = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql.ToString()))
                {
                    while (reader.Read())
                    {
                        Utilities.Application.Models.Scripts.ScriptTemplate template = new Utilities.Application.Models.Scripts.ScriptTemplate();
                        template.TemplateId = reader.GetInt32("TEMPLATE_ID");
                        template.TemplateName = reader.GetString("NAME");
                        template.TemplateDescription = reader.GetString("DESCRIPTION");
                        template.Template = reader.GetString("BODY");
                        template.ScriptType = reader.GetInt32("SCRIPT_TYPE");
                        template.ScriptTitle = reader.GetString("SCRIPT_NAME");
                        template.FormName = reader.GetString("FORM_TYPE");
                        template.IconName = this.GetIconName(template.ScriptType);
                        templateList.Embedded.List.Add(template);
                    }
                }

                Dictionary<string, string> requestParams = new Dictionary<string, string>();
                templateList.Links = Utility.GetNavigationLinks(requestParams, 0, templateList.Embedded.List.Count(),
                this.httpcontextaccessor, templateList.Embedded.List.Count(), this.configKeys);
            }
            catch (Exception ex)
            {
                throw ex;
            }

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
