// <copyright file="TransReserveTypeMapppingHelper.cs" company="PlaceholderCompany">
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
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models;
    using Utilities.Application.Models.Common;
    using Utilities.Application.Models.TransResveTypeMapping;

    /// <summary>
    ///   TransReserveTypeMapppingHelper.
    /// </summary>
    public class TransReserveTypeMapppingHelper : ITransReserveMapping
    {
        /// <summary>Formats the trans reserve mapping.</summary>
        /// <param name="reserveTransList">The XML document out.</param>
        /// <param name="mappingDoc">The mapping doc.</param>
        /// <returns>
        ///   AutoDiscTransReserveMapping object.
        /// </returns>
        public AutoDiscTransReserveMapping FormatTransReserveList(XmlDocument reserveTransList, XmlDocument mappingDoc)
        {
            AutoDiscTransReserveMapping autoDiscTransReserveMapping = new AutoDiscTransReserveMapping();
            ReserveTransSetup reserveTransSetup = reserveTransList.OuterXml.DeserializeXML<ReserveTransSetup>();
            autoDiscTransReserveMapping.TransactionType = new List<ComboItems>();
            if (reserveTransSetup.TransactionTypes != null && reserveTransSetup.TransactionTypes.Option.Count > 0)
            {
                foreach (var item in reserveTransSetup.TransactionTypes.Option)
                {
                    autoDiscTransReserveMapping.TransactionType.Add(new ComboItems() { Label = item.Text, Value = item.Value.ToString() });
                }
            }

            autoDiscTransReserveMapping.ReserveType = new List<ComboItems>();
            if (reserveTransSetup.ReserveTypes != null && reserveTransSetup.ReserveTypes.Option.Count > 0)
            {
                foreach (var item in reserveTransSetup.ReserveTypes.Option)
                {
                    autoDiscTransReserveMapping.ReserveType.Add(new ComboItems() { Label = item.Text, Value = item.Value.ToString() });
                }
            }

            MappingList mapping = this.FormatTransReserveMapping(mappingDoc);
            autoDiscTransReserveMapping.ReserveType?.RemoveAll(item => mapping.TransReserveMapping.Any(item2 => item.Value == item2.ReserveCodeid.ToString()));
            autoDiscTransReserveMapping.TransactionType?.RemoveAll(item => mapping.TransReserveMapping.Any(item2 => item.Value == item2.TransCodeId.ToString()));

            return autoDiscTransReserveMapping;
        }

        /// <summary>
        /// FormatTransReserveMapping.
        /// </summary>
        /// <param name="xmlDocumentOut">Mapping document.</param>
        /// <returns>MappingList.</returns>
        public MappingList FormatTransReserveMapping(XmlDocument xmlDocumentOut)
        {
            ReserveTransSetup reserveTransSetup = xmlDocumentOut.OuterXml.DeserializeXML<ReserveTransSetup>();
            TransReserveMapping transreserveMapping;
            MappingList mapping = new MappingList
            {
                TransReserveMapping = new List<TransReserveMapping>(),
            };
            List<TransReserveMapping> listransreserve = new List<TransReserveMapping>();
            if (reserveTransSetup.Mapping != null && reserveTransSetup.Mapping.Option.Count > 0)
            {
                foreach (var item in reserveTransSetup.Mapping.Option)
                {
                    transreserveMapping = new TransReserveMapping()
                    {
                        MapRowId = item.MapRowId,
                        TransCodeId = item.TransCodeId,
                        TransType = item.TransType,
                        ReserveCodeid = item.ReserveCodeid,
                        ReserveType = item.ReserveType,
                    };
                    listransreserve.Add(transreserveMapping);
                }

                mapping.TransReserveMapping = listransreserve;
            }

            return mapping;
        }

        /// <summary>Gets the message template for get.</summary>
        /// <returns>
        ///   <br />
        /// </returns>
        internal static XmlDocument GetMessageTemplateForGet()
        {
            StringBuilder xml = new StringBuilder();
            XmlDocument xmlNodeDoc = new XmlDocument();
            xml.Append("<ReserveTransSetup>");
            xml.Append("<option>");
            xml.Append("<TransCodeId/>");
            xml.Append(" <ReserveCodeid/>");
            xml.Append("</option>");
            xml.Append("<DeleteRowId/>");
            xml.Append("</ReserveTransSetup>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>Gets the message template for save.</summary>
        /// <param name="transReserveMapping">The autodi trans reserve mapping.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        internal static XmlDocument GetMessageTemplateForSave(TransReserveMapping transReserveMapping)
        {
            StringBuilder xml = new StringBuilder();
            XmlDocument xmlNodeDoc = new XmlDocument();
            xml.Append("<ReserveTransSetup>");
            xml.Append("<option>");
            xml.Append("<TransCodeId>" + transReserveMapping.TransCodeId + "</TransCodeId>");
            xml.Append(" <ReserveCodeid>" + transReserveMapping.ReserveCodeid + "</ReserveCodeid>");
            xml.Append("</option>");
            xml.Append("<DeleteRowId/>");
            xml.Append("</ReserveTransSetup>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>Gets the message template for reserve mapping deletion.</summary>
        /// <param name="rowId">The row identifier.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        internal static XmlDocument GetMessageTemplateForReserveMappingDeletion(int rowId)
        {
            StringBuilder xml = new StringBuilder();
            XmlDocument xmlNodeDoc = new XmlDocument();
            xml.Append("<ReserveTransSetup>");
            xml.Append("<option>");
            xml.Append("<TransCodeId/>");
            xml.Append(" <ReserveCodeid/>");
            xml.Append("</option>");
            xml.Append("<DeleteRowId>" + rowId + "</DeleteRowId>");
            xml.Append("</ReserveTransSetup>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }
    }
}