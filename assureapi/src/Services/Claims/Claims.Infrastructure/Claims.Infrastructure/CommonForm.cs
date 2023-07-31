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

        //public void ProcessRiskAssesmentData(Claim objClaim)

#pragma warning disable S125 // Sections of code should not be commented out
        //{
        //    if (!string.IsNullOrEmpty(base.GetSysExDataNodeText("PixDiagHist_OriginalDisRiskScore"))
        //                    && (objClaim.Context.InternalSettings.SysSettings.ODGRiskScoreEnable)
        //                    && !string.IsNullOrEmpty(objClaim.Context.InternalSettings.SysSettings.ODGRTWAPIUrl)
        //                    && !string.IsNullOrEmpty(objClaim.Context.InternalSettings.SysSettings.ODGRTAuthToken))
        //    {
        //        string diagnosisCode = base.GetSysExDataNodeText("PixDiagHist_DiagnosisCode");
        //        if (objClaim.Context.InternalSettings.SysSettings.CaseMgmtFlag == -1 && diagnosisCode != string.Empty && diagnosisCode != "0" && objClaim.PrimaryPiEmployee.JobClassCode != 0)//Conversion.ConvertObjToDouble(base.GetSysExDataNodeText("PixDiagHist_OriginalDisRiskScore"), this.ClientId) > 0)
        //        {
        //            bool updateRiskScore = default(bool);
        //            Event objEvent = objClaim.Parent as Event;
        //            string sBirthDate = objClaim.PrimaryPiEmployee.PiEntity.BirthDate;
        //            string entityAge = string.Empty;
        //            if (!string.IsNullOrEmpty(sBirthDate))
        //            {
        //                entityAge = Utilities.CalculateAgeInYears(sBirthDate, objEvent.DateOfEvent);
        //                if (!string.IsNullOrEmpty(entityAge))
        //                {
        //                    entityAge = Conversion.ConvertStrToDouble(entityAge) > -1 ? entityAge : "0";
        //                }
        //            }

        //            string updatedValue = $"{objClaim.FilingStateId}#{objClaim.PrimaryPiEmployee.PiEntity.BirthDate}#{objClaim.PrimaryPiEmployee.JobClassCode}#{objClaim.PrimaryPiEmployee.EmployementCountry}";
        //            int oldState = 0; 
        //            string oldBirthDate = string.Empty; 
        //            int oldJobClass = 0; 
        //            int oldCountry = 0;

        //            if (CommonFunctions.PropertyExists(objClaim.PreviousObjectState, "FilingStateId"))
        //            {
        //                oldState = objClaim.PreviousObjectState.FilingStateId;
        //            }

        //            if (CommonFunctions.PropertyExists(objClaim.PrimaryPiEmployee.PiEntity.PreviousObjectState, "BirthDate"))
        //            {
        //                oldBirthDate = objClaim.PrimaryPiEmployee.PiEntity.PreviousObjectState.BirthDate;
        //            }

        //            if (CommonFunctions.PropertyExists(objClaim.PrimaryPiEmployee.PreviousObjectState, "JobClassCode"))
        //            {
        //                oldJobClass = objClaim.PrimaryPiEmployee.PreviousObjectState.JobClassCode;
        //            }

        //            if (CommonFunctions.PropertyExists(objClaim.PrimaryPiEmployee.PreviousObjectState, "EmployementCountry"))
        //            {
        //                oldCountry = objClaim.PrimaryPiEmployee.PreviousObjectState.EmployementCountry;
        //            }

        //            string oldValue = string.Format("{0}#{1}#{2}#{3}", oldState, oldBirthDate, oldJobClass, oldCountry);
        //            if (!string.IsNullOrEmpty(oldValue) && !string.IsNullOrEmpty(updatedValue) && !oldValue.Equals(updatedValue, StringComparison.InvariantCultureIgnoreCase) && !string.IsNullOrEmpty(diagnosisCode))
        //            {
        //                string diagnosisShortCode = objClaim.Context.LocalCache.GetShortCode(Conversion.ConvertStrToInteger(diagnosisCode));
        //                dynamic objDynamic = new ExpandoObject();
        //                DisabilityTopicFilters oFilters = new DisabilityTopicFilters();
        //                string medicalcodes = diagnosisShortCode;
        //                oFilters.icdType = base.GetSysExDataNodeText("IsICDCode");
        //                if (oFilters.icdType == "ICD10")
        //                {
        //                    foreach (System.Collections.DictionaryEntry objkey in objClaim.PrimaryPiEmployee.DiagnosisListicd10)
        //                    {
        //                        diagnosisShortCode = objClaim.Context.LocalCache.GetShortCode(Conversion.ConvertStrToInteger(objkey.Key.ToString()));
        //                        medicalcodes = medicalcodes + "," + diagnosisShortCode;
        //                    }
        //                }
        //                else if (oFilters.icdType == "ICD9")
        //                {
        //                    foreach (System.Collections.DictionaryEntry objkey in objClaim.PrimaryPiEmployee.DiagnosisList)
        //                    {
        //                        diagnosisShortCode = objClaim.Context.LocalCache.GetShortCode(Conversion.ConvertStrToInteger(objkey.Key.ToString()));
        //                        medicalcodes = medicalcodes + "," + diagnosisShortCode;
        //                    }
        //                }
        //                oFilters.medicalcodes = medicalcodes;
        //                oFilters.state = objClaim.Context.LocalCache.GetStateCode(objClaim.FilingStateId);
        //                oFilters.age = entityAge;
        //                oFilters.jobClassId = objClaim.PrimaryPiEmployee.JobClassCode;
        //                oFilters.jobClassCode = objClaim.Context.LocalCache.GetShortCode(objClaim.PrimaryPiEmployee.JobClassCode);
        //                oFilters.claimLob = objClaim.LineOfBusCode.ToString();
        //                DisabilityTopicsNew oResponse = Helper.ODGRTWRequest(oFilters, base.Adaptor.UserLogin, this.ClientId);
        //                if (oResponse.DisabilityTopicElements.Count > 0)
        //                {
        //                    objDynamic.Score = oResponse.DisabilityTopicElements[0].Score;
        //                }

        //                if (!string.IsNullOrEmpty(base.GetSysExDataNodeText("PixDiagHist_OriginalDisRiskScore")) && !base.GetSysExDataNodeText("PixDiagHist_OriginalDisRiskScore").Equals(Conversion.ConvertObjToStr(objDynamic.Score)))
        //                {
        //                    updateRiskScore = true;
        //                }
        //                if (updateRiskScore)
        //                {
        //                    PiXDiagHist objDiaHist = null;
        //                    object eventObj = new Application.PiXDiagHist();
        //                    string pirowid = objClaim.PrimaryPiEmployee.PiRowId.ToString();
        //                    PiEmployee parentPi = (objClaim.PrimaryPiEmployee as PiEmployee);
        //                    parentPi.PiRowId = objClaim.PrimaryPiEmployee.PiRowId;
        //                    string icdCode = base.GetSysExDataNodeText("IsICDCode");
        //                    if (!string.IsNullOrEmpty(icdCode))
        //                    {
        //                        switch (icdCode)
        //                        {
        //                            case "ICD9":
        //                                {
        //                                    objDiaHist = objClaim.PrimaryPiEmployee.PiXDiagHistList.GetMostRecentlyCommittedPiXDiagHistbyPiRowId(pirowid);
        //                                }
        //                                break;
        //                            case "ICD10":
        //                                {
        //                                    objDiaHist = objClaim.PrimaryPiEmployee.PiXDiagHistList.GetMostRecentlyCommittedPiXDiagHistICD10byPiRowId(pirowid);
        //                                }
        //                                break;
        //                            case "VCODE":
        //                                {
        //                                    objDiaHist = objClaim.PrimaryPiEmployee.PiXDiagHistList.GetMostRecentlyCommittedPiXDiagHistVCodesbyPiRowId(pirowid);
        //                                }
        //                                break;
        //                        }
        //                        objDiaHist.DateChanged = DateTime.Now.ToShortDateString();
        //                        objDiaHist.ChgdByUser = objClaim.Context.RMUser.LoginName;
        //                        if (objClaim.Context.InternalSettings.SysSettings.ODGRiskScoreEnable)
        //                            objDiaHist.DisRiskScore = Convert.ToDouble(objDynamic.Score);
        //                        objDiaHist.PiXDiagrowId = -1;
        //                        parentPi.PiXDiagHistList.Add(objDiaHist);
        //                        parentPi.PiXDiagHistList.DataChanged = true;
        //                        parentPi.PiXDiagHistList.Save();
        //                        MapperAssureClaims.PopulateModelObject(objDiaHist, ref eventObj, base.Adaptor.Factory, base.m_ClassName);
        //                        dynamic PiXDiagHistList = new ExpandoObject();
        //                        dynamic Instance = new ExpandoObject();
        //                        Instance.PixDiagHist = eventObj;
        //                        PiXDiagHistList.Instance = Instance;
        //                        PiXDiagHistList.PixDiagHist = eventObj;
        //                        switch (icdCode)
        //                        {
        //                            case "ICD9":
        //                                {
        //                                    base.ResetSysExData("PixDiagHistList", (object)PiXDiagHistList);
        //                                }
        //                                break;
        //                            case "ICD10":
        //                                {
        //                                    base.ResetSysExData("PixDiagHistICD10List", (object)PiXDiagHistList);
        //                                }
        //                                break;
        //                            case "VCODE":
        //                                {
        //                                    base.ResetSysExData("PixDiagHistVCodesList", (object)PiXDiagHistList);
        //                                }
        //                                break;
        //                        }
        //                        base.ResetSysExData("PixDiagHist_OriginalDisRiskScore", objDiaHist.DisRiskScore);
        //                        base.ResetSysExData("PixDiagHist_DisRiskScore", Conversion.ConvertObjToStr(Math.Round(objDiaHist.DisRiskScore)));
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}

        /// <summary>
        /// Renders the policy list record summary.
        /// </summary>
        /// <param name="claim">The claim.</param>
        internal void RenderPolicyListRecordSummary(Claim claim)
#pragma warning restore S125 // Sections of code should not be commented out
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