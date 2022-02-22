using Claims.Common;
using System;

namespace Claims.DataModel
{
    [Claims.DataModel.Summary("OHM_EMP_COMPLIANCE", "COMP_ROW_ID")]
    public class VaccinationCompliance : DataObject
    {
        #region Database  Field List
        private readonly string[,] sFields = {
                                       {"VaccinationCompRowId", "COMP_ROW_ID"},
                                       {"MedicalManagementRowId", "OHM_ENC_ROW_ID"},
                                       {"EmpEid", "EMP_EID"},
                                       {"PiRowId", "PI_ROW_ID"},
                                       {"ClaimId", "CLAIM_ID"},
                                       {"compBloodpathDueDate","COMP_BLOODPATH_DUE_DATE"},
                                       {"compBloodpathLastexamDate","COMP_BLOODPATH_LASTEXAM_DATE"},
                                       {"compPreempDueDate","COMP_PREEMP_DUE_DATE"},
                                       {"compPreempLastexamDate","COMP_PREEMP_LASTEXAM_DATE"},
                                       {"compPulmfunctestDueDate","COMP_PULMFUNCTEST_DUE_DATE"},
                                       {"compPulmfunctestLastexamDate","COM_PULMFUNCTEST_LASTEXAM_DATE"},
                                       {"compTetanusDueDate","COMP_TETANUS_DUE_DATE"},
                                       {"compTetanusLastexamDate","COMP_TETANUS_LASTEXAM_DATE"},
                                       {"compVisionDueDate","COMP_VISION_DUE_DATE"},
                                       {"compVisionLastexamDate","COMP_VISION_LASTEXAM_DATE"},
                                       {"compHepBDueDate","COMP_HEPB_DUE_DATE"},
                                       {"compHepBLastexamDate","COMP_HEPB_LASTEXAM_DATE"},
                                       {"compLastcxrDate","TUBCL_LASTCXR_DATE"},
                                       {"DttmRcdAdded", "DTTM_RCD_ADDED"},
                                       {"AddedByUser", "ADDED_BY_USER"},
                                       {"DttmRcdLastUpd", "DTTM_RCD_LAST_UPD"},
                                       {"UpdatedByUser", "UPDATED_BY_USER"},
                                       {"DeleteFlag","DELETE_FLAG"}
                                    };

        public int VaccinationCompRowId { get { return GetFieldInt("COMP_ROW_ID"); } set { SetField("COMP_ROW_ID", value); } }
        public int MedicalManagementRowId { get { return GetFieldInt("OHM_ENC_ROW_ID"); } set { SetField("OHM_ENC_ROW_ID", value); } }
        public int EmpEid { get { return GetFieldInt("EMP_EID"); } set { SetField("EMP_EID", value); } }
        public int PiRowId { get { return GetFieldInt("PI_ROW_ID"); } set { SetField("PI_ROW_ID", value); } }
        public int ClaimId { get { return GetFieldInt("CLAIM_ID"); } set { SetField("CLAIM_ID", value); } }

