namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Utilities.Infrastructure.Interfaces;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Claims.Models;

    /// <summary>
    /// Summary description for JurisPreparerInfoAdaptor.
    /// </summary>
    public class JurisPreparerInfoAdaptor : BusinessAdaptorBase, IJurisPreparerInfoAdaptor
    {
        public JurisPreparerInfoAdaptor()
        {

        }

        public XmlDocument Get(XmlDocument objXmlIn, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            XmlDocument objXmlOut = new XmlDocument();
            JurisPreparerInfo objJurisPreparerInfo;
            try
            {
                objJurisPreparerInfo = new JurisPreparerInfo(userLogin.UserId.ToString(), userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId);
                objXmlOut = objJurisPreparerInfo.Get(objXmlIn);
            }
            catch (RMAppException p_objException)
            {
                objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
            }
            catch (Exception p_objException)
            {
                objErrOut.Add(p_objException, Globalization.GetString("JurisPreparerInfoAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
            }

            return objXmlOut;
        }

        public bool Save(XmlDocument objXmlIn, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin)
        {
            JurisPreparerInfo objJurisPreparerInfo;
            try
            {
                objJurisPreparerInfo = new JurisPreparerInfo(userLogin.UserId.ToString(), userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId);
                objJurisPreparerInfo.Save(objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                objErrOut.Add(p_objException, Globalization.GetString("JurisPreparerInfoAdaptor.Save.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
    }
}
