// <copyright file="IHolidaysSetupAdaptor.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Infrastructure
{
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using System.Xml;
    using Utilities.Infrastructure.Common;

    public interface IHolidaysSetupAdaptor
    {
        /// <summary>
        /// Get.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId);

    }
} 
