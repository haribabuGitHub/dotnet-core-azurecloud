// <copyright file="ClaimLetterSetupHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.ClaimLetterSetup;
    using Utilities.Application.Models.Common;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// ClaimLetterSetupHelper.
    /// </summary>
    public static class ClaimLetterSetupHelper
    {
        /// <summary>
        /// Get message template for save.
        /// </summary>
        /// <param name="claimLetterSetupSave">ClaimLetterSetup.</param>
        /// <returns>Message Template for save.</returns>
        public static XmlDocument GetMessageTemplateForSave(ClaimLetterSetup claimLetterSetupSave)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder();
            sXml.Append("<Adjuster>");
            sXml.Append("<control name='IncAdjusters'>");
            sXml.Append(string.Join(' ', claimLetterSetupSave.IncAdjustersList.Select(c => c.Id)));
            sXml.Append("</control>");
            sXml.Append("<control type='codelist' name='XClaimTypes' codeid='" + string.Join(' ', claimLetterSetupSave.ExcludedClaimTypesList.Select(c => c.Id)) + @"'/>");
            sXml.AppendFormat("<control type='codelist' name='ClaimStatus' codeid='" + string.Join(' ', claimLetterSetupSave.ClaimStatusList.Select(c => c.Id)) + @"' />");
            sXml.AppendFormat("<control type='combobox' name='ACKTemplates' value='" + claimLetterSetupSave.AckClaimLetterValue + @"' />");
            sXml.AppendFormat("<control type='combobox' name='CLTemplates' value='" + claimLetterSetupSave.ClosedClaimLetterValue + @"' />");
            sXml.Append("</Adjuster>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Get the Claim Letter Setup List.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="claimLetterSetup">The claimLetterSetup.</param>
        /// <returns>The Claim Letter Setup List.</returns>
        internal static ClaimLetterSetup GetClaimLetterSetup(UserLogin objUserLogin, IClaimLetterSetup claimLetterSetup)
        {
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            ClaimLetterSetup claimLetterMapping = new ClaimLetterSetup();
            claimLetterSetup.Get(ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlDocument xmlServiceDoc = new XmlDocument();
                xmlServiceDoc.LoadXml(xmlDocumentOut.OuterXml);
                XmlNode incAdjusters = xmlServiceDoc.SelectSingleNode("//control[@name='IncAdjusters']");
                XmlNode xClaimTypes = xmlServiceDoc.SelectSingleNode("//control[@name='XClaimTypes']");
                XmlNode claimStatus = xmlServiceDoc.SelectSingleNode("//control[@name='ClaimStatus']");
                XmlNode aCKTemplates = xmlServiceDoc.SelectSingleNode("//control[@name='ACKTemplates']");
                XmlNode cLTemplates = xmlServiceDoc.SelectSingleNode("//control[@name='CLTemplates']");
                XmlNode ackLetterValue = xmlServiceDoc.SelectSingleNode("//control[@name='ACKTemplates']/@value");
                XmlNode closeLetterValue = xmlServiceDoc.SelectSingleNode("//control[@name='CLTemplates']/@value");

                claimLetterMapping.IncAdjustersList = PopulateIncAdjustersList(incAdjusters);
                claimLetterMapping.ExcludedClaimTypesList = PopulateExcludedClaimTypesList(xClaimTypes);
                claimLetterMapping.ClaimStatusList = PopulateClaimStatusList(claimStatus);
                claimLetterMapping.AckClaimLetter = PopulateAckClaimLetterList(aCKTemplates);
                claimLetterMapping.ClosedClaimLetter = PopulateCloseClaimLetterList(cLTemplates);
                claimLetterMapping.AckClaimLetterValue = ackLetterValue.InnerText;
                claimLetterMapping.ClosedClaimLetterValue = closeLetterValue.InnerText;
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return claimLetterMapping;
        }

        /// <summary>
        /// Populate the drop down list.
        /// </summary>
        /// <param name="objList">The XML List.</param>
        /// <returns>Populated Drop Down List.</returns>
        internal static List<SearchControlItem> PopulateIncAdjustersList(XmlNode objList)
        {
            SearchControlItem incAdjusterListOptions;
            List<SearchControlItem> fillList = new List<SearchControlItem>();
            foreach (XmlElement objElement in objList)
            {
                if (!string.IsNullOrEmpty(objElement.GetAttribute("value")))
                {
                    incAdjusterListOptions = new SearchControlItem()
                    {
                        Desc = objElement.InnerText,
                        Id = Conversion.ConvertStrToInteger(objElement.GetAttribute("value")),
                    };
                    fillList.Add(incAdjusterListOptions);
                }
            }

            return fillList;
        }

        /// <summary>
        /// Populate the drop down list.
        /// </summary>
        /// <param name="objList">The XML List.</param>
        /// <returns>Populated Drop Down List.</returns>
        internal static List<Codes> PopulateExcludedClaimTypesList(XmlNode objList)
        {
            Codes excludedClaimTypesOptions;
            List<Codes> fillList = new List<Codes>();
            foreach (XmlElement objElement in objList)
            {
                if (!string.IsNullOrEmpty(objElement.GetAttribute("value")))
                {
                    excludedClaimTypesOptions = new Codes()
                    {
                        Desc = objElement.InnerText,
                        Id = Conversion.ConvertStrToInteger(objElement.GetAttribute("value")),
                    };
                    fillList.Add(excludedClaimTypesOptions);
                }
            }

            return fillList;
        }

        /// <summary>
        /// Populate the drop down list.
        /// </summary>
        /// <param name="objList">The XML List.</param>
        /// <returns>Populated Drop Down List.</returns>
        internal static List<Codes> PopulateClaimStatusList(XmlNode objList)
        {
            Codes claimStatusOptions;
            List<Codes> fillList = new List<Codes>();
            foreach (XmlElement objElement in objList)
            {
                if (!string.IsNullOrEmpty(objElement.GetAttribute("value")))
                {
                    claimStatusOptions = new Codes()
                    {
                        Desc = objElement.InnerText,
                        Id = Conversion.ConvertStrToInteger(objElement.GetAttribute("value")),
                    };
                    fillList.Add(claimStatusOptions);
                }
            }

            return fillList;
        }

        /// <summary>
        /// Populate the drop down list.
        /// </summary>
        /// <param name="objList">The XML List.</param>
        /// <returns>Populated Drop Down List.</returns>
        internal static List<ComboItems> PopulateAckClaimLetterList(XmlNode objList)
        {
            ComboItems ackClaimLetterOptions;
            List<ComboItems> fillList = new List<ComboItems>();
            foreach (XmlElement objElement in objList)
            {
                if (!string.IsNullOrEmpty(objElement.GetAttribute("value")))
                {
                    ackClaimLetterOptions = new ComboItems()
                    {
                        Value = objElement.GetAttribute("value"),
                        Label = objElement.InnerText,
                    };
                    fillList.Add(ackClaimLetterOptions);
                }
            }

            return fillList;
        }

        /// <summary>
        /// Populate the drop down list.
        /// </summary>
        /// <param name="objList">The XML List.</param>
        /// <returns>Populated Drop Down List.</returns>
        internal static List<ComboItems> PopulateCloseClaimLetterList(XmlNode objList)
        {
            ComboItems closeClaimLetterOptions;
            List<ComboItems> fillList = new List<ComboItems>();
            foreach (XmlElement objElement in objList)
            {
                if (!string.IsNullOrEmpty(objElement.GetAttribute("value")))
                {
                    closeClaimLetterOptions = new ComboItems()
                    {
                        Value = objElement.GetAttribute("value"),
                        Label = objElement.InnerText,
                    };
                    fillList.Add(closeClaimLetterOptions);
                }
            }

            return fillList;
        }

        /// <summary>
        /// Save the Auto Assign Adjuster Customization.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="claimLetterSetupAdaptor">The claimLetterSetupAdaptor.</param>
        /// <param name="claimLetterSetupSave">The claimLetterSetupSave.</param>
        /// <returns>Saves the Auto Assign Adjuster Customization.</returns>
        internal static bool SaveClaimLetterSetup(UserLogin objUserLogin, IClaimLetterSetup claimLetterSetupAdaptor, ClaimLetterSetup claimLetterSetupSave)
        {
            XmlDocument p_objXmlOut = new XmlDocument();
            bool output;
            XmlDocument xmlTemplate = GetMessageTemplateForSave(claimLetterSetupSave);
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            output = claimLetterSetupAdaptor.Save(xmlTemplate, ref p_objXmlOut, ref businessAdaptorErrors, objUserLogin);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return output;
        }
    }
}