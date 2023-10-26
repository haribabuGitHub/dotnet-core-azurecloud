// <copyright file="BrsSettingsHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System.Linq;
    using System.Xml;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Utilities.Application;
    using Utilities.Application.Models;
    using Utilities.Application.Models.BRSSettings;

    /// <summary>
    /// BrsSettingsHelper.
    /// </summary>
    public class BrsSettingsHelper : IBrsSettingsHelper
    {
        /// <inheritdoc/>
        BrsSettingsModel IBrsSettingsHelper.SaveAvailableBillPaymentFields(BrsSettingsModel brsSettings, int clientId)
        {
            if (brsSettings.AvailableBillPaymentFields.Select(x => x.Value).Intersect(brsSettings.AddedBillPaymentFields.Select(x => x.Value)).Any())
            {
                throw new RMAppException(Globalization.GetString("ResultList.FormatDisplayField.FieldError", clientId));
            }

            brsSettings.KeepOnNext = string.Join("|", brsSettings.AddedBillPaymentFields.Select(x => x.Value.ToString().TrimEnd(',')).ToArray());
            return brsSettings;
        }

        /// <inheritdoc/>
        void IBrsSettingsHelper.LoadBillPayments(string sreturnValue, BrsSettingsModel brsSettings)
        {
            XmlDocument xml = new ();
            sreturnValue = sreturnValue.Replace("True", "true");
            sreturnValue = sreturnValue.Replace("False", "false");
            xml.LoadXml(sreturnValue);
            AdaptorResponse adaptorResponse = xml.OuterXml.DeserializeXML<AdaptorResponse>();
            brsSettings.AvailableBillPaymentFields = adaptorResponse.Document.Settings.CandidateFields.Options.ToList();
            brsSettings.AddedBillPaymentFields = adaptorResponse.Document.Settings.KeepOnNextFields.Options.ToList();
            brsSettings.AvailableBillPaymentFields.RemoveAll(x => brsSettings.AddedBillPaymentFields.Exists(y => y.Value == x.Value));
            brsSettings.KeepOnNext = string.Join("|", brsSettings.AddedBillPaymentFields.Select(x => x.Value.ToString().TrimEnd(',')).ToArray());
        }
    }
}