// <copyright file="IWebLinksSetup.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Security;
using System.Xml;
using Utilities.Infrastructure.Common;

namespace Utilities.Infrastructure.Interfaces
{
    /// <summary>
    /// The interface for WebLinksSetup.
    /// </summary>
    public interface IWebLinksSetup
    {
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);
        public bool Delete(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

    }
}