// <copyright file="PaymentMessageTemplate.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Helpers
{
    using Utilities.Application.Models;
    using System.Linq;
    using System.Text;
    using System.Xml.Linq;

    /// <summary>
    /// Payment Message Template.
    /// </summary>
    public class PaymentMessageTemplate
    {
        /// <summary>
        /// Get Message Template for Load financil Key.
        /// </summary>
        /// <param name="rowId">Financial Key Id.</param>
        /// <param name="policySystemId">Policy system id.</param>
        /// <returns>XElement.</returns>
        internal static string GetMessageTemplateForLoad(int rowId, int policySystemId)
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Authorization>27551b50-b2f4-4381-a669-d514e21ce3cf</Authorization>");
            sXml = sXml.Append("<Call><Function>FinancialKeyAdaptor.LoadFinancialKey</Function></Call><Document><LoadFinancialKey><FinancialKey>");
            sXml = sXml.Append("<UseClaimant>");
            sXml = sXml.Append("</UseClaimant>");
            sXml = sXml.Append("<UseRsvType>");
            sXml = sXml.Append("</UseRsvType>");
            sXml = sXml.Append("<UseRsvSubType>");
            sXml = sXml.Append("</UseRsvSubType>");
            sXml = sXml.Append("<UseCoverage>");
            sXml = sXml.Append("</UseCoverage>");
            sXml = sXml.Append("<UseLossType>");
            sXml = sXml.Append("</UseLossType>");
            sXml = sXml.Append("</FinancialKey>");
            sXml = sXml.Append("<ClaimType>");
            sXml = sXml.Append("</ClaimType>");
            sXml = sXml.Append("<PolicyLOB>");
            sXml = sXml.Append("</PolicyLOB>");
            sXml = sXml.Append("<RowId>");
            sXml = sXml.Append(rowId);
            sXml = sXml.Append("</RowId>");
            sXml = sXml.Append("<UsePolicyLOBFilter>");
            sXml = sXml.Append("</UsePolicyLOBFilter>");
            sXml = sXml.Append("<MakeKeysReadonly>");
            sXml = sXml.Append("</MakeKeysReadonly>");
            sXml = sXml.Append("<PolicySystemId>");
            sXml = sXml.Append(policySystemId);
            sXml = sXml.Append("</PolicySystemId>");
            sXml = sXml.Append("<UsePSI>");
            sXml = sXml.Append("</UsePSI>");
            sXml = sXml.Append("<GetLOBs>");
            sXml = sXml.Append("</GetLOBs>");

            sXml = sXml.Append("<GetPolicyLOBs>");
            sXml = sXml.Append("</GetPolicyLOBs><GetClaimTypes></GetClaimTypes><UsePolicyLOBFilter></UsePolicyLOBFilter><DefaultKeyDefined></DefaultKeyDefined>");
            sXml = sXml.Append(" </LoadFinancialKey></Document></Message>");
            return sXml.ToString();
        }

        /// <summary>
        /// Get Message Template for Add Schedule Date.
        /// </summary>
        /// <param name="scheduleDate">ScheduleDate obj.</param>
        /// <returns>XElement.</returns>
        internal static XElement GetMessageTemplate(ScheduleDate scheduleDate)
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            sXml = sXml.Append("<Call><Function>");
            sXml = sXml.Append("CheckOptionsAdaptor.SaveSchedule");
            sXml = sXml.Append("</Function></Call><Document><Document><FunctionToCall/><ScheduleDate>");
            sXml = sXml.Append("<ScheduleDate>" + scheduleDate.Date + "</ScheduleDate>");
            sXml = sXml.Append("<ScheduleDescription>" + scheduleDate.Description + "</ScheduleDescription>");
            if (scheduleDate.ScheduleId > 0)
            {
                sXml = sXml.Append("<ScheduleId>" + scheduleDate.ScheduleId + "</ScheduleId>");
            }
            else
            {
                sXml = sXml.Append("<ScheduleId>-1</ScheduleId>");
            }

            sXml = sXml.Append("<control name='AddedByUser'/><control name='DttmRcdAdded'/><control name='DttmRcdLastUpd'/><control name='UpdatedByUser'/>");
            sXml = sXml.Append("</ScheduleDate></Document></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Get Message Template for Deleting Schedule Date.
        /// </summary>
        /// <param name="scheduleId">Schedule Id.</param>
        /// <returns>XElement.</returns>
        internal static XElement GetMessageTemplateForScheduleDelete(int scheduleId)
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml.Append("<Authorization></Authorization>");
            sXml.Append("<Call><Function></Function></Call><Document><SetCriteria>");
            sXml.Append("<ScheduleId>");
            sXml.Append(scheduleId);
            sXml.Append("</ScheduleId>");
            sXml.Append("</SetCriteria></Document>");

            sXml.Append("</Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Get Message Template for Saving financial settings.
        /// </summary>
        /// <param name="settingId">Setting Id.</param>
        /// <returns>XElement.</returns>
        internal static string GetMessageTemplateForSaveSetting(int settingId)
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            sXml = sXml.Append("<Call><Function>");
            sXml = sXml.Append("FinancialKeyAdaptor.SaveSetting");
            sXml = sXml.Append("</Function></Call><Document><Document><FunctionToCall/>");
            sXml = sXml.Append("<SaveSetting>" + settingId + "</SaveSetting>");
            sXml = sXml.Append("</Document></Document></Message>");
            return sXml.ToString();
        }

        private static XElement GetFinancialKeyListMessageTemplate()
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            sXml = sXml.Append("<Call><Function>");
            sXml = sXml.Append("SetUpPolicySystemAdaptor.Get");
            sXml = sXml.Append("</Function></Call><Document><Document><FunctionToCall/>");
            sXml = sXml.Append("</Document></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }
    }
}