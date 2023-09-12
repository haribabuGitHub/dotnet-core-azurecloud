using Claims.DataModel;
using Claims.Db;
using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Infrastructure
{

    internal class CommonForm : DataEntryFormBase
    {
        internal CommonForm(FormDataAdaptor fda)
            : base(fda)
        {
        }

        /// <summary>
        /// Determines whether [is reserve attached with claimant] [the specified s connection string].
        /// </summary>
        /// <param name="sConnectionString">The s connection string.</param>
        /// <param name="iClaimId">The i claim identifier.</param>
        /// <param name="iClaimantEid">The i claimant eid.</param>
        /// <returns>
        ///   <c>true</c> if [is reserve attached with claimant] [the specified s connection string]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsReserveAttachedWithClaimant(string sConnectionString, int iClaimId, int iClaimantEid = 0)
        {
            if (iClaimId <= 0)
            {
                return false;
            }

            Dictionary<string, int> objParams = new();
            StringBuilder sb = new();
            sb.Append("SELECT 1 ");
            sb.Append("FROM RESERVE_CURRENT ");
            sb.Append("WHERE CLAIM_ID = ~ClaimId~ ");
            if (iClaimantEid > 0)
            {
                sb.Append("AND CLAIMANT_EID = ~ClaimantEid~ ");
            }

            sb.Append("UNION ");
            sb.Append("SELECT 1 ");
            sb.Append("FROM RSW_WORKSHEETS RW ");
            if (iClaimantEid > 0)
            {
                sb.Append("INNER JOIN CLAIMANT C ON RW.CLAIMANT_ROW_ID = C.CLAIMANT_ROW_ID ");
            }

            sb.Append("WHERE RW.CLAIM_ID = ~ClaimId~ ");
            if (iClaimantEid > 0)
            {
                sb.Append("AND C.CLAIMANT_EID = ~ClaimantEid~ ");
            }

            objParams.Add("ClaimId", iClaimId);
            if (iClaimantEid > 0)
            {
                objParams.Add("ClaimantEid", iClaimantEid);
            }

            object objOutput = DbFactory.ExecuteScalar(sConnectionString, sb.ToString(), objParams);

            bool bOutput = false;
            if (objOutput != null)
            {
                bOutput = Convert.ToInt32(objOutput) > 0;
            }

            return bOutput;
        }
        
        /// <summary>
        /// Renders the policy list record summary.
        /// </summary>
        /// <param name="claim">The claim.</param>
        internal void RenderPolicyListRecordSummary(Claim claim)
        {
            string codeids = string.Empty, formattedpolicylist = string.Empty, displaytext = string.Empty;
            List<int> codes = new();
            using (Policy policy = (Policy)m_fda.Factory.GetDataModelObject("Policy", false))
            {
                foreach (ClaimXPolicy objClaimXPolicy in claim.ClaimPolicyList)
                {
                    if (objClaimXPolicy.PolicyId != 0)
                    {
                        codes.Add(objClaimXPolicy.PolicyId);
                    }

                    policy.MoveTo(objClaimXPolicy.PolicyId);
                    if (policy.PolicySystemId > 0)
                    {
                        displaytext = policy.PolicyName;
                        formattedpolicylist = displaytext != string.Empty
                            ? $"{formattedpolicylist}<Item value= \"{policy.PolicyId}\">{displaytext}</Item>"
                            : $"{formattedpolicylist}<Item value= \"{policy.PolicyId}\">{policy.PolicySymbol}|{policy.PolicyNumber}|{policy.Module}</Item>";
                    }
                    else
                    {
                        formattedpolicylist = $"{formattedpolicylist}<Item value= \"{policy.PolicyId}\">{displaytext}</Item>";
                    }
                }
            }

            if (codes.Count > 0)
            {
                codeids = string.Join(" ", codes);
            }

            base.ResetSysExData("ClaimPolicyList", formattedpolicylist);
            base.ResetSysExData("ClaimPolicyIds", codeids);
        }
    }
}