namespace Claims.Shared.PolicyInterface
{
    using Claims.BusinessRule.DataModel;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Common.RuleEngineHelper;
    using Claims.DataModel;
    using Claims.Db;
    using Claims.Security;
    using Claims.Settings;

    using System.Text;

    public class ValidatePolicy
    {
        private readonly string connectString;
        private readonly string userName;
        private readonly string dsnName;
        private readonly int clientId;
        private readonly UserLogin userLogin;

        public ValidatePolicy(UserLogin userLogin)
        {
            userName = userLogin.LoginName;
            dsnName = userLogin.objRiskmasterDatabase.DataSourceName;
            connectString = userLogin.objRiskmasterDatabase.ConnectionString;
            clientId = userLogin.ClientId;
            this.userLogin = userLogin;
        }

        public bool GetPolicyTriggerClaimFlag(int p_sPolicyId)
        {
            string empty = string.Empty;
            bool result = false;
            empty = "SELECT TRIGGER_CLAIM_FLAG FROM POLICY WHERE POLICY_ID = " + p_sPolicyId;
            using DbReader dbReader = DbFactory.GetDbReader(connectString, empty);
            if (dbReader.Read())
            {
                result = Conversion.ConvertObjToBool(dbReader.GetValue(0), clientId);
            }

            return result;
        }

        public DbReader PolicyValidation(string p_sPolicyId, string p_sEventDate, string p_sClaimDate, string p_sClaimCurrencyCode, string p_sPolicyLobCode, string p_sClaimID = "0")
        {
            StringBuilder stringBuilder = new StringBuilder();
            SysSettings sysSettings = new SysSettings(connectString, clientId, this.userLogin.Configuration, this.userLogin.ConnectionStrings);
            using LocalCache localCache = new LocalCache(connectString, clientId, this.userLogin.Configuration, this.userLogin.ConnectionStrings);
            stringBuilder.Append("SELECT POLICY_NAME,POLICY_ID,POLICY.POLICY_SYSTEM_ID, POLICY.CURRENCY_CODE AS PolicyCurrency  FROM POLICY");
            stringBuilder.Append(" WHERE ((POLICY.POLICY_STATUS_CODE IN (" + localCache.GetCodeId("I", "POLICY_STATUS") + "," + localCache.GetCodeId("E", "POLICY_STATUS") + "))");
            stringBuilder.Append(" OR (POLICY.POLICY_STATUS_CODE = " + localCache.GetCodeId("C", "POLICY_STATUS") + " ");
            if (!string.IsNullOrEmpty(p_sClaimDate))
            {
                stringBuilder.Append("  AND POLICY.CANCEL_DATE > '" + p_sClaimDate + "'");
            }

            stringBuilder.Append("  AND POLICY.TRIGGER_CLAIM_FLAG <> 0)");
            stringBuilder.Append(" OR (POLICY.POLICY_STATUS_CODE = " + localCache.GetCodeId("C", "POLICY_STATUS"));
            if (!string.IsNullOrEmpty(p_sEventDate))
            {
                stringBuilder.Append("  AND POLICY.CANCEL_DATE > '" + p_sEventDate + "'");
            }

            stringBuilder.Append(" AND POLICY.TRIGGER_CLAIM_FLAG = 0))");
            stringBuilder.Append(" AND ((POLICY.TRIGGER_CLAIM_FLAG = 0)");
            stringBuilder.Append(" OR (POLICY.TRIGGER_CLAIM_FLAG <> 0))");
            stringBuilder.Append(" AND POLICY.PRIMARY_POLICY_FLG <>0");
            if (Conversion.ConvertStrToBool(sysSettings.UseMultiCurrency.ToString()))
            {
                if (p_sClaimID != "0")
                {
                    stringBuilder.Append(" AND( EXISTS(SELECT NULL FROM POLICY P INNER JOIN  CLAIM_X_POLICY CXP ON P.POLICY_ID=CXP.POLICY_ID WHERE CXP.CLAIM_ID=");
                    stringBuilder.Append(p_sClaimID);
                    stringBuilder.Append(" AND P.CURRENCY_CODE= (SELECT CURRENCY_CODE FROM POLICY WHERE POLICY_ID=");
                    stringBuilder.Append(p_sPolicyId);
                    stringBuilder.Append(")) OR ( NOT EXISTS(SELECT NULL FROM CLAIM_X_POLICY CXP WHERE CXP.CLAIM_ID=");
                    stringBuilder.Append(p_sClaimID);
                    stringBuilder.Append(")))");                    
                }
                else
                {
                    stringBuilder.Append(" AND EXISTS(SELECT NULL FROM POLICY WHERE POLICY_ID IN (");
                    stringBuilder.Append(p_sPolicyId);
                    stringBuilder.Append(") HAVING COUNT(DISTINCT(CURRENCY_CODE)) = 1)");
                }
            }
            else
            {
                stringBuilder.Append(" AND  POLICY.CURRENCY_CODE IN (0,");
                stringBuilder.Append(sysSettings.BaseCurrencyType);
                stringBuilder.Append(')');
            }

            stringBuilder.Append(" AND POLICY.POLICY_ID IN(" + p_sPolicyId + ")");
            stringBuilder.Append(" AND POLICY.POLICY_LOB_CODE in (0," + p_sPolicyLobCode + ")");
            DbReader result = DbFactory.GetDbReader(connectString, stringBuilder.ToString());

            return result;
        }

