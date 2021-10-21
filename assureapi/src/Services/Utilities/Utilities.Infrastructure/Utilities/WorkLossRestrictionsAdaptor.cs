namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Utilities.Infrastructure.Interfaces;
    using Microsoft.Extensions.Configuration;
    using Claims.Security;
    using Claims.Models;

    /// <summary>
    ///  Safeway - Auto Create Work Loss/Restrictions 
    /// </summary>
    public class WorkLossRestrictionsAdaptor : BusinessAdaptorBase, IWorkLossRestrictions
    {
        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public WorkLossRestrictionsAdaptor() { }

        #endregion

        #region Public Methods

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.WorkLossRestrictions.Get() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.WorkLossRestrictions.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            WorkLossRestrictions objClmTyp; 			
            try
            {
                objClmTyp = new WorkLossRestrictions(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin, configJson, ConnectionStringKeys);
                p_objXmlOut = objClmTyp.Get(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("WorkLossRestrictionsAdaptor.Get.Error", clientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
        #endregion
    }
}