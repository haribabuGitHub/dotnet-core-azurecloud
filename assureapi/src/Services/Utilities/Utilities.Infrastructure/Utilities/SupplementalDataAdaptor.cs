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
    /// This class is used to call the application layer component for RM Utilities which implements the functionality of Supplemental data.
    /// </summary>
    public class SupplementalDataAdaptor : BusinessAdaptorBase,ISupplementalDataAdaptor
    {
        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public SupplementalDataAdaptor() { }

        #endregion

        #region Public Methods

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.SupplementalData.Get() method.		
        /// </summary>
        /// <param name="objXmlIn">Input XML document
        /// </param>
        /// <param name="objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.SupplementalData.xml
        /// <param name="objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Get(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            SupplementalData objSupp = null;
            try
            {
                objSupp = new SupplementalData(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin, configJson, ConnectionStringKeys);
                objXmlOut = objSupp.Get(objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                objErrOut.Add(p_objException, Globalization.GetString("SupplementalDataAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objSupp = null;
            }
        }
        #endregion
    }
}