// <copyright file="IBusinessAdaptor.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
using Utilities.Application.Models;

namespace Utilities.Application
{
    /// <summary>
    /// All SaveAvailableBillPaymentFields , LoadBillPayments  implement this interface.
    /// </summary>
    public interface IBrsSettingsHelper
    {
        BrsSettingsModel SaveAvailableBillPaymentFields(BrsSettingsModel brsSettings,int clientId);
        void LoadBillPayments(string sreturnValue, BrsSettingsModel brsSettings);
    }
}