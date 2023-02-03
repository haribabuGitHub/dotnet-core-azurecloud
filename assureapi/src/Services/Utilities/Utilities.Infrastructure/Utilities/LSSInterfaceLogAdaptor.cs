namespace Claims.BusinessAdaptor
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;

    /// <summary>
    /// Summary description for LssInterfaceLogAdaptor.
    /// </summary>
    public class LssInterfaceLogAdaptor : BusinessAdaptorBase, ILssInterfaceLogAdaptor
    {
        public bool Search(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            LssInterfaceLog objLSSInterfaceLog;
            try
            {
                objLSSInterfaceLog = new LssInterfaceLog(userLogin)
                {
                    LanguageCode = userLogin.objUser.NlsCode
                };
                p_objXmlOut = objLSSInterfaceLog.Search(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LSSInterfaceLog.Get.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// Resends failed request
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        /// <returns></returns>
        public bool Resend(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            LssInterfaceLog objLSSInterfaceLog;
            try
            {
                objLSSInterfaceLog = new LssInterfaceLog(userLogin)
                {
                    LanguageCode = userLogin.objUser.NlsCode
                };
                p_objXmlOut = objLSSInterfaceLog.Resend(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LSSInterfaceLog.Resend.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
    }
}