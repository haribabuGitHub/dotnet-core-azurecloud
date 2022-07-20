// <copyright file="IPolicyCodeMappingAdaptor.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Infrastructure
{
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using System.Xml;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// IPolicyCodeMappingAdaptor.
    /// </summary>
    public interface IPolicyCodeMappingAdaptor
    {
        /// <summary>
        /// Deletes the code mapping.
        /// </summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionstring">The connectionstring.</param>
        /// <returns>returnStatus.</returns>
        bool DeleteCodeMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring);

        /// <summary>
        /// Gets the specified p object XML in.
        /// </summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionstring">The connectionstring.</param>
        /// <returns>returnStatus.</returns>
        bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring);

        /// <summary>
        /// Gets the claim types.
        /// </summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionstring">The connectionstring.</param>
        /// <returns>returnStatus.</returns>
        bool GetClaimTypes(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring);

        /// <summary>
        /// Gets the code details.
        /// </summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionstring">The connectionstring.</param>
        /// <returns>returnStatus.</returns>
        bool GetCodeDetails(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring);

        /// <summary>
        /// Saves the policy code information.
        /// </summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionstring">The connectionstring.</param>
        /// <returns>returnStatus.</returns>
        bool SavePolicyCodeInfo(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring);

        /// <summary>
        /// Gets the policy system list.
        /// </summary>
        /// <param name="defaultPolicyId">The default policy identifier.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionstring">The connectionstring.</param>
        /// <returns>returnStatus.</returns>
        bool GetPolicySystemList(ref int defaultPolicyId, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring);
    }
}