// <copyright file="INonAvailScreenAdaptor.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Infrastructure
{
    using System.Xml;
    using Claims.Security;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// INonAvailScreenAdaptor interface.
    /// </summary>
    public interface INonAvailScreenAdaptor
    {
        /// <summary>
        /// Gets the specified p object XML in.
        /// </summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns></returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

        /// <summary>
        /// Saves the specified p object XML in.
        /// </summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns></returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

        /// <summary>
        /// Deletes the specified p object XML in.
        /// </summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns></returns>
        public bool Delete(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

    }
}
