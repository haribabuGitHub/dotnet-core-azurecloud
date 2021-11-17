// <copyright file="INcciStateManagersAdaptor.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;
using Claims.Security;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;
using Utilities.Infrastructure.Common;
using Microsoft.Extensions.Configuration;
using Utilities.Application.Models.NcciStates;

namespace Utilities.Infrastructure
{
    public interface INcciStateManagersAdaptor
    {
        /// <summary>
        /// GetCodeRelationship.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionstring">connectionstring.</param>
        /// <param name="pagingOptions">pagingOptions.</param>
        /// <returns></returns>
        public CodeRelationship GetCodeRelationship(XElement p_objXmlIn, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring, PagingOptions pagingOptions);

        /// <summary>
        /// GetRelationshipType.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionstring">connectionstring.</param>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="pagingOptions">pagingOptions.</param>
        /// <returns></returns>
        public MappingLists GetRelationshipType(XElement p_objXmlIn, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring, Dictionary<string, string> requestParams, PagingOptions pagingOptions);

        /// <summary>
        /// DeleteCodeRelationship.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys"></param>
        /// <param name="configKeys">.</param>
        /// <param name="connectionstring">connectionstring.</param>
        /// <returns></returns>
        public bool DeleteCodeRelationship(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring);

        /// <summary>
        /// Save coderelationship.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionstring">connectionstring.</param>
        /// <returns></returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring);

        /// <summary>
        /// Update coderelationship.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionstring">connectionstring.</param>
        /// <returns></returns>
        public bool Update(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring);       
    }
}
