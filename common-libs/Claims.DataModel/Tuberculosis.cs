using Claims.Common;
using System.Linq;

namespace Claims.DataModel
{
    /// <summary>   ;
    /// Summary description for DrugTesting.cs.
    /// </summary>
    [Claims.DataModel.Summary("OHM_EMP_TUBERCULOSIS", "OHM_TUBCL_ROW_ID")]
    public class Tuberculosis : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                        
                                       {"TubclRowId","OHM_TUBCL_ROW_ID"},
                                       {"MedicalManagementRowId","OHM_ENC_ROW_ID"},
                                       {"EmpEid","EMP_EID"},
                                       {"PiRowId","PI_ROW_ID"},
                                       {"ClaimId","CLAIM_ID"},
                                       {"TubclGivenDate","TUBCL_GIVEN_DATE"},
                                       {"TubclGivenTime","TUBCL_GIVEN_TIME"},
                                       {"TubclReadDate","TUBCL_READ_DATE"},
                                       {"TubclReadTime","TUBCL_READ_TIME"},
                                       {"TubclProphylStartDate","TUBCL_PROPHYL_START_DATE"},
                                       {"TubclProphylEndDate","TUBCL_PROPHYL_END_DATE"},
                                       {"TubclProphylDeclineDate","TUBCL_PROPHYL_DECLINE_DATE"},
                                       {"TubclExpDate","TUBCL_EXP_DATE"},
                                       {"TubclMmReacNum","TUBCL_MM_REAC_NUM"},
                                       {"TubclLotnumText","TUBCL_LOTNUM_TEXT"},
                                       {"TubclPpdsiteText","TUBCL_PPDSITE_TEXT"},
                                       {"TubclResultCode","TUBCL_RESULT_CODE"},
                                       {"TubclRsngivenCode","TUBCL_RSNGIVEN_CODE"},
                                       {"TubclManufCode","TUBCL_MANUF_CODE"},
                                       {"TubclGivenbyCode","TUBCL_GIVENBY_CODE"},
                                       {"TubclReadbyCode","TUBCL_READBY_CODE"},
                                       {"TubclNotesMemo","TUBCL_NOTES_MEMO"},
                                       {"DttmRcdAdded", "DTTM_RCD_ADDED"},
                                       {"AddedByUser", "ADDED_BY_USER"},
                                       {"DttmRcdLastUpd", "DTTM_RCD_LAST_UPD"},
                                       {"UpdatedByUser", "UPDATED_BY_USER"},
                                       {"DeleteFlag","DELETE_FLAG"},
                                         //PCR-07(CR#3) - PPD HISTORY GRID CHANGES
                                       {"TubclShowhistFlag","TUBCL_SHOWHIST_FLAG"}
        };

        public int TubclRowId { get { return GetFieldInt("OHM_TUBCL_ROW_ID"); } set { SetField("OHM_TUBCL_ROW_ID", value); } }
        public int MedicalManagementRowId { get { return GetFieldInt("OHM_ENC_ROW_ID"); } set { SetField("OHM_ENC_ROW_ID", value); } }
        public int EmpEid { get { return GetFieldInt("EMP_EID"); } set { SetField("EMP_EID", value); } }
        public int PiRowId { get { return GetFieldInt("PI_ROW_ID"); } set { SetField("PI_ROW_ID", value); } }
        public int ClaimId { get { return GetFieldInt("CLAIM_ID"); } set { SetField("CLAIM_ID", value); } }
        public string TubclGivenDate { get { return GetFieldString("TUBCL_GIVEN_DATE"); } set { SetField("TUBCL_GIVEN_DATE", Conversion.GetDate(value)); } }
        public string TubclGivenTime { get { return GetFieldString("TUBCL_GIVEN_TIME"); } set { SetField("TUBCL_GIVEN_TIME", Conversion.GetTime(value)); } }
        public string TubclReadDate { get { return GetFieldString("TUBCL_READ_DATE"); } set { SetField("TUBCL_READ_DATE", Conversion.GetDate(value)); } }
        public string TubclReadTime { get { return GetFieldString("TUBCL_READ_TIME"); } set { SetField("TUBCL_READ_TIME", Conversion.GetTime(value)); } }
        public string TubclProphylStartDate { get { return GetFieldString("TUBCL_PROPHYL_START_DATE"); } set { SetField("TUBCL_PROPHYL_START_DATE", Conversion.GetDate(value)); } }
        public string TubclProphylEndDate { get { return GetFieldString("TUBCL_PROPHYL_END_DATE"); } set { SetField("TUBCL_PROPHYL_END_DATE", Conversion.GetDate(value)); } }
        public string TubclProphylDeclineDate { get { return GetFieldString("TUBCL_PROPHYL_DECLINE_DATE"); } set { SetField("TUBCL_PROPHYL_DECLINE_DATE", Conversion.GetDate(value)); } }
        public string TubclExpDate { get { return GetFieldString("TUBCL_EXP_DATE"); } set { SetField("TUBCL_EXP_DATE", Conversion.GetDate(value)); } }
        public int TubclMmReacNum { get { return GetFieldInt("TUBCL_MM_REAC_NUM"); } set { SetField("TUBCL_MM_REAC_NUM", value); } }
        public string TubclLotnumText { get { return GetFieldString("TUBCL_LOTNUM_TEXT"); } set { SetField("TUBCL_LOTNUM_TEXT", value); } }
        public string TubclPpdsiteText { get { return GetFieldString("TUBCL_PPDSITE_TEXT"); } set { SetField("TUBCL_PPDSITE_TEXT", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "TUBERCULIN/PPD_RESULTS")]
        public int TubclResultCode { get { return GetFieldInt("TUBCL_RESULT_CODE"); } set { SetField("TUBCL_RESULT_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "TUBERCULIN/PPD_REASON_GIVEN")]
        public int TubclRsngivenCode { get { return GetFieldInt("TUBCL_RSNGIVEN_CODE"); } set { SetField("TUBCL_RSNGIVEN_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "TUBERCULIN/PPD_MANUFACTUER")]
        public int TubclManufCode { get { return GetFieldInt("TUBCL_MANUF_CODE"); } set { SetField("TUBCL_MANUF_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "TUBERCULIN/PPD_PROVIDER")]
        public int TubclGivenbyCode { get { return GetFieldInt("TUBCL_GIVENBY_CODE"); } set { SetField("TUBCL_GIVENBY_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "TUBERCULIN/PPD_READ_BY")]
        public int TubclReadbyCode { get { return GetFieldInt("TUBCL_READBY_CODE"); } set { SetField("TUBCL_READBY_CODE", value); } }
        public string TubclNotesMemo { get { return GetFieldString("TUBCL_NOTES_MEMO"); } set { SetField("TUBCL_NOTES_MEMO", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public bool DeleteFlag { get { return GetFieldBool("DELETE_FLAG"); } set { SetField("DELETE_FLAG", value); } }
        //PCR-07(CR#3) - PPD HISTORY GRID CHANGES
        public bool TubclShowhistFlag { get { return GetFieldBool("TUBCL_SHOWHIST_FLAG"); } set { SetField("TUBCL_SHOWHIST_FLAG", value); } }
        #endregion



        internal Tuberculosis(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }
        public Tuberculosis CreateClone()
        {
            Tuberculosis objclone = Context.Factory.GetDataModelObject("Tuberculosis", true) as Tuberculosis;
            foreach (var sFieldName in from string sFieldName in this.m_Fields
                                       where objclone.m_Fields.ContainsField(sFieldName)
                                       select sFieldName)
            {
                objclone.m_Fields[sFieldName] = this.m_Fields[sFieldName];
            }

            objclone.TubclRowId = 0;

            return objclone;
        }
        new private void Initialize()
        {
            this.m_sTableName = "OHM_EMP_TUBERCULOSIS";
            this.KeyFieldName = "OHM_TUBCL_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            this.m_sParentClassName = "Entity";
            base.Initialize();
        }
    }
}
