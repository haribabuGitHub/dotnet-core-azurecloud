// <copyright file="FroiPreparerInfoHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// FROIPreparerInfo Helper Class.
    /// </summary>
    public class FroiPreparerInfoHelper
    {
        /// <summary>
        /// Get FROI PreparerInfo.
        /// </summary>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <param name="froiPreparerDataAdaptor">froiPreparerDataAdaptor.</param>
        /// <returns>object of PreparerDetails.</returns>
        internal FroiPreparerDetails GetFROIPreparerInfo(UserLogin objUserLogin, IFroiPreparerInfoAdaptor froiPreparerDataAdaptor)
        {
            FroiPreparerDetails preparerDetails = new FroiPreparerDetails();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlTemplate = this.InputDocForFROIPreparerInfo(preparerDetails);
            XmlDocument xmlDocumentOut = froiPreparerDataAdaptor.Get(xmlTemplate, ref businessAdaptorErrors, objUserLogin);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                preparerDetails = xmlDocumentOut.OuterXml.DeserializeXML<FroiPreparerDetails>();
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].ErrorDescription);
            }

            return preparerDetails;
        }

        /// <summary>
        /// Save Froi PreparerInfo.
        /// </summary>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <param name="froiPreparerDataAdaptor">froiPreparerDataAdaptor.</param>
        /// <param name="preparerDetailsObj">preparerDetailsObj.</param>
        /// <returns>PreparerDetails.</returns>
        internal bool SaveFROIPreparerInfo(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IFroiPreparerInfoAdaptor froiPreparerDataAdaptor, FroiPreparerDetails preparerDetailsObj)
        {
            bool success;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlTemplate = this.InputDocForFROIPreparerInfo(preparerDetailsObj);
            success = froiPreparerDataAdaptor.Save(xmlTemplate, ref businessAdaptorErrors, objUserLogin, configKeys, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].ErrorDescription);
            }

            return success;
        }

        /// <summary>
        /// Input Doc For SupplementalField.
        /// </summary>
        /// <returns>XmlDocument.</returns>
        private XmlDocument InputDocForFROIPreparerInfo(FroiPreparerDetails preparerDetails)
        {
            StringBuilder sXml = new StringBuilder("<FROIPreparer>");
            sXml = sXml.Append("<preparerName>" + preparerDetails.Name + "</preparerName><preparerTitle>" + preparerDetails.Title + "</preparerTitle><preparerPhone>" + preparerDetails.Phone + "</preparerPhone><rememberInfo>" + preparerDetails.Remember + "</rememberInfo></FROIPreparer>");
            XElement templateObject = XElement.Parse(sXml.ToString());
            var xmlDocument = new XmlDocument();
            using (var xmlReader = templateObject.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
        }
    }
}
