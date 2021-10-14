// <copyright file="LeavePlanHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Utilities.API.Helpers
{
    using System.Collections.Generic;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.LeavePlan;
    using Utilities.Application.Models.MaintenanceMode;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// LeavePlanHelper.
    /// </summary>
    public static class LeavePlanHelper
    {
        /// <summary>
        /// Get Load Leave Plans.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="leavePlanAdaptor">The leavePlanAdaptor.</param>
        /// <returns>Maintenance Mode.</returns>
        internal static LeavePlanList LoadLeavePlans(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ILeavePlanAdaptor leavePlanAdaptor)
        {
            LeavePlanList leavePlanResponse = new LeavePlanList();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();

            leavePlanAdaptor.LoadLeavePlans(ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlNode xLeavePlanValues = xmlDocumentOut.SelectSingleNode("//LeavePlans");
                if (xLeavePlanValues != null)
                {
                    leavePlanResponse.LeavePlansList = LeavePlanHelper.FillLeavePlanCombo(xLeavePlanValues);
                }
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return leavePlanResponse;
        }

        /// <summary>
        /// FillLeavePlanCombo.
        /// </summary>
        /// <param name="xmlNode">xmlNode.</param>
        /// <returns>leavePlans.</returns>
        internal static List<LeavePlan> FillLeavePlanCombo(XmlNode xmlNode)
        {
            LeavePlan listItem;
            List<LeavePlan> leavePlans = new List<LeavePlan>();
            if (xmlNode != null && xmlNode.InnerXml != "0")
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xmlNode.InnerXml);
                XmlNodeList xmlNodeList = doc.SelectNodes("//leaveplan/option");
                foreach (XmlNode objdoc in xmlNodeList)
                {
                    string tableLabel = objdoc.InnerText;
                    string tableValue = objdoc.Attributes["value"].Value;
                    listItem = new LeavePlan()
                    {
                        Value = tableValue,
                        Label = tableLabel,
                    };
                    leavePlans.Add(listItem);
                }
            }

            return leavePlans;
        }

        /// <summary>
        /// UpdateLeaveHistory.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="leavePlanAdaptor">The leavePlanAdaptor.</param>
        /// <param name="planId">The plan identifier.</param>
        /// <returns>output of Update Leave Records.</returns>
        internal static bool UpdateLeaveHistory(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ILeavePlanAdaptor leavePlanAdaptor, int planId)
        {
            XmlDocument objXmlOut = new XmlDocument();
            bool output;

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);

            output = leavePlanAdaptor.UpdateLeaveHistory(planId, ref objXmlOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return output;
        }

        /// <summary>
        /// UpdateLeaveRecords.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="leavePlanAdaptor">The leavePlanAdaptor.</param>
        /// <param name="planId">The plan identifier.</param>
        /// <returns>output of update leave records.</returns>
        internal static bool UpdateLeaveRecords(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ILeavePlanAdaptor leavePlanAdaptor, int planId)
        {
            XmlDocument objXmlOut = new XmlDocument();
            bool output;

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);

            output = leavePlanAdaptor.UpdateLeaveRecords(planId, ref objXmlOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return output;
        }

        /// <summary>
        /// InputDocForLeavePlan.
        /// </summary>
        /// <returns>InputDoc For Leave Plan.</returns>
        internal static XmlDocument InputDocForLeavePlan()
        {
            XElement templateObject = XElement.Parse(@"
             <LeavePlans>         
             </LeavePlans>
            ");
            var xmlDocument = new XmlDocument();
            using (var xmlReader = templateObject.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
        }
    }
}
