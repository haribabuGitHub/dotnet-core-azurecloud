// <copyright file="CustomTaskHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System.Xml;
    using Claims.Db;
    using Claims.Security;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// Custom Task Helper class.
    /// </summary>
    public class CustomTaskHelper
    {
        /// <summary>
        /// GetConfig.
        /// </summary>
        /// <param name="iTaskTypeId">iTaskTypeId.</param>
        /// <param name="objUser">objUser.</param>
        /// <returns>sCustomTaskTypeShortCode.</returns>
        public string GetConfig(int iTaskTypeId, UserLogin objUser)
        {
            string sConfig;
            XmlDocument xmlDocument;
            string sCustomTaskTypeShortCode = string.Empty;
            string querySQL = "SELECT CONFIG FROM TM_TASK_TYPE WHERE TASK_TYPE_ID =" + iTaskTypeId;
            using (DbReader reader = DbFactory.ExecuteReader(objUser.ConnectionStrings.TaskManagerDataSource, querySQL))
            {
                if (reader.Read())
                {
                    sConfig = reader.GetString("CONFIG");
                    xmlDocument = new XmlDocument();
                    xmlDocument.LoadXml(sConfig);
                    XmlNode taskNode = xmlDocument.SelectSingleNode("Task");
                    sCustomTaskTypeShortCode = taskNode.Attributes["CustomTaskTypeId"].Value;
                }
            }

            return sCustomTaskTypeShortCode;
        }

        /// <summary>
        /// ProcessCustomTask.
        /// </summary>
        /// <param name="customTask">customTask.</param>
        /// <param name="objUser">objUser.</param>
        public void ProcessCustomTask(CustomTask customTask, UserLogin objUser)
        {
            string sJobName = this.GetConfig(customTask.TaskManager.TaskType, objUser);
            CustomExtractHelper objCustomExtractHelper = new CustomExtractHelper();

            switch (sJobName.ToUpper())
            {
                case "EXTRACT":
                    objCustomExtractHelper.SaveCustomExtractOptionSet(customTask, objUser);
                    break;
            }
        }
    }
}
