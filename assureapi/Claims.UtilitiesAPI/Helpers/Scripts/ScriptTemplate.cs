
namespace Claims.UtilitiesAPI.Helpers.Scripts
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Claims.Db;
    using Claims.Security;
    using Claims.UtilitiesAPI.Scripts.Interfaces;

    public class ScriptTemplate : IScriptTemplate
    {
        public ScriptTemplate()
        {

        }
        public List<Models.Scripts.ScriptTemplate> GetScriptTemplates(UserLogin userLogin)
        {
            List<Models.Scripts.ScriptTemplate> templateList = null;
            StringBuilder sql = new StringBuilder();
            try
            {
                templateList = new List<Models.Scripts.ScriptTemplate>();

                sql.Append("SELECT TEMPLATE_ID, NAME, DESCRIPTION, BODY, SCRIPT_TYPE, FORM_TYPE, SCRIPT_NAME FROM SCRIPT_TEMPLATE");
                DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql.ToString());
                using (DbReader reader = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql.ToString()))
                {
                    while (reader.Read())
                    {
                        Models.Scripts.ScriptTemplate template = new Models.Scripts.ScriptTemplate();
                        template.TemplateId = reader.GetInt32("TEMPLATE_ID");
                        template.TemplateName = reader.GetString("NAME");
                        template.TemplateDescription = reader.GetString("DESCRIPTION");
                        template.Template = reader.GetString("BODY");
                        template.ScriptType = reader.GetInt32("SCRIPT_TYPE");
                        template.ScriptTitle = reader.GetString("SCRIPT_NAME");
                        template.FormName = reader.GetString("FORM_TYPE");
                        template.IconName = GetIconName(template.ScriptType);
                        templateList.Add(template);
                    }
                }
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
