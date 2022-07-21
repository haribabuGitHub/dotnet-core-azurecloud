// <copyright file="LossCodeMappingController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.IO;
    using System.Linq;
    using System.Net.Http;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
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
        /// Loss code mapping data.
        /// </summary>
        /// <returns>Return configuration data.</returns>
        [Route("configuration/data", Name = "losscodemapping_configuration")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "RecordId", smsFunctionName: "losscodemapping")]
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
        /// <param name="lossCodeFilterData">Loss code filter data.</param>
        /// <returns>Return configuration data.</returns>
        [Route("policysystems/{policySystemId}/losscodes", Name = "losscodes_get")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "RecordId", smsFunctionName: "losscodemapping")]
        public IActionResult LossCodes([FromRoute] string policySystemId, [FromQuery]LossCodeFilterData lossCodeFilterData)
        {
            return this.Ok(this.GetLossType(lossCodeFilterData));
        }

        /// <summary>
        /// Get the list of all available loss code mappings.
        /// </summary>
        /// <param name="parameters">Mapping search parameters.</param>
        /// <returns>The mapping list.</returns>
        [Route("list", Name = "losscodemapping_get")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "RecordId", smsFunctionName: "losscodemapping")]
        public IActionResult LossCodeMappings([FromQuery] LossMapDataSearchParams parameters)
        {
            XElement xmlTemplate = null;
            string data;
            LossCodeMappingData model = new LossCodeMappingData();
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForAllMappings(parameters, this.UserLogin, this.configKeys, this.ConnectionStrings);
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
        [ModuleAuthorize(permissionType: "update", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "RecordId", smsFunctionName: "losscodemapping")]
        public IActionResult AddLossCodeMapping([FromBody]LossCodeMappingConfigurationData model)
        {
            XElement xmlTemplate = null;
            string data;
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForAdd(model, model.UsePolicyInterface);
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
        [ModuleAuthorize(permissionType: "update", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "RecordId", smsFunctionName: "losscodemapping")]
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
        [ModuleAuthorize(permissionType: "view", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "RecordId", smsFunctionName: "losscodemappingexport")]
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
        [ModuleAuthorize(permissionType: "update", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "RecordId", smsFunctionName: "losscodemappingimport")]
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
        [ModuleAuthorize(permissionType: "update", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "RecordId", smsFunctionName: "losscodemappingreplicate")]
        public IActionResult ReplicateLossCodeMapping([FromBody] ReplicateLossCodeModel replicate)
        {
            XElement xmlTemplate = null;
            string data;
            LossCodeMappingConfigurationData model = new LossCodeMappingConfigurationData();
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForReplication(replicate);
            this.CallCWS("LossCodeMappingAdaptor.ReplicateMapping", xmlTemplate, out data, false, false, model);
            XmlDocument doc = new XmlDocument();
            doc = LossCodeMappingHelper.ReturnXmlDocument(data);
            return this.Ok(doc?.SelectSingleNode("//TaskScheduled")?.InnerText);
        }

        /// <summary>
        /// Policy systems.
        /// </summary>
        /// <returns>Returns the status code.</returns>
        [Route("policysystems", Name = "policysystems")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "RecordId", smsFunctionName: "losscodemappingex")]
        public IActionResult PolicySystems()
        {
            PolicySystemsModel model = new PolicySystemsModel();
            XmlDocument oResponse;
            string data = string.Empty;
            XElement xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForPolicysystems();
            this.CallCWS("LossCodeMappingAdaptor.PolicySystems", xmlTemplate, out data, false, true, model);
            oResponse = LossCodeMappingHelper.ReturnXmlDocument(data);
            List<PolicySystemOptions> policylist = oResponse?.SelectSingleNode("//PolicySystemList")?.OuterXml?.DeserializeXML<PolicySystems>().Option;
            policylist?.ForEach(a => model.PolicySystems.Add(new ComboItems { Label = a.Text, Value = $"{a.Value.ToString()}_{a.PolicySystemType}" }));
            model.DefaultPolicySystemValue = $"{policylist?.FirstOrDefault().Value.ToString()}_{policylist?.FirstOrDefault().PolicySystemType.ToString()}";

            return this.Ok(model);
        }

        /// <summary>
        /// Gets either policy system loss type code or claims loss type code.
        /// </summary>
        /// <param name="lossCodeFilterData">Loss code filter data.</param>
        /// <returns>Loss codes either policy system codes or claims codes.</returns>
        private LossCodes GetLossType(LossCodeFilterData lossCodeFilterData)
        {
            XElement xmlTemplate = null;
            string data;
            LossCodes lossCodeModel = new LossCodes();
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForLossType(lossCodeFilterData, this.UserLogin, this.configKeys, this.ConnectionStrings);
            this.CallCWS("LossCodeMappingAdaptor.GetLossType", xmlTemplate, out data, false, false, lossCodeModel);
            lossCodeModel.LossTypes = LossCodeMappingHelper.ReturnXmlDocument(data).SelectSingleNode("//LossCodeMapping//LossTypes")?.OuterXml?.DeserializeXML<LossTypes>();

            // Fill either policy system loss type or internal loss type flagged on isInternalLossType.
            if (lossCodeFilterData.IsInternalLossType)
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
                    lossmod.CodeTypes.Option.Where(a => a.TableName.Equals(LossCodeMappingHelper.PolicyClaimLOB)).Select(x => x).ToList<PolicyOptions>().ForEach(a => model.PolicyLob.Add(new ComboItems { Label = a.OptionText, Value = a.Value.ToString(), }));
                    model.Policylob = model.PolicyLob.FirstOrDefault().Value;
                    lossmod.CodeTypes.Option.Where(a => a.TableName.Equals(LossCodeMappingHelper.CoverageType)).Select(x => x).ToList<PolicyOptions>().ForEach(a => model.CvgCodeTypes.Add(new ComboItems { Label = a.OptionText, Value = a.Value.ToString(), }));
                    model.Policylob = model.PolicyLob.FirstOrDefault().Value;
                    model.Coveragetype = model.CvgCodeTypes.FirstOrDefault().Value;

                }

                if (model.UsePolicyInterface)
                {
                    this.GetPolicySystem(model);
                    isInternalLossType = false;
                }

                // Fetch loss codes, either policy system loss code or claims loss code.
                LossCodeFilterData filterData = new LossCodeFilterData();
                filterData.CoverageType = model.Coveragetype;
                filterData.PolicyClaimLob = model.Policylob;
                filterData.PolicySystemID = model.Policysystem.Split("_")[0];
                filterData.PolicySystemTypeID = model.Policysystem.Split("_")[1];
                filterData.PolicySystemLossCode = model.Polsyslosscode;
                filterData.IsInternalLossType = isInternalLossType;

                LossCodes losscodes = this.GetLossType(filterData);
                model.PolsysLossTypCodes = losscodes.PolsysLossTypCodes;
                model.ClaimlosscodeList.Insert(0, new ComboItems { Label = string.Empty, Value = "-1" });
            }
        }

        private void GetPolicySystem(LossCodeMappingConfigurationData model)
        {
            DataSet oDS = new DataSet();
            XmlDocument oResponse;
            string data = string.Empty;
            XElement xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForPolicysystems();
            this.CallCWS("LossCodeMappingAdaptor.PolicySystems", xmlTemplate, out data, false, true, model);
            oResponse = LossCodeMappingHelper.ReturnXmlDocument(data);
            List<PolicySystemOptions> policylist = oResponse?.SelectSingleNode("//PolicySystemList")?.OuterXml?.DeserializeXML<PolicySystems>().Option;
            policylist?.ForEach(a => model.PolicyIntSystems.Add(new ComboItems { Label = a.Text, Value = $"{a.Value.ToString()}_{a.PolicySystemType}" }));
            model.Policysystem = policylist?.FirstOrDefault().Value.ToString() + "_" + policylist?.FirstOrDefault().PolicySystemType;
        }
    }
}
