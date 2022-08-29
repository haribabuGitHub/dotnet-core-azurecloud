// <copyright file="LossCodeMappingController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Application.Models.Common;

    /// <summary>
    /// Loss code mapping configurations.
    /// </summary>
    [Route("[controller]")]
    [Authorize]
    public class LossCodeMappingController : NonFdmBaseController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LossCodeMappingController"/> class.
        /// </summary>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The commonService.</param>
        public LossCodeMappingController(ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
        }

        /// <summary>
        /// Loss code mapping data.
        /// </summary>
        /// <returns>Return configuration data.</returns>
        [Route("configuration/data", Name = "losscodemapping_configuration")]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "policyconfiguration")]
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
        /// <param name="lossCodeFilterData">Loss code filter data.</param>
        /// <returns>Return configuration data.</returns>
        [Route("policysystems/{policySystemId}/losscodes", Name = "losscodes_get")]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "policyconfiguration")]
        [HttpGet]
        public IActionResult LossCodes([FromQuery]LossCodeFilterData lossCodeFilterData)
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
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "policyconfiguration")]
        public IActionResult LossCodeMappings([FromQuery] LossMapDataSearchParams parameters)
        {
            XElement xmlTemplate;
            LossCodeMappingData model = new LossCodeMappingData();
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForAllMappings(parameters);
            this.CallCWS("LossCodeMappingAdaptor.GetAllMapping", xmlTemplate, out string data, false, true, parameters);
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
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "policyconfiguration")]
        public IActionResult AddLossCodeMapping([FromBody]LossCodeMappingConfigurationData model)
        {
            XElement xmlTemplate;
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForAdd(model);
            this.CallCWS("LossCodeMappingAdaptor.AddNewMapping", xmlTemplate, out _, false, false, model);
            return this.Ok(new HttpResponseMessage(System.Net.HttpStatusCode.Created));
        }

        /// <summary>
        /// Deletes the mapping.
        /// </summary>
        /// <param name="rowID">The mapping row Id.</param>
        /// <returns>Returns the status code.</returns>
        [Route("{rowID}", Name = "losscodemapping_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "policyconfiguration")]
        public IActionResult DeleteLossCodeMapping([FromRoute] int rowID)
        {
            XElement xmlTemplate;
            LossCodeMappingConfigurationData model = new LossCodeMappingConfigurationData();
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForDeletion(rowID);
            bool result = this.CallCWS("LossCodeMappingAdaptor.DeleteCodeMapping", xmlTemplate, out string _, false, false, model);
            return this.Ok(result);
        }

        /// <summary>
        /// Export loss code mapping.
        /// </summary>
        /// <param name="policySystemId">Policy system identifier.</param>
        /// <returns>Returns the status code.</returns>
        [Route("policysystems/{policySystemId:int}/export", Name = "losscodemapping_export")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "policyconfiguration")]
        public IActionResult ExportLossCodeMapping([FromRoute] int policySystemId)
        {
            XElement xmlTemplate;
            LossCodeMappingConfigurationData model = new LossCodeMappingConfigurationData();
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForExport(policySystemId);
            this.CallCWS("LossCodeMappingAdaptor.ExportMapping", xmlTemplate, out string data, false, false, model);
            return this.Ok(LossCodeMappingHelper.ReturnXmlDocument(data).SelectSingleNode("//ExportData")?.InnerText);
        }

        /// <summary>
        /// Import loss code mapping.
        /// </summary>
        /// <param name="import">Import mapping model.</param>
        /// <returns>Returns the status code.</returns>
        [Route("import", Name = "losscodemapping_import")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "policyconfiguration")]
        public IActionResult ImportLossCodeMapping([FromBody] ImportLossCodeMappingInput import)
        {
            XElement xmlTemplate;
            LossCodeMappingConfigurationData model = new LossCodeMappingConfigurationData();
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForImport(import);
            this.CallCWS("LossCodeMappingAdaptor.ImportMappingFromFile", xmlTemplate, out string data, false, false, model);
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
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "policyconfiguration")]
        public IActionResult ReplicateLossCodeMapping([FromBody] ReplicateLossCodeModel replicate)
        {
            XElement xmlTemplate;
            LossCodeMappingConfigurationData model = new LossCodeMappingConfigurationData();
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForReplication(replicate);
            this.CallCWS("LossCodeMappingAdaptor.ReplicateMapping", xmlTemplate, out string data, false, false, model);
            XmlDocument doc = LossCodeMappingHelper.ReturnXmlDocument(data);
            return this.Ok(doc?.SelectSingleNode("//TaskScheduled")?.InnerText);
        }

        /// <summary>
        /// Policy systems.
        /// </summary>
        /// <returns>Returns the status code.</returns>
        [Route("policysystems", Name = "policysystems")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "policyconfiguration")]
        public IActionResult PolicySystems()
        {
            PolicySystemsModel model = new PolicySystemsModel();
            XmlDocument oResponse;
            string data = string.Empty;
            XElement xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForPolicysystems();
            this.CallCWS("LossCodeMappingAdaptor.PolicySystems", xmlTemplate, out data, false, true, model);
            oResponse = LossCodeMappingHelper.ReturnXmlDocument(data);
            List<PolicySystemOptions> policylist = oResponse?.SelectSingleNode("//PolicySystemList")?.OuterXml?.DeserializeXML<PolicySystems>().Option;
            policylist?.ForEach(a => model.PolicySystems.Add(new ComboItems { Label = a.Text, Value = $"{a.Value}_{a.PolicySystemType}" }));
            model.DefaultPolicySystemValue = $"{policylist?.FirstOrDefault().Value.ToString()}_{policylist?.FirstOrDefault().PolicySystemType.ToString()}";

            return this.Ok(model);
        }

        /// <summary>
        /// Get the list of all available loss code mappings.
        /// </summary>
        /// <param name="id">Coverage loss mapping identifier.</param>
        /// <returns>The mapping list.</returns>
        [Route("{id:int}/reserves", Name = "losscodemapping_getreservemappings")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "policyconfiguration")]
        public IActionResult CoverageLossReserveMappings([FromRoute] int id)
        {
            XElement xmlTemplate;
            MappedReserves model = new MappedReserves();
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForAllReserveMappings(id);
            this.CallCWS("LossCodeMappingAdaptor.GetReserveMapping", xmlTemplate, out string data, false, true, model);
            model.Embedded = LossCodeMappingHelper.ReturnXmlDocument(data).SelectSingleNode("//LossCodeMappingAdaptor//ReserveList")?.OuterXml?.DeserializeXML<ReserveList>();
            return this.Ok(model);
        }

        /// <summary>
        /// Loss code mapping data.
        /// </summary>
        /// <param name="rowId">Coverage loss code mapping identifier.</param>
        /// <returns>Return configuration data.</returns>
        [Route("reserves", Name = "losscodemapping_reservetypes")]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "policyconfiguration")]
        [HttpGet]
        public IActionResult ReserveTypes([FromQuery] int rowId)
        {
            MappingReserveTypes model = new MappingReserveTypes();
            model.RowID = rowId;
            this.GetReserveTypes(model);
            return this.Ok(model);
        }

        /// <summary>
        /// Adds a loss code mapping.
        /// </summary>
        /// <param name="model">Loss code mapping model.</param>
        /// <returns>Returns the status code.</returns>
        [Route("reserves", Name = "losscodemapping_addmapping")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "policyconfiguration")]
        public IActionResult AddLossCodeMAppingReserve([FromBody] ReserveMappingModel model)
        {
            XElement xmlTemplate;
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForAddingReserve(model);
            this.CallCWS("LossCodeMappingAdaptor.AddReserveNewMapping", xmlTemplate, out _, false, false, model);
            return this.Ok(new HttpResponseMessage(System.Net.HttpStatusCode.Created));
        }

        /// <summary>
        /// Gets either policy system loss type code or claims loss type code.
        /// </summary>
        /// <param name="lossCodeFilterData">Loss code filter data.</param>
        /// <returns>Loss codes either policy system codes or claims codes.</returns>
        private LossCodes GetLossType(LossCodeFilterData lossCodeFilterData)
        {
            XElement xmlTemplate = null;
            LossCodes lossCodeModel = new LossCodes();
            xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForLossType(lossCodeFilterData);
            this.CallCWS("LossCodeMappingAdaptor.GetLossType", xmlTemplate, out string data, false, false, lossCodeModel);
            lossCodeModel.LossTypes = LossCodeMappingHelper.ReturnXmlDocument(data).SelectSingleNode("//LossCodeMapping//LossTypes")?.OuterXml?.DeserializeXML<LossTypes>();

            // Fill either policy system loss type or internal loss type flagged on isInternalLossType.
            if (lossCodeFilterData.IsInternalLossType)
            {
                // internal loss type.
                lossCodeModel.LossTypes.Option.ForEach(a => lossCodeModel.ClaimLossCodeList.Add(new ComboItems { Label = a.OptionText, Value = a.Value.ToString(), }));
            }
            else
            {
                // policy system loss type.
                lossCodeModel.LossTypes.Option.ForEach(a => lossCodeModel.PolSysLossTypCodes.Add(new ComboItems { Label = a.OptionText, Value = a.Value.ToString(), }));
                lossCodeModel.ClaimLossCodeList.Insert(0, new ComboItems { Label = string.Empty, Value = "-1", });
            }

            return lossCodeModel;
        }

        private void GetCodeType(LossCodeMappingConfigurationData model)
        {
            bool isInternalLossType = true;
            XElement xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForCodeType(false);
            this.CallCWS("LossCodeMappingAdaptor.GetCodeType", xmlTemplate, out string data, false, true, model);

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
                    model.PolicyClaimLob = model.PolicyLob.FirstOrDefault().Value;
                    lossmod.CodeTypes.Option.Where(a => a.TableName.Equals(LossCodeMappingHelper.CoverageType)).Select(x => x).ToList<PolicyOptions>().ForEach(a => model.CvgCodeTypes.Add(new ComboItems { Label = a.OptionText, Value = a.Value.ToString(), }));
                    model.PolicyClaimLob = model.PolicyLob.FirstOrDefault().Value;
                    model.CoverageType = model.CvgCodeTypes.FirstOrDefault().Value;
                }

                if (model.UsePolicyInterface)
                {
                    this.GetPolicySystem(model);
                    isInternalLossType = false;
                }

                // Fetch loss codes, either policy system loss code or claims loss code.
                LossCodeFilterData filterData = new LossCodeFilterData
                {
                    CoverageType = model.CoverageType,
                    PolicyClaimLob = model.PolicyClaimLob,
                    PolicySystemID = model.PolicySystem.Split("_")[0],
                    PolicySystemTypeID = model.PolicySystem.Split("_")[1],
                    PolicySystemLossCode = model.PolSysLossCode,
                    IsInternalLossType = isInternalLossType,
                    UsePolicyInterface = model.UsePolicyInterface,
                };

                LossCodes losscodes = this.GetLossType(filterData);
                model.PolSysLossTypCodes = losscodes.PolSysLossTypCodes;
                model.ClaimLossCodeList.Insert(0, new ComboItems { Label = string.Empty, Value = "-1" });
            }
        }

        private void GetReserveTypes(MappingReserveTypes model)
        {
            XElement xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForCodeType(true, model.RowID);
            this.CallCWS("LossCodeMappingAdaptor.GetCodeType", xmlTemplate, out string data, false, true, model);
            if (!string.IsNullOrEmpty(data))
            {
                XmlDocument xmlRequest = LossCodeMappingHelper.ReturnXmlDocument(data);
                LossCodeMappingInput reserveTypes = xmlRequest.SelectSingleNode("//LossCodeMapping")?.OuterXml?.DeserializeXML<LossCodeMappingInput>();

                if (reserveTypes != null)
                {
                    reserveTypes.CodeTypes.Option.Where(a => a.TableName.Equals(LossCodeMappingHelper.ReserveType)).Select(x => x).ToList<PolicyOptions>().ForEach(a => model.ReserveTypeList.Add(new ComboItems { Label = a.OptionText, Value = a.Value.ToString(), }));
                }
                else
                {
                    model.ReserveTypeList.Clear();
                }

                model.CaptionData = reserveTypes?.CaptionData;
            }
        }

        private void GetPolicySystem(LossCodeMappingConfigurationData model)
        {
            XmlDocument oResponse;
            string data = string.Empty;
            XElement xmlTemplate = LossCodeMappingHelper.GetMessageTemplateForPolicysystems();
            this.CallCWS("LossCodeMappingAdaptor.PolicySystems", xmlTemplate, out data, false, true, model);
            oResponse = LossCodeMappingHelper.ReturnXmlDocument(data);
            List<PolicySystemOptions> policylist = oResponse?.SelectSingleNode("//PolicySystemList")?.OuterXml?.DeserializeXML<PolicySystems>().Option;
            policylist?.ForEach(a => model.PolicyIntSystems.Add(new ComboItems { Label = a.Text, Value = $"{a.Value}_{a.PolicySystemType}" }));
            model.PolicySystem = $"{policylist?.FirstOrDefault().Value.ToString()}_{policylist?.FirstOrDefault().PolicySystemType}";
        }
    }
}
