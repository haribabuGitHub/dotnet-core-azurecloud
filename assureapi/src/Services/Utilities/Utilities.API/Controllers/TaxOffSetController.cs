// <copyright file="TaxOffSetController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers
{
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.TaxoffsetMapping;
    using Utilities.Infrastructure;

    /// <summary>
    /// TaxOffSetController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class TaxOffSetController : NonFdmBaseController
    {
        // <summary> The ITaxMappingAdaptor adaptor.// </summary>
        private readonly ITaxMappingAdaptor taxmappingAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="TaxOffSetController"/> class.
        /// </summary>
        /// <param name="taxmappingAdaptor">The taxmappingAdaptor.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public TaxOffSetController(
          ITaxMappingAdaptor taxmappingAdaptor, ISharedServices sharedServices, ICommonService commonService)
           : base(sharedServices, commonService)
        {
            this.taxmappingAdaptor = taxmappingAdaptor;
        }

        /// <summary>Gets the GetTaxOffSet.</summary>
        /// <returns>
        ///  GetTaxOffSet list.
        /// </returns>
        [Route("permissions", Name = "taxoffset_view1")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetTaxOffSetList()
        {
            TaxoffsetListMapping objTaxoffsetListMapping = TaxOffSetHelper.GetTaxOffSetList(this.UserLogin, this.taxmappingAdaptor);
            objTaxoffsetListMapping.Options = this.CreateAccessLinks("taxoffset");
            return this.Ok(objTaxoffsetListMapping);
        }

        /// <summary>Gets the GetTaxOffSet.</summary>
        /// <param name="countryId">The CountryId.</param>
        /// <returns>
        ///  GetTaxOffSet list.
        /// </returns>
        [Route("{countryId:int}", Name = "taxoffset_view2")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetTaxOffSet([FromRoute] int countryId)
        {
            TaxoffsetMapping objTaxoffsetMapping = TaxOffSetHelper.GetTaxOffSet(this.UserLogin, this.taxmappingAdaptor, countryId);
            return this.Ok(objTaxoffsetMapping);
        }

        /// <summary>Gets the GetStateTaxList.</summary>
        /// <returns>
        /// GetStateTax list.
        /// </returns>
        [Route("stateTax", Name = "taxoffset_view3")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetStateTaxList()
        {
            StateTaxMapping objStateTaxOffsetMapping = TaxOffSetHelper.GetStateTaxList(this.UserLogin, this.taxmappingAdaptor);
            return this.Ok(objStateTaxOffsetMapping);
        }

        /// <summary>
        /// Save StateTax.
        /// </summary>
        /// <param name="stateTax">The StateTax.</param>
        /// <param name="country">The country.</param>
        /// <returns>Save the StateTax.</returns>
        [Route("{country}", Name = "taxoffset_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveStateTax([FromBody] StateTax stateTax, [FromRoute] string country)
        {
            bool success = TaxOffSetHelper.SaveStateTax(this.UserLogin, this.taxmappingAdaptor, stateTax, country);
            return this.Ok(success);
        }

        /// <summary>
        /// Delete StateTax.
        /// </summary>
        /// <param name="rowIds">The RowIds.</param>
        /// <returns>true if deleted.</returns>
        [Route("{rowIds}", Name = "taxoffset_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteStateTax([FromRoute] string rowIds)
        {
            bool success = TaxOffSetHelper.DeleteStateTaxInfo(this.UserLogin, this.taxmappingAdaptor, rowIds);
            return this.Ok(success);
        }

        /// <summary>
        /// Save FederalTaxInfo.
        /// </summary>
        /// <param name="taxoffsetList">The TaxoffsetList.</param>
        /// <returns>Save the FederalTaxInfo.</returns>
        [Route("federalTax", Name = "taxoffset_update2")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveFederalTaxInfo([FromBody] TaxoffsetList taxoffsetList)
        {
            bool success = TaxOffSetHelper.SaveFederalTaxInfo(this.UserLogin, this.taxmappingAdaptor, taxoffsetList);
            return this.Ok(success);
        }

        /// <summary>
        /// Save offsets.
        /// </summary>
        /// <param name="taxoffsetList">The TaxoffsetList.</param>
        /// <returns>Save the offsets.</returns>
        [Route("OffSet", Name = "taxoffset_update3")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveOffsets([FromBody] TaxoffsetList taxoffsetList)
        {
            bool success = TaxOffSetHelper.SaveOffsets(this.UserLogin, this.taxmappingAdaptor, taxoffsetList);
            return this.Ok(success);
        }
    }
}