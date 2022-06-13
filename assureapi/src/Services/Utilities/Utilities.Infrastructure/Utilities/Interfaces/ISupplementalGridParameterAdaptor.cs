// <copyright file="ISupplementalGridParameterAdaptor.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Infrastructure.Interfaces
{
    using Claims.Security;
    using System.Xml;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// The interface for supplementalgridparametersetup.
    /// </summary>
    public interface ISupplementalGridParameterAdaptor
    {
        /// <summary>
        /// Get the supplementalgridparametersetup.
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

        /// <summary>
        /// Save the supplementalgridparametersetup.
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

    }
}