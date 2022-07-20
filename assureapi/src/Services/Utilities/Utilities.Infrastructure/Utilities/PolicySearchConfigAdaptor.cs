namespace Utilities.Infrastructure
{
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    ///************************************************************** 
    ///* $File				: PolicySearchConfigAdaptor.cs 
    ///* $Revision			: 1.0.0.0 
    ///* $Creation Date		: 03-13-2014
    ///* $Author			: Pradyumna Singh Shekhawat
    ///***************************************************************	
    /// <summary>
    /// Summary description for PolicySearchConfigAdaptor.
    /// </summary>
    public class PolicySearchConfigAdaptor : BusinessAdaptorBase, IPolicySearchConfigAdaptor
    {
        #region Constructor
        public PolicySearchConfigAdaptor() { }
        #endregion

        #region Public methods

        /// <summary>
        /// Gets Policy Search Configuration settings
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErr"></param>
        /// <returns></returns>
        public bool GetSavedPolicySrchConfig(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            try
            {
                PolicySearchConfig objPolicySearch = new PolicySearchConfig(userLogin.objRiskmasterDatabase.DataSourceId, userLogin.objRiskmasterDatabase.ConnectionString, base.ClientId);//rkaur27
                p_objXmlOut = objPolicySearch.GetPolicySearchConfig();
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("PolicySearchConfigAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// Save Policy Search Configuration settings
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErr"></param>
        /// <returns></returns>
        public bool SavePolicySrchConfig(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            try
            {
                PolicySearchConfig objPolicySearch = new PolicySearchConfig(userLogin.objRiskmasterDatabase.DataSourceId, userLogin.objRiskmasterDatabase.ConnectionString, base.ClientId);//rkaur27
                objPolicySearch.SavePolicySrchConfig(p_objXmlIn);
                return true;
            }

            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("PolicySearchConfigAdaptor.Save.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        #endregion Recent Claim Configuration Header

    }
}