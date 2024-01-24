namespace Utilities.Infrastructure
{
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;
    using Utilities.Infrastructure.UtilitiesAdaptor;

    /// <summary>
    /// WebLink Adaptor class.
    /// </summary>
    public class WebLinkAdaptor : BusinessAdaptorBase, IWebLinksSetup
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WebLinkAdaptor"/> class.
        /// Default Constructor
        /// </summary>
        public WebLinkAdaptor() { }

        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            try
            {
                WebLink objWebLink = new (userLogin);
                p_objXmlOut = objWebLink.Get(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("WebLink.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);//rkaur27
                return false;
            }
        }
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            try
            {
                WebLink objWebLink = new (userLogin);
                p_objXmlOut = objWebLink.SaveUrl(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("WebLink.SaveUrl.Error", base.ClientId), BusinessAdaptorErrorType.Error);//rkaur27
                return false;
            }

        }

        public bool Delete(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            try
            {
                WebLink objWebLink = new (userLogin);
                p_objXmlOut = objWebLink.DeleteUrl(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("WebLink.Delete.Error", base.ClientId), BusinessAdaptorErrorType.Error);//rkaur27
                return false;
            }

        }

    }
}