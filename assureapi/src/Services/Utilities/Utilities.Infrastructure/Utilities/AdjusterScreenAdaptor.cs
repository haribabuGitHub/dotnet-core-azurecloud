namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;

    /// <summary>
    /// This class is used to call the application layer component for Custom
    /// which implements the functionality of Adjuster Screen form.
    /// </summary>
    public class AdjusterScreenAdaptor : BusinessAdaptorBase, IAdjusterScreenAdaptor
    {
        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public AdjusterScreenAdaptor() { }

        #endregion

        #region Public Methods

        /// <summary>
        ///		Gets details.
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		
        /// </param>
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            AdjusterScreen objAdjScreen;
            try
            {
                objAdjScreen = new AdjusterScreen(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.objUser.NlsCode.ToString(), userLogin.Configuration, userLogin.ConnectionStrings);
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
                p_objErrOut.Add(p_objException, Globalization.GetString("AdjusterGetError", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        ///	Saves details.
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///	
        /// </param>
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            AdjusterScreen objAdjScreen;
            try
            {
                objAdjScreen = new AdjusterScreen(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.objUser.NlsCode.ToString(), userLogin.Configuration, userLogin.ConnectionStrings);
                p_objXmlOut = objAdjScreen.Save(p_objXmlIn, userLogin.LoginName);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("AdjusterSaveError", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        ///	Deletes details.
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///	
        /// </param>
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Delete(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            AdjusterScreen objAdjScreen;
            try
            {
                objAdjScreen = new AdjusterScreen(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.objUser.NlsCode.ToString(), userLogin.Configuration, userLogin.ConnectionStrings);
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
                p_objErrOut.Add(p_objException, Globalization.GetString("AdjusterDeleteError", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Claims.Application.Custom.AdjusterScreen.ReloadNonAvailPlan() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///
        /// </param>
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>


        public bool ReloadNonAvailPlan(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            AdjusterScreen objAdjScreen;
            try
            {
                objAdjScreen = new AdjusterScreen(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.objUser.NlsCode.ToString(), userLogin.Configuration, userLogin.ConnectionStrings);
                p_objXmlOut = objAdjScreen.ReloadNonAvailPlan(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("AdjusterReloadError", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        #endregion
    }
}

