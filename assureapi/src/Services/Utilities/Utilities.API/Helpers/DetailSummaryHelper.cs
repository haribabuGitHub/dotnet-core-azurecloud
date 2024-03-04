// <copyright file="DetailSummaryHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Xml;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Utilities.Application.Models.DetailSummary;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// DetailSummaryHelper.
    /// </summary>
    public class DetailSummaryHelper
    {
        /// <summary>
        /// Get the Summary Report Details.
        /// </summary>
        /// <param name="objCustomModel">Query Parameter Model.</param>
        /// <param name="objUser">User login.</param>
        /// <param name="detailSummary">detail summary interface.</param>
        /// <returns>Summary Report Details.</returns>
        public GridColumnResult GetDetailSummaryResult(QueryParameterModel objCustomModel, UserLogin objUser, IDetailSummary detailSummary)
        {
            List<StateResult> state = new ();
            GridColumnResult columnlist = new ();
            BusinessAdaptorErrors businessAdaptorErrors = new (objUser.ClientId);
            XmlDocument xmlDocumentOut = new ();
            detailSummary.GetSummary(objCustomModel, ref xmlDocumentOut, ref businessAdaptorErrors, objUser);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(!string.IsNullOrEmpty(businessAdaptorErrors[0].oException.Message) ? businessAdaptorErrors[0].oException.Message : businessAdaptorErrors[0].oException.InnerException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.InnerText))
            {
                XmlNode node = xmlDocumentOut.SelectNodes("//NewDataSet/Table")[0];
                foreach (XmlElement ele in node.ChildNodes)
                {
                    StateResult objResponse = new ()
                    {
                        HeaderName = ele.Name.Contains('_') ? ele.Name.Replace('_', ' ') : ele.Name,
                        Field = ele.Name.ToLower(),
                        ColId = ele.Name.ToLower(),
                        Enablehiding = true,
                        Allowfilter = true,
                        MinWidth = 150,
                        Width = 300,
                    };
                    state.Add(objResponse);
                }

                columnlist.Columns = state;
            }

            return columnlist;
        }

        /// <summary>
        /// Get the QueryData.
        /// </summary>
        /// <param name="objCustomModel">Query Parameter Model.</param>
        /// <param name="objUser">User login.</param>
        /// <param name="detailSummary">detail summary interface.</param>
        /// <returns>Summary Report Details.</returns>
        public DetailSummaryList GetQueryData(QueryParameterModel objCustomModel, UserLogin objUser, IDetailSummary detailSummary)
        {
            DetailSummaryList objResult = new ();
            try
            {
                BusinessAdaptorErrors businessAdaptorErrors = new (objUser.ClientId);
                XmlDocument xmlDocumentOut = new ();
                detailSummary.GetSummary(objCustomModel, ref xmlDocumentOut, ref businessAdaptorErrors, objUser);
                if (businessAdaptorErrors.Count > 0)
                {
                    throw new RMAppException(!string.IsNullOrEmpty(businessAdaptorErrors[0].oException.Message) ? businessAdaptorErrors[0].oException.Message : businessAdaptorErrors[0].oException.InnerException.Message);
                }

                objResult.Embedded = new Application.Models.DetailSummary.DetailSummary
                {
                    Details = GetSummaryTableDetails(xmlDocumentOut, objUser),
                };
            }
            catch (Exception ex)
            {
                ApiMessage objApiMessage = new ()
                {
                    Message = ex.Message,
                    Type = MessageType.ERROR,
                };
                objResult.Errors.Add(objApiMessage);
            }

            return objResult;
        }

        /// <summary>
        /// gets the summary details.
        /// </summary>
        /// <returns>returns summary table details.</returns>
        private static List<Dictionary<string, string>> GetSummaryTableDetails(XmlDocument xmlDoc, UserLogin objUserLogin)
        {
            List<Dictionary<string, string>> details = new ();
            Dictionary<string, string> keyValuePairs;
            foreach (XmlNode node in xmlDoc.SelectNodes("//NewDataSet/Table"))
            {
                keyValuePairs = new Dictionary<string, string>();
                foreach (XmlElement ele in node.ChildNodes)
                {
                    keyValuePairs.Add(ele.Name.ToLower(), ele.InnerText);
                }

                details.Add(keyValuePairs);
            }

            if (details.Count == 0)
            {
                throw new RMAppException(Globalization.GetString("DetailSummary.NoRecords", objUserLogin.ClientId));
            }

            return details;
        }
    }
}