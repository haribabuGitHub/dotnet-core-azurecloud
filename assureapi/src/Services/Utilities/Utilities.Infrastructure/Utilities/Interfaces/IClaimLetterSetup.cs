// <copyright file="IClaimLetterSetup.cs" company="DXC">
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
    /// The interface for ClaimLetterSetup.
    /// </summary>
    public interface IClaimLetterSetup
    {
        /// <summary>
        ///	This method is a wrapper to Riskmaster.Application.RMUtilities.ClaimLetter.Get() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///	The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.ClaimLetter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        /// 
        public bool Get(ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

        /// <summary>
        ///	This method is a wrapper to Riskmaster.Application.RMUtilities.ClaimLetter.Save() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///	The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.ClaimLetter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings connectionStringKeys);
    }
}