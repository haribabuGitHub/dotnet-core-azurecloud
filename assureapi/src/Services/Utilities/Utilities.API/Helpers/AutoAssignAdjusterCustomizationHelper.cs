// <copyright file="AutoAssignAdjusterCustomizationHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.AutoAssignAdjusterCustomization;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// AutoAssignAdjusterCustomizationHelper.
    /// </summary>
    public static class AutoAssignAdjusterCustomizationHelper
    {
        /// <summary>
        /// Get the AutoAssignAdjusterCustomization List.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="autoAssignAdjusterCustomizationAdaptor">The autoAssignAdjusterCustomizationAdaptor.</param>
        /// <returns>The AutoAssignAdjusterCustomization List.</returns>
        internal static AutoAssignAdjusterCustomizationMapping GetCustomizationList(UserLogin objUserLogin, IConfiguration configKeys, string connectionStringKeys, IAutoAssignAdjusterCustomization autoAssignAdjusterCustomizationAdaptor)
        {
            AutoAssignAdjusterCustomizationMapping objAutoAssignAdjusterCustomizationMapping = new AutoAssignAdjusterCustomizationMapping();

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = InputDocForAutoAssignAdjCustom();
            autoAssignAdjusterCustomizationAdaptor.GetCustomization(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlDocument xmlServiceDoc = new XmlDocument();
                xmlServiceDoc.LoadXml(xmlDocumentOut.OuterXml);
                List<AutoAssignAdjusterCustomization> adjustercustomizationlist = new List<AutoAssignAdjusterCustomization>();

                foreach (XmlNode objListHead in xmlServiceDoc.SelectNodes("//AAACustomization"))
                {
                    XmlNode lOB = objListHead.SelectSingleNode("./LOB");
                    XmlNode departments = objListHead.SelectSingleNode("./Departments");
                    XmlNode claimType = objListHead.SelectSingleNode("./ClaimType");
                    XmlNode jurisdiction = objListHead.SelectSingleNode("./Jurisdiction");
                    XmlNode forceWorkItems = objListHead.SelectSingleNode("./ForceWorkItems");
                    XmlNode workItems = objListHead.SelectSingleNode("./WorkItems");
                    XmlNode skipWorkItems = objListHead.SelectSingleNode("./SkipWorkItems");
                    XmlNode currentlyAvailable = objListHead.SelectSingleNode("./CurrentlyAvailable");
                    XmlNode separateSameCriteria = objListHead.SelectSingleNode("./SeparateSameCriteria");

                    AutoAssignAdjusterCustomization listItem = new AutoAssignAdjusterCustomization()
                    {
                        LOB = GetCustomizationSetting(lOB.InnerText),
                        Departments = GetCustomizationSetting(departments.InnerText),
                        ClaimType = GetCustomizationSetting(claimType.InnerText),
                        Jurisdiction = GetCustomizationSetting(jurisdiction.InnerText),
                        ForceWorkItems = GetCustomizationSetting(forceWorkItems.InnerText),
                        WorkItems = GetCustomizationSetting(workItems.InnerText),
                        SkipWorkItems = GetCustomizationSetting(skipWorkItems.InnerText),
                        CurrentlyAvailable = GetCustomizationSetting(currentlyAvailable.InnerText),
                        SeparateSameCriteria = GetCustomizationSetting(separateSameCriteria.InnerText),
                    };
                    adjustercustomizationlist.Add(listItem);
                }

                objAutoAssignAdjusterCustomizationMapping.Embedded = new AutoAssignAdjusterCustomizationList() { AutoAssignAdjusterCustomization = adjustercustomizationlist };
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return objAutoAssignAdjusterCustomizationMapping;
        }

        /// <summary>
        /// Save the Auto Assign Adjuster Customization.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="autoAssignAdjusterCustomizationAdaptor">The maintenanceModeAdaptor.</param>
        /// <param name="autoAssignAdjusterCustomizationSave">The maintenanceModeSave.</param>
        /// <returns>Saves the Auto Assign Adjuster Customization.</returns>
        internal static bool SaveCustomization(UserLogin objUserLogin, IConfiguration configKeys, string connectionStringKeys, IAutoAssignAdjusterCustomization autoAssignAdjusterCustomizationAdaptor, AutoAssignAdjusterCustomization autoAssignAdjusterCustomizationSave)
        {
            XmlDocument p_objXmlOut = new XmlDocument();
            bool output;
            XmlDocument xmlTemplate = InputDocForAutoAssignAdjCustomSave(autoAssignAdjusterCustomizationSave);

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);

            output = autoAssignAdjusterCustomizationAdaptor.SaveCustomization(xmlTemplate, ref p_objXmlOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return output;
        }

        /// <summary>
        /// InputDocForautoAssignAdjusterCustomizationSave.
        /// </summary>
        /// <param name="autoAssignAdjusterCustomizationSave">autoAssignAdjusterCustomization.</param>
        /// <returns>Input Doc For auto Assign Adjuster Customization Save.</returns>
        internal static XmlDocument InputDocForAutoAssignAdjCustomSave(AutoAssignAdjusterCustomization autoAssignAdjusterCustomizationSave)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder();
            sXml = sXml.Append("<AAACustomization>");
            sXml = sXml.Append("<LOB>");
            sXml = sXml.Append(SaveCustomizationSetting(autoAssignAdjusterCustomizationSave.LOB));
            sXml = sXml.Append("</LOB>");
            sXml = sXml.Append("<Departments>");
            sXml = sXml.Append(SaveCustomizationSetting(autoAssignAdjusterCustomizationSave.Departments));
            sXml = sXml.Append("</Departments>");
            sXml = sXml.Append("<ClaimType>");
            sXml = sXml.Append(SaveCustomizationSetting(autoAssignAdjusterCustomizationSave.ClaimType));
            sXml = sXml.Append("</ClaimType>");
            sXml = sXml.Append("<Jurisdiction>");
            sXml = sXml.Append(SaveCustomizationSetting(autoAssignAdjusterCustomizationSave.Jurisdiction));
            sXml = sXml.Append("</Jurisdiction>");
            sXml = sXml.Append("<ForceWorkItems>");
            sXml = sXml.Append(SaveCustomizationSetting(autoAssignAdjusterCustomizationSave.ForceWorkItems));
            sXml = sXml.Append("</ForceWorkItems>");
            sXml = sXml.Append("<WorkItems>");
            sXml = sXml.Append(SaveCustomizationSetting(autoAssignAdjusterCustomizationSave.WorkItems));
            sXml = sXml.Append("</WorkItems>");
            sXml = sXml.Append("<SkipWorkItems>");
            sXml = sXml.Append(SaveCustomizationSetting(autoAssignAdjusterCustomizationSave.SkipWorkItems));
            sXml = sXml.Append("</SkipWorkItems>");
            sXml = sXml.Append("<CurrentlyAvailable>");
            sXml = sXml.Append(SaveCustomizationSetting(autoAssignAdjusterCustomizationSave.CurrentlyAvailable));
            sXml = sXml.Append("</CurrentlyAvailable>");
            sXml = sXml.Append("<SeparateSameCriteria>");
            sXml = sXml.Append(SaveCustomizationSetting(autoAssignAdjusterCustomizationSave.SeparateSameCriteria));
            sXml = sXml.Append("</SeparateSameCriteria>");
            sXml = sXml.Append("</AAACustomization>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// InputDocForAutoAssignAdjCustom.
        /// </summary>
        /// <returns>Input Doc For Auto Assign Adj Custom.</returns>
        internal static XmlDocument InputDocForAutoAssignAdjCustom()
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder();
            sXml = sXml.Append("<AAACustomization>");
            sXml = sXml.Append("<LOB>LOB</LOB>");
            sXml = sXml.Append("<Departments>Departments</Departments>");
            sXml = sXml.Append("<ClaimType>Claim Type</ClaimType>");
            sXml = sXml.Append("<Jurisdiction>Jurisdiction</Jurisdiction>");
            sXml = sXml.Append("<ForceWorkItems>Force Work Items</ForceWorkItems>");
            sXml = sXml.Append("<WorkItems>Work Items</WorkItems>");
            sXml = sXml.Append("<SkipWorkItems>Skip Work Items</SkipWorkItems>");
            sXml = sXml.Append("<CurrentlyAvailable>Currently Available</CurrentlyAvailable>");
            sXml = sXml.Append("<SeparateSameCriteria>Separate Same Criteria</SeparateSameCriteria>");
            sXml = sXml.Append("</AAACustomization>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        private static bool GetCustomizationSetting(string property)
        {
            if (property == "-1")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private static string SaveCustomizationSetting(bool property)
        {
            if (property)
            {
                return "-1";
            }
            else
            {
                return "0";
            }
        }
    }
}
