// <copyright file="RebuildOrghLookupValuesHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using Claims.Security;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// Rebuild OrghLookup Values Helper.
    /// </summary>
    public static class RebuildOrghLookupValuesHelper
    {
        /// <summary>
        /// Post the Rebuild Orgh. Lookup Object.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="rebuildOrghLookupObject">The RebuildOrghLookupObject.</param>
        /// <returns>The Rebuild OrghLookup Values.</returns>
        internal static RebuildOrghLookupValues RebuildOrghLookupValues(UserLogin objUserLogin, IRebuildOrghLookupValues rebuildOrghLookupObject)
        {
            RebuildOrghLookupValues rebuildOrghLookup = new RebuildOrghLookupValues();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            rebuildOrghLookup.RebuildOrghValuesFlag = rebuildOrghLookupObject.RebuildOrgHierarchy(ref businessAdaptorErrors, objUserLogin);
            return rebuildOrghLookup;
        }
    }
}