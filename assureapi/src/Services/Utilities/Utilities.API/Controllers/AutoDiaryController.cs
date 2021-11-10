// <copyright file="AutoDiaryController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers.AutoDiary;
    using Utilities.Application.Models.AutoDiary;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// AutoDiary Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class AutoDiaryController : NonFdmBaseController
    {
        /// <summary>
        /// The autodiary adaptor.
        /// </summary>
        private readonly IAutoDiaryAdaptor autoDiaryAdaptor;

        /// <summary>
        /// The autodiary wizard adaptor.
        /// </summary>
        private readonly IAutoDiaryWizardAdaptor autoDiaryWizardAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoDiaryController"/> class.
        /// </summary>
        /// <param name="autoDiaryAdaptor">The autoDiaryAdaptor.</param>
        /// <param name="autoDiaryWizardAdaptor">The autoDiaryWizardAdaptor.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The commonService.</param>
        public AutoDiaryController(IAutoDiaryAdaptor autoDiaryAdaptor, IAutoDiaryWizardAdaptor autoDiaryWizardAdaptor, ISharedServices sharedServices, ICommonService commonService)
               : base(sharedServices, commonService)
        {
            this.autoDiaryAdaptor = autoDiaryAdaptor ?? throw new ArgumentNullException(nameof(autoDiaryAdaptor));
            this.autoDiaryWizardAdaptor = autoDiaryWizardAdaptor ?? throw new ArgumentNullException(nameof(autoDiaryWizardAdaptor));
        }

        /// <summary>
        /// GetAutoDiaries.
        /// </summary>
        /// <returns>List of AutoDiaries.</returns>
        [Route("", Name = "autodiary_view")]
        [HttpGet]

       // [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetAutoDiaries()
        {
            AutoDiaryListResponse autoDiaryListResponse = AutoDiaryHelper.GetAutoDiaryList(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.autoDiaryAdaptor);
            autoDiaryListResponse.Options = this.CreateAccessLinks("autodiary");
            return this.Ok(autoDiaryListResponse);
        }

        /// <summary>
        /// GetAutoDiaryList.
        /// </summary>
        /// <param name="autoDiaryId">autoDiaryId.</param>
        /// <returns>List of Admintables.</returns>
        [Route("{autoDiaryId}", Name = "autodiary_update1")]
        [HttpDelete]

        // [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteAutoDiary([FromRoute]int autoDiaryId)
        {
            bool success = AutoDiaryHelper.DeleteAutoDiary(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.autoDiaryAdaptor, autoDiaryId);
            return this.Ok(success);
        }

        /// <summary>
        /// GetQueryDesignerList.
        /// </summary>
        /// <param name="autoDiaryId">autoDiaryId.</param>
        /// <returns>List of Admintables.</returns>
        [Route("{autoDiaryId}/steps", Name = "autodiary_view2")]
        [HttpGet]

        // [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetAutoDiarySteps([FromRoute]string autoDiaryId)
        {
            DiaryWizard autoDiaryWizard = AutoDiaryWizardHelper.GetDiarySteps(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.autoDiaryWizardAdaptor, autoDiaryId);
            AutoDiaryWizardHelper.LoadDropDownLists(autoDiaryWizard, this.UserLogin, this.Configuration, this.AuthenticationToken);
            return this.Ok(autoDiaryWizard);
        }

        /// <summary>
        /// SaveAutoDiary.
        /// </summary>
        /// <param name="autoDiaryInput">autoDiaryInput.</param>
        /// <returns>Save the AutoDiary.</returns>
        [Route("", Name = "autodiary_update")]
        [HttpPost]

        // [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveAutoDiary([FromBody]AutoDiaryInput autoDiaryInput)
        {
            autoDiaryInput.DiaryId = 0;
            AutoDiaryInput autoDiaryInputResponse = AutoDiaryWizardHelper.AutoDiarySave(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.autoDiaryWizardAdaptor, autoDiaryInput);
            return this.Ok(autoDiaryInputResponse);
        }

        /// <summary>
        /// Updates the exchange rate.
        /// </summary>
        /// <param name="autoDiaryId">autoDiary Id.</param>
        /// <param name="autoDiaryInput">The  autoDiaryInput object.</param>
        /// <returns>Update auto diary.</returns>
        [Route("{autoDiaryId:int}", Name = "_edit")]
        [HttpPut]

        // [ModuleAuthorize(permissionType: "update")]
        public IActionResult UpdateAutoDiary([FromRoute] int autoDiaryId, [FromBody] AutoDiaryInput autoDiaryInput)
        {
            autoDiaryInput.DiaryId = autoDiaryId;
            AutoDiaryInput autoDiaryInputResponse = AutoDiaryWizardHelper.AutoDiarySave(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.autoDiaryWizardAdaptor, autoDiaryInput);
            return this.Ok(autoDiaryInputResponse);
        }
    }
}