        public string BloodpathDueDate { get { return GetFieldString("COMP_BLOODPATH_DUE_DATE"); } set { SetField("COMP_BLOODPATH_DUE_DATE", Conversion.GetDate(value)); } }
        public string BloodpathLastexamDate { get { return GetFieldString("COMP_BLOODPATH_LASTEXAM_DATE"); } set { SetField("COMP_BLOODPATH_LASTEXAM_DATE", Conversion.GetDate(value)); } }
        public string PreempDueDate { get { return GetFieldString("COMP_PREEMP_DUE_DATE"); } set { SetField("COMP_PREEMP_DUE_DATE", Conversion.GetDate(value)); } }
        public string PreempLastexamDate { get { return GetFieldString("COMP_PREEMP_LASTEXAM_DATE"); } set { SetField("COMP_PREEMP_LASTEXAM_DATE", Conversion.GetDate(value)); } }
        public string PulmfunctestDueDate { get { return GetFieldString("COMP_PULMFUNCTEST_DUE_DATE"); } set { SetField("COMP_PULMFUNCTEST_DUE_DATE", Conversion.GetDate(value)); } }
        public string PulmfunctestLastexamDate { get { return GetFieldString("COM_PULMFUNCTEST_LASTEXAM_DATE"); } set { SetField("COM_PULMFUNCTEST_LASTEXAM_DATE", Conversion.GetDate(value)); } }
        public string TetanusDueDate { get { return GetFieldString("COMP_TETANUS_DUE_DATE"); } set { SetField("COMP_TETANUS_DUE_DATE", Conversion.GetDate(value)); } }
        public string TetanusLastexamDate { get { return GetFieldString("COMP_TETANUS_LASTEXAM_DATE"); } set { SetField("COMP_TETANUS_LASTEXAM_DATE", Conversion.GetDate(value)); } }
        public string VisionDueDate { get { return GetFieldString("COMP_VISION_DUE_DATE"); } set { SetField("COMP_VISION_DUE_DATE", Conversion.GetDate(value)); } }
        public string VisionLastexamDate { get { return GetFieldString("COMP_VISION_LASTEXAM_DATE"); } set { SetField("COMP_VISION_LASTEXAM_DATE", Conversion.GetDate(value)); } }
        public string HepBDueDate { get { return GetFieldString("COMP_HEPB_DUE_DATE"); } set { SetField("COMP_HEPB_DUE_DATE", Conversion.GetDate(value)); } }
        public string HepBLastexamDate { get { return GetFieldString("COMP_HEPB_LASTEXAM_DATE"); } set { SetField("COMP_HEPB_LASTEXAM_DATE", Conversion.GetDate(value)); } }
        public string LastcxrDate { get { return GetFieldString("TUBCL_LASTCXR_DATE"); } set { SetField("TUBCL_LASTCXR_DATE", Conversion.GetDate(value)); } }

        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public bool DeleteFlag { get { return GetFieldBool("DELETE_FLAG"); } set { SetField("DELETE_FLAG", value); } }
        #endregion


        internal VaccinationCompliance(Context context)
           : base(false, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "OHM_EMP_COMPLIANCE";
            this.KeyFieldName = "COMP_ROW_ID";
            this.m_sFilterClause = "";

            base.InitFields(sFields);
            base.Initialize();
        }

        public override void Delete()
        {
            int iVaccRecords = Context.DbConnLookup.ExecuteInt("SELECT COUNT(OHM_ENC_ROW_ID) FROM OHM_EMP_VACCINATION WHERE EMP_EID = " + EmpEid + " AND DELETE_FLAG = 0");
            int iTbRecords = Context.DbConnLookup.ExecuteInt("SELECT COUNT(OHM_ENC_ROW_ID) FROM OHM_EMP_TUBERCULOSIS WHERE EMP_EID = " + EmpEid + " AND DELETE_FLAG = 0");
            int iHepBRecords = Context.DbConnLookup.ExecuteInt("SELECT COUNT(OHM_ENC_ROW_ID) FROM OHM_EMP_HEPB WHERE EMP_EID = " + EmpEid + " AND DELETE_FLAG = 0");
            int iVaccInfoRecords = Context.DbConnLookup.ExecuteInt("SELECT COUNT(OHM_ENC_ROW_ID) FROM HEPB_VACIINE_INFORMATION WHERE EMP_EID = " + EmpEid);
            int iTitersRecord = Context.DbConnLookup.ExecuteInt("SELECT COUNT(OHM_ENC_ROW_ID) FROM OHM_EMP_TITERS WHERE EMP_EID = " + EmpEid + " AND DELETE_FLAG = 0");

            if (iVaccRecords == 0 && iTbRecords == 0 && iHepBRecords == 0 && iVaccInfoRecords == 0 && iTitersRecord == 0)
            {
                Context.DbConnLookup.ExecuteNonQuery(string.Format("UPDATE OHM_EMP_COMPLIANCE SET DELETE_FLAG = -1, DTTM_RCD_LAST_UPD = '{0}', UPDATED_BY_USER = '{1}' WHERE COMP_ROW_ID = {2}", Common.Conversion.ToDbDateTime(DateTime.Now), Context.RMUser.LoginName, VaccinationCompRowId));
            }
        }
    }
}