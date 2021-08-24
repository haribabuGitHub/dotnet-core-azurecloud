// <copyright file="IAutoFroiAcord.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Interfaces
{
    using Utilities.Application.Models.AutoFroiAccord;
    public interface IAutoFroiAcord
    {
        /// <summary>Saves the exc adjusters inc adjusters list.</summary>
        /// <param name="autoFroiAccordSetup">The automatic froi accord setup.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        AutoFroiAcordSetup SaveExcAdjustersIncAdjustersList(AutoFroiAcordSetup autoFroiAccordSetup);

        /// <summary>Excs the adjusters inc adjusters list.</summary>
        /// <param name="autoFroiAccordSetup">The automatic froi accord setup.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        AutoFroiAcordSetup ExcAdjustersIncAdjustersList(AutoFroiAcordSetup autoFroiAccordSetup);
    }
}