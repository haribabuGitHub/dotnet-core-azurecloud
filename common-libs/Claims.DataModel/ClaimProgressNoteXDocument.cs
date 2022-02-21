namespace Claims.DataModel
{
    using Claims.Common;
    [Claims.DataModel.Summary("NOTE_X_DOCUMENT", "NOTE_ROW_ID")]
    public class ClaimProgressNoteXDocument : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
														{"NoteRowID", "NOTE_ROW_ID"},
														{"ProgressNoteID", "CL_PRG_NOTE_ID"},
														{"DocumentID", "DOCUMENT_ID"},
                                                        {"AddedByUser", "ADDED_BY_USER"}, 
														{"DttmRcdAdded", "DTTM_RCD_ADDED"}
                                                        
														
		};

        public int NoteRowID { get { return GetFieldInt("NOTE_ROW_ID"); } set { SetField("NOTE_ROW_ID", value); } }
        public int ProgressNoteID { get { return GetFieldInt("CL_PRG_NOTE_ID"); } set { SetField("CL_PRG_NOTE_ID", value); } }
        public int DocumentID { get { return GetFieldInt("DOCUMENT_ID"); } set { SetField("DOCUMENT_ID", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", Conversion.GetDate(value)); } }
        

        #endregion

        internal ClaimProgressNoteXDocument(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }
        new private void Initialize()
        {
            this.m_sTableName = "NOTE_X_DOCUMENT";
            this.KeyFieldName = "NOTE_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            this.m_sParentClassName = "";
            base.Initialize();
        }
    }
}
