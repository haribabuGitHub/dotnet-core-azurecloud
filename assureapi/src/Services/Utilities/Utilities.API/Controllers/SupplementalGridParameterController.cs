// <copyright file="SupplementalGridParameterController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers
{
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.SupplementalGridParameterSetup;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// SupplementalGridParameterController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class SupplementalGridParameterController : NonFdmBaseController
    {
        // <summary> The ISupplementalGridParameterAdaptor adaptor.// </summary>
        private readonly ISupplementalGridParameterAdaptor supplementalgridAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="SupplementalGridParameterController"/> class.
        /// </summary>
        /// <param name="supplementalgridAdaptor">The supplementalgridAdaptor.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public SupplementalGridParameterController(
          ISupplementalGridParameterAdaptor supplementalgridAdaptor, ISharedServices sharedServices, ICommonService commonService)
           : base(sharedServices, commonService)
        {
            this.supplementalgridAdaptor = supplementalgridAdaptor;
        }

        /// <summary>Gets the GetSupplementalGridSetups.</summary>
        /// <returns>
        ///  GetSupplementalGridSetup list.
        /// </returns>
        [Route("", Name = "supplementalgridparameter_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetSupplementalGridSetups()
        {
            SupplementalGridParameterMapping objSupplementalMapping = SupplementalGridParameterHelper.GetSupplementalGridSetup(this.UserLogin, this.supplementalgridAdaptor);
            objSupplementalMapping.Options = this.CreateAccessLinks("supplementalgridparameter");
            return this.Ok(objSupplementalMapping);
        }

        /// <summary>
        /// Create SupplementalGridParameter.
        /// </summary>
        /// <param name="inputsupplements">SupplementalGridParameter Object.</param>
        /// <returns>Save the SupplementalGridParameter.</returns>
        [Route("", Name = "supplementalgridparameter_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveSupplementalGridSetups([FromBody] SupplementalGridParameter inputsupplements)
        {
            SupplementalGridParameter inputsupplementals = SupplementalGridParameterHelper.SaveSupplementalGridSetup(this.UserLogin, this.supplementalgridAdaptor, inputsupplements);
            return this.Ok(inputsupplementals);
        }
    }
}