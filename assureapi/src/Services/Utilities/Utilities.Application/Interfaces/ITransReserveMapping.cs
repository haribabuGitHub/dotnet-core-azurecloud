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
        /// <summary>Formats the trans reserve mapping.</summary>
        /// <param name="xmlDocumentOut">The XML document out.</param>
        /// <param name="autoDiscTransReserveMapping">The automatic disc trans reserve mapping.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        MappingList FormatTransReserveMapping(XmlDocument xmlDocumentOut, ref AutoDiscTransReserveMapping autoDiscTransReserveMapping);
    }
}