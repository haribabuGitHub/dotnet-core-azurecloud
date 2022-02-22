using Claims.Common;

namespace Claims.DataModel
{
    [Claims.DataModel.Summary("HEPB_VACIINE_INFORMATION", "VACCINE_INFO_ROW_ID")]
    public class VaccinationInformation : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {   {"VaccinationInfoRowId","VACCINE_INFO_ROW_ID"},
                                        {"MedicalManagementRowId","OHM_ENC_ROW_ID"},
                                        {"HepbDoseNum","HEPB_DOSE_NUM"},
                                        {"HepbDueDate","HEPB_DUE_DATE"},
                                        {"HepbDoseDate","HEPB_DOSE_DATE"},
                                        {"EmpEid","EMP_EID"},
                                        {"HepbAdminisbyCode","HEPB_ADMINISBY_CODE"},
                                        {"HepbManufCode","HEPB_MANUF_CODE"},
                                        {"HepbSiteText","HEPB_SITE_TEXT"},
                                        {"HepbLotnumText","HEPB_LOTNUM_TEXT"},
                                        {"AddedByUser", "ADDED_BY_USER"},
                                        {"DttmRcdAdded", "DTTM_RCD_ADDED"},
                                        {"DttmRcdLastUpd", "DTTM_RCD_LAST_UPD"},
                                        {"UpdatedByUser", "UPDATED_BY_USER"},
                                   };
        #endregion
        public int EmpEid { get { return GetFieldInt("EMP_EID"); } set { SetField("EMP_EID", value); } }
        public int VaccinationInfoRowId { get { return GetFieldInt("VACCINE_INFO_ROW_ID"); } set { SetField("VACCINE_INFO_ROW_ID", value); } }
        public int MedicalManagementRowId { get { return GetFieldInt("OHM_ENC_ROW_ID"); } set { SetField("OHM_ENC_ROW_ID", value); } }
        public int HepbDoseNum { get { return GetFieldInt("HEPB_DOSE_NUM"); } set { SetField("HEPB_DOSE_NUM", value); } }
        public string HepbDueDate { get { return GetFieldString("HEPB_DUE_DATE"); } set { SetField("HEPB_DUE_DATE", Conversion.GetDate(value)); } }
        public string HepbDoseDate { get { return GetFieldString("HEPB_DOSE_DATE"); } set { SetField("HEPB_DOSE_DATE", Conversion.GetDate(value)); } }

        [ExtendedType(RMExtType.Code, "HEPATITIS_B_VACCINE_PROVIDER")]
        public int HepbAdminisbyCode { get { return GetFieldInt("HEPB_ADMINISBY_CODE"); } set { SetField("HEPB_ADMINISBY_CODE", value); } }
        [ExtendedType(RMExtType.Code, "VACCINE_MANUFACTUER")]
        public int HepbManufCode { get { return GetFieldInt("HEPB_MANUF_CODE"); } set { SetField("HEPB_MANUF_CODE", value); } }
        public string HepbSiteText { get { return GetFieldString("HEPB_SITE_TEXT"); } set { SetField("HEPB_SITE_TEXT", value); } }
        public string HepbLotnumText { get { return GetFieldString("HEPB_LOTNUM_TEXT"); } set { SetField("HEPB_LOTNUM_TEXT", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }

        internal VaccinationInformation(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "HEPB_VACIINE_INFORMATION";
            this.KeyFieldName = "VACCINE_INFO_ROW_ID";
            this.m_sFilterClause = "";


            base.InitFields(sFields);
            base.Initialize();
        }

    }
}