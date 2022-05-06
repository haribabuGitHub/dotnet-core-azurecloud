// <copyright file="RebuildGlossaryValuesHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// Rebuild Glossary Values Helper.
    /// </summary>
    public static class RebuildGlossaryValuesHelper
    {
        /// <summary>
        /// Post the Rebuild Glossary Table Values.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="rebuildglossary">The Rebuild Glossary Values.</param>
        /// <returns>The Rebuild Glossary Table Values.</returns>
        internal static RebuildGlossaryValues RebuildGlossaryTable(UserLogin objUserLogin, IRebuildGlossaryValues rebuildglossary)
        {
            RebuildGlossaryValues glossaryvalue;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            glossaryvalue = rebuildglossary.RebuildGrossValues(ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return glossaryvalue;
        }
    }
}