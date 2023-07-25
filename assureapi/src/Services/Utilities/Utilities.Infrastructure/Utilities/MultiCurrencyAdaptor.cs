namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Utilities.Infrastructure.Interfaces;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;
    using Claims.Security;


    /// <summary>	
    ///	This class is used to call the application layer component for MultiCurrency class  
    /// </summary>
    public class MultiCurrencyAdaptor : BusinessAdaptorBase, IExchangeRateSetup
    {
        #region Constructor
        public MultiCurrencyAdaptor() { }
        #endregion

        #region Public Function
        /// <summary>
        /// This function xml containing data to be shown on screen
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        ///	Input structure is as follows-:
        ///	<MultiCurrency><MultiCurrencyId></MultiCurrencyId></MultiCurrency>
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            MultiCurrency objCurrency;
            try
            {
                objCurrency = new MultiCurrency(userLogin.LoginName, userLogin.objRiskmasterDatabase.ConnectionString, clientId, configJson, ConnectionStringKeys);
                p_objXmlOut = objCurrency.Get(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("MultiCurrencyAdaptor.Get.Error", clientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
        /// <summary>
        /// Saves the Multi Currency information
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            MultiCurrency objCurrency;

            try
            {
                objCurrency = new MultiCurrency(userLogin.LoginName, userLogin.objRiskmasterDatabase.ConnectionString, clientId, configJson, ConnectionStringKeys);
                p_objXmlOut = objCurrency.Save(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("MultiCurrencyAdaptor.Save.Error", clientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
        /// <summary>
        /// Deletes the Multi Currency information
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Delete(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            MultiCurrency objCurrency;
            try
            {
                objCurrency = new MultiCurrency(userLogin.LoginName, userLogin.objRiskmasterDatabase.ConnectionString, clientId, configJson, ConnectionStringKeys);//sonali
                objCurrency.Delete(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("MultiCurrencyAdaptor.Delete.Error", clientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.MultiCurrencyAdaptor.GetSelectedMultiCurrencyInfo() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results        
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>

        public bool GetSelectedMultiCurrencyInfo(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            MultiCurrency objCurrency;
            try
            {
                objCurrency = new MultiCurrency(userLogin.LoginName, userLogin.objRiskmasterDatabase.ConnectionString, clientId, configJson, ConnectionStringKeys);
                p_objXmlOut = objCurrency.GetSelectedMultiCurrencyInfo(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("MultiCurrencyAdaptor.GetSelectedMultiCurrencyInfo.Error", clientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        #endregion
        public static bool GetCurrencyExchangeRate(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            MultiCurrency objCurrency;
            try
            {
                objCurrency = new MultiCurrency(userLogin.LoginName, userLogin.objRiskmasterDatabase.ConnectionString, clientId, configJson, ConnectionStringKeys);
                p_objXmlOut = objCurrency.GetCurrencyExchangeRate(p_objXmlIn, userLogin.IsAllowedEx(1220400191));


                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("MultiCurrencyAdaptor.Get.Error", clientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

    }
}
