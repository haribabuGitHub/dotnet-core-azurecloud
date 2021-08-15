namespace Utilities.Application.Interfaces
{
    using Claims.Security;
    using System.Collections.Generic;
    using Utilities.Application.Models;

    /// <summary>
    /// The interface for FLMaxRateSetup
    /// </summary>
    public interface IFLMaxRate
    {
        /// <summary>Gets the maximum rate.</summary>
        /// <param name="userLogin">The user login.</param>
        /// <returns>MaxRate List.</returns>
        List<FLMaxRate> GetMaxRates(UserLogin userLogin);

        /// <summary>Gets the maximum rate.</summary>
        /// <param name="MaxRateId">The maximum rate identifier.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns>
        ///   The maximum rate object.
        /// </returns>
        FLMaxRate GetMaxRate(int MaxRateId, UserLogin userLogin);

        /// <summary>Deletes the maximum rate.</summary>
        /// <param name="MaxRateId">The maximum rate identifier.</param>
        /// <param name="userLogin">The user login.</param>
        void DeleteMaxRate(int MaxRateId, UserLogin userLogin);

        /// <summary>Creates the maximum rate.</summary>
        /// <param name="fLMaxRate">The  maximum rate object.</param>
        /// <returns>The maximum rate object</returns>
        FLMaxRate CreateMaxRate(FLMaxRate fLMaxRate, UserLogin userLogin);

        /// <summary>Updates the maximum rate.</summary>
        /// <param name="fLMaxRate">The maximum rate object.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns>The maximum rate object.</returns>
        FLMaxRate UpdateMaxRate(int MaxRateId, FLMaxRate fLMaxRate, UserLogin userLogin);

        /// <summary>Sames the year check.</summary>
        /// <param name="fLMaxRate">The maximum rate object.</param>
        /// <param name="userLogin">The user login.</param>
        void SameYearCheck(FLMaxRate fLMaxRate, UserLogin userLogin);

    }
}