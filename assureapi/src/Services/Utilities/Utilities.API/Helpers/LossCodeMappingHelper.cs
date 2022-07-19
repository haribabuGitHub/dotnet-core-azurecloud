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
        /// Returns the policy system list.
        /// </summary>
        /// <param name="userLogin">Logged-In user instance.</param>
        /// <param name="objCache">Cache instance.</param>
        /// <param name="p_iDefaultPolicyId">Default policy identifier.</param>
        /// <param name="configuration">Configuration settings instance.</param>
        /// <param name="bincludeinternalpolicysystem">Flag indicating if internal policy system to be included or not.</param>
        /// <returns>Policy system list.</returns>
        public static XmlDocument PolicySystems(UserLogin userLogin, LocalCache objCache, ref int p_iDefaultPolicyId, IConfiguration configuration, bool bincludeinternalpolicysystem = false)
        {
            XmlDocument objXmlDocument = null;
            XmlElement objOptionXmlElement = null;
            XmlElement objRootElement = null;
            string sSQL = string.Empty;
            DbReader objDbReader = null;
            bool isRecordsFound = false;
            string sValue = string.Empty;
            string sPolSysTypeCd = string.Empty;
            SysSettings oSysSettings = null;

            try
            {
                objXmlDocument = new XmlDocument();
                sSQL = "SELECT POLICY_X_WEB.POLICY_SYSTEM_ID,POLICY_X_WEB.POLICY_SYSTEM_NAME,POLICY_X_WEB.DEFAULT_POL_FLAG,POLICY_X_WEB.POLICY_SYSTEM_CODE,POLICY_X_WEB.CLIENTFILE_FLAG, POLICY_X_WEB.LOC_COMPNY,MASTER_COMPANY, CODES.SHORT_CODE FROM POLICY_X_WEB LEFT JOIN CODES ON POLICY_X_WEB.POLICY_SYSTEM_CODE = CODES.CODE_ID ";
                if (!bincludeinternalpolicysystem)
                {
                    sSQL = sSQL + "  WHERE POLICY_SYSTEM_CODE != " + objCache.GetCodeId(CommonFunctions.GetPolicySystemTypeIndicatorText(Claims.Db.Constants.POLICY_SYSTEM_TYPE.RMA), "POLICY_SYSTEM_TYPE");
                }

                sSQL = sSQL + "    ORDER BY DEFAULT_POL_FLAG,POLICY_SYSTEM_NAME ";
                objDbReader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, sSQL);
                objRootElement = objXmlDocument.CreateElement("PolicySystemList");
                objXmlDocument.AppendChild(objRootElement);

                while (objDbReader.Read())
                {
                    isRecordsFound = true;
                    objOptionXmlElement = objXmlDocument.CreateElement("option");
                    sPolSysTypeCd = objCache.GetShortCode(Conversion.ConvertObjToInt(objDbReader.GetValue(3), userLogin.ClientId));
                    sValue = Conversion.ConvertObjToStr(objDbReader.GetValue(0)) + "|" + Conversion.ConvertObjToStr(objDbReader.GetValue(4))
                            + "|" + Conversion.ConvertObjToStr(objDbReader.GetValue(5)) + "|" + Conversion.ConvertObjToStr(objDbReader.GetValue(6))
                             + "|" + Conversion.ConvertObjToStr(objDbReader.GetValue(7)).ToUpper()
                             + "|" + sPolSysTypeCd + "|" + Conversion.ConvertObjToStr(objDbReader.GetValue(3));
                    objOptionXmlElement.SetAttribute("value", Conversion.ConvertObjToStr(objDbReader.GetValue(0)));
                    objOptionXmlElement.SetAttribute("policy_system_type", Conversion.ConvertObjToStr(objDbReader.GetValue(3)));
                    objOptionXmlElement.SetAttribute("default_policy_flag", Convert.ToString(objDbReader.GetInt16("DEFAULT_POL_FLAG")));
                    objOptionXmlElement.SetAttribute("cf_lc_value", sValue);
                    objOptionXmlElement.InnerText = Conversion.ConvertObjToStr(objDbReader.GetValue(1));
                    objRootElement.AppendChild(objOptionXmlElement);
                    objOptionXmlElement = null;
                    if (Conversion.ConvertObjToBool(objDbReader.GetValue("DEFAULT_POL_FLAG"), 0))
                    {
                        p_iDefaultPolicyId = Conversion.ConvertObjToInt(objDbReader.GetValue(0), userLogin.ClientId);
                    }

                    oSysSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, userLogin.ConnectionStrings);
                    objRootElement.SetAttribute("NoRequiredField", oSysSettings.NoReqFieldsForPolicySearch.ToString());
                    objRootElement.SetAttribute("ClaimEventSetting", oSysSettings.PolicyCvgType.ToString());
                    objRootElement.SetAttribute("POINTCodeId", objCache.GetCodeId("POINT", "POLICY_SYSTEM_TYPE").ToString());
                }

                if (!isRecordsFound)
                {
                    throw new RMAppException(Globalization.GetString("PolicySystemInterface.GetPolicySystemList.NoPolicySystemsDefined", userLogin.ClientId));
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("PolicySystemInterface.GetPolicySystemList.PolicySysFetchingError", userLogin.ClientId), p_objException);
            }
            finally
            {
                if (objDbReader != null)
                {
                    objDbReader.Dispose();
                }

                objOptionXmlElement = null;
                objRootElement = null;
                if (objCache != null)
                {
                    objCache.Dispose();
                }
            }

            return objXmlDocument;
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
        /// Message template for loss type.
        /// </summary>
        /// <param name="blnIsRMALossType">Internal claim loss type.</param>
        /// <param name="policyClaimLob">Policy claim lob.</param>
        /// <param name="coverageType">Coverage type.</param>
        /// <param name="usePolicyInterface">Use policy interface.</param>
        /// <param name="selectedPolicyvalue">Selected policy system type.</param>
        /// <param name="sPolicyTypeID">Policy system id.</param>
        /// <param name="policySystemLossCode">Policy system loss code.</param>
        /// <returns>Returns template.</returns>
        public static XElement GetMessageTemplateForLossType(bool isInternalLossType, string policyClaimLob, string coverageType, bool usePolicyInterface, string selectedPolicyvalue, string sPolicyTypeID, string policySystemLossCode)
        {
            StringBuilder sXML = new StringBuilder();
            XElement oTemplate = null;
            sXML.Append("<Message><Authorization>acc6ce9f-a22e-49a6-b1bf-33e1f6510901</Authorization>");
            sXML.Append("<Call><Function>LossCodeMappingAdaptor.GetLossType</Function></Call>");
            sXML.Append("<Document><LossCodeMappingAdaptor>");
            sXML.Append("<PolicyLOB>");
            sXML.Append(policyClaimLob);
            sXML.Append("</PolicyLOB>");
            sXML.Append("<CvgTypeCode>");
            sXML.Append(coverageType);
            sXML.Append("</CvgTypeCode>");

            if (usePolicyInterface)
            {
                sXML.Append("<PolicySystemID>");
                sXML.Append(selectedPolicyvalue);
                sXML.Append("</PolicySystemID>");
                sXML.Append("<PolicySystemType>");
                sXML.Append(sPolicyTypeID);
                sXML.Append("</PolicySystemType>");
                sXML.Append("<PSCodeID>");
                sXML.Append(policySystemLossCode);
                sXML.Append("</PSCodeID>");
            }
            else
            {
                sXML.Append("<PolicySystemID>0</PolicySystemID>");
                sXML.Append("<PolicySystemType>0</PolicySystemType>");
                sXML.Append("<PSCodeID>0</PSCodeID>");
            }

            sXML.Append("<IsRMALossType>");
            sXML.Append(isInternalLossType);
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
        internal static XmlDocument ReturnXmlDocument(string data)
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
        /// Message template for replciating mappings.
        /// </summary>
        /// <param name="model">Import loss mapping m
        internal static XElement GetMessageTemplateForReplication(ReplicateLossCodeModel model)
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
        /// <param name="usePolicyInterface">Use policy interface.</param>
        /// <returns>Returns template.</returns>
        public static XElement GetMessageTemplateForAllMappings(LossMapDataSearchParams parameters, bool usePolicyInterface = false)
        {
            StringBuilder requestXML = new StringBuilder("<Message>");
            requestXML = requestXML.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            requestXML = requestXML.Append("<Call><Function>");
            requestXML = requestXML.Append("LossCodeMappingAdaptor.GetAllMapping");
            requestXML = requestXML.Append("</Function></Call><Document><LossCodeMappingAdaptor>");
            requestXML = requestXML.Append("<AddCode><PolLob>" + parameters.PolicyLob + "</PolLob>");
            requestXML = requestXML.Append("<PolicySystemID>" + (usePolicyInterface ? parameters.PolicySystemID : "0") + "</PolicySystemID>");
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
    }
}
