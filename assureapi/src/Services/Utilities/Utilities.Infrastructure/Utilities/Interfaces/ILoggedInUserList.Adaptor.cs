// <copyright file="ILoggedInUserList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Infrastructure.Interfaces
{
    using Claims.Security;
    using Utilities.Infrastructure.Common;    
    using System.Xml;

    public interface ILoggedInUserListAdaptor
    {
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

        public bool DeleteSession(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

        public bool ExternalLogOutDetails(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

        public bool DeleteSessionManagerLogs(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

        public bool DeleteMultipleSession(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);
    }
}
