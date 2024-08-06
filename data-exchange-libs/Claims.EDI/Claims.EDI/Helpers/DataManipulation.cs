using Claims.Cache;
using Claims.Common;
using Claims.Db;
using Claims.EDI.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.EDI.Helpers
{
    public class DataManipulation(string ConnectionString, LocalCache objCache, int clientId)
    {
        private readonly LocalCache _objCache = objCache;
        private readonly string ConnectionString = ConnectionString;
        private readonly int ClientId = clientId;

        public object ParentChildManipulations(Dictionary<string, dynamic> InputParams, List<string> ErrorList)
        {

            InputParams.TryGetValue("parentObj", out dynamic parentObj);
            InputParams.TryGetValue("childObj", out dynamic childObj);

            parentObj.MaintenanceTypeCodeDate = DateTime.Now.ToString("yyyyMMdd");

            int empLevel = 0;

            EntityModel EntityDetails = new EntityModel();

            string sql = "SELECT PRINT_CLAIM_ADMIN,CLMADMIN_ORG_LEVEL,DEF_CLAM_ADMIN_EID,CLAIMADMIN_TPA_EID,EMPLOYER_LEVEL FROM FROI_OPTIONS WHERE JURIS_ROW_ID = -1 AND SELECTED_EID = -1";


            using (DbReader objReader = DbFactory.ExecuteReader(ConnectionString, sql.ToString()))
            {
                while (objReader.Read())
                {
                    switch (objReader.GetInt("PRINT_CLAIM_ADMIN"))
                    {
                        case 2:
                            GetOrgDetails(objReader.GetInt("CLMADMIN_ORG_LEVEL").ToString(), ref EntityDetails, parentObj["Department_cid"].ToString());
                            break;
                        case 3:
                            // it means Current Adjuster
                            if (Conversion.ConvertObjToBool(parentObj["CurrentAdjuster?"]))
                            {
                                parentObj.ClaimAdministratorCity = parentObj.AdjusterCity;
                                parentObj.ClaimAdministratorStateCode = parentObj.AdjusterState;
                                parentObj.ClaimAdministratorPostalCode = parentObj.AdjusterZip;
                                //TODO for adjuster need to fill child objects.May be get from search API
                            }
                            else
                                ErrorList.Add("No Current Adjuster");
                            break;
                        case 4:
                            GetEntityDetails(objReader.GetInt("DEF_CLAM_ADMIN_EID"), ref EntityDetails);
                            break;
                        case 5:
                            GetEntityDetails(objReader.GetInt("CLAIMADMIN_TPA_EID"), ref EntityDetails);
                            break;
                        default:
                            ErrorList.Add("Did not selected Anything");
                            break;
                    }

                    empLevel = objReader.GetInt("EMPLOYER_LEVEL");

                    //Claim Administrator Values
                    parentObj["ClaimAdministratorCity"] = EntityDetails.City;
                    parentObj["ClaimAdministratorStateCode"] = EntityDetails.State;
                    parentObj["ClaimAdministratorPostalCode"] = EntityDetails.Zip;
                    childObj["ClaimAdministratorFEIN"] = EntityDetails.TaxId;
                    childObj["ClaimAdministratorName"] = string.Concat(EntityDetails.FirstName, ' ', EntityDetails.LastName);
                    childObj["ClaimAdministratorPrimaryAddress"] = EntityDetails.Addr1;
                    childObj["ClaimAdministratorSecondaryAddress"] = EntityDetails.Addr2;
                    childObj["ClaimAdministratorCountryCode"] = EntityDetails.Country;

                }
            }

            // Employer Values
            GetOrgDetails(empLevel.ToString(), ref EntityDetails, parentObj["EmployeeDepartment_cid"].ToString());
            parentObj["EmployerPhysicalCity"] = EntityDetails.City;
            parentObj["EmployerPhysicalStateCode"] = EntityDetails.State;
            parentObj["EmployerPhysicalPostalCode"] = EntityDetails.Zip;
            parentObj["EmployerFEIN"] = EntityDetails.TaxId;
            parentObj["IndustryCode"] = EntityDetails.NaicsCode;
            childObj["EmployerName"] = EntityDetails.LastName;
            childObj["EmployerPhysicalPrimaryAddress"] = EntityDetails.Addr1;
            childObj["EmployerPhysicalSecondaryAddress"] = EntityDetails.Addr2;
            childObj["EmployerPhysicalCountryCode"] = EntityDetails.Country;
            childObj["EmployerContactBusinessPhoneNumber"] = EntityDetails.Phone1;
            childObj["EmployerContactName"] = EntityDetails.Contact;
            childObj["EmployerMailingCity"] = EntityDetails.City;
            childObj["EmployerMailingCountryCode"] = EntityDetails.Country;
            childObj["EmployerMailingPostalCode"] = EntityDetails.Zip;
            childObj["EmployerMailingPrimaryAddress"] = EntityDetails.Addr1;
            childObj["EmployerMailingSecondaryAddress"] = EntityDetails.Addr2;
            childObj["EmployerMailingStateCode"] = EntityDetails.State;

            EmployeeDetailsManipulation(childObj);
            InsurerDetails(parentObj, childObj);
            GetEmployeeWorkingDays(parentObj);
            WorkDaysScheduledCode(parentObj); //for release 3.1
            InitialLatestRTWDetails(parentObj, childObj); //Relese 3.1
            GetWorkLossDates(parentObj);
            PISuppDetals(parentObj, childObj);// Release 3.1
            DisabilityLastWorkDay(parentObj, childObj);// Release 3.1
            DenialReasonCode(childObj);
            DescriptionNarratives(childObj);
            ManagedCareDetails(parentObj, childObj);
            GetWitnessDetails(parentObj, childObj);
            GetCancelElementDetails(childObj);
            return parentObj;
        }

        public void EmployeeDetailsManipulation(JObject childObj)
        {
            if (!string.IsNullOrEmpty(childObj["EmployeeIDTypeQualifier"].ToString()))
            {
                switch (childObj["EmployeeIDTypeQualifier"].ToString().Substring(0, 1))
                {
                    case "S":
                        childObj["EmployeeID"] = childObj["ClaimantSSN"].ToString();
                        break;
                    case "P":
                        childObj["EmployeeID"] = childObj["EmpPassport"].ToString();
                        break;
                    case "E":
                        childObj["EmployeeID"] = childObj["EmpVisa"].ToString();
                        break;
                    case "G":
                        childObj["EmployeeID"] = childObj["EmpGreenCard"].ToString();
                        break;
                    case "A":
                        childObj["EmployeeID"] = childObj["EmployeeSecurityID"].ToString();
                        break;
                }
            }

            childObj["EmployeePhoneNumber"] = !string.IsNullOrEmpty(childObj["ClaimantPhone2"].ToString()) ? childObj["ClaimantPhone2"] : childObj["ClaimantPhone1"];
        }

        private static void GetEmployeeWorkingDays(JObject parentObj)
        {
            parentObj["NumberofDaysWorkedPerWeek"] = Common.ConvertYesNotoInt(parentObj["WorkSunFlag"]) + Common.ConvertYesNotoInt(parentObj["WorkMonFlag"]) + Common.ConvertYesNotoInt(parentObj["WorkTueFlag"]) + Common.ConvertYesNotoInt(parentObj["WorkWedFlag"]) + Common.ConvertYesNotoInt(parentObj["WorkThuFlag"]) + Common.ConvertYesNotoInt(parentObj["WorkSatFlag"]) + Common.ConvertYesNotoInt(parentObj["WorkSunFlag"]);
        }

        private static void WorkDaysScheduledCode(JObject parentObj)
        {
            int[] workDays = [Common.ConvertYesNotoInt(parentObj["WorkSunFlag"]), Common.ConvertYesNotoInt(parentObj["WorkMonFlag"]), Common.ConvertYesNotoInt(parentObj["WorkTueFlag"]), Common.ConvertYesNotoInt(parentObj["WorkWedFlag"]), Common.ConvertYesNotoInt(parentObj["WorkThuFlag"]), Common.ConvertYesNotoInt(parentObj["WorkSatFlag"]), Common.ConvertYesNotoInt(parentObj["WorkSunFlag"])];
            StringBuilder workCode = new StringBuilder();
            foreach (int i in workDays)
            {
                workCode.Append(i == 1 ? 'S' : 'N');
            }
            parentObj["WorkDaysScheduledCode"] = workCode.ToString();
        }

        private void GetWorkLossDates(JObject parentObj)
        {
            string sql = string.Format(@"SELECT TOP 1 DISABILITY_DATE, DATE_RETURNED, DATE_LAST_WORKED FROM PI_X_WORK_LOSS WHERE PI_ROW_ID = '{0}' and DATE_LAST_WORKED > '18991231' ORDER BY DATE_LAST_WORKED ASC", GetPiRowId(parentObj["pid"].ToString()));
            string intialDiabilityDate = string.Empty;
            using DbReader objReader = DbFactory.ExecuteReader(ConnectionString, sql);
            if (objReader.Read())
            {
                parentObj["InitialReturntoWorkDate"] = objReader.GetString("DATE_RETURNED");
                intialDiabilityDate = objReader.GetString("DISABILITY_DATE");
                parentObj["InitialDateLastDayWorked"] = objReader.GetString("DATE_LAST_WORKED");
            }

            if (string.IsNullOrEmpty(intialDiabilityDate) || Conversion.ConvertStrToInteger(intialDiabilityDate) < Conversion.ConvertObjToInt(parentObj["ClaimSuppDN0056"], ClientId))
            {
                parentObj["InitialDateDisabilityBegan"] = parentObj["ClaimSuppDN0056"];
            }
            else if (string.IsNullOrEmpty(parentObj["ClaimSuppDN0056"].ToString()))
            {
                parentObj["InitialDateDisabilityBegan"] = intialDiabilityDate;
            }
        }

        private void InitialLatestRTWDetails(JObject parentObj, JObject childObj)
        {
            using DbReader objReader = DbFactory.ExecuteReader(ConnectionString, RTWDetailsSql("ASC", parentObj["pid"].ToString()));
            if (objReader.Read())
            {
                childObj["InitialRTWTypeCode"] = _objCache.GetShortCode(objReader.GetInt("RTW_TYPE_CODE"));
                childObj["InitialRTWPhyResInd"] = _objCache.GetShortCode(objReader.GetInt("RTW_PHY_RESTRICT_IND"));
                childObj["InitialRTWSameEmplrInd"] = _objCache.GetShortCode(objReader.GetInt("RTW_SAME"));
            }

            using DbReader objReader2 = DbFactory.ExecuteReader(ConnectionString, RTWDetailsSql("DESC", parentObj["pid"].ToString()));
            if (objReader2.Read())
            {
                childObj["LatestRTWTypeCode"] = _objCache.GetShortCode(objReader2.GetInt("RTW_TYPE_CODE"));
                childObj["LatestRTWPhyResInd"] = _objCache.GetShortCode(objReader2.GetInt("RTW_PHY_RESTRICT_IND"));
                childObj["LatestRTWSameEmplrInd"] = _objCache.GetShortCode(objReader2.GetInt("RTW_SAME"));
            }
        }

        private string RTWDetailsSql(string Indicator, string claimId)
        {
            string sql = string.Format(@"SELECT TOP 1 PI_X_WRKLOSS_SUPP.RTW_TYPE_CODE, PI_X_WRKLOSS_SUPP.RTW_PHY_RESTRICT_IND, PI_X_WRKLOSS_SUPP.RTW_SAME FROM PI_X_WORK_LOSS, PI_X_WRKLOSS_SUPP WHERE  PI_X_WORK_LOSS.PI_WL_ROW_ID = PI_X_WRKLOSS_SUPP.PI_WL_ROW_ID AND PI_X_WORK_LOSS.PI_ROW_ID = '{0}' ORDER BY PI_X_WORK_LOSS.DATE_LAST_WORKED {1}", GetPiRowId(claimId), Indicator);
            return sql;
        }

        private void PISuppDetals(JObject parentObj, JObject childObj)
        {
            string sql = string.Format(@"SELECT EDI_WORK_WEEK_TYPE_CODE,INJ_SEV_TYPE_CODE FROM PI_SUPP WHERE PI_ROW_ID = (SELECT TOP 1 PI_ROW_ID FROM PERSON_INVOLVED WHERE PI_EID = (SELECT CLAIMANT_EID FROM CLAIMANT WHERE CLAIM_ID = '{0}') AND EVENT_ID = (SELECT EVENT_ID FROM CLAIM WHERE CLAIM_ID = '{0}') AND PARENT_TABLE_NAME = 'EVENT' ORDER BY PERSON_INVOLVED.PI_ROW_ID DESC)", parentObj["pid"].ToString());
            using DbReader objReader = DbFactory.ExecuteReader(ConnectionString, RTWDetailsSql("DESC", parentObj["pid"].ToString()));
            if (objReader.Read())
            {
                childObj["WorkWeekTypeCode"] = _objCache.GetShortCode(objReader.GetInt("EDI_WORK_WEEK_TYPE_CODE"));
                childObj["InjurySeverityTypeCode"] = _objCache.GetShortCode(objReader.GetInt("INJ_SEV_TYPE_CODE"));
            }
        }

        private void DisabilityLastWorkDay(JObject parentObj, JObject childObj)
        {
            string sql = string.Format(@"SELECT DATE_LAST_WORKED,DISABILITY_DATE FROM PI_X_WORK_LOSS WHERE PI_ROW_ID = '{0}' ORDER BY DISABILITY_DATE DESC", GetPiRowId(parentObj["pid"].ToString()));
            using DbReader objReader = DbFactory.ExecuteReader(ConnectionString, sql);
            if (objReader.Read())
            {
                childObj["LastDayWrkd"] = objReader.GetString("DATE_LAST_WORKED");
                childObj["CurrentDateDisBgn"] = objReader.GetString("DISABILITY_DATE");
            }
        }

        private void InsurerDetails(JObject parentObj, JObject childObj)
        {
            if (childObj["PolicyId"] != null)
            {
                string insurerSql = string.Format(@"SELECT ENTITY.LAST_NAME, ENTITY.TAX_ID, ENTITY_SUPP.INSRUR_TYP FROM ENTITY INNER JOIN ENTITY_SUPP ON ENTITY_SUPP.ENTITY_ID = ENTITY.ENTITY_ID WHERE ENTITY.ENTITY_ID = (SELECT INSURER_EID FROM POLICY WHERE POLICY_ID = {0})", childObj["PolicyId"].ToString());
                using DbReader objReader = DbFactory.ExecuteReader(ConnectionString, insurerSql.ToString());
                while (objReader.Read())
                {
                    childObj["InsurerName"] = objReader.GetString("LAST_NAME");
                    childObj["InsurerTypeCode"] = _objCache.GetShortCode(objReader.GetInt("INSRUR_TYP"));
                    parentObj["InsurerFEIN"] = objReader.GetString("TAX_ID");
                }
            }
        }

        private static void DenialReasonCode(JObject childObj)
        {
            int ReasonCodeCount = 0;
            childObj["FullDenialReasonCodes"] = Common.GetVariableCodeValueandCount(childObj["EdiDenialReason1"], ref ReasonCodeCount) + Common.GetVariableCodeValueandCount(childObj["EdiDenialReason2"], ref ReasonCodeCount) + Common.GetVariableCodeValueandCount(childObj["EdiDenialReason3"], ref ReasonCodeCount) + Common.GetVariableCodeValueandCount(childObj["EdiDenialReason4"], ref ReasonCodeCount) + Common.GetVariableCodeValueandCount(childObj["EdiDenialReason5"], ref ReasonCodeCount);
            childObj["FullDenialReasonCount"] = ReasonCodeCount;
        }

        private static void DescriptionNarratives(JObject childObj)
        {
            int ReasonCodeCount = 0;
            childObj["DenialReasonsNarratives"] = Common.GetVariableTextValueandCount(childObj["DenialDescription"], ref ReasonCodeCount, 50);
            
            childObj["DenialReasonsNarrativesCount"] = ReasonCodeCount;

            ReasonCodeCount = 0;
            childObj["InjuryDescriptionNarrative"] = Common.GetVariableTextValueandCount(childObj["DenialDescription"], ref ReasonCodeCount, 50);

            childObj["AccidentInjuryDescriptionNarrativesCount"] = ReasonCodeCount;
        }

        private void ManagedCareDetails(JObject parentObj, JObject childObj)
        {
            int count = 0;
            
            if (childObj["McoEntity"] != null )
            {
                EntityModel EntityDetails = new EntityModel();
                string sql = string.Format(@"SELECT MCO_EID FROM CLAIM WHERE CLAIM_ID = {0}", parentObj["pid"].ToString());
                using DbReader objReader = DbFactory.ExecuteReader(ConnectionString, sql.ToString());
                while (objReader.Read())
                {
                    StringBuilder sb = new();
                    if(objReader.GetInt("MCO_EID") != 0)
                    {
                        GetEntityDetails(objReader.GetInt("MCO_EID"), ref EntityDetails);
                        count++;
                        sb.Append(Common.GetVariableCodeValue(childObj["MCOCode"]));
                        sb.Append(Common.SetValueBasedonLength(EntityDetails.LastName, 40));
                        sb.Append(Common.SetValueBasedonLength(EntityDetails.TaxId, 9));
                        sb.Append(' ', 20);
                        

                        childObj["ManagedCareOrgDetails"] = sb.ToString();
                    }
                }
            }

            childObj["MCOCount"] = count;
        }

        private void GetWitnessDetails(JObject parentObj, JObject childObj)
        {
            EntityModel EntityDetails = new EntityModel();
            int count = 0;
            string sql = string.Format(@"SELECT PI_EID FROM PERSON_INVOLVED WHERE EVENT_ID = (SELECT EVENT_ID FROM CLAIM WHERE CLAIM_ID = '{0}') AND PI_TYPE_CODE = (SELECT CODE_ID FROM CODES WHERE TABLE_ID = (SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = 'PERSON_INV_TYPE') AND SHORT_CODE = 'W')", parentObj["pid"].ToString());

            using DbReader objReader = DbFactory.ExecuteReader(ConnectionString, sql.ToString());
            while (objReader.Read())
            {
                StringBuilder sb = new();
                if (objReader.GetInt("PI_EID") != 0)
                {
                    GetEntityDetails(objReader.GetInt("PI_EID"), ref EntityDetails);
                    count++;

                    sb.Append(Common.SetValueBasedonLength(EntityDetails.LastName, 40));
                    sb.Append(Common.SetValueBasedonLength(EntityDetails.Phone1, 15));

                    sb.Append(' ', 20);

                    childObj["WitnessesDetails"] = sb.ToString();
                }
            }

            childObj["WitnessesCount"] = count;
        }

        private void GetCancelElementDetails(JObject childObj)
        {
            int count = 0;
            StringBuilder sb = new StringBuilder();
            if (childObj["CancelReasonCode"] != null)
            {
                count++;
                sb.Append(Common.SetValueBasedonLength(childObj["CancelReasonCode"].ToString(), 1));
                sb.Append(Common.SetValueBasedonLength(childObj["JurisClaimNumber"].ToString(), 25));
                sb.Append(Common.SetValueBasedonLength(childObj["CancelReasonNarrative"].ToString(), 150));
                sb.Append(' ', 20);
            }
            childObj["CancelElementDetails"] = sb.ToString();
            childObj["CancelElementsCount"] = count;
        }

        private void GetOrgDetails(string orgLevel, ref EntityModel EntityDetails, string Dept)
        {
            string sql = string.Format("SELECT {0} FROM ORG_HIERARCHY WHERE DEPARTMENT_EID = {1}", SetOrgLevel(orgLevel), Dept);

            using DbReader objReader = DbFactory.ExecuteReader(ConnectionString, sql.ToString());
            while (objReader.Read())
            {
                GetEntityDetails(objReader.GetInt(SetOrgLevel(orgLevel)), ref EntityDetails);
            }
        }

        private int GetPiRowId(string claimId)
        {
            string sql = string.Format(@"SELECT TOP 1 PI_ROW_ID FROM PERSON_INVOLVED WHERE PI_EID = (SELECT CLAIMANT_EID FROM CLAIMANT WHERE CLAIM_ID = '{0}') AND EVENT_ID = (SELECT EVENT_ID FROM CLAIM WHERE CLAIM_ID = '{0}') AND PARENT_TABLE_NAME = 'EVENT' ORDER BY PERSON_INVOLVED.PI_ROW_ID DESC", claimId);

            using DbReader objReader = DbFactory.ExecuteReader(ConnectionString, sql);
            if (objReader.Read())
            {
                return objReader.GetInt("PI_ROW_ID");
            }

            return 0;
        }

        private void GetEntityDetails(int entityID, ref EntityModel EntityDetails)
        {
            EntityDetails = new EntityModel();
            string EntitySQL = "SELECT FIRST_NAME, LAST_NAME, ADDR1, ADDR2, CITY,STATE_ID,ZIP_CODE, TAX_ID, COUNTRY_CODE, NAICS_CODE, CONTACT, PHONE1 FROM ENTITY WHERE ENTITY_ID = " + entityID;

            using DbReader objReader = DbFactory.ExecuteReader(ConnectionString, EntitySQL);
            while (objReader.Read())
            {
                EntityDetails.FirstName = objReader.GetString("FIRST_NAME");
                EntityDetails.LastName = objReader.GetString("LAST_NAME");
                EntityDetails.Addr1 = objReader.GetString("ADDR1");
                EntityDetails.Addr2 = objReader.GetString("ADDR2");
                EntityDetails.City = objReader.GetString("CITY");
                EntityDetails.State = _objCache.GetStateCode(objReader.GetInt("STATE_ID"));
                EntityDetails.Zip = objReader.GetString("ZIP_CODE").Replace("-", "");
                EntityDetails.TaxId = objReader.GetString("TAX_ID").Replace("-", "");
                EntityDetails.Country = _objCache.GetShortCode(objReader.GetInt("COUNTRY_CODE"));
                EntityDetails.NaicsCode = _objCache.GetShortCode(objReader.GetInt("NAICS_CODE"));
                EntityDetails.Contact = objReader.GetString("CONTACT");
                EntityDetails.Phone1 = objReader.GetString("PHONE1");
            }
        }

        private static string SetOrgLevel(string orgEntityTblId)
        {
            var setOrgLevel = orgEntityTblId switch
            {
                "1005" => "CLIENT_EID",
                "1006" => "COMPANY_EID",
                "1007" => "OPERATION_EID",
                "1008" => "REGION_EID",
                "1009" => "DIVISION_EID",
                "1010" => "LOCATION_EID",
                "1011" => "FACILITY_EID",
                "1012" => "DEPARTMENT_EID",
                _ => "DEPARTMENT_EID",
            };
            return setOrgLevel;
        }
    }
}
