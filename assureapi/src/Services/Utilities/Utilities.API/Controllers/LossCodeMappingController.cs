// <copyright file="LossCodeMappingController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.IO;
    using System.Net.Http;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Core;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;
    using Newtonsoft.Json;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Application.Models.Common;

    /// <summary>
    /// Loss code mapping configurations.
    /// </summary>
    [Route("[controller]")]
    public class LossCodeMappingController : NonFdmBaseController
    {
        /// <summary>
        /// The configuration keys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// The connection string keys.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        private SysSettings sysSettings;

        /// <summary>
        /// Initializes a new instance of the <see cref="LossCodeMappingController"/> class.
        /// </summary>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The commonService.</param>
        /// <param name="configuration">The Configurations.</param>
        public LossCodeMappingController(ISharedServices sharedServices, ICommonService commonService, IConfiguration configuration)
            : base(sharedServices, commonService)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = sharedServices.ConnectionStringProvider.GetConnectionStrings();
        }

        /// <summary>
        /// Gets or sets the system settings.
        /// </summary>
        public SysSettings SysSettings
        {
            get
            {
                if (this.sysSettings == null)
                {
                    this.sysSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.UserLogin.ClientId, this.configKeys, this.connectionStringKeys);
                }

                return this.sysSettings;
            }

            set
            {
                this.sysSettings = value;
            }
        }

        /// <summary>
        /// Loss code mapping data.
        /// </summary>
        /// <returns>Return configuration data.</returns>
        [Route("configuration/data", Name = "losscodemapping_configuration")]
        [HttpGet]
        public IActionResult LossCodeMappingData()
        {
            LossCodeMappingConfigurationData model = new LossCodeMappingConfigurationData();
            this.GetCodeType(model);
            return this.Ok(model);
        }

        /// <summary>
        /// Loss code mapping data.
        /// </summary>
        /// /// <param name="policySystemId">Policy system identifier.</param>
        /// <param name="policyClaimLob">Policy claim flag.</param>
        /// <param name="coverageType">Coverage type.</param>
        /// <param name="sPolicyTypeID">Policy system type identifier.</param>
        /// <param name="policySystemLossCode">Policy system loss code.</param>
        /// <param name="isInternalLossType">Internal loss code flag.</param>
        /// <returns>Return configuration data.</returns>
        [Route("policysystems/{policySystemId}/losscodes", Name = "losscodes_get")]
        [HttpGet]
        public IActionResult LossCodes([FromRoute] string policySystemId, [FromQuery]string policyClaimLob, string coverageType, string sPolicyTypeID, string policySystemLossCode, bool isInternalLossType)
        {
            return this.Ok(this.GetLossType(policyClaimLob, coverageType, policySystemId, sPolicyTypeID, policySystemLossCode, isInternalLossType));
        }

        /// <summary>
        /// Get the list of all available loss code mappings.
        /// </summary>
        /// <param name="parameters">Mapping search parameters.</param>
        /// <returns>The mapping list.</returns>
        [Route("list", Name = "losscodemapping_get")]
        [HttpGet]
        public IActionResult LossCodeMappings([FromQuery] LossMapDataSearchParams parameters)
        {
            XElement xmlTemplate = null;
            string data;
            LossCodeMappingData model = new LossCodeMappingData();
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForAllMappings(parameters, this.SysSettings.UsePolicyInterface);
            this.CallCWS("LossCodeMappingAdaptor.GetAllMapping", xmlTemplate, out data, false, true, parameters);
            model.Embedded = LossCodeMappingHelper.ReturnXmlDocument(data).SelectSingleNode("//LossCodeMappingAdaptor")?.OuterXml?.DeserializeXML<MappingData>();
            return this.Ok(model);
        }

        /// <summary>
        /// Adds a loss code mapping.
        /// </summary>
        /// <param name="model">Loss code mapping model.</param>
        /// <returns>Returns the status code.</returns>
        [Route("", Name = "losscodemapping_create")]
        [HttpPost]
        public IActionResult AddLossCodeMapping([FromBody]LossCodeMappingConfigurationData model)
        {
            XElement xmlTemplate = null;
            string data;
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForAdd(model, this.SysSettings.UsePolicyInterface);
            this.CallCWS("LossCodeMappingAdaptor.AddNewMapping", xmlTemplate, out data, false, false, model);
            return this.Ok(new HttpResponseMessage(System.Net.HttpStatusCode.Created));
        }

        /// <summary>
        /// Deletes the mapping.
        /// </summary>
        /// <param name="rowID">The mapping row Id.</param>
        /// <returns>Returns the status code.</returns>
        [Route("{rowID}", Name = "losscodemapping_delete")]
        [HttpDelete]
        public IActionResult DeleteLossCodeMapping([FromRoute] int rowID)
        {
            XElement xmlTemplate = null;
            string data;
            LossCodeMappingConfigurationData model = new LossCodeMappingConfigurationData();
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForDeletion(rowID);
            this.CallCWS("LossCodeMappingAdaptor.DeleteCodeMapping", xmlTemplate, out data, false, false, model);
            return this.Ok(new HttpResponseMessage(System.Net.HttpStatusCode.OK));
        }

        /// <summary>
        /// Export loss code mapping.
        /// </summary>
        /// <param name="policySystemId">Policy system identifier.</param>
        /// <returns>Returns the status code.</returns>
        [Route("policysystems/{policySystemId:int}/export", Name = "losscodemapping_export")]
        [HttpGet]
        public IActionResult ExportLossCodeMapping([FromRoute] int policySystemId)
        {
            XElement xmlTemplate = null;
            string data;
            LossCodeMappingConfigurationData model = new LossCodeMappingConfigurationData();
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForExport(policySystemId);
            this.CallCWS("LossCodeMappingAdaptor.ExportMapping", xmlTemplate, out data, false, false, model);
            return this.Ok(LossCodeMappingHelper.ReturnXmlDocument(data).SelectSingleNode("//ExportData")?.InnerText);
        }

        /// <summary>
        /// Import loss code mapping.
        /// </summary>
        /// <param name="import">Import mapping model.</param>
        /// <returns>Returns the status code.</returns>
        [Route("import", Name = "losscodemapping_import")]
        [HttpPost]
        public IActionResult ImportLossCodeMapping([FromBody] ImportLossCodeMappingInput import)
        {
            XElement xmlTemplate = null;
            string data;
            LossCodeMappingConfigurationData model = new LossCodeMappingConfigurationData();
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForImport(import);
            this.CallCWS("LossCodeMappingAdaptor.ImportMappingFromFile", xmlTemplate, out data, false, false, model);
            ImportLossCodeMappingOutput importResults = LossCodeMappingHelper.ReturnXmlDocument(data).SelectSingleNode("//ImportMapping")?.OuterXml?.DeserializeXML<ImportLossCodeMappingOutput>();
            return this.Ok(importResults);
        }

        /// <summary>
        /// Deletes the mapping.
        /// </summary>
        /// <param name="replicate">Mapping replication model.</param>
        /// <returns>Returns the status code.</returns>
        [Route("replicate", Name = "losscodemapping_replicate")]
        [HttpPost]
        public IActionResult ReplicateLossCodeMapping([FromBody] ReplicateLossCodeModel replicate)
        {
            XElement xmlTemplate = null;
            string data;
            LossCodeMappingConfigurationData model = new LossCodeMappingConfigurationData();
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForReplication(replicate);
            this.CallCWS("LossCodeMappingAdaptor.ReplicateMapping", xmlTemplate, out data, false, false, model);
            TextReader reader = new StringReader(data);
            XmlDocument doc = new XmlDocument();
            doc.Load(reader);
            string taskScheduled = doc.SelectSingleNode("//TaskScheduled")?.OuterXml;
            return this.Ok(doc.SelectSingleNode("//TaskScheduled")?.InnerText);
        }

        /// <summary>
        /// Policy systems.
        /// </summary>
        /// <returns>Returns the status code.</returns>
        [Route("policysystems", Name = "policysystems")]
        [HttpGet]
        public IActionResult PolicySystems()
        {
            PolicySystemsModel model = new PolicySystemsModel();
            DataSet oDS = new DataSet();
            int defaultPolicyId = 0;
            bool internalPolicyflag = false;
            XmlDocument oResponse;

            using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.Configuration, this.ConnectionStrings))
            {
                oResponse = LossCodeMappingHelper.PolicySystems(this.UserLogin, objCache, ref defaultPolicyId, this.Configuration, internalPolicyflag);
            }

            if (oResponse != null)
            {
                foreach (var policySystem in oResponse.SelectSingleNode("//PolicySystemList")?.OuterXml?.DeserializeXML<PolicySystems>().Option)
                {
                    model.PolicySystems.Add(new ComboItems { Label = policySystem.Text, Value = policySystem.Value.ToString() });

                    if (string.IsNullOrEmpty(model.DefaultPolicySystemValue))
                    {
                        model.DefaultPolicySystemValue = policySystem.Value.ToString();
                    }
                }
            }

            return this.Ok(model);
        }

        /// <summary>
        /// Gets either policy system loss type code or claims loss type code.
        /// </summary>
        /// <param name="policyClaimLob">Policy claim line of business.</param>
        /// <param name="coverageType">Coverage types.</param>
        /// <param name="policySystemId">Policy system</param>
        /// <param name="sPolicyTypeID">Policy system type.</param>
        /// <param name="policySystemLossCode">Policy system loss code.</param>
        /// <param name="isInternalLossType">Claims loss type flag.</param>
        /// <returns>Loss codes either policy system codes or claims codes.</returns>
        private LossCodes GetLossType(string policyClaimLob, string coverageType, string policySystemId, string sPolicyTypeID, string policySystemLossCode, bool isInternalLossType)
        {
            XElement xmlTemplate = null;
            string data;
            LossCodes lossCodeModel = new LossCodes();
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForLossType(isInternalLossType, policyClaimLob, coverageType, this.SysSettings.UsePolicyInterface, policySystemId, sPolicyTypeID, policySystemLossCode);
            this.CallCWS("LossCodeMappingAdaptor.GetLossType", xmlTemplate, out data, false, false, lossCodeModel);
            lossCodeModel.LossTypes = LossCodeMappingHelper.ReturnXmlDocument(data).SelectSingleNode("//LossCodeMapping//LossTypes")?.OuterXml?.DeserializeXML<LossTypes>();

            // Fill either policy system loss type or internal loss type flagged on isInternalLossType.
            if (isInternalLossType)
            {
                // internal loss type.
                lossCodeModel.LossTypes.Option.ForEach(a => lossCodeModel.ClaimlosscodeList.Add(new ComboItems { Label = a.OptionText, Value = a.Value.ToString(), }));
            }
            else
            {
                // policy system loss type.
                lossCodeModel.LossTypes.Option.ForEach(a => lossCodeModel.PolsysLossTypCodes.Add(new ComboItems { Label = a.OptionText, Value = a.Value.ToString(), }));
                lossCodeModel.LossTypes.Option.ForEach(a => lossCodeModel.PolsyslosscodeList.Add(a.OptionText, a.Value.ToString()));
                lossCodeModel.ClaimlosscodeList.Insert(0, new ComboItems { Label = string.Empty, Value = "-1", });
            }

            return lossCodeModel;
        }

        private void GetCodeType(LossCodeMappingConfigurationData model)
        {
            string data;
            bool isInternalLossType = true;
            XElement xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForCodeType();
            this.CallCWS("LossCodeMappingAdaptor.GetCodeType", xmlTemplate, out data, false, true, model);

            if (!string.IsNullOrEmpty(data))
            {
                XmlDocument xmlRequest = LossCodeMappingHelper.ReturnXmlDocument(data);

                if (xmlRequest.SelectSingleNode("//LossCodeMapping/FNOLReserve") != null && xmlRequest.SelectSingleNode("//LossCodeMapping/FNOLReserve").InnerText == "Yes")
                {
                    model.FnolReserve = "FNOLReserve";
                    XmlNode selectFilter = null;
                    selectFilter = xmlRequest.SelectSingleNode("ResultMessage/Document/LossCodeMapping/FNOLReserve");
                    xmlRequest.SelectSingleNode("ResultMessage/Document/LossCodeMapping").RemoveChild(selectFilter);
                }

                LossCodeMappingInput lossmod = xmlRequest.SelectSingleNode("//LossCodeMapping")?.OuterXml?.DeserializeXML<LossCodeMappingInput>();

                if (lossmod != null)
                {
                    model.UsePolicyInterface = lossmod.UsePolicyInterface.ToUpper().Equals("TRUE");
                    model.InternalCarrierPolicyType = lossmod.InternalCarrierPolicyType;

                    foreach (PolicyOptions option in lossmod.CodeTypes.Option)
                    {
                        switch (option.TableName.ToUpper())
                        {
                            case LossCodeMappingHelper.PolicyClaimLOB:
                                model.PolicyLob.Add(new ComboItems
                                {
                                    Label = option.OptionText,
                                    Value = option.Value.ToString(),
                                });

                                if (string.IsNullOrEmpty(model.Params.PolicyLob))
                                {
                                    model.Params.PolicyLob = option.Value.ToString();
                                    model.Policylob = option.Value.ToString();
                                }

                                break;
                            case LossCodeMappingHelper.CoverageType:
                                model.CvgCodeTypes.Add(new ComboItems
                                {
                                    Label = option.OptionText,
                                    Value = option.Value.ToString(),
                                });

                                if (string.IsNullOrEmpty(model.Params.CvgTypeCodeID))
                                {
                                    model.Params.CvgTypeCodeID = option.Value.ToString();
                                    model.Params.CvgTypeCodeID = option.Value.ToString();
                                }

                                break;
                            default:
                                break;
                        }
                    }
                }

                if (model.UsePolicyInterface)
                {
                    this.GetPolicySystem(model);
                    isInternalLossType = false;
                }

                // Fetch loss codes, either policy system loss code or claims loss code.
                LossCodes losscodes = this.GetLossType(model.Policylob, model.Coveragetype, model.Params.PolicySystemID, model.Params.PolicySystemTypeID, model.Polsyslossode, isInternalLossType);
                model.PolsysLossTypCodes = losscodes.PolsysLossTypCodes;
                model.Params.CodeID = losscodes.PolsysLossTypCodes.Count > 0 ? losscodes.PolsysLossTypCodes[1].Value : "-1";
                model.ClaimlosscodeList.Insert(0, new ComboItems { Label = "Select", Value = "-1" });
            }
        }

        private void GetPolicySystem(LossCodeMappingConfigurationData model)
        {
            DataSet oDS = new DataSet();
            int defaultPolicyId = 0;
            bool internalPolicyflag = false;
            XmlDocument oResponse;

            using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.Configuration, this.ConnectionStrings))
            {
                oResponse = LossCodeMappingHelper.PolicySystems(this.UserLogin, objCache, ref defaultPolicyId, this.Configuration, internalPolicyflag);
            }

            if (oResponse != null)
            {
                foreach (var policySystem in oResponse.SelectSingleNode("//PolicySystemList")?.OuterXml?.DeserializeXML<PolicySystems>().Option)
                {
                    model.PolicyIntSystems.Add(new ComboItems { Label = policySystem.Text, Value = policySystem.Value.ToString() + "_" + policySystem.PolicySystemType });

                    if (string.IsNullOrEmpty(model.Params.PolicySystemID))
                    {
                        model.Params.PolicySystemID = policySystem.Value.ToString();
                        model.Params.PolicySystemTypeID = policySystem.PolicySystemType.ToString();
                        model.Policysystem = policySystem.Value.ToString() + "_" + policySystem.PolicySystemType;
                    }
                }
            }
        }
    }
}
