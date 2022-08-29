// <copyright file="LossCodeMappingHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers
{
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Utilities.Application.Models;

    /// <summary>
    /// Loss code mapping helper.
    /// </summary>
    public static class LossCodeMappingHelper
    {
        /// <summary>
        /// Policy claim lob constant.
        /// </summary>
        public const string PolicyClaimLOB = "POLICY_CLAIM_LOB";

        /// <summary>
        /// Coverage type constant.
        /// </summary>
        public const string CoverageType = "COVERAGE_TYPE";

        /// <summary>
        /// Loss code  constant.
        /// </summary>
        public const string LossCodes = "LOSS_CODES";

        /// <summary>
        /// Reserve Type constant.
        /// </summary>
        public const string ReserveType = "RESERVE_TYPE";

        /// <summary>
        /// Initializes static members of the <see cref="LossCodeMappingHelper"/> class.
        /// </summary>
        static LossCodeMappingHelper()
        {
        }

        /// <summary>
        /// Get template for fetching coverages, policy systems, loss codes, reserve type.
        /// </summary>
        /// <param name="forReserve">Request for reserve types.</param>
        /// <param name="rowId">Coverage loss code mapping row Identifier.</param>
        /// <returns>Retruns the code types.</returns>
        public static XElement GetMessageTemplateForCodeType(bool forReserve, int? rowId = null)
        {
            StringBuilder requestXML = new StringBuilder();
            XElement element;
            requestXML.Append("<Message><Authorization>acc6ce9f-a22e-49a6-b1bf-33e1f6510901</Authorization>");
            requestXML.Append("<Call><Function>LossCodeMappingAdaptor.GetCodeType</Function></Call>");
            requestXML.Append("<Document><CodeTypes><SystemTableName>");
            requestXML.Append(forReserve ? $"'{ReserveType}'" : $"'{PolicyClaimLOB}', '{CoverageType}', '{LossCodes}'");
            requestXML.Append("</SystemTableName>");

            if (rowId != null)
            {
                requestXML.Append($"<RowId>{rowId}</RowId>");
            }

            requestXML.Append("</CodeTypes></Document></Message>");
            element = XElement.Parse(requestXML.ToString());
            return element;
        }

        /// <summary>
        /// Loss type template.
        /// </summary>
        /// <param name="lossCodeFilterData">Loss code filter data.</param>
        /// <returns>Returns the element.</returns>
        public static XElement GetMessageTemplateForLossType(LossCodeFilterData lossCodeFilterData)
        {
            StringBuilder sXML = new StringBuilder();
            XElement oTemplate;
            sXML.Append("<Message><Authorization>acc6ce9f-a22e-49a6-b1bf-33e1f6510901</Authorization>");
            sXML.Append("<Call><Function>LossCodeMappingAdaptor.GetLossType</Function></Call>");
            sXML.Append("<Document><LossCodeMappingAdaptor>");
            sXML.Append("<PolicyLOB>");
            sXML.Append(lossCodeFilterData.PolicyClaimLob);
            sXML.Append("</PolicyLOB>");
            sXML.Append("<CvgTypeCode>");
            sXML.Append(lossCodeFilterData.CoverageType);
            sXML.Append("</CvgTypeCode>");

            if (lossCodeFilterData.UsePolicyInterface)
            {
                sXML.Append("<PolicySystemID>");
                sXML.Append(lossCodeFilterData.PolicySystemID);
                sXML.Append("</PolicySystemID>");
                sXML.Append("<PolicySystemType>");
                sXML.Append(lossCodeFilterData.PolicySystemTypeID);
                sXML.Append("</PolicySystemType>");
                sXML.Append("<PSCodeID>");
                sXML.Append(lossCodeFilterData.PolicySystemLossCode);
                sXML.Append("</PSCodeID>");
            }
            else
            {
                sXML.Append("<PolicySystemID>0</PolicySystemID>");
                sXML.Append("<PolicySystemType>0</PolicySystemType>");
                sXML.Append("<PSCodeID>0</PSCodeID>");
            }

            sXML.Append("<IsRMALossType>");
            sXML.Append(lossCodeFilterData.IsInternalLossType ? "true" : "false");
            sXML.Append("</IsRMALossType>");
            sXML.Append("</LossCodeMappingAdaptor></Document></Message>");
            oTemplate = XElement.Parse(sXML.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Return an Xmldocument instance.
        /// </summary>
        /// <param name="data">XML string.</param>
        /// <returns>XmlDocument instance.</returns>
        public static XmlDocument ReturnXmlDocument(string data)
        {
            if (string.IsNullOrEmpty(data))
            {
                return null;
            }

            XmlDocument document = new XmlDocument();
            document.LoadXml(data);
            return document;
        }

        /// <summary>
        /// Gets the request template for replication.
        /// </summary>
        /// <param name="model">Replication request model.</param>
        /// <returns>Template.</returns>
        public static XElement GetMessageTemplateForReplication(ReplicateLossCodeModel model)
        {
            StringBuilder xml = new StringBuilder("<Message>");
            xml.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            xml.Append("<Call><Function>");
            xml.Append("LossCodeMappingAdaptor.ReplicateMapping");
            xml.Append("</Function></Call><Document><ReplicateLossCodeMapping>");
            xml.Append("<SourcePolicySystemId>" + model.SourcePolicySystemId + "</SourcePolicySystemId>");
            xml.Append("<DestinationPolicySystemIds>" + model.DestinationPolicySystemIds + "</DestinationPolicySystemIds>");
            xml.Append("</ReplicateLossCodeMapping></Document></Message>");

            XElement oTemplate = XElement.Parse(xml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Message template for importing mappings.
        /// </summary>
        /// <param name="model">Import loss mapping model.</param>
        /// <returns>Returns template.</returns>
        public static XElement GetMessageTemplateForImport(ImportLossCodeMappingInput model)
        {
            StringBuilder xml = new StringBuilder("<Message>");
            xml.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            xml.Append("<Call><Function>");
            xml.Append("LossCodeMappingAdaptor.ImportMappingFromFile");
            xml.Append("</Function></Call><Document><ImportLossCodeMapping>");
            xml.Append("<PolicySystemIds>" + model.PolicySystemIds + "</PolicySystemIds>");
            xml.Append("<FileContent>" + model.FileContent + "</FileContent>");
            xml.Append("</ImportLossCodeMapping></Document></Message>");

            XElement oTemplate = XElement.Parse(xml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Message template for adding loss type.
        /// </summary>
        /// <param name="model">Mapping model.</param>
        /// <returns>Returns template.</returns>
        public static XElement GetMessageTemplateForAdd(LossCodeMappingConfigurationData model)
        {
            StringBuilder xml = new StringBuilder("<Message>");
            xml.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            xml.Append("<Call><Function>");
            xml.Append("LossCodeMappingAdaptor.AddNewMapping");
            xml.Append("</Function></Call><Document><LossCodeMappingAdaptor><AddCode>");
            xml.Append("<PolLob>" + model.PolicyClaimLob + "</PolLob>");
            xml.Append("<CvgTypeCode>" + model.CoverageType + "</CvgTypeCode>");
            xml.Append("<LossCode>" + model.ClaimLossCode + "</LossCode>");
            xml.Append("<PolicySystemID>" + (model.UsePolicyInterface ? model.PolicySystem.Split("_")?[0] : "0") + "</PolicySystemID>");
            xml.Append("</AddCode></LossCodeMappingAdaptor></Document></Message>");

            XElement oTemplate = XElement.Parse(xml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Message template for fetching all mappings.
        /// </summary>
        /// <param name="parameters">Mapping parameters.</param>
        /// <returns>Returns template.</returns>
        public static XElement GetMessageTemplateForAllMappings(LossMapDataSearchParams parameters)
        {
            StringBuilder requestXML = new StringBuilder("<Message>");
            requestXML.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            requestXML.Append("<Call><Function>");
            requestXML.Append("LossCodeMappingAdaptor.GetAllMapping");
            requestXML.Append("</Function></Call><Document><LossCodeMappingAdaptor>");
            requestXML.Append("<AddCode><PolLob>" + parameters.PolicyLob + "</PolLob>");
            requestXML.Append("<PolicySystemID>" + parameters.PolicySystemID + "</PolicySystemID>");
            requestXML.Append("<CodeID>" + parameters.CodeID + "</CodeID>");
            requestXML.Append("<CvgTypeCodeID>" + parameters.CvgTypeCodeID + "</CvgTypeCodeID>");
            requestXML.Append("</AddCode>");
            requestXML.Append("</LossCodeMappingAdaptor></Document></Message>");
            return XElement.Parse(requestXML.ToString());
        }

        /// <summary>
        /// Message template for deletion.
        /// </summary>
        /// <param name="rowId">Row identifier.</param>
        /// <returns>Returns template.</returns>
        public static XElement GetMessageTemplateForDeletion(int rowId)
        {
            StringBuilder requestXML = new StringBuilder("<Message>");
            requestXML.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            requestXML.Append("<Call><Function>");
            requestXML.Append("LossCodeMappingAdaptor.DeleteCodeMapping");
            requestXML.Append("</Function></Call><Document><LossCodeMappingAdaptor><DeleteCode>");
            requestXML.Append("<DeletedCode>" + rowId + "</DeletedCode>");
            requestXML.Append("</DeleteCode></LossCodeMappingAdaptor></Document></Message>");
            return XElement.Parse(requestXML.ToString());
        }

        /// <summary>
        /// Export loss code mapping template.
        /// </summary>
        /// <param name="policySystemId">Policy system identifier.</param>
        /// <returns>Returns template.</returns>
        public static XElement GetMessageTemplateForExport(int policySystemId)
        {
            StringBuilder xml = new StringBuilder("<Message>");
            xml.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            xml.Append("<Call><Function>");
            xml.Append("LossCodeMappingAdaptor.ExportMapping");
            xml.Append("</Function></Call><Document><LossCodeMappingAdaptor>");
            xml.Append("<PolicySystemId>" + policySystemId + "</PolicySystemId>");
            xml.Append("</LossCodeMappingAdaptor></Document></Message>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Policy system list template.
        /// </summary>
        /// <returns>Returns template.</returns>
        public static XElement GetMessageTemplateForPolicysystems()
        {
            StringBuilder xml = new StringBuilder("<Message>");
            xml.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            xml.Append("<Call><Function>");
            xml.Append("LossCodeMappingAdaptor.PolicySystems");
            xml.Append("</Function></Call><Document><LossCodeMappingAdaptor>");
            xml.Append("<IncludeInternalPolicySystems>true</IncludeInternalPolicySystems>");
            xml.Append("</LossCodeMappingAdaptor></Document></Message>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Mapped reserves against selected coverage loss template.
        /// </summary>
        /// <param name="coverageLossId">Coverage loss mapping identifier.</param>
        /// <returns>Returns the request template.</returns>
        public static XElement GetMessageTemplateForAllReserveMappings(int coverageLossId)
        {
            StringBuilder request = new StringBuilder("<Message>");
            request.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            request.Append("<Call><Function>");
            request.Append("LossCodeMappingAdaptor.GetReserveMapping");
            request.Append("</Function></Call><Document><LossCodeMappingAdaptor>");
            request.Append("<AddCode><CoverageLossID>" + coverageLossId + "</CoverageLossID></AddCode>");
            request.Append("</LossCodeMappingAdaptor></Document></Message>");
            XElement oTemplate = XElement.Parse(request.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Add reserve template.
        /// </summary>
        /// <param name="model">Reserve mapping model.</param>
        /// <returns>Returns template.</returns>
        public static XElement GetMessageTemplateForAddingReserve(ReserveMappingModel model)
        {
            StringBuilder request = new StringBuilder("<Message>");
            request.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            request.Append("<Call><Function>");
            request.Append("LossCodeMappingAdaptor.AddNewMapping");
            request.Append("</Function></Call><Document><LossCodeMappingAdaptor><AddCode>");
            request.Append("<CoverageLossLOBID>" + model.RowID + "</CoverageLossLOBID>");
            request.Append("<ReserveType>" + model.ReserveType + "</ReserveType>");
            request.Append("<ReserveAmount>" + model.ReserveAmount + "</ReserveAmount>");
            request.Append("</AddCode></LossCodeMappingAdaptor></Document></Message>");
            XElement oTemplate = XElement.Parse(request.ToString());
            return oTemplate;
        }
    }
}
