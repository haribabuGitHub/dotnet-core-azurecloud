// <copyright file="CheckStubTextController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers
{
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Application.Models.CheckStubText;
    using Utilities.Infrastructure;

    /// <summary>
    ///  CheckStubTextController.
    /// </summary>
    [Route("checkstubtexts")]
    [ApiController]
    public class CheckStubTextController : NonFdmBaseController
    {
        /// <summary>
        /// The check stub texts adaptor.
        /// </summary>
        private readonly ICheckStubTextsAdaptor checkStubTextsAdaptor;

        /// <summary>
        /// The check stub text adaptor.
        /// </summary>
        private readonly ICheckStubTextAdaptor checkStubTextAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="CheckStubTextController"/> class.
        /// </summary>
        /// <param name="checkStubTextsAdaptor">The check stub texts adaptor.</param>
        /// <param name="checkStubTextAdaptor">The check stub text adaptor.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public CheckStubTextController(
          ICheckStubTextsAdaptor checkStubTextsAdaptor, ICheckStubTextAdaptor checkStubTextAdaptor, ISharedServices sharedServices, ICommonService commonService)
           : base(sharedServices, commonService)
        {
            this.checkStubTextsAdaptor = checkStubTextsAdaptor;
            this.checkStubTextAdaptor = checkStubTextAdaptor;
        }

        /// <summary>Gets the check stub texts.</summary>
        /// <returns>
        ///  CheckStubList.
        /// </returns>
        [Route("", Name = "checkstubtext_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]

        public IActionResult GetCheckStubTexts()
        {
            string format = "all";
            CheckStubTextMapping objcheckStubTextMapping = CheckStubTextHelper.GetCheckStubTexts(this.checkStubTextsAdaptor, this.UserLogin, this.Configuration, this.ConnectionStrings);
            int listCount = (objcheckStubTextMapping.Embedded.CheckStubTexts != null) ? objcheckStubTextMapping.Embedded.CheckStubTexts.Count : 0;
            objcheckStubTextMapping.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, listCount, this.HttpContextAccessor, listCount, this.Configuration, format);
            return this.Ok(objcheckStubTextMapping);
        }

        /// <summary>
        /// Gets CheckStubText Permissions.
        /// </summary>
        /// <returns>Permission Links.</returns>
        [Route("permissions", Name = "checkstubtext_permissions")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetCheckStubTextPermissions()
        {
            Options options = this.CreateAccessLinks("checkstubtext");
            return this.Ok(options);
        }

        /// <summary>Creates the check stub text.</summary>
        /// <param name="checkStubText">The check stub text.</param>s
        /// <returns>
        ///   CheckStubText Created.
        /// </returns>
        [Route("", Name = "checkstubtext_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]

        public IActionResult CreateCheckStubText([FromBody] CheckStubText checkStubText)
        {
            checkStubText.RowId = 0;
            CheckStubText objCheckStubText = CheckStubTextHelper.SaveCheckStubText(this.checkStubTextAdaptor, checkStubText, this.UserLogin, this.Configuration, this.ConnectionStrings);
            return this.Ok(objCheckStubText);
        }

        /// <summary>
        /// Edits the check stub text.
        /// </summary>
        /// <param name="checkStubText">The check stub text.</param>
        /// <param name="rowId">The row identifier.</param>
        /// <returns>CheckStubText.</returns>
        [Route("{rowId:int}", Name = "checkstubtext_edit")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]

        public IActionResult EditCheckStubText([FromBody] CheckStubText checkStubText, [FromRoute] int rowId)
        {
            checkStubText.RowId = rowId;
            CheckStubText objCheckStubText = CheckStubTextHelper.SaveCheckStubText(this.checkStubTextAdaptor, checkStubText, this.UserLogin, this.Configuration, this.ConnectionStrings);
            return this.Ok(objCheckStubText);
        }

        /// <summary>Deletes the check stub text.</summary>
        /// <param name="rowId">The row identifier.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        [Route("{rowId:int}", Name = "checkstubtext_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]

        public IActionResult DeleteCheckStubText([FromRoute] int rowId)
        {
            CheckStubTextHelper.DeleteCheckStubText(this.checkStubTextAdaptor, this.UserLogin, this.Configuration, this.ConnectionStrings, rowId);
            return this.Ok(true);
        }
    }
}