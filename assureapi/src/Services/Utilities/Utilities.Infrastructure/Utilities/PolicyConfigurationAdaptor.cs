

namespace Utilities.Infrastructure
{
    using System;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;

    public class PolicyConfigurationAdaptor : BusinessAdaptorBase, IPolicyConfiguration
    {
        public PolicyConfigurationModel GetPolicyConfig(UserLogin userLogin, ref BusinessAdaptorErrors p_objErrOut)
        {
            PolicyConfigurationModel policyConfigurationModel=new PolicyConfigurationModel();
            try
            {
               
                PolicyConfiguration policyConfiguration = new PolicyConfiguration(userLogin);
                policyConfigurationModel = policyConfiguration.Get();
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
               
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("PolicyConfigurationAdaptor.save.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
               
            }
            return policyConfigurationModel;
        }

        public bool SavePolicyConfig(PolicyConfigurationModel policyConfigurationModel, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            try
            {
                PolicyConfiguration policyConfiguration = new PolicyConfiguration(userLogin);
                policyConfiguration.SavePolicyConfiguration(policyConfigurationModel);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("PolicyConfigurationAdaptor.save.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }


        }
    }
}
