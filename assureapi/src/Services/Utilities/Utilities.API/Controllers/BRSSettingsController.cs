// <copyright file="BRSSettingsController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System.Threading.Tasks;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.ExceptionTypes;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.Application;
    using Utilities.Application.Models;

    /// <summary>
    /// BrsSettingsController class.
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Mvc.ControllerBase" />
    [Route("[controller]")]
    [ApiController]
    public class BrsSettingsController : NonFdmBaseController
    {
        private readonly IBrsSettingsHelper brsSettingsHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="BrsSettingsController"/> class.
        /// </summary>
        /// <param name="brsSettingsHelper">brsSettingsHelper.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        public BrsSettingsController(
            IBrsSettingsHelper brsSettingsHelper,
            ISharedServices sharedServices,
            ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.brsSettingsHelper = brsSettingsHelper;
        }

        /// <summary>
        /// Gets the GetBrsSettingsSetup.
        /// </summary>
        /// <returns>brsSettings.</returns>
        [Route("", Name = "brssettings_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "paymentparameter")]
        public async Task<IActionResult> GetBrsSettingsSetup()
        {
            BrsSettingsModel brsSettings = new ();
            this.CallCWS("BrsSettingAdaptor.Get", null, out string sreturnvalue, true, true, brsSettings, "brssettingssetup");
            if (this.Errors?.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            this.brsSettingsHelper.LoadBillPayments(sreturnvalue, brsSettings);
            return await Task.Run(() => this.Ok(brsSettings));
        }

        /// <summary>
        /// Save SaveBrsSettingsSetup.
        /// </summary>
        /// <param name="brsSettingsSetup">brsSettingsSetup.</param>
        /// <returns>brs Settings Setup.</returns>
        [Route("brssettings", Name = "brssettings_update")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "paymentparameter")]
        public async Task<IActionResult> SaveBrsSettingsSetup([FromBody] BrsSettingsModel brsSettingsSetup)
        {
            brsSettingsSetup = this.brsSettingsHelper.SaveAvailableBillPaymentFields(brsSettingsSetup, this.ClientId);
            this.CallCWS("BrsSettingAdaptor.Save", null, out _, true, true, brsSettingsSetup, "brssettingssetup");
            if (this.Errors?.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return await Task.Run(() => this.Ok(brsSettingsSetup));
        }
    }
}