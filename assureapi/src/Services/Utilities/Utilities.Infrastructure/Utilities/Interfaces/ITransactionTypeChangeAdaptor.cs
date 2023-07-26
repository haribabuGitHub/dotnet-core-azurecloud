// <copyright file="ITransactionTypeChangeAdaptor.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Infrastructure
{
    using Utilities.Infrastructure.Common;
    using System.Xml;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// The interface for TransactionTypeChange.
    /// </summary>
    public interface ITransactionTypeChangeAdaptor
    {
        /// <summary>
        ///	This function xml containing data to be shown on screen.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document </param>
        /// <param name="p_objXmlOut">XML containing the results</param>
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin);

        /// <summary>
        /// Saves the changed data for a particular payment control number
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml</param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin);
    }
}
