namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Claims.Models;

    public class AutoDiscTransReserveMappingAdapter : BusinessAdaptorBase, ITransReserveMappingAdaptor
    {

        #region Constructor
        public AutoDiscTransReserveMappingAdapter() { }
        #endregion



        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            AutoDiscTransReserveMapping objAutoDiscTransReserveMapping;
            try
            {
                objAutoDiscTransReserveMapping = new AutoDiscTransReserveMapping(userLogin.LoginName, userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configJson, ConnectionStringKeys)
                {
                    LanguageCode = userLogin.objUser.NlsCode
                };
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
                p_objErrOut.Add(p_objException, Globalization.GetString("AutoDiscTransReserveMapping.Get.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        public bool GetReserveTransList(ref XmlDocument reserveTransList, ref XmlDocument mapping, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            AutoDiscTransReserveMapping objAutoDiscTransReserveMapping;
            try
            {
                objAutoDiscTransReserveMapping = new AutoDiscTransReserveMapping(userLogin.LoginName, userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings)
                {
                    LanguageCode = userLogin.objUser.NlsCode
                };
                reserveTransList = objAutoDiscTransReserveMapping.GetReserveTransList();
                mapping = objAutoDiscTransReserveMapping.Get();
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("AutoDiscTransReserveMapping.Get.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        public bool DeleteMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            AutoDiscTransReserveMapping objAutoDiscTransReserveMapping;
            try
            {

                objAutoDiscTransReserveMapping = new AutoDiscTransReserveMapping(userLogin.LoginName, userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configJson, ConnectionStringKeys);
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
                p_objErrOut.Add(p_objException, Globalization.GetString("AutoDiscTransReserveMapping.DeleteMapping.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }


        public bool SaveMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            AutoDiscTransReserveMapping objAutoDiscTransReserveMapping;
            try
            {

                objAutoDiscTransReserveMapping = new AutoDiscTransReserveMapping(userLogin.LoginName, userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configJson, ConnectionStringKeys);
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
                p_objErrOut.Add(p_objException, Globalization.GetString("AutoDiscTransReserveMapping.Save.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }




    }
}