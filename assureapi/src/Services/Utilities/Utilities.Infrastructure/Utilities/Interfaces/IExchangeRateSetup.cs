// <copyright file="IExchangeRateSetup.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Infrastructure.Interfaces
{
    using Claims.Cache;
    using Claims.Security;
    using System.Collections.Generic;
    using Utilities.Application.Models;

    /// <summary>
    /// The interface for exchangeratesetup.
    /// </summary>
    public interface IExchangeRateSetup
    {
        /// <summary>
        /// Create Exchange Rate.
        /// </summary>
        /// <param name="multicurrency">The multicurrency object.</param>
        /// <param name="userlogin">The userlogin object.</param>
        /// <returns>CreateExchangeRate.</returns>
        public ExchangeRateSetup CreateExchangeRate(ExchangeRateSetup multicurrency, UserLogin userlogin);

        /// <summary>
        /// Update Exchange Rate.
        /// </summary>
        /// <param name="rowId">The row id.</param>
        /// <param name="multicurrency">The multicurrency object.</param>
        /// <param name="userlogin">The userlogin object.</param>
        /// <returns>UpdateExchangeRate.</returns>
        public ExchangeRateSetup UpdateExchangeRate(int rowId, ExchangeRateSetup multicurrency, UserLogin userlogin);

        /// <summary>
        /// Delete Exchange Rate.
        /// </summary>
        /// <param name="rowId">The row id.</param>
        /// <param name="userlogin">The userlogin object.</param>
        public void DeleteExchangeRate(int rowId, UserLogin userlogin);

        /// <summary>
        /// Get MultiCurrency.
        /// </summary>
        /// <param name="userLogin">The userlogin object.</param>
        /// <param name="objCache">The cache object.</param>
        /// <returns>Get MultiCurrency.</returns>
        public List<ExchangeRateSetup> GetMultiCurrency(UserLogin userLogin, LocalCache objCache);
    }
}