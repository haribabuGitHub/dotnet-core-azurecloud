using System;
using System.Text;
using System.Xml;
using System.IO;
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Application.RMUtilities;
using Claims.BusinessAdaptor.Common; 

namespace Claims.BusinessAdaptor
{
	/// <summary>
	/// Summary description for LSSInterfaceLogAdaptor.
	/// </summary>
	public class LSSInterfaceLogAdaptor:BusinessAdaptorBase
	{
		public LSSInterfaceLogAdaptor(){}
		public bool Search(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut)
		{
			LSSInterfaceLog objLSSInterfaceLog = null;
			try
			{
                objLSSInterfaceLog = new LSSInterfaceLog(connectionString, base.ClientId, configKeys, connectionStringKeys);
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
            LSSInterfaceLog objLSSInterfaceLog = null;
            try
            {
                objLSSInterfaceLog = new LSSInterfaceLog(connectionString, base.ClientId, configKeys, connectionStringKeys);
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