        public bool PolicyValidationForScript(int p_sPolicyId, string p_sEventDate, string p_sClaimDate, string p_sClaimCurrencyCode, int p_sPolicyLobCode, ref string p_sPolicyName, string p_sClaimID = "0")
        {
            RuleEngineForPolicyValidation ruleEngineForPolicyValidation = new RuleEngineForPolicyValidation(userName, dsnName, clientId, userLogin.Configuration, userLogin.ConnectionStrings);
            using DataModelFactory dataModelFactory = new DataModelFactory(userLogin, clientId);
            Policy policy = (Policy)dataModelFactory.GetDataModelObject("Policy", isLocked: false);
            policy.MoveTo(p_sPolicyId);
            p_sPolicyName = policy.PolicyName;
            ClaimModel claimModel = new ClaimModel();
            claimModel.ClaimDate = p_sClaimDate;
            claimModel.EventDate = p_sEventDate;
            claimModel.ClaimPolicyLOB = dataModelFactory.Context.LocalCache.GetShortCode(p_sPolicyLobCode);
            PolicyModel policyModel = new PolicyModel();
            policyModel.CancelDate = policy.CancelDate;
            policyModel.PolicyStatusCode = dataModelFactory.Context.LocalCache.GetShortCode(policy.PolicyStatusCode);
            policyModel.TriggerClaimFlag = policy.TriggerClaimFlag;
            policyModel.PrimaryPolicyFlg = policy.PrimaryPolicyFlg;
            policyModel.PolicyLOB = dataModelFactory.Context.LocalCache.GetShortCode(policy.PolicyLOB);
            PolicyValidationModel policyValidationModel = new PolicyValidationModel
            {
                ClaimModel = claimModel,
                PolicyModel = policyModel,
            };
            bool result = ruleEngineForPolicyValidation.PolicyValidation(policyValidationModel);

            return result;
        }

        /// <summary>
        /// Gets the policy number.
        /// </summary>
        /// <param name="p_sPolicyId">The p s policy identifier.</param>
        /// <returns></returns>
        public string GetPolicyNumber(int p_sPolicyId)
        {
            string result = string.Empty;
            string query = $"SELECT POLICY_NUMBER FROM POLICY WHERE POLICY_ID = {p_sPolicyId}";
            using DbReader dbReader = DbFactory.GetDbReader(connectString, query);
            if (dbReader.Read())
            {
                result = dbReader.GetString("POLICY_NUMBER");
            }

            return result;
        }
    }
}
