// <copyright file="ImportFeeScheduleHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Utilities.API.Helpers
{
    using System.Xml.Linq;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Utilities.Application.Models.ImportFeeSchedule;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// ImportFeeScheduleHelper.
    /// </summary>
    public static class ImportFeeScheduleHelper
    {
        /// <summary>
        /// GetMessageTemplate.
        /// </summary>
        /// <returns>XElement.</returns>
        public static XElement GetMessageTemplate()
        {
            XElement oTemplate = XElement.Parse(@"
            <Message>
                <Authorization>27551b50-b2f4-4381-a669-d514e21ce3cf</Authorization>
                <Call>
                    <Function></Function>
                </Call>
                <Document>
                </Document>
            </Message>
            ");

            return oTemplate;
        }

        /// <summary>
        /// Delete Import Fee Schedule.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="brsImportScheduleAdaptor">The brsImportScheduleAdaptor.</param>
        /// <returns>bool.</returns>
        internal static bool DeleteImportFeeSchedule(UserLogin objUserLogin, IBrsImportScheduleAdaptor brsImportScheduleAdaptor)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            brsImportScheduleAdaptor.DeleteFiles(objUserLogin, ref businessAdaptorErrors);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return true;
        }

        /// <summary>
        /// ImportFiles.
        /// </summary>
        /// <param name="importFilesModel">importFilesModel.</param>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <param name="brsImportScheduleAdaptor">brsImportScheduleAdaptor.</param>
        /// <returns>bool.</returns>
        internal static bool ImportFiles(ImportFilesModel importFilesModel, UserLogin objUserLogin, IBrsImportScheduleAdaptor brsImportScheduleAdaptor)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            brsImportScheduleAdaptor.UploadBRSFeeScheuldeFile(importFilesModel, objUserLogin, ref businessAdaptorErrors);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return true;
        }
    }
}
