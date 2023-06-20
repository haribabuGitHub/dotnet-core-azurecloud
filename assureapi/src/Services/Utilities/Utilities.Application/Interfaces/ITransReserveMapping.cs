// <copyright file="ITransReserveMapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Interfaces
{
    using System.Xml;
    using Utilities.Application.Models.TransResveTypeMapping;

    /// <summary>
    ///   ITransReserveMapping.
    /// </summary>
    public interface ITransReserveMapping
    {
        /// <summary>
        /// Trans and reserve list.
        /// </summary>
        /// <param name="reserveTransList">Reserve List doc.</param>
        /// <param name="mappingDoc">Mapping Doc.</param>
        /// <returns></returns>
        AutoDiscTransReserveMapping FormatTransReserveList(XmlDocument reserveTransList, XmlDocument mappingDoc);

        /// <summary>
        /// Format TransReserveMapping.
        /// </summary>
        /// <param name="xmlDocumentOut">Mapping xml Document.</param>
        /// <returns>Mapping List.</returns>
        MappingList FormatTransReserveMapping(XmlDocument xmlDocumentOut);
    }
}