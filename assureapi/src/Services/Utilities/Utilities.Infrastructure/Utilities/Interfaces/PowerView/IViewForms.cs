namespace Utilities.Infrastructure.PowerView
{
    using Claims.Security;
    using Microsoft.AspNetCore.Hosting;
    using Utilities.Application.Models.PowerView;

    public interface IViewForms
    {
        /// <summary>
        /// Gets the form edit.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="formName">Name of the form.</param>
        /// <param name="hosting">The hosting environment.</param>
        /// <returns>Object to edit form.</returns>
        /// <exception cref="RMAppException">Error while getting the form.</exception>
        public PowerViewFormEdit GetFormEdit(UserLogin userLogin, string viewId, string formName, IWebHostEnvironment hosting);
        /// <summary>
        /// Saves the view form.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="frmName">Name of the FRM.</param>
        /// <param name="frmSave">The FRM save.</param>
        /// <returns>True, if form saved successfully.</returns>
        /// <exception cref="RMAppException">Error while saving the form.</exception>
        public bool SavePowerViewForm(UserLogin userLogin, string viewId, string frmName, PVFormEditSave frmSave);
    }
}