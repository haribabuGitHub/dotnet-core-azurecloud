// <copyright file="ActivityLogHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Models;
    using Ganss.XSS;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Activity Log helper.
    /// </summary>
    public class ActivityLogHelper
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActivityLogHelper"/> class.
        /// </summary>
        protected ActivityLogHelper()
        {
        }

        /// <summary>
        /// Get Search Message Template.
        /// </summary>
        /// <param name="rowId">Financial Key Id.</param>
        /// <param name="policySystemId">Policy system id.</param>
        /// <returns>XElement.</returns>
        internal static XElement GetSearchMessageTemplate()
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder();
            sXml.Append("<Message>");
            sXml.Append("<Authorization>27551b50-b2f4-4381-a669-d514e21ce3cf</Authorization>");
            sXml.Append("<Call><Function>ActivityLogAdaptor.Search</Function></Call>");
            sXml.Append("<Document>");
            sXml.Append("<SearchParam>");
            sXml.Append("<PatientLastName></PatientLastName>");
            sXml.Append("<PatientFirstName></PatientFirstName>");
            sXml.Append("<Operation></Operation>");
            sXml.Append("<AccessType></AccessType>");
            sXml.Append("<FromDate></FromDate>");
            sXml.Append("<ToDate></ToDate>");
            sXml.Append("<UserLogin></UserLogin>");
            sXml.Append("<FirstTime></FirstTime>");
            sXml.Append("<PageNumber>0</PageNumber>");
            sXml.Append("</SearchParam>");
            sXml.Append("</Document>");
            sXml.Append("</Message>");

            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return XElement.Load(new XmlNodeReader(xmlNodeDoc));
        }
    }
}
