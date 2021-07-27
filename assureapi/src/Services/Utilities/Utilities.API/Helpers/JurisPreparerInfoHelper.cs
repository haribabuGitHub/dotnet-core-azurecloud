// <copyright file="JurisPreparerInfoHelper.cs" company="DXC">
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
    /// Juris Preparer Info Helper.
    /// </summary>
    public class JurisPreparerInfoHelper
    {
        /// <summary>
        /// Get JurisPreparerInfo.
        /// </summary>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <param name="jurisPreparerDataAdaptor">jurisPreparerDataAdaptor.</param>
        /// <returns>PreparerDetails.</returns>
        internal JurisPreparerDetails GetJurisPreparerInfo(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IJurisPreparerInfoAdaptor jurisPreparerDataAdaptor)
        {
            JurisPreparerDetails preparerDetails = new JurisPreparerDetails();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlTemplate = this.InputDocForJurisPreparerInfo(preparerDetails);
            XmlDocument xmlDocumentOut = jurisPreparerDataAdaptor.Get(xmlTemplate, ref businessAdaptorErrors, objUserLogin, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                preparerDetails = xmlDocumentOut.OuterXml.DeserializeXML<JurisPreparerDetails>();
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].ErrorDescription);
            }

            return preparerDetails;
        }

        /// <summary>
        /// Save JurisPreparerInfo.
        /// </summary>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <param name="jurisPreparerDataAdaptor">jurisPreparerDataAdaptor.</param>
        /// <param name="preparerDetailsObj">preparerDetailsObj.</param>
        /// <returns>PreparerDetails.</returns>
        internal JurisPreparerDetails SaveJurisPreparerInfo(UserLogin objUserLogin, IJurisPreparerInfoAdaptor jurisPreparerDataAdaptor, JurisPreparerDetails preparerDetailsObj)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = this.InputDocForJurisPreparerInfo(preparerDetailsObj);
            jurisPreparerDataAdaptor.Save(xmlTemplate, ref businessAdaptorErrors, objUserLogin);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                xmlDocumentOut.OuterXml.DeserializeXML<JurisPreparerDetails>();
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].ErrorDescription);
            }

            return preparerDetailsObj;
        }

        /// <summary>
        /// InputDoc For JurisPreparerInfo.
        /// </summary>
        /// <returns>XmlDocument.</returns>
        private XmlDocument InputDocForJurisPreparerInfo(JurisPreparerDetails preparerDetails)
        {
            StringBuilder sXml = new StringBuilder("<JurisPreparer>");
            sXml = sXml.Append("<preparerName>" + preparerDetails.Name + "</preparerName><preparerTitle>" + preparerDetails.Title + "</preparerTitle><preparerPhone>" + preparerDetails.Phone + "</preparerPhone><rememberInfo>" + preparerDetails.Remember + "</rememberInfo></JurisPreparer>");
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
