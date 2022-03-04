// <copyright file="WorkersCompTransMappingHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.WorkersCompTrans;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;
    using Conversion = Claims.Common.Conversion;

    /// <summary>
    /// WorkersCompTransMappingHelper.
    /// </summary>
    public static class WorkersCompTransMappingHelper
    {
        /// <summary>
        /// Get the Workers Comp Trans Mapping List.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="workersCompTransMappingAdaptor">The workersCompTransMappingAdaptor.</param>
        /// <param name="jurisId">The Juris Id.</param>
        /// <returns>The Workers Comp List.</returns>
        internal static WorkersCompTransMapping GetWorkersCompTransList(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IWorkersCompTransMappingAdaptor workersCompTransMappingAdaptor, int jurisId)
        {
            WorkersCompTransMapping objWorkersCompTransMapping = new WorkersCompTransMapping();

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplate(jurisId);
            workersCompTransMappingAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, configKeys, connectionStringKeys);

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlDocument xmlServiceDoc = new XmlDocument();
                xmlServiceDoc.LoadXml(xmlDocumentOut.OuterXml);
                WorkersCompTransList workersCompTransLists = new WorkersCompTransList();
                XmlNode xmlWCJurisdiction = xmlServiceDoc.SelectSingleNode("//control[@name='WCJurisdictions']");
                XmlNode xmlWCBenefits = xmlServiceDoc.SelectSingleNode("//control[@name='WCBenefits']");
                XmlNode xmlWCTransactionType = xmlServiceDoc.SelectSingleNode("//control[@name='WCTransactionType']");
                XmlNode xmlWCBenefitsList = xmlServiceDoc.SelectSingleNode("//control[@name='WCBenefitsList']");
                XmlNodeList xmlWCBenefitsListGrid = xmlWCBenefitsList.SelectNodes("listrow");
                workersCompTransLists.WCJurisdictionList = PopulateWorkersCompTransList(xmlWCJurisdiction);
                workersCompTransLists.WCBenefitTypeList = PopulateWorkersCompTransList(xmlWCBenefits);
                workersCompTransLists.WCTransactionTypeList = PopulateWorkersCompTransList(xmlWCTransactionType);

                if (xmlWCBenefitsListGrid != null && xmlWCBenefitsListGrid.Count != 0)
                {
                    workersCompTransLists.BenefitsList = PopulateBenefitsListGridRow(xmlWCBenefitsList, xmlWCBenefitsListGrid, workersCompTransLists.WCBenefitTypeList, workersCompTransLists.WCTransactionTypeList);
                }

                objWorkersCompTransMapping.Embedded = workersCompTransLists;
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return objWorkersCompTransMapping;
        }

        /// <summary>
        /// Delete the Workers Comp Trans Mapping.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="workersCompTransMappingAdaptor">The workersCompTransMappingAdaptor.</param>
        /// <param name="viewId">The viewId.</param>
        /// <returns>true if deleted.</returns>
        internal static bool DeleteWorkersComp(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IWorkersCompTransMappingAdaptor workersCompTransMappingAdaptor, string viewId)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateForDelete(viewId);
            bool success;
            success = workersCompTransMappingAdaptor.DeleteMapping(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, configKeys, connectionStringKeys);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return success;
        }

        /// <summary>
        /// Save the Workers Comp Trans Mapping.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="workersCompTransMappingAdaptor">The workersCompTransMappingAdaptor.</param>
        /// <param name="workersCompTrans">The workersCompTrans.</param>
        /// <returns>Save Workers Comp Trans Mapping.</returns>
        internal static bool SaveWorkersComp(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IWorkersCompTransMappingAdaptor workersCompTransMappingAdaptor, WorkersCompTrans workersCompTrans)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateForSave(workersCompTrans);
            bool success;
            success = workersCompTransMappingAdaptor.Save(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, configKeys, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return success;
        }

        /// <summary>
        /// Create the xml for getting the data.
        /// </summary>
        /// /// <param name="selectedValue">SelectedValue.</param>
        /// <returns>xml template.</returns>
        internal static XmlDocument GetMessageTemplate(int selectedValue)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<form>");
            sXml.Append("<control name='WCJurisdictions'>");
            if (selectedValue > 0)
            {
                sXml.Append(selectedValue);
            }

            sXml.Append("</control>");
            sXml.Append("<control name='WCBenefits'></control>");
            sXml.Append("<control name='WCTransactionType'></control>");
            sXml.Append("<control name='WCBenefitsList'></control>");
            sXml.Append("<AllMappings></AllMappings>");
            sXml.Append("<UseCalc></UseCalc>");
            sXml.Append("<DeleteMapping></DeleteMapping>");
            sXml.Append("</form>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Create the xml for deleting the rows.
        /// </summary>
        /// <param name="selectedRowIds">Selected Rows.</param>
        /// <returns>xml template.</returns>
        internal static XmlDocument GetMessageTemplateForDelete(string selectedRowIds)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<DeleteMapping>");
            sXml.Append(selectedRowIds.ToString());
            sXml.Append("</DeleteMapping>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Create the xml template for saving the rows.
        /// </summary>
        /// <param name="workersCompTrans">workersCompTrans.</param>
        /// <returns>xml template.</returns>
        internal static XmlDocument GetMessageTemplateForSave(WorkersCompTrans workersCompTrans)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<form>");
            sXml.Append("<control name='WCJurisdictions'>");
            sXml.Append(workersCompTrans.WCJurisdictionId);
            sXml.Append("</control>");
            sXml.Append("<control name='WCBenefits'>");
            sXml.Append(workersCompTrans.WCBenefitTypeId);
            sXml.Append("</control>");
            sXml.Append("<control name='WCTransactionType'>");
            sXml.Append(workersCompTrans.WCTransactionTypeId);
            sXml.Append("</control>");
            sXml.Append("</form>");

            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Populate the drop down list.
        /// </summary>
        /// <param name="objList">The XML List.</param>
        /// <returns>Populated Drop Down List.</returns>
        internal static List<WorkersCompTransOptions> PopulateWorkersCompTransList(XmlNode objList)
        {
            WorkersCompTransOptions workersCompTransOptions;
            List<WorkersCompTransOptions> fillList = new List<WorkersCompTransOptions>();
            foreach (XmlElement objElement in objList)
            {
                if (!string.IsNullOrEmpty(objElement.GetAttribute("value")))
                {
                    workersCompTransOptions = new WorkersCompTransOptions()
                    {
                        Value = objElement.GetAttribute("value"),
                        Label = objElement.InnerText,
                    };
                    fillList.Add(workersCompTransOptions);
                }
            }

            return fillList;
        }

        /// <summary>
        /// Populate the Grid list.
        /// </summary>
        /// <param name="xmlWCBenefitsList">The XML Tag.</param>
        /// <param name="xmlWCBenefitsListGrid">The XML List Tag.</param>
        /// <param name="benefitTypeList">The Benefit Type List.</param>
        /// <param name="transactionTypeList">The Transaction type List.</param>
        /// <returns>Populated Grid List.</returns>
        internal static List<WorkersCompTransRow> PopulateBenefitsListGridRow(XmlNode xmlWCBenefitsList, XmlNodeList xmlWCBenefitsListGrid, List<WorkersCompTransOptions> benefitTypeList, List<WorkersCompTransOptions> transactionTypeList)
        {
            List<WorkersCompTransRow> benefitsList = new List<WorkersCompTransRow>();
            WorkersCompTransRow listItem;
            if (xmlWCBenefitsList != null && xmlWCBenefitsListGrid.Count != 0)
            {
                foreach (XmlElement objElement in xmlWCBenefitsListGrid)
                {
                    listItem = new WorkersCompTransRow();
                    int rowId = Conversion.ConvertStrToInteger(objElement.Attributes["value"].Value);
                    XmlNode benefitType = objElement.SelectSingleNode("rowtext[@name='WCBenefitType']");
                    listItem.WCBenefitType = benefitType.Attributes["title"].Value;
                    XmlNode transactionType = objElement.SelectSingleNode("rowtext[@name='WCTransactionType']");
                    listItem.WCTransactionType = transactionType.Attributes["title"].Value;
                    XmlNode usecalc = objElement.SelectSingleNode("rowtext[@name='UseCalc']");
                    listItem.UseCalc = usecalc.Attributes["title"].Value;
                    listItem.RowValue = rowId;
                    listItem.WCBenefitTypeId = Conversion.ConvertStrToInteger(benefitTypeList.Where(x => x.Label.Equals(listItem.WCBenefitType)).Select(x => x.Value).FirstOrDefault());
                    listItem.WCTransactionTypeID = Conversion.ConvertStrToInteger(transactionTypeList.Where(x => x.Label.Equals(listItem.WCTransactionType)).Select(x => x.Value).FirstOrDefault());
                    benefitsList.Add(listItem);
                }
            }

            return benefitsList;
}
    }
}
