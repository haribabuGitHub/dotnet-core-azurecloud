// <copyright file="AutoFroiSetupHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.AutoFroiAccord;

    /// <summary>
    /// AutoFroiSetupHelper.
    /// </summary>
    public class AutoFroiSetupHelper : IAutoFroiAcord
    {
        /// <summary>
        /// ExcAdjustersIncAdjustersList.
        /// </summary>
        /// <param name="autoFroiAccordSetup">ExcAdjusters and IncAdjusters List.</param>
        /// <returns>AutoFroiAccordSetup.</returns>
        public AutoFroiAcordSetup ExcAdjustersIncAdjustersList(AutoFroiAcordSetup autoFroiAccordSetup)
        {
            XmlDocument xml = new XmlDocument();
            if (!string.IsNullOrEmpty(autoFroiAccordSetup.ExcAdjusters))
            {
                xml.LoadXml(autoFroiAccordSetup.ExcAdjusters);
                AutoFroiList autofroiExcAdjusters = xml.OuterXml.DeserializeXML<AutoFroiList>();
                autoFroiAccordSetup.ExcAdjustersList = autofroiExcAdjusters.Option;
            }
            else
            {
                autoFroiAccordSetup.ExcAdjustersList = new List<Option>();
            }

            if (!string.IsNullOrEmpty(autoFroiAccordSetup.IncAdjusters))
            {
                xml.LoadXml(autoFroiAccordSetup.IncAdjusters);
                AutoFroiList autofroiIncAdjusters = xml.OuterXml.DeserializeXML<AutoFroiList>();
                autoFroiAccordSetup.IncAdjustersList = autofroiIncAdjusters.Option;
            }
            else
            {
                autoFroiAccordSetup.IncAdjustersList = new List<Option>();
            }

            return autoFroiAccordSetup;
        }

        /// <summary>
        /// SaveExcAdjustersIncAdjustersList.
        /// </summary>
        /// <param name="autoFroiAccordSetup">autoFroiAccordSetup.</param>
        /// <returns>Save Exc Adjusters Inc Adjusters List.</returns>
        public AutoFroiAcordSetup SaveExcAdjustersIncAdjustersList(AutoFroiAcordSetup autoFroiAccordSetup)
        {
            if (autoFroiAccordSetup.IncAdjustersList.Select(x => x.Value).Intersect(autoFroiAccordSetup.ExcAdjustersList.Select(x => x.Value)).Any())
            {
                throw new RMAppException("Adjuster cannot be included and excluded at same time.");
            }

            autoFroiAccordSetup.IncAdjusters = string.Join(" ", autoFroiAccordSetup.IncAdjustersList.Select(x => x.Value.ToString().TrimEnd(',')).ToArray());
            autoFroiAccordSetup.ExcAdjusters = string.Join(" ", autoFroiAccordSetup.ExcAdjustersList.Select(x => x.Value.ToString().TrimEnd(',')).ToArray());
            return autoFroiAccordSetup;
        }
    }
}
