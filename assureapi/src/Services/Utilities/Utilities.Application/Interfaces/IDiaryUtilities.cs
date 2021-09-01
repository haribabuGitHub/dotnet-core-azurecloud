// <copyright file="IDiaryUtilities.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Interfaces
{
    using Utilities.Application.Models;
    public interface IDiaryUtilities
    {
        /// <summary>Saves the Transfer Diary.</summary>
        /// <param name="transferDiaryUtilities">The Transfer Diary Utilities.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        TransferDiaryUtilities SaveTransferDiary(TransferDiaryUtilities transferDiaryUtilities);

        /// <summary>Saves the Purge Diary.</summary>
        /// <param name="purgeDiaryUtilities">The Purge Diary Utilities.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        PurgeDiaryUtilities SavePurgeDiary(PurgeDiaryUtilities purgeDiaryUtilities);
    }
}