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

    /// <summary>
    /// This class is used to call the application layer component for RM Utilities which implements the functionality of Administrative Tracking.
    /// </summary>
    public class AdministrativeTrackingAdaptor : BusinessAdaptorBase,IAdministrativeTrackingAdaptor
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AdministrativeTrackingAdaptor"/> class.
        /// </summary>
        public AdministrativeTrackingAdaptor() { }

        #region Public Methods

        /// <summary>
        /// This method is a wrapper to Utilities.Infrastructure.UtilitiesAdaptor.AdministrativeTracking.Get() method.
        /// </summary>
        /// <param name="objXmlIn">Input XML document
        /// </param>
        /// <param name="objXmlOut">XML containing the results
        /// The structure of the output XML document would be as in  in Utilities.Infrastructure.UtilitiesAdaptor.AdministrativeTracking.xml.
        /// <param name="objErrOut">Collection of Errors/Messages</param>
        /// <returns>True/False for success or failure of the function</returns>
        public bool Get(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            AdministrativeTracking objAdmTrack = null;
            try
            {
                objAdmTrack = new AdministrativeTracking(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin, configJson, ConnectionStringKeys);
                objXmlOut = objAdmTrack.Get(objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                objErrOut.Add(p_objException, Globalization.GetString("AdministrativeTrackingAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objAdmTrack = null;
            }
        }
        #endregion
    }
}