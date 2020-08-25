// <copyright file="ModuleAuthorizeHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Linq;
    using Claims.Db;

    /// <summary>
    /// Module Authorize Helper.
    /// </summary>
    public class ModuleAuthorizeHelper
    {
        /// <summary>
        /// GetImplicitSecurityPermissions.
        /// </summary>
        /// <param name="tableName">TableName.</param>
        /// <returns>Return permissions.</returns>
        internal string GetImplicitSecurityPermissions(string tableName)
        {
            string returnValue = string.Empty;
            switch (tableName)
            {
                case "eventdatedtext":
                    returnValue = "event_datedtext_attachment";
                    break;
                case "plan":
                    returnValue = "disabilityplan_attachment";
                    break;
                case "orghierarchyentities":
                    returnValue = "organization_attachment";
                    break;
                case "people":
                    returnValue = "people_attachment";
                    break;
                case "entity":
                    returnValue = "employee_attachment";
                    break;
                case "entities":
                    returnValue = "entity_attachment";
                    break;
                case "physicians":
                    returnValue = "physician_attachment";
                    break;
                case "patients":
                    returnValue = "patient_attachment";
                    break;
                case "staffs":
                    returnValue = "staff_attachment";
                    break;
                case "vehicles":
                    returnValue = "vehicle_attachment";
                    break;
                case "property":
                    returnValue = "propertyunit_attachment";
                    break;
            }

            return returnValue;
        }

        /// <summary>
        /// Get Query.
        /// </summary>
        /// <param name="tableName">Table Name.</param>
        /// <param name="recordid">Record id.</param>
        /// <param name="controllername">Controller name.</param>
        /// <param name="connstring">Connection string.</param>
        /// <returns>Return Query.</returns>
        internal string GetQuery(ref string tableName, string recordid, string controllername, string connstring)
        {
            string sql = string.Empty;
            string ssql;
            switch (tableName.ToLower())
            {
                case "claim":
                    {
                        sql = "SELECT LINE_OF_BUS_CODE FROM CLAIM WHERE CLAIM_ID = ~RECORDID~";
                        break;
                    }

                case "adjusterdatedtext":
                    {
                        sql = "SELECT CLAIM.LINE_OF_BUS_CODE FROM CLAIM JOIN CLAIM_ADJUSTER ON CLAIM.CLAIM_ID = CLAIM_ADJUSTER.CLAIM_ID JOIN  ADJUST_DATED_TEXT ON CLAIM_ADJUSTER.ADJ_ROW_ID = ADJUST_DATED_TEXT.ADJ_ROW_ID WHERE ADJ_DTTEXT_ROW_ID = ~RECORDID~";
                        tableName = "adjusters_datedtext";
                        break;
                    }

                case "claimant":
                    {
                        sql = "SELECT CL.LINE_OF_BUS_CODE FROM CLAIMANT CLM INNER JOIN CLAIM CL ON CLM.CLAIM_ID = CL.CLAIM_ID WHERE CLM.CLAIMANT_ROW_ID = ~RECORDID~";
                        break;
                    }

                case "defendant":
                    {
                        sql = "SELECT CL.LINE_OF_BUS_CODE FROM DEFENDANT DF INNER JOIN CLAIM CL ON DF.CLAIM_ID = CL.CLAIM_ID WHERE DF.DEFENDANT_ROW_ID = ~RECORDID~";
                        break;
                    }

                case "personsinvolved":
                    {
                        sql = "SELECT CL.LINE_OF_BUS_CODE FROM PERSON_INVOLVED PIN INNER JOIN EVENT EV ON PIN.EVENT_ID = EV.EVENT_ID INNER JOIN CLAIM CL ON EV.EVENT_ID = CL.CLAIM_ID WHERE PIN.PI_ROW_ID = ~RECORDID~";
                        break;
                    }

                case "propertyloss":
                    {
                        sql = "SELECT CL.LINE_OF_BUS_CODE FROM CLAIM_X_PROPERTYLOSS CLMPL INNER JOIN CLAIM CL ON CL.CLAIM_ID = CLMPL.CLAIM_ID WHERE CLMPL.ROW_ID = ~RECORDID~";
                        break;
                    }

                case "subrogation":
                    {
                        sql = "SELECT CL.LINE_OF_BUS_CODE FROM CLAIM_X_SUBRO CLMSB INNER JOIN CLAIM CL ON CL.CLAIM_ID = CLMSB.CLAIM_ID WHERE CLMSB.SUBROGATION_ROW_ID = ~RECORDID~";
                        break;
                    }

                case "policyenh":
                    {
                        sql = "SELECT DISTINCT CL.LINE_OF_BUS_CODE FROM POLICY_ENH PENH INNER JOIN CLAIM CL ON CL.PRIMARY_POLICY_ID = PENH.POLICY_ID WHERE PENH.POLICY_ID = ~RECORDID~";
                        break;
                    }

                case "policy":
                    {
                        sql = "SELECT CL.LINE_OF_BUS_CODE FROM CLAIM_X_POLICY PENH INNER JOIN CLAIM CL ON CL.CLAIM_ID = PENH.CLAIM_ID WHERE PENH.ROW_ID = ~RECORDID~";
                        break;
                    }

                case "litigation":
                    {
                        sql = "SELECT CL.LINE_OF_BUS_CODE FROM CLAIM_X_LITIGATION CLML INNER JOIN CLAIM CL ON CL.CLAIM_ID = CLML.CLAIM_ID WHERE CLML.LITIGATION_ROW_ID = ~RECORDID~";
                        break;
                    }

                case "vehicleloss":
                    {
                        sql = "SELECT CL.LINE_OF_BUS_CODE FROM UNIT_X_CLAIM UCLM INNER JOIN CLAIM CL ON CL.CLAIM_ID = CLMU.CLAIM_ID WHERE UCLM.UNIT_ROW_ID = ~RECORDID~";
                        break;
                    }

                case "treatmentplan":
                    {
                        sql = "SELECT CL.LINE_OF_BUS_CODE FROM CM_X_TREATMENT_PLN CLMTP INNER JOIN CLAIM CL ON CL.CLAIM_ID = CLMTP.CLAIM_ID WHERE CLMPL.CMTP_ROW_ID = ~RECORDID~";
                        break;
                    }

                case "demandoffer":
                    {
                        if (controllername.Equals("notes"))
                        {
                            sql = "SELECT PARENT_NAME FROM DEMAND_OFFER WHERE PARENT_ID =" + recordid;
                            string parent = DbFactory.ExecuteScalar(connstring, sql).ToString();
                            switch (parent.ToLower())
                            {
                                case "piemployee":
                                case "pimedstaff":
                                case "pipatient":
                                case "piphysician":
                                case "piwitness":
                                case "piother":
                                case "pidriver":
                                    {
                                        ssql = "SELECT EVENT_ID,PARENT_TABLE_NAME,PARENT_ROW_ID FROM PERSON_INVOLVED WHERE PI_ROW_ID=" + recordid;
                                        using (DbReader objReader = DbFactory.ExecuteReader(connstring, ssql))
                                        {
                                            if (objReader.Read())
                                            {
                                                string parenttable = objReader.GetValue("PARENT_TABLE_NAME").ToString();
                                                switch (parenttable.ToUpper())
                                                {
                                                    case "CLAIM":
                                                        sql = "SELECT LINE_OF_BUS_CODE FROM CLAIM, PERSON_INVOLVED WHERE PERSON_INVOLVED.PARENT_ROW_ID = CLAIM.CLAIM_ID AND PERSON_INVOLVED.PI_ROW_ID = ~RECORDID~";

                                                        break;
                                                    case "POLICY":
                                                        tableName = "policy";

                                                        break;
                                                    case "EVENT":
                                                    default:
                                                        tableName = "event";

                                                        break;
                                                }
                                            }
                                        }
                                    }

                                    break;
                                case "claimant":
                                    sql = "SELECT CL.LINE_OF_BUS_CODE FROM CLAIMANT CLM INNER JOIN CLAIM CL ON CLM.CLAIM_ID = CL.CLAIM_ID WHERE CLM.CLAIMANT_ROW_ID = ~RECORDID~";
                                    break;
                                case "unitxclaim":
                                    sql = "SELECT LINE_OF_BUS_CODE FROM CLAIM, UNIT_X_CLAIM WHERE CLAIM.CLAIM_ID = UNIT_X_CLAIM.CLAIM_ID AND  UNIT_ROW_ID = ~RECORDID~";
                                    break;
                                case "claimxlitigation":
                                    sql = "SELECT LINE_OF_BUS_CODE FROM CLAIM, CLAIM_X_LITIGATION WHERE CLAIM.CLAIM_ID = CLAIM_X_LITIGATION.CLAIM_ID AND  LITIGATION_ROW_ID = ~RECORDID~";
                                    break;
                                case "claimxpropertyloss":
                                    sql = "SELECT LINE_OF_BUS_CODE FROM CLAIM, CLAIM_X_PROPERTYLOSS WHERE CLAIM.CLAIM_ID = CLAIM_X_PROPERTYLOSS.CLAIM_ID AND  ROW_ID = ~RECORDID~";
                                    break;
                                case "claimxsubrogation":
                                    sql = "SELECT LINE_OF_BUS_CODE FROM CLAIM, CLAIM_X_SUBRO WHERE CLAIM.CLAIM_ID = CLAIM_X_SUBRO.CLAIM_ID AND  SUBROGATION_ROW_ID = ~RECORDID~";
                                    break;
                                case "claimxmediation":
                                    sql = "SELECT LINE_OF_BUS_CODE FROM CLAIM, CLAIM_X_MEDIATION WHERE CLAIM.CLAIM_ID = CLAIM_X_MEDIATION.CLAIM_ID AND  MEDIATION_ROW_ID = ~RECORDID~";
                                    break;
                            }
                        }
                    }

                    break;
                case "casemanagement":
                case "cmxaccommodation":
                case "cmxvocrehab":
                    if (controllername.Equals("notes") || controllername.Equals("attachment"))
                    {
                        ssql = "SELECT CLAIM_ID,PI_ROW_ID FROM CASE_MANAGEMENT WHERE CASEMGT_ROW_ID = " + recordid;
                        using (DbReader reader = DbFactory.ExecuteReader(connstring, ssql))
                        {
                            if (reader.Read())
                            {
                                int claimid = reader.IsDBNull("CLAIM_ID") ? 0 : Convert.ToInt32(reader.GetValue("CLAIM_ID"));
                                int pirowid = reader.IsDBNull("PI_ROW_ID") ? 0 : Convert.ToInt32(reader.GetValue("PI_ROW_ID"));
                                if (claimid > 0)
                                {
                                    sql = "SELECT LINE_OF_BUS_CODE FROM CLAIM, CASE_MANAGEMENT WHERE CLAIM.CLAIM_ID = CASE_MANAGEMENT.CLAIM_ID AND CASEMGT_ROW_ID = ~RECORDID~";
                                }
                                else
                                {
                                    tableName = "event";
                                }
                            }
                        }
                    }

                    break;
                case "cmxcmgrhist":
                    if (controllername.Equals("notes") || controllername.Equals("attachment"))
                    {
                        ssql = "SELECT CLAIM_ID, PI_ROW_ID FROM CASE_MANAGEMENT JOIN CM_X_CMGR_HIST ON CM_X_CMGR_HIST.CASEMGT_ROW_ID = CASE_MANAGEMENT.CASEMGT_ROW_ID WHERE CM_X_CMGR_HIST.CMCMH_ROW_ID = " + recordid;
                        using (DbReader reader = DbFactory.ExecuteReader(connstring, ssql))
                        {
                            if (reader.Read())
                            {
                                int claimid = reader.IsDBNull("CLAIM_ID") ? 0 : Convert.ToInt32(reader.GetValue("CLAIM_ID"));
                                int pirowid = reader.IsDBNull("PI_ROW_ID") ? 0 : Convert.ToInt32(reader.GetValue("PI_ROW_ID"));
                                if (claimid > 0)
                                {
                                    sql = "SELECT LINE_OF_BUS_CODE FROM CLAIM JOIN CASE_MANAGEMENT ON CLAIM.CLAIM_ID = CASE_MANAGEMENT.CLAIM_ID JOIN CM_X_CMGR_HIST ON CM_X_CMGR_HIST.CASEMGT_ROW_ID = CASE_MANAGEMENT.CASEMGT_ROW_ID WHERE CM_X_CMGR_HIST.CMCMH_ROW_ID = ~RECORDID~";
                                }
                                else
                                {
                                    tableName = "event";
                                }
                            }
                        }
                    }

                    break;
                case "cmxtreatmentpln":
                    if (controllername.Equals("notes") || controllername.Equals("attachment"))
                    {
                        ssql = "SELECT CM.CLAIM_ID, CM.PI_ROW_ID FROM CASE_MANAGEMENT CM, CM_X_TREATMENT_PLN CMTP WHERE CM.CASEMGT_ROW_ID = CMTP.CASEMGT_ROW_ID AND CMTP.CMTP_ROW_ID = " + recordid;
                        using (DbReader reader = DbFactory.ExecuteReader(connstring, ssql))
                        {
                            if (reader.Read())
                            {
                                int claimid = reader.IsDBNull("CLAIM_ID") ? 0 : Convert.ToInt32(reader.GetValue("CLAIM_ID"));
                                int pirowid = reader.IsDBNull("PI_ROW_ID") ? 0 : Convert.ToInt32(reader.GetValue("PI_ROW_ID"));
                                if (claimid > 0)
                                {
                                    sql = "SELECT C.LINE_OF_BUS_CODE FROM CLAIM C, CASE_MANAGEMENT CM WHERE C.CLAIM_ID = CM.CLAIM_ID AND CM.CASEMGT_ROW_ID = ~RECORDID~";
                                }
                                else if (claimid == 0)
                                {
                                    sql = "SELECT C.LINE_OF_BUS_CODE from CLAIM C, PERSON_INVOLVED PEI where C.CLAIM_ID = PEI.PARENT_ROW_ID AND PEI.PI_ROW_ID =" + pirowid;
                                }
                                else
                                {
                                    tableName = "event_personsinvolved";
                                }
                            }
                        }
                    }

                    break;
                case "cmxmedicalcertificate":
                    if (controllername.Equals("notes") || controllername.Equals("attachment"))
                    {
                        ssql = "SELECT CM.CLAIM_ID,CM.PI_ROW_ID FROM CASE_MANAGEMENT CM, CM_X_MED_CERT CMC WHERE CM.CASEMGT_ROW_ID = CMC.CASEMGT_ROW_ID AND CMC.MED_CERT_ID = " + recordid;
                        using (DbReader reader = DbFactory.ExecuteReader(connstring, ssql))
                        {
                            if (reader.Read())
                            {
                                int claimid = reader.IsDBNull("CLAIM_ID") ? 0 : Convert.ToInt32(reader.GetValue("CLAIM_ID"));
                                int pirowid = reader.IsDBNull("PI_ROW_ID") ? 0 : Convert.ToInt32(reader.GetValue("PI_ROW_ID"));
                                if (claimid > 0)
                                {
                                    sql = "SELECT C.LINE_OF_BUS_CODE FROM CLAIM  C WHERE C.CLAIM_ID = " + claimid;
                                }
                                else if (claimid == 0)
                                {
                                    sql = "SELECT C.LINE_OF_BUS_CODE from CLAIM C, PERSON_INVOLVED PEI where C.CLAIM_ID = PEI.PARENT_ROW_ID AND PEI.PI_ROW_ID =" + pirowid;
                                }
                                else
                                {
                                    tableName = "event_personsinvolved";
                                }
                            }
                        }
                    }

                    break;
                case "cmxmedmgtsavings":
                    if (controllername.Equals("notes") || controllername.Equals("attachment"))
                    {
                        ssql = "SELECT CM.CLAIM_ID, CM.PI_ROW_ID FROM CASE_MANAGEMENT CM, CM_X_MEDMGTSAVINGS CMMS WHERE CM.CASEMGT_ROW_ID = CMMS.CASEMGT_ROW_ID AND CMMS.CMMS_ROW_ID = " + recordid;
                        using (DbReader reader = DbFactory.ExecuteReader(connstring, ssql))
                        {
                            if (reader.Read())
                            {
                                int claimid = reader.IsDBNull("CLAIM_ID") ? 0 : Convert.ToInt32(reader.GetValue("CLAIM_ID"));
                                int pirowid = reader.IsDBNull("PI_ROW_ID") ? 0 : Convert.ToInt32(reader.GetValue("PI_ROW_ID"));
                                if (claimid > 0)
                                {
                                    sql = "SELECT C.LINE_OF_BUS_CODE FROM CLAIM C, CASE_MANAGEMENT CM WHERE C.CLAIM_ID = CM.CLAIM_ID AND CM.CASEMGT_ROW_ID = ~RECORDID~";
                                }
                                else if (claimid == 0)
                                {
                                    sql = "SELECT C.LINE_OF_BUS_CODE from CLAIM C, PERSON_INVOLVED PEI WHERE C.CLAIM_ID = PEI.PARENT_ROW_ID AND PEI.PI_ROW_ID = " + pirowid;
                                }
                                else
                                {
                                    tableName = "event_personsinvolved";
                                }
                            }
                        }
                    }

                    break;
                case "casemgrnotes":
                    if (controllername.Equals("notes") || controllername.Equals("attachment"))
                    {
                        ssql = "SELECT CLAIM_ID,PI_ROW_ID FROM CASE_MANAGEMENT JOIN CM_X_CMGR_HIST ON CM_X_CMGR_HIST.CASEMGT_ROW_ID = CASE_MANAGEMENT.CASEMGT_ROW_ID JOIN CASE_MGR_NOTES ON CASE_MGR_NOTES.CASEMGR_ROW_ID = CM_X_CMGR_HIST.CMCMH_ROW_ID WHERE CASE_MGR_NOTES.CMGR_NOTES_ROW_ID=" + recordid;
                        using (DbReader reader = DbFactory.ExecuteReader(connstring, ssql))
                        {
                            if (reader.Read())
                            {
                                int claimid = reader.IsDBNull("CLAIM_ID") ? 0 : Convert.ToInt32(reader.GetValue("CLAIM_ID"));
                                int pirowid = reader.IsDBNull("PI_ROW_ID") ? 0 : Convert.ToInt32(reader.GetValue("PI_ROW_ID"));
                                if (claimid > 0)
                                {
                                    sql = "SELECT LINE_OF_BUS_CODE FROM CLAIM JOIN CASE_MANAGEMENT ON CLAIM.CLAIM_ID = CASE_MANAGEMENT.CLAIM_ID JOIN CM_X_CMGR_HIST ON CM_X_CMGR_HIST.CASEMGT_ROW_ID = CASE_MANAGEMENT.CASEMGT_ROW_ID JOIN CASE_MGR_NOTES ON CASE_MGR_NOTES.CASEMGR_ROW_ID = CM_X_CMGR_HIST.CMCMH_ROW_ID WHERE CASE_MGR_NOTES.CMGR_NOTES_ROW_ID = ~RECORDID~";
                                    tableName = "cmxcmgrhist_casemgrnotes";
                                }
                                else
                                {
                                    tableName = "event";
                                }
                            }
                        }
                    }

                    break;
                case "piemployee":
                case "pimedstaff":
                case "pipatient":
                case "piphysician":
                case "piwitness":
                case "piother":
                case "pidriver":
                    {
                        ssql = "SELECT EVENT_ID,PARENT_TABLE_NAME,PARENT_ROW_ID FROM PERSON_INVOLVED WHERE PI_ROW_ID=" + recordid;
                        using (DbReader objReader = DbFactory.ExecuteReader(connstring, ssql))
                        {
                            if (objReader.Read())
                            {
                                string parenttable = objReader.GetValue("PARENT_TABLE_NAME").ToString();
                                switch (parenttable.ToUpper())
                                {
                                    case "CLAIM":
                                        sql = "SELECT LINE_OF_BUS_CODE FROM CLAIM, PERSON_INVOLVED WHERE PERSON_INVOLVED.PARENT_ROW_ID = CLAIM.CLAIM_ID AND PERSON_INVOLVED.PI_ROW_ID = ~RECORDID~";
                                        tableName = "personsinvolved";
                                        break;
                                    case "POLICY":
                                        tableName = "policy_personsinvolved";

                                        break;
                                    case "CLAIM_X_LITIGATION":
                                        sql = "SELECT LINE_OF_BUS_CODE FROM CLAIM, CLAIM_X_LITIGATION,PERSON_INVOLVED WHERE CLAIM_X_LITIGATION.CLAIM_ID = CLAIM.CLAIM_ID AND PERSON_INVOLVED.PARENT_ROW_ID = CLAIM_X_LITIGATION.LITIGATION_ROW_ID AND PERSON_INVOLVED.PI_ROW_ID = ~RECORDID~";
                                        tableName = "litigation_personsinvolved";
                                        break;
                                    case "EVENT":
                                    default:
                                        tableName = "event_personsinvolved";

                                        break;
                                }
                            }
                        }
                    }

                    break;
                case "expert":
                    sql = "SELECT LINE_OF_BUS_CODE FROM EXPERT INNER JOIN CLAIM_X_LITIGATION CXL ON EXPERT.LITIGATION_ROW_ID = CXL.LITIGATION_ROW_ID INNER JOIN CLAIM ON CLAIM.CLAIM_ID = CXL.CLAIM_ID WHERE EXPERT.EXPERT_ROW_ID =  ~RECORDID~";
                    tableName = "litigation_expert";
                    break;
                case "unit":
                    sql = "SELECT LINE_OF_BUS_CODE FROM CLAIM, UNIT_X_CLAIM WHERE CLAIM.CLAIM_ID = UNIT_X_CLAIM.CLAIM_ID AND  UNIT_ROW_ID = ~RECORDID~";
                    break;
                default:
                    break;
            }

            return sql;
        }

        /// <summary>
        /// Path.
        /// </summary>
        /// <param name="element">Element</param>
        /// <returns>Return Path.</returns>
        internal string Path(XElement element)
        {
            List<string> nodeName = new List<string>();
            XElement node = element;
            while (!object.ReferenceEquals(node, null) && !object.ReferenceEquals(node.Parent, null))
            {
                nodeName.Add(node.Name.LocalName.Equals("item") ? node.Attribute("id").Value : node.Name.LocalName);
                node = node.Parent;
            }

            return string.Join("_", Enumerable.Reverse(nodeName));
        }
    }
}