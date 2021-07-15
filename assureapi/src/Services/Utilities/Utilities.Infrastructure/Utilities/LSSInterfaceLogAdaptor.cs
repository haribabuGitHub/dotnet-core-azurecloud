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
	/// Summary description for LSSInterfaceLogAdaptor.
	/// </summary>
	public class LSSInterfaceLogAdaptor:BusinessAdaptorBase
	{
		public LSSInterfaceLogAdaptor(){}
		public bool Search(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut)
		{
			LssInterfaceLog objLSSInterfaceLog = null;
			try
			{
                objLSSInterfaceLog = new LssInterfaceLog(connectionString, base.ClientId, configKeys, connectionStringKeys);
                objLSSInterfaceLog.LanguageCode = base.userLogin.objUser.NlsCode;
				p_objXmlOut = objLSSInterfaceLog.Search(p_objXmlIn);
				return true;

			}
			catch(RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{			
				p_objErrOut.Add(p_objException, Globalization.GetString("LSSInterfaceLog.Get.Error", base.ClientId),BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objLSSInterfaceLog = null;
			}
		}

        /// <summary>
        /// Resends failed request
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        /// <returns></returns>
        public bool Resend(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            LssInterfaceLog objLSSInterfaceLog = null;
            try
            {
                objLSSInterfaceLog = new LssInterfaceLog(connectionString, base.ClientId, configKeys, connectionStringKeys);
                objLSSInterfaceLog.LanguageCode = base.userLogin.objUser.NlsCode; 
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
                p_objErrOut.Add(p_objException, Globalization.GetString("LSSInterfaceLog.Resend.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objLSSInterfaceLog = null;
            }
        }
	}
}
