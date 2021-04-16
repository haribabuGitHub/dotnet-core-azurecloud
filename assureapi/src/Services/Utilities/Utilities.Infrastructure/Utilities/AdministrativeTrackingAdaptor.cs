namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;

    /// <summary>
    /// This class is used to call the application layer component for RM Utilities which implements the functionality of Administrative Tracking.
    /// </summary>
    public class AdministrativeTrackingAdaptor : BusinessAdaptorBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AdministrativeTrackingAdaptor"/> class.
        /// </summary>
        public AdministrativeTrackingAdaptor() { }

        #region Public Methods

        /// <summary>
        /// This method is a wrapper to Utilities.Infrastructure.UtilitiesAdaptor.AdministrativeTracking.Get() method.
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        /// The structure of the output XML document would be as in  in Utilities.Infrastructure.UtilitiesAdaptor.AdministrativeTracking.xml.
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>
        /// <returns>True/False for success or failure of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            AdministrativeTracking objAdmTrack = null;
            try
            {
                objAdmTrack = new AdministrativeTracking(connectionString, base.ClientId, base.userLogin, configKeys, connectionStringKeys);
                p_objXmlOut = objAdmTrack.Get(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("AdministrativeTrackingAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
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