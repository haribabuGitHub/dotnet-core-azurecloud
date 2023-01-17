// <copyright file="ClaimLetterSetupHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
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
            sXml.Append(string.Join(' ', claimLetterSetupSave.IncAdjustersList.Select(c => c.Value)));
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
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="claimLetterSetup">The claimLetterSetup.</param>
        /// <returns>The Claim Letter Setup List.</returns>
        internal static ClaimLetterSetup GetClaimLetterSetup(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IClaimLetterSetup claimLetterSetup)
        {
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            ClaimLetterSetup claimLetterMapping = new ClaimLetterSetup();
            claimLetterSetup.Get(ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                Adjuster adjusters = xmlDocumentOut.OuterXml.DeserializeXML<Adjuster>();
                if (adjusters.Control != null && adjusters.Control.Count > 0)
                {
                    foreach (var item in adjusters.Control)
                    {
                        switch (item.Name)
                        {
                            case "IncAdjusters":
                                claimLetterMapping.IncAdjustersList = adjusters.Control.FirstOrDefault(p => p.Name.Equals("IncAdjusters")).Option.Select(p => new Option() { Text = p.Text, Value = p.Value }).ToList();
                                break;

                            case "XClaimTypes":
                                claimLetterMapping.ExcludedClaimTypesList = adjusters.Control.FirstOrDefault(p => p.Name.Equals("XClaimTypes")).Option.Select(p => new Codes() { Desc = p.Text, Id = Conversion.ConvertStrToInteger(p.Value) }).ToList();
                                break;

                            case "ClaimStatus":
                                claimLetterMapping.ClaimStatusList = adjusters.Control.FirstOrDefault(p => p.Name.Equals("ClaimStatus")).Option.Select(p => new Codes() { Desc = p.Text, Id = Conversion.ConvertStrToInteger(p.Value) }).ToList();
                                break;

                            case "ACKTemplates":
                                claimLetterMapping.AckClaimLetter = adjusters.Control.FirstOrDefault(p => p.Name.Equals("ACKTemplates")).Option.Select(p => new ComboItems() { Label = p.Text, Value = p.Value }).ToList();
                                claimLetterMapping.AckClaimLetter.RemoveAll(item => item.Value == string.Empty);
                                claimLetterMapping.AckClaimLetterValue = adjusters.Control.FirstOrDefault(p => p.Name.Equals("ACKTemplates")).Value;
                                break;

                            case "CLTemplates":
                                claimLetterMapping.ClosedClaimLetter = adjusters.Control.FirstOrDefault(p => p.Name.Equals("CLTemplates")).Option.Select(p => new ComboItems() { Label = p.Text, Value = p.Value }).ToList();
                                claimLetterMapping.ClosedClaimLetter.RemoveAll(item => item.Value == string.Empty);
                                claimLetterMapping.ClosedClaimLetterValue = adjusters.Control.FirstOrDefault(p => p.Name.Equals("CLTemplates")).Value;
                                break;
                        }
                    }
                }
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return claimLetterMapping;
        }

        /// <summary>
        /// Save the Auto Assign Adjuster Customization.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="claimLetterSetupAdaptor">The claimLetterSetupAdaptor.</param>
        /// <param name="claimLetterSetupSave">The claimLetterSetupSave.</param>
        /// <returns>Saves the Auto Assign Adjuster Customization.</returns>
        internal static bool SaveClaimLetterSetup(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IClaimLetterSetup claimLetterSetupAdaptor, ClaimLetterSetup claimLetterSetupSave)
        {
            XmlDocument p_objXmlOut = new XmlDocument();
            bool output;
            XmlDocument xmlTemplate = GetMessageTemplateForSave(claimLetterSetupSave);
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            output = claimLetterSetupAdaptor.Save(xmlTemplate, ref p_objXmlOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return output;
        }
    }
}