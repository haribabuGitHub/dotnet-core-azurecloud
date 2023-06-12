// <copyright file="PolicyConfigHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//----------------------------------------------------------------
namespace Utilities.API.Helpers
{
    using System;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Utilities.Application.Models;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// PolicyConfigHelper.
    /// </summary>
    public static class PolicyConfigHelper
    {
        /// <summary>
        /// Get Policy System Setup List.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="policyConfigurationAdaptor">The policyConfigurationAdaptor.</param>
        /// <returns>Policy config.</returns>
        internal static PolicyConfigurationModel GetPolicyConfig(UserLogin objUserLogin, IPolicyConfiguration policyConfigurationAdaptor)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            PolicyConfigurationModel policyConfigurationModelResponse = policyConfigurationAdaptor.GetPolicyConfig(objUserLogin, ref businessAdaptorErrors);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return policyConfigurationModelResponse;
        }

        /// <summary>
        /// Save.
        /// </summary>
        /// <param name="policyConfigurationModel">The policySystemModel.</param>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="policyConfigurationAdaptor">The policyConfigurationAdaptor.</param>
        /// <returns>bool.</returns>
        internal static bool Save(PolicyConfigurationModel policyConfigurationModel, UserLogin objUserLogin, IPolicyConfiguration policyConfigurationAdaptor)
        {
            bool returnStatus;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            returnStatus = policyConfigurationAdaptor.SavePolicyConfig(policyConfigurationModel, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return returnStatus;
        }

        /// <summary>
        /// PostSave.
        /// </summary>
        /// <param name="policyConfigurationModel">The policyConfigurationModel.</param>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="authToken">The authToken.</param>
        internal static void PostSave(PolicyConfigurationModel policyConfigurationModel, UserLogin objUserLogin, string authToken)
        {
            try
            {
                new UtilitiesHelper().ClearSysSettings(objUserLogin.ClientId, objUserLogin.Configuration, authToken, "riskmasterapi/syssettings/clear");
            }
            catch (Exception)
            {
                ApiMessage objApiMessage = new ApiMessage();
                objApiMessage.Message = Globalization.GetString("SysSettings.Delete", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString());
                objApiMessage.Type = MessageType.ERROR;
                policyConfigurationModel.Errors.Add(objApiMessage);
            }
        }
    }
}
