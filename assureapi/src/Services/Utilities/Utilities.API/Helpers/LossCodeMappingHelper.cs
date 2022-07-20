// <copyright file="LossCodeMappingHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers
{
    using System;
    using System.Data;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Interfaces;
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
        /// Initializes static members of the <see cref="LossCodeMappingHelper"/> class.
        /// </summary>
        static LossCodeMappingHelper()
        {
        }

        /// <summary>
        /// Get template for fetching coverages, policy systems, loss codes etc.
        /// </summary>
        /// <returns>Returns the code types.</returns>
        public static XElement GetMessageTemplateForCodeType()
        {
            StringBuilder requestXML = new StringBuilder();
            XElement element = null;
            requestXML.Append("<Message><Authorization>acc6ce9f-a22e-49a6-b1bf-33e1f6510901</Authorization>");
            requestXML.Append("<Call><Function>LossCodeMappingAdaptor.GetCodeType</Function></Call>");
            requestXML.Append("<Document><SystemTableName>");
            requestXML.Append("'" + PolicyClaimLOB + "', '" + CoverageType + "', '" + LossCodes + "'");
            requestXML.Append("</SystemTableName></Document></Message>");
            element = XElement.Parse(requestXML.ToString());
            return element;
        }

        /// <summary>
        /// Loss type template.
        /// </summary>
        /// <param name="lossCodeFilterData">Loss code filter data.</param>
        /// <param name="userLogin">User login.</param>
        /// <param name="configKeys">Configuration instance.</param>
        /// <param name="connectionStrings">Connection strings.</param>
        /// <returns>Returns the element.</returns>
        public static XElement GetMessageTemplateForLossType(LossCodeFilterData lossCodeFilterData, UserLogin userLogin, IConfiguration configKeys, Claims.Models.ConnectionStrings connectionStrings)
        {
            SysSettings sysSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStrings);
            StringBuilder sXML = new StringBuilder();
            XElement oTemplate = null;
            sXML.Append("<Message><Authorization>acc6ce9f-a22e-49a6-b1bf-33e1f6510901</Authorization>");
            sXML.Append("<Call><Function>LossCodeMappingAdaptor.GetLossType</Function></Call>");
            sXML.Append("<Document><LossCodeMappingAdaptor>");
            sXML.Append("<PolicyLOB>");
            sXML.Append(lossCodeFilterData.PolicyClaimLob);
            sXML.Append("</PolicyLOB>");
            sXML.Append("<CvgTypeCode>");
            sXML.Append(lossCodeFilterData.CoverageType);
            sXML.Append("</CvgTypeCode>");

            if (sysSettings.UsePolicyInterface)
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
            xml = xml.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            xml = xml.Append("<Call><Function>");
            xml = xml.Append("LossCodeMappingAdaptor.ReplicateMapping");
            xml = xml.Append("</Function></Call><Document><ReplicateLossCodeMapping>");
            xml = xml.Append("<SourcePolicySystemId>" + model.SourcePolicySystemId + "</SourcePolicySystemId>");
            xml = xml.Append("<DestinationPolicySystemIds>" + model.DestinationPolicySystemIds + "</DestinationPolicySystemIds>");
            xml = xml.Append("</ReplicateLossCodeMapping></Document></Message>");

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
            xml = xml.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            xml = xml.Append("<Call><Function>");
            xml = xml.Append("LossCodeMappingAdaptor.ImportMappingFromFile");
            xml = xml.Append("</Function></Call><Document><ImportLossCodeMapping>");
            xml = xml.Append("<PolicySystemIds>" + model.PolicySystemIds + "</PolicySystemIds>");
            xml = xml.Append("<FileContent>" + model.FileContent + "</FileContent>");
            xml = xml.Append("</ImportLossCodeMapping></Document></Message>");

            XElement oTemplate = XElement.Parse(xml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Message template for adding loss type.
        /// </summary>
        /// <param name="model">Mapping model.</param>
        /// <param name="usePolicyInterface">Use policy system interface.</param>
        /// <returns>Returns template.</returns>
        public static XElement GetMessageTemplateForAdd(LossCodeMappingConfigurationData model, bool usePolicyInterface)
        {
            StringBuilder xml = new StringBuilder("<Message>");
            xml = xml.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            xml = xml.Append("<Call><Function>");
            xml = xml.Append("LossCodeMappingAdaptor.AddNewMapping");
            xml = xml.Append("</Function></Call><Document><LossCodeMappingAdaptor><AddCode>");
            xml = xml.Append("<PolLob>" + model.Policylob + "</PolLob>");
            xml = xml.Append("<CvgTypeCode>" + model.Coveragetype + "</CvgTypeCode>");
            xml = xml.Append("<LossCode>" + model.Claimlosscode + "</LossCode>");
            xml = xml.Append("<PolicySystemID>" + (usePolicyInterface ? model.Policysystem.Split("_")?[0] : "0") + "</PolicySystemID>");
            xml = xml.Append("</AddCode></LossCodeMappingAdaptor></Document></Message>");

            XElement oTemplate = XElement.Parse(xml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Message template for fetching all mappings.
        /// </summary>
        /// <param name="parameters">Mapping parameters.</param>
        /// <param name="userLogin">User login.</param>
        /// <param name="configKeys">Configuration instance.</param>
        /// <param name="connectionStrings">Connectionstring instance.</param>
        /// <returns>Returns template.</returns>
        public static XElement GetMessageTemplateForAllMappings(LossMapDataSearchParams parameters, UserLogin userLogin, IConfiguration configKeys, Claims.Models.ConnectionStrings connectionStrings)
        {
            SysSettings sysSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStrings);

            StringBuilder requestXML = new StringBuilder("<Message>");
            requestXML = requestXML.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            requestXML = requestXML.Append("<Call><Function>");
            requestXML = requestXML.Append("LossCodeMappingAdaptor.GetAllMapping");
            requestXML = requestXML.Append("</Function></Call><Document><LossCodeMappingAdaptor>");
            requestXML = requestXML.Append("<AddCode><PolLob>" + parameters.PolicyLob + "</PolLob>");
            requestXML = requestXML.Append("<PolicySystemID>" + (sysSettings.UsePolicyInterface ? parameters.PolicySystemID : "0") + "</PolicySystemID>");
            requestXML = requestXML.Append("<CodeID>" + parameters.CodeID + "</CodeID>");
            requestXML = requestXML.Append("<CvgTypeCodeID>" + parameters.CvgTypeCodeID + "</CvgTypeCodeID>");
            requestXML = requestXML.Append("</AddCode>");
            requestXML = requestXML.Append("</LossCodeMappingAdaptor></Document></Message>");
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
            requestXML = requestXML.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            requestXML = requestXML.Append("<Call><Function>");
            requestXML = requestXML.Append("LossCodeMappingAdaptor.DeleteCodeMapping");
            requestXML = requestXML.Append("</Function></Call><Document><LossCodeMappingAdaptor><DeleteCode>");
            requestXML = requestXML.Append("<DeletedCode>" + rowId + "</DeletedCode>");
            requestXML = requestXML.Append("</DeleteCode></LossCodeMappingAdaptor></Document></Message>");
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
            xml = xml.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            xml = xml.Append("<Call><Function>");
            xml = xml.Append("LossCodeMappingAdaptor.ExportMapping");
            xml = xml.Append("</Function></Call><Document><LossCodeMappingAdaptor>");
            xml = xml.Append("<PolicySystemId>" + policySystemId + "</PolicySystemId>");
            xml = xml.Append("</LossCodeMappingAdaptor></Document></Message>");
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
            xml = xml.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            xml = xml.Append("<Call><Function>");
            xml = xml.Append("LossCodeMappingAdaptor.PolicySystems");
            xml = xml.Append("</Function></Call><Document><LossCodeMappingAdaptor>");
            xml = xml.Append("<IncludeInternalPolicySystems>true</IncludeInternalPolicySystems>");
            xml = xml.Append("</LossCodeMappingAdaptor></Document></Message>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            return oTemplate;
        }
    }
}
