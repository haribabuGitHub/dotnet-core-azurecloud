// <copyright file="FeeScheduleController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.ExceptionTypes;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Application.Models.Common;
    using Utilities.Application.Models.FeeSchedule;
    using Utilities.Application.Models.ImportFeeSchedule;
    using Utilities.Infrastructure;

    /// <summary>
    /// FeeScheduleController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class FeeScheduleController : NonFdmBaseController
    {
        ///// <summary>
        ///// The brsFeeTableAdaptor Interface.
        ///// </summary>
        private readonly IBrsFeeTableAdaptor brsFeeTableAdaptor;

        ///// <summary>
        ///// The brsModifierValueAdaptor Interface.
        ///// </summary>
        private readonly IBrsModifierValueAdaptor brsModifierValueAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="FeeScheduleController"/> class.
        /// </summary>
        /// <param name="sharedServices">The shared service.</param>
        /// <param name="brsFeeTableAdaptor">The brsFeeTableAdaptor.</param>
        /// <param name="commonService">The commonService.</param>
        /// <param name="brsModifierValueAdaptor">The brsModifierValueAdaptor.</param>
        public FeeScheduleController(ISharedServices sharedServices, IBrsFeeTableAdaptor brsFeeTableAdaptor, ICommonService commonService, IBrsModifierValueAdaptor brsModifierValueAdaptor)
            : base(sharedServices, commonService)
        {
            this.brsFeeTableAdaptor = brsFeeTableAdaptor ?? throw new ArgumentNullException(nameof(brsFeeTableAdaptor));
            this.brsModifierValueAdaptor = brsModifierValueAdaptor ?? throw new ArgumentNullException(nameof(brsModifierValueAdaptor));
        }

        /// <summary>
        /// GetFeeScheduleList.
        /// </summary>
        /// <returns>List of Fee Schedule.</returns>
        [Route("", Name = "feeschedule_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "feeschedule")]
        public IActionResult GetFeeScheduleList()
        {
            FeeScheduleMapping feeScheduleMapping = new ();
            string lookupSearchFilter = FeeScheduleHelper.GetLookupFilter(CommonFunctions.GetQueryStrings(this.Request), this.UserLogin);
            FeeScheduleList feeScheduleListResponse = FeeScheduleHelper.GetFeeScheduleList(this.UserLogin, this.brsFeeTableAdaptor, lookupSearchFilter);

            if (feeScheduleListResponse != null)
            {
                feeScheduleMapping.Embedded = feeScheduleListResponse;
            }

            return this.Ok(feeScheduleMapping);
        }

        /// <summary>
        /// Gets Permissions.
        /// </summary>
        /// <returns>Permission Links.</returns>
        [Route("permissions", Name = "feeschedule_permissions")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetPermissions()
        {
            Options options = this.CreateAccessLinks("feeschedule");
            return this.Ok(options);
        }

        /// <summary>
        /// GetControlsValue.
        /// </summary>
        /// <returns>List of Controls Value.</returns>
        [Route("controlsvalue/dbtype/{dbtype?}", Name = "getcontrolsvalue")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "feeschedule")]
        public IActionResult GetControlsValue()
        {
            Dictionary<string, string> requestParams = RequestParmaHelper.GetQueryStrings(this.Request);
            FeeScheduleTable feeSchedule = CommonHelper.DictionaryToObject<FeeScheduleTable>(requestParams);
            string dbType = (string)this.Request.RouteValues["dbtype"];
            feeSchedule.DbType = dbType;
            XElement xmlTemplate = FeeScheduleHelper.GetMessageTemplate();
            this.CallCWS("BrsFeeTableDetailAdaptor.Get", xmlTemplate, out string data, true, false, feeSchedule);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            XmlDocument oResponse = FeeScheduleHelper.ReturnXmlDocument(data);
            Control dbTypeControl = oResponse?.SelectSingleNode("//control[@name='DbType']")?.OuterXml?.DeserializeXML<Control>();
            Control feeScheduleControl = oResponse?.SelectSingleNode("//control[@name='FeeSchedule']")?.OuterXml?.DeserializeXML<Control>();
            Control ucrPercControl = oResponse?.SelectSingleNode("//control[@name='UCRPerc']")?.OuterXml?.DeserializeXML<Control>();
            Control eobCodeControl = oResponse?.SelectSingleNode("//control[@name='EobCode']")?.OuterXml?.DeserializeXML<Control>();

            dbTypeControl?.Options.ForEach(a => feeSchedule.DbTypeList.Add(new ComboItems { Label = a.Text, Value = a.Value }));
            feeScheduleControl?.Options.ForEach(a => feeSchedule.FeeScheduleList.Add(new ComboItems { Label = a.Text, Value = a.Value }));
            ucrPercControl?.Options.ForEach(a => feeSchedule.UcrPercList.Add(new ComboItems { Label = a.Text, Value = a.Value }));
            eobCodeControl?.Options.ForEach(a => feeSchedule.EobCodeList.Add(new ComboItems { Label = a.Text, Value = a.Value }));
            feeSchedule.EobCodeList = feeSchedule.EobCodeList.OrderBy(item => item.Label).ToList();
            if (feeSchedule.EobCodeList != null && feeSchedule.EobCodeList.Count > 0)
            {
                feeSchedule.EobCode = feeSchedule.EobCodeList[0].Value;
            }

            return this.Ok(feeSchedule);
        }

        /// <summary>
        /// GetControlsValue.
        /// </summary>
        /// <param name="feeSchedule">The feeSchedule.</param>
        /// <returns>List of Controls Value.</returns>
        [Route("", Name = "feeschedule_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public IActionResult SaveFeeSchedule([FromBody] FeeScheduleTable feeSchedule)
        {
            feeSchedule.State = Conversion.ConvertObjToStr(feeSchedule.StateCode?.Id);
            XElement xmlTemplate = FeeScheduleHelper.GetMessageTemplate();
            this.CallCWS("BrsFeeTableDetailAdaptor.Save", xmlTemplate, out string data, true, true, feeSchedule);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            XmlDocument oResponse = FeeScheduleHelper.ReturnXmlDocument(data);
            return this.Ok(oResponse);
        }

        /// <summary>
        /// UpdateFeeSchedule.
        /// </summary>
        /// <param name="rowId">The rowId.</param>
        /// <param name="feeSchedule">The feeSchedule.</param>
        /// <returns>List of Controls Value.</returns>
        [Route("{rowId}", Name = "updatefeeschedule")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public IActionResult UpdateFeeSchedule([FromRoute] string rowId, [FromBody] FeeScheduleTable feeSchedule)
        {
            feeSchedule.State = Conversion.ConvertObjToStr(feeSchedule.StateCode?.Id);
            XElement xmlTemplate = FeeScheduleHelper.GetMessageTemplate();
            feeSchedule.RowId = rowId;
            this.CallCWS("BrsFeeTableDetailAdaptor.Save", xmlTemplate, out string data, true, true, feeSchedule);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            XmlDocument oResponse = FeeScheduleHelper.ReturnXmlDocument(data);
            return this.Ok(oResponse);
        }

        /// <summary>
        /// Delete FeeScheduleList.
        /// </summary>
        /// <param name="rowId">The rowId.</param>
        /// <returns>List of Fee Schedule.</returns>
        [Route("{rowId}", Name = "deletefeeschedulelist")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public IActionResult DeleteFeeScheduleList(string rowId)
        {
            bool returnStatus = FeeScheduleHelper.DeleteFeeSchedule(this.UserLogin, this.brsFeeTableAdaptor, rowId);
            return this.Ok(returnStatus);
        }

        /// <summary>
        /// Delete BRS Modifier Value.
        /// </summary>
        /// <param name="rowId">The rowId.</param>
        /// <returns>List of Fee Schedule.</returns>
        [Route("brsmodifiervalue/{rowId:int}", Name = "deletebrsmodifiervalue")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public IActionResult DeleteBrsModifierValue([FromRoute] int rowId)
        {
            bool returnStatus = FeeScheduleHelper.DeleteBrsModifierValue(this.UserLogin, this.brsModifierValueAdaptor, rowId);
            return this.Ok(returnStatus);
        }

        /// <summary>
        /// GetModifierValuesList.
        /// </summary>
        /// <param name="tableid">The tableid.</param>
        /// <returns>List of Modifier Values.</returns>
        [Route("modifiervalues/{tableid:int}", Name = "getmodifiervalueslist")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "feeschedule")]
        public IActionResult GetModifierValuesList([FromRoute] int tableid)
        {
            ModifierValuesMapping modifierValuesMapping = new ();
            BrsModifierValuesList brsModifierValuesListResponse = new ();
            XElement xmlTemplate = FeeScheduleHelper.InputXMLDocForModifierValues(tableid);
            this.CallCWS("BrsModifierValuesAdaptor.Get", xmlTemplate, out string data, false, false, brsModifierValuesListResponse);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            XmlDocument oResponse = FeeScheduleHelper.ReturnXmlDocument(data);
            brsModifierValuesListResponse = oResponse?.SelectSingleNode("//BRSModifierValuesList")?.OuterXml?.DeserializeXML<BrsModifierValuesList>();

            brsModifierValuesListResponse = FeeScheduleHelper.GetModifierValueList(this.UserLogin, brsModifierValuesListResponse);

            if (brsModifierValuesListResponse != null)
            {
                modifierValuesMapping.Embedded = brsModifierValuesListResponse;
            }

            return this.Ok(modifierValuesMapping);
        }

        /// <summary>
        /// GetModifierValueById.
        /// </summary>
        /// <param name="brsModifierValue">The brsModifierValue.</param>
        /// <returns>List of Modifier Values.</returns>
        [Route("modifiervaluebyid", Name = "getmodifiervaluebyid")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "feeschedule")]
        public IActionResult GetModifierValueById([FromBody] BrsModifierValueListRow brsModifierValue)
        {
            XElement xmlTemplate = FeeScheduleHelper.GetMessageTemplate();
            this.CallCWS("BrsModifierValueAdaptor.Get", xmlTemplate, out string data, true, false, brsModifierValue);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            XmlDocument oResponse = FeeScheduleHelper.ReturnXmlDocument(data);
            BrsModifierValuesList brsModifierValuesListResponse = oResponse?.SelectSingleNode("//BRSModifierValuesList")?.OuterXml?.DeserializeXML<BrsModifierValuesList>();
            return this.Ok(brsModifierValuesListResponse);
        }

        /// <summary>
        /// Save Brs Modifier Value.
        /// </summary>
        /// <param name="brsModifierValue">The brsModifierValue.</param>
        /// <returns>List of Controls Value.</returns>
        [Route("brsmodifiervalue", Name = "savebrsmodifiervalue")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public IActionResult SaveBrsModifierValue([FromBody] BrsModifierValueListRow brsModifierValue)
        {
            XElement xmlTemplate = FeeScheduleHelper.BrsModifierValuesXmlDoc(brsModifierValue);
            this.CallCWS("BrsModifierValueAdaptor.Save", xmlTemplate, out string data, false, false, brsModifierValue);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            XmlDocument oResponse = FeeScheduleHelper.ReturnXmlDocument(data);
            return this.Ok(oResponse);
        }

        /// <summary>
        /// update Brs Modifier Value.
        /// </summary>
        /// <param name="rowId">The rowId.</param>
        /// /// <param name="brsModifierValue">The brsModifierValue.</param>
        /// <returns>List of Controls Value.</returns>
        [Route("brsmodifiervalue/{rowId}", Name = "updatebrsmodifiervalue")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public IActionResult UpdateBrsModifierValue([FromRoute] string rowId, [FromBody] BrsModifierValueListRow brsModifierValue)
        {
            brsModifierValue.RowId = rowId;
            XElement xmlTemplate = FeeScheduleHelper.BrsModifierValuesXmlDoc(brsModifierValue);
            this.CallCWS("BrsModifierValueAdaptor.Save", xmlTemplate, out string data, true, true, brsModifierValue);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            XmlDocument oResponse = FeeScheduleHelper.ReturnXmlDocument(data);
            return this.Ok(oResponse);
        }

        /// <summary>
        /// GetBrsHospitalPerDiemValue.
        /// </summary>
        /// <param name="tableId">The tableId.</param>
        /// <returns>List of Controls Value.</returns>
        [Route("brshospitalperdiemvalue/{tableid}", Name = "getbrshospitalperdiemvalue")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "feeschedule")]
        public IActionResult GetBrsHospitalPerDiemValue([FromRoute] string tableId)
        {
            BrsHospitalPerDiemModel brsHospitalPerDiemModel = new ()
            {
                TableId = tableId,
            };
            XElement xmlTemplate = FeeScheduleHelper.GetMessageTemplate();
            this.CallCWS("BrsHospitalPerDiemValuesAdaptor.Get", xmlTemplate, out string data, true, true, brsHospitalPerDiemModel);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            XmlDocument oResponse = FeeScheduleHelper.ReturnXmlDocument(data);
            Control feeScheduleControl = oResponse?.SelectSingleNode("//control[@name='FeeSche']")?.OuterXml?.DeserializeXML<Control>();
            feeScheduleControl?.Options.ForEach(a => brsHospitalPerDiemModel.FeeScheduleList.Add(new ComboItems { Label = a.Text, Value = a.Value }));
            return this.Ok(brsHospitalPerDiemModel);
        }

        /// <summary>
        /// SaveBrsHospitalPerDiem.
        /// </summary>
        /// <param name="brsHospitalPerDiemModel">The brsHospitalPerDiemModel.</param>
        /// <returns>List of Controls Value.</returns>
        [Route("brshospitalperdiem", Name = "savebrshospitalperdiem")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public IActionResult SaveBrsHospitalPerDiem([FromBody] BrsHospitalPerDiemModel brsHospitalPerDiemModel)
        {
            XElement xmlTemplate = FeeScheduleHelper.GetMessageTemplate();
            this.CallCWS("BrsHospitalPerDiemValuesAdaptor.Save", xmlTemplate, out string data, true, true, brsHospitalPerDiemModel);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            XmlDocument oResponse = FeeScheduleHelper.ReturnXmlDocument(data);
            return this.Ok(oResponse);
        }

        /// <summary>
        /// GetFactorList.
        /// </summary>
        /// <param name="tableid">The tableid.</param>
        /// <returns>List of Modifier Values.</returns>
        [Route("factor/{tableid:int}", Name = "getfactorlist")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "feeschedule")]
        public IActionResult GetFactorList([FromRoute] int tableid)
        {
            BrsFactorMapping brsFactorMapping = new ();
            BrsFactorList factorListResponse = new ();
            XElement xmlTemplate = FeeScheduleHelper.InputXMLDocForFactor(tableid);
            this.CallCWS("BrsFactorsAdaptor.Get", xmlTemplate, out string data, false, false, factorListResponse);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            XmlDocument oResponse = FeeScheduleHelper.ReturnXmlDocument(data);
            factorListResponse = oResponse?.SelectSingleNode("//BRSFactorsList")?.OuterXml?.DeserializeXML<BrsFactorList>();
            factorListResponse = FeeScheduleHelper.GeFactorList(factorListResponse);

            if (factorListResponse != null)
            {
                brsFactorMapping.Embedded = factorListResponse;
            }

            return this.Ok(brsFactorMapping);
        }

        /// <summary>
        /// Save Brs Factor.
        /// </summary>
        /// <param name="brsFactor">The brsFactor.</param>
        /// <returns>bool.</returns>
        [Route("brsfactor", Name = "savebrsfactor")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public IActionResult SaveBrsFactor([FromBody] BrsFactor brsFactor)
        {
            XElement xmlTemplate = FeeScheduleHelper.BrsFactorXmlDoc(brsFactor);
            this.CallCWS("BrsFactorAdaptor.Save", xmlTemplate, out string data, false, false, brsFactor);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            XmlDocument oResponse = FeeScheduleHelper.ReturnXmlDocument(data);
            return this.Ok(oResponse);
        }

        /// <summary>
        /// Save Brs Factor.
        /// </summary>
        /// <param name="rowId">The rowId.</param>
        /// <param name="brsFactor">The brsFactor.</param>
        /// <returns>bool.</returns>
        [Route("brsfactor/{rowId}", Name = "updatebrsfactor")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public IActionResult UpdateBrsFactor([FromRoute] string rowId, [FromBody] BrsFactor brsFactor)
        {
            brsFactor.RowId = rowId;
            XElement xmlTemplate = FeeScheduleHelper.BrsFactorXmlDoc(brsFactor);
            this.CallCWS("BrsFactorAdaptor.Save", xmlTemplate, out string data, false, false, brsFactor);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            XmlDocument oResponse = FeeScheduleHelper.ReturnXmlDocument(data);
            return this.Ok(oResponse);
        }

        /// <summary>
        /// Delete BRS factor.
        /// </summary>
        /// <param name="rowId">The rowId.</param>
        /// <returns>bool.</returns>
        [Route("brsfactor/{rowId}", Name = "deletebrsfactor")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public IActionResult DeleteBrsFactor([FromRoute] string rowId)
        {
            BrsFactor brsFactor = new ()
            {
                RowId = rowId,
            };
            XElement xmlTemplate = FeeScheduleHelper.InputXMLDocForDeleteFactor(brsFactor);
            bool result = this.CallCWS("BrsFactorAdaptor.Delete", xmlTemplate, out _, false, false, brsFactor);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return this.Ok(result);
        }

        /// <summary>
        /// GetBasicCPTCodeList.
        /// </summary>
        /// <param name="tableid">The tableid.</param>
        /// <returns>List of Modifier Values.</returns>
        [Route("basiccptcode/{tableid:int}", Name = "basiccptcode")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "feeschedule")]
        public IActionResult GetBasicCPTCodeList([FromRoute] int tableid)
        {
            BasicCptCodeMapping basicCptCodeMapping = new ();
            BasicCptCodeList basicCptCodeListResponse = new ();
            XElement xmlTemplate = FeeScheduleHelper.InputXMLDocForCptCodes(tableid);
            this.CallCWS("BrscptCodesListingAdaptor.Get", xmlTemplate, out string data, false, false, basicCptCodeListResponse);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            XmlDocument oResponse = FeeScheduleHelper.ReturnXmlDocument(data);
            basicCptCodeListResponse = oResponse?.SelectSingleNode("//BRSCPTCodesListingList")?.OuterXml?.DeserializeXML<BasicCptCodeList>();

            basicCptCodeListResponse = FeeScheduleHelper.GetBasicCptList(this.UserLogin, basicCptCodeListResponse);

            if (basicCptCodeListResponse != null)
            {
                basicCptCodeMapping.Embedded = basicCptCodeListResponse;
            }

            return this.Ok(basicCptCodeMapping);
        }

        /// <summary>
        /// SaveBasicCPTCode.
        /// </summary>
        /// <param name="basicCptCode">The basicCptCode.</param>
        /// <returns>bool.</returns>
        [Route("basiccptcode", Name = "savebasiccptcode")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public IActionResult SaveBasicCPTCode([FromBody] BasicCptCode basicCptCode)
        {
            XElement xmlTemplate = FeeScheduleHelper.BrsBasicCptCodeXmlDoc(basicCptCode);
            this.CallCWS("BrscptBasicCodeDetailsAdaptor.Save", xmlTemplate, out string data, false, false, basicCptCode);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            XmlDocument oResponse = FeeScheduleHelper.ReturnXmlDocument(data);
            return this.Ok(oResponse);
        }

        /// <summary>
        /// Update BasicCPTCode.
        /// </summary>
        /// <param name="rowId">The rowId.</param>
        /// <param name="basicCptCode">The basicCptCode.</param>
        /// <returns>bool.</returns>
        [Route("basiccptcode/{rowId}", Name = "updatebasiccptcode")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public IActionResult UpdateBasicCPTCode([FromRoute] string rowId, [FromBody] BasicCptCode basicCptCode)
        {
            basicCptCode.RowId = rowId;
            basicCptCode.CptCodeComp = rowId;
            XElement xmlTemplate = FeeScheduleHelper.BrsBasicCptCodeXmlDoc(basicCptCode);
            this.CallCWS("BrscptBasicCodeDetailsAdaptor.Save", xmlTemplate, out string data, false, false, basicCptCode);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            XmlDocument oResponse = FeeScheduleHelper.ReturnXmlDocument(data);
            return this.Ok(oResponse);
        }

        /// <summary>
        /// Delete Basic Cpt Code.
        /// </summary>
        /// <param name="rowId">The rowId.</param>
        /// <returns>bool.</returns>
        [Route("basiccptcode/{rowId}", Name = "deletebasiccptcode")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public IActionResult DeleteBasicCptCode([FromRoute] string rowId)
        {
            BasicCptCode basicCptCode = new ()
            {
                RowId = rowId,
            };
            XElement xmlTemplate = FeeScheduleHelper.InputXMLDocForDeleteBasicCpt(basicCptCode);
            bool result = this.CallCWS("BrscptCodesListingAdaptor.Delete", xmlTemplate, out _, false, false, basicCptCode);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return this.Ok(result);
        }

        /// <summary>
        /// SaveExtendedCPTCode.
        /// </summary>
        /// <param name="extendedCptCode">The extendedCptCode.</param>
        /// <returns>bool.</returns>
        [Route("extendedcptcode", Name = "saveextendedcptcode")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public IActionResult SaveExtendedCPTCode([FromBody] BasicCptCode extendedCptCode)
        {
            XElement xmlTemplate = FeeScheduleHelper.GetMessageTemplate();
            this.CallCWS("BrscptExtendedCodeDetailsAdaptor.Save", xmlTemplate, out string data, true, false, extendedCptCode);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            XmlDocument oResponse = FeeScheduleHelper.ReturnXmlDocument(data);
            return this.Ok(oResponse);
        }

        /// <summary>
        /// UpdateExtendedCPTCode.
        /// </summary>
        /// <param name="rowId">The rowId.</param>
        /// <param name="extendedCptCode">The extendedCptCode.</param>
        /// <returns>bool.</returns>
        [Route("extendedcptcode/{rowId}", Name = "updateextendedcptcode")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public IActionResult UpdateExtendedCPTCode([FromRoute] string rowId, [FromBody] BasicCptCode extendedCptCode)
        {
            extendedCptCode.RowId = rowId;
            XElement xmlTemplate = FeeScheduleHelper.GetMessageTemplate();
            this.CallCWS("BrscptExtendedCodeDetailsAdaptor.Save", xmlTemplate, out string data, true, false, extendedCptCode);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            XmlDocument oResponse = FeeScheduleHelper.ReturnXmlDocument(data);
            return this.Ok(oResponse);
        }

        /// <summary>
        /// GetMdbList.
        /// </summary>
        /// <returns>List of Fee Schedule MDB.</returns>
        [Route("mdblist", Name = "getmdblist")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "feeschedule")]
        public IActionResult GetMdbList()
        {
            MdbFileMappingModel mdbFileMappingModel = new ();
            string lookupSearchFilter = FeeScheduleHelper.GetLookupFilterForFSConversion(CommonFunctions.GetQueryStrings(this.Request), this.UserLogin);
            MdbFilesList mdbFilesListResponse = FeeScheduleHelper.GetMdbFileList(this.UserLogin, this.brsFeeTableAdaptor, lookupSearchFilter);

            if (mdbFilesListResponse != null)
            {
                mdbFileMappingModel.Embedded = mdbFilesListResponse;
            }

            return this.Ok(mdbFileMappingModel);
        }

        /// <summary>
        /// Mirgrate Client.
        /// </summary>
        /// <param name="mdbFileModelList">The mdbFileModelList.</param>
        /// <returns>true.</returns>
        [Route("migrateclient", Name = "migrateclient")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public IActionResult MigrateClient([FromBody] List<MdbFileModel> mdbFileModelList)
        {
            bool result = false;
            if (mdbFileModelList.Count > 0)
            {
                bool isValid = FeeScheduleHelper.ValidateToken(this.UserLogin, mdbFileModelList[0].Token);
                if (isValid)
                {
                    foreach (MdbFileModel mdbFileModel in mdbFileModelList)
                    {
                        ImportFeeScheduleModel importFeeScheduleModel = new ()
                        {
                            Provider = "1",
                            FeeScheduleName = mdbFileModel.FeeScheduleName,
                            FeeScheduleType = Conversion.ConvertObjToStr(mdbFileModel.FeeSchudleType),
                            TargetDir = mdbFileModel.Path,
                        };

                        FeeScheduleHelper.ScheduleTask(this.UserLogin, importFeeScheduleModel, isValid, this.brsFeeTableAdaptor);
                    }

                    result = true;
                }
            }

            return this.Ok(result);
        }

        /// <summary>
        /// DownloadFeeScheduleMDBFile.
        /// </summary>
        /// <param name="fileName">The fileName.</param>
        /// <param name="feeScheduleType">The feeScheduleType.</param>
        /// <returns>file content.</returns>
        [Route("downloadfeescheduleMDBfile/{fileName}/{feeScheduleType}", Name = "downloadfeescheduleMDBfile")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "feeschedule")]
        public async Task<IActionResult> DownloadFeeScheduleMDBFile(string fileName, string feeScheduleType)
        {
            return await Task.Run(() =>
            {
                RMConfigurator objRMConfig = new (this.UserLogin.Configuration);

                string filePath = Path.Combine(Path.Combine(Path.Combine(objRMConfig.BasePath, "userdata"), "BRSTargetFolder"), fileName + @".mdb");

                string feeScheduleTypeName = FeeScheduleHelper.GetFeeScheduleTypeName(feeScheduleType);

                using FileStream objFileStream = new (filePath, FileMode.Open);
                using BinaryReader objBReader = new (objFileStream);
                byte[] excelbytes = objBReader.ReadBytes((int)objFileStream.Length);
                using MemoryStream objMemoryStream = new (excelbytes);
                objFileStream.Close();
                string sFileContent = Convert.ToBase64String(objMemoryStream.ToArray());
                FileDetail fileDetail = new ()
                {
                    Name = $"{fileName}_{feeScheduleTypeName}.mdb",
                    FileBase64 = sFileContent,
                };
                return this.Ok(fileDetail);
            });
        }

        /// <summary>
        /// Check All Fee Schedule Upload Status.
        /// </summary>
        /// <returns>bool.</returns>
        [Route("checkAllfeeschedulestatuscompleted", Name = "checkAllfeeschedulestatuscompleted")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "feeschedule")]
        public IActionResult CheckAllFeeScheduleStatusCompleted()
        {
            bool returnStatus = FeeScheduleHelper.CheckAllFeeScheduleStatusCompleted(this.UserLogin, this.brsFeeTableAdaptor);
            return this.Ok(returnStatus);
        }
    }
}