using Claims.Common;

namespace Claims.DataModel
{

    [Claims.DataModel.Summary("OHM_EMP_HEPB", "OHM_HEPB_ROW_ID")]
    public class HepatitisB : DataObject
    {
        #region Database  Field List
        private readonly string[,] sFields = {
                                       {"HepbRowId","OHM_HEPB_ROW_ID"},
                                       {"MedicalManagementRowId","OHM_ENC_ROW_ID"},
                                       {"EmpEid","EMP_EID"},
                                       {"PiRowId","PI_ROW_ID"},
                                       {"ClaimId","CLAIM_ID"},
                                     
                                       {"HepbStatusCode","HEPB_STATUS_CODE"},
                                       {"HepbTrainDate","HEPB_TRAIN_DATE"},
                                       {"HepbVisgivenDate","HEPB_VISGIVEN_DATE"},
                                       {"HepbConsentDate","HEPB_CONSENT_DATE"},
                                       {"HepbVispubDate","HEPB_VISPUB_DATE"},
                                       {"HepbDeclineDate","HEPB_DECLINE_DATE"},
                                       {"HepbNextdueDate","HEPB_NEXTDUE_DATE"},
                                       {"HepbNotesMemo","HEPB_NOTES_MEMO"},
                                       {"HepbNotesMemoHtmlcomments","HEPB_NOTES_MEMO_HTMLCOMMENTS"},

                                        
                                       {"IsBoosterFlag", "IS_BOOSTER_FLAG"},

                                       {"DttmRcdAdded", "DTTM_RCD_ADDED"},
                                       {"AddedByUser", "ADDED_BY_USER"},
                                       {"DttmRcdLastUpd", "DTTM_RCD_LAST_UPD"},
                                       {"UpdatedByUser", "UPDATED_BY_USER"},
                                       {"DeleteFlag","DELETE_FLAG"}
                                    };

        public int HepbRowId { get { return GetFieldInt("OHM_HEPB_ROW_ID"); } set { SetField("OHM_HEPB_ROW_ID", value); } }
        public int MedicalManagementRowId { get { return GetFieldInt("OHM_ENC_ROW_ID"); } set { SetField("OHM_ENC_ROW_ID", value); } }
        public int EmpEid { get { return GetFieldInt("EMP_EID"); } set { SetField("EMP_EID", value); } }
        public int PiRowId { get { return GetFieldInt("PI_ROW_ID"); } set { SetField("PI_ROW_ID", value); } }
        public int ClaimId { get { return GetFieldInt("CLAIM_ID"); } set { SetField("CLAIM_ID", value); } }
       
        public int HepbStatusCode { get { return GetFieldInt("HEPB_STATUS_CODE"); } set { SetField("HEPB_STATUS_CODE", value); } }
        public string HepbTrainDate { get { return GetFieldString("HEPB_TRAIN_DATE"); } set { SetField("HEPB_TRAIN_DATE",  Conversion.GetDate(value)); } }
        public string HepbVisgivenDate { get { return GetFieldString("HEPB_VISGIVEN_DATE"); } set { SetField("HEPB_VISGIVEN_DATE",Conversion.GetDate(value)); } }
        public string HepbConsentDate { get { return GetFieldString("HEPB_CONSENT_DATE"); } set { SetField("HEPB_CONSENT_DATE", Conversion.GetDate(value)); } }
        public string HepbVispubDate { get { return GetFieldString("HEPB_VISPUB_DATE"); } set { SetField("HEPB_VISPUB_DATE", Conversion.GetDate(value)); } }
        public string HepbDeclineDate { get { return GetFieldString("HEPB_DECLINE_DATE"); } set { SetField("HEPB_DECLINE_DATE", Conversion.GetDate(value)); } }
        public string HepbNextdueDate { get { return GetFieldString("HEPB_NEXTDUE_DATE"); } set { SetField("HEPB_NEXTDUE_DATE", Conversion.GetDate(value)); } }
        public string HepbNotesMemo { get { return GetFieldString("HEPB_NOTES_MEMO"); } set { SetField("HEPB_NOTES_MEMO", value); } }
        public string HepbNotesMemoHtmlcomments { get { return GetFieldString("HEPB_NOTES_MEMO_HTMLCOMMENTS"); } set { SetField("HEPB_NOTES_MEMO_HTMLCOMMENTS", value); } }
        public bool IsBoosterFlag { get { return GetFieldBool("IS_BOOSTER_FLAG"); } set { SetField("IS_BOOSTER_FLAG", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public bool DeleteFlag { get { return GetFieldBool("DELETE_FLAG"); } set { SetField("DELETE_FLAG", value); } }
        #endregion


        internal HepatitisB(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "OHM_EMP_HEPB";
            this.KeyFieldName = "OHM_HEPB_ROW_ID";
            this.m_sFilterClause = "";

            base.InitFields(sFields);
            base.Initialize();
        }


    }


}
