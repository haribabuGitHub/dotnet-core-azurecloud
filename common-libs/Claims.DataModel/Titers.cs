using Claims.Common;

namespace Claims.DataModel
{
    /// <summary>
    /// Summary of Titers.
    /// </summary>
    [Claims.DataModel.Summary("OHM_EMP_TITERS", "OHM_TITER_ROW_ID")]
    public class Titers : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"EmpEid", "EMP_EID"},
                                                        {"TiterRowId", "OHM_TITER_ROW_ID"},
                                                        {"ParentId", "PI_ROW_ID"},
                                                        {"ClaimId", "CLAIM_ID"},
                                                        {"MedicalManagementRowId", "OHM_ENC_ROW_ID"},
                                                        {"TiterTypeCode", "TITER_TYPE_CODE"},
                                                        {"TiterDate", "TITER_DATE"},
                                                        {"TiterResultCode", "TITER_RESULT_CODE"},
                                                        {"TiterSurfAntiBodyValue", "TITER_SURF_ANTIBODY_NUM"},
                                                        {"SusceptibleCode","TITER_SUSCP_CODE"},
                                                        {"AddedByUser","ADDED_BY_USER"},
                                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
                                                        {"UpdatedByUser","UPDATED_BY_USER"},
                                                        {"DeleteFlag","DELETE_FLAG"}
        };

        public int EmpEid { get { return GetFieldInt("EMP_EID"); } set { SetField("EMP_EID", value); } }
        public int TiterRowId { get { return GetFieldInt("OHM_TITER_ROW_ID"); } set { SetField("OHM_TITER_ROW_ID", value); } }
        public int ParentId { get { return GetFieldInt("PI_ROW_ID"); } set { SetField("PI_ROW_ID", value); } }
        public int ClaimId { get { return GetFieldInt("CLAIM_ID"); } set { SetField("CLAIM_ID", value); } }
        public int MedicalManagementRowId { get { return GetFieldInt("OHM_ENC_ROW_ID"); } set { SetField("OHM_ENC_ROW_ID", value); } }

        [ExtendedTypeAttribute(RMExtType.Code, "TITERS_TYPE")]
        public int TiterTypeCode { get { return GetFieldInt("TITER_TYPE_CODE"); } set { SetField("TITER_TYPE_CODE", value); } }
        public string TiterDate { get { return GetFieldString("TITER_DATE"); } set { SetField("TITER_DATE", Conversion.GetDate(value)); } }
        [ExtendedTypeAttribute(RMExtType.Code, "TITER_LEVELS")]
        public int TiterResultCode { get { return GetFieldInt("TITER_RESULT_CODE"); } set { SetField("TITER_RESULT_CODE", value); } }

        public double TiterSurfAntiBodyValue { get { return GetFieldDouble("TITER_SURF_ANTIBODY_NUM"); } set { SetField("TITER_SURF_ANTIBODY_NUM", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "YES_NO")]
        public int SusceptibleCode { get { return GetFieldInt("TITER_SUSCP_CODE"); } set { SetField("TITER_SUSCP_CODE", value); } }

        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public bool DeleteFlag { get { return GetFieldBool("DELETE_FLAG"); } set { SetField("DELETE_FLAG", value); } }

        #endregion

        #region Child Implementation
        
        internal override void OnChildPreSave(string childName, IDataModel childValue)
        {
            //Handle any sub-object(s) for which we need the key in our own table.
        }

        #endregion
        internal Titers(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }
        new private void Initialize()
        {

            this.m_sTableName = "OHM_EMP_TITERS";
            this.KeyFieldName = "OHM_TITER_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            base.Initialize();
        }
        #region Supplemental Fields Exposed
        //Supplementals are implemented in the base class but not exposed externally.
        //This allows the derived class to control whether the object appears to have
        //supplementals or not. 

        public new Supplementals Supplementals
        {
            get
            {
                return base.Supplementals;
            }
        }
        #endregion
    }

}
