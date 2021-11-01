// <copyright file="IClaimTypeVsAcordFormSetupAdaptor.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Infrastructure
{
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using System.Xml;
    using Utilities.Infrastructure.Common;

    public interface IClaimTypeVsAcordFormSetupAdaptor
    {
        /// <summary>
        /// Get.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys);
        /// <summary>
        /// Save
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys);
        /// <summary>
        /// Delete
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        public bool DeleteMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys);
    }
}