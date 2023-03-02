// <copyright file="CustomTaskHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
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
                    sCustomTaskTypeShortCode = taskNode.Attributes["CustomTaskType"].Value;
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

        /// <summary>
        /// ValidateDate.
        /// </summary>
        /// <param name="objOptionsetField">objOptionsetField.</param>
        /// <param name="lsitDates">lsitDates.</param>
        /// <param name="objUser">objUser.</param>
        /// <returns>OptionsetField.</returns>
        public OptionsetField ValidateDate(OptionsetField objOptionsetField, List<string> lsitDates, UserLogin objUser)
        {
            if (lsitDates != null && lsitDates.Count > 0)
            {
                if (!DateTime.TryParseExact(lsitDates[0], "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                {
                    throw new RMAppException(Globalization.GetString("ValidateStartDateError1", objUser.ClientId));
                }
                else
                {
                    objOptionsetField.StartDate = lsitDates[0];
                }

                if (lsitDates[1] != null)
                {
                    if (!DateTime.TryParseExact(lsitDates[1], "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                    {
                        throw new RMAppException(Globalization.GetString("ValidateEndDateError1", objUser.ClientId));
                    }
                    else
                    {
                        objOptionsetField.EndDate = lsitDates[1];
                    }
                }
            }

            return objOptionsetField;
        }
    }
}
