namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;

    public class GrantReportAccessAdaptor : BusinessAdaptorBase, IGrantReportAccessRightsAdaptor
    {
        public GrantReportAccessAdaptor() { }

        #region Public Function
        /// <summary>
        /// This function xml containing data to be shown on screen
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml		
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            GrantReportAccess objAccess;
            try
            {
                objAccess = new GrantReportAccess(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin, configJson, ConnectionStringKeys);
                p_objXmlOut = objAccess.GetGrantReportAccess();

                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("GrantReportAccessAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// This function Saves Report Access data
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml		
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            GrantReportAccess objAccess;
            try
            {
                objAccess = new GrantReportAccess(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin, configJson, ConnectionStringKeys);
                objAccess.Save(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("GrantReportAccessAdaptor.Save.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
        #endregion

    }
}
