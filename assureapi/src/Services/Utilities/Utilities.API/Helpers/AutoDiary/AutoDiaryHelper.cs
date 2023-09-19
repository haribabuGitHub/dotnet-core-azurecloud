// <copyright file="AutoDiaryHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Utilities.API.Helpers.AutoDiary
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.AutoDiary;
    using Utilities.Application.Models.Supplements;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// AutoDiaryHelper.
    /// </summary>
    public static class AutoDiaryHelper
    {
        /// <summary>
        /// Get AutoDiaryList.
        /// </summary>
        /// <param name="objUserLogin">The userlogin object.</param>
        /// <param name="configKeys">The configkeys.</param>
        /// <param name="connectionStringKeys">The connectionstring keys.</param>
        /// <param name="autoDiaryAdaptor">The autodiary adaptor.</param>
        /// <param name="pageSize">Page Size.</param>
        /// <param name="start">Start.</param>
        /// <param name="viewType">ViewType.</param>
        /// <returns>Returns The List.</returns>
        internal static AutoDiaryListResponse GetAutoDiaryList(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IAutoDiaryAdaptor autoDiaryAdaptor, int pageSize, int start, string viewType)
        {
            AutoDiaryListResponse autoDiaryListResponse = new AutoDiaryListResponse();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlTemplate;
            XmlDocument xmlDocumentOut = new XmlDocument();
            xmlTemplate = AutoDiaryTemplateHelper.InputDocForAutoDiary(pageSize, start, viewType);
            autoDiaryAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                WpaAutoDiariesList response = xmlDocumentOut.OuterXml.DeserializeXML<WpaAutoDiariesList>();
                autoDiaryListResponse = new AutoDiaryListResponse()
                {
                    Listrow = DiaryListResponse(response.Listrow, response.Paging),
                };
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return autoDiaryListResponse;
        }

        /// <summary>
        /// Delete autodiary.
        /// </summary>
        /// <param name="objUserLogin">The userlogin object.</param>
        /// <param name="clientId">The clientId.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="autoDiaryAdaptor">The autoDiaryAdaptor.</param>
        /// <param name="autoDiaryId">The autoDiaryId.</param>
        /// <returns>Delete the autodiary.</returns>
        internal static bool DeleteAutoDiary(UserLogin objUserLogin, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IAutoDiaryAdaptor autoDiaryAdaptor, int autoDiaryId)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(clientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            bool success = autoDiaryAdaptor.Delete(ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys, autoDiaryId);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return success;
        }

        private static DiaryListRow DiaryListResponse(List<AutoDiaryRow> listrow, Paging paging = null)
        {
            DiaryListRow listDiaryRow = new DiaryListRow
            {
                AutoDiaryList = listrow.OrderBy(x => x.AutoName).ToList(),
            };
            if (paging != null)
            {
                listDiaryRow.RowStart = paging.RowStart;
                listDiaryRow.RowEnd = paging.RowEnd;
                listDiaryRow.TotalRecords = paging.TotalRecords;
                listDiaryRow.PageSize = paging.PageSize;
                listDiaryRow.PageNumber = paging.PageNumber;
                listDiaryRow.TotalPages = paging.TotalPages;
            }

            return listDiaryRow;
        }
    }
}
