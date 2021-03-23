namespace Claims.BusinessAdaptor
{
    using System;
    using System.IO;
    using System.Text;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;

    /// <summary>
    /// Summary description for VSSInterfaceLogAdaptor.
    /// </summary>
    public class VSSInterfaceLogAdaptor : BusinessAdaptorBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="VSSInterfaceLogAdaptor"/> class.
        /// </summary>
        public VSSInterfaceLogAdaptor() { }

        public bool Search(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            VSSInterfaceLog objVSSInterfaceLog = null;
            try
            {
                objVSSInterfaceLog = new VSSInterfaceLog(connectionString, base.userLogin, configKeys, connectionStringKeys);
                objVSSInterfaceLog.LanguageCode = base.userLogin.objUser.NlsCode;
                p_objXmlOut = objVSSInterfaceLog.Search(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("VSSInterfaceLog.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objVSSInterfaceLog = null;
            }
        }
    }
}
