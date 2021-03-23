namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;

   
    /// <summary>	
    ///	This class is used to call the application layer component for Custom
    ///	which implements the functionality of Adjuster Screen form.
    /// </summary>
    class NonAvailableAdjAdaptor : BusinessAdaptorBase
    {
        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public NonAvailableAdjAdaptor() { }

        #endregion

        #region Public Methods

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.Custom.NonAvailableAdj.New() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.Custom.NonAvailScreen.xml
        /// </param>
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool New(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            AdjusterScreen objAdjScreen = null; 			
            try
            {
                objAdjScreen = new AdjusterScreen(base.userLogin.LoginName, base.userLogin.Password, base.userLogin.objRiskmasterDatabase.DataSourceName, connectionString, base.ClientId, base.userLogin.objUser.NlsCode.ToString(), configKeys, connectionStringKeys);
                p_objXmlOut = objAdjScreen.New(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("NonAvailableAdjAdaptor.New.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objAdjScreen = null;
            }
        }

        /// <summary>
        ///		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		
        /// </param>
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            AdjusterScreen objAdjScreen = null; 			
            try
            {
                objAdjScreen = new AdjusterScreen(base.userLogin.LoginName, base.userLogin.Password, base.userLogin.objRiskmasterDatabase.DataSourceName, connectionString, base.ClientId, base.userLogin.objUser.NlsCode.ToString(), configKeys, connectionStringKeys);
                p_objXmlOut = objAdjScreen.Get(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("NonAvailableAdjAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objAdjScreen = null;
            }
        }

        /// <summary>
        ///		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///
        /// </param>
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            AdjusterScreen objAdjScreen = null; 			
            try
            {
                objAdjScreen = new AdjusterScreen(base.userLogin.LoginName, base.userLogin.Password, base.userLogin.objRiskmasterDatabase.DataSourceName, connectionString, base.ClientId, base.userLogin.objUser.NlsCode.ToString(), configKeys, connectionStringKeys);
                p_objXmlOut = objAdjScreen.Save(p_objXmlIn, base.userLogin.LoginName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("NonAvailableAdjAdaptor.Save.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objAdjScreen = null;
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///
        /// </param>
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Delete(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            AdjusterScreen objAdjScreen = null; 			
            try
            {
                objAdjScreen = new AdjusterScreen(base.userLogin.LoginName, base.userLogin.Password, base.userLogin.objRiskmasterDatabase.DataSourceName, connectionString, base.ClientId, base.userLogin.objUser.NlsCode.ToString(), configKeys, connectionStringKeys);
                p_objXmlOut = objAdjScreen.Delete(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("NonAvailableAdjAdaptor.Delete.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objAdjScreen = null;
            }
        }
        #endregion
    }
}
