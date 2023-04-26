// <copyright file="AutoAssignAdjusterHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Utilities.API.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Security;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.AspNetCore.Http;
    using Utilities.Application.Models.AutoAssignAdjuster;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// AutoAssignAdjusterHelper Class.
    /// </summary>
    public static class AutoAssignAdjusterHelper
    {
        /// <summary>
        /// Gets the na plan details.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="nonAvailScreenAdaptor">The non avail screen adaptor.</param>
        /// <param name="rowId">The row identifier.</param>
        /// <param name="adjusterID">The adjuster identifier.</param>
        /// <returns>ListrowNonAvailPlan.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">GetNAPlanDetails exception.</exception>
        internal static ListrowNonAvailPlan GetNAPlanDetails(UserLogin userLogin, INonAvailScreenAdaptor nonAvailScreenAdaptor, string rowId, string adjusterID)
        {
            ListrowNonAvailPlan nonAvailPlan = new ListrowNonAvailPlan();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            nonAvailScreenAdaptor.Get(InputTemplateforGetNAPlan(rowId, adjusterID), ref xmlDocumentOut, ref businessAdaptorErrors, userLogin);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                NAPlanDetailsSerialization serializedList = xmlDocumentOut.OuterXml.DeserializeXML<NAPlanDetailsSerialization>();
                nonAvailPlan = FormatNAPlanDetails(serializedList);
            }

            return nonAvailPlan;
        }

        /// <summary>
        /// Deletes the na plan details.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="nonAvailScreenAdaptor">The non avail screen adaptor.</param>
        /// <param name="rowId">The row identifier.</param>
        /// <param name="adjusterID">The adjuster identifier.</param>
        /// <returns>Return Status.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">DeleteNAPlanDetails exception.</exception>
        internal static bool DeleteNAPlanDetails(UserLogin userLogin, INonAvailScreenAdaptor nonAvailScreenAdaptor, string rowId, string adjusterID)
        {
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            bool success = nonAvailScreenAdaptor.Delete(InputTemplateforNAPlanDelete(rowId, adjusterID), ref xmlDocumentOut, ref businessAdaptorErrors, userLogin);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return success;
        }

        /// <summary>
        /// Saves the na plan details.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="nonAvailScreenAdaptor">The non avail screen adaptor.</param>
        /// <param name="adjusterID">The adjuster identifier.</param>
        /// <param name="nonAvailPlan">The non avail plan.</param>
        /// <returns>Return Status.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">SaveNAPlanDetails exception.</exception>
        internal static bool SaveNAPlanDetails(UserLogin userLogin, INonAvailScreenAdaptor nonAvailScreenAdaptor, string adjusterID, ListrowNonAvailPlan nonAvailPlan)
        {
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            bool success = nonAvailScreenAdaptor.Save(InputTemplateforSaveNAPlan(adjusterID, nonAvailPlan), ref xmlDocumentOut, ref businessAdaptorErrors, userLogin);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return success;
        }

        /// <summary>
        /// Saves the automatic assign adjuster details.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="adjusterScreenAdaptor">The adjuster screen adaptor.</param>
        /// <param name="adjusterDetails">The adjuster details.</param>
        /// <returns>Return Status.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">SaveAutoAssignAdjusterDetails exception.</exception>
        internal static bool SaveAutoAssignAdjusterDetails(UserLogin userLogin, IAdjusterScreenAdaptor adjusterScreenAdaptor, AutoAssignAdjusterDetails adjusterDetails)
        {
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            bool success = adjusterScreenAdaptor.Save(InputTemplateforSaveAutoAssignAdjusterDetails(adjusterDetails), ref xmlDocumentOut, ref businessAdaptorErrors, userLogin);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return success;
        }

        /// <summary>
        /// Gets the automatic assign adjuster details.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="adjusterScreenAdaptor">The adjuster screen adaptor.</param>
        /// <param name="autoAssignId">The automatic assign identifier.</param>
        /// <returns>AutoAssignAdjusterDetails.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">GetAutoAssignAdjusterDetails exception.</exception>
        internal static AutoAssignAdjusterDetails GetAutoAssignAdjusterDetails(UserLogin userLogin, IAdjusterScreenAdaptor adjusterScreenAdaptor, string autoAssignId)
        {
            AutoAssignAdjusterDetails autoAssignAdjusterDetails = new AutoAssignAdjusterDetails();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            adjusterScreenAdaptor.Get(InputTemplateforAutoAssignAdjuster(autoAssignId), ref xmlDocumentOut, ref businessAdaptorErrors, userLogin);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                AutoAssignAdjusterDetailsSerialization serializedList = xmlDocumentOut.OuterXml.DeserializeXML<AutoAssignAdjusterDetailsSerialization>();
                autoAssignAdjusterDetails = FormatAutoAssignAdjusterDetails(serializedList);
            }

            return autoAssignAdjusterDetails;
        }

        /// <summary>
        /// Deletes the automatic assign adjuster details.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="adjusterScreenAdaptor">The adjuster screen adaptor.</param>
        /// <param name="autoAssignId">The automatic assign identifier.</param>
        /// <returns>Return Status.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">DeleteAutoAssignAdjusterDetails exception.</exception>
        internal static bool DeleteAutoAssignAdjusterDetails(UserLogin userLogin, IAdjusterScreenAdaptor adjusterScreenAdaptor, string autoAssignId)
        {
            bool success;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            success = adjusterScreenAdaptor.Delete(InputTemplateforAutoAssignAdjusterDelete(autoAssignId), ref xmlDocumentOut, ref businessAdaptorErrors, userLogin);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return success;
        }

        /// <summary>
        /// Reloads the non available plan.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="adjusterScreenAdaptor">The adjuster screen adaptor.</param>
        /// <param name="autoAssignId">The automatic assign identifier.</param>
        /// <param name="request">The request.</param>
        /// <returns>AutoAssignAdjusterDetails.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">ReloadNonAvailablePlan exception.</exception>
        internal static AutoAssignAdjusterDetails ReloadNonAvailablePlan(UserLogin userLogin, IAdjusterScreenAdaptor adjusterScreenAdaptor, string autoAssignId, HttpRequest request)
        {
            AutoAssignAdjusterDetails autoAssignAdjusterDetails = new AutoAssignAdjusterDetails();
            Dictionary<string, string> requestParams = CommonFunctions.GetQueryStrings(request);
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            adjusterScreenAdaptor.ReloadNonAvailPlan(InputTemplateforReloadNAPlan(autoAssignId, requestParams), ref xmlDocumentOut, ref businessAdaptorErrors, userLogin);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                AutoAssignAdjusterDetailsSerialization serializedList = xmlDocumentOut.OuterXml.DeserializeXML<AutoAssignAdjusterDetailsSerialization>();
                autoAssignAdjusterDetails = FormatAutoAssignAdjusterDetails(serializedList);
            }

            return autoAssignAdjusterDetails;
        }

        /// <summary>
        /// Gets the automatic assign adjuster list.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="adjusterScreensAdaptor">The adjuster screens adaptor.</param>
        /// <returns>AutoAssignAdjusterList.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">GetAutoAssignAdjusterList exception.</exception>
        internal static AutoAssignAdjusterList GetAutoAssignAdjusterList(UserLogin userLogin, IAdjusterScreensAdaptor adjusterScreensAdaptor)
        {
            AutoAssignAdjusterList autoAssignAdjusterList = new AutoAssignAdjusterList();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            adjusterScreensAdaptor.Get(InputTemplateforAutoAssignAdjusterList(), ref xmlDocumentOut, ref businessAdaptorErrors, userLogin);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                AdjusterScreensListSerialization serializedList = xmlDocumentOut.OuterXml.DeserializeXML<AdjusterScreensListSerialization>();
                List<AutoAssignAdjuster> adjusters = new List<AutoAssignAdjuster>();
                adjusters.AddRange(serializedList.Listrow);

                autoAssignAdjusterList.Embedded = new AutoAssignAdjusters() { AutoAssignAdjuster = adjusters };
                List<int> highlightIndex = Enumerable.Range(0, autoAssignAdjusterList.Embedded.AutoAssignAdjuster.Count).Where(i => autoAssignAdjusterList.Embedded.AutoAssignAdjuster[i].RowId == "0").ToList();
                highlightIndex.ForEach(index => autoAssignAdjusterList.Embedded.AutoAssignAdjuster[index - 1].HighlightRow = true);
                autoAssignAdjusterList.Embedded.AutoAssignAdjuster.RemoveAll(t => t.RowId == "0");
            }

            return autoAssignAdjusterList;
        }

        /// <summary>
        /// Formats the na plan details.
        /// </summary>
        /// <param name="serializedList">The serialized list.</param>
        /// <returns>ListrowNonAvailPlan.</returns>
        private static ListrowNonAvailPlan FormatNAPlanDetails(NAPlanDetailsSerialization serializedList)
        {
            ListrowNonAvailPlan nonAvailPlan = new ListrowNonAvailPlan();
            foreach (ControlNAPlan item in serializedList.Control)
            {
                switch (item.Name)
                {
                    case "RowID":
                        nonAvailPlan.RowId = item.Text;
                        break;
                    case "sDate":
                        nonAvailPlan.SDate = item.Text;
                        break;
                    case "sTime":
                        nonAvailPlan.STime = item.Text;
                        break;
                    case "eDate":
                        nonAvailPlan.EDate = item.Text;
                        break;
                    case "eTime":
                        nonAvailPlan.ETime = item.Text;
                        break;
                }
            }

            return nonAvailPlan;
        }

        /// <summary>
        /// Formats the automatic assign adjuster details.
        /// </summary>
        /// <param name="serializedList">The serialized list.</param>
        /// <returns>AutoAssignAdjusterDetails.</returns>
        private static AutoAssignAdjusterDetails FormatAutoAssignAdjusterDetails(AutoAssignAdjusterDetailsSerialization serializedList)
        {
            AutoAssignAdjusterDetails autoAssignAdjuster = new AutoAssignAdjusterDetails
            {
                Embedded = new NonAvailPlanList() { NonAvailPlans = serializedList.NonAvailPlan.Listrow },
            };
            FormatAdjusterDetails(ref autoAssignAdjuster, serializedList);
            return autoAssignAdjuster;
        }

        /// <summary>
        /// Formats the adjuster details.
        /// </summary>
        /// <param name="autoAssignAdjuster">The automatic assign adjuster.</param>
        /// <param name="serializedList">The serialized list.</param>
        private static void FormatAdjusterDetails(ref AutoAssignAdjusterDetails autoAssignAdjuster, AutoAssignAdjusterDetailsSerialization serializedList)
        {
            foreach (Control item in serializedList.Control)
            {
                switch (item.Name)
                {
                    case "AutoAssignID": autoAssignAdjuster.AutoAssignID = item.Text;
                        break;
                    case "AdjusterEID":
                        autoAssignAdjuster.Adjuster = new Codes() { Id = Conversion.ConvertStrToInteger(item.Codeid), Desc = item.Text };
                        break;
                    case "SkipWorkItems":
                        autoAssignAdjuster.SkipWorkItems = Conversion.ConvertStrToInteger(item.Text);
                        break;
                    case "ForceWorkItems":
                        autoAssignAdjuster.ForceWorkItems = Conversion.ConvertStrToInteger(item.Text);
                        break;
                    case "JurisdictionCodes":
                        autoAssignAdjuster.JurisdictionCodes = GetCodes(item.Types);
                        break;
                    case "ClaimTypeCodes":
                        autoAssignAdjuster.ClaimTypeCodes = GetCodes(item.Types);
                        break;
                    case "LOBCodes":
                        autoAssignAdjuster.LOBCodes = GetCodes(item.Types);
                        break;
                    case "DeptEIds":
                        autoAssignAdjuster.DeptCodes = GetCodes(item.Types);
                        break;
                }
            }
        }

        /// <summary>
        /// Gets the codes.
        /// </summary>
        /// <param name="types">The types.</param>
        /// <returns>Codes.</returns>
        private static List<Codes> GetCodes(List<Types> types)
        {
            List<Codes> codes = new List<Codes>();
            types.ForEach(t => codes.Add(new Codes() { Id = Conversion.ConvertStrToInteger(t.Value), Desc = t.Text }));
            return codes.Where(code => code.Id != 0).ToList();
        }

        /// <summary>
        /// Inputs the templatefor automatic assign adjuster list.
        /// </summary>
        /// <returns>InputTemplateforAutoAssignAdjusterList.</returns>
        private static XmlDocument InputTemplateforAutoAssignAdjusterList()
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<AdjusterScreensList><listhead>");
            sXml.Append("<RowId>RowId</RowId>");
            sXml.Append("<AdjusterEID>Adjuster</AdjusterEID>");
            sXml.Append("<LOBs>LOBs</LOBs>");
            sXml.Append("<Departments>Departments</Departments>");
            sXml.Append("<ClaimTypes>Claim Type</ClaimTypes>");
            sXml.Append("<Jurisdictions>Jurisdiction</Jurisdictions>");
            sXml.Append("<ForceWorkItems type='Integer'>Force Work Items</ForceWorkItems>");
            sXml.Append("<ClaimCounter type='Integer'>Work Items</ClaimCounter>");
            sXml.Append("<SkipWorkItems type='Integer'>Skip Work Items</SkipWorkItems>");
            sXml.Append("<CurrentlyAvailable>Currently Available</CurrentlyAvailable>");
            sXml.Append("</listhead></AdjusterScreensList>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Inputs the templatefor automatic assign adjuster.
        /// </summary>
        /// <param name="autoAssignId">The automatic assign identifier.</param>
        /// <returns>InputTemplateforAutoAssignAdjuster.</returns>
        private static XmlDocument InputTemplateforAutoAssignAdjuster(string autoAssignId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<AdjusterScreens>");
            sXml.Append("<NonAvailPlan><listhead>");
            sXml.Append("<RowId>Rowid</RowId>");
            sXml.Append("<StartDateTime type='Date'>Start Date Time</StartDateTime>");
            sXml.Append("<EndDateTime type='Date'>End Date Time</EndDateTime>");
            sXml.Append("</listhead></NonAvailPlan>");
            sXml.Append("<control name='AutoAssignID' type='id'>");
            sXml.Append(autoAssignId);
            sXml.Append("</control>");
            sXml.Append("<control name='AdjusterEID' type='entitylookup' codeid=''></control>");
            sXml.Append("<control name='DeptEIds' type='multicode' lookuptype='orgh' codeid=''></control>");
            sXml.Append("<control name='LOBCodes' type='multicode' lookuptype='LINE_OF_BUSINESS' codeid=''></control>");
            sXml.Append("<control name='ClaimTypeCodes' type='multicode' lookuptype='CLAIM_TYPE' codeid=''></control>");
            sXml.Append("<control name='JurisdictionCodes' type='multicode' lookuptype='STATES' codeid=''></control>");
            sXml.Append("<control name='SkipWorkItems' type='numeric'></control>");
            sXml.Append("<control name='ForceWorkItems' type='numeric'></control>");
            sXml.Append("</AdjusterScreens>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Inputs the templatefor automatic assign adjuster delete.
        /// </summary>
        /// <param name="autoAssignId">The automatic assign identifier.</param>
        /// <returns>InputTemplateforAutoAssignAdjusterDelete.</returns>
        private static XmlDocument InputTemplateforAutoAssignAdjusterDelete(string autoAssignId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<AdjusterScreens>");
            sXml.Append("<control name='AutoAssignID' type='id'>");
            sXml.Append(autoAssignId);
            sXml.Append("</control>");
            sXml.Append("</AdjusterScreens>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Inputs the templatefor na plan delete.
        /// </summary>
        /// <param name="rowId">The row identifier.</param>
        /// <param name="adjusterId">The adjuster identifier.</param>
        /// <returns>InputTemplateforNAPlanDelete.</returns>
        private static XmlDocument InputTemplateforNAPlanDelete(string rowId, string adjusterId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<AdjusterScreens>");
            sXml.Append("<control name='NonAvailGrid'>");
            sXml.Append(rowId);
            sXml.Append("</control>");
            sXml.Append("<control name = 'AdjusterEID' codeid ='" + adjusterId + @"' type = 'entitylookup' />");
            sXml.Append("</AdjusterScreens>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Inputs the templatefor reload na plan.
        /// </summary>
        /// <param name="autoAssignId">The automatic assign identifier.</param>
        /// <param name="requestParams">The request parameters.</param>
        /// <returns>InputTemplateforReloadNAPlan.</returns>
        private static XmlDocument InputTemplateforReloadNAPlan(string autoAssignId, Dictionary<string, string> requestParams)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<AdjusterScreens>");
            sXml.Append("<NonAvailPlan><listhead>");
            sXml.Append("<RowId>Rowid</RowId>");
            sXml.Append("<StartDateTime type='Date'>Start Date Time</StartDateTime>");
            sXml.Append("<EndDateTime type='Date'>End Date Time</EndDateTime>");
            sXml.Append("</listhead></NonAvailPlan>");
            sXml.Append("<control name='AutoAssignID' type='id'>");
            sXml.Append(autoAssignId);
            sXml.Append("</control>");
            sXml.Append("<control name = 'AdjusterEID' codeid ='" + (requestParams.TryGetValue("AdjusterEID", out string value) ? value : string.Empty) + @"' type = 'entitylookup' >" + SecurityElement.Escape(requestParams.TryGetValue("AdjusterName", out string adjusterName) ? adjusterName : string.Empty) + @" </control>");
            sXml.Append("<control name = 'DeptEIds' codeid =' " + (requestParams.TryGetValue("DeptCodes", out string deptCodes) ? deptCodes : string.Empty) + @" ' type = 'multicode' lookuptype='orgh'/>");
            sXml.Append("<control name = 'LOBCodes' codeid =' " + (requestParams.TryGetValue("LOBCodes", out string lob) ? lob : string.Empty) + @" ' type = 'multicode' lookuptype='LINE_OF_BUSINESS'/>");
            sXml.Append("<control name = 'ClaimTypeCodes' codeid =' " + (requestParams.TryGetValue("ClaimTypeCodes", out string cType) ? cType : string.Empty) + @" ' type = 'multicode' lookuptype='CLAIM_TYPE'/>");
            sXml.Append("<control name = 'JurisdictionCodes' codeid =' " + (requestParams.TryGetValue("JurisdictionCodes", out string juris) ? juris : string.Empty) + @" ' type = 'multicode' lookuptype='STATES'/>");
            sXml.Append("<control name='SkipWorkItems' type='numeric'>" + (requestParams.TryGetValue("SkipWorkItems", out string skipWorkItems) ? skipWorkItems : string.Empty) + @" </control>");
            sXml.Append("<control name='ForceWorkItems' type='numeric'>" + (requestParams.TryGetValue("ForceWorkItems", out string forceWorkItems) ? forceWorkItems : string.Empty) + @" </control> ");
            sXml.Append("</AdjusterScreens>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Inputs the templatefor save automatic assign adjuster details.
        /// </summary>
        /// <param name="autoAssignAdjusterDetails">The automatic assign adjuster details.</param>
        /// <returns>InputTemplateforSaveAutoAssignAdjusterDetails.</returns>
        private static XmlDocument InputTemplateforSaveAutoAssignAdjusterDetails(AutoAssignAdjusterDetails autoAssignAdjusterDetails)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<AdjusterScreens>");
            sXml.Append("<NonAvailPlan><listhead>");
            sXml.Append("<RowId>Rowid</RowId>");
            sXml.Append("<StartDateTime type='Date'>Start Date Time</StartDateTime>");
            sXml.Append("<EndDateTime type='Date'>End Date Time</EndDateTime>");
            sXml.Append("</listhead></NonAvailPlan>");
            sXml.Append("<control name='AutoAssignID' type='id'>");
            sXml.Append(autoAssignAdjusterDetails.AutoAssignID);
            sXml.Append("</control>");
            sXml.Append("<control name = 'AdjusterEID' codeid ='" + autoAssignAdjusterDetails.Adjuster.Id + @"' type = 'entitylookup' >" + SecurityElement.Escape(autoAssignAdjusterDetails.Adjuster.Desc + ", " + autoAssignAdjusterDetails.Adjuster.ShortCode) + @" </control>");
            sXml.Append("<control name = 'DeptEIds' codeid ='" + string.Join(" ", autoAssignAdjusterDetails.DeptCodes.Select(x => x.Id.ToString())) + @"' type = 'multicode' lookuptype='orgh'/>");
            sXml.Append("<control name = 'LOBCodes' codeid ='" + string.Join(" ", autoAssignAdjusterDetails.LOBCodes.Select(x => x.Id.ToString())) + @"' type = 'multicode' lookuptype='LINE_OF_BUSINESS'/>");
            sXml.Append("<control name = 'ClaimTypeCodes' codeid ='" + string.Join(" ", autoAssignAdjusterDetails.ClaimTypeCodes.Select(x => x.Id.ToString())) + @"' type = 'multicode' lookuptype='CLAIM_TYPE'/>");
            sXml.Append("<control name = 'JurisdictionCodes' codeid ='" + string.Join(" ", autoAssignAdjusterDetails.JurisdictionCodes.Select(x => x.Id.ToString())) + @"' type = 'multicode' lookuptype='STATES'/>");
            sXml.Append("<control name='SkipWorkItems' type='numeric'>" + autoAssignAdjusterDetails.SkipWorkItems + @" </control>");
            sXml.Append("<control name='ForceWorkItems' type='numeric'>" + autoAssignAdjusterDetails.ForceWorkItems + @" </control> ");
            sXml.Append("</AdjusterScreens>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Inputs the templatefor get na plan.
        /// </summary>
        /// <param name="rowId">The row identifier.</param>
        /// <param name="adjusterID">The adjuster identifier.</param>
        /// <returns>InputTemplateforGetNAPlan.</returns>
        private static XmlDocument InputTemplateforGetNAPlan(string rowId, string adjusterID)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<NAPlan>");
            sXml.Append("<control name='RowID' type='id'>");
            sXml.Append(rowId);
            sXml.Append("</control>");
            sXml.Append("<control name='AdjusterID' type='id'>");
            sXml.Append(adjusterID);
            sXml.Append("</control>");
            sXml.Append("<control name='sDate' type='date'></control>");
            sXml.Append("<control name='sTime' type='time'>12:00 AM</control>");
            sXml.Append("<control name='eDate' type='date'></control>");
            sXml.Append("<control name='eTime' type='time'>11:59 PM</control>");
            sXml.Append("</NAPlan>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Inputs the templatefor save na plan.
        /// </summary>
        /// <param name="adjusterID">The adjuster identifier.</param>
        /// <param name="nonAvailPlan">The non avail plan.</param>
        /// <returns>InputTemplateforSaveNAPlan.</returns>
        private static XmlDocument InputTemplateforSaveNAPlan(string adjusterID, ListrowNonAvailPlan nonAvailPlan)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<NAPlan>");
            sXml.Append("<control name='RowID' type='id'>");
            sXml.Append(nonAvailPlan.RowId);
            sXml.Append("</control>");
            sXml.Append("<control name='AdjusterID' type='id'>");
            sXml.Append(adjusterID);
            sXml.Append("</control>");
            sXml.Append("<control name='sDate' type='date'>" + nonAvailPlan.SDate + @"</control>");
            sXml.Append("<control name='sTime' type='time'>" + nonAvailPlan.STime + @"</control>");
            sXml.Append("<control name='eDate' type='date'>" + nonAvailPlan.EDate + @"</control>");
            sXml.Append("<control name='eTime' type='time'>" + nonAvailPlan.ETime + @"</control>");
            sXml.Append("</NAPlan>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }
    }
}
