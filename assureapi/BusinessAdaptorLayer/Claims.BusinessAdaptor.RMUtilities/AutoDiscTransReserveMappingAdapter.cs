using System;
using System.Text;
using System.Xml;
using System.IO;
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Application.RMUtilities;
using Claims.BusinessAdaptor.Common; 

namespace Claims.BusinessAdaptor.RMUtilities
{
    public class AutoDiscTransReserveMappingAdapter : BusinessAdaptorBase
    {

        #region Constructor
        public AutoDiscTransReserveMappingAdapter() { }
		#endregion



        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            AutoDiscTransReserveMapping objAutoDiscTransReserveMapping = null;
            try
            {
                objAutoDiscTransReserveMapping = new AutoDiscTransReserveMapping(userLogin.LoginName, connectionString, base.ClientId, configKeys, connectionStringKeys);
                objAutoDiscTransReserveMapping.LanguageCode = base.userLogin.objUser.NlsCode; 
                p_objXmlOut = objAutoDiscTransReserveMapping.Get();
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("AutoDiscTransReserveMapping.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objAutoDiscTransReserveMapping = null;
            }
        }

        public bool DeleteMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            AutoDiscTransReserveMapping objAutoDiscTransReserveMapping = null;
            try
            {

                objAutoDiscTransReserveMapping = new AutoDiscTransReserveMapping(userLogin.LoginName, connectionString, base.ClientId, configKeys, connectionStringKeys);
                objAutoDiscTransReserveMapping.DeleteMapping(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("AutoDiscTransReserveMapping.DeleteMapping.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objAutoDiscTransReserveMapping = null;
            }
        }


        public bool SaveMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            AutoDiscTransReserveMapping objAutoDiscTransReserveMapping = null;
            try
            {

                objAutoDiscTransReserveMapping = new AutoDiscTransReserveMapping(userLogin.LoginName, connectionString, base.ClientId, configKeys, connectionStringKeys);
                objAutoDiscTransReserveMapping.SaveMapping(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("AutoDiscTransReserveMapping.Save.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objAutoDiscTransReserveMapping = null;
            }
        }

    }
}
