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

    public class ClaimLetterAdaptor : BusinessAdaptorBase, IClaimLetterSetup
    {
        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public ClaimLetterAdaptor() { }

        #endregion

        #region Public Methods
        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.ClaimLetter.Get() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.ClaimLetter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>

        public bool Get(ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            ClaimLetter objSys = null;
            try
            {
                objSys = new ClaimLetter(p_sConnString: userLogin.objRiskmasterDatabase.ConnectionString, clientId, configJson, ConnectionStringKeys);
                p_objXmlOut = objSys.GetClaimLetter();
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("ClaimLetterAdaptor.Get.Error", clientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objSys = null;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.ClaimLetter.Save() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.ClaimLetter.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>

        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            ClaimLetter objSys = null;
            try
            {

                objSys = new ClaimLetter(p_sConnString: userLogin.objRiskmasterDatabase.ConnectionString, clientId, configJson, connectionStringKeys);
                p_objXmlOut = objSys.Save(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("ClaimLetterAdaptor.Save.Error", clientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objSys = null;
            }
        }

        #endregion
    }

}