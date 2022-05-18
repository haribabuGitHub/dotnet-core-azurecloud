// <copyright file="IHolidaySetupAdaptor.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Infrastructure
{
    using Utilities.Infrastructure.Common;
    using System.Xml;
    using Claims.Security;
    
    public interface IHolidaySetupAdaptor
    {
        /// <summary>
        /// Save.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId);

        /// <summary>
        /// Delete.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
        public bool Delete(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId);
    }
}
