// <copyright file="HolidaySetupController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Utilities.API.Controllers
{
    using System;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.HolidaySetup;
    using Utilities.Infrastructure;

    /// <summary>
    ///  HolidaySetupController.
    /// </summary>
    [Route("holidaysetup")]
    [ApiController]
    public class HolidaySetupController : NonFdmBaseController
    {
        /// <summary>
        /// The holidaysetup adaptor.
        /// </summary>
        private readonly IHolidaySetupAdaptor holidaySetupAdaptor;

        /// <summary>
        /// The holidayssetup adaptor.
        /// </summary>
        private readonly IHolidaysSetupAdaptor holidaysSetupAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="HolidaySetupController"/> class.
        /// </summary>
        /// <param name="holidaySetupAdaptor">The holidaysetup adaptor.</param>
        /// <param name="holidaysSetupAdaptor">The holidayssetup adaptor.</param>
        /// <param name="sharedServices">The shared services.</param>
        public HolidaySetupController(
          IHolidaySetupAdaptor holidaySetupAdaptor, IHolidaysSetupAdaptor holidaysSetupAdaptor, ISharedServices sharedServices)
           : base(sharedServices, null)
        {
            this.holidaySetupAdaptor = holidaySetupAdaptor ?? throw new ArgumentNullException(nameof(holidaySetupAdaptor));
            this.holidaysSetupAdaptor = holidaysSetupAdaptor ?? throw new ArgumentNullException(nameof(holidaysSetupAdaptor));
        }

        /// <summary>Gets the HolidaySetup.</summary>
        /// <returns>
        ///  HolidaySetupList.
        /// </returns>
        [Route("", Name = "holidaysetup_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]

        public IActionResult GetHolidaySetup()
        {
            HolidaySetupMapping holidaylistmapping = HolidaySetupHelper.GetHolidaySetup(this.UserLogin, this.holidaysSetupAdaptor);
            holidaylistmapping.Options = this.CreateAccessLinks("holidaysetup");
            return this.Ok(holidaylistmapping);
        }

        /// <summary>
        /// Create HolidaySetup.
        /// </summary>
        /// <param name="holidaysetups">Holidaysetup Object.</param>
        /// <returns>Save the Holidaysetup.</returns>
        [Route("", Name = "holidaysetup_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult CreateHolidaySetup([FromBody] HolidaySetup holidaysetups)
        {
            HolidaySetup holidaySetup = HolidaySetupHelper.SaveHolidaySetup(this.UserLogin, this.holidaySetupAdaptor, holidaysetups);
            return this.Ok(holidaySetup);
        }

        /// <summary>Deletes the DeleteHolidaysetup.</summary>
        /// <param name="date">The row identifier date.</param>
        /// <param name="orgId">The unique identifier orgId.</param>
        /// <returns>true if deleted.</returns>
        [Route("holdate/{date:int}/orgId/{orgId:int}", Name = "holidaysetup_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteHolidaySetup([FromRoute] int date, [FromRoute] int orgId)
        {
            bool success;
            success = HolidaySetupHelper.DeleteHolidaySetup(this.UserLogin, this.holidaySetupAdaptor, date.ToString(), orgId.ToString());
            return this.Ok(success);
        }

        /// <summary>
        /// Edits holidaysetup.
        /// </summary>
        /// <param name="holidaysetups">The holidaysetup object.</param>
        /// <returns>Edit holidaysetup.</returns>
        [Route("", Name = "holidaysetup_edit")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]

        public IActionResult EditHolidaySetup([FromBody] HolidaySetup holidaysetups)
        {
            HolidaySetupHelper.EditHolidaySetup(this.UserLogin, this.holidaySetupAdaptor, holidaysetups);
            return this.Ok(true);
        }
    }
}