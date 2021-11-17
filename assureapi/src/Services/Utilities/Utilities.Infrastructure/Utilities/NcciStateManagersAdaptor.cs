// <copyright file="NcciStateManagersAdaptor.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.NcciStates;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;

    /// <summary>
    /// NcciStateManagers.
    /// </summary>
    public class NcciStateManagersAdaptor : INcciStateManagersAdaptor
    {
        /// <summary>
        /// Get Relationship Type All.
        /// </summary>
        /// <param name="table_id">table_id.</param>
        /// <param name="short_code">short_code.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>dictionary object.</returns>
        public MappingLists GetRelationshipType(XElement p_objXmlIn, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring, Dictionary<string, string> requestParams, PagingOptions pagingOptions)
        {
            NcciStateManager objNcciStateManager = new NcciStateManager(userLogin, connectionstring, userLogin.ClientId, userLogin.objRiskmasterDatabase.ConnectionString, configKeys);
            XmlDocument docReq = new XmlDocument();
            MappingLists relTypeList = new MappingLists();
            docReq.LoadXml(p_objXmlIn.ToString());
            objNcciStateManager.GetRelationshipType(docReq, ref relTypeList);
            return relTypeList;            
        }

        /// <summary>
        /// GetCodeRelationship
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <param name="userLogin"></param>
        /// <param name="configKeys"></param>
        /// <param name="connectionstring"></param>
        /// <param name="pagingOptions"></param>
        /// <returns></returns>
        public CodeRelationship GetCodeRelationship(XElement p_objXmlIn, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring, PagingOptions pagingOptions)
        {
            NcciStateManager objNcciStateManager = new NcciStateManager(userLogin, connectionstring, userLogin.ClientId, userLogin.objRiskmasterDatabase.ConnectionString, configKeys);
            XmlDocument docReq = new XmlDocument();
            CodeRelationship p_objXmlOut =new CodeRelationship();
            docReq.LoadXml(p_objXmlIn.ToString());
            objNcciStateManager.GetCodeRelationship(docReq, ref p_objXmlOut, pagingOptions);
            return p_objXmlOut;            
        }

        /// <summary>
        /// Deletes the WorkLossRestriction information
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        /// Output structure is as follows-:
        /// See Xml file named WorkLossRestriction.xml in Xml folder
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool DeleteCodeRelationship(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring)
        {
            NcciStateManager objNcciStateManager;
            try
            {
                objNcciStateManager = new NcciStateManager(userLogin, connectionstring, userLogin.ClientId, userLogin.objRiskmasterDatabase.ConnectionString, configKeys);
                objNcciStateManager.Delete(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }            
        }

        /// <summary>
        /// Save.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn</param>
        /// <param name="p_objXmlOut">p_objXmlOut</param>
        /// <param name="p_objErrOut">p_objErrOut</param>
        /// <param name="userLogin">userLogin</param>
        /// <param name="configKeys">configKeys</param>
        /// <param name="connectionstring">connectionstring</param>
        /// <returns></returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring)
        {
            NcciStateManager objNcciStateManager;

            try
            {
                objNcciStateManager = new NcciStateManager(userLogin, connectionstring, userLogin.ClientId, userLogin.objRiskmasterDatabase.ConnectionString, configKeys);
                p_objXmlOut = objNcciStateManager.AddCodeRelationshipData(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("MultiCurrencyAdaptor.Save.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// Update CodeRelationship Data.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionstring">connectionstring.</param>
        /// <returns></returns>
        public bool Update(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring)
        {
            NcciStateManager objNcciStateManager;

            try
            {
                objNcciStateManager = new NcciStateManager(userLogin, connectionstring, userLogin.ClientId, userLogin.objRiskmasterDatabase.ConnectionString, configKeys);
                p_objXmlOut = objNcciStateManager.UpdateCodeRelationshipData(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("MultiCurrencyAdaptor.Save.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }         
    }
}