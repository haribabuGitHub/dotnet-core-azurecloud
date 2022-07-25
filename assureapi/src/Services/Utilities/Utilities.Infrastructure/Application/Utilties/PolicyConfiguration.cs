using Claims.Cache;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using Utilities.Application.Models;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    public class PolicyConfiguration
    {
        private readonly string conectionString;
        private readonly ConnectionStrings connectionStrings;
        private readonly int clientId;
        private readonly IConfiguration configKeys;
        public PolicyConfiguration(UserLogin objUserLogin)
        {
            clientId = objUserLogin.ClientId;
            conectionString = objUserLogin.objRiskmasterDatabase.ConnectionString;
            connectionStrings = objUserLogin.ConnectionStrings;
            configKeys = objUserLogin.Configuration;
        }

        public PolicyConfigurationModel Get()
        {
            string sSQL;
            PolicyConfigurationModel policyConfigurationModel = new PolicyConfigurationModel();

            try
            {
                using LocalCache objLocalCache = new LocalCache(this.conectionString, this.clientId, this.configKeys, this.connectionStrings);
                sSQL = "SELECT PARM_NAME,STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME IN ('USE_POLICY_INTERFACE','FINANCIAL_KEY_FILTER','ALLOW_POLICY_SEARCH','NO_REQ_FLD_POLSEARCH','POLICY_SEARCH_COUNT','USE_CODE_MAPPING','UPLOAD_CHECK_TOTAL','ALLOW_AUTO_LOGIN','Enable_TPA_Access','POLICY_CVG_TYPE','SHOW_MEDIA_VIEW','OPEN_POINT_POLICY')";
                using DataSet objDataset = DbFactory.GetDataSet(this.conectionString, sSQL, this.clientId);
                if (objDataset.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < objDataset.Tables[0].Rows.Count; i++)
                    {
                        string parmName = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["PARM_NAME"]);
                        switch (parmName)
                        {
                            case "USE_POLICY_INTERFACE":
                                policyConfigurationModel.UsePolicyInterface = Conversion.ConvertObjToBool(objDataset.Tables[0].Rows[i]["STR_PARM_VALUE"], this.clientId);
                                break;
                            case "FINANCIAL_KEY_FILTER":
                                policyConfigurationModel.IsFinancialkeyPolicyType = Conversion.ConvertObjToBool(objDataset.Tables[0].Rows[i]["STR_PARM_VALUE"], this.clientId);
                                break;
                            case "ALLOW_POLICY_SEARCH":
                                policyConfigurationModel.AllowPolicySearch = Conversion.ConvertObjToBool(objDataset.Tables[0].Rows[i]["STR_PARM_VALUE"], this.clientId);
                                break;
                            case "NO_REQ_FLD_POLSEARCH":
                                policyConfigurationModel.NoReqFieldsForPolicySearch = Conversion.ConvertObjToBool(objDataset.Tables[0].Rows[i]["STR_PARM_VALUE"], this.clientId);
                                break;
                            case "POLICY_SEARCH_COUNT":
                                policyConfigurationModel.PolicySearchCount = Conversion.ConvertObjToInt(objDataset.Tables[0].Rows[i]["STR_PARM_VALUE"], this.clientId);
                                break;
                            case "USE_CODE_MAPPING":
                                policyConfigurationModel.UseCodeMapping = Conversion.ConvertObjToBool(objDataset.Tables[0].Rows[i]["STR_PARM_VALUE"], this.clientId);
                                break;
                            case "ALLOW_AUTO_LOGIN":
                                policyConfigurationModel.AllowAutoLogin = Conversion.ConvertObjToBool(objDataset.Tables[0].Rows[i]["STR_PARM_VALUE"], this.clientId);
                                break;
                            case "Enable_TPA_Access":
                                policyConfigurationModel.EnableTPAAccess = Conversion.ConvertObjToBool(objDataset.Tables[0].Rows[i]["STR_PARM_VALUE"], this.clientId);
                                break;
                            case "POLICY_CVG_TYPE":
                                policyConfigurationModel.SearchExternalPolicy = Conversion.ConvertObjToInt(objDataset.Tables[0].Rows[i]["STR_PARM_VALUE"], this.clientId);
                                break;
                            case "SHOW_MEDIA_VIEW":
                                policyConfigurationModel.ShowMediaViewButton = Conversion.ConvertObjToBool(objDataset.Tables[0].Rows[i]["STR_PARM_VALUE"], this.clientId);
                                break;
                            case "OPEN_POINT_POLICY":
                                policyConfigurationModel.OpenPointPolicy = Conversion.ConvertObjToBool(objDataset.Tables[0].Rows[i]["STR_PARM_VALUE"], this.clientId);
                                break;
                            case "UPLOAD_CHECK_TOTAL":
                                policyConfigurationModel.UploadCheckTotal = Conversion.ConvertObjToBool(objDataset.Tables[0].Rows[i]["STR_PARM_VALUE"], this.clientId);
                                break;
                            default:
                                break;
                        }
                    }

                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException("Error PolicyConfiguration in Get", p_objEx);
            }

            return policyConfigurationModel;
        }

        public bool SavePolicyConfiguration(PolicyConfigurationModel policyConfigurationModel)
        {
            try
            {
                DbConnection objCon;
                string sSQL;

                string allowPolicySearch = policyConfigurationModel.AllowPolicySearch ? "-1" :"0";
                string noReqFieldsForPolicySearch = policyConfigurationModel.NoReqFieldsForPolicySearch ? "-1" : "0";
                string useCodeMapping = policyConfigurationModel.UseCodeMapping ? "-1" : "0";
                string uploadCheckTotal = policyConfigurationModel.UploadCheckTotal ? "-1" : "0";
                string allowAutoLogin = policyConfigurationModel.AllowAutoLogin ? "-1" : "0";
                string enableTPAAccess = policyConfigurationModel.EnableTPAAccess ? "-1" : "0";
                string showMediaViewButton = policyConfigurationModel.ShowMediaViewButton ? "-1" : "0";
                string openPointPolicy = policyConfigurationModel.OpenPointPolicy ? "-1" : "0";

                using (objCon = DbFactory.GetDbConnection(this.conectionString))
                {
                    objCon.Open();

                    sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '" + allowPolicySearch + "' WHERE PARM_NAME = 'ALLOW_POLICY_SEARCH'";
                    objCon.ExecuteNonQuery(sSQL);

                    sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '" + noReqFieldsForPolicySearch + "'  WHERE PARM_NAME = 'NO_REQ_FLD_POLSEARCH'";
                    objCon.ExecuteNonQuery(sSQL);

                    sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '" + policyConfigurationModel.PolicySearchCount + "'  WHERE PARM_NAME = 'POLICY_SEARCH_COUNT'";
                    objCon.ExecuteNonQuery(sSQL);

                    sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '" + useCodeMapping + "'  WHERE PARM_NAME = 'USE_CODE_MAPPING'";
                    objCon.ExecuteNonQuery(sSQL);

                    sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '" + uploadCheckTotal + "'  WHERE PARM_NAME = 'UPLOAD_CHECK_TOTAL'";
                    objCon.ExecuteNonQuery(sSQL);

                    sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '" + allowAutoLogin + "'  WHERE PARM_NAME = 'ALLOW_AUTO_LOGIN'";
                    objCon.ExecuteNonQuery(sSQL);

                    sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '" + enableTPAAccess + "'  WHERE PARM_NAME = 'Enable_TPA_Access'";
                    objCon.ExecuteNonQuery(sSQL);

                    sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '" + policyConfigurationModel.SearchExternalPolicy + "'  WHERE PARM_NAME = 'POLICY_CVG_TYPE'";
                    objCon.ExecuteNonQuery(sSQL);

                    sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '" + showMediaViewButton + "'  WHERE PARM_NAME = 'SHOW_MEDIA_VIEW'";
                    objCon.ExecuteNonQuery(sSQL);

                    sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '" + openPointPolicy + "'  WHERE PARM_NAME = 'OPEN_POINT_POLICY'";
                    objCon.ExecuteNonQuery(sSQL);
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException("Error in SavePolicyConfiguration", p_objEx);
            }
            return true;
        }
    }
}