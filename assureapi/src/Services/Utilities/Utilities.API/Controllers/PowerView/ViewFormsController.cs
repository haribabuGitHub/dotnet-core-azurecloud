// <copyright file="ViewFormsController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers
{
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.Application.Models.PowerView;
    using Utilities.Infrastructure.PowerView;

    /// <summary>
    /// ViewFormsController.
    /// </summary>
    [Route("viewForms")]
    [ApiController]
    public class ViewFormsController : NonFdmBaseController
    {
        /// <summary>The automatic view forms.</summary>
        private readonly IViewForms viewforms;

        /// <summary>
        /// Initializes a new instance of the <see cref="ViewFormsController"/> class.
        /// The PowerView Controller.
        /// </summary>
        /// <param name="viewforms">viewForms.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        public ViewFormsController(IViewForms viewforms, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.viewforms = viewforms;
        }

        /// <summary>
        /// Gets the information of particular selected form.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="formName">Name of the form.</param>
        /// <param name="hosting">The hosting.</param>
        /// <returns>Form to edit.</returns>
        [Route("{viewId}/form/{formName}", Name = "viewforms_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "PowerView")]

        public IActionResult GetFormEdit(string viewId, string formName, IWebHostEnvironment hosting)
        {
            PowerViewFormEdit viewFrmEdit = this.viewforms.GetFormEdit(this.UserLogin, viewId, formName, hosting);
            viewFrmEdit.Options = this.CreateAccessLinks("powerview");
            return this.Ok(viewFrmEdit);
        }

        /// <summary>
        /// Saves the information of particular selected form.
        /// </summary>
        /// <param name="viewEditSave">The view edit save.</param>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="formName">Name of the form.</param>
        /// <returns>True, if form saved successfully.</returns>
        [Route("{viewId}/form/{formName}", Name = "powerview_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "PowerView")]

        public IActionResult SaveFormEdit(PVFormEditSave viewEditSave, string viewId, string formName)
        {
            bool isSaved = this.viewforms.SavePowerViewForm(this.UserLogin, viewId, formName, viewEditSave);
            return this.Ok(isSaved);
        }
    }
